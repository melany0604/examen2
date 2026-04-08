using ExamenDesarrollo.Data;
using ExamenDesarrollo.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenDesarrollo.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly AppDbContext _db;

        public ReservaRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<Reserva>> GetAll()
            => _db.Reservas.Include(x => x.Usuario).ToListAsync();

        public Task<Reserva?> GetById(int id)
            => _db.Reservas.Include(x => x.Usuario)
                           .FirstOrDefaultAsync(x => x.Id == id);

        public async Task Add(Reserva reserva)
            => await _db.Reservas.AddAsync(reserva);

        public Task Save() => _db.SaveChangesAsync();
    }
}