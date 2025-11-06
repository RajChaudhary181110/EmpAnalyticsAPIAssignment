using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using static EmpAnalyticsAPIAssignment.Model.ComonCls;
using Dapper;

namespace EmpAnalyticsAPIAssignment.Controllers
{
    //[ApiController]
    //[Route("api/[controller]")]
    public class EmployeesAnalyticsAPI : Controller
    {
        private readonly string _configurationstring;

        public EmployeesAnalyticsAPI(IConfiguration connection)
        {
            _configurationstring = connection.GetConnectionString("Dbconnection");
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_configurationstring);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Route("api/analytics/department-salary")]
        public IActionResult GetDepartmentAnalytics()
        {
            try
            {

                using (var con = CreateConnection())
                {
                    var departments = con.Query<Department>("select department_id,department_name from Department").ToList();
                    var employees = con.Query<Employee>("select employee_id,EmpName,MobileNo,hire_date,department_id from Employee").ToList();
                    var salaries = con.Query<Salary>("select salary_id,employee_id,amount from Salary").ToList();

                    var analytics = (from d in departments
                                     join e in employees on d.department_id equals e.department_id
                                     join s in salaries on e.employee_id equals s.employee_id
                                     group new { e, s } by d.department_name into g
                                     orderby g.Key
                                     select new DepartmentAnalytics
                                     {
                                         DepartmentName = g.Key,
                                         HighestSalary = g.Max(x => x.s.amount),
                                         LowestSalary = g.Min(x => x.s.amount),
                                         EmployeeCount = g.Select(x => x.e.employee_id).Distinct().Count()
                                     }).ToList();

                    return Ok(analytics);
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("api/analytics/average-salary")]
        public IActionResult GetAverageSalaryAnalytics()
        {
            try
            {
                using (var con = CreateConnection())
                {
                    var salaries = con.Query<Salary>("select salary_id,employee_id,amount from Salary").ToList();

                    var averageSalary = salaries.Average(s => s.amount);

                    return Ok(new { AverageSalary = averageSalary });
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("api/analytics/top-department")]
        public IActionResult GetTopDepartmentAnalytics()
        {
            try
            {
                using (var con = CreateConnection())
                {
                    var departments = con.Query<Department>("select department_id,department_name from Department").ToList();
                    var employees = con.Query<Employee>("select employee_id,EmpName,MobileNo,hire_date,department_id from Employee").ToList();
                    var salaries = con.Query<Salary>("select salary_id,employee_id,amount from Salary").ToList();

                    var analytics = (from d in departments
                                     join e in employees on d.department_id equals e.department_id
                                     join s in salaries on e.employee_id equals s.employee_id
                                     group new { e, s } by d.department_name into g
                                     select new TopDepartmentAnalytics
                                     {
                                         DepartmentName = g.Key,
                                         EmployeeCount = g.Select(x => x.e.employee_id).Distinct().Count()
                                     })
                 .OrderByDescending(x => x.EmployeeCount)
                 .FirstOrDefault();


                    return Ok(analytics);
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                return StatusCode(500, new { message = ex.Message });
            }
        }

    }
}
