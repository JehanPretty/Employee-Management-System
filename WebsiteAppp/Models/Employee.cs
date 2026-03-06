
using System.ComponentModel.DataAnnotations;

namespace WebsiteAppp.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required string Email { get; set; }

        public required string PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        public required DateTime DateOfBirth { get; set; }

        public int? PositionId { get; set; }

        public int? CompanyId { get; set; }

        public virtual Position? Position { get; set; }

        public virtual Company? Company { get; set; }

    }
}
