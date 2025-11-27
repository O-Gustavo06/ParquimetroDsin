using ParquimetroDsin.Entities;

namespace ParquimetroDsin.Dtos
{
    public class TicketDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int VagaId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraValidade { get; set; }
        public TimeSpan? TempoRestante => HoraValidade > DateTime.Now
            ? HoraValidade - DateTime.Now
            : TimeSpan.Zero;
        public decimal ValorPago { get; set; }
        public bool EstaVencido => HoraValidade <= DateTime.Now;

        public TicketDTO(Ticket ticket, string placa)
        {
            Id = ticket.Id;
            UsuarioId = ticket.UsuarioId;
            VagaId = ticket.VagaId;
            Placa = placa;
            HoraEntrada = ticket.HoraEntrada;
            HoraValidade = ticket.HoraSaida;
            ValorPago = ticket.ValorPago;
        }
    }
}