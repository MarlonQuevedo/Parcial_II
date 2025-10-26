using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using RepoDb;
using System.Linq;
using Cliente.Clases;

namespace Cliente.Repositorios
{
    public class EstudianteNotaRepository : IEstudianteNotaRepository
    {
        public async Task<IEnumerable<EstudianteNota>> GetAllAsync()
        {
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            return await conn.QueryAllAsync<EstudianteNota>();
        }

        public async Task<EstudianteNota?> GetByIdAsync(int id)
        {
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            var items = await conn.QueryAsync<EstudianteNota>(id);
            return items.FirstOrDefault();
        }

        public async Task<int> InsertAsync(EstudianteNota entidad)
        {
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            var id = await conn.InsertAsync(entidad);
            try
            {
                return Convert.ToInt32(id);
            }
            catch
            {
                // if conversion fails return 0
                return 0;
            }
        }

        public async Task<int> UpdateAsync(EstudianteNota entidad)
        {
            using var conn = Db.GetConn();
            await conn.OpenAsync();
            return await conn.UpdateAsync(entidad);
        }
    }
}
