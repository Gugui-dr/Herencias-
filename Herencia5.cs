using System;

namespace HerenciaInterfaces
{
    // Interfaz IAnimal
    public interface IAnimal
    {
        string Nombre { get; set; }
        void HacerSonido();
    }

    // Interfaz IMascota
    public interface IMascota
    {
        string Dueno { get; set; }
        void Jugar();
    }

    // Clase que implementa ambas interfaces
    public class PerroMascota : IAnimal, IMascota
    {
        // Propiedades de las interfaces
        public string Nombre { get; set; }
        public string Dueno { get; set; }

        // Constructor
        public PerroMascota(string nombre, string dueno)
        {
            Nombre = nombre;
            Dueno = dueno;
        }

        // Implementación de IAnimal
        public void HacerSonido()
        {
            Console.WriteLine("¡Guau guau!");
        }

        // Implementación de IMascota
        public void Jugar()
        {
            Console.WriteLine($"{Nombre} está jugando con {Dueno}.");
        }

        // Método adicional propio (opcional)
        public void MostrarInformacion()
        {
            Console.WriteLine($"Mascota: {Nombre}, Dueño: {Dueno}");
        }
    }

    // Clase principal
    class Program
    {
        static void Main()
        {
            // Crear instancia de PerroMascota
            PerroMascota miMascota = new PerroMascota("Bobby", "María");

            // Usar métodos de las interfaces y propios
            Console.WriteLine("=== MI MASCOTA ===");
            miMascota.MostrarInformacion();  // Método propio
            miMascota.HacerSonido();         // Desde IAnimal
            miMascota.Jugar();                // Desde IMascota

            // Demostración de polimorfismo con interfaces
            Console.WriteLine("\n=== USO POLIMÓRFICO CON INTERFACES ===");
            
            IAnimal animal = miMascota;       // Upcasting a IAnimal
            animal.HacerSonido();              // Llama al método de PerroMascota
            
            IMascota mascota = miMascota;      // Upcasting a IMascota
            mascota.Jugar();                    // Llama al método de PerroMascota

            // No se puede acceder a MostrarInformacion desde las interfaces
            // animal.MostrarInformacion(); // Error de compilación

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}