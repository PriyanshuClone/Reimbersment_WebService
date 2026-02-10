using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Commands
{
    public class CreateReimbursementMasterCommand : IRequest<EmployeeReimbursementResponseDto>
    {
        public ReimburshmentMasterDto ReimburshmentMasterDto { get; set; }

    }
}
