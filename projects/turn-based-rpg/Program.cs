using System;
using System.IO;

public enum TipoJugador
{
    Guerrero = 1,
    Mago = 2,
    Arquero = 3
}

public enum EstadoCombate
{
    EnCurso,
    Victoria,
    Derrota
}

public class Jugador
{
    private string nombre = "";
    private int salud;
    private int ataque;
    private int pociones;
    private TipoJugador tipoJugador;

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (value == null)
            {
                nombre = "";
            }
            else
            {
                nombre = value.ToUpperInvariant();
            }
        }
    }

    public int Salud
    {
        get { return salud; }
        set
        {
            if (value < 0)
            {
                salud = 0;
            }
            else if (value > 100)
            {
                salud = 100;
            }
            else
            {
                salud = value;
            }
        }
    }

    public int Ataque
    {
        get { return ataque; }
        set
        {
            if (value < 0)
            {
                ataque = 0;
            }
            else
            {
                ataque = value;
            }
        }
    }

    public int Pociones
    {
        get { return pociones; }
        set
        {
            if (value < 0)
            {
                pociones = 0;
            }
            else
            {
                pociones = value;
            }
        }
    }

    public TipoJugador Tipo
    {
        get { return tipoJugador; }
        set { tipoJugador = value; }
    }

    public Jugador(string nombre, TipoJugador tipoJugador, int ataqueInicial)
    {
        Nombre = nombre;
        Tipo = tipoJugador;
        Salud = 100;
        Ataque = ataqueInicial;
        Pociones = 3;
    }

    public bool EstaVivo()
    {
        return Salud > 0;
    }

    public void RecibirDanio(int cantidad)
    {
        Salud -= cantidad;
        Console.WriteLine(Nombre + " tiene " + Salud + " de salud restante.");
    }

    public void Atacar(Enemigo enemigo)
    {
        Console.WriteLine(Nombre + " ataca y causa " + Ataque + " de daño.");
        enemigo.RecibirDanio(Ataque);
    }

    public void UsarPocion()
    {
        if (Pociones == 0)
        {
            Console.WriteLine("No quedan pociones.");
        }
        else if (Salud == 100)
        {
            Console.WriteLine("Tu salud ya es 100. No se gastó ninguna poción.");
        }
        else
        {
            Salud += 30;
            Pociones--;
            Console.WriteLine("Usaste una poción. Tu salud ahora es " + Salud + ".");
            Console.WriteLine("Pociones restantes: " + Pociones);
        }
    }

    public void MostrarInformacion()
    {
        Console.WriteLine("\nINFORMACIÓN DEL JUGADOR");
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Tipo: " + Tipo);
        Console.WriteLine("Salud: " + Salud);
        Console.WriteLine("Ataque: " + Ataque);
        Console.WriteLine("Pociones disponibles: " + Pociones);
    }
}

public class Enemigo
{
    private string nombre = "";
    private int salud;
    private int ataque;

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (value == null)
            {
                nombre = "";
            }
            else
            {
                nombre = value.ToUpperInvariant();
            }
        }
    }

    public int Salud
    {
        get { return salud; }
        set
        {
            if (value < 0)
            {
                salud = 0;
            }
            else if (value > 120)
            {
                salud = 120;
            }
            else
            {
                salud = value;
            }
        }
    }

    public int Ataque
    {
        get { return ataque; }
        set
        {
            if (value < 0)
            {
                ataque = 0;
            }
            else
            {
                ataque = value;
            }
        }
    }

    public Enemigo(string nombre, int saludInicial, int ataqueInicial)
    {
        Nombre = nombre;
        Salud = saludInicial;
        Ataque = ataqueInicial;
    }

    public bool EstaVivo()
    {
        return Salud > 0;
    }

    public void RecibirDanio(int cantidad)
    {
        Salud -= cantidad;
        Console.WriteLine(Nombre + " tiene " + Salud + " de salud restante.");
    }

    public void Atacar(Jugador jugador)
    {
        Console.WriteLine(Nombre + " ataca y causa " + Ataque + " de daño.");
        jugador.RecibirDanio(Ataque);
    }

    public void MostrarInformacion()
    {
        Console.WriteLine("\nINFORMACIÓN DEL ENEMIGO");
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Salud: " + Salud);
        Console.WriteLine("Ataque: " + Ataque);
    }
}

