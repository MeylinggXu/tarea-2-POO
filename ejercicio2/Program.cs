using System;

class Dado
{
    // Atributo
    private int valor;

    // Constructor
    public Dado()
    {
        valor = 0;
    }

    // Método para tirar el dado
    public void Tirar()
    {
        Random random = new Random();
        valor = random.Next(1, 7);
    }

    // Método para imprimir el valor
    public void Imprimir()
    {
        Console.WriteLine("Valor del dado: " + valor);
    }

    // Método para retornar el valor
    public int RetornarValor()
    {
        return valor;
    }
}

class JuegoDeDados
{
    // Atributos
    private Dado dado1;
    private Dado dado2;
    private Dado dado3;

    // Constructor
    public JuegoDeDados()
    {
        dado1 = new Dado();
        dado2 = new Dado();
        dado3 = new Dado();
    }

    // Método para jugar
    public void Jugar()
    {
        dado1.Tirar();
        dado2.Tirar();
        dado3.Tirar();

        dado1.Imprimir();
        dado2.Imprimir();
        dado3.Imprimir();

        if (dado1.RetornarValor() == dado2.RetornarValor() &&
            dado2.RetornarValor() == dado3.RetornarValor())
        {
            Console.WriteLine("¡Ganó!");
        }
        else
        {
            Console.WriteLine("Perdió.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        JuegoDeDados juego = new JuegoDeDados();
        juego.Jugar();

        Console.ReadKey();
    }
}
