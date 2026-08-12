
/*Realizar un programa que represente una simulación de burbujas ascendiendo en la consola,
 utilizando el símbolo "o" para cada burbuja.
 El programa debe cumplir con las siguientes condiciones:
    Definir una clase Configuracion que almacene los parámetros de la simulación,
    como la cantidad de filas, columnas, velocidad base del ascenso y cantidad
    máxima de burbujas permitidas.

    Definir una clase Burbuja que modele el comportamiento de una burbuja.
    Cada burbuja debe tener una posición dentro de la consola, una velocidad propia y métodos
    para mostrarse, borrarse y desplazarse hacia arriba de manera irregular.

    Usar una lista para administrar todas las burbujas activas durante la simulación.

    Implementar una lógica que controle el ascenso de las burbujas, evitando que dos burbujas
    ocupen la misma posición tanto vertical como horizontalmente. 

    Las burbujas deben mover­se de forma más natural: pueden ascender derecho,
    desviarse levemente hacia la izquierda o derecha, y deben hacerlo con velocidades diferentes entre sí.

    Cuando una burbuja llegue a la fila superior, deberá eliminarse de la simulación para 
    permitir la aparición de nuevas burbujas. Las burbujas deben aparecer de forma aleatoria,
    no constante, simulando un comportamiento más realista.

    El programa debe ejecutarse en un ciclo continuo, generando una animación que simule burbujas
    ascendiendo dentro de un “acuario” en la consola.
*/
using System;
using System.Collections.Generic;
using System.Threading;

class Configuracion
{
    public int Filas;
    public int Columnas;
    public int VelocidadBase;
    public int MaxBurbujas;

    public Configuracion()
    {
        Filas = 20;
        Columnas = 40;
        VelocidadBase = 50;
        MaxBurbujas = 630;

        Console.SetWindowSize(Columnas + 1, Filas + 1);
        Console.SetBufferSize(Columnas + 1, Filas + 1);
    }
}

class Burbuja
{
    public int X;
    public int Y;
    public int Velocidad;
    private int contador;

    public Burbuja(int x, int y, int velocidad)
    {
        X = x;
        Y = y;
        Velocidad = velocidad;
        contador = 0;
    }

    public void Mostrar()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write("O");
    }

    public void Borrar()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write(" ");
    }

    public bool DebeMover()
    {
        contador++;

        if (contador >= Velocidad)
        {
            contador = 0;
            return true;
        }

        return false;
    }
}

class Program
{
    static void Main()
    {
        Console.CursorVisible = false;

        Configuracion config = new Configuracion();

        List<Burbuja> burbujas = new List<Burbuja>();

        Random r = new Random();

        while (true)
        {
            // Crear una burbuja nueva de forma aleatoria
            if (burbujas.Count < config.MaxBurbujas && r.Next(100) < 25)
            {
                int columna = r.Next(config.Columnas);
                int fila = config.Filas - 1;

                bool ocupado = false;

                foreach (Burbuja b in burbujas)
                {
                    if (b.X == columna && b.Y == fila)
                    {
                        ocupado = true;
                        break;
                    }
                }

                if (!ocupado)
                {
                    int velocidad = r.Next(1, 4);
                    Burbuja nueva = new Burbuja(columna, fila, velocidad);
                    burbujas.Add(nueva);
                    nueva.Mostrar();
                }
            }

            for (int i = burbujas.Count - 1; i >= 0; i--)
            {
                Burbuja b = burbujas[i];

                if (b.DebeMover())
                {
                    int nuevaX = b.X;
                    int nuevaY = b.Y - 1;

                    int direccion = r.Next(3);

                    if (direccion == 0 && nuevaX > 0)
                        nuevaX--;

                    if (direccion == 2 && nuevaX < config.Columnas - 1)
                        nuevaX++;

                    bool libre = true;

                    foreach (Burbuja otra in burbujas)
                    {
                        if (otra != b &&
                            otra.X == nuevaX &&
                            otra.Y == nuevaY)
                        {
                            libre = false;
                            break;
                        }
                    }

                    if (libre)
                    {
                        b.Borrar();
                        b.X = nuevaX;
                        b.Y = nuevaY;
                    }

                    if (b.Y <= 0)
                    {
                        b.Borrar();
                        burbujas.RemoveAt(i);
                    }
                    else
                    {
                        b.Mostrar();
                    }
                }
            }

            Thread.Sleep(config.VelocidadBase);
        }
    }
}