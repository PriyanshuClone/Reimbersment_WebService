using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementMasterByIdQuery : IRequest<ReimburshmentMasterDto>
    {
        public Guid GuidReimbursementsId { get; set; }

    }
}
