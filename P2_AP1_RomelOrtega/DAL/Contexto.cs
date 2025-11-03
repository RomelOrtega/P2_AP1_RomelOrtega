using Microsoft.EntityFrameworkCore;
using P2_AP1_RomelOrtega.Components.Registro;
using P2_AP1_RomelOrtega.Models;

namespace P2_AP1_RomelOrtega.DAL;
public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }
    public DbSet<Pedidos> Pedidos { get; set; }
    public DbSet<PedidosDetalle> PedidosDetalle { get; set; }
    public DbSet<Componente> Componentes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Componente>().HasData(
            new Componente
            {
                ComponenteId = 1,
                Descripcion = "Memoria 4GB",
                Precio = 1580m,
                Existencia = 1
            },
            new Componente
            {
                ComponenteId = 2,
                Descripcion = "Disco SSD 120MB",
                Precio = 4200m,
                Existencia = 8
            },
            new Componente
            {
                ComponenteId = 3,
                Descripcion = "Tarjeta de Video",
                Precio = 10000m,
                Existencia = 4
            }
        );
        base.OnModelCreating(modelBuilder);
    }
}
