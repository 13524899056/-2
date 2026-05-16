using Dapper;
using Microsoft.Data.SqlClient;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL.DB
{
    internal class SqlServerHelper
    {
       // private String connStr = "Server=(localdb)\\MSSQLLocalDB;Database=hb_hhs;Integrated Security=True;TrustServerCertificate=True;";

        private String connStr = "Server=DESKTOP-JP5BNOS;Database=hb_hhs;Integrated Security=True;TrustServerCertificate=True;";

        private SqlDataReader sqlDataReader = null;

        private static SqlServerHelper helper = null;

        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        private SqlServerHelper()
        {
            
        }
        public static SqlServerHelper getInstance()
        {
            if (helper == null)
            {
                helper = new SqlServerHelper();
            }

            return helper;
        }

        public List<T> Query<T>(String sql, DynamicParameters dynamicParams)
        {
            SqlConnection sqlConnection = new SqlConnection(connStr);
            try
            {
                
                sqlConnection.Open();
                return sqlConnection.Query<T>(sql, dynamicParams).ToList();
            }
            catch (Exception e)
            {
                logger.Error(e.Message);
                return null;
            }
            finally
            {
                sqlConnection.Close();
            }


        }

        public int add(String sql, Dictionary<String, object> dict)
        {
            SqlConnection sqlConnection = new SqlConnection(connStr);
            try
            {
                 
                sqlConnection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, sqlConnection))
                {
                    foreach (String k in dict.Keys)
                    {
                        cmd.Parameters.AddWithValue(k, dict[k]);
                    }

                    int id = (int)cmd.ExecuteScalar();
                    Console.WriteLine($"新增id:{id}");
                    return id;
                }
            }
            catch (Exception e)
            {
                logger.Error(e.Message);
                return 0;
            }
            finally
            {
                sqlConnection.Close();

            }

        }

        public int update(String sql, Dictionary<String, object> dict)
        {
            SqlConnection sqlConnection = new SqlConnection(connStr);
            try
            {
                 
                sqlConnection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, sqlConnection))
                {
                    foreach (String k in dict.Keys)
                    {
                        cmd.Parameters.AddWithValue(k, dict[k]);
                    }

                    int rows = (int)cmd.ExecuteNonQuery();
                    Console.WriteLine($"影响行数:{rows}");
                    return rows;
                }
            }
            catch (Exception e)
            {
                logger.Error(e.Message);
                return 0;
            }
            finally
            {
                sqlConnection.Close();
            }

        }
        /**
         * 查询列表
         * 需要提前写好查询语句
         */
        public List<T> query<T>(String sql)
        {
           
                SqlConnection sqlConnection = new SqlConnection(connStr);
                try
                {
                    
                    sqlConnection.Open();
                    return sqlConnection.Query<T>(sql).AsList();
                }
                catch (Exception e) {
                    logger.Error(e.Message);
                    return null; }
                finally { sqlConnection.Close(); }
            
             


        }



    }
}
