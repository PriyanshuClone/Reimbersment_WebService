using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Reimbersment.Models
{
    public class EmployeeBasicDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeId")]
        public Guid EmployeeId { get; set; }
        [Required]


        [Column("EmployeeCode")]
        public string? EmployeeCode { get; set; }

        public string? PayCode { get; set; }
        public string? GroupLeader { get; set; }


        //public Guid? GuidUserId { get; set; }
        public Guid DesignationId { get; set; }
        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }
        [MaxLength(200)]
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public DateTime? DateOfExit { get; set; }

        public string? PostedInCity { get; set; }

        public Guid DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }

        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid? ManagerId { get; set; }

        [ForeignKey(nameof(ManagerId))]
        public virtual EmployeeBasicDetail Manager { get; set; }

        //public Guid? MinimumWagesCategoryId { get; set; }

        //[ForeignKey(nameof(MinimumWagesCategoryId))]
        //public MinimumWagesCategory? MinimumWagesCategory { get; set; }

        public byte IsOnProbation { get; set; }
    }
}
