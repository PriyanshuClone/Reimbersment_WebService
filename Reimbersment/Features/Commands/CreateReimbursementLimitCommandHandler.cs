using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Commands
{
    public class CreateReimbursementLimitCommandHandler : IRequestHandler<CreateReimbursementLimitCommand, EmployeeReimbursementResponseDto>
    {
        private readonly IReimbersmentRepo _reimbursementLimitRepository;

        public CreateReimbursementLimitCommandHandler(IReimbersmentRepo reimbursementLimitRepository)
        {
            _reimbursementLimitRepository = reimbursementLimitRepository;
        }

        public async Task<EmployeeReimbursementResponseDto> Handle(
            CreateReimbursementLimitCommand request,
            CancellationToken cancellationToken)
        {
            // Service layer: foreach loop + entity creation
            var response = new EmployeeReimbursementResponseDto
            {
                Errors = new List<string>(),
                IsSuccessfulTblEmployeeReimbursement = true
            };

            foreach (var designationId in request.ReimburshmentLimitsDto.DesignationId)
            {
                var reimbursement = new ReimburshmentLimits
                {
                    ReimburshmentLimitsId = Guid.NewGuid(),
                    LimitAmmount = request.ReimburshmentLimitsDto.LimitAmmount,
                    DesignationId = designationId,
                    ReimburshmentMasterId = request.ReimburshmentLimitsDto.ReimburshmentMasterId,
                    Status = request.ReimburshmentLimitsDto.Status
                };

                var result = await _reimbursementLimitRepository.CreateReimbursementLimitAsync(reimbursement, cancellationToken);

                if (result == null)
                {
                    response.IsSuccessfulTblEmployeeReimbursement = false;
                }
            }

            return response;
        }
    }
}
