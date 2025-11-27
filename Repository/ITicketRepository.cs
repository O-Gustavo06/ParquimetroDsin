using ParquimetroDsin.Entities;

namespace ParquimetroDsin.Repository
{
    public interface ITicketRepository
    {
        public IEnumerable<Ticket> GetAll();
        public Ticket GetById(int id);
        public void Add(Ticket ticket);
        public void Update(Ticket ticket);
        public void Delete(int id);
        public void SaveChanges();
    }
}
