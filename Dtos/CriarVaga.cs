namespace ParquimetroDsin.Dtos
{
    public class CriarVagaDTO
    {
        public string Numero {  get; set; } = string.Empty;
        public bool Ocupado { get; set; } = false;
        public string Descricao { get; set; }
    }
}
