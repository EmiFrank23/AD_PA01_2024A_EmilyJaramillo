using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Protocolo;

namespace Servidor
{
    class Servidor
    {
        // Objeto encargado de escuchar las conexiones de los clientes
        private static TcpListener escuchador;

        static void Main(string[] args)
        {
            try
            {
                // Configura el servidor para escuchar en el puerto 8080
                escuchador = new TcpListener(IPAddress.Any, 8080);

                // Inicia la escucha de conexiones entrantes
                escuchador.Start();

                Console.WriteLine("Servidor iniciado en el puerto 8080...");

                // Mantiene al servidor en ejecución permanente
                while (true)
                {
                    // Espera la conexión de un cliente
                    TcpClient cliente = escuchador.AcceptTcpClient();

                    Console.WriteLine(
                        "Cliente conectado: " +
                        cliente.Client.RemoteEndPoint);

                    // Crea un hilo independiente para atender al cliente
                    Thread hiloCliente =
                        new Thread(ManipuladorCliente);

                    hiloCliente.Start(cliente);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine(
                    "Error de socket al iniciar el servidor: "
                    + ex.Message);
            }
            finally
            {
                // Detiene el servidor cuando finaliza la aplicación
                escuchador?.Stop();
            }
        }

        /// Atiende las solicitudes enviadas por un cliente.
        private static void ManipuladorCliente(object obj)
        {
            TcpClient cliente = (TcpClient)obj;
            NetworkStream flujo = null;

            // Instancia de la clase Protocolo encargada de procesar pedidos
            Protocolo.Protocolo protocolo =
                new Protocolo.Protocolo();

            try
            {
                // Obtiene el flujo de comunicación con el cliente
                flujo = cliente.GetStream();

                byte[] bufferTx;
                byte[] bufferRx = new byte[1024];
                int bytesRx;

                // Mantiene la comunicación mientras existan datos
                while ((bytesRx = flujo.Read(
                    bufferRx,
                    0,
                    bufferRx.Length)) > 0)
                {
                    // Convierte los bytes recibidos en texto
                    string mensajeRx =
                        Encoding.UTF8.GetString(
                            bufferRx,
                            0,
                            bytesRx);

                    // Convierte el mensaje recibido en un objeto Pedido
                    Pedido pedido =
                        Pedido.Procesar(mensajeRx);

                    Console.WriteLine(
                        "Se recibió: " + pedido);

                    // Obtiene la dirección del cliente
                    string direccionCliente =
                        cliente.Client.RemoteEndPoint.ToString();

                    // Procesa el pedido y genera una respuesta
                    Respuesta respuesta =
                        protocolo.ResolverPedido(
                            pedido,
                            direccionCliente);

                    Console.WriteLine(
                        "Se envió: " + respuesta);

                    // Convierte la respuesta a bytes para transmitirla
                    bufferTx = Encoding.UTF8.GetBytes(
                        respuesta.ToString());

                    // Envía la respuesta al cliente
                    flujo.Write(
                        bufferTx,
                        0,
                        bufferTx.Length);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine(
                    "Error de socket al manejar el cliente: "
                    + ex.Message);
            }
            finally
            {
                // Libera los recursos utilizados por el cliente
                flujo?.Close();
                cliente?.Close();
            }
        }
    }
}