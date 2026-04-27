using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cancion
{
    public class PlayList
    {
        public Nodo Primero = null;
        public Nodo Ultimo = null;
        public Nodo Actual = null; // Puntero para saber qué canción está sonando

        // 1. Ingresar una canción al inicio de la lista
        public void InsertarAlInicio(Nodo nuevaCancion)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = nuevaCancion;

            if (Primero == null)
            {
                // Si la lista está vacía, el nuevo nodo es el primero y el último
                Primero = nuevo;
                Ultimo = nuevo;
                Primero.Siguiente = Primero; // Se apunta a sí mismo (Circular)
                Primero.Anterior = Primero;  // Se apunta a sí mismo (Circular)
                Actual = Primero; // Como es la única, es la que está "sonando"
            }
            else
            {
                // Conectamos el nuevo nodo
                nuevo.Siguiente = Primero;
                nuevo.Anterior = Ultimo;

                // Actualizamos los enlaces de los extremos
                Primero.Anterior = nuevo;
                Ultimo.Siguiente = nuevo;

                // Movemos el puntero del inicio
                Primero = nuevo;
            }
        }

        // 2. Ingresar una canción al final de la lista
        public void InsertarAlFinal(Nodo nuevaCancion)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = nuevaCancion;

            if (Primero == null)
            {
                Primero = nuevo;
                Ultimo = nuevo;
                Primero.Siguiente = Primero;
                Primero.Anterior = Primero;
                Actual = Primero;
            }
            else
            {
                // Conectamos el nuevo nodo al final
                nuevo.Siguiente = Primero;
                nuevo.Anterior = Ultimo;

                // Actualizamos los enlaces de los extremos
                Ultimo.Siguiente = nuevo;
                Primero.Anterior = nuevo;

                // Movemos el puntero del final
                Ultimo = nuevo;
            }
        }

        // Método auxiliar para imprimir con el formato exacto que pediste
        public void MostrarCancionActual()
        {
            if (Actual == null)
            {
                Console.WriteLine(">> El reproductor está vacío. Agregue canciones primero.");
                return;
            }

            Console.WriteLine("\nReproduciendo:");
            Console.WriteLine(Actual.Dato.Titulo + ".mp3 |");
            Console.WriteLine("artista: " + Actual.Dato.Artista + " |");
            Console.WriteLine("año: " + Actual.Dato.Anio + " |");
            Console.WriteLine("Álbum: " + Actual.Dato.Album);
        }

        // 3. Permitir ir a la siguiente canción
        public void SiguienteCancion()
        {
            if (Actual != null)
            {
                Actual = Actual.Siguiente;
                MostrarCancionActual();
            }
            else
            {
                Console.WriteLine(">> No hay canciones en el reproductor.");
            }
        }

        // 4. Permitir ir a la canción anterior
        public void AnteriorCancion()
        {
            if (Actual != null)
            {
                Actual = Actual.Anterior;
                MostrarCancionActual();
            }
            else
            {
                Console.WriteLine(">> No hay canciones en el reproductor.");
            }
        }
    }
}
