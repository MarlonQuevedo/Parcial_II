using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
namespace Cliente
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			try
			{
				EnsureDatabaseAndTables();
			}
			catch (Exception ex)
			{
				try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cliente-error.log"), $"[{DateTime.UtcNow:u}] Error en EnsureDatabase: {ex}\r\n"); } catch { }
			}
			try
			{
				Application.Run(new Formularios.frmRegistrarNota());
			}
			catch (Exception ex)
			{
				try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cliente-error.log"), $"[{DateTime.UtcNow:u}] Excepción en Main: {ex}\r\n"); } catch { }
				try { System.Threading.Thread.Sleep(2000); } catch { }
			}
		}

		private static void EnsureDatabaseAndTables()
		{
			var masters = new[] {
				"Server=DESKTOP-MK64MQI\\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3;",
				"Server=(localdb)\\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;",
				"Server=localhost;Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;",
				"Server=localhost\\SQLEXPRESS;Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;"
			};

			string workingMaster = null;
			foreach (var m in masters)
			{
				try
				{
					using var conn = new SqlConnection(m);
					conn.Open();
					workingMaster = m;
					break;
				}
				catch (Exception ex)
				{
					try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cliente-error.log"), $"[{DateTime.UtcNow:u}] Intento conectar con master '{m}' falló: {ex.Message}\r\n"); } catch { }
				}
			}

			if (workingMaster == null)
			{
				var msg = "No se encontró una instancia de SQL Server o LocalDB. Instala LocalDB o SQL Server y reintenta.";
				try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cliente-error.log"), $"[{DateTime.UtcNow:u}] {msg}\r\n"); } catch { }
				System.Windows.Forms.MessageBox.Show(msg, "Error de conexión", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
				return;
			}

			using (var conn = new SqlConnection(workingMaster))
			{
				conn.Open();
				using var cmd = conn.CreateCommand();
				cmd.CommandText = "IF DB_ID('notas') IS NULL BEGIN CREATE DATABASE notas; END";
				cmd.ExecuteNonQuery();
			}

			var notasConn = workingMaster.Replace("Database=master", "Database=notas");
			using (var conn = new SqlConnection(notasConn))
			{
				conn.Open();

				using (var cmd = conn.CreateCommand())
				{
					cmd.CommandText = @"
IF OBJECT_ID('dbo.EstudianteNota','U') IS NOT NULL DROP TABLE dbo.EstudianteNota;

CREATE TABLE dbo.EstudianteNota(
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Codigo VARCHAR(20) NOT NULL UNIQUE,
	Nombre VARCHAR(80) NOT NULL,
	Apellido VARCHAR(80) NOT NULL DEFAULT(''),
	Laboratorio DECIMAL(4,2) NOT NULL,
	Parcial DECIMAL(4,2) NOT NULL,
	Asistencia DECIMAL(4,2) NOT NULL,
	NotaFinal AS (ROUND((Laboratorio*0.5)+(Parcial*0.4)+(Asistencia*0.1),2)) PERSISTED,
	FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_EstN_FC DEFAULT SYSUTCDATETIME(),
	FechaEdicion DATETIME2(0) NULL,
	CONSTRAINT CK_EstN_Rangos CHECK(
		Laboratorio BETWEEN 0 AND 10 AND
		Parcial BETWEEN 0 AND 10 AND
		Asistencia BETWEEN 0 AND 10
	)
);";
					cmd.ExecuteNonQuery();
				}

				using (var cmdDropTrig = conn.CreateCommand())
				{
					cmdDropTrig.CommandText = "IF OBJECT_ID('dbo.trg_EstudianteNota_Upper','TR') IS NOT NULL DROP TRIGGER dbo.trg_EstudianteNota_Upper;";
					cmdDropTrig.ExecuteNonQuery();
				}

				using (var cmdCreateTrig = conn.CreateCommand())
				{
					cmdCreateTrig.CommandText = @"CREATE TRIGGER dbo.trg_EstudianteNota_Upper
ON dbo.EstudianteNota AFTER INSERT, UPDATE
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE E
		 SET Codigo=UPPER(I.Codigo),
				 Nombre=UPPER(I.Nombre),
				 Apellido=UPPER(I.Apellido),
				 FechaEdicion=SYSUTCDATETIME()
	FROM dbo.EstudianteNota E
	JOIN inserted I ON E.Id=I.Id;
END;";
					cmdCreateTrig.ExecuteNonQuery();
				}
			}
		}
	}
}
