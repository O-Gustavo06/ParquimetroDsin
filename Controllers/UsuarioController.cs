using Microsoft.AspNetCore.Mvc;
using ParquimetroDsin.Dtos;
using ParquimetroDsin.Interface;

namespace ParquimetroDsin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<UsuarioDTO>> GetUsuarios()
        {
            var usuarios = _usuarioService.ListarUsuarios();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public ActionResult<UsuarioDTO> GetUsuario(int id)
        {
            try
            {
                var usuario = _usuarioService.ListarUsuarios().FirstOrDefault(u => u.Id == id);
                if (usuario == null)
                    return NotFound();

                return Ok(usuario);
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro ao buscar usuário");
            }
        }

        [HttpPost]
        public ActionResult<UsuarioDTO> PostUsuario([FromBody] CriarUsuarioDTO dto)
        {
            if (dto == null)
                return BadRequest("Dados do usuário são obrigatórios");

            try
            {
                var usuarioCriado = _usuarioService.CriarUsuario(dto);
                return CreatedAtAction(nameof(GetUsuario), new { id = usuarioCriado.Id }, usuarioCriado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // ex: login já existe
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao criar usuário");
            }
        }

        [HttpPut("{id}")]
        public IActionResult PutUsuario(int id, [FromBody] EditarUsuarioDTO dto)
        {
            if (dto == null)
                return BadRequest("Dados inválidos");

            try
            {
                var usuarioAtualizado = _usuarioService.EditarUsuario(id, dto);
                return Ok(usuarioAtualizado);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Usuário não encontrado");
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro ao atualizar usuário");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUsuario(int id)
        {
            try
            {
                _usuarioService.ExcluirUsuario(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Usuário não encontrado");
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro ao excluir usuário");
            }
        }
    }
}