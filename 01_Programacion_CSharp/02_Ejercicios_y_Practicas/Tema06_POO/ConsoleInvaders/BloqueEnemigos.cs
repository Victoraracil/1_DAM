using System;
using System.Drawing;
using System.Threading;

class BloqueEnemigos
{   
    private Enemigo[,] enemigos;
    private int direccion;
    private Disparo disparo;
    public BloqueEnemigos()
    {
        enemigos = new Enemigo[3, 10];
        disparo = new Disparo();
        for (int i = 0; i < enemigos.GetLength(0); i++)
        {
            for (int j = 0; j < enemigos.GetLength(1); j++)
            {
                // Creamos 3 filas de enemigos, en cada una de un tipo diferente
                if (i == 0)
                    enemigos[i, j] = new EnemigoTipo1(j * Parametros.SEPARACION_ENEMIGOS, 5, "]_[", ConsoleColor.Red);
                else if (i == 1)
                    enemigos[i, j] = new EnemigoTipo2(j * Parametros.SEPARACION_ENEMIGOS, 7, "].[", ConsoleColor.Yellow);
                else
                    enemigos[i, j] = new EnemigoTipo3(j * Parametros.SEPARACION_ENEMIGOS, 9, ")-(", ConsoleColor.Green);
            }
        }

        direccion = 1;
    }

    // Obtiene el enemigo con una X más a la izquierda que el resto
    private Enemigo GetEnemigoIzquierdo()
    {
        Enemigo elegido = null;
        int minX = Parametros.ANCHO;

        for (int i = 0; i < enemigos.GetLength(0); i++)
            for (int j = 0; j < enemigos.GetLength(1); j++)
            {
                if (enemigos[i, j].GetX() < minX && enemigos[i, j].GetActivo())
                {
                    minX = enemigos[i, j].GetX();
                    elegido = enemigos[i, j];
                }
            }
        return elegido;
    }

    // Obtiene el enemigo con una X más a la derecha que el resto
    private Enemigo GetEnemigoDerecho()
    {
        Enemigo elegido = null;
        int maxX = -1;

        for (int i = 0; i < enemigos.GetLength(0); i++)
            for (int j = 0; j < enemigos.GetLength(1); j++)
            {
                if (enemigos[i, j].GetX() > maxX && enemigos[i, j].GetActivo())
                {
                    maxX = enemigos[i, j].GetX();
                    elegido = enemigos[i, j];
                }
            }
        return elegido;
    }

    // Mover el bloque de enemigos
    public void Mover()
    {
        Enemigo referencia;
        // Cogemos el enemigo más a la derecha o a la izquierda, dependiendo de 
        // la dirección de movimiento actual
        if (direccion > 0)
            referencia = GetEnemigoDerecho();
        else
            referencia = GetEnemigoIzquierdo();

        if (referencia == null)
            return;

        // Intentamos mover en la dirección actual si se puede. Si no, cambiamos 
        // la dirección de movimiento
        if ((referencia.GetX() < Parametros.ANCHO-
             referencia.GetImagen().Length && direccion > 0) ||
            (referencia.GetX() > 0 && direccion < 0))
        {
            // Mover a la derecha o izquierda, según la dirección
            for (int i = 0; i < enemigos.GetLength(0); i++)
                for (int j = 0; j < enemigos.GetLength(1); j++)
                {
                    enemigos[i, j].MoverA(enemigos[i, j].GetX() + direccion,
                        enemigos[i, j].GetY());
                }
        }
        else
        {
            // Cambiar la dirección de movimiento y bajar una fila
            direccion = -direccion;
            for (int i = 0; i < enemigos.GetLength(0); i++)
                for (int j = 0; j < enemigos.GetLength(1); j++)
                {
                    enemigos[i, j].MoverA(enemigos[i, j].GetX(),
                        enemigos[i, j].GetY() + 1);
                }
        }
    }

