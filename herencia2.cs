using System;
using System.Collections.Generic;

namespace HerenciaJerarquica
{
    // Clase base
    public class Empleado
    {
        public string Nombre { get; set; }
        public decimal SalarioBase { get; set; }

        public Empleado(string nombre, decimal salarioBase)
        {
            Nombre = nombre;
            SalarioBase = salarioBase;
        }

        // Método virtual para permitir sobrescritura
        public virtual decimal CalcularSalario()
        {
            return SalarioBase;
        }

        // Método para mostrar datos (usado en el foreach)
        public void MostrarDatos()
        {
            Console.WriteLine($"Empleado: {Nombre}, Salario: {CalcularSalario():C}");
        }
    }

    // Clase derivada: Gerente (hereda de Empleado)
    public class Gerente : Empleado
    {
        public decimal Bono { get; set; }

        public Gerente(string nombre, decimal salarioBase, decimal bono) 
            : base(nombre, salarioBase)
        {
            Bono = bono;
        }

        // Sobrescritura del método CalcularSalario
        public override decimal CalcularSalario()
        {
            return base.CalcularSalario() + Bono;
        }
    }

    // Clase derivada: Desarrollador (hereda de Empleado)
    public class Desarrollador : Empleado
    {
        public int HorasExtras { get; set; }
        private const decimal PagoPorHoraExtra = 50; // Tarifa por hora extra

        public Desarrollador(string nombre, decimal salarioBase, int horasExtras) 
            : base(nombre, salarioBase)
        {
            HorasExtras = horasExtras;
        }

        // Sobrescritura del método CalcularSalario
        public override decimal CalcularSalario()
        {
            return base.CalcularSalario() + (HorasExtras * PagoPorHoraExtra);
        }
    }

    // Clase principal con el método Main
    class Program
    {
        static void Main(string[] args)
        {
            // Crear una lista de empleados (polimorfismo)
            List<Empleado> empleados = new List<Empleado>
            {
                new Gerente("Ana", 5000, 1000),
                new Desarrollador("Luis", 4000, 10),
                new Empleado("Carlos", 3000)
            };

            // Recorrer la lista y mostrar los datos de cada empleado
            Console.WriteLine("=== LISTA DE EMPLEADOS ===");
            foreach (Empleado emp in empleados)
            {
                emp.MostrarDatos(); // Cada empleado muestra su salario calculado según su tipo
            }

            // Ejemplo adicional: acceder a miembros específicos
            Console.WriteLine("\n=== DETALLES ADICIONALES ===");
            Gerente gerente = empleados[0] as Gerente;
            if (gerente != null)
            {
                Console.WriteLine($"{gerente.Nombre} tiene un bono de {gerente.Bono:C}");
            }

            Desarrollador dev = empleados[1] as Desarrollador;
            if (dev != null)
            {
                Console.WriteLine($"{dev.Nombre} hizo {dev.HorasExtras} horas extra");
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}