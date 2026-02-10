using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementRequestsByManagerIdQuery : IRequest<List<ReimbursementRequestFieldDto>>
    {
        public Guid ManagerId { get; set; }

    }
}
