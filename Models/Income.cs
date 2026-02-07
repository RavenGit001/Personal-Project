using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyProject.Models
{
    public class Income
    {
        public int Id { get; set; }
        public string Source { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
        public DateOnly? DateReceived { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public int? UserId { get; set; }
        public User? User { get; set; }

        // Category and Account relationships
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public int? AccountId { get; set; }
        public Account? Account { get; set; }

       

    }
}
