using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProductosApi
{
    internal class ProductoDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("nombre")]
        public string? NombreProducto { get; set; }

        [JsonPropertyName("precio")]
        public string? Precio { get; set; }

        [JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }
    }
}
