using System.ComponentModel.DataAnnotations;

namespace PROG7311_IceTask01.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Category { get; set; }

        public DateTime Date { get; set; }

        public string Location { get; set; }
    }
}