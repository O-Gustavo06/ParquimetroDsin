using ParquimetroDsin.Entities;

namespace ParquimetroDsin.Repository
{
    public interface IVeiculoRepository
    {
        public IEnumerable<Veiculo> GetAll();
        public Veiculo GetById(int id);
        public void Add(Veiculo veiculo);
        public void Update(Veiculo veiculo);
        public void Delete(int id);
        public void SaveChanges();
    }
}
