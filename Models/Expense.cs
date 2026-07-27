using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelExpenseManagement.Models
{
    public class Expense
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required]
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public ExpenseType ExpenseType { get; set; }

        public double Amount { get; set; }

        public int PaidById { get; set; }

        public User PaidBy { get; set; }

    }
}
