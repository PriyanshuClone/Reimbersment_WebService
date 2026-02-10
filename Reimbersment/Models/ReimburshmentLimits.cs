using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reimbersment.Models
{
    public class ReimburshmentLimits : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimburshmentLimitsId")]
        public Guid ReimburshmentLimitsId { get; set; }

        public int? LimitAmmount { get; set; }

        public Guid DesignationId { get; set; }

        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }

        public Guid ReimburshmentMasterId { get; set; }

        [ForeignKey(nameof(ReimburshmentMasterId))]
        public ReimburshmentMaster ReimburshmentMaster { get; set; }

        public int? Status { get; set; }
    }
}
