using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reimbersment.Models
{
    public class Company : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyId")]
        public Guid CompanyId { get; set; }


        [Required]
        //[MaxLength(100, ErrorMessage = "Length must be less then 100 characters")]
        public string CompanyName { get; set; }

        public string CompanyCode { get; set; }

        public string Industry { get; set; }
        public string DateFormat { get; set; }

        public string? Companylogo { get; set; }
        public string DateFieldSeperator { get; set; }

        [MaxLength(10)]
        public string TimeFormat { get; set; }

        [MaxLength(20)]
        public string TimeDisplayFormat { get; set; }

        [MaxLength(100)]
        public string Timezone { get; set; }

        public bool AdjustForDST { get; set; }
        public int Status { get; set; }


        public DateTime? SalaryProcessDate { get; set; }
        public string? BiometricURL { get; set; }

    }
}
