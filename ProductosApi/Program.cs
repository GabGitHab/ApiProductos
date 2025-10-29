using ProductosApi;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;



// Creamos un Dto para mapear los productos, es necesario para serializar y deserializar
// La respuesta JSON


public class Program
{
    public static async Task Main(string[] args)
    {

        string api = "https://68ffe1e9e02b16d1753f8cfe.mockapi.io/api/v1/productos";

        using HttpClient httpClient = new HttpClient();
        HttpResponseMessage respuesta = await httpClient.GetAsync(api);

        if (respuesta.IsSuccessStatusCode)
        {
            string json = await respuesta.Content.ReadAsStringAsync();
            List<ProductoDto>? productos = JsonSerializer.Deserialize<List<ProductoDto>>(json);
            Console.WriteLine($"Lista de Productos {productos!.Count}:");


            foreach (ProductoDto producto in productos)
            {
                Console.WriteLine($"ID: {producto.Id}");
                Console.WriteLine($"NombreProducto: {producto.NombreProducto}");
                Console.WriteLine($"Precio: {producto.Precio}");
                Console.WriteLine($"Fecha de Creación: {producto.CreatedAt}");
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine($"Error al obtener los productos: {respuesta.StatusCode}");
        }
        await BuscarProductoPorId(24);
        //await CrearProducto();
        //await EliminarProductoPorId(17);
        //await ActualizarProductoPorId(24);
    }
    //[HttpPost]
    public static async Task CrearProducto()
    {
        ProductoDto nuevoProducto = new ProductoDto
        {
            NombreProducto = "Mochila (by Gabriel)",
            Precio = "300",
            CreatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
        };
        string api = "https://68ffe1e9e02b16d1753f8cfe.mockapi.io/api/v1/productos";
        using HttpClient cliente = new HttpClient();


        string json = JsonSerializer.Serialize(nuevoProducto);
        StringContent contenido = new StringContent(json, Encoding.UTF8, "application/json");


        HttpResponseMessage respuesta = await cliente.PostAsync(api, contenido);

        if (respuesta.IsSuccessStatusCode)
        {
            string respuestaJson = await respuesta.Content.ReadAsStringAsync();
            ProductoDto? creado = JsonSerializer.Deserialize<ProductoDto>(respuestaJson);

            Console.WriteLine("Se Creo el producto!");
            Console.WriteLine($"ID: {creado?.Id}");
            Console.WriteLine($"Nombre: {creado?.NombreProducto}");
            Console.WriteLine($"Precio: {creado?.Precio}");
            Console.WriteLine($"Fecha: {creado?.CreatedAt}");
        }
        else
        {
            Console.WriteLine($"Error al crear el producto: {respuesta.StatusCode}");
        }
    }

    //[HttpGet("{id}")]
    public static async Task BuscarProductoPorId(int id)
    {
        string api = $"https://68ffe1e9e02b16d1753f8cfe.mockapi.io/api/v1/productos/{id}";
        using HttpClient cliente = new HttpClient();
        HttpResponseMessage respuesta = await cliente.GetAsync(api);

        if (respuesta.IsSuccessStatusCode)
        {
            string json = await respuesta.Content.ReadAsStringAsync();
            ProductoDto? producto = JsonSerializer.Deserialize<ProductoDto>(json);
            Console.WriteLine($"ID: {producto?.Id}");
            Console.WriteLine($"NombreProducto: {producto?.NombreProducto}");
            Console.WriteLine($"Precio: {producto?.Precio}");
            Console.WriteLine($"Fecha de Creación: {producto?.CreatedAt}");
        }
        else
        {
            Console.WriteLine($"Error al obtener el producto: {respuesta.StatusCode}");
        }
    }
    //[HttpDelete("{id}")]
    public static async Task EliminarProductoPorId(int id)
    {
        string api = $"https://68ffe1e9e02b16d1753f8cfe.mockapi.io/api/v1/productos/{id}";
        using HttpClient cliente = new HttpClient();
        HttpResponseMessage respuesta = await cliente.DeleteAsync(api);
        if (respuesta.IsSuccessStatusCode)
        {
            Console.WriteLine($"Se borro el producto con el id:{id}");
        }
        else
        {
            Console.WriteLine($"Error al eliminar el producto: {respuesta.StatusCode}");
        }
    }
        //[HttpPut("{id}")]
        public static async Task ActualizarProductoPorId(int id)
        {
        string api = $"https://68ffe1e9e02b16d1753f8cfe.mockapi.io/api/v1/productos/{id}";
        using HttpClient cliente = new HttpClient();
        ProductoDto productoActualizado = new ProductoDto
        {
            NombreProducto = "Mochila (By Gabriel)(Actuializado)",
            Precio = "301"
        };
        string json = JsonSerializer.Serialize(productoActualizado);
        StringContent contenido = new StringContent(json, Encoding.UTF8, "application/json");
        HttpResponseMessage respuesta = await cliente.PutAsync(api, contenido);
        if (respuesta.IsSuccessStatusCode)
        {
            string respuestaJson = await respuesta.Content.ReadAsStringAsync();
            ProductoDto? actualizado = JsonSerializer.Deserialize<ProductoDto>(respuestaJson);
            
            Console.WriteLine("Se Actualizo el producto!");
            Console.WriteLine($"ID: {actualizado?.Id}");
            Console.WriteLine($"Nombre: {actualizado?.NombreProducto}");
            Console.WriteLine($"Precio: {actualizado?.Precio}");
            
        }
        else
        {
            Console.WriteLine($"Error al actualizar el producto: {respuesta.StatusCode}");
        }

    }
}


