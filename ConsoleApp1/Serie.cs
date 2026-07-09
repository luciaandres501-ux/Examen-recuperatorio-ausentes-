using System;

class Serie : Contenido
{
    public int CantidadTemporadas;
    public bool EsExclusiva;

    public Serie(string titulo, string genero, int duracion, int temporadas, bool exclusiva)
        : base(titulo, genero, duracion)
    {
        CantidadTemporadas = temporadas;
        EsExclusiva = exclusiva;
    }

    public override string ObtenerDescripcion()
    {
        return base.ObtenerDescripcion() + $" - Temporadas: {CantidadTemporadas}";
    }

    public override void Reproducir(Usuario usuario)
    {
        if (EsExclusiva && !usuario.EsPremium)
        {
            Console.WriteLine("Necesita una suscripción premium.");
        }
        else
        {
            Reproducciones.Add(usuario);
            Console.WriteLine("Reproducción registrada.");
        }
    }
}