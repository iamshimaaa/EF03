using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03Demo.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int age { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Address { get; set; }
        public int? DepartmentId { get; set; }
        public virtual Department department { get; set; }
    }
}
