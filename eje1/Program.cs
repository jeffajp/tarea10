int clave;
string nombre;
int cantidad = 0;

Dictionary<int, string> productos = new Dictionary<int, string>();

Console.WriteLine("ingrese 3 claves y productos: ");
cantidad = int.Parse(Console.ReadLine());

for (int i = 0; i <= cantidad; i++)
{

    Console.WriteLine("ingrese una clave: ");
    clave = int.Parse(Console.ReadLine());
    Console.WriteLine("ingrese el nombre del producto: ");
    nombre = Console.ReadLine();
    productos.Add(clave, nombre);

    foreach (var item in productos)
    {
        Console.WriteLine("clave " + item.Key + "nombre" + item.Value);

    }
    break;
}
