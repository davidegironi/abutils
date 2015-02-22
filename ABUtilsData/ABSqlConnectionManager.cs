#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Data.SqlClient;

namespace AB.Utils.Data
{
    public class ABSqlConnectionManager
    {
        /// <summary>
        /// Build a SqlConnection from a connection string
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="openConnection"></param>
        /// <returns></returns>
        public static SqlConnection MakeSqlConnection(string connectionString, bool openConnection)
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = connectionString;

            if (openConnection)
            {
                OpenSqlConnection(sqlConnection);
            }

            return sqlConnection;
        }
        public static SqlConnection MakeSqlConnection(string connectionString)
        {
            return MakeSqlConnection(connectionString, true);
        }


        /// <summary>
        /// Open a SqlConnection
        /// </summary>
        /// <param name="sqlConnection"></param>
        public static void OpenSqlConnection(SqlConnection sqlConnection)
        {
            sqlConnection.Open();
        }


        /// <summary>
        /// Close a SqlConnection
        /// </summary>
        /// <param name="sqlConnection"></param>
        public static void CloseSqlConnection(SqlConnection sqlConnection)
        {
            sqlConnection.Close();
        }
    }
}
