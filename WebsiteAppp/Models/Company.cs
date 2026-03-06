using System.ComponentModel.DataAnnotations;

namespace WebsiteAppp.Models
{
    public class Company
    {
        [Key]
        public int CompanyId { get; set; }

        [Required]
        public required string Name { get; set; }

        public required string Address { get; set; }

        public required string Description { get; set; }

    }
}
