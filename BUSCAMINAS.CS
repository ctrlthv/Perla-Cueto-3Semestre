using System;

class Program
{
    static void Main()
    {
        int[] tams = { 5, 10, 15 };
        int[] cantidadBombas = { 1, 2, 3 };

        int intentosTotales = 0;       
        Random rnd = new Random();   

        for (int nivel = 0; nivel < 3; nivel++)
        {
            int tam = tams[nivel];
            int totalBombasNivel = cantidadBombas[nivel];
            int bombasEncontradasNivel = 0;
            int intentosNivel = 0;

            char[] tablero = new char[tam];
            char[] oculta = new char[tam];

            for (int i = 0; i < tam; i++)
            {
                tablero[i] = ' ';
                oculta[i] = '?';
            }

            int bombasColocadas = 0;
            while (bombasColocadas < totalBombasNivel)
            {
                int posicionBomba = rnd.Next(tam);
                if (tablero[posicionBomba] != '*')
                {
                    tablero[posicionBomba] = '*';
                    bombasColocadas++;
                }
            }
          //evalua posiciones tanto hacia adelante y atras
            for (int i = 0; i < tam; i++)
            {
                if (tablero[i] != '*')
                {
                    int pistas = 0;

                    if (i > 0)
                    {
                        if (tablero[i - 1] == '*')
                        {
                            pistas++;
                        }
                    }

                    if (i < tam - 1)
                    {
                        if (tablero[i + 1] == '*')
                        {
                            pistas++;
                        }
                    }

                    if (pistas > 0)
                    {
                        tablero[i] = (char)('0' + pistas);
                    }
                }
            }

            Console.WriteLine("\n NIVEL " + (nivel + 1) + " (Bombas por encontrar: " + totalBombasNivel + ") ");

            while (bombasEncontradasNivel < totalBombasNivel)
            {
                for (int i = 0; i < tam; i++)
                {
                    Console.Write("[" + oculta[i] + "]");
                }

                Console.WriteLine("\nBombas: " + bombasEncontradasNivel + "/" + totalBombasNivel);
                Console.WriteLine("Elige (1-" + tam + "): ");


                int eleccion = -1;
                bool entradaNumericaValida = true;

                try
                {
                    eleccion = int.Parse(Console.ReadLine()) - 1;
                }
                catch (FormatException)
                {
                    entradaNumericaValida = false;
                }

                if (entradaNumericaValida == false)
                {
                    Console.WriteLine("Entrada no valida. Debes ingresar un numero entero.");
                }
                else
                {
                    bool Valida = true;
                    if (eleccion < 0)
                    {
                        Valida = false;
                    }
                    if (eleccion >= tam)
                    {
                        Valida = false;
                    }
                    if (Valida)
                    {
                        if (oculta[eleccion] != '?')
                        {
                            Valida = false;
                        }
                    }

                    if (Valida == false)
                    {
                        Console.WriteLine("Opcion no valida o ya elegida.");
                    }
                    else
                    {
                        intentosNivel++;
                        intentosTotales++;
                        oculta[eleccion] = tablero[eleccion];

                        if (tablero[eleccion] == '*')
                        {
                            bombasEncontradasNivel++;                  
                            Console.WriteLine("Bomba " + bombasEncontradasNivel + " encontrada en el intento " + intentosNivel + " del nivel");
                        }
                        else if (tablero[eleccion] == ' ')
                        {
                            int izq = eleccion - 1;
                            while (izq >= 0)
                            {
                                oculta[izq] = tablero[izq];
                                if (tablero[izq] != ' ')
                                {
                                    break;
                                }
                                izq--;
                            }

                            int der = eleccion + 1;
                            while (der < tam)
                            {
                                oculta[der] = tablero[der];
                                if (tablero[der] != ' ')
                                {
                                    break;
                                }
                                der++;
                            }

                            Console.WriteLine();
                        }
                        else
                        {
                            Console.WriteLine();
                        }
                    }
                }
            }

            Console.WriteLine("\nTablero:");
            for (int i = 0; i < tam; i++)
            {
                Console.Write("[" + tablero[i] + "]");
            }
            Console.WriteLine();
            Console.WriteLine("Intentos en el Nivel " + (nivel + 1) + ": " + intentosNivel);
        }

        Console.WriteLine("Suma de intentos de todos los niveles: " + intentosTotales);       
        Console.ReadKey();
    }
}
