using FR_GROUPS_ERP_DESKTOP.DB;
using FR_GROUPS_ERP_DESKTOP.MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace FR_GROUPS_ERP_DESKTOP.DAL
{
    public class Dal
    {
        private readonly Utility utility;

        public Dal()
        {
            utility = new Utility();
        }

        public User GetLogin(string email, string passwordHash)
        {
            using (var conn = utility.GetConnection())
            using (var cmd = new SqlCommand("auth.GetUserByEmailAndPassword", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_email", email);
                cmd.Parameters.AddWithValue("@p_pass", passwordHash);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Email = reader["email"].ToString(),
                            PasswordHash = reader["password_hash"].ToString()
                        };
                    }
                }
            }

            return null; // if no user found
        }

    }
}
    