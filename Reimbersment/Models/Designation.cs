using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reimbersment.Models
{
    public class Designation : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DesignationId")]
        public Guid Id { get; set; }

        public string DesignationName { get; set; } = null!;
        public int Status { get; set; }
    }
}
