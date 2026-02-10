using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Commands
{
    public class CreateReimbursementsHeadCommand : IRequest<ReimbursementsHeadResponseDto>
    {
        public ReimbursementsHeadRequestDto ReimbursementsHeadRequestDto { get; set; }

    }
}
