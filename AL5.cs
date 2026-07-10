using System;
using System.Collections.Generic;
using System.Text;
namespace sysdll_automatas_finitos
{
    class AL5
    {
        public AL5(string cadena)
        {
            /*L₅ = {aⁿ·w | w ∈ {b,c}*, w contiene
            cantidad impar de c; n ≥ 0}*/
            char? letra;
            int indice = 0;
            int funcion = 0;
            bool lectura = true;
            bool impar = false;
            bool automata = false;
            if (cadena.Length == 0)
            {
                Console.WriteLine("La cadena vacía no es valida.\n");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            while (lectura)
            {
                if (indice < cadena.Length)
                {
                    letra = cadena[indice];
                    switch (funcion)
                    {
                        case 0:
                            switch (letra)
                            {
                                case 'a':
                                    break;
                                case 'b':
                                    funcion = 1;
                                    break;
                                case 'c':
                                    funcion = 1;
                                    impar = true;
                                    automata = true;
                                    break;
                                default:
                                    funcion = 9;
                                    break;
                            }
                            break;
                        case 1:
                            switch (letra)
                            {
                                case 'b':
                                    break;
                                case 'c':
                                    if (impar == true)
                                    {
                                        impar = false;
                                        automata = false;
                                    }
                                    else
                                    {
                                        impar = true;
                                        automata = true;
                                    }
                                    break;
                                default:
                                    funcion = 9;
                                    break;

                            }
                            break;
                        default:
                            automata = false;
                            funcion = 9;
                            break;
                    }
                    indice++;
                }
                else { lectura = false; }
            }
            if (automata == true)
            {
                Console.WriteLine($"La cadena \"{cadena}\" es valida.\n");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            else
            {
                Console.WriteLine($"La cadena \"{cadena}\" no es valida.\n");
                Console.ReadKey();
                Console.Clear();
                return;
            }
        }
    }
}
