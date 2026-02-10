using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Queries
{
    public class GetDesignationListHandler : IRequestHandler<GetDesignationListQuery, List<DesignationDto>>
    {
        private readonly IReimbersmentRepo _repository;
        private readonly IMapper _mapper;  // If using AutoMapper
        private readonly ILogger<GetDesignationListHandler> _logger;

        public GetDesignationListHandler(
            IReimbersmentRepo repository,
            IMapper mapper,
            ILogger<GetDesignationListHandler> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<DesignationDto>> Handle(
            GetDesignationListQuery request,
            CancellationToken cancellationToken)
        {
            // **Service layer logic + logging moved here**
            _logger.LogInformation("DesignationList in Handler start here..");

            List<Designation> designationsFromDb = _repository.DesignationList();
            List<DesignationDto> designationDto = _mapper.Map<List<DesignationDto>>(designationsFromDb);

            _logger.LogInformation("DesignationList in Handler end here with response {Count}", designationDto.Count);

            return designationDto;
        }
    }
}
