using ParquimetroDsin.Context;
using ParquimetroDsin.Entities;
using ParquimetroDsin.Interface;

namespace ParquimetroDsin.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly BaseContext _context;

        public UsuarioRepository(BaseContext context)
        {
            _context = context;
        }

        public IEnumerable<Usuario> GetAll()
        {
            return _context.Usuarios.ToList();
        }

        public Usuario GetById(int id)
        {
            return _context.Usuarios.FirstOrDefault(u => u.Id == id);
        }

        public void Add(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
        }

        public void Update(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
        }

        public void Delete(int id)
        {
            var usuario = GetById(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
