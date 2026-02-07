using System.ComponentModel.DataAnnotations.Schema;

namespace MyProject.Models
{
    public class Expenses
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        [Column(TypeName = "date")]
        public DateOnly? DateIncurred { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        // Category and Account relationships
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public int? AccountId { get; set; }
        public Account? Account { get; set; }   
    }
}
