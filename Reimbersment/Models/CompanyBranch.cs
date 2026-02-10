using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Reimbersment.Models
{
    public class CompanyBranch : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyBranchId")]
        public Guid Id { get; set; }
       

        [Required]
        [Column("CompanyBranchName")]
        public string CompanyBranchName  {get; set; }
   
        public int Status { get; set; }
        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }
     

    }
}
