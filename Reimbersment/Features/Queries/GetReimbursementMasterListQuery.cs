using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementMasterListQuery : IRequest<List<ReimburshmentMasterDto>>
    {
    }
}
