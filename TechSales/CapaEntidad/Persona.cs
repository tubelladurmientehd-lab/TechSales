namespace TechSales.CapaEntidad
{
    public class Persona
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
    }
    // Aquí aplicamos Herencia
    public class Cliente : Persona
    {
        public string Correo { get; set; }
    }
}