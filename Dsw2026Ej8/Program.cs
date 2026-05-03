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
            //Problema2 p2 = new Problema2();
            //Console.WriteLine("1: " + p2.CrearResumenVenta(101, "Monitor", 2, 150000));
            //Console.WriteLine("2: " + p2.CrearResumenVenta(102, "Teclado", -5, 5000));

            //PROBLEMA 3, EJEMPLO       
            int miNumero = 10;
            Product miProducto = new Product { Descripcion = "Original" };
            Problema3 p3 = new Problema3();
            string resultado = p3.CompararCopias(miNumero, miProducto);
            Console.WriteLine("Resultado del método: " + resultado);
            Console.WriteLine($"Variable 'miNumero': {miNumero} (No hubo cambio.)");
            Console.WriteLine($"Variable 'miProducto': {miProducto.Descripcion} (Hubo cambios.)");
        }
    }
}
