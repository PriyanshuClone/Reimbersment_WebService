namespace Reimbersment.DTOs
{
    public class EmployeeReimbursementResponseDto
    {
        public bool IsSuccessfulTblEmployeeReimbursement { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
