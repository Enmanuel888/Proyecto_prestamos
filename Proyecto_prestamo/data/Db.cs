
using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace SistemaPrestamos.Data
{
    public static class Db
    {
        private static readonly string cadenaConexion =
            "server=localhost;database=sistema_prestamos;uid=root;pwd=123456;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(cadenaConexion);
        }

        public static DataTable Query(string sql, params MySqlParameter[] parameters)
        {
            using (var cn = GetConnection())
            using (var cmd = new MySqlCommand(sql, cn))
            using (var da = new MySqlDataAdapter(cmd))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                var table = new DataTable();
                da.Fill(table);
                return table;
            }
        }

        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using (var cn = GetConnection())
            using (var cmd = new MySqlCommand(sql, cn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params MySqlParameter[] parameters)
        {
            using (var cn = GetConnection())
            using (var cmd = new MySqlCommand(sql, cn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                cn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static MySqlParameter P(string name, object value)
        {
            return new MySqlParameter(name, value ?? DBNull.Value);
        }
    }
}
