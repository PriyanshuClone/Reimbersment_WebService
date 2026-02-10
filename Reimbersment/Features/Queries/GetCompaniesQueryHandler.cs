using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;

namespace Reimbersment.Features.Queries
{
    public class GetCompaniesQueryHandler : IRequestHandler<GetCompaniesQuery, List<CompanyResponseFiledDto>>
    {
        private readonly IReimbersmentRepo _repository;
        private readonly IMapper _mapper;

        public GetCompaniesQueryHandler(IReimbersmentRepo repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<CompanyResponseFiledDto>> Handle(GetCompaniesQuery request, CancellationToken ct)
        {
            if (!request.Id.HasValue)
            {
                var companiesFromDb = await _repository.CompanyListAsync();
                return _mapper.Map<List<CompanyResponseFiledDto>>(companiesFromDb);
            }
            else
            {
                var company = await _repository.CompanyByIdAsync(request.Id.Value);
                if (company == null)
                    return new List<CompanyResponseFiledDto>();

                var dto = _mapper.Map<CompanyResponseFiledDto>(company);
                return new List<CompanyResponseFiledDto> { dto };
            }
        }


    }
}
