using System.Linq;
using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Repositories;
using HCML.Mechanical.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.ViewComponents
{
    public  class  MechanicalStaticSearchViewComponent : ViewComponent{
        private IMapper _mapper;
        private IUnitOfWork _work;

        public MechanicalStaticSearchViewComponent(IMapper mapp, IUnitOfWork unitOfWork)
        {
            _mapper = mapp;
            _work= unitOfWork;
        }
        
        public IViewComponentResult Invoke(  string descriptionPath, string title)
        {
            var data = _work.MechanicalStaticRepository.Get(d=> d.EquipmentName==title).FirstOrDefault();
            var model  = new MechanicalComponentViewModel();
            _mapper.Map(data, model);
            return View(model);
        }
    }
}