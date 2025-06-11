using Aims.Application.Services.Contracts;
using Aims.DataPersistence;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Aims.Application.Repositories
{
    public sealed class EquipmentRepository : IEquipmentRepository
    {
        private readonly AimsDb _context;

        public EquipmentRepository(AimsDb dbcontext )  
        {
            _context=dbcontext;
        }

        public EquipmentViewModel? GetById(int id)
        {
            var data = 
                (from x in _context.Equipments.Include(d=> d.Platform)
                        .Include(d=> d.Pipeline)
                        .Include(d=>d.MechanicalComponent)
                        .Include(d=> d.Psv)
                    where x.ID==id
                    select new EquipmentViewModel
                    {
                        Installed = x.Installed,
                        SAPNumber = x.SAPNumber,
                        Description = x.Description,
                        FuncLoc = x.FuncLoc,
                        Class = x.Class,
                        ObjectType = x.ObjectType,
                        Manufacturer = x.Manufacturer,
                        ModelNumber = x.ModelNumber,
                        SinasNo = x.SinasNo,
                        PlannerGroup = x.PlannerGroup,
                        MainWorkCenter = x.MainWorkCenter,
                        AbcIndicator = x.AbcIndicator,
                        StrategyType = x.StrategyType,
                        ID = x.ID,
                        EquipmentId = x.ID
                    }).TagWith("- get-equipment -").FirstOrDefault();
                

            return data;
        }

        public void Insert(Equipment entity)
        {
            _context.Equipments.Add(entity);
            _context.SaveChanges();
        }

        public void Insert(Equipment[] entity)
        {
            _context.Equipments.AddRange(entity);
            _context.SaveChanges();
        }

        public int Insert(List<EquipmentViewModel> entity)
        {
            //Mapper.Map(entity, model);

            //var evm = new EquipmentViewModel()
            //{
            //    Installed = true,
            //    SAPNumber = sapnumber,
            //    Description = desc,
            //    FuncLoc = funcloc,
            //    Class = _class,
            //    ObjectType = objectType,
            //    Manufacturer = manufacturer,
            //    ModelNumber = modelNumber,
            //    SinasNo = sinasNo,
            //    PlannerGroup = plannerGroup,
            //    MainWorkCenter = mainworkcenter,
            //    AbcIndicator = abcindicator,
            //    StrategyType = strategytype
            //};
            var model = MapEquipments(entity);
            _context.Equipments.AddRange(model.ToArray());
            int res = _context.SaveChanges();
            return res;
        }

        public void Delete(int id)
        {
            var e = _context.Equipments.FirstOrDefault(d=> d.ID==id);
            if (e != null)
            {
                _context.Equipments.Remove(e);
                _context.SaveChanges();
            }
        }

        public void Update(Equipment x)
        {
            var eq = new Equipment
            {
                ID = x.ID,
                Installed = x.Installed,
                SAPNumber = x.SAPNumber,
                Description = x.Description,
                FuncLoc = x.FuncLoc,
                Class = x.Class,
                ObjectType = x.ObjectType,
                Manufacturer = x.Manufacturer,
                ModelNumber = x.ModelNumber,
                SinasNo = x.SinasNo,
                PlannerGroup = x.PlannerGroup,
                MainWorkCenter = x.MainWorkCenter,
                AbcIndicator = x.AbcIndicator,
                StrategyType = x.StrategyType
            };
            _context.Equipments.Attach(eq);
            _context.Entry(eq).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public  List<Equipment> MapEquipments(List<EquipmentViewModel> entity)
        {
            var model =
                entity.Select(x => new Equipment
                {
                    ID = x.EquipmentId??0,
                    Installed = x.Installed,
                    SAPNumber = x.SAPNumber,
                    Description = x.Description,
                    FuncLoc = x.FuncLoc,
                    Class = x.Class,
                    ObjectType = x.ObjectType,
                    Manufacturer = x.Manufacturer,
                    ModelNumber = x.ModelNumber,
                    SinasNo = x.SinasNo,
                    PlannerGroup = x.PlannerGroup,
                    MainWorkCenter = x.MainWorkCenter,
                    AbcIndicator = x.AbcIndicator,
                    StrategyType = x.StrategyType
                }).ToList();
            return model;
        }
        public List<EquipmentViewModel> MapEquipments(IEnumerable<Equipment> entity)
        {
            var model =
                entity.Select(x => new EquipmentViewModel
                {
                    Installed = x.Installed,
                    SAPNumber = x.SAPNumber,
                    Description = x.Description,
                    FuncLoc = x.FuncLoc,
                    Class = x.Class,
                    ObjectType = x.ObjectType,
                    Manufacturer = x.Manufacturer,
                    ModelNumber = x.ModelNumber,
                    SinasNo = x.SinasNo,
                    PlannerGroup = x.PlannerGroup,
                    MainWorkCenter = x.MainWorkCenter,
                    AbcIndicator = x.AbcIndicator,
                    StrategyType = x.StrategyType,
                    ID = x.ID,
                    EquipmentId = x.ID
                }).ToList();
            return model;
        }
        public IEnumerable<EquipmentViewModel> GetAllExcept(string funcloc)
        {
            var lis = new List<EquipmentViewModel>();
            var data = new List<Equipment>();
            string tags = "- Assigned Equipment -";
            
            HashSet<string> ids = new HashSet<string>();
            var equipmentIdMechanical = (from p in _context.MeComponents
                select new{
                    p.FuncLoc
                }).TagWith(tags).ToList();
            equipmentIdMechanical.ForEach(d=> ids.Add(d.FuncLoc));

            var platform = (from p in _context.Platforms
                    select new {p.FuncLoc}
                ).TagWith(tags).ToList();
            platform.ForEach(d=> ids.Add(d.FuncLoc));

            var pipeline = (from p in _context.Pipelines
                select new {p.FuncLoc}).TagWith(tags).ToList();
            pipeline.ForEach(d=> ids.Add(d.FuncLoc));

            var psv = (from p in _context.PSVComponents
                select new {p.FuncLoc}).TagWith(tags).ToList();
            psv.ForEach(d=> ids.Add(d.FuncLoc));

            ids.Remove(funcloc);

            data = (from e in _context.Equipments
                where !ids.Contains(e.FuncLoc)
                orderby e.FuncLoc
                select new Equipment{ FuncLoc = e.FuncLoc, SAPNumber = e.SAPNumber}).ToList();


            lis = MapEquipments(data);
            return lis;
        }
        public IEnumerable<EquipmentViewModel> Get(string field, string wkcenter)
        {
            var lis = new List<EquipmentViewModel>();
            IEnumerable<Equipment> data;

            if (string.IsNullOrEmpty(field) && string.IsNullOrEmpty(wkcenter))
            {
                data = _context.Equipments.ToList();
            }
            else if (string.IsNullOrEmpty(wkcenter))
            {
                if (field == "MDA")
                {
                    data = _context.Equipments.Where(d => d.FuncLoc.Contains("MDA") || d.FuncLoc.Contains("LEV")).ToList();
                }
                else
                {
                    data = _context.Equipments.Where(d => d.FuncLoc.Contains(field)).ToList();
                }
            }
            else
            {
                if (field == "MDA")
                {
                    data = _context.Equipments.Where(d => (d.FuncLoc.Contains("MDA") || d.FuncLoc.Contains("LEV")) && d.MainWorkCenter == wkcenter).ToList();
                }
                else
                {
                    data = _context.Equipments.Where(d => d.FuncLoc.Contains(field) && d.MainWorkCenter == wkcenter).ToList();
                }
            }
            
            lis = MapEquipments(data);
            return lis;
        }

        public IEnumerable<Equipment> Get(Expression<Func<Equipment, bool>>? filter = null, 
            Func<IQueryable<Equipment>, IOrderedQueryable<Equipment>>? orderBy = null, 
            string includeProperties = "")
        {
            IQueryable<Equipment> query = _context.Equipments;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                         (new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return orderBy(query).ToList();
            }
            else
            {
                return query.ToList();
            }
        }

        public IEnumerable<AssetGrouping> GetMenus()
        {

            var data = (from e in _context.Equipments
            select new 
            {
                Floc = e.FuncLoc.Substring(0, 2) == "PA" 
                        ? "HK" 
                        : e.FuncLoc.Substring(8, 2),

                Platform = e.FuncLoc.Substring(0, 2) == "PA" 
                        ? "MBH" 
                        : (e.FuncLoc.Substring(11, 3) == "LEV" ? "MDA" : e.FuncLoc.Substring(11, 3)),

                e.MainWorkCenter
            } into grouped
            group grouped by new { grouped.Floc, grouped.Platform, grouped.MainWorkCenter } into finalGroup
            select new 
            { 
                FuncLoc = finalGroup.Key.Floc, 
                Platform = finalGroup.Key.Platform, 
                WkCenter = finalGroup.Key.MainWorkCenter 
            }).ToList();



            var res = new List<AssetGrouping>();
            foreach (var i in data.Select(d => d.FuncLoc).Distinct())
            {

                string modifiedFuncLoc = (i == "HK" || i == "PA") ? "2M" : i; 
                // string modifiedFuncLoc = (i == "HK") ? "2M" : i; 
                
                var field = new AssetGrouping(modifiedFuncLoc, modifiedFuncLoc);
                var platforms = data.Where(d => d.FuncLoc == i).Select(d => d.Platform).Distinct().ToList();
                foreach (var pl in platforms)
                {
                    var items = data.Where(da => da.FuncLoc == i && da.Platform == pl).Select(d => new WkCenterGroup(d.WkCenter, d.WkCenter)).ToList();

                    var newpl = new Platformgroup(pl, pl, items);
                    field.SubGroup.Add(newpl);
                }
                res.Add(field);
            }

            if (!res.Any())
            {
                res.Add(new AssetGrouping("New Equipment",""));
            }
            return res;
        }

        public IEnumerable<EquipmentSummaryViewModel> GetSummary(string field, string platform)
        {
            
            var data = (from e in _context.Equipments
            where e.FuncLoc.Substring(11, 3) == platform // Ambil 2 karakter dari posisi ke-8
            group e by new
            {
                Floc = e.FuncLoc.Substring(8, 2),
                Platform = e.FuncLoc.Substring(11, 3),
                e.MainWorkCenter
            } into grouped
            select new EquipmentSummaryViewModel(grouped.Key.Platform,
                grouped.Key.MainWorkCenter, grouped.Count())
            ).ToList();


            return data;
        }
    }
}