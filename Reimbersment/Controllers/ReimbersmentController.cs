using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Reimbersment.DTOs;
using Reimbersment.Features.Commands;
using Reimbersment.Features.Queries;

namespace Reimbersment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReimbersmentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReimbersmentController(IMediator mediator) => _mediator = mediator;


        [HttpGet("GetCompany")]
        public async Task<ActionResult<IEnumerable<CompanyResponseFiledDto>>> GetCompany([FromQuery] Guid? id = null)
        {
            var result = await _mediator.Send(new GetCompaniesQuery { Id = id });

            if (id.HasValue && (result == null || !result.Any()))
                return NotFound("invalid Id");

            return Ok(result);
        }

        [HttpGet("DesignationList")]
        public async Task<IActionResult> DesignationList()
        {

            try
            {
                var result = await _mediator.Send(new GetDesignationListQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




        [HttpGet("ReimbursementMasterList")]
        public async Task<ActionResult<List<ReimburshmentMasterDto>>> ReimbursementMasterList()
        {
            var query = new GetReimbursementMasterListQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }


        [HttpGet("ReimbursementMasterById")]
        public async Task<ActionResult<ReimburshmentMasterDto>> ReimbursementMasterById(Guid GuidReimbursementsId)
        {
            var query = new GetReimbursementMasterByIdQuery
            {
                GuidReimbursementsId = GuidReimbursementsId
            };

            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("invalid Id");

            return Ok(result);
        }



        [HttpPost("CreateReimbursementMaster")]
        public async Task<IActionResult> CreateReimbursementMaster([FromBody] ReimburshmentMasterDto reimburshmentMasterDto)
        {
            if (reimburshmentMasterDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateReimbursementMasterCommand
            {
                ReimburshmentMasterDto = reimburshmentMasterDto
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccessfulTblEmployeeReimbursement)
            {
                return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpPut("ReimbursementMasterUpdate")]
        public async Task<ActionResult> ReimbursementMasterUpdate([FromBody] ReimburshmentMasterDto reimburshmentMasterDto)
        {
            var command = new UpdateReimbursementMasterCommand
            {
                ReimburshmentMasterDto = reimburshmentMasterDto
            };

            await _mediator.Send(command);
            return NoContent();
        }


        //---------------------------------------------------------

        [HttpPost("CreateReimbursementLimit")]
        public async Task<IActionResult> CreateReimbursementLimit([FromBody] ReimburshmentLimitsDto reimburshmentLimitsDto)
        {
            if (reimburshmentLimitsDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateReimbursementLimitCommand
            {
                ReimburshmentLimitsDto = reimburshmentLimitsDto
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccessfulTblEmployeeReimbursement)
            {
                return BadRequest(new EmployeeReimbursementResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ReimbursementLimitList")]
        public async Task<ActionResult<List<ReimburshmentLimitsFieldDto>>> ReimbursementLimitList()
        {
            var query = new GetReimbursementLimitListQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("ReimbursementLimitById")]
        public async Task<ActionResult<ReimburshmentLimitsFieldDto>> ReimbursementLimitById(Guid GuidReimbursementsLimitId)
        {
            var query = new GetReimbursementLimitByIdQuery
            {
                GuidReimbursementsLimitId = GuidReimbursementsLimitId
            };

            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("invalid Id");

            return Ok(result);
        }

        [HttpPut("ReimbursementLimitUpdate")]
        public async Task<ActionResult> ReimbursementLimitUpdate([FromBody] ReimburshmentLimitsupdateDto reimburshmentLimitsDto)
        {
            var command = new UpdateReimbursementLimitCommand
            {
                ReimburshmentLimitsupdateDto = reimburshmentLimitsDto
            };

            await _mediator.Send(command);
            return NoContent();
        }


        //---------------------------------------------------------------

        [HttpPost("CreateReimbursementsHead")]
        public async Task<IActionResult> CreateReimbursementsHead([FromBody] ReimbursementsHeadRequestDto reimbursementsHeadRequestDto)
        {
            if (reimbursementsHeadRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateReimbursementsHeadCommand
            {
                ReimbursementsHeadRequestDto = reimbursementsHeadRequestDto
            };

            var result = await _mediator.Send(command);

            if (!result.IsSuccessfulReimbursementsHead)
            {
                return BadRequest(new ReimbursementsHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ReimbursementsHeadList")]
        public async Task<ActionResult<List<ReimbursementsHeadRequestDto>>> ReimbursementsHeadList()
        {
            var query = new GetReimbursementsHeadListQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("ReimbursementsHeadById")]
        public async Task<ActionResult<ReimbursementsHeadRequestDto>> ReimbursementsHeadById(Guid GuidReimbursementsHeadId)
        {
            var query = new GetReimbursementsHeadByIdQuery
            {
                GuidReimbursementsHeadId = GuidReimbursementsHeadId
            };

            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound("invalid Id");

            return Ok(result);
        }

        [HttpPut("ReimbursementsHeadUpdate")]
        public async Task<ActionResult> ReimbursementsHeadUpdate([FromBody] ReimbursementsHeadRequestDto reimbursementsHeadRequestDto)
        {
            var command = new UpdateReimbursementsHeadCommand
            {
                ReimbursementsHeadRequestDto = reimbursementsHeadRequestDto
            };

            await _mediator.Send(command);
            return NoContent();
        }





        // Get Reimbursement Requests by ManagerId------------------------------------------


        [HttpGet("GetByManagerId")]
        public async Task<IActionResult> GetByManagerId(Guid managerId)
        {
            if (managerId == Guid.Empty)
                return BadRequest("Invalid ManagerId");

            var query = new GetReimbursementRequestsByManagerIdQuery
            {
                ManagerId = managerId
            };

            var reimbursementRequests = await _mediator.Send(query);

            if (reimbursementRequests == null || !reimbursementRequests.Any())
                return NotFound("No Reimbursement Requests found for this Manager.");

            return Ok(reimbursementRequests);
        }





    }
}
