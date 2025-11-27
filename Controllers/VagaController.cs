using Microsoft.AspNetCore.Mvc;
using ParquimetroDsin.Interface;
using ParquimetroDsin.Dtos;

namespace ParquimetroDsin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VagaController : ControllerBase
    {
        private readonly IVagaService _service;
        public VagaController(IVagaService service) => _service = service;

        [HttpPost]
        public IActionResult Criar([FromBody] CriarVagaDTO dto)
        {
            try { return Ok(_service.CriarVaga(dto)); }
            catch (Exception ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpGet]
        public IActionResult Listar() => Ok(_service.ListarVagas());

        [HttpPut("{id}")]
        public IActionResult Editar(int id, [FromBody] EditarVagaDTO dto)
        {
            try { return Ok(_service.EditarVaga(id, dto)); }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (Exception ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            try { _service.ExcluirVaga(id); return NoContent(); }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
        }
    }
}