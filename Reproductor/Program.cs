using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using cancion;

namespace Reproductor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayList miReproductor = new PlayList();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("============= REPRODUCTOR MUSICAL =============");
                // Si hay una canción, siempre la mostramos en la parte superior
                if (miReproductor.Actual != null)
                {
                    miReproductor.MostrarCancionActual();
                }
                else
                {
                    Console.WriteLine("\n>> [ Reproductor Detenido - Sin Canciones ]\n");
                }

                Console.WriteLine("===============================================");
                Console.WriteLine("1. Ingresar una canción al INICIO");
                Console.WriteLine("2. Ingresar una canción al FINAL");
                Console.WriteLine("3. Siguiente canción (>>)");
                Console.WriteLine("4. Canción anterior (<<)");
                Console.WriteLine("0. Apagar reproductor");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                    case 2:
                        Nodo nueva = new Nodo();
                        Console.Write("\nIngrese Titulo: ");
                        nueva.Titulo = Console.ReadLine();
                        Console.Write("Ingrese Artista: ");
                        nueva.Artista = Console.ReadLine();
                        Console.Write("Ingrese Año: ");
                        nueva.Anio = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese Álbum: ");
                        nueva.Album = Console.ReadLine();

                        if (opcion == 1)
                            miReproductor.InsertarAlInicio(nueva);
                        else
                            miReproductor.InsertarAlFinal(nueva);

                        Console.WriteLine("\n>> Canción agregada con éxito!");
                        Console.ReadKey();
                        break;

                    case 3:
                        // No necesitamos Console.ReadKey() aquí para que sea fluido
                        miReproductor.SiguienteCancion();
                        break;

                    case 4:
                        miReproductor.AnteriorCancion();
                        break;

                    case 0:
                        Console.WriteLine("Apagando reproductor...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }
    }
}
