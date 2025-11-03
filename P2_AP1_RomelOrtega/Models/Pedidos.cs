using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P2_AP1_RomelOrtega.Models;

public class Pedidos
{
    [Key]
    public int PedidoId { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Este campo es obligatorio")]
    public string NombreCliente { get; set; } = string.Empty;

    public double Total { get; set; }

    [InverseProperty("Pedido")]
    public virtual ICollection<PedidosDetalle> DetallePedidos { get; set; } = new List<PedidosDetalle>();
}