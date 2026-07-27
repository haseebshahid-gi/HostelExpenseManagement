using HostelExpenseManagement.DataBase;
using HostelExpenseManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace HostelExpenseManagement.Controllers
{
    public class ExpenseController:Controller
    {
        private readonly Data _data;
        public ExpenseController(Data Data)
        {
            _data = Data;
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Users = _data.Users.Where(x => x.IsActive).ToList();
            return View(new DailyExpenseViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DailyExpenseViewModel models)
        {
            if (!ModelState.IsValid)
            {
                models.Users = _data.Users.Where(x => x.IsActive).ToList();
                return View(models);
            }
            var today = DateTime.Now.Date;
            AddExpense(models.BreakfastAmount, models.BreakfastPaidById, ExpenseType.Breakfast,today);
            AddExpense(models.LunchAmount, models.LunchPaidById, ExpenseType.Lunch,today);
            AddExpense(models.DinnerAmount, models.DinnerPaidById, ExpenseType.Dinner,today);
            AddExpense(models.OtherAmount, models.OtherPaidById, ExpenseType.OtherExpense, today);
            _data.SaveChanges();
            TempData["SuccessMessage"] = "Expenses added successfully!";
            return RedirectToAction(nameof(Create));
        }
        private void AddExpense(double? amount, int? paidById, ExpenseType expenseType, DateTime date)
        {
            if(amount.HasValue && amount>0 && paidById.HasValue)
            {
                Expense expense = new Expense()
                {
                    Date = date,
                    Amount = amount.Value,
                    PaidById = paidById.Value,
                    ExpenseType = expenseType
                };
                _data.Expenses.Add(expense);
            }
        }
    }
}
