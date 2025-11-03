using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P2_AP1_RomelOrtega.Models
{
    public class PedidosDetalle
    {
        [Key]
        public int Id { get; set; }

        public int PedidoId { get; set; }

        public int ComponenteId { get; set; }

        public int Cantidad { get; set; }

        public decimal Precio { get; set; }

        [ForeignKey("PedidoId")]
        [InverseProperty("DetallePedidos")]
        public virtual Pedidos Pedido { get; set; } = null!;

        [ForeignKey("ComponenteId")]
        public virtual Componente Componente { get; set; } = null!;
    }
}
