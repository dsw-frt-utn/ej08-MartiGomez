using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Product
    {
        public string? Descripcion { get; set; } //string? le aviso a C# que Description que puede estar vacio al principio
        public void ModificarDescripcion(string nuevaDesc) => Descripcion = nuevaDesc;
    }
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copiaValor = originalValue; 
            copiaValor++; 
            
            Product copiaReferencia = product;    
            copiaReferencia.ModificarDescripcion("Copia Modificada"); 

            return $"{originalValue}-{copiaValor}-{product.Descripcion}"; 
        }
    }
}
