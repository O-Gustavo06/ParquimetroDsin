namespace ParquimetroDsin.Entities
{
    public class Ticket
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public int VagaId { get; internal set; }
        public Vaga Vaga { get; set; }

        public DateTime HoraEntrada { get; set; } = DateTime.Now;
        public DateTime? HoraSaida { get; set; }
        public decimal ValorPago { get; set; }

    }
}
