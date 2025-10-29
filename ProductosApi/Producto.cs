using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosApi
{
    internal class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio {  get; set; }
        public DateTime CreatedAt { get; set; }


        public Producto(int id, string nombre, double precio, DateTime createdAt) 
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
            CreatedAt = createdAt;
        }

        
    }
}
