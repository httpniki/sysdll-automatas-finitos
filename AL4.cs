namespace sysdll_automatas_finitos
{
    class AL4
    {
        // L4 = { (ab)^n * (c^p | b) | n >= 1, p >= 0 }
        public AL4(string cadena)
        {
            int estado = 0;
            int indice = 0;
            bool terminado = false;

            if (cadena.Length == 0)
            {
                Console.WriteLine("La cadena vacía no es valida.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            while (!terminado)
            {
                char? caracter = '\0';
                if (indice < cadena.Length) caracter = cadena[indice];

                switch (estado)
                {
                    case 0:
                        if (caracter != 'a')
                        {
                            Console.WriteLine($"La cadena \"{cadena}\" no es valida.");
                            Console.ReadKey();
                            Console.Clear();
                            return;
                        }

                        estado = 1;
                        break;
                    case 1:
                        if (caracter != 'b')
                        {
                            Console.WriteLine($"La cadena \"{cadena}\" no es valida.");
                            Console.ReadKey();
                            Console.Clear();
                            return;
                        }

                        estado = 2;
                        break;
                    case 2:
                        switch (caracter)
                        {
                            case '\0':
                                terminado = true;
                                break;
                            case 'a':
                                estado = 1;
                                break;
                            case 'b':
                                estado = 3;
                                break;
                            case 'c':
                                estado = 4;
                                break;
                            default:
                                Console.WriteLine($"La cadena \"{cadena}\" no es valida.");
                                Console.ReadKey();
                                Console.Clear();
                                return;
                        }
                        break;
                    case 3:
                        if (caracter != '\0')
                        {
                            Console.WriteLine($"La cadena \"{cadena}\" no es valida.");
                            Console.ReadKey();
                            Console.Clear();
                            return;
                        }

                        terminado = true;
                        break;
                    case 4:
                        switch (caracter)
                        {
                            case '\0':
                                terminado = true;
                                break;
                            case 'c':
                                estado = 4;
                                break;
                            default:
                                Console.WriteLine($"La cadena \"{cadena}\" no es valida.");
                                Console.ReadKey();
                                Console.Clear();
                                return;
                        }
                        break;
                }

                indice += 1;
            }

            if (estado < 2 || estado > 4)
            {
                Console.WriteLine($"La cadena \"{cadena}\" no es valida, estado final: {estado}, Estado esperado: 2, 3 o 4");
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
