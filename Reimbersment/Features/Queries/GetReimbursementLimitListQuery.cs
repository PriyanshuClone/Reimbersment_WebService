using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementLimitListQuery : IRequest<List<ReimburshmentLimitsFieldDto>>
    {
    }
}
