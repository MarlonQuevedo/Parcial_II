using Cliente.Repositorios;

namespace Cliente.UoW
{
    public class UnitOfWork
    {
        public IEstudianteNotaRepository Estudiantes { get; }
        public UnitOfWork() { Estudiantes = new EstudianteNotaRepository(); }
    }
}
