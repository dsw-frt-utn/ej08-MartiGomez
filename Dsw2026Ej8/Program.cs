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
            //int miNumero = 10;
            //Product miProducto = new Product { Descripcion = "Original" };
            //Problema3 p3 = new Problema3();
            //string resultado = p3.CompararCopias(miNumero, miProducto);
            //Console.WriteLine("Resultado del método: " + resultado);
            //Console.WriteLine($"Variable 'miNumero': {miNumero} (No hubo cambio.)");
            //Console.WriteLine($"Variable 'miProducto': {miProducto.Descripcion} (Hubo cambios.)");

            //PROBLEMA 4, EJEMPLO
            //Problema4 p4 = new Problema4();
            //double res1 = p4.CalcularPromedio(8, 10, 6);
            //Console.WriteLine($"Caso 1 (8, 10, 6): {res1}"); 
            //double res2 = p4.CalcularPromedio(7, null, 9);
            //Console.WriteLine($"Caso 2 (7, null, 9): {res2}");
            //double res3 = p4.CalcularPromedio(5, 50, -2);
            //Console.WriteLine($"Caso 3 (5, 50, -2): {res3}");
            //double res4 = p4.CalcularPromedio(null, null, null);
            //Console.WriteLine($"Caso 4 (null, null, null): {res4}");

            //PROBLEMA 5, EJEMPLO
            //Problema5 p5 = new Problema5();
            //Sale minorista = new RetailSale { Importe = 1000 };
            //Console.WriteLine($"Venta Minorista: {p5.ObtenerImporteFinal(minorista)}");
            //Sale mayorista = new WholesaleSale { Importe = 1000 };
            //Console.WriteLine($"Venta Mayorista: {p5.ObtenerImporteFinal(mayorista)}");

            //PROBLEMA 6, EJEMPLO
            Problema6 p6 = new Problema6();
            string ejemplo = "ab 123 x ";
            Console.WriteLine($"Original: '{ejemplo}'");
            Console.WriteLine($"Normalizado: {p6.NormalizarCodigoProducto(ejemplo)}");
            Console.WriteLine($"Prueba null: {p6.NormalizarCodigoProducto(null)}");
        }
    }
}
