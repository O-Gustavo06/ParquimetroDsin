// Dtos/EditarVeiculoDTO.cs
namespace ParquimetroDsin.Dtos
{
    public class EditarVeiculoDTO
    {
        public string Placa { get; set; } = string.Empty;
        public string? Modelo { get; set; }
        public string? Cor { get; set; }
    }
}