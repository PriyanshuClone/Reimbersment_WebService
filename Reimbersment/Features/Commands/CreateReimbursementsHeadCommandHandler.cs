using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Commands
{
    public class CreateReimbursementsHeadCommandHandler : IRequestHandler<CreateReimbursementsHeadCommand, ReimbursementsHeadResponseDto>
    {
        private readonly IReimbersmentRepo _reimbursementsHeadRepository;
        private readonly IMapper _mapper;

        public CreateReimbursementsHeadCommandHandler(
            IReimbersmentRepo reimbursementsHeadRepository,
            IMapper mapper)
        {
            _reimbursementsHeadRepository = reimbursementsHeadRepository;
            _mapper = mapper;
        }

        public async Task<ReimbursementsHeadResponseDto> Handle(
            CreateReimbursementsHeadCommand request,
            CancellationToken cancellationToken)
        {
            var tblReimbursementsHead = _mapper.Map<ReimbursementsHead>(request.ReimbursementsHeadRequestDto);
            var result = await _reimbursementsHeadRepository.CreateReimbursementsHeadAsync(tblReimbursementsHead, cancellationToken);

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
