using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OneToManyAPI_Demo.Models
{
    public class Department
    {
        [Key] // Primary key
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        // Navigation property - one department has many employees
        public ICollection<Employee> Employees { get; set; }
    }
}
