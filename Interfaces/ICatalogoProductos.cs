using System.Collections.Generic;

namespace Heladeria.Interfaces
{
    public interface ICatalogoProductos
    {
        IEnumerable<IProducto> ObtenerTodos();
        IProducto ObtenerPorNumero(int numero);
    }
}