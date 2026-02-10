namespace Reimbersment.DTOs
{
    public class ReimburshmentLimitsDto
    {
        public Guid ReimburshmentLimitsId { get; set; }

        public int? LimitAmmount { get; set; }

        //public Guid DesignationId { get; set; }

        public List<Guid> DesignationId { get; set; }
        public Guid ReimburshmentMasterId { get; set; }

        public int? Status { get; set; }
    }

    public class ReimburshmentLimitsupdateDto
    {
        public Guid ReimburshmentLimitsId { get; set; }

        public int? LimitAmmount { get; set; }

        public Guid DesignationId { get; set; }

        public Guid ReimburshmentMasterId { get; set; }

        public int? Status { get; set; }

    }




}
