using System;

namespace Tarea3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Lista de palabras para elegir aleatoriamente
            string[] palabras = {
                "casa", "perro", "gato", "elefante", "computadora",
                "escuela", "libro", "telefono", "ventana", "mesa",
                "silla", "teclado", "pantalla", "lapiz", "cuaderno",
                "sol", "luna", "estrella", "montaña", "rio"
            };

            bool jugarDeNuevo = true;
            int puntuacionTotal = 0;

            Console.WriteLine("¡Bienvenido al juego del Ahorcado Mejorado!\n");

            while (jugarDeNuevo)
            {
                // Seleccionar palabra aleatoria
                Random rnd = new Random();
                string palabra = palabras[rnd.Next(palabras.Length)];

                char[] palabraOculta = new char[palabra.Length];
                bool[] letraAdivinada = new bool[palabra.Length];
                int intentosRestantes = 6;
                int puntajePartida = 0;
                string letrasUsadas = "";

                // Inicializar palabra oculta
                for (int i = 0; i < palabra.Length; i++)
                {
                    palabraOculta[i] = '*';
                }

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== NUEVA PARTIDA ===");
                Console.ResetColor();

                while (intentosRestantes > 0)
                {
                    MostrarPalabra(palabraOculta);
                    Console.WriteLine($"\nIntentos restantes: {intentosRestantes}");
                    Console.WriteLine($"Letras usadas: {letrasUsadas}");
                    Console.Write("\nIngresa una letra: ");
                    string input = Console.ReadLine().ToLower().Trim();

                    if (string.IsNullOrEmpty(input) || input.Length != 1)
                    {
                        Console.WriteLine("¡Debes ingresar solo una letra!");
                        continue;
                    }

                    char letra = input[0];

                    // Verificar si ya usó esa letra
                    if (letrasUsadas.Contains(letra))
                    {
                        Console.WriteLine("¡Ya usaste esa letra!");
                        continue;
                    }

                    letrasUsadas += letra + " ";

                    bool acierto = false;

                    for (int i = 0; i < palabra.Length; i++)
                    {
                        if (palabra[i] == letra && !letraAdivinada[i])
                        {
                            palabraOculta[i] = letra;
                            letraAdivinada[i] = true;
                            acierto = true;
                        }
                    }

                    if (acierto)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("¡Muy bien! Letra correcta.");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Letra incorrecta.");
                        intentosRestantes--;
                    }
                    Console.ResetColor();

                    // Verificar victoria
                    if (PalabraAdivinada(palabraOculta))
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\n¡FELICIDADES! Adivinaste la palabra: " + palabra.ToUpper());
                        Console.ResetColor();

                        puntajePartida = intentosRestantes * 10 + 50;
                        puntuacionTotal += puntajePartida;
                        break;
                    }
                }

                if (intentosRestantes == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n¡Game Over! La palabra era: " + palabra.ToUpper());
                    Console.ResetColor();
                }

                Console.WriteLine($"\nPuntuación de esta partida: {puntajePartida} puntos");
                Console.WriteLine($"Puntuación total: {puntuacionTotal} puntos");

                Console.Write("\n¿Quieres jugar otra vez? (s/n): ");
                string respuesta = Console.ReadLine().ToLower();
                jugarDeNuevo = (respuesta == "s" || respuesta == "si" || respuesta == "sí");
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n¡Gracias por jugar! Puntuación final: {puntuacionTotal} puntos");
            Console.ResetColor();
        }

        static void MostrarPalabra(char[] palabraOculta)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Palabra: ");
            for (int i = 0; i < palabraOculta.Length; i++)
            {
                Console.Write(palabraOculta[i] + " ");
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        static bool PalabraAdivinada(char[] palabraOculta)
        {
            foreach (char c in palabraOculta)
            {
                if (c == '*') return false;
            }
            return true;
        }
    }
}