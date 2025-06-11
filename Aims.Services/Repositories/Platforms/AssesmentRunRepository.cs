using Aims.DataPersistence;
using AutoMapper;
using HCML.Structure.Calculators;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace Aims.Application.Repositories.Platforms
{
    public class AssesmentRunRepository : GenericRepository<AssessmentRun>
    {
        private AssesmentDataRepository _assesmentRepo;
        private readonly PlatformRepository _platformRepo;
        private readonly PlatformMethodologyRepository _methodologyRepo;

        public AssesmentRunRepository(AimsDb dbcontext, IMapper mapper, AssesmentDataRepository assesmentData, PlatformRepository platform, PlatformMethodologyRepository methodology) : base(dbcontext, mapper)
        {
            _assesmentRepo = assesmentData;
            _platformRepo = platform;
            _methodologyRepo = methodology;
        }
        public void DeleteById(int runid)
        {
            var ass = (from a in Context.Platform_RBIAssesments
                where a.AssesmentRunID == runid
                select a).ToList();
            foreach (var item in ass)
            {
                _assesmentRepo.DeleteById(item.AssesmentDataID);
            }
            var r = GetById(runid);
            Delete(r);
        }

        public AssessmentRun LastAssesmentRun()
        {

            var ass = (from a in Context.Platform_RBIAssesmentRuns
                orderby a.ID descending
                select a).FirstOrDefault();
            return ass;
        }

        /// <summary>
        /// Set IsActive=true AssesmentData based on assesmentDataId, and set other to false.
        /// </summary>
        /// <param name="assessmentDataId">New AssesmentDataIds to not set as false.</param>
        public void SetActive(int[] assessmentDataId)
        {
            var runItems = _assesmentRepo.Get(d => !assessmentDataId.Contains(d.AssesmentDataID)).ToList();
            foreach (var rbiRunItem in runItems)
            {
                rbiRunItem.IsActive = false;
                _assesmentRepo.Update(rbiRunItem);
            }
            Context.SaveChanges();
        } 

        public int Update(AssesmentRunViewModel viewmodel)
        {
            var model = GetById(viewmodel.ID);
            Mapper.Map(viewmodel, model);
            base.Update(model);
            int res = Context.SaveChanges();
            return res;
        }

        public AssesmentRunViewModel GetOne(int runId)
        {
            var model = GetById(runId);
            var vm = new AssesmentRunViewModel();
            Mapper.Map(model,vm);
            return vm;
        }
        public AssesmentRunViewModel RunCalculator(AssesmentRunViewModel run, int[] platformids)
        {
            var methodology = _methodologyRepo.GetById(run.PlatformMethodologyID);
            PlatformViewModel[] platforms = _platformRepo.GetPlatforms(platformids);

            string[] platformNames = platforms.Select(d => d.Name).ToArray();

            PlatformCalculator platformCalculator;
            foreach (var item in platforms)
            {
                platformCalculator = new PlatformCalculator(item, methodology);

                var res = platformCalculator.Result;
                res.Title = run.Title;
                res.CreatedBy = run.CreatedBy;
                res.CreatedOn = DateTime.Now;
                res.Year = run.Year;
                run.AssesmentDatas.Add(res);
            }

            run.Status = "Complete";
            run.CreatedOn = DateTime.Now;
            InsertRun(run);
            return run;
        }

        /// <summary>
        /// Insert new AssesmentRun, and set other AssesmentDataId IsActive=false.
        /// </summary>
        /// <param name="data">New AssesmentRun to Insert.</param>
        /// <returns>Num of rows updated.</returns>
        public AssesmentRunViewModel InsertRun(AssesmentRunViewModel data)
        {
            var run = new AssessmentRun();
                Mapper.Map(data,run);
            base.Insert(run);
            int res = Context.SaveChanges();
            if (res > 0)
            {
                var datas = run.AssesmentDatas.Where(d=> d.IsActive).Select(d=> d.AssesmentDataID).ToArray();
                SetActive(datas);
            }
            var vm = new AssesmentRunViewModel();
            if (res > 0)
                return Mapper.Map(run, vm);
            return null;
        }

        public AssesmentRunViewModel InsertRun(AssesmentDataViewModel data)
        {
            var run = new AssessmentRun
            {
                Title = data.Title,
                OilPrice = data.OilPrice ?? 0,
                GasPrice = data.GasPrice ?? 0,
                PlatformMethodologyID = data.PlatformMethodology,
                FabricationCost = data.FabricationCost ?? 0,
                CreatedBy = data.CreatedBy,
                CreatedOn = DateTime.Now,
                Status = "In Progress"
            };
           base.Insert(run);
            int res = Context.SaveChanges();
            var vm = new AssesmentRunViewModel();
            if (res > 0)
                return Mapper.Map(run, vm);
            return null;
        }

        public IEnumerable<AssesmentDataViewModel> GetActiveAssesment()
        {
            var model  = new List<AssesmentDataViewModel>();
            var platform = _assesmentRepo.Get(d=> d.IsActive).ToList();
            Mapper.Map(platform,model);
            return model;
        }
    }
}