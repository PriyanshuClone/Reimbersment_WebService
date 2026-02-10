namespace Reimbersment.DTOs
{
    public class ReimbursementsHeadRequestDto
    {
        public Guid Id { get; set; }
        public string ReimbursementHeadName { get; set; } = null!;
        public string ReimbursementDisplayName { get; set; }
        public decimal MaximumReimbursableAmount { get; set; }
        public int Status { get; set; }
    }
}
