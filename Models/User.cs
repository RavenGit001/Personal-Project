namespace MyProject.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Expenses> Expenses { get; set; } = new List<Expenses>();
        public ICollection<Income> Incomes { get; set; } = new List<Income>();
        public ICollection<UserRoleMap> UserRoles  { get; set; } = new List<UserRoleMap>();
    }
}
