using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reimbersment.Models
{
    public class Department : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DepartmentId")]
        public Guid DepartmentId { get; set; }
        [Column("DepartmentName")]
        public string DepartmentName { get; set; } = null!;
        public string DepartmentCode { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }
}
