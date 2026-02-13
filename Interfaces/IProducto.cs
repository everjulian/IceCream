namespace Heladeria.Interfaces
{
    public interface IProducto
    {
        int Numero { get; }
        string Nombre { get; }
        decimal Precio { get; }
    }
}