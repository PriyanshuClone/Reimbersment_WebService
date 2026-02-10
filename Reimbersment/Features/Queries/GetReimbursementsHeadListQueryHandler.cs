using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Queries
{
    public class GetReimbursementsHeadListQueryHandler : IRequestHandler<GetReimbursementsHeadListQuery, List<ReimbursementsHeadRequestDto>>
    {
        private readonly IReimbersmentRepo _reimbursementsHeadRepository;
        private readonly IMapper _mapper;

        public GetReimbursementsHeadListQueryHandler(
            IReimbersmentRepo reimbursementsHeadRepository,
            IMapper mapper)
        {
            _reimbursementsHeadRepository = reimbursementsHeadRepository;
            _mapper = mapper;
        }

        public async Task<List<ReimbursementsHeadRequestDto>> Handle(
            GetReimbursementsHeadListQuery request,
            CancellationToken cancellationToken)
        {
            List<ReimbursementsHead> ReimbursementsHeadfromdb =
                await _reimbursementsHeadRepository.ReimbursementsHeadListAsync(cancellationToken);

            List<ReimbursementsHeadRequestDto> reimbursementsHeadRequestDto =
                _mapper.Map<List<ReimbursementsHeadRequestDto>>(ReimbursementsHeadfromdb);

            return reimbursementsHeadRequestDto;
        }
    }
}
