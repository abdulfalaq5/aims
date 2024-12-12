using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Api
{
    public class ImrController : BaseAPIController
    {
        public ImrController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
        {
        }

        public IActionResult All()
        {
            var pwd = _unitofwork.AssesmentRunRepository.GetActiveAssesment();
            return Ok(pwd);
        }
    }
}