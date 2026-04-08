using ExamenDesarrollo.Models;
using ExamenDesarrollo.Models.DTOs;
using ExamenDesarrollo.Repositories;

namespace ExamenDesarrollo.Services
{
    public class ReservaService
    {
        private readonly IReservaRepository _repo;

        public ReservaService(IReservaRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(CrearReservaDto dto)
        {
            var reservas = await _repo.GetAll();

            bool existe = reservas.Any(r =>
                r.Fecha.Date == dto.Fecha.Date &&
                r.Estado == "Activo" &&
                (dto.HoraInicio < r.HoraFin && dto.HoraFin > r.HoraInicio)
            );

            if (existe)
                throw new Exception("Ya existe una reserva en ese horario");

            var reserva = new Reserva
            {
                Nombre = dto.Nombre,
                Fecha = dto.Fecha,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin,
                UsuarioId = dto.UsuarioId,
                Estado = "Activo"
            };

            await _repo.Add(reserva);
            await _repo.Save();
        }

        public async Task Cancelar(int id)
        {
            var reserva = await _repo.GetById(id);

            if (reserva == null)
                throw new Exception("Reserva no existe");

            reserva.Estado = "Cancelado";

            await _repo.Save();
        }

        public async Task<List<Reserva>> Listar()
        {
            return await _repo.GetAll();
        }
    }
}