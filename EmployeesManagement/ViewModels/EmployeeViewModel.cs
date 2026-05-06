using EmployeesManagement.Models;
using System.ComponentModel;

namespace EmployeesManagement.ViewModels
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        public string EmpNo { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}";
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }

        [DisplayName("Country Name")]
        public int? CountryId { get; set; }

        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }

        [DisplayName("Department Name")]
        public int? DepartmentId { get; set; }

        [DisplayName("Designation Name")]
        public int? DesignationId { get; set; }

        [DisplayName("Gender Name")]
        public int? GenderId { get; set; }

        [DisplayName("Employee Photo")]
        public string? Photo { get; set; }

        [DisplayName("Employment Date")]
        public DateTime? EmploymentDate { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Inactive Date")]
        public DateTime? InactiveDate { get; set; }
        public int? CauseofInactivityId { get; set; }

        [DisplayName("Termination Date")]
        public DateTime? TerminationDate { get; set; }
        public int? ReasonforterminationId { get; set; }

        [DisplayName("Bank Name")]
        public int? BankId { get; set; }

        [DisplayName("Bank Account Number")]
        public string? BankAccountNumber { get; set; }

        [DisplayName("International Bank Account No")]
        public string? IBAN { get; set; }

        [DisplayName("SWIFT Code")]
        public string? SWIFTCode { get; set; }

        [DisplayName("N.S.S.F Number")]
        public string? NSSFNO { get; set; }

        [DisplayName("NHIF Number")]
        public string? NHIF { get; set; }

        [DisplayName("Company Email Address")]
        public string? CompanyEmail { get; set; }

        [DisplayName("KRA PIN")]
        public string? KRAPIN { get; set; }

        [DisplayName("Passport No")]
        public string? PassportNo { get; set; }

        [DisplayName("Employment Terms")]
        public int? EmploymentTermsId { get; set; }

        [DisplayName("Allocated Leave Balance")]
        public Decimal? AllocatedLeaveDays { get; set; }

        [DisplayName("Leave Outstanding Balance")]
        public Decimal? LeaveOustandingBalance { get; set; }

        [DisplayName("Pay Tax")]
        public bool? PaysTax { get; set; }

        [DisplayName("Disability Type")]
        public int? DisabilityId { get; set; }

        [DisplayName("Disability Certificate")]
        public string? DisabilityCertificate { get; set; }


        public Employee Employee { get; set; }
        public List<Employee> Employees { get; set; }
    }
}
