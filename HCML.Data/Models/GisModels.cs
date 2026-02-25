using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Data.Models
{
    [Table("gis_layers")]
    public class GisLayer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("layer_name")]
        [StringLength(255)]
        public string LayerName { get; set; }

        [Column("group_type")]
        [StringLength(50)]
        public string GroupType { get; set; }

        [Column("color")]
        [StringLength(50)]
        public string Color { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("geo_json", TypeName = "varchar(max)")]
        public string GeoJson { get; set; }
    }

    [Table("inspeksi_point")]
    public class InspeksiPoint
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_point")]
        public int IdPoint { get; set; }

        [Column("lat")]
        public double Lat { get; set; }

        [Column("long_col")] // Using long_col because "long" is a reserved word, but mapping to long in SQL is fine, await! SQL column is named "long"
        public double Long { get; set; }

        [Column("name")]
        [StringLength(255)]
        public string Name { get; set; }

        [Column("year")]
        public DateTime? Year { get; set; }

        [Column("layer_id")]
        public int? LayerId { get; set; }

        [Column("segment_id")]
        public int? SegmentId { get; set; }

        [Column("category")]
        [StringLength(100)]
        public string Category { get; set; }

        [Column("identity")]
        [StringLength(255)]
        public string Identity { get; set; }
    }

    [Table("inspeksi_gallery")]
    public class InspeksiGallery
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_gallery")]
        public int IdGallery { get; set; }

        [Column("id_inspeksi_point")]
        public int IdInspeksiPoint { get; set; }

        [Column("image_url")]
        [StringLength(500)]
        public string ImageUrl { get; set; }

        [Column("description")]
        [StringLength(1000)]
        public string? Description { get; set; }
    }
}
