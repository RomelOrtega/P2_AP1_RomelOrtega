using System.ComponentModel.DataAnnotations;

namespace P2_AP1_RomelOrtega.Models;

public class Registro 
{
    [Key]
    public int RegistroId { get; set; }
    [Required(ErrorMessage = "Por favor digitar la fecha.")]
    public DateTime Fecha { get; set; } = DateTime.Now;
}
