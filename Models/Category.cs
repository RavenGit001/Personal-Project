using System.Text.Json.Serialization;
namespace MyProject.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public string Type { get; set; } = string.Empty;
        public int  UserId { get; set; }

        [JsonIgnore]
        public User User { get; set; } = null!;

        [JsonIgnore]
        public ICollection<Expenses> Expenses { get; set; } = new List<Expenses>();

        [JsonIgnore]
        public ICollection<Income> Incomes { get; set; } = new List<Income>();
    }
}
