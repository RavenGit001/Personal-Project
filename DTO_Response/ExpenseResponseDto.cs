namespace MyProject.DTO_Response
{
    public class ExpenseResponseDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly? DateIncurred { get; set; }
        public string? CategoryName { get; set; }
        public string? AccountName { get; set; }
    }
}
