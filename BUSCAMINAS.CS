using System;

class Program
{
    static void Main()
    {
        int[] tamanos = { 5, 10, 15 };
        int[] cantidadBombas = { 1, 2, 3 };

        int intentosTotales = 0;
        int bombasTotalesEncontradas = 0;

        for (int nivel = 0; nivel < 3; nivel++)
        {
            int tamano = tamanos[nivel];
            int totalBombasNivel = cantidadBombas[nivel];
            int bombasEncontradasNivel = 0;
            int intentosNivel = 0; 

            char[] tablero = new char[tamano];
            char[] oculta = new char[tamano];

            for (int i = 0; i < tamano; i++)
            {
                tablero[i] = ' ';
                oculta[i] = '?';
            }

            if (nivel == 0)
            {
                tablero[2] = '*';
            }
            if (nivel == 1)
            {
                tablero[4] = '*';
                tablero[6] = '*';
            }
            if (nivel == 2)
            {
                tablero[3] = '*';
                tablero[4] = '*';
                tablero[11] = '*';
            }

            for (int i = 0; i < tamano; i++)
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

                    if (i < tamano - 1)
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
                for (int i = 0; i < tamano; i++)
                {
                    Console.Write("[" + oculta[i] + "]");
                }

                Console.Write(" Bombas: " + bombasEncontradasNivel + "/" + totalBombasNivel + " | Elige (1-" + tamano + "): ");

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
                    bool esValida = true;

                    if (eleccion < 0)
                    {
                        esValida = false;
                    }
                    if (eleccion >= tamano)
                    {
                        esValida = false;
                    }
                    if (esValida)
                    {
                        if (oculta[eleccion] != '?')
                        {
                            esValida = false;
                        }
                    }

                    if (esValida == false)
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
                            bombasTotalesEncontradas++;
                            Console.WriteLine("Bomba " + bombasEncontradasNivel + " encontrada en el intento " + intentosNivel + " del nivel");
                        }
                        else
                        {
                            Console.WriteLine();
                        }
                    }
                }
            }

            Console.WriteLine("\nTablero del Nivel " + (nivel + 1) + ":");
            for (int i = 0; i < tamano; i++)
            {
                Console.Write("[" + tablero[i] + "]");
            }
            Console.WriteLine();
            Console.WriteLine("Intentos en el Nivel " + (nivel + 1) + ": " + intentosNivel);
        }

        Console.WriteLine("\n RESUMEN FINAL ");
        Console.WriteLine("Suma de intentos de todos los niveles: " + intentosTotales);
        Console.WriteLine("Bombas encontradas en total: " + bombasTotalesEncontradas);
        Console.ReadKey();
    }
}
