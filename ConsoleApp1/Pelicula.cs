using System;

class Pelicula : Contenido
{
    public string Director;

    public Pelicula(string titulo, string genero, int duracion, string director)
        : base(titulo, genero, duracion)
    {
        Director = director;
    }

    public override string ObtenerDescripcion()
    {
        return base.ObtenerDescripcion() + $" - Director: {Director}";
    }

}