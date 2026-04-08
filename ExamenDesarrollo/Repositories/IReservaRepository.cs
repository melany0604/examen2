using ExamenDesarrollo.Models;

namespace ExamenDesarrollo.Repositories
{
    public interface IReservaRepository
    {
        Task<List<Reserva>> GetAll();
        Task<Reserva?> GetById(int id);
        Task Add(Reserva reserva);
        Task Save();
    }
}