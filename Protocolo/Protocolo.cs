// ************************************************************************
// Practica 07
// Emily Jaramillo
// Fecha de realización: 01/06/2026
// Fecha de entrega: 03/06/2026
//
//RESULTADOS:
// * Se completó el curso introductorio de GitHub en Learn Microsoft,
//   comprendiendo los conceptos básicos de repositorios, commits,
//   ramas y control de versiones.
// * Se clonó correctamente el repositorio proporcionado y se realizaron
//   modificaciones en el código fuente utilizando Visual Studio.
// * Se implementó la nueva clase Protocolo en el proyecto, trasladando
//   los métodos HazOperacion y ResolverPedido para centralizar la lógica
//   de comunicación entre cliente y servidor.
// * Se corrigieron errores detectados en el proyecto y se documentó el
//   código mediante comentarios siguiendo las convenciones de programación.
// * Finalmente, los cambios fueron gestionados mediante GitHub y cargados
//   exitosamente al repositorio remoto.
//
// CONCLUSIONES:
// * GitHub es una herramienta fundamental para el control de versiones,
//   ya que permite administrar cambios en el código fuente de manera
//   organizada y segura.
// * La integración de GitHub con Visual Studio facilita el trabajo de
//   desarrollo, permitiendo realizar seguimiento de modificaciones,
//   sincronización de proyectos y respaldo del código.
//
// RECOMENDACIONES:
// * Mantener una adecuada documentación y comentarios en el código para
//   facilitar su comprensión, mantenimiento y futuras modificaciones.
// * Realizar commits frecuentes y descriptivos en GitHub para llevar un
//   control ordenado de los cambios realizados durante el desarrollo
//   del proyecto.
// ************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Protocolo
{
    // Representa una solicitud enviada entre cliente y servidor
    public class Pedido
    {
        public string Comando { get; set; }
        public string[] Parametros { get; set; }

        // Convierte un mensaje de texto recibido en un objeto Pedido
        public static Pedido Procesar(string mensaje)
        {
            var partes = mensaje.Split(' ');

            return new Pedido
            {
                Comando = partes[0].ToUpper(),
                Parametros = partes.Skip(1).ToArray()
            };
        }

        // Convierte el pedido en una cadena de texto para transmisión
        public override string ToString()
        {
            return $"{Comando} {string.Join(" ", Parametros)}";
        }
    }

    // Representa la respuesta enviada por el servidor al cliente
    public class Respuesta
    {
        public string Estado { get; set; }
        public string Mensaje { get; set; }

        // Convierte la respuesta en una cadena de texto para transmisión
        public override string ToString()
        {
            return $"{Estado} {Mensaje}";
        }
    }

    // Implementa las operaciones de comunicación y procesamiento
    // de solicitudes entre cliente y servidor
    public class Protocolo
    {
        // Almacena la cantidad de consultas realizadas por cada cliente
        private static readonly Dictionary<string, int> listadoClientes =
            new Dictionary<string, int>();

        // Envía un pedido al servidor y espera una respuesta
        public Respuesta HazOperacion(Pedido pedido, NetworkStream flujo)
        {
            // Verifica que exista una conexión activa
            if (flujo == null)
            {
                return null;
            }

            try
            {
                // Convierte el pedido en bytes para su transmisión
                byte[] bufferTx = Encoding.UTF8.GetBytes(
                    pedido.Comando + " " +
                    string.Join(" ", pedido.Parametros));

                // Envía el pedido al servidor
                flujo.Write(bufferTx, 0, bufferTx.Length);

                // Buffer utilizado para recibir la respuesta
                byte[] bufferRx = new byte[1024];

                // Lee la respuesta enviada por el servidor
                int bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length);

                // Convierte la respuesta recibida de bytes a texto
                string mensaje =
                    Encoding.UTF8.GetString(bufferRx, 0, bytesRx);

                var partes = mensaje.Split(' ');

                // Construye el objeto Respuesta
                return new Respuesta
                {
                    Estado = partes[0],
                    Mensaje = string.Join(" ", partes.Skip(1).ToArray())
                };
            }
            catch
            {
                // Retorna null en caso de error de comunicación
                return null;
            }
        }

        // Procesa un pedido recibido por el servidor y genera una respuesta
        public Respuesta ResolverPedido(
            Pedido pedido,
            string direccionCliente)
        {
            // Respuesta por defecto cuando el comando no es reconocido
            Respuesta respuesta = new Respuesta
            {
                Estado = "NOK",
                Mensaje = "Comando no reconocido"
            };

            switch (pedido.Comando)
            {
                case "INGRESO":

                    // Verifica las credenciales del usuario
                    if (pedido.Parametros.Length == 2 &&
                        pedido.Parametros[0] == "root" &&
                        pedido.Parametros[1] == "admin20")
                    {
                        respuesta = new Random().Next(2) == 0
                            ? new Respuesta
                            {
                                Estado = "OK",
                                Mensaje = "ACCESO_CONCEDIDO"
                            }
                            : new Respuesta
                            {
                                Estado = "NOK",
                                Mensaje = "ACCESO_NEGADO"
                            };
                    }
                    else
                    {
                        respuesta.Mensaje = "ACCESO_NEGADO";
                    }

                    break;

                case "CALCULO":

                    // Verifica que se hayan recibido los tres parámetros esperados
                    if (pedido.Parametros.Length == 3)
                    {
                        string placa = pedido.Parametros[2];

                        // Valida el formato de la placa
                        if (ValidarPlaca(placa))
                        {
                            // Determina el día de restricción
                            byte indicadorDia = ObtenerIndicadorDia(placa);

                            respuesta = new Respuesta
                            {
                                Estado = "OK",
                                Mensaje = $"{placa} {indicadorDia}"
                            };

                            // Incrementa el contador de consultas del cliente
                            ContadorCliente(direccionCliente);
                        }
                        else
                        {
                            respuesta.Mensaje = "Placa no válida";
                        }
                    }

                    break;

                case "CONTADOR":

                    // Retorna el número de consultas realizadas por el cliente
                    if (listadoClientes.ContainsKey(direccionCliente))
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "OK",
                            Mensaje = listadoClientes[direccionCliente].ToString()
                        };
                    }
                    else
                    {
                        respuesta.Mensaje = "No hay solicitudes previas";
                    }

                    break;
            }

            return respuesta;
        }

        // Verifica que la placa tenga el formato ABC1234
        private bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(placa, @"^[A-Z]{3}[0-9]{4}$");
        }

        // Obtiene el día de restricción según el último dígito de la placa
        private byte ObtenerIndicadorDia(string placa)
        {
            int ultimoDigito = int.Parse(placa.Substring(6, 1));

            switch (ultimoDigito)
            {
                case 1:
                case 2:
                    return 0b00100000; // Lunes

                case 3:
                case 4:
                    return 0b00010000; // Martes

                case 5:
                case 6:
                    return 0b00001000; // Miércoles

                case 7:
                case 8:
                    return 0b00000100; // Jueves

                case 9:
                case 0:
                    return 0b00000010; // Viernes

                default:
                    return 0;
            }
        }

        // Incrementa el número de consultas realizadas por un cliente
        private void ContadorCliente(string direccionCliente)
        {
            if (listadoClientes.ContainsKey(direccionCliente))
            {
                listadoClientes[direccionCliente]++;
            }
            else
            {
                listadoClientes[direccionCliente] = 1;
            }
        }
    }
}