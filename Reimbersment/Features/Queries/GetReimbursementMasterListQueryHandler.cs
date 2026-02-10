using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementMasterListQueryHandler : IRequestHandler<GetReimbursementMasterListQuery, List<ReimburshmentMasterDto>>
    {
        private readonly IReimbersmentRepo _reimbursementRepository;
        private readonly IMapper _mapper;

        public GetReimbursementMasterListQueryHandler(
            IReimbersmentRepo reimbursementRepository,
            IMapper mapper)
        {
            _reimbursementRepository = reimbursementRepository;
            _mapper = mapper;
        }

        public async Task<List<ReimburshmentMasterDto>> Handle(
            GetReimbursementMasterListQuery request,
            CancellationToken cancellationToken)
        {
            // Service layer: call repo, map entities → DTOs
            List<ReimburshmentMaster> employeeReimbursementfromdb =
                await _reimbursementRepository.ReimbursementMasterListAsync(cancellationToken);

            List<ReimburshmentMasterDto> reimburshmentMasterDtos =
                _mapper.Map<List<ReimburshmentMasterDto>>(employeeReimbursementfromdb);

            return reimburshmentMasterDtos;
        }
    }
}
