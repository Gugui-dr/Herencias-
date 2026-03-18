using System;

namespace HerenciaMultinivel
{
    // Clase base: Vehiculo
    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }

        public Vehiculo(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
        }

        public virtual void Acelerar()
        {
            Console.WriteLine("El vehículo acelera de manera genérica.");
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Vehículo: {Marca} {Modelo}");
        }
    }

    // Clase derivada: Automovil (hereda de Vehiculo)
    public class Automovil : Vehiculo
    {
        public int NumeroPuertas { get; set; }

        public Automovil(string marca, string modelo, int numeroPuertas)
            : base(marca, modelo)
        {
            NumeroPuertas = numeroPuertas;
        }

        public override void Acelerar()
        {
            Console.WriteLine("El automóvil acelera suavemente.");
        }

        public void MostrarPuertas()
        {
            Console.WriteLine($"Número de puertas: {NumeroPuertas}");
        }
    }

    // Clase derivada: Deportivo (hereda de Automovil)
    public class Deportivo : Automovil
    {
        public int VelocidadMaxima { get; set; }

        public Deportivo(string marca, string modelo, int numeroPuertas, int velocidadMaxima)
            : base(marca, modelo, numeroPuertas)
        {
            VelocidadMaxima = velocidadMaxima;
        }

        public override void Acelerar()
        {
            Console.WriteLine($"El deportivo acelera rápidamente hasta {VelocidadMaxima} km/h.");
        }

        public void ActivarTurbo()
        {
            Console.WriteLine("¡Turbo activado!");
        }
    }

    // Clase principal con el método Main
    class Program
    {
        static void Main()
        {
            // Crear instancia de Deportivo
            Deportivo ferrari = new Deportivo("Ferrari", "F8", 2, 340);

            // Usar métodos heredados y propios
            Console.WriteLine("=== INFORMACIÓN DEL DEPORTIVO ===");
            ferrari.MostrarInformacion();  // Heredado de Vehiculo
            ferrari.MostrarPuertas();      // Heredado de Automovil
            ferrari.Acelerar();             // Sobrescrito en Deportivo
            ferrari.ActivarTurbo();         // Propio de Deportivo

            // Demostración de polimorfismo
            Console.WriteLine("\n=== USO POLIMÓRFICO ===");
            Vehiculo vehiculo = ferrari;    // Upcasting
            vehiculo.Acelerar();             // Llama al método de Deportivo (polimorfismo)

            Automovil auto = ferrari;        // Upcasting a Automovil
            auto.Acelerar();                  // También llama al de Deportivo

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}