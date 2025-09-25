using System;
using System.Security.Cryptography;

namespace TallerPG;

public class Persona
{
    // Atributos principales
    public string Nombre;
    public float Peso;
    public float Altura;
    public int Edad;
    public string Genero;
    public string Numero;
    public string Correo;
    public string Pais;

    // Constructor
    public Persona()
    {
        Nombre = "";
        Peso = 0;
        Altura = 0;
        Edad = 0;
        Genero = "";
        Numero = "";
        Correo = "";
        Pais = "";
    }

    public void MostrarDatos()
    {
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Peso: " + Peso + " kg");
        Console.WriteLine("Altura: " + Altura + " m");
        Console.WriteLine("Edad: " + Edad + " años");
        Console.WriteLine("Género: " + Genero);
        Console.WriteLine("Número de teléfono: " + Numero);
        Console.WriteLine("Correo electrónico: " + Correo);
        Console.WriteLine("País: " + Pais);
    }

    public float CalcularIMC()
    {
        return Peso / (Altura * Altura);
    }
}
