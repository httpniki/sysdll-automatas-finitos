namespace sysdll_automatas_finitos
{
    class AL3
    {
        // L3 = { a^nb | n >= 0 }
        public AL3(string cadena)
        {
            int estado = 0;

            if (cadena.Length == 0)
            {
                Console.WriteLine("La cadena vacía no es valida.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            for (int i = 0; i < cadena.Length; i++)
            {
                char caracter = cadena[i];

                if (estado == 0)
                {
                    switch (caracter)
                    {
                        case 'a':
                            estado = 0;
                            break;
                        case 'b':
                            if (i != cadena.Length - 1)
                            {
                                Console.WriteLine($"La cadena \"{cadena}\" no es valida.");
                                Console.ReadKey();
                                Console.Clear();
                                return;
                            }

                            estado = 1;
                            break;
                        default:
                            Console.WriteLine($"La cadena \"{cadena}\" no es valida.");
                            Console.ReadKey();
                            Console.Clear();
                            return;
                    }

                }
            }

            if (estado != 1)
            {
                Console.WriteLine($"La cadena \"{cadena}\" no es valida, estado final: {estado}, Estado esperado: 1");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Console.WriteLine($"La cadena \"{cadena}\" es valida, estado final: {estado}");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
