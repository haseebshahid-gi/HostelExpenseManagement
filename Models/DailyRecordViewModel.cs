namespace HostelExpenseManagement.Models
{
    public class DailyRecordViewModel
    {
        public DateTime Date { get; set; }

        public double Breakfast { get; set; }
        public string? BreakfastPaidBy { get; set; }

        public double Lunch { get; set; }
        public string? LunchPaidBy { get; set; }

        public double Dinner { get; set; }
        public string? DinnerPaidBy { get; set; }

        public double Other { get; set; }
        public string? OtherPaidBy { get; set; }

        public double Total { get; set; }

        public double Share { get; set; }
    }
}
