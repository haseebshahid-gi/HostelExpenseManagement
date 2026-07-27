using HostelExpenseManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HostelExpenseManagement.DataBase
{
    public class Data:DbContext
    {
        public Data(DbContextOptions<Data> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Expense> Expenses { get; set; }
    }
}
