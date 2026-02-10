using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementsHeadListQuery : IRequest<List<ReimbursementsHeadRequestDto>>
    {
    }
}
