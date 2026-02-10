using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Commands
{
    public class CreateReimbursementLimitCommand : IRequest<EmployeeReimbursementResponseDto>
    {
        public ReimburshmentLimitsDto ReimburshmentLimitsDto { get; set; }

    }
}
