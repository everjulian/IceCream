// =====================================================
// SOLID - O (Open/Closed Principle)
// Abierto para AGREGAR categorías nuevas,
// cerrado para MODIFICAR lo que ya funciona.
// Para nueva categoría: solo agrega una clase aquí,
// no se toca ningún otro archivo.
// =====================================================

namespace Heladeria.Models
{
    public class ProductoChocolate : ProductoBase
    {
        public ProductoChocolate(int numero, string nombre, decimal precio)
            : base(numero, nombre, precio) { }
    }

    public class ProductoExotico : ProductoBase
    {
        public ProductoExotico(int numero, string nombre, decimal precio)
            : base(numero, nombre, precio) { }
    }

    // Ejemplo OCP: nueva categoría sin tocar nada más:
    // public class ProductoSorbete : ProductoBase
    // {
    //     public ProductoSorbete(int numero, string nombre, decimal precio)
    //         : base(numero, nombre, precio) { }
    // }
}