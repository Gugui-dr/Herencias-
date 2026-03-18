public class Animal
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public Animal(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    // Método virtual para permitir sobrescritura
    public virtual void HacerSonido()
    {
        Console.WriteLine("El animal hace un sonido genérico.");
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad} años");
    }
}

// Clase derivada
public class Perro : Animal
{
    public string Raza { get; set; }

    public Perro(string nombre, int edad, string raza) 
        : base(nombre, edad) // Llama al constructor de la clase base
    {
        Raza = raza;
    }

    // Sobrescritura del método virtual
    public override void HacerSonido()
    {
        Console.WriteLine("¡Guau guau!");
    }

    public void MostrarRaza()
    {
        Console.WriteLine($"Raza: {Raza}");
    }
}

// Uso
class Program
{
    static void Main()
    {
        Perro miPerro = new Perro("Rex", 5, "Labrador");
        miPerro.MostrarInformacion(); // Heredado de Animal
        miPerro.MostrarRaza();        // Propio de Perro
        miPerro.HacerSonido();        // Versión sobrescrita
    }
}
