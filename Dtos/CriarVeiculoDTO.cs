namespace ParquimetroDsin.Dtos
{
    public class CriarVeiculoDTO
    {
        public string Placa { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string? Modelo { get; set; }
        public string? Cor { get; set; }
    }
}