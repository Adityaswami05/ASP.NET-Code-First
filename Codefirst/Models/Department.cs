using System.ComponentModel.DataAnnotations;

namespace Codefirst.Models
{
    public class Department
    {
        [Key]
        public int DeptNo { get; set; }

        [Required]
        [StringLength(50)]
        public string DeptName { get; set; } = string.Empty;

        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }
}