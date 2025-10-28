using Microsoft.EntityFrameworkCore;
using P2_AP1_RomelOrtega.Components.Registro;
using P2_AP1_RomelOrtega.Models;

namespace P2_AP1_RomelOrtega.DAL;
public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }
    public DbSet<Registro> Registro { get; set; }
}
