using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Commands
{
    public class UpdateReimbursementMasterCommand : IRequest<EmployeeReimbursementResponseDto>
    {
        public ReimburshmentMasterDto ReimburshmentMasterDto { get; set; }

    }
}
