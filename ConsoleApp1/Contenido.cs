using System;
using System.Collections.Generic;

class Contenido
{
    public string Titulo;
    public string Genero;
    public int Duracion;

    public List<Usuario> Reproducciones = new List<Usuario>();

    public Contenido(string titulo, string genero, int duracion)
    {
        Titulo = titulo;
        Genero = genero;
        Duracion = duracion;
    }

    public virtual string ObtenerDescripcion()
    {
        return $"Título: {Titulo} - Género: {Genero} - Duración: {Duracion} minutos";
    }

    public virtual void Reproducir(Usuario usuario)
    {
        Reproducciones.Add(usuario);
        Console.WriteLine("Reproducción registrada.");
    }
}