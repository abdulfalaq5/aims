using Aims.DataPersistence;
using HCML.Data.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HCML.Web.Controllers
{
    // Keeping same API prefix from express routes
    [ApiController]
    [Route("")]
    public class GisController : ControllerBase
    {
        private readonly AimsDb _context;
        private readonly IWebHostEnvironment _environment;

        public GisController(AimsDb context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet("qgis/layers")]
        public async Task<IActionResult> GetLayers()
        {
            try
            {
                var allowedTypes = new[] { "other", "essential", "pipeline" };
                var layers = await _context.GisLayers
                    .Where(l => allowedTypes.Contains(l.GroupType))
                    .OrderBy(l => l.GroupType)
                    .ThenBy(l => l.LayerName)
                    .Select(l => new 
                    {
                        id = l.Id,
                        layer_name = l.LayerName,
                        group_type = l.GroupType,
                        color = l.Color,
                        updated_at = l.UpdatedAt
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = layers });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPost("inspeksi_point/upsert")]
        public async Task<IActionResult> UpsertInspeksiPoint([FromBody] InspeksiPointRequest req)
        {
            try
            {
                if (string.IsNullOrEmpty(req.Lat?.ToString()) || string.IsNullOrEmpty(req.Long?.ToString()) || string.IsNullOrEmpty(req.Name) || string.IsNullOrEmpty(req.Year) || req.LayerId == null)
                {
                    return BadRequest(new { success = false, message = "All fields (lat, long, name, year, layer_id) are required" });
                }

                InspeksiPoint point;
                DateTime yearDate;
                DateTime.TryParse(req.Year.Split('T')[0], out yearDate);

                if (!req.IdPoint.HasValue || req.IdPoint == 0)
                {
                    point = new InspeksiPoint
                    {
                        Lat = req.Lat.Value,
                        Long = req.Long.Value,
                        Name = req.Name,
                        Year = yearDate,
                        LayerId = req.LayerId,
                        SegmentId = req.SegmentId,
                        Category = req.Category,
                        Identity = req.Identity
                    };
                    _context.InspeksiPoints.Add(point);
                }
                else
                {
                    point = await _context.InspeksiPoints.FirstOrDefaultAsync(p => p.IdPoint == req.IdPoint);
                    if (point == null) return NotFound(new { success = false, message = "Point not found" });

                    point.Lat = req.Lat.Value;
                    point.Long = req.Long.Value;
                    point.Name = req.Name;
                    point.Year = yearDate;
                    point.LayerId = req.LayerId;
                    point.Category = req.Category;
                    point.Identity = req.Identity;
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = req.IdPoint.HasValue ? "Data updated successfully" : "Data inserted successfully",
                    data = point
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpDelete("inspeksi_gallery/del/{id_gallery}")]
        public async Task<IActionResult> DeleteGallery(int id_gallery)
        {
            try
            {
                var gallery = await _context.InspeksiGalleries.FindAsync(id_gallery);
                if (gallery == null)
                {
                    return NotFound(new { success = false, message = "Data not found or already deleted" });
                }

                _context.InspeksiGalleries.Remove(gallery);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Data deleted successfully", data = gallery });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpDelete("inspeksi_point/del/{id_point}")]
        public async Task<IActionResult> DeleteInspeksiPoint(int id_point)
        {
            try
            {
                var point = await _context.InspeksiPoints.FindAsync(id_point);
                if (point == null)
                {
                    return NotFound(new { success = false, message = "Data not found or already deleted" });
                }

                _context.InspeksiPoints.Remove(point);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Data deleted successfully", data = point });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet("inspeksi_point")]
        public async Task<IActionResult> GetInspeksiPoints([FromQuery] string? year = null, [FromQuery] string? category = null)
        {
            try
            {
                var query = _context.InspeksiPoints.AsQueryable();

                if (!string.IsNullOrEmpty(year) && int.TryParse(year, out int y))
                {
                    query = query.Where(p => p.Year.HasValue && p.Year.Value.Year == y);
                }

                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(p => p.Category == category);
                }

                var result = await query.OrderBy(p => p.IdPoint).Select(p => new
                {
                    id_point = p.IdPoint,
                    lat = p.Lat,
                    @long = p.Long,
                    name = p.Name,
                    year = p.Year.HasValue ? p.Year.Value.ToString("yyyy-MM-dd") : null,
                    layer_id = p.LayerId,
                    category = p.Category,
                    identity = p.Identity
                }).ToListAsync();

                if (!result.Any())
                {
                    return NotFound(new { success = false, message = "No data found" });
                }

                return Ok(new { success = true, message = "Data retrieved successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet("inspeksi_gallery")]
        public async Task<IActionResult> GetInspeksiGallery([FromQuery] int? id_point)
        {
            try
            {
                if (!id_point.HasValue) return BadRequest(new { success = false, message = "id_point is required" });

                var result = await _context.InspeksiGalleries
                    .Where(g => g.IdInspeksiPoint == id_point.Value)
                    .Select(g => new
                    {
                        id_gallery = g.IdGallery,
                        id_inspeksi_point = g.IdInspeksiPoint,
                        image_url = g.ImageUrl,
                        description = g.Description
                    })
                    .ToListAsync();

                if (!result.Any())
                {
                    return NotFound(new { success = false, message = "No images found for the provided id_point" });
                }

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPost("upload/image")]
        public async Task<IActionResult> UploadImage([FromForm] int? id_point, [FromForm] string? desc, IFormFile image)
        {
            try
            {
                if (!id_point.HasValue) return BadRequest(new { success = false, message = "id_point is required" });
                if (image == null || image.Length == 0) return BadRequest(new { success = false, message = "No file uploaded" });

                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string uniqueName = "image-" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + "-" + new Random().Next(100000) + Path.GetExtension(image.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                string imageUrl = $"{Request.Scheme}://{Request.Host}/uploads/{uniqueName}";

                var gallery = new InspeksiGallery
                {
                    IdInspeksiPoint = id_point.Value,
                    ImageUrl = imageUrl,
                    Description = desc
                };
                _context.InspeksiGalleries.Add(gallery);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Image uploaded and saved successfully", data = gallery });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpDelete("delete/image")]
        public async Task<IActionResult> DeleteImage([FromBody] DeleteImageRequest req)
        {
            try
            {
                if (!req.IdGallery.HasValue) return BadRequest(new { success = false, message = "id_gallery is required" });

                var gallery = await _context.InspeksiGalleries.FindAsync(req.IdGallery);
                if (gallery == null) return NotFound(new { success = false, message = "Image not found for the provided id_gallery" });

                var imageUrl = gallery.ImageUrl;
                Uri uri;
                if (Uri.TryCreate(imageUrl, UriKind.Absolute, out uri))
                {
                    string localPath = uri.LocalPath; // usually /uploads/...
                    string fullPath = Path.Combine(_environment.WebRootPath, localPath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }

                _context.InspeksiGalleries.Remove(gallery);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Image deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet("qgis/inspeksi")]
        public async Task<IActionResult> QgisInspeksi([FromQuery] string? year = null)
        {
            try
            {
                var query = _context.InspeksiPoints.AsQueryable();
                if (!string.IsNullOrEmpty(year) && int.TryParse(year, out int y))
                {
                    query = query.Where(p => p.Year.HasValue && p.Year.Value.Year == y);
                }

                var points = await query.OrderBy(p => p.IdPoint).ToListAsync();

                var features = new List<object>();
                foreach (var p in points)
                {
                    // get galleries
                    var galleries = await _context.InspeksiGalleries.Where(g => g.IdInspeksiPoint == p.IdPoint).Select(g => g.ImageUrl).ToListAsync();

                    features.Add(new
                    {
                        type = "Feature",
                        geometry = new
                        {
                            type = "Point",
                            coordinates = new[] { p.Long, p.Lat }
                        },
                        properties = new
                        {
                            identity = p.Identity,
                            category = p.Category,
                            point = p.IdPoint,
                            year = p.Year.HasValue ? p.Year.Value.ToString("yyyy") : null,
                            description = p.Name,
                            galleries = galleries
                        }
                    });
                }

                var geoJSON = new
                {
                    crs = new
                    {
                        type = "name",
                        properties = new { name = "urn:ogc:def:crs:OGC:1.3:CRS84" }
                    },
                    name = $"inspeksi_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
                    type = "FeatureCollection",
                    features = features
                };

                return Ok(geoJSON);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet("geo-json/inspection-points")]
        public async Task<IActionResult> GeoJsonInspectionPoints([FromQuery] string? layer_ids = null, [FromQuery] string? point_category = null, [FromQuery] string? point_year = null)
        {
            try
            {
                var query = _context.InspeksiPoints.AsQueryable();

                if (!string.IsNullOrEmpty(layer_ids))
                {
                    var ids = layer_ids.Split(',').Select(int.Parse).ToList();
                    query = query.Where(p => p.LayerId.HasValue && ids.Contains(p.LayerId.Value));
                }

                if (!string.IsNullOrEmpty(point_category))
                {
                    var pc = point_category.ToLower();
                    query = query.Where(p => p.Category != null && p.Category.ToLower() == pc);
                }

                if (!string.IsNullOrEmpty(point_year) && int.TryParse(point_year, out int pYear))
                {
                    query = query.Where(p => p.Year.HasValue && p.Year.Value.Year == pYear);
                }

                var points = await query.ToListAsync();

                if (!points.Any())
                {
                    return Ok(new { success = false, message = "Inspection not found" });
                }

                var features = new List<object>();
                foreach(var item in points)
                {
                    var galleries = await _context.InspeksiGalleries.Where(g => g.IdInspeksiPoint == item.IdPoint).Select(g => new
                    {
                        id_gallery = g.IdGallery,
                        url = g.ImageUrl,
                        description = g.Description
                    }).ToListAsync();

                    features.Add(new
                    {
                        type = "Feature",
                        geometry = new
                        {
                            type = "Point",
                            coordinates = new[] { item.Long, item.Lat }
                        },
                        properties = new
                        {
                            id_point = item.IdPoint,
                            layer_id = item.LayerId,
                            category = item.Category,
                            identity = item.Identity,
                            year = item.Year,
                            lat = item.Lat,
                            @long = item.Long,
                            name = item.Name,
                            images = galleries
                        }
                    });
                }

                var response = new
                {
                    success = true,
                    data = new
                    {
                        type = "FeatureCollection",
                        name = "Inspection Points",
                        features = features
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet("geo-json/{layerName}")]
        public async Task<IActionResult> GetGeoJsonByLayerName(string layerName, [FromQuery] string? id = null)
        {
            try
            {
                var layer = await _context.GisLayers.FirstOrDefaultAsync(l => l.LayerName == layerName);
                if (layer == null) return NotFound(new { success = false, message = "Layer not found" });

                var geoJsonContent = layer.GeoJson;
                if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(geoJsonContent))
                {
                    var parsed = JObject.Parse(geoJsonContent);
                    var features = parsed["features"] as JArray;
                    if (features != null)
                    {
                        var filteredFeatures = new JArray();
                        foreach (var f in features)
                        {
                            var props = f["properties"];
                            if (props != null)
                            {
                                var featureId = props["ID"] ?? props["id"] ?? props["Id"];
                                if (featureId != null && featureId.ToString() == id)
                                {
                                    filteredFeatures.Add(f);
                                }
                            }
                        }

                        if (filteredFeatures.Count == 0) return NotFound(new { success = false, message = $"No features found with ID: {id}" });

                        parsed["features"] = filteredFeatures;
                        geoJsonContent = parsed.ToString(Formatting.None);
                    }
                }

                return Content("{\"success\":true,\"data\":" + geoJsonContent + "}", "application/json");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPost("qgis/layer/upsert")]
        public async Task<IActionResult> UpsertLayer([FromBody] LayerUpsertRequest req)
        {
            try
            {
                if (string.IsNullOrEmpty(req.LayerName) || req.GeoJson == null)
                {
                    return BadRequest(new { success = false, message = "layer_name and geo_json are required fields" });
                }

                var layer = await _context.GisLayers.FirstOrDefaultAsync(l => l.LayerName == req.LayerName);
                if (layer == null)
                {
                    layer = new GisLayer
                    {
                        LayerName = req.LayerName,
                        GeoJson = req.GeoJson.ToString(),
                        UpdatedAt = DateTime.Now
                    };
                    _context.GisLayers.Add(layer);
                }
                else
                {
                    layer.GeoJson = req.GeoJson.ToString();
                    layer.UpdatedAt = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Data upserted successfully", data = layer });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }

        [HttpDelete("qgis/{layerName}")]
        public async Task<IActionResult> DeleteLayer(string layerName)
        {
            try
            {
                var layer = await _context.GisLayers.FirstOrDefaultAsync(l => l.LayerName == layerName);
                if (layer == null) return NotFound(new { success = false, message = "Layer not found" });

                _context.GisLayers.Remove(layer);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Layer deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class InspeksiPointRequest
    {
        [JsonProperty("id_point")]
        public int? IdPoint { get; set; }
        [JsonProperty("lat")]
        public double? Lat { get; set; }
        [JsonProperty("long")]
        public double? Long { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("year")]
        public string Year { get; set; }
        [JsonProperty("layer_id")]
        public int? LayerId { get; set; }
        [JsonProperty("segment_id")]
        public int? SegmentId { get; set; }
        [JsonProperty("category")]
        public string Category { get; set; }
        [JsonProperty("identity")]
        public string Identity { get; set; }
    }

    public class DeleteImageRequest
    {
        [JsonProperty("id_gallery")]
        public int? IdGallery { get; set; }
    }

    public class LayerUpsertRequest
    {
        [JsonProperty("layer_name")]
        public string LayerName { get; set; }
        [JsonProperty("geo_json")]
        public JObject GeoJson { get; set; }
    }
}
