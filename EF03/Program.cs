using EF03Demo.Context;
using Microsoft.EntityFrameworkCore;

namespace EF03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using DBContext context = new DBContext();

            var employee = context.Employees.FirstOrDefault(x => x.Id == 3);
            if(employee is not null)
            {
                Console.WriteLine($"Id => {employee.Id}, Name => {employee.Name}, DeptName => {employee.department?.Name}");
                var Department = context.departments.FirstOrDefault(x => x.Id == employee.DepartmentId);
                Console.WriteLine($" DeptName => {employee.department?.Name}");

                var emplyee = context.Employees.Include(x => x.department).ThenInclude(x => x.Empolyees).FirstOrDefault(x => x.Id == 3);               
            }

            var employee2 = context.Employees.FirstOrDefault(x => x.Id == 3);

            if (employee2 is not null)
            {
                context.Entry(employee2).Reference(x => x.department).Load();
                Console.WriteLine($"Id => {employee2.Id}, Name => {employee2.Name}, DeptName => {employee2.department?.Name}");
            }

            var employee3 = context.Employees.FirstOrDefault(x => x.Id == 3);
            if (employee3 is not null)
            {
                Console.WriteLine($"Id => {employee3.Id}, Name => {employee3.Name}, DeptName => {employee3.department?.Name}");

            }


            var Query = (from emp in context.Employees.AsNoTracking()
                        join department in context.departments.AsNoTracking()
                        on employee.DepartmentId equals department.Id
                        select new
                        {
                            EmloyeeName = emp.Name,
                            DepartmentName = department.Name
                        }).ToList();


            var query = context.Employees.Join(context.departments,
                                              employee => employee.DepartmentId,
                                              department => department.Id,
                                              (employee, department) => new
                                              {
                                                  EmloyeeName = employee.Name,
                                                  DepartmentName = department.Name
                                              });

            foreach(var result in Query)
            {
                Console.WriteLine($"{result.EmloyeeName} {result.DepartmentName}");
            }
        }
    }
}
