using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetDesignationListQuery : IRequest<List<DesignationDto>>
    {
    }
}
