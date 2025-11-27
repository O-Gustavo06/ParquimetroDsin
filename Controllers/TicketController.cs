using Microsoft.AspNetCore.Mvc;
using ParquimetroDsin.Dtos; 
using ParquimetroDsin.Interface;

namespace ParquimetroDsin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpPost]
        public ActionResult Post([FromBody] CriarTicketDTO dto)
        {
            return Ok(_ticketService.CriarTicket(dto));
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] EditarTicketDTO dto)
        {
            return Ok(_ticketService.EditarTicket(id, dto));
        }

        [HttpGet]
        public ActionResult Get()
            => Ok(_ticketService.ListaTickets());

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _ticketService.ExcluirTicket(id);
            return NoContent();
        }
    }
}