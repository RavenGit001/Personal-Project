namespace MyProject.DTO_Response
{
    public class IncomeResponseDto
    {
        public int Id { get; set; }
        public string Source { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly? DateReceived { get; set; }
        public string? CategoryName { get; set; }
        public string? AccountName { get; set; }
    }
}
