using ParquimetroDsin.Entities;

namespace ParquimetroDsin.Repository
{
    public interface IVagaRepository
    {
        public IEnumerable<Vaga> GetAll();
        public Vaga GetById(int id);
        public void Add(Vaga vaga);
        public void Update(Vaga vaga);
        public void Delete(int id);
        public void SaveChanges();
    }
}

