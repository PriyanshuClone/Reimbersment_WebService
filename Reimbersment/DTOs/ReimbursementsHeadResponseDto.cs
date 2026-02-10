namespace Reimbersment.DTOs
{
    public class ReimbursementsHeadResponseDto
    {
        public bool IsSuccessfulReimbursementsHead { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
