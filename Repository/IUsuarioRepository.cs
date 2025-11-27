using ParquimetroDsin.Entities;

namespace ParquimetroDsin.Interface
{
    public interface IUsuarioRepository
    {
        IEnumerable<Usuario> GetAll();
        Usuario GetById(int id);
        void Add(Usuario usuario);
        void Update(Usuario usuario);
        void Delete(int id);
        void SaveChanges();
    }
}
