namespace ParquimetroDsin.Dtos
{
    public class ComprarTicketDTO
    {
        public int UsuarioId { get; set; }
        public int VagaId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public int MinutosDesejados { get; set; }
    }
}