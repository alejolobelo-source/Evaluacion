using System;

class Program
{
    static void Main(string[] args)
    {
        Xbox Alex = new Xbox("Alex");

        Alex.Prender();
        Alex.EnviarMensaje("Que comience el juego.");
        Alex.Apagar();
    }
}

//crea un programa por consola que tenga objetos y en los objetos tenga herencia e interfaces.
//Se evaluara que una maquina en particular tenga los métodos de Prender Apagar EnviarMensaje
//Se evaluara que la clase de la que hereda sea abstracta 
//Se evaluara que implemente una interfaz 
//Se evaluara que el nombre de una instancia de la maquina sea Alex; recuerda que la maquina es abstracta.