using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.DIP
{
    public interface IMensajero
    {
        void Enviar(string destino, string mensaje);
    }

    public class SmtpClienteRefactorizado : IMensajero
    {
        public void Enviar(string destino, string mensaje)
        {
            Console.WriteLine($"Enviando via SMTP a {destino}: {mensaje}");
        }
    }

    public class ApiCorreoExterno : IMensajero
    {
        public void Enviar(string destino, string mensaje)
        {
            Console.WriteLine($"Enviando via API externa a {destino}: {mensaje}");
        }
    }

    public class EnvioDeCorreoRefactorizado
    {
        private readonly IMensajero _mensajero;

        public EnvioDeCorreoRefactorizado(IMensajero mensajero)
        {
            _mensajero = mensajero;
        }

        public void EnviarCorreo(string destino, string mensaje)
        {
            _mensajero.Enviar(destino, mensaje);
        }
    }
}