using System.ComponentModel.DataAnnotations;

namespace WebsiteAppp.Models
{
    public class Position
    {
        [Key]
        public int PositionId { get; set; }

        public required string Title { get; set; }

        public string Description { get; set; }

    }
}
