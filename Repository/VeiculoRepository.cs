using ParquimetroDsin.Context;
using ParquimetroDsin.Entities;
using Microsoft.EntityFrameworkCore;

namespace ParquimetroDsin.Repository
{
    public class VeiculoRepository : IVeiculoRepository
    {
        private readonly BaseContext _context;

        public VeiculoRepository(BaseContext context) {
            _context = context;
        }

        public IEnumerable<Veiculo> GetAll() 
            => _context.Veiculos.ToList();

        public Veiculo GetById(int id)
            => _context.Veiculos.FirstOrDefault(veiculo => veiculo.Id == id);

        public void Add(Veiculo veiculo)
            => _context.Veiculos.Add(veiculo);

        public void Update(Veiculo veiculo)
            => _context.Veiculos.Update(veiculo);

        public void Delete(int id)
        {
            var veiculo = GetById(id);
            if (veiculo != null) _context.Veiculos.Remove(veiculo);
        }

        public void SaveChanges() => _context.SaveChanges();
    }
}
