using AutoMapper;
using MediatR;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Commands
{
    public class CreateReimbursementMasterCommandHandler : IRequestHandler<CreateReimbursementMasterCommand, EmployeeReimbursementResponseDto>
    {
        private readonly IReimbersmentRepo _reimbursementRepository;
        private readonly IMapper _mapper;

        public CreateReimbursementMasterCommandHandler(
            IReimbersmentRepo reimbursementRepository,
            IMapper mapper)
        {
            _reimbursementRepository = reimbursementRepository;
            _mapper = mapper;
        }

        public async Task<EmployeeReimbursementResponseDto> Handle(
            CreateReimbursementMasterCommand request,
            CancellationToken cancellationToken)
        {
            // Service layer: map DTO → entity, call repo, build response DTO
            var tblReimbursement = _mapper.Map<ReimburshmentMaster>(request.ReimburshmentMasterDto);
            var result = await _reimbursementRepository.CreateReimbursementMasterAsync(tblReimbursement, cancellationToken);

            EmployeeReimbursementResponseDto tblemployeeReimbursementResponseDto = new EmployeeReimbursementResponseDto();
            if (result != null)
            {
                tblemployeeReimbursementResponseDto.IsSuccessfulTblEmployeeReimbursement = true;
            }
            else
            {
                tblemployeeReimbursementResponseDto.Errors = new List<string>();
            }
            return tblemployeeReimbursementResponseDto;
        }
    }
}
