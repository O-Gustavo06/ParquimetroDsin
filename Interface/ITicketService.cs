using ParquimetroDsin.Dtos;

namespace ParquimetroDsin.Interface
{
    public interface ITicketService
    {
        TicketDTO ComprarTicket(ComprarTicketDTO dto);
        TicketDTO? ConsultarTicket(ConsultarTicketDTO dto);
        IEnumerable<TicketDTO> ListaTickets();
        void ExcluirTicket(int id);

        TicketDTO CriarTicket(CriarTicketDTO dto);
        TicketDTO EditarTicket(int id, EditarTicketDTO dto);
    }
}