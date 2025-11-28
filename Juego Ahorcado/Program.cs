using System;

namespace Juego_Ahorcado
{
    class Program
    {
        static Random random = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("¡Bienvenido al Juego del Ahorcado Paises!");
            Console.ReadLine();
            JugarAhorcado();
        }

        static void JugarAhorcado()
        {
            // 1. Arreglo de palabras secretas
            string[] palabrasSecretas = { "COLOMBIA", "PERU", "VENEZUELA", "BOLIVIA", "ECUADOR", "CHILE", "ARGENTINA", "BRASIL" };

            // Seleccionar una palabra aleatoria
            int indiceAleatorio = random.Next(0, palabrasSecretas.Length);
            string palabraSecreta = palabrasSecretas[indiceAleatorio];

            // 2. Crear arreglo de progreso 
            char[] progresoActual = new char[palabraSecreta.Length];
            for (int i = 0; i < progresoActual.Length; i++)
            {
                progresoActual[i] = '_';
            }

            // 3. Configurar número de intentos
            int intentosRestantes = 8;
            bool juegoTerminado = false;

            //  Almacenar letras ya intentadas
            HashSet<char> letrasIntentadas = new HashSet<char>();

            // Bucle principal del juego
            while (!juegoTerminado)
            {
                // Mostrar estado actual
                Console.Clear();
                MostrarEstadoJuego(progresoActual, intentosRestantes, letrasIntentadas);

                // Obtener letra del usuario 
                char letraIngresada = ObtenerLetraValida(letrasIntentadas);
                letrasIntentadas.Add(letraIngresada);

                // Verificar si la letra está en la palabra
                bool letraEncontrada = false;
                for (int i = 0; i < palabraSecreta.Length; i++)
                {
                    if (palabraSecreta[i] == letraIngresada)
                    {
                        progresoActual[i] = letraIngresada;
                        letraEncontrada = true;
                    }
                }

                // Si la letra no está en la palabra, restar un intento
                if (!letraEncontrada)
                {
                    intentosRestantes--;
                    Console.WriteLine($"¡La letra '{letraIngresada}' no está en la palabra! Te quedan {intentosRestantes} intentos.");
                }
                else
                {
                    Console.WriteLine($"¡Buena elección! La letra '{letraIngresada}' está en la palabra.");
                }

                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();

                // Verificar si el juego ha terminado
                if (intentosRestantes <= 0)
                {
                    juegoTerminado = true;
                    Console.Clear();

                    Console.WriteLine($"¡Has perdido! La palabra era: {palabraSecreta}");
                }
                else if (!progresoActual.Contains('_'))
                {
                    juegoTerminado = true;
                    Console.Clear();
                    Console.WriteLine($"¡Felicidades! Has ganado. La palabra era: {palabraSecreta}");
                }
            }

            // Preguntar si desea jugar de nuevo 
            PreguntarJugarDeNuevo();
        }

        // Método  validar la entrada del usuario
        static char ObtenerLetraValida(HashSet<char> letrasIntentadas)
        {
            Console.Write("Ingresa una letra (A-Z): ");
            string entrada = Console.ReadLine().ToUpper();

            // Verificar si la entrada es válida (una sola letra)
            if (entrada.Length != 1 || !char.IsLetter(entrada[0]))
            {
                Console.WriteLine("¡Error! Por favor ingresa una sola letra.");
                return ObtenerLetraValida(letrasIntentadas);
            }

            char letra = entrada[0];

            // Verificar si la letra ya fue intentada
            if (letrasIntentadas.Contains(letra))
            {
                Console.WriteLine($"Ya has intentado la letra '{letra}'. Prueba con otra.");
                return ObtenerLetraValida(letrasIntentadas);
            }

            return letra;
        }

        //  preguntar si se desea jugar nuevamente
        static void PreguntarJugarDeNuevo()
        {
            Console.Write("¿Quieres jugar de nuevo? (S/N): ");
            string respuesta = Console.ReadLine().ToUpper();

            if (respuesta == "S")
            {
                JugarAhorcado();
            }
            else if (respuesta == "N")
            {
                Console.WriteLine("¡Gracias por jugar! Hasta la próxima.");
            }
            else
            {
                Console.WriteLine("Respuesta no válida. Por favor, ingresa 'S' para sí o 'N' para no.");
                PreguntarJugarDeNuevo();
            }
        }

        //   Mostrar el estado actual del juego
        static void MostrarEstadoJuego(char[] progreso, int intentos, HashSet<char> letrasIntentadas)
        {


            Console.WriteLine("\nPalabra actual:");
            foreach (char c in progreso)
            {
                Console.Write($"{c} ");
            }
            Console.WriteLine();

            Console.WriteLine($"\nIntentos restantes: {intentos}");

            Console.Write("Letras intentadas: ");
            foreach (char letra in letrasIntentadas)
            {
                Console.Write($"{letra} ");
            }
            Console.WriteLine("\n");
        }

    }
}


