using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Reimbersment.DTOs;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Features.Commands
{
    public class UpdateReimbursementMasterCommandHandler : IRequestHandler<UpdateReimbursementMasterCommand, EmployeeReimbursementResponseDto>
    {
        private readonly IReimbersmentRepo _reimbursementRepository;
        private readonly IMapper _mapper;

        public UpdateReimbursementMasterCommandHandler(
            IReimbersmentRepo reimbursementRepository,
            IMapper mapper)
        {
            _reimbursementRepository = reimbursementRepository;
            _mapper = mapper;
        }

        public async Task<EmployeeReimbursementResponseDto> Handle(
            UpdateReimbursementMasterCommand request,
            CancellationToken cancellationToken)
        {
            // Service layer: map DTO → entity, call repo, build response DTO
            ReimburshmentMaster reimburshmentMaster =
                _mapper.Map<ReimburshmentMaster>(request.ReimburshmentMasterDto);

            var result = await _reimbursementRepository.ReimbursementMasterUpdateAsync(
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