class Program
{
    // Redirected input may end without a final action. Avoid an endless prompt loop.
    private static string LeerEntrada() =>
        Console.ReadLine() ?? throw new EndOfStreamException();

    static void Main()
    {
        try
        {
            Console.Write("Nombre del jugador: ");
            string nombre = LeerEntrada();

            TipoJugador tipo = PedirTipoJugador();
            int ataque = ObtenerAtaque(tipo);

            Jugador jugador1 = new Jugador(nombre, tipo, ataque);
            Enemigo enemigo1 = new Enemigo("GUARDIÁN", 120, 20);

            EstadoCombate estado = EstadoCombate.EnCurso;
            int turnos = 0;

            while (jugador1.EstaVivo() && enemigo1.EstaVivo())
            {
                turnos++;
                Console.WriteLine("\nTURNO " + turnos);
                int opcion = PedirAccion();

                switch (opcion)
                {
                    case 1:
                        jugador1.Atacar(enemigo1);

                        if (enemigo1.EstaVivo())
                        {
                            enemigo1.Atacar(jugador1);
                        }
                        break;

                    case 2:
                        jugador1.UsarPocion();

                        // El enemigo ataca aunque no se haya podido usar la poción.
                        if (enemigo1.EstaVivo())
                        {
                            enemigo1.Atacar(jugador1);
                        }
                        break;

                    case 3:
                        jugador1.MostrarInformacion();
                        enemigo1.MostrarInformacion();
                        break;
                }
            }

            if (!enemigo1.EstaVivo())
            {
                estado = EstadoCombate.Victoria;
            }
            else if (!jugador1.EstaVivo())
            {
                estado = EstadoCombate.Derrota;
            }

            MostrarResultadoFinal(jugador1, enemigo1, estado, turnos);
        }
        catch (EndOfStreamException)
        {
            Console.Error.WriteLine("Se terminó la entrada antes de concluir la partida.");
            Environment.ExitCode = 1;
        }
        finally
        {
            Console.WriteLine("El sistema de combate ha terminado.");
        }
    }

    static TipoJugador PedirTipoJugador()
    {
        int opcion;
        bool valido;

        do
        {
            Console.WriteLine("\n1. Guerrero");
            Console.WriteLine("2. Mago");
            Console.WriteLine("3. Arquero");
            Console.Write("Selecciona tu tipo de jugador: ");

            valido = int.TryParse(LeerEntrada(), out opcion);

            if (!valido || opcion < 1 || opcion > 3)
            {
                Console.WriteLine("Elige una opción del 1 al 3.");
            }
        }
        while (!valido || opcion < 1 || opcion > 3);

        return (TipoJugador)opcion;
    }

    static int ObtenerAtaque(TipoJugador tipo)
    {
        switch (tipo)
        {
            case TipoJugador.Guerrero:
                return 30;
            case TipoJugador.Mago:
                return 35;
            case TipoJugador.Arquero:
                return 25;
            default:
                return 0;
        }
    }

    static int PedirAccion()
    {
        int opcion;
        bool valido;

        do
        {
            Console.WriteLine("1. Atacar");
            Console.WriteLine("2. Usar poción");
            Console.WriteLine("3. Ver información");
            Console.Write("Selecciona una acción: ");

            valido = int.TryParse(LeerEntrada(), out opcion);

            if (!valido || opcion < 1 || opcion > 3)
            {
                Console.WriteLine("Elige una opción del 1 al 3.");
            }
        }
        while (!valido || opcion < 1 || opcion > 3);

        return opcion;
    }

    static void MostrarResultadoFinal(Jugador jugador, Enemigo enemigo,
        EstadoCombate estado, int turnos)
    {
        Console.WriteLine("\nRESULTADO FINAL");
        Console.WriteLine("Nombre del jugador: " + jugador.Nombre);
        Console.WriteLine("Tipo de jugador: " + jugador.Tipo);
        Console.WriteLine("Salud final del jugador: " + jugador.Salud);
        Console.WriteLine("Salud final del enemigo: " + enemigo.Salud);
        Console.WriteLine("Pociones restantes: " + jugador.Pociones);
        Console.WriteLine("Turnos realizados: " + turnos);
        Console.WriteLine("Resultado del combate: " + estado);
    }
}
