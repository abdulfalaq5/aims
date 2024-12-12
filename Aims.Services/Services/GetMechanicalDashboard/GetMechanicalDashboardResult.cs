using Aims.Application.Services.GetDashboardBoxes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aims.Application.Repositories;
using Aims.Application.Repositories.MechanicalStatics;
using HCML.Mechanical.ViewModels;

namespace Aims.Application.Services.GetMechanicalDashboard
{
    public class GetMechanicalDashboardResult
    {
        private readonly List<MechanicalComponentListItem> _data;
        public List<MechanicalComponentListItem> Data { get{ return _data; } }
        public GetMechanicalDashboardResult(List<MechanicalComponentListItem> data)
        {
            _data=data;
        }
    }
}
