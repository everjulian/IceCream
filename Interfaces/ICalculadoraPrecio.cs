namespace Heladeria.Interfaces
{
    public interface ICalculadoraPrecio
    {
        decimal CalcularSubtotal(IProducto producto, int cantidad);
    }
}