// See https://aka.ms/new-console-template for more information
using System.ComponentModel.Design;
using System.Diagnostics.Contracts;
using System.Dynamic;

// Console.WriteLine("Hello!");



public class Coche
{
    public string? Marca { get; set; }
    public decimal Velocidad { get; set; }
    //crear construtor 
    public Coche(string marca, decimal velocidad)
    {
        Marca = marca;
        Velocidad = velocidad;
    }

    //metodos
    public void Acelerar(int incremento)
    {
        Velocidad += incremento;
        Console.WriteLine($"El coche acelera a:{Velocidad} km/h ");
    }
}
//CLASE PRINCIPAL

class Program

{
    static void Main(string[] args)
    {
        Coche coche1 = new Coche("Toyota", 30);
        coche1.Acelerar(20);

        Coche coche2 = new Coche("Ford", 40);
        coche2.Acelerar(40);

        Coche1 cochenuevo = new Coche1();
        cochenuevo.Acelerar(30);

        Vehiculo vehiculo1 = new Vehiculo();
        vehiculo1.Arrancar();

        vehiculo1 vehiculo2 = new Coche3();
        vehiculo2.SonarClaxon();

        Perro perro1 = new Perro("tobby", 3);
        perro1.HacerSonido();

        Gato gato1 = new Gato("kitty", 2);
        gato1.HacerSonido();




    }
    //ENCASULAMIENTO
    public class Coche1
    {
        private int _velocidad;
        public int Velocidad
        {
            get { return _velocidad; }
            set
            {
                if (value >= 0)
                    _velocidad = value;
                else
                    Console.WriteLine("Velocidad no puede ser negativo");
            }
        }
        public void Acelerar(int incremento)
        {
            Velocidad += incremento;
            Console.WriteLine($"la velocidad es: {Velocidad} km/h ");
        }
    }
    //herencia
    public class Vehiculo
    {
        public string? Marca { get; set; }
        public void Arrancar()
        {
            Console.WriteLine("el vehiculo arranco");
        }
    }
    //class hija
    public class Coche2 : Vehiculo
    {
        public void Acelerar()
        {
            Console.WriteLine("El coche 2 arranco");
        }

        public void Parar()
        {
            Console.WriteLine("Parando..");
        }
    }

    //polimorfismo

    public class vehiculo1
    {
        public virtual void SonarClaxon()
        {
            Console.WriteLine("Beep ");
        }
    }

    public class Coche3 : vehiculo1
    {
        public override void SonarClaxon()
        {
            Console.WriteLine("Beep mas fuerte");
        }
    }

    //ejercicios
    //gestion de empleados - sistema de biblioteca
    //calculadora de formas geometricas
    //sistema de bancos
    //simulacion de juego de mascotas


    public interface IMascota
    {
        void HacerSonido();
    }
    public class Perro : IMascota
    {
        public string? Nombre { get; set; }
        public int Edad { get; set; }
        public Perro(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }
        public void HacerSonido()
        {
            Console.WriteLine("mi perro se llama {Nombre} Edad : {Edad} ");
            Console.WriteLine("guau guauf");
        }
    }

    public class Gato : IMascota
    {
        public string? Nombre { get; set; }
        public int Edad { get; set; }
        public Gato(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }
        public void HacerSonido()
        {
            Console.WriteLine("MI GATO SE LLAMA {nombre} Edad : {Edad} ");
            Console.WriteLine("miau miaau");
        }
    }





}
