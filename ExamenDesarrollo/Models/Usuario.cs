namespace ExamenDesarrollo.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty; // max 15
        public string Apellido { get; set; } = string.Empty; // max 20
        public int Telefono { get; set; }
        public string Rol { get; set; } = string.Empty; // max 10

        public List<Reserva> Reservas { get; set; } = new();
    }
}