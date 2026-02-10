using System.ComponentModel.DataAnnotations;

namespace Reimbersment.DTOs
{
    public class CompanyResponseFiledDto
    {
        public Guid CompanyId { get; set; }

        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }

        public string Companylogo { get; set; }

        public string Industry { get; set; }
        public string DateFormat { get; set; }

        [MaxLength(10)]
        public string TimeFormat { get; set; }

        [MaxLength(20)]
        public string TimeDisplayFormat { get; set; }

        [MaxLength(100)]
        public string Timezone { get; set; }

        public bool AdjustForDST { get; set; }

        public int Status { get; set; }
        public string DateFieldSeperator { get; set; }
        public DateTime? SalaryProcessDate { get; set; }
        public string? BiometricURL { get; set; }
    
    }
}
