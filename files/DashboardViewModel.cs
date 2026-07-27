namespace HostelExpenseManagement.Models
{
    public class DashboardViewModel
    {
        public List<DailyRecordViewModel> DailyRecords { get; set; } = new();
        public List<BalanceViewModel> Balances { get; set; } = new();
    }
}
