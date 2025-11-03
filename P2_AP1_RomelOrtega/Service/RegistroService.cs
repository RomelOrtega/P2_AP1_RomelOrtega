using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P2_AP1_RomelOrtega.DAL;
using P2_AP1_RomelOrtega.Models;

namespace P2_AP1_RomelOrtega.Service
{
    public class RegistroService(IDbContextFactory<Contexto> DbFactory)
    {
        
        //public async Task<List<Pedidos>> Listar(Expression<Func<Pedidos, bool>> criterio)
        //{
        //    await using var contexto = await DbFactory.CreateDbContextAsync();
        //    return await contexto.Registro
        //        .AsNoTracking()
        //        .Where(criterio)
        //        .ToListAsync();
        //}
    }
}
