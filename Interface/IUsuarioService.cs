using ParquimetroDsin.Dtos;

namespace ParquimetroDsin.Interface
{
    public interface IUsuarioService
    {
        UsuarioDTO CriarUsuario(CriarUsuarioDTO dto);
        UsuarioDTO EditarUsuario(int id, EditarUsuarioDTO dto);
        IEnumerable<UsuarioDTO> ListarUsuarios(); 
        void ExcluirUsuario(int id); 
    }
}