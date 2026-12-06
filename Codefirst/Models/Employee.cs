using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
namespace Codefirst.Models
{
    public class Employee
    {
        [Key]
        public int EmpNo
        {
            get; set;
        }
        [Required]
        [StringLength(50)]
        public string? EmpName
        {
            get; set;
        } = null;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Basic
        {
            get; set;
        }
        [ForeignKey("DeptNoNavigation")]
        public int DeptNo
        {
            get; set;
        }
        public virtual Department? DeptNoNavigation { get; set; } = null;
    }
}
