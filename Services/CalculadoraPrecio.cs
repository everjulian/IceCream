using Heladeria.Interfaces;

// =====================================================
// PRINCIPIO S - Single Responsibility
// "Una clase debe hacer UNA sola cosa"
//
// Esta clase SOLO calcula precio × cantidad.
// No sabe qué helados existen, no muestra nada.
// Eso es todo lo que hace. Nada más.
// =====================================================

// =====================================================
// PRINCIPIO D - Dependency Inversion
// "Depende de interfaces, no de clases concretas"
//
// Este método recibe IProducto (una interfaz),
// NO recibe ProductoChocolate ni ProductoExotico.
// Eso significa que funciona con CUALQUIER helado
// sin necesidad de cambiarse nunca.
// =====================================================

namespace Heladeria.Services
{
    public class CalculadoraPrecio : ICalculadoraPrecio
    {
        // Recibe IProducto (interfaz) → no importa qué tipo de helado sea
        public decimal CalcularSubtotal(IProducto producto, int cantidad)
        {
            return producto.Precio * cantidad;
        }
    }
}