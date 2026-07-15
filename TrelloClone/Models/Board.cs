using System.ComponentModel.DataAnnotations;

namespace TrelloClone.Models
{
    public class Board
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string? Name { get; set; }
        public string? UserId { get; set; }
        public List<Column> Columns { get; set; } = new();
    }
}
