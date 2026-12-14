using System;
using System.Drawing;
using System.Text;
/*Amplía el esqueleto del ConsoleInvaders (6.11.3), para que haya tres tipos
de enemigos, y un array que contenga 3x10 enemigos (3 filas, cada una con 10
enemigos de un mismo tipo, pero distinto del tipo de los elementos de las otras
filas). Cada tipo de enemigos será una subclase de Enemigo, que se distinguirá por
usar una "imagen" diferente. Puedes usar la "imagen" que quieras (siempre que
sea un string de letras, como "}{" o "XX"). Si estas imágenes no se muestran
correctamente en pantalla al lanzar una partida (que es posible, según el
planteamiento que elijas), no te preocupes por ahora, lo solucionaremos en el
siguiente apartado*/
class Partida
{
    public void LanzarPartida()
    {
        ConsoleKeyInfo tecla = new ConsoleKeyInfo();
        bool terminada = false;
        int contador = 0;

        Console.Clear();
        Console.CursorVisible = false;
        if (OperatingSystem.IsWindows())
            Console.SetWindowSize(Parametros.ANCHO, Parametros.ALTO);

        Nave nave = new Nave(Parametros.ANCHO / 2, Parametros.ALTO - 2, @"/!\", ConsoleColor.White);
        Ovni ovni = new Ovni(0, 1, "(_____)", ConsoleColor.Cyan);
        ovni.SetActivo(false);
        BloqueEnemigos enemigos = new BloqueEnemigos();
        TorreDefensiva[] torreDefensivas = new TorreDefensiva[4];
        for (int i = 0; i < torreDefensivas.Length; i++)
            torreDefensivas[i] = new TorreDefensiva(15 + i * 28, Parametros.ALTO - 7);

        do
        {
            DibujarElementos(nave, enemigos, torreDefensivas, ovni);
            Thread.Sleep(Parametros.PAUSA_BUCLE);
            if (Console.KeyAvailable)
            {
                while (Console.KeyAvailable)
                {
                    tecla = Console.ReadKey(true);
                }
                if (tecla.Key == ConsoleKey.LeftArrow)
                {
                    nave.MoverIzquierda();
                }
                else if (tecla.Key == ConsoleKey.RightArrow)
                {
                    nave.MoverDerecha();
                }
                else if (tecla.Key == ConsoleKey.Spacebar)
                {
                    nave.Disparar();
                }
            }

            contador++;
            if (contador % 4 == 0)
                enemigos.Mover();
            MoverOvni(ovni);
            enemigos.IntentarDisparo();
            enemigos.MoverDisparo();
            nave.MoverDisparo();
            enemigos.ComprobarColisionConDisparo(nave);
            ComprobarColisionConOvni(nave, ovni);
            enemigos.ComprobarColisionConNave(nave);
            enemigos.ComprobarColisionConTorres(torreDefensivas,
                new Disparo[] { nave.GetDisparo(), enemigos.GetDisparo() });
            Actualizaciones(nave);

            if (nave.GetVidas() <= 0 || !enemigos.QuedanEnemigos() ||
                enemigos.HanLlegadoA(Parametros.ALTO - 8))
            {
                terminada = true;
            }
        }
        while (tecla.Key != ConsoleKey.Escape && !terminada);

        MostrarFinal(nave, enemigos);
    }

    public void MoverOvni(Ovni ovni)
    {
        if (ovni.GetActivo())
        {
            if (ovni.GetX() < Parametros.ANCHO - ovni.GetImagen().Length - 1)
                ovni.MoverA(ovni.GetX() + 1, ovni.GetY());
            else
            {
                ovni.SetActivo(false);
                ovni.Borrar();
            }
        }
        else if (Parametros.random.Next(0, 300) == 0)
        {
            ovni.SetActivo(true);
            ovni.MoverA(0, 1);
        }
    }

    public void ComprobarColisionConOvni(Nave nave, Ovni ovni)
    {
        Disparo d = nave.GetDisparo();
        if (ovni.GetActivo() && d.GetActivo() && ovni.ColisionaCon(d))
        {
            ovni.SetActivo(false);
            ovni.Borrar();
            d.SetActivo(false);
            d.MoverA(0, 0);
            nave.SetPuntos(nave.GetPuntos() + Parametros.PUNTOS_OVNI);
        }
    }

    public void Actualizaciones(Nave nave)
    {
        Console.SetCursorPosition(0, 0);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Puntos: {0}", nave.GetPuntos());

        Console.SetCursorPosition(Parametros.ANCHO - 10, 0);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Vidas: {0}", nave.GetVidas());

        Console.ResetColor();
    }

    public void DibujarElementos(Nave nave, BloqueEnemigos enemigos, TorreDefensiva[] torreDefensivas, Ovni ovni)
    {
        nave.Dibujar();
        enemigos.Dibujar();
        foreach (TorreDefensiva t in torreDefensivas)
            t.Dibujar();
        ovni.Dibujar();
    }

    public void MostrarFinal(Nave nave, BloqueEnemigos enemigos)
    {
        ConsoleKeyInfo tecla;

        Console.Clear();
        for (int i = 0; i < 5; i++)
            Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("------------------------------------------");
        if (!enemigos.QuedanEnemigos())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("¡Has ganado!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("GAME OVER");
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Puntos: {0}", nave.GetPuntos());
        Console.WriteLine("Pulse ENTER para volver al menú");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("------------------------------------------");
        Console.ResetColor();

        do
        {
            tecla = Console.ReadKey(true);
        }
        while (tecla.Key != ConsoleKey.Enter);
    }
}