    // Dibujar el bloque de enemigos
    public void Dibujar()
    {
        for (int i = 0; i < enemigos.GetLength(0); i++)
            for (int j = 0; j < enemigos.GetLength(1); j++)
                enemigos[i, j].Dibujar();

        disparo.Dibujar();
    }
    public void IntentarDisparo()
    {
        int j;

        if (!disparo.GetActivo())
        {
            // Recorremos los enemigos activos, y a cada uno le damos el 10% 
            // de probabilidades de generar un disparo
            for (int i = 0; i < enemigos.GetLength(0); i++)
            {
                j = 0;
                while (j < enemigos.GetLength(1) && !disparo.GetActivo())
                {
                    if (enemigos[i, j].GetActivo())
                    {
                        int num = Parametros.random.Next(0, 10);
                        if (num >= 9)
                        {
                            disparo.MoverA(enemigos[i, j].GetX(),
                                enemigos[i, j].GetY() + 1);
                            disparo.SetActivo(true);
                        }
                    }
                    j++;
                }
            }
        }
    }

    // Mueve el disparo hacia abajo
    public void MoverDisparo()
    {
        if (disparo.GetActivo())
        {
            if (disparo.GetY() < Parametros.ALTO - 1)
                disparo.MoverA(disparo.GetX(), disparo.GetY() + 1);
            else
            {
                disparo.SetActivo(false);
                disparo.MoverA(0, 0);
            }
        }
    }
    public void ComprobarColisionConNave(Nave nave)
    {
        if (disparo.GetActivo() && nave.ColisionaCon(disparo))
        {
            disparo.SetActivo(false);
            disparo.MoverA(0, 0);
            nave.SetVidas(nave.GetVidas() - 1);
            nave.MoverA(Parametros.ANCHO / 2, nave.GetY());
        }
    }

    public void ComprobarColisionConDisparo(Nave nave)
    {
        Disparo d = nave.GetDisparo();
        for (int i = 0; i < enemigos.GetLength(0); i++)
            for (int j = 0; j < enemigos.GetLength(1); j++)
            {
                if (d.GetActivo() && enemigos[i, j].GetActivo() && enemigos[i, j].ColisionaCon(d))
                {
                    enemigos[i, j].SetActivo(false);
                    enemigos[i, j].Borrar();
                    d.SetActivo(false);
                    d.MoverA(0, 0);

                    if (enemigos[i, j] is EnemigoTipo1)
                        nave.SetPuntos(nave.GetPuntos() + Parametros.PUNTOS_ENEMIGO1);
                    else if (enemigos[i, j] is EnemigoTipo2)
                        nave.SetPuntos(nave.GetPuntos() + Parametros.PUNTOS_ENEMIGO2);
                    else
                        nave.SetPuntos(nave.GetPuntos() + Parametros.PUNTOS_ENEMIGO3);
                }
            }
    }

    public bool QuedanEnemigos()
    {
        for (int i = 0; i < enemigos.GetLength(0); i++)
            for (int j = 0; j < enemigos.GetLength(1); j++)
                if (enemigos[i, j].GetActivo())
                    return true;
        return false;
    }

    // Mira si algún enemigo ha bajado hasta la Y indicada
    public bool HanLlegadoA(int y)
    {
        for (int i = 0; i < enemigos.GetLength(0); i++)
            for (int j = 0; j < enemigos.GetLength(1); j++)
                if (enemigos[i, j].GetActivo() && enemigos[i, j].GetY() >= y)
                    return true;
        return false;
    }

    public Disparo GetDisparo()
    {
        return disparo;
    }

    // Quita los disparos activos cuando la nave ha sido alcanzada
    public void LimpiarDisparos(Disparo[] disparos)
    {
        foreach (Disparo d in disparos)
        {
            d.SetActivo(false);
            d.MoverA(0, 0);
        }
    }
    public void ComprobarColisionConTorres(TorreDefensiva[] torres, Disparo[] disparos)
    {
        foreach (TorreDefensiva t in torres)
        {
            foreach (Disparo d in disparos)
            {
                if (d.GetActivo() && t.ColisionaCon(d))
                {
                    d.SetActivo(false);
                    d.MoverA(0, 0);
                }
            }
        }
    }
}
