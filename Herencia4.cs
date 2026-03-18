using System;
using System.Collections.Generic;

namespace HerenciaAbstracta
{
    // Clase abstracta Figura
    public abstract class Figura
    {
        public string Color { get; set; }

        public Figura(string color)
        {
            Color = color;
        }

        // Método abstracto: obliga a las clases hijas a implementarlo
        public abstract double CalcularArea();

        // Método concreto (opcional)
        public void MostrarColor()
        {
            Console.WriteLine($"Color de la figura: {Color}");
        }
    }

    // Clase derivada: Circulo
    public class Circulo : Figura
    {
        public double Radio { get; set; }

        public Circulo(string color, double radio) : base(color)
        {
            Radio = radio;
        }

        public override double CalcularArea()
        {
            return Math.PI * Radio * Radio;
        }
    }

    // Clase derivada: Rectangulo
    public class Rectangulo : Figura
    {
        public double Base { get; set; }
        public double Altura { get; set; }

        public Rectangulo(string color, double baseFigura, double altura) : base(color)
        {
            Base = baseFigura;
            Altura = altura;
        }

        public override double CalcularArea()
        {
            return Base * Altura;
        }
    }

    // Clase principal
    class Program
    {
        static void Main()
        {
            // Crear lista de figuras (polimorfismo)
            List<Figura> figuras = new List<Figura>
            {
                new Circulo("Rojo", 5),
                new Rectangulo("Azul", 4, 6)
            };

            // Recorrer la lista y mostrar información
            Console.WriteLine("=== LISTA DE FIGURAS ===");
            foreach (Figura figura in figuras)
            {
                figura.MostrarColor();               // Método heredado de Figura
                double area = figura.CalcularArea();  // Método abstracto implementado en cada hija
                Console.WriteLine($"Área: {area:F2}\n");
            }

            // Demostración adicional: acceder a miembros específicos (si es necesario)
            Circulo circulo = figuras[0] as Circulo;
            if (circulo != null)
            {
                Console.WriteLine($"El círculo tiene radio: {circulo.Radio}");
            }

            Rectangulo rect = figuras[1] as Rectangulo;
            if (rect != null)
            {
                Console.WriteLine($"El rectángulo tiene base: {rect.Base} y altura: {rect.Altura}");
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}