using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reimbersment.Models
{
    public class ReimbursementsHead : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimbursementsHeadId")]
        public Guid Id { get; set; }
        public string ReimbursementHeadName { get; set; } = null!;
        public string ReimbursementDisplayName { get; set; }
        public decimal MaximumReimbursableAmount { get; set; }
        public int Status { get; set; }
    }
}
