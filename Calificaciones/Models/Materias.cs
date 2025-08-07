using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Materia
{
    public int MateriaID { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }

    public List<Calificacion> Calificaciones { get; set; }
}
