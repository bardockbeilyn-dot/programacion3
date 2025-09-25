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
public void ClasificarIMC()
    {
        float imc = CalcularIMC();
        string composicion = "";
        string riesgo = "";

        if (imc < 18.5)
        {
            composicion = "Bajo peso";
            riesgo = "Riesgo de deficiencias nutricionales, anemia y osteoporosis.";
        }
        else if (imc >= 18.5 && imc <= 24.9)
        {
            composicion = "Normal";
            riesgo = "Riesgo bajo; estado saludable.";
        }
        else if (imc >= 25 && imc <= 29.9)
        {
            composicion = "Sobrepeso";
            riesgo = "Riesgo aumentado de enfermedades cardiovasculares, hipertensión y diabetes.";
        }
        else if (imc >= 30 && imc <= 34.9)
        {
            composicion = "Obesidad Tipo I (moderada)";
            riesgo = "Riesgo alto de diabetes tipo 2, hipertensión y problemas cardiovasculares.";
        }
        else if (imc >= 35 && imc <= 39.9)
        {
            composicion = "Obesidad Tipo II (severa)";
            riesgo = "Riesgo muy alto de complicaciones graves: infartos, apnea del sueño, artrosis.";
        }
        else 
        {
            composicion = "Obesidad Tipo III (mórbida)";
            riesgo = "Riesgo extremadamente alto: enfermedades cardiovasculares, metabólicas y mayor mortalidad.";
        }

        Console.WriteLine("Composición Corporal: " + composicion);
        Console.WriteLine("Riesgo Asociado: " + riesgo);
    }
}

    