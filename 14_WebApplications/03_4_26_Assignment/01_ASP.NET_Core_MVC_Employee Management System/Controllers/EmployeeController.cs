using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Employee
        public async Task<IActionResult> Index(string searchName, string filterDepartment, string sortOrder, DateTime? startDate, DateTime? endDate)
        {
            var employeesQuery = _context.Employees.AsQueryable();

            // LINQ: Search by Name
            if (!string.IsNullOrEmpty(searchName))
            {
                employeesQuery = employeesQuery.Where(e => e.Name.Contains(searchName));
            }

            // LINQ: Filter by Department
            if (!string.IsNullOrEmpty(filterDepartment))
            {
                employeesQuery = employeesQuery.Where(e => e.Department == filterDepartment);
            }

            // LINQ: Filter by Date Range
            if (startDate.HasValue)
            {
                employeesQuery = employeesQuery.Where(e => e.HireDate >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                employeesQuery = employeesQuery.Where(e => e.HireDate <= endDate.Value);
            }

            // LINQ: Sorting
            switch (sortOrder)
            {
                case "salary_desc":
                    employeesQuery = employeesQuery.OrderByDescending(e => e.Salary);
                    break;
                case "salary_asc":
                default:
                    employeesQuery = employeesQuery.OrderBy(e => e.Salary);
                    break;
            }

            var employees = await employeesQuery.ToListAsync();
            
            var allEmployees = await _context.Employees.ToListAsync();

            // Additional LINQ functionality stats
            var viewModel = new EmployeeDashboardViewModel
            {
                Employees = employees,
                SearchName = searchName,
                FilterDepartment = filterDepartment,
                SortOrder = sortOrder,
                StartDate = startDate,
                EndDate = endDate,
                
                // LINQ Calculations on whole dataset for dashboard stats (or based on query depending on requirement - we'll do it on the whole set to see overall stats)
                TotalEmployees = allEmployees.Count(),
                AverageSalary = allEmployees.Any() ? allEmployees.Average(e => e.Salary) : 0,
                HighestPaidEmployeeName = allEmployees.Any() ? allEmployees.OrderByDescending(e => e.Salary).First().Name : "N/A",
                
                // LINQ Grouping
                EmployeeCountByDepartment = allEmployees.GroupBy(e => e.Department)
                                                        .ToDictionary(g => g.Key, g => g.Count()),
                AverageSalaryByDepartment = allEmployees.GroupBy(e => e.Department)
                                                        .ToDictionary(g => g.Key, g => g.Average(e => e.Salary))
            };

            return View(viewModel);
        }

        // GET: Employee/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Department,Salary,HireDate,JobStatus")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        // GET: Employee/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Department,Salary,HireDate,JobStatus")] Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        // GET: Employee/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }
    }
}
