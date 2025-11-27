using ParquimetroDsin.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;          
    public string Login_Usuario { get; set; } = string.Empty; 
    public string SenhaHash { get; set; } = string.Empty;     
    public DateTime DataCadastro { get; set; } = DateTime.Now;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
}