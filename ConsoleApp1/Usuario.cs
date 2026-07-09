using System;

class Usuario
{
    public string Nombre;
    public string Apellido;
    public bool EsPremium;

    public Usuario(string nombre, string apellido, bool premium)
    {
        Nombre = nombre;
        Apellido = apellido;
        EsPremium = premium;
    }

    public string ObtenerNombreCompleto()
    {
        return Nombre + " " + Apellido;
    }
}