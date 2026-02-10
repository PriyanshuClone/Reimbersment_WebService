using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementRequestsByManagerIdQueryHandler : IRequestHandler<GetReimbursementRequestsByManagerIdQuery, List<ReimbursementRequestFieldDto>>
    {
        private readonly IReimbersmentRepo _reimbursementRepository;
        private readonly IMapper _mapper;

        public GetReimbursementRequestsByManagerIdQueryHandler(
            IReimbersmentRepo reimbursementRepository,
            IMapper mapper)
        {
            _reimbursementRepository = reimbursementRepository;
            _mapper = mapper;
        }

        public async Task<List<ReimbursementRequestFieldDto>> Handle(
            GetReimbursementRequestsByManagerIdQuery request,
            CancellationToken cancellationToken)
        {
            // Service layer: call repo, map entities → DTOs (exact BL logic)
            var reimbursementRequests = await _reimbursementRepository
                .GetReimbursementRequestsByManagerIdAsync(request.ManagerId, cancellationToken);

            List<ReimbursementRequestFieldDto> reimbursementRequestFieldDtos =
                _mapper.Map<List<ReimbursementRequestFieldDto>>(reimbursementRequests);

            return reimbursementRequestFieldDtos;
        }
    }
}
