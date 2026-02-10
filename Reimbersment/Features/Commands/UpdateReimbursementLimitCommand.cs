using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Commands
{
    public class UpdateReimbursementLimitCommand : IRequest<EmployeeReimbursementResponseDto>
    {
        public ReimburshmentLimitsupdateDto ReimburshmentLimitsupdateDto { get; set; }

    }
}
