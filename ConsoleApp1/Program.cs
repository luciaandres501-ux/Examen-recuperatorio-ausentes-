using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Contenido> contenidos = new List<Contenido>();
        List<Usuario> usuarios = new List<Usuario>();

        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("1- Crear película");
            Console.WriteLine("2- Crear serie");
            Console.WriteLine("3- Crear usuario");
            Console.WriteLine("4- Listar contenidos");
            Console.WriteLine("5- Buscar contenido");
            Console.WriteLine("6- Registrar reproducción");
            Console.WriteLine("7- Contenido más reproducido");
            Console.WriteLine("0- Salir");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:

                    Console.Write("Título: ");
                    string titulo = Console.ReadLine();

                    Console.Write("Género: ");
                    string genero = Console.ReadLine();

                    Console.Write("Duración: ");
                    int duracion = int.Parse(Console.ReadLine());

                    Console.Write("Director: ");
                    string director = Console.ReadLine();

                    contenidos.Add(new Pelicula(titulo, genero, duracion, director));

                    break;

                case 2:

                    Console.Write("Título: ");
                    titulo = Console.ReadLine();

                    Console.Write("Género: ");
                    genero = Console.ReadLine();

                    Console.Write("Duración: ");
                    duracion = int.Parse(Console.ReadLine());

                    Console.Write("Temporadas: ");
                    int temporadas = int.Parse(Console.ReadLine());


                    Console.Write("¿Es exclusiva? (S/N): ");
                    string respuestae = Console.ReadLine();

                    bool exclusiva = respuestae.ToUpper() == "S";
                    
                    contenidos.Add(new Serie(titulo, genero, duracion, temporadas, exclusiva));

                    break;

                case 3:

                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Apellido: ");
                    string apellido = Console.ReadLine();

                    Console.Write("¿Es exclusiva? (S/N): ");
                    string respuestap = Console.ReadLine();

                    bool premium = respuestap.ToUpper() == "S";

                    usuarios.Add(new Usuario(nombre, apellido, premium));

                    break;

                case 4:

                    for (int i = 0; i < contenidos.Count; i++)
                    {
                        Console.WriteLine(i + " - " + contenidos[i].ObtenerDescripcion());
                    }

                    break;

                case 5:

                    Console.Write("Ingrese el título: ");
                    string buscar = Console.ReadLine();

                    foreach (Contenido c in contenidos)
                    {
                        if (c.Titulo == buscar)
                        {
                            Console.WriteLine(c.ObtenerDescripcion());

                            Console.WriteLine("Usuarios que la reprodujeron:");

                            foreach (Usuario u in c.Reproducciones)
                            {
                                Console.WriteLine(u.ObtenerNombreCompleto());
                            }
                        }
                    }

                    break;

                case 6:

                    Console.WriteLine("Contenido:");

                    for (int i = 0; i < contenidos.Count; i++)
                    {
                        Console.WriteLine(i + " - " + contenidos[i].Titulo);
                    }

                    int cIndex = int.Parse(Console.ReadLine());

                    Console.WriteLine("Usuario:");

                    for (int i = 0; i < usuarios.Count; i++)
                    {
                        Console.WriteLine(i + " - " + usuarios[i].ObtenerNombreCompleto());
                    }

                    int uIndex = int.Parse(Console.ReadLine());

                    contenidos[cIndex].Reproducir(usuarios[uIndex]);

                    break;

                case 7:

                    int max = -1;
                    Contenido mas = null;

                    foreach (Contenido c in contenidos)
                    {
                        if (c.Reproducciones.Count > max)
                        {
                            max = c.Reproducciones.Count;
                            mas = c;
                        }
                    }

                    if (mas != null)
                    {
                        Console.WriteLine("Más reproducido:");
                        Console.WriteLine(mas.ObtenerDescripcion());
                        Console.WriteLine("Reproducciones: " + max);
                    }

                    break;

            }

        } while (opcion != 0);
    }
}