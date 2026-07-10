namespace sysdll_automatas_finitos
{
    class Program
    {
        static void Main(string[] args)
        {
            string? cadena = "";

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("\n1. L3 = {a^nb | n >= 0}");
                Console.WriteLine("\n2. L4 = {(ab)^n * (c^p | b) | n >= 1, p >= 0}");
                Console.WriteLine("\n3. L5 = {aⁿ·w | w ∈ {b,c}*, w contiene cantidad impar de c; n ≥ 0}");
                Console.WriteLine("\n4. Salir\n");

                string? opcionElegida = Console.ReadLine();

                switch (opcionElegida)
                {
                    case null:
                        Console.Clear();
                        Console.WriteLine("La opción no puede ser nula.\n");
                        return;
                    case "1":
                        Console.Clear();
                        Console.WriteLine("------- Automata L3 = { a^nb | n >= 0 } -------");
                        Console.WriteLine("\nInserte una cadena.\n");
                        cadena = Console.ReadLine();

                        if (cadena == null)
                        {
                            Console.Clear();
                            Console.WriteLine("No hay entrada, La cadena es de valor nulo.\n");
                            return;
                        }

                        Automatas.AL3(cadena);
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("------- Automata L4 = { (ab)^n * (c^p | b) | n >= 1, p >= 0 } -------");
                        Console.WriteLine("\nInserte una cadena.\n");
                        cadena = Console.ReadLine();

                        if (cadena == null)
                        {
                            Console.Clear();
                            Console.WriteLine("No hay entrada, La cadena es de valor nulo.\n");
                            return;
                        }

                        Automatas.AL4(cadena);
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("------- Automata L5 = L₅ = {aⁿ·w | w ∈ {b,c}*, w contiene cantidad impar de c; n ≥ 0} -------");
                        Console.WriteLine("\nInserte una cadena.\n");
                        cadena = Console.ReadLine();

                        if (cadena == null)
                        {
                            Console.Clear();
                            Console.WriteLine("No hay entrada, La cadena es de valor nulo.\n");
                            return;
                        }

                        Automatas.AL5(cadena);
                        break;
                    case "4":
                        Console.Clear();
                        System.Environment.Exit(0);
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Opción no válida.\n");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
