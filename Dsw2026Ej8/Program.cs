namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductHelper prueba = new ProductHelper();
            string resultado = prueba.ObtenerEtiquetaProducto(12345, "Arroz Gallo", 2500.50m);
            Console.WriteLine(resultado);

            
        }
    }
}
