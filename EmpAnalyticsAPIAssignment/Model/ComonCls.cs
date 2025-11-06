namespace EmpAnalyticsAPIAssignment.Model
{
    public class ComonCls
    {
        public class Department
        {
            public int department_id { get; set; }
            public string department_name { get; set; }
        }

        public class Employee
        {
            public int employee_id { get; set; }
            public string EmpName { get; set; }
            public string MobileNo { get; set; }
            public DateTime hire_date { get; set; }
            public int department_id { get; set; }           
        }

        public class Salary
        {
            public int salary_id { get; set; }
            public int employee_id { get; set; }
            public decimal amount { get; set; }
        }

        public class DepartmentAnalytics
        {
            public string DepartmentName { get; set; }
            public decimal HighestSalary { get; set; }
            public decimal LowestSalary { get; set; }
            public int EmployeeCount { get; set; }
        }
        public class TopDepartmentAnalytics
        {
            public string DepartmentName { get; set; }   
            public int EmployeeCount { get; set; }
        }
        public class AverageSalaryAnalytics
        {
            //public string DepartmentName { get; set; }
            //public int EmployeeCount { get; set; }
            public decimal AverageSalary { get; set; }
        }

    }
}
