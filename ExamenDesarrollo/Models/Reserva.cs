namespace ExamenDesarrollo.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty; // max 20

        public DateTime Fecha { get; set; }

        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public string Estado { get; set; } = "Activo";

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
    }
}