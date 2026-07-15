using System.ComponentModel.DataAnnotations;

namespace TrelloClone.Models
{
    public class Card
    {
        public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string? Title { get; set; }
        [StringLength(1000)]
        public string? Description { get; set; }
        public int Order { get; set; }
        public int ColumnId { get; set; }
        public Column? Column { get; set; }
    }
}
