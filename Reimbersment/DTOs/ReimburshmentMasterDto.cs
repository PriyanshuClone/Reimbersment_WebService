namespace Reimbersment.DTOs
{
    public class ReimburshmentMasterDto
    {
        public Guid ReimburshmentMasterId { get; set; }

        public string? ReimburshmentType { get; set; }

        public string? Description { get; set; }

        public int? Status { get; set; }
    }
}
