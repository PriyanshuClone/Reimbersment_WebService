using Reimbersment.Models;

namespace Reimbersment.DTOs
{
    public class ReimburshmentLimitsFieldDto
    {
        public Guid ReimburshmentLimitsId { get; set; }

        public int? LimitAmmount { get; set; }

        public Guid DesignationId { get; set; }


        public Designation Designation { get; set; }


        //public List<Guid> DesignationId { get; set; }

        //public List<string> DesignationNames { get; set; }

        public Guid ReimburshmentMasterId { get; set; }
        public ReimburshmentMaster ReimburshmentMaster { get; set; }


        public int? Status { get; set; }
    }
}
