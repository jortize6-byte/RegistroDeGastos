namespace RegistroDeGastos
{
    internal class Program
    {
        private const string V = "2";

        static void Main(string[] args)
        {
            List<string> descripciones = new List<string>();
            List<decimal> montos = new List<decimal>();
            string opcion;
            do
            {
                Console.WriteLine("===Registro de gastos===");
                Console.WriteLine("1. Agregar gasto");
                Console.WriteLine("2. Listar gastos");
                Console.WriteLine("3. Buscar gasto");
                Console.WriteLine("4. Salir");
                Console.WriteLine("Elige una opcion:");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("Descripcion:");
                        string descripcion = Console.ReadLine().Trim();
                        Console.WriteLine("Monto");
                        if (decimal.TryParse(Console.ReadLine(), out decimal monto) && monto > 0 &&
                            !string.IsNullOrWhiteSpace(descripcion))
                        {
                            descripciones.Add(descripcion);
                            montos.Add(monto);
                            Console.WriteLine("Gasto agregado");
                        }
                        else
                        {
                            Console.WriteLine("Dastos invalidos");
                        }

                        break;
                    case "2":
                        if (descripciones.Count == 0)
                        {
                            Console.WriteLine("No hay gastos.");
                            break;
                        }

                        Console.WriteLine("\n# Descripion   Monto");
                        decimal total = 0;
                        for (int i = 0; i < descripciones.Count; i++)
                        {
                            Console.WriteLine($"{i + 1,-2} {descripciones[i],-20} Q {montos[i]:N2}");
                            total += montos[i];
                        }
                        Console.WriteLine($"Total gastado: Q{total:N2}");
                        break;

                    case "3":
                        Console.WriteLine("Texto a buscar");
                        string texto = Console.ReadLine().Trim().ToUpper();
                        bool encontrado = false;
                        for (int i = 0; i < descripciones.Count; i++)
                        {
                            if (descripciones[i].ToUpper().Contains(texto))
                            {
                                Console.WriteLine($"- {descripciones[i]} (Q {montos[i]:N2}");
                                encontrado = true;
                            }
                        }
                        if (!encontrado)
                        {
                            Console.WriteLine("Sin coincidencias.");
                        }
                        break ;

                    case "4":
                        Console.WriteLine("Salir");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida. Las opciones validas son 1, 2, 3 o 4.");
                        break;
                }
            } while (opcion != "4");
        }
    }
}


