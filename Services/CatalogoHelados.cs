using System.Collections.Generic;
using System.Linq;
using Heladeria.Interfaces;
using Heladeria.Models;

// =====================================================
// PRINCIPIO S - Single Responsibility
// "Una clase debe hacer UNA sola cosa"
//
// Esta clase SOLO se encarga de guardar y entregar
// la lista de helados. Nada más.
// No calcula precios, no muestra nada en pantalla.
// Si el menú cambia, solo tocamos ESTE archivo.
// =====================================================

namespace Heladeria.Services
{
    public class CatalogoHelados : ICatalogoProductos
    {
        private readonly List<IProducto> _productos;

        public CatalogoHelados()
        {
            // SOLO esta clase sabe qué helados existen
            _productos = new List<IProducto>
            {
                new ProductoChocolate(1,  "Triple Chocolate",         3.99m),
                new ProductoChocolate(2,  "Dark Chocolate Raspberry", 3.99m),
                new ProductoChocolate(3,  "Nutella Swirl",            3.99m),
                new ProductoChocolate(4,  "Chocolate Brownie",        4.49m),
                new ProductoChocolate(5,  "Cookies & Cream",          4.49m),
                new ProductoExotico(6,    "Mango Tango",              4.99m),
                new ProductoExotico(7,    "Coconut Lime",             4.99m),
                new ProductoExotico(8,    "Raspberry Rose",           4.99m),
                new ProductoExotico(9,    "Pineapple Ginger",         5.49m),
                new ProductoExotico(10,   "Passionfruit Basil",       5.49m),
            };
        }

        // SOLO entrega todos los helados
        public IEnumerable<IProducto> ObtenerTodos() => _productos;

        // SOLO busca un helado por su número
        public IProducto ObtenerPorNumero(int numero)
            => _productos.FirstOrDefault(p => p.Numero == numero);
    }
}