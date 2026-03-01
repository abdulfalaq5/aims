using Aims.Application.Services.Contracts;
using Aims.Application.ViewModels;
using Aims.DataPersistence;
using Dapper;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using HCML.Proto;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Aims.Application.Repositories.MechanicalStatics
{

    public class RcmRepository : IRcmRepository
    {
        

        public string ConnectionString { get; }

        private readonly AimsDb Context;

        public RcmRepository(AimsDb dbcontext 
            )  
        {
            ConnectionString = dbcontext.Database.GetDbConnection().ConnectionString;
            Context=dbcontext;

        }
        public IEnumerable<RCMAssetViewModel> GetByRank(RiskRanking rank)
        {
            IEnumerable<RCMAssetViewModel> dto = new List<RCMAssetViewModel>();
            var data = (from x in Context.RcmAssets
                        where x.RiskCategory == rank.Rank
                        select new RCMAssetViewModel
                        {
                            AreaID = x.AreaID,
                            AreaName = x.Description,
                            Description = x.Description,
                            EquiptmentType = x.EquiptmentType,
                            FuncLoc = x.FuncLoc,
                            EquipmentId = x.EquipmentId,
                            ID = x.ID,
                            Oi = x.Oi,
                            RdaDetectability = x.RdaDetectability,
                            RdaEconomic = x.RdaEconomic,
                            RdaOperation = x.RdaOperation,
                            RdaSafety = x.RdaSafety,
                            RiskCategory = x.RiskCategory,
                            RPNi = x.RPNi,
                            SAPNumber = x.SAPNumber,
                            Si = x.Si,
                            TaskListHCML = x.TaskListHCML,
                            TaskListMigas = x.TaskListMigas
                        }).ToList();
                
                //base.Get(d => d.RiskCategory == rank.Rank);
            //Mapper.Map(data, dto);
            return data;
        }

        public IEnumerable<RCMAssetViewModel> GetByAreaId(int areaId)
        {
            var model = new List<RCMAssetViewModel>();
            model =(from x in Context.RcmAssets
                   where x.AreaID == areaId
           select new RCMAssetViewModel
                   {
                       AreaID = x.AreaID,
                       AreaName = x.Description,
                       Description = x.Description,
                       EquiptmentType = x.EquiptmentType,
                       FuncLoc = x.FuncLoc,
                       EquipmentId = x.EquipmentId,
                       ID = x.ID,
                       Oi = x.Oi,
                       RdaDetectability = x.RdaDetectability,
                       RdaEconomic = x.RdaEconomic,
                       RdaOperation = x.RdaOperation,
                       RdaSafety = x.RdaSafety,
                       RiskCategory = x.RiskCategory,
                       RPNi = x.RPNi,
                       SAPNumber = x.SAPNumber,
                       Si = x.Si,
                       TaskListHCML = x.TaskListHCML,
                       TaskListMigas = x.TaskListMigas
                   }).ToList();
            //Mapper.Map(data,model);
            return model;

        }
        public RCMAssetViewModel GetDetails(int id)
        {
            var model = new RCMAssetViewModel();
            

            string sql = $@"
                select [ID]
      ,[AreaID]
      ,[SAPNumber]
      ,[FuncLoc]
      ,[Description]
      ,[Di]
      ,[EquiptmentType]
      ,[Oi]
      ,[RdaDetectability]
      ,[RdaEconomic]
      ,[RdaOperation]
      ,[RdaSafety]
      ,[RPNi]
      ,[RiskCategory]
      ,[Si]
      ,[TaskListHCML]
      ,[TaskListMigas]
      ,[EquipmentId] from RcmAssets where id=@id
                select [ID]
      ,[RCMAssetID]
      ,[PMTask]
      ,[IntervalReliabilityBased]
      ,[Code]
      ,[EquiptmentType] from RCMAssetMaintenanceTasks where RCMAssetID=@id
                select [ID]
      ,[RCMAssetID]
      ,[Code]
      ,[EquiptmentType]
      ,[Activities]
      ,[VerifiedDocument] from RCMAssetRecertificationTasks where RCMAssetID=@id
                ";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (var multiple = connection.QueryMultiple(sql, new { id = id }))
                {
                    model = multiple.Read<RCMAssetViewModel>().SingleOrDefault();
                    model.MaintenanceTaskLists = multiple.Read<RCMMaintenanceTaskListViewModel>().ToList();
                    model.RecertificationTaskLists = multiple.Read<RCMRecertificationTaskListViewModel>().ToList();
                }
            }

           

            return model;
        }

        public int Create(RCMAssetViewModel x)
        {
            var model = new RCMAsset();
            //Mapper.Map(viewModel, model);
            //Insert(model);
            model = new RCMAsset
            {
                AreaID = x.AreaID,
                //AreaName = x.Description,
                Description = x.Description,
                EquiptmentType = x.EquiptmentType,
                FuncLoc = x.FuncLoc,
                EquipmentId = x.EquipmentId,
                ID = x.ID,
                Oi = x.Oi,
                RdaDetectability = x.RdaDetectability,
                RdaEconomic = x.RdaEconomic,
                RdaOperation = x.RdaOperation,
                RdaSafety = x.RdaSafety,
                RiskCategory = x.RiskCategory,
                RPNi = x.RPNi,
                SAPNumber = x.SAPNumber,
                Si = x.Si,
                TaskListHCML = x.TaskListHCML,
                TaskListMigas = x.TaskListMigas
            };
            Context.RcmAssets.Add(model);
            int res = Context.SaveChanges();
            return res;
        }

        public int Insert(List<RCMAssetViewModel> rcmAssetViewModels)
        {
            var model = new List<RCMAsset>();
            //Mapper.Map(rcmAssetViewModels, model);

            model = rcmAssetViewModels
                .Select(x=> new RCMAsset
                {
                    AreaID = x.AreaID,
                    //AreaName = x.Description,
                    Description = x.Description,
                    EquiptmentType = x.EquiptmentType,
                    FuncLoc = x.FuncLoc,
                    EquipmentId = x.EquipmentId,
                    ID = x.ID,
                    Oi = x.Oi,
                    RdaDetectability = x.RdaDetectability,
                    RdaEconomic = x.RdaEconomic,
                    RdaOperation = x.RdaOperation,
                    RdaSafety = x.RdaSafety,
                    RiskCategory = x.RiskCategory,
                    RPNi = x.RPNi,
                    SAPNumber = x.SAPNumber,
                    Si = x.Si,
                    TaskListHCML = x.TaskListHCML,
                    TaskListMigas = x.TaskListMigas
                }).ToList();

            Context.RcmAssets.AddRange(model.ToArray());
            return Context.SaveChanges();
        }

        public int Remove(in int id)
        {
            //Delete(id);
            var entity = Context.RcmAssets.Find(id);
            if(entity != null)
            {
                Context.RcmAssets.Remove(entity);
                return Context.SaveChanges();
            }
            return 0;
        }

        public int Update(in int id, RCMAssetViewModel data)
        {
            var model = Context.RcmAssets.Find(id);
            model.RdaSafety = data.RdaSafety;
            model.RdaDetectability = data.RdaDetectability;
            model.RdaOperation = data.RdaOperation;
            model.RdaEconomic = data.RdaEconomic;

            model.Si = data.Si;
            model.Oi = data.Oi;
            model.Di = data.Di;
            model.RPNi = data.RPNi;
            model.RiskCategory = data.RiskCategory;
            Context.Entry(model).State = EntityState.Modified;
            return Context.SaveChanges();
        }

        public IEnumerable<SimplifiedRiskSummary> RcmSummary()
        {
            var vm = Get();

            var da = vm
                .Where(d => !string.IsNullOrEmpty(d.RiskCategory))
                .GroupBy(d => new {
                        Rank = d.RiskCategory
                    }
                )
                .Select(d => {
                    try {
                        return new SimplifiedRiskSummary(new RiskRanking(d.Key.Rank).Code, d.Count());
                    } catch {
                        return new SimplifiedRiskSummary("L", d.Count());
                    }
                }).ToList();
            return da;
        }

        public IEnumerable<RCMAssetViewModel> Get()
        {
            IEnumerable<RCMAssetViewModel> dto = new List<RCMAssetViewModel>();
            var data = (from x in Context.RcmAssets
                        select new RCMAssetViewModel
                        {
                            AreaID = x.AreaID,
                            AreaName = x.Description,
                            Description = x.Description,
                            EquiptmentType = x.EquiptmentType,
                            FuncLoc = x.FuncLoc,
                            EquipmentId = x.EquipmentId,
                            ID = x.ID,
                            Oi = x.Oi,
                            RdaDetectability = x.RdaDetectability,
                            RdaEconomic = x.RdaEconomic,
                            RdaOperation = x.RdaOperation,
                            RdaSafety = x.RdaSafety,
                            RiskCategory = x.RiskCategory,
                            RPNi = x.RPNi,
                            SAPNumber = x.SAPNumber,
                            Si = x.Si,
                            TaskListHCML = x.TaskListHCML,
                            TaskListMigas = x.TaskListMigas
                        }).ToList();
            return data;
        }
    }
}