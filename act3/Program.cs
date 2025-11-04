using System;

public class PedidoEventArgs : EventArgs
{
    public string Cliente { get; set; }
    public string Detalles { get; set; }
}

public class GestorPedidos
{
    public event EventHandler<PedidoEventArgs> PedidoConfirmado;

    public void ConfirmarPedido(string cliente, string detalles)
    {
        PedidoConfirmado?.Invoke(this, new PedidoEventArgs { Cliente = cliente, Detalles = detalles });
    }
}

public class ServicioCocina
{
    public void PrepararPedido(object sender, PedidoEventArgs e)
    {
        Console.WriteLine($"Preparando pedido para {e.Cliente} ({e.Detalles})");
    }
}

public class ServicioNotificacionCliente
{
    public void NotificarCliente(object sender, PedidoEventArgs e)
    {
        Console.WriteLine($"Pedido confirmado para {e.Cliente}");
    }
}

class Program
{
    static void Main()
    {
        var gestor = new GestorPedidos();
        var cocina = new ServicioCocina();
        var notificacion = new ServicioNotificacionCliente();

        gestor.PedidoConfirmado += cocina.PrepararPedido;
        gestor.PedidoConfirmado += notificacion.NotificarCliente;

        gestor.ConfirmarPedido("Juan Antonio", "Hamburguesa con papas");
    }
}
