namespace MyProject.DTOs
{
    public class ExpensesDto
    {
        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }
        public DateTime? DateIncurred { get; set; } = DateTime.Now;
        public int? CategoryId { get; set; }
        public int? AccountId { get; set; }
    }
}

