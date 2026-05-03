namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PROBLEMA 1, EJEMPLO
            //ProductHelper prueba = new ProductHelper();
            //string resultado = prueba.ObtenerEtiquetaProducto(12345, "Arroz Gallo", 2500.50m);
            //Console.WriteLine(resultado);

            //PROBLEMA 2, EJEMPLO

            Problema2 p2 = new Problema2();
            Console.WriteLine("Prueba 1: " + p2.CrearResumenVenta(101, "Monitor", 2, 150000));
            Console.WriteLine("Prueba 2: " + p2.CrearResumenVenta(102, "Teclado", -5, 5000));

        }
    }
}
