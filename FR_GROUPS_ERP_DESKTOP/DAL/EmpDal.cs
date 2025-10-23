using FR_GROUPS_ERP_DESKTOP.DB;
using FR_GROUPS_ERP_DESKTOP.MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FR_GROUPS_ERP_DESKTOP.DAL
{
    public class EmpDal
    {
        private readonly Utility utility;

        public  EmpDal()
        {
            utility = new Utility();

        }


        public List<Emp> GetAllEmployees()
        {
            var employees = new List<Emp>();

            using (var conn = utility.GetConnection())
            using (var cmd = new SqlCommand("Emp.GetAllEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
             

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(new Emp
                        {
                            EmpId = reader["emp_id"].ToString(),
                            EmpName = reader["emp_name"].ToString(),
                            EmpEmail = reader["emp_email"].ToString(),
                            EmpAddress = reader["emp_address"].ToString(),
                            EmpPhone = reader["emp_phone"].ToString(),
                            HireDate = reader["hire_date"].ToString(),
                            Department = reader["department"].ToString(),
                            JobTitle = reader["job_title"].ToString(),
                            Salary = reader["salary"].ToString(),
                            IsActive = reader["is_active"].ToString(),
                        });
                    }
                }
            }

            return employees;
        }





    }
}
