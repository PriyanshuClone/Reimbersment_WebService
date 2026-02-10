using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementLimitByIdQueryHandler : IRequestHandler<GetReimbursementLimitByIdQuery, ReimburshmentLimitsFieldDto>
    {
        private readonly IReimbersmentRepo _reimbursementLimitRepository;
        private readonly IMapper _mapper;

        public GetReimbursementLimitByIdQueryHandler(
            IReimbersmentRepo reimbursementLimitRepository,
            IMapper mapper)
        {
            _reimbursementLimitRepository = reimbursementLimitRepository;
            _mapper = mapper;
        }

        public async Task<ReimburshmentLimitsFieldDto> Handle(
            GetReimbursementLimitByIdQuery request,
            CancellationToken cancellationToken)
        {
            var employeeReimbursement = await _reimbursementLimitRepository.ReimbursementLimitByIdAsync(
                request.GuidReimbursementsLimitId, cancellationToken);

            if (employeeReimbursement == null)
                return null;

            ReimburshmentLimitsFieldDto reimburshmentLimitsFieldDto =
                _mapper.Map<ReimburshmentLimitsFieldDto>(employeeReimbursement);

            return reimburshmentLimitsFieldDto;
        }

    }
}
