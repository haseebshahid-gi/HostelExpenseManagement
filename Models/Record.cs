using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostelExpenseManagement.Models
{
    public class Record
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required]

        public int Id { get; set; }
        [Required]
        public DateTime Date {  get; set; }
        public int Breakfast { get; set; }
        public int Dinner { get; set; }
        public string Paidby { get; set; }
        public int TotalofDay { get; set; }
        public double Divider { get; set; }
        public int Status { get; set; }


    }
}
