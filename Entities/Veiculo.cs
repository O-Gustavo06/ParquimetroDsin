namespace ParquimetroDsin.Entities
{
    public class Veiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Modelo { get; set; } = null!; 
        public string Cor { get; set; } = null!;    
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
    }
}