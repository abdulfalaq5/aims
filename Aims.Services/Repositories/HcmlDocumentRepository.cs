using System.Collections.Generic;
using System.Linq;
using Aims.DataPersistence;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;

namespace Aims.Application.Repositories
{
    public class HcmlDocumentRepository : GenericRepository<HcmlDocument>
    {
        public HcmlDocumentRepository(AimsDb dbcontext, IMapper mapper) : base(dbcontext, mapper)
        {
        }
        public int Remove(int id){
            base.Delete(id);
            return Context.SaveChanges();
        }
        public IEnumerable<HcmlDocumentViewModel> GetAll()
        {
            var res = Get().ToList();
            var data  =new List<HcmlDocumentViewModel>();
            Mapper.Map(res, data);
            return data;
        }

        public int Create(HcmlDocumentViewModel model)
        {
            var data =new HcmlDocument();
            Mapper.Map(model, data);
            Insert(data);
            return Context.SaveChanges();
        }

        public HcmlDocumentViewModel GetOne(int id){
            var data = base.GetById(id);
            var model = new HcmlDocumentViewModel();

            Mapper.Map(data, model);
            return model;
        }

        public int Update(HcmlDocumentViewModel vm){
            var data = base.GetById(vm.ID);

            if(!string.IsNullOrEmpty( vm.DownloadUrl)){
                data.DownloadUrl= vm.DownloadUrl;
            }
            data.Title=vm.Title;
            data.ModifiedBy=vm.ModifiedBy;
            data.ModifiedOn=vm.ModifiedOn;
            data.Remarks =vm.Remarks;
            
            base.Update(data);
            return Context.SaveChanges();

        }
    }
}