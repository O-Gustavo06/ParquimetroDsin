using ParquimetroDsin.Context;
using ParquimetroDsin.Entities;
using Microsoft.EntityFrameworkCore;

namespace ParquimetroDsin.Repository
{
    public class TicketRepository : ITicketRepository
    {
        private readonly BaseContext _context;

        public TicketRepository(BaseContext context)
        {
            _context = context;
        }

        public IEnumerable<Ticket> GetAll()

            => _context.Tickets.AsNoTracking().ToList();

        public Ticket GetById(int id)
            => _context.Tickets.FirstOrDefault(ticket => ticket.Id == id);

        public void Add(Ticket ticket)
            => _context.Tickets.Add(ticket);

        public void Update(Ticket ticket)
           => _context.Tickets.Update(ticket);

        public void Delete(int id)
        {
            var ticket = GetById(id);
            if (ticket != null)
                _context.Tickets.Remove(ticket);
        }

        public void SaveChanges()
          => _context.SaveChanges();
    }
}
