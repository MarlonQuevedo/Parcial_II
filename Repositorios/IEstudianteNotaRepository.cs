using System.Collections.Generic;
using System.Threading.Tasks;
using Cliente.Clases;

namespace Cliente.Repositorios
{
    public interface IEstudianteNotaRepository
    {
        Task<IEnumerable<EstudianteNota>> GetAllAsync();
        Task<EstudianteNota?> GetByIdAsync(int id);
    Task<int> InsertAsync(EstudianteNota entidad);
        Task<int> UpdateAsync(EstudianteNota entidad);
    }
}
