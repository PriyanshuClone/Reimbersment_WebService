using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementLimitByIdQuery : IRequest<ReimburshmentLimitsFieldDto>
    {
        public Guid GuidReimbursementsLimitId { get; set; }

    }
}
