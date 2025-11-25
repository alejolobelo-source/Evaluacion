using System;

class Xbox : Maquinaa, IMensaje
{
    private string nombre;

    public Xbox(string nombre)
    {
        this.nombre = nombre;
    }
    public override void Prender()
   
    {
        Console.WriteLine($"{nombre} Encendida.");
    }

    public override void Apagar()
    {
        Console.WriteLine($"{nombre} Apagada.");
    }

     public void EnviarMensaje(string mensaje)
    {
        Console.WriteLine($"{nombre} Que comience el juego.");
    }
}

