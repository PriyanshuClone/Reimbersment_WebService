using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Commands
{
    public class UpdateReimbursementLimitCommandHandler : IRequestHandler<UpdateReimbursementLimitCommand, EmployeeReimbursementResponseDto>
    {
        private readonly IReimbersmentRepo _reimbursementLimitRepository;
        private readonly IMapper _mapper;

        public UpdateReimbursementLimitCommandHandler(
            IReimbersmentRepo reimbursementLimitRepository,
            IMapper mapper)
        {
            _reimbursementLimitRepository = reimbursementLimitRepository;
            _mapper = mapper;
        }

        public async Task<EmployeeReimbursementResponseDto> Handle(
            UpdateReimbursementLimitCommand request,
            CancellationToken cancellationToken)
        {
            ReimburshmentLimits reimburshmentMaster =
                _mapper.Map<ReimburshmentLimits>(request.ReimburshmentLimitsupdateDto);

            var result = await _reimbursementLimitRepository.ReimbursementLimitUpdateAsync(
                reimburshmentMaster, cancellationToken);

            EmployeeReimbursementResponseDto tblEmployeeReimbursementResponseDto =
                new EmployeeReimbursementResponseDto();

            if (result != null)
            {
                tblEmployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblEmployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblEmployeeReimbursementResponseDto;
        }
    }
}
