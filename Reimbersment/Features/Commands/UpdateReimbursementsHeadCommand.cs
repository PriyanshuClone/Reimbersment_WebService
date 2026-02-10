using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Commands
{
    public class UpdateReimbursementsHeadCommand : IRequest<ReimbursementsHeadResponseDto>
    {
        public ReimbursementsHeadRequestDto ReimbursementsHeadRequestDto { get; set; }

    }
}
