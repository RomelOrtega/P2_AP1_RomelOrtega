using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P2_AP1_RomelOrtega.DAL;
using P2_AP1_RomelOrtega.Models;

namespace P2_AP1_RomelOrtega.Service
{
    public class PedidosService(IDbContextFactory<Contexto> DbFactory)
    {
        private async Task<bool> Existe(int pedidoId)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Pedidos.AnyAsync(p => p.PedidoId == pedidoId);
        }

        private async Task<bool> Insertar(Pedidos pedido)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();
            contexto.Pedidos.Add(pedido);
            await AfectarExistencia(pedido.DetallePedidos.ToArray(), TipoOperacion.Resta);
            return await contexto.SaveChangesAsync() > 0;
        }

        private async Task<bool> Modificar(Pedidos pedido)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            var anterior = await contexto.Pedidos
                .Include(p => p.DetallePedidos)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PedidoId == pedido.PedidoId);

            if (anterior != null)
            {
                await AfectarExistencia(anterior.DetallePedidos.ToArray(), TipoOperacion.Suma);
            }

            await AfectarExistencia(pedido.DetallePedidos.ToArray(), TipoOperacion.Resta);

            contexto.Update(pedido);
            return await contexto.SaveChangesAsync() > 0;
        }

        private async Task AfectarExistencia(PedidosDetalle[] detalle, TipoOperacion tipoOperacion)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            foreach (var item in detalle)
            {
                var componente = await contexto.Componentes.SingleAsync(c => c.ComponenteId == item.ComponenteId);

                if (tipoOperacion == TipoOperacion.Resta)
                    componente.Existencia -= item.Cantidad;
                else
                    componente.Existencia += item.Cantidad;
            }

            await contexto.SaveChangesAsync();
        }

        public async Task<bool> Guardar(Pedidos pedido)
        {
            if (!await Existe(pedido.PedidoId))
            {
                return await Insertar(pedido);
            }
            else
            {
                return await Modificar(pedido);
            }
        }

        public async Task<Pedidos?> Buscar(int pedidoId)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Pedidos
                .Include(p => p.DetallePedidos)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
        }

        public async Task<bool> Eliminar(int pedidoId)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();
            var pedido = await contexto.Pedidos
                .Include(p => p.DetallePedidos)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

            if (pedido == null) return false;

            await AfectarExistencia(pedido.DetallePedidos.ToArray(), TipoOperacion.Suma);

            contexto.PedidosDetalle.RemoveRange(pedido.DetallePedidos);
            contexto.Pedidos.Remove(pedido);
            var cantidad = await contexto.SaveChangesAsync();
            return cantidad > 0;
        }

        public async Task<List<Pedidos>> Listar(Expression<Func<Pedidos, bool>> criterio)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Pedidos
                .Include(p => p.DetallePedidos)
                .Where(criterio)
                .AsNoTracking()
                .ToListAsync();
        }
    }

    public enum TipoOperacion
    {
        Suma = 1,
        Resta = 2
    }
}

