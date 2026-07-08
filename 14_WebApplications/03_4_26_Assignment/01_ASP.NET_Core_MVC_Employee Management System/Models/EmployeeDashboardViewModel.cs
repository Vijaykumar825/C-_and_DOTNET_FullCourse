using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public class EmployeeDashboardViewModel
    {
        public IEnumerable<Employee> Employees { get; set; }
        
        public int TotalEmployees { get; set; }
        public decimal AverageSalary { get; set; }
        public string HighestPaidEmployeeName { get; set; }
        
        // Dictionaries for grouping
        public Dictionary<string, int> EmployeeCountByDepartment { get; set; }
        public Dictionary<string, decimal> AverageSalaryByDepartment { get; set; }

        // Filter values (to keep state in form)
        public string SearchName { get; set; }
        public string FilterDepartment { get; set; }
        public string SortOrder { get; set; }
        public System.DateTime? StartDate { get; set; }
        public System.DateTime? EndDate { get; set; }
    }
}
