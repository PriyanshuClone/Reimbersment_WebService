using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Commands
{
    public class UpdateReimbursementsHeadCommandHandler : IRequestHandler<UpdateReimbursementsHeadCommand, ReimbursementsHeadResponseDto>
    {
        private readonly IReimbersmentRepo _reimbursementsHeadRepository;
        private readonly IMapper _mapper;

        public UpdateReimbursementsHeadCommandHandler(
            IReimbersmentRepo reimbursementsHeadRepository,
            IMapper mapper)
        {
            _reimbursementsHeadRepository = reimbursementsHeadRepository;
            _mapper = mapper;
        }

        public async Task<ReimbursementsHeadResponseDto> Handle(
            UpdateReimbursementsHeadCommand request,
            CancellationToken cancellationToken)
        {
            ReimbursementsHead reimbursementsHead =
                _mapper.Map<ReimbursementsHead>(request.ReimbursementsHeadRequestDto);

            var result = await _reimbursementsHeadRepository.ReimbursementsHeadUpdateAsync(reimbursementsHead, cancellationToken);

            ReimbursementsHeadResponseDto reimbursementsHeadResponseDto = new ReimbursementsHeadResponseDto();
            if (result != null)
            {
                reimbursementsHeadResponseDto.IsSuccessfulReimbursementsHead = true;
            }
            else
            {
                reimbursementsHeadResponseDto.Errors = new List<string>();
            }
            return reimbursementsHeadResponseDto;
        }

    }
}
