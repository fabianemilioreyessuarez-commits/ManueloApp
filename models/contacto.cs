using System.ComponentModel.DataAnnotations;

namespace ManueloApp.Models{
public class Contacto{
    
    public required string Nombre {get; set;}
    
    public required string Apellido { get; set; }
    
    public DateTime FechaNacimiento { get; set; }
    
    [Required]
    public required string ContactoId { get; set; }
    
    public required string Telefono { get; set; }
    
    public required string Direccion{ get; set; }
    
    public int Edad => DateTime.Today.Year - FechaNacimiento.Year - (DateTime.Today.DayOfYear < FechaNacimiento.DayOfYear ? 1 : 0);
}
}