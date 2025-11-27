using ParquimetroDsin.Context;
using ParquimetroDsin.Entities;
using Microsoft.EntityFrameworkCore;

namespace ParquimetroDsin.Repository
{
    public class VagaRepository : IVagaRepository
    {
        private readonly BaseContext _context;

        public VagaRepository(BaseContext context)
        {
            _context = context;
        }

        public IEnumerable<Vaga> GetAll()

            => _context.Vagas.AsNoTracking().ToList();

        public Vaga GetById(int id)
            => _context.Vagas.FirstOrDefault(vaga => vaga.Id == id);

        public void Add(Vaga vaga)
            => _context.Vagas.Add(vaga);

        public void Update(Vaga vaga)
           => _context.Vagas.Update(vaga);

        public void Delete(int id)
        {
            var vaga = GetById(id);
            if (vaga != null)
                _context.Vagas.Remove(vaga);
        }

        public void SaveChanges()
          => _context.SaveChanges();
    }
}
