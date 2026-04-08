namespace ExamenDesarrollo.Models.DTOs
{
    public class CrearReservaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int UsuarioId { get; set; }
    }
}