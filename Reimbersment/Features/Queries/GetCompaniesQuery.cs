using MediatR;
using Reimbersment.DTOs;

namespace Reimbersment.Features.Queries
{
    public class GetCompaniesQuery : IRequest<List<CompanyResponseFiledDto>>
    {
        public Guid? Id { get; set; }

    }
}
