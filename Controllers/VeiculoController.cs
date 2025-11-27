using Microsoft.AspNetCore.Mvc;
using ParquimetroDsin.Interface;
using ParquimetroDsin.Dtos;

namespace ParquimetroDsin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeiculoController : ControllerBase
    {
        private readonly IVeiculoService _service;
        public VeiculoController(IVeiculoService service) => _service = service;

        [HttpPost]
        public IActionResult Criar([FromBody] CriarVeiculoDTO dto)
        {
            try { return Ok(_service.CriarVeiculo(dto)); }
            catch (Exception ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpGet]
        public IActionResult Listar() => Ok(_service.ListarVeiculos());

        [HttpPut("{id}")]
        public IActionResult Editar(int id, [FromBody] EditarVeiculoDTO dto)
        {
            try { return Ok(_service.EditarVeiculo(id, dto)); }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (Exception ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            try { _service.ExcluirVeiculo(id); return NoContent(); }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
        }
    }
}