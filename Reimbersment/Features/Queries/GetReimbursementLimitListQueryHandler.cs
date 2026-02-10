using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementLimitListQueryHandler : IRequestHandler<GetReimbursementLimitListQuery, List<ReimburshmentLimitsFieldDto>>
    {
        private readonly IReimbersmentRepo _reimbursementLimitRepository;
        private readonly IMapper _mapper;

        public GetReimbursementLimitListQueryHandler(
            IReimbersmentRepo reimbursementLimitRepository,
            IMapper mapper)
        {
            _reimbursementLimitRepository = reimbursementLimitRepository;
            _mapper = mapper;
        }

        public async Task<List<ReimburshmentLimitsFieldDto>> Handle(
            GetReimbursementLimitListQuery request,
            CancellationToken cancellationToken)
        {
            List<ReimburshmentLimits> employeeReimbursementfromdb =
                await _reimbursementLimitRepository.ReimbursementLimitListAsync(cancellationToken);

            List<ReimburshmentLimitsFieldDto> reimburshmentLimitsFieldDtos =
                _mapper.Map<List<ReimburshmentLimitsFieldDto>>(employeeReimbursementfromdb);

            return reimburshmentLimitsFieldDtos;
        }
    }
}
