using HostelExpenseManagement.DataBase;
using HostelExpenseManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelExpenseManagement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly Data datadb;
        public DashboardController(Data db)
        {
            datadb = db;
        }

        public IActionResult Index()
        {
            var activeUsers = datadb.Users.Where(x => x.IsActive).ToList(); // Get all active users
            int participantCount = activeUsers.Count; // Count the number of active participants
            var expenses = datadb.Expenses.Include(x => x.PaidBy).OrderBy(x => x.Date).ToList(); // Get all expenses with the user who paid, ordered by date
            var groupedExpenses = expenses.GroupBy(x => x.Date.Date).OrderBy(x => x.Key);

            // ---------- Daily Record table ----------
            List<DailyRecordViewModel> records = new();
            foreach (var group in groupedExpenses)
            {
                DailyRecordViewModel record = new DailyRecordViewModel();
                record.Date = group.Key;

                var breakfast = group.FirstOrDefault(x => x.ExpenseType == ExpenseType.Breakfast);
                if (breakfast != null)
                {
                    record.Breakfast = breakfast.Amount;
                    record.BreakfastPaidBy = breakfast.PaidBy.Name;
                }
                var lunch = group.FirstOrDefault(x => x.ExpenseType == ExpenseType.Lunch);
                if (lunch != null)
                {
                    record.Lunch = lunch.Amount;
                    record.LunchPaidBy = lunch.PaidBy.Name;
                }
                var dinner = group.FirstOrDefault(x => x.ExpenseType == ExpenseType.Dinner);
                if (dinner != null)
                {
                    record.Dinner = dinner.Amount;
                    record.DinnerPaidBy = dinner.PaidBy.Name;
                }
                var other = group.FirstOrDefault(x => x.ExpenseType == ExpenseType.OtherExpense);
                if (other != null)
                {
                    record.Other = other.Amount;
                    record.OtherPaidBy = other.PaidBy.Name;
                }

                // total
                record.Total = group.Sum(x => x.Amount);
                // share
                record.Share = participantCount > 0 ? record.Total / participantCount : 0;

                records.Add(record);
            }

            // ---------- Each Person Record (Balance) table ----------
            double totalExpense = expenses.Sum(x => x.Amount);
            double sharePerPerson = participantCount > 0 ? totalExpense / participantCount : 0;

            List<BalanceViewModel> balances = new();
            foreach (var user in activeUsers)
            {
                double totalPaid = expenses.Where(x => x.PaidById == user.Id).Sum(x => x.Amount);
                BalanceViewModel balance = new BalanceViewModel();
                balance.Name = user.Name;
                balance.TotalPaid = totalPaid;
                balance.Share = sharePerPerson;
                balance.Balance = totalPaid - sharePerPerson; // positive = owed money back, negative = owes money
                balances.Add(balance);
            }

            DashboardViewModel vm = new DashboardViewModel();
            vm.DailyRecords = records;
            vm.Balances = balances;

            return View(vm);
        }
    }
}
