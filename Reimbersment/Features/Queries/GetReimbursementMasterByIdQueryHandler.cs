using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementMasterByIdQueryHandler : IRequestHandler<GetReimbursementMasterByIdQuery, ReimburshmentMasterDto>
    {
        private readonly IReimbersmentRepo _reimbursementRepository;
        private readonly IMapper _mapper;

        public GetReimbursementMasterByIdQueryHandler(
            IReimbersmentRepo reimbursementRepository,
            IMapper mapper)
        {
            _reimbursementRepository = reimbursementRepository;
            _mapper = mapper;
        }

        public async Task<ReimburshmentMasterDto> Handle(
            GetReimbursementMasterByIdQuery request,
            CancellationToken cancellationToken)
        {
            var employeeReimbursement =
                await _reimbursementRepository.ReimbursementMasterByIdAsync(request.GuidReimbursementsId, cancellationToken);

            if (employeeReimbursement == null)
                return null;

            ReimburshmentMasterDto reimburshmentMasterDto =
                _mapper.Map<ReimburshmentMasterDto>(employeeReimbursement);

            return reimburshmentMasterDto;
        }

    }
}
