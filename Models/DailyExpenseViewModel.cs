namespace HostelExpenseManagement.Models
{
    public class DailyExpenseViewModel
    {
        public double BreakfastAmount { get; set; }
        public int? BreakfastPaidById { get; set; }

        public double LunchAmount { get; set; }
        public int? LunchPaidById { get; set; }

        public double DinnerAmount { get; set; }
        public int? DinnerPaidById { get; set; }

        public double OtherAmount { get; set; }
        public int? OtherPaidById { get; set; }

        // Used by the Razor view to populate select lists.
        // If you have an existing User model in HostelExpenseManagement.Models, remove this nested class and
        // change the type of Users to use that model instead.
        public List<User> Users { get; set; } = new List<User>();
    }

    // Minimal User model to satisfy the view. Remove if your project already defines a User class.
    public class UserVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
