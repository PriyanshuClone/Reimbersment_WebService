using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementsHeadByIdQueryHandler : IRequestHandler<GetReimbursementsHeadByIdQuery, ReimbursementsHeadRequestDto>
    {
        private readonly IReimbersmentRepo _reimbursementsHeadRepository;
        private readonly IMapper _mapper;

        public GetReimbursementsHeadByIdQueryHandler(
            IReimbersmentRepo reimbursementsHeadRepository,
            IMapper mapper)
        {
            _reimbursementsHeadRepository = reimbursementsHeadRepository;
            _mapper = mapper;
        }

        public async Task<ReimbursementsHeadRequestDto> Handle(
            GetReimbursementsHeadByIdQuery request,
            CancellationToken cancellationToken)
        {
            var ReimbursementsHeadrequest = await _reimbursementsHeadRepository
                .ReimbursementsHeadByIdAsync(request.GuidReimbursementsHeadId, cancellationToken);

            if (ReimbursementsHeadrequest == null)
                return null;

            ReimbursementsHeadRequestDto reimbursementsHeadRequestDto =
                _mapper.Map<ReimbursementsHeadRequestDto>(ReimbursementsHeadrequest);

            return reimbursementsHeadRequestDto;
        }
    }
}
