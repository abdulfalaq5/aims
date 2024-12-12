using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aims.Application.Repositories;
using Aims.DataPersistence;
using MediatR;

namespace Aims.Application.Services.GetDashboardBoxes
{
    public class GetDashboardBoxesHandler : IRequestHandler<GetDashboardBoxesRequest, GetDashboardBoxesResult>
    {
        private readonly IUnitOfWork _unitofwork;


        public GetDashboardBoxesHandler(IUnitOfWork unitOfWork)
        {
            _unitofwork =unitOfWork;
        }

        public Task<GetDashboardBoxesResult> Handle(GetDashboardBoxesRequest request, CancellationToken cancellationToken)
        {
            int integrityStatus = _unitofwork.AssetIntegrity
                .GetTotalIntegrityByDate(request.CurrentMonthStartDate, request.CurrentMonthEndDate);
            int anomalies = _unitofwork.AnomalyRegisterRepository.GetTotalOpen();
            var res = new GetDashboardBoxesResult(integrityStatus, anomalies, 0);

            var closed = _unitofwork.AssetIntegrity
                .GetTotalIntegrityByDateClosed(request.CurrentMonthStartDate.AddMonths(-1), request.CurrentMonthEndDate);
            var inprogress = _unitofwork.AssetIntegrity.GetTotalIntegrityByDateInProgress(request.CurrentMonthEndDate);
            var open = _unitofwork.AssetIntegrity.GetTotalIntegrityByDateOpen(request.CurrentMonthEndDate);
            res.SetIntegrituStatuses(open, inprogress, closed);

            return Task.FromResult(res);
        }
    }
}
