using ParquimetroDsin.Dtos;
using ParquimetroDsin.Entities;
using ParquimetroDsin.Interface;

namespace ParquimetroDsin.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public UsuarioDTO CriarUsuario(CriarUsuarioDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("Nome é obrigatório");

            if (string.IsNullOrWhiteSpace(dto.Login_Usuario))
                throw new ArgumentException("Login é obrigatório");

            if (string.IsNullOrWhiteSpace(dto.Senha) || dto.Senha.Length < 4)
                throw new ArgumentException("Senha deve ter pelo menos 4 caracteres");

            var loginExiste = _repository.GetAll()
                .Any(u => u.Login_Usuario.ToLower() == dto.Login_Usuario.ToLower());

            if (loginExiste)
                throw new InvalidOperationException("Este login já está sendo usado");

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Login_Usuario = dto.Login_Usuario.Trim(),
                SenhaHash = dto.Senha,                   
                DataCadastro = DateTime.Now
            };

            _repository.Add(usuario);
            _repository.SaveChanges();

            return new UsuarioDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Login_Usuario = usuario.Login_Usuario
            };
        }

        public UsuarioDTO EditarUsuario(int id, EditarUsuarioDTO dto)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<UsuarioDTO> ListarUsuarios()
        {
            throw new NotImplementedException();
        }

        public void ExcluirUsuario(int id)
        {
            throw new NotImplementedException();
        }
    }
}