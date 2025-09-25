using System;

namespace TallerPG;
internal class Program
{
    private static void Main(string[] args)
    {
        Persona persona = new Persona();

        // Solicitar y asignar datos a la persona
        Console.Write("Ingrese su nombre: ");
        persona.Nombre = Console.ReadLine();

        Console.Write("Ingrese su peso (kg): ");
        persona.Peso = float.Parse(Console.ReadLine());

        Console.Write("Ingrese su altura en metros (use coma): ");
        persona.Altura = float.Parse(Console.ReadLine());

        Console.Write("Ingrese su edad: ");
        persona.Edad = int.Parse(Console.ReadLine());

        Console.Write("Ingrese su género: ");
        persona.Genero = Console.ReadLine();

        Console.Write("Ingrese su número de teléfono: ");
        persona.Numero = Console.ReadLine();

        Console.Write("Ingrese su correo electrónico: ");
        persona.Correo = Console.ReadLine();

        Console.Write("Ingrese su país: ");
        persona.Pais = Console.ReadLine();

        // Mostrar los datos ingresados
        Console.WriteLine("\nDatos ingresados:");
        persona.MostrarDatos();
        // Calcular y mostrar el IMC
        float imc = persona.CalcularIMC();
        Console.WriteLine("\nÍndice de Masa Corporal (IMC): " + imc);

        persona.ClasificarIMC();
            
}
}