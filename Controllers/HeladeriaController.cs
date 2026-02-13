using Microsoft.AspNetCore.Mvc;
using Heladeria.Interfaces;
using Heladeria.Services;
using System.Collections.Generic;

// =====================================================
// PRINCIPIO D - Dependency Inversion
// "Depende de interfaces, no de clases concretas"
//
// El controller no conoce CatalogoHelados directamente.
// Solo conoce ICatalogoProductos (la interfaz).
// Si mañana cambiamos el catálogo por uno que lee
// desde una base de datos, este archivo NO se toca.
// =====================================================

namespace Heladeria.Controllers
{
    public class HeladeriaController : Controller
    {
        // Usamos interfaces, NO clases concretas
        private readonly ICatalogoProductos _catalogo;
        private readonly ICalculadoraPrecio _calculadora;

        public HeladeriaController()
        {
            // D: aquí asignamos la implementación concreta
            // pero el resto del código solo ve la interfaz
            _catalogo    = new CatalogoHelados();
            _calculadora = new CalculadoraPrecio();
        }

        // GET: /Heladeria
        public IActionResult Index()
        {
            var productos = _catalogo.ObtenerTodos();
            return View(productos);
        }

        // POST: /Heladeria/Agregar
        [HttpPost]
        public IActionResult Agregar(int numero, int cantidad)
        {
            var carrito  = ObtenerCarrito();
            var producto = _catalogo.ObtenerPorNumero(numero);

            if (producto != null && cantidad > 0)
            {
                // D: calculadora recibe IProducto (interfaz)
                // no sabe si es chocolate o exótico, funciona igual
                decimal subtotal = _calculadora.CalcularSubtotal(producto, cantidad);

                carrito.Add(new ItemCarrito
                {
                    Numero   = producto.Numero,
                    Nombre   = producto.Nombre,
                    Precio   = producto.Precio,
                    Cantidad = cantidad,
                    Subtotal = subtotal
                });

                GuardarCarrito(carrito);
            }

            return RedirectToAction("Index");
        }

        // GET: /Heladeria/Resumen
        public IActionResult Resumen()
        {
            var carrito = ObtenerCarrito();
            return View(carrito);
        }

        // POST: /Heladeria/Limpiar
        [HttpPost]
        public IActionResult Limpiar()
        {
            HttpContext.Session.Remove("carrito");
            return RedirectToAction("Index");
        }

        private List<ItemCarrito> ObtenerCarrito()
        {
            var json = HttpContext.Session.GetString("carrito");
            if (string.IsNullOrEmpty(json)) return new List<ItemCarrito>();
            return System.Text.Json.JsonSerializer.Deserialize<List<ItemCarrito>>(json);
        }

        private void GuardarCarrito(List<ItemCarrito> carrito)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(carrito);
            HttpContext.Session.SetString("carrito", json);
        }
    }

    public class ItemCarrito
    {
        public int     Numero   { get; set; }
        public string  Nombre   { get; set; }
        public decimal Precio   { get; set; }
        public int     Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}