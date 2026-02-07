namespace MyProject.DTOs
{
    public class IncomeDto
    {
        public string Source { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly? DateReceived { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public int? CategoryId { get; set; }
        public int? AccountId { get; set; }
    }
}
