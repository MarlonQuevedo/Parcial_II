using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cliente.Clases;
using Microsoft.Data.SqlClient;

namespace Cliente.Repositorios
{
    public class EstudianteNotaRepository : IEstudianteNotaRepository
    {
        public async Task<IEnumerable<EstudianteNota>> GetAllAsync()
        {
            var list = new List<EstudianteNota>();
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Codigo, Nombre, Apellido, Laboratorio, Parcial, Asistencia, NotaFinal, FechaCreacion, FechaEdicion FROM dbo.EstudianteNota ORDER BY Id DESC";
            using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                list.Add(new EstudianteNota
                {
                    Id = r.GetInt32(0),
                    Codigo = r.GetString(1),
                    Nombre = r.GetString(2),
                    Apellido = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                    Laboratorio = r.GetDecimal(4),
                    Parcial = r.GetDecimal(5),
                    Asistencia = r.GetDecimal(6),
                    NotaFinal = r.GetDecimal(7),
                    FechaCreacion = r.GetDateTime(8),
                    FechaEdicion = r.IsDBNull(9) ? (DateTime?)null : r.GetDateTime(9)
                });
            }
            return list;
        }

        public async Task<EstudianteNota?> GetByIdAsync(int id)
        {
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Codigo, Nombre, Apellido, Laboratorio, Parcial, Asistencia, NotaFinal, FechaCreacion, FechaEdicion FROM dbo.EstudianteNota WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var r = await cmd.ExecuteReaderAsync();
            if (await r.ReadAsync())
            {
                return new EstudianteNota
                {
                    Id = r.GetInt32(0),
                    Codigo = r.GetString(1),
                    Nombre = r.GetString(2),
                    Apellido = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                    Laboratorio = r.GetDecimal(4),
                    Parcial = r.GetDecimal(5),
                    Asistencia = r.GetDecimal(6),
                    NotaFinal = r.GetDecimal(7),
                    FechaCreacion = r.GetDateTime(8),
                    FechaEdicion = r.IsDBNull(9) ? (DateTime?)null : r.GetDateTime(9)
                };
            }

            return null;
        }

        public async Task<int> InsertAsync(EstudianteNota entidad)
        {
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO dbo.EstudianteNota (Codigo, Nombre, Apellido, Laboratorio, Parcial, Asistencia)
VALUES (@codigo, @nombre, @apellido, @lab, @parcial, @asistencia);
SELECT CAST(SCOPE_IDENTITY() AS INT);
";
            cmd.Parameters.AddWithValue("@codigo", entidad.Codigo);
            cmd.Parameters.AddWithValue("@nombre", entidad.Nombre);
            cmd.Parameters.AddWithValue("@apellido", (object)entidad.Apellido ?? string.Empty);
            cmd.Parameters.AddWithValue("@lab", entidad.Laboratorio);
            cmd.Parameters.AddWithValue("@parcial", entidad.Parcial);
            cmd.Parameters.AddWithValue("@asistencia", entidad.Asistencia);

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> UpdateAsync(EstudianteNota entidad)
        {
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE dbo.EstudianteNota
SET Codigo = @codigo,
    Nombre = @nombre,
    Apellido = @apellido,
    Laboratorio = @lab,
    Parcial = @parcial,
    Asistencia = @asistencia,
    FechaEdicion = SYSUTCDATETIME()
WHERE Id = @id;
";
            cmd.Parameters.AddWithValue("@codigo", entidad.Codigo);
            cmd.Parameters.AddWithValue("@nombre", entidad.Nombre);
            cmd.Parameters.AddWithValue("@apellido", (object)entidad.Apellido ?? string.Empty);
            cmd.Parameters.AddWithValue("@lab", entidad.Laboratorio);
            cmd.Parameters.AddWithValue("@parcial", entidad.Parcial);
            cmd.Parameters.AddWithValue("@asistencia", entidad.Asistencia);
            cmd.Parameters.AddWithValue("@id", entidad.Id);

            return await cmd.ExecuteNonQueryAsync();
        }
    }
}