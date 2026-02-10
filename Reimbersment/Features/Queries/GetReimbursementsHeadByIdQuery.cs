using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementsHeadByIdQuery : IRequest<ReimbursementsHeadRequestDto>
    {
        public Guid GuidReimbursementsHeadId { get; set; }

    }
}
