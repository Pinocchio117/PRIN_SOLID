using PRIN_SOLID.DIP;
using PRIN_SOLID.ISP;
using PRIN_SOLID.OCP;
using PRIN_SOLID.SRP;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Tienda de Videojuegos ===");

        Console.Write("Ingrese el ID del juego: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el título del juego: ");
        string titulo = Console.ReadLine();

        Console.Write("Ingrese el precio del juego: ");
        decimal precio = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Seleccione método de pago:");
        Console.WriteLine("1 - Tarjeta");
        Console.WriteLine("2 - PayPal");
        Console.WriteLine("3 - Criptomonedas");
        int opcionPago = int.Parse(Console.ReadLine());

        IProcesadorPago procesadorPago = opcionPago switch
        {
            1 => new PagoTarjeta(),
            2 => new PagoPayPal(),
            3 => new PagoCripto(),
            _ => throw new Exception("Opción de pago inválida")
        };

        Console.WriteLine("¿Desea recibir notificación por Email? (s/n)");
        bool email = Console.ReadLine().Trim().ToLower() == "s";

        Console.WriteLine("¿Desea recibir notificación por SMS? (s/n)");
        bool sms = Console.ReadLine().Trim().ToLower() == "s";

        INotificadorEmail notificadorEmail = email ? new EmailBasico() : new EmailNulo();
        INotificadorSMS notificadorSMS = sms ? new SMSBasico() : new SMSNulo();

        var juego = new Videojuego(id, titulo, precio);
        var gestor = new GestorVentas(procesadorPago, notificadorEmail, notificadorSMS);
        gestor.ProcesarVenta(juego);
    }
}
