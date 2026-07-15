using System.ComponentModel.DataAnnotations;

namespace TrelloClone.Models
{
    public class Column
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string? Name { get; set; }
        public int Order {  get; set; }
        public int BoardId { get; set; }
        public Board? Board { get; set; }
        public List<Card> Cards { get; set; } = new();
    }
}
