using Heladeria.Interfaces;

// =====================================================
// SOLID - S (Single Responsibility Principle)
// Esta clase tiene UNA sola tarea:
// guardar los datos base de cualquier producto.
// No calcula, no muestra, solo define atributos.
// =====================================================

// SOLID - L (Liskov Substitution Principle)
// Cualquier subclase (ProductoChocolate, ProductoExotico)
// puede usarse en lugar de ProductoBase sin romper nada.
// =====================================================

namespace Heladeria.Models
{
    public abstract class ProductoBase : IProducto
    {
        public int Numero { get; protected set; }
        public string Nombre { get; protected set; }
        public decimal Precio { get; protected set; }

        protected ProductoBase(int numero, string nombre, decimal precio)
        {
            Numero = numero;
            Nombre = nombre;
            Precio = precio;
        }

        public override string ToString() => $"{Numero}. {Nombre,-30} ${Precio}";
    }
}