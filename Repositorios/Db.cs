using Microsoft.Data.SqlClient;
using System;
using System.Configuration;
using System.IO;

namespace Cliente.Repositorios
{
    public static class Db
    {
        private static string? _workingConnectionString = null;

        public static SqlConnection GetConn()
        {
            if (_workingConnectionString == null)
            {
                _workingConnectionString = GetWorkingConnectionString();
            }
            return new SqlConnection(_workingConnectionString);
        }

        private static string GetWorkingConnectionString()
        {
            var candidates = new[] {
                "Server=DESKTOP-MK64MQI\\SQLEXPRESS;Database=notas;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3;",
                "Server=(localdb)\\MSSQLLocalDB;Database=notas;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;",
                "Server=localhost;Database=notas;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;",
                "Server=localhost\\SQLEXPRESS;Database=notas;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;"
            };

            foreach (var connStr in candidates)
            {
                try
                {
                    using var conn = new SqlConnection(connStr);
                    conn.Open();
                    return connStr;
                }
                catch (Exception ex)
                {
                    try 
                    { 
                        File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cliente-error.log"), 
                            $"[{DateTime.UtcNow:u}] Intento conectar con '{connStr}' falló: {ex.Message}\r\n"); 
                    } 
                    catch { }
                }
            }

            try
            {
                return ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            }
            catch
            {
                throw new InvalidOperationException("No se pudo establecer conexión con ninguna instancia de SQL Server disponible.");
            }
        }
    }
}
