namespace Reimbersment.DTOs
{
    public class DesignationDto
    {
        public Guid Id { get; set; }
        public string DesignationName { get; set; } = null!;
        public int Status { get; set; }
    }
}
