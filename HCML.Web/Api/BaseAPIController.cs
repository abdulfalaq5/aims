using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HCML.Web.Api
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class BaseAPIController : Controller
    {
        protected IMapper _mapper;
        protected IUnitOfWork _unitofwork;
        public BaseAPIController(IUnitOfWork ofWork, IMapper mapper)
        {
            // LoggerFactory loggerFactory = new LoggerFactory();
            //    logger = loggerFactory.CreateLogger("Controller");
            this._unitofwork = ofWork;
            _mapper = mapper;
        }
    }
}