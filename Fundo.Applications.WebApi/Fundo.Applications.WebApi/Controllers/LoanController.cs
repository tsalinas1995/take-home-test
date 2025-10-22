using AutoMapper;
using Fundo.Applications.Domain.Entities;
using Fundo.Applications.Domain.Services;
using Fundo.Applications.WebApi.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fundo.Applications.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;
        private readonly IApplicantService _applicantService;
        private readonly IMapper _mapper;

        public LoanController(ILoanService loanService, IMapper mapper, IApplicantService applicantService)
        {
            _loanService = loanService;
            _mapper = mapper;
            _applicantService = applicantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var loans = await _loanService.GetAllAsync(l => l.Applicant);
                var loanDtos = _mapper.Map<List<LoanDto>>(loans);
                return Ok(loanDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching loans: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var loan = _loanService.FirstOrDefault(l => l.Id == id, l => l.Applicant);
                if (loan == null) return NotFound($"Loan with id {id} not found.");

                var loanDto = _mapper.Map<LoanDto>(loan);
                return Ok(loanDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching loan: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LoanDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var existingApplicant = await _applicantService.FindByAsync(x => x.Name == dto.ApplicantName);

                Applicant applicant = existingApplicant?.FirstOrDefault();

                if (applicant == null)
                {
                    applicant = new Applicant
                    {
                        Name = dto.ApplicantName,
                        Email = dto.ApplicantName.Split(' ')[0].ToLower() + "@loan.com"
                    };
                    applicant = await _applicantService.CreateAsync(applicant);
                }

                var loan = new Loan
                {
                    Amount = dto.Amount,
                    CurrentBalance = dto.CurrentBalance,
                    Status = Enum.TryParse<LoanStatus>(dto.Status, out var status) ? status : LoanStatus.Active,
                    ApplicantId = applicant.Id
                };

                var created = await _loanService.CreateAsync(loan);

                var response = new LoanDto
                {
                    Id = created.Id,
                    Amount = created.Amount,
                    CurrentBalance = created.CurrentBalance,
                    Status = created.Status.ToString(),
                    ApplicantId = applicant.Id,
                    ApplicantName = applicant.Name
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating loan: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LoanDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var loan = await _loanService.GetByIdAsync(id);
                if (loan == null) return NotFound($"Loan with id {id} not found.");

                loan.Amount = dto.Amount;
                loan.CurrentBalance = dto.CurrentBalance;
                loan.Status = Enum.TryParse<LoanStatus>(dto.Status, out var status) ? status : loan.Status;
                loan.ApplicantId = dto.ApplicantId;

                var updated = await _loanService.UpdateAsync(loan);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating loan: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var loan = await _loanService.GetByIdAsync(id);
                if (loan == null) return NotFound($"Loan with id {id} not found.");

                await _loanService.DeleteAsync(loan);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting loan: {ex.Message}");
            }
        }

        [HttpPost("payment/{id}")]
        public async Task<IActionResult> Payment(int id)
        {
            try
            {
                var loan = _loanService.FirstOrDefault(l => l.Id == id, l => l.Applicant);
                if (loan == null) return NotFound($"Loan with id {id} not found.");

                if (loan.Amount <= 0)
                    return BadRequest("Amount must be greater than zero.");

                var payment = loan.Amount - loan.CurrentBalance;
                loan.CurrentBalance -= payment;

                await _loanService.UpdateAsync(loan);

                var updatedLoanDto = _mapper.Map<LoanDto>(loan);
                updatedLoanDto.Payment = payment;

                return Ok(updatedLoanDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error processing payment: {ex.Message}");
            }
        }
    }
}
