// ************************************************************************
// Practica 07
// Emily Jaramillo
// Fecha de realización: 02/06/2026
// Fecha de entrega: 03/06/2026
//
// RESULTADOS
//
// Se completó satisfactoriamente el curso introductorio de GitHub en
// Learn Microsoft, adquiriendo conocimientos sobre los conceptos
// fundamentales del control de versiones, tales como repositorios,
// commits, ramas, sincronización y colaboración en proyectos de software.
//
// Se clonó correctamente el repositorio proporcionado por el docente
// utilizando Visual Studio, permitiendo trabajar sobre el proyecto
// existente y comprender el proceso de obtención y administración de
// código almacenado en un repositorio remoto.
//
// Se realizaron modificaciones en la estructura del proyecto mediante
// la creación de la clase Protocolo, centralizando en ella la lógica
// de comunicación entre el cliente y el servidor. Además, se trasladaron
// los métodos HazOperacion y ResolverPedido, cumpliendo con los
// requerimientos establecidos para la práctica.
//
// Se efectuó la revisión, corrección y documentación del código fuente,
// incorporando comentarios descriptivos y aplicando convenciones de
// programación que mejoran la legibilidad, organización y mantenimiento
// del proyecto.
//
// Se verificó el funcionamiento correcto de la aplicación cliente-servidor
// después de las modificaciones realizadas, comprobando la autenticación
// de usuarios, la validación de placas, el cálculo de restricciones
// vehiculares y el conteo de solicitudes efectuadas por los clientes.
//
// Finalmente, los cambios desarrollados fueron gestionados mediante
// GitHub y publicados exitosamente en un repositorio remoto propio.
//
// CONCLUSIONES
//
// La utilización de GitHub permitió adquirir conocimientos prácticos
// sobre el control de versiones, comprendiendo la importancia de
// registrar, organizar y respaldar los cambios realizados en un
// proyecto de software. Esto facilita el trabajo ordenado durante el
// desarrollo y reduce el riesgo de pérdida de información.
//
// La modificación del proyecto mediante la creación de la clase
// Protocolo permitió mejorar la estructura y organización del código,
// ya que las funciones relacionadas con la comunicación entre cliente
// y servidor fueron centralizadas en una sola clase. Esto contribuye
// a una mejor mantenibilidad, reutilización y escalabilidad de la
// aplicación.
//
// La integración de GitHub con Visual Studio demostró ser una
// herramienta eficiente para la gestión de proyectos, permitiendo
// realizar commits, sincronizar cambios con repositorios remotos y
// mantener un historial detallado de las modificaciones efectuadas
// durante el desarrollo de la práctica.
//
// RECOMENDACIONES
//
// Mantener una adecuada documentación del código mediante comentarios
// claros y descriptivos, siguiendo las convenciones de programación
// establecidas, con el fin de facilitar la comprensión, el mantenimiento
// y futuras modificaciones del proyecto.
//
// Realizar commits frecuentes y utilizar mensajes descriptivos en cada
// uno de ellos, de manera que sea posible identificar fácilmente los
// cambios realizados y mantener un historial de versiones organizado
// y comprensible.
//
// Antes de sincronizar los cambios con el repositorio remoto, se
// recomienda ejecutar pruebas de funcionamiento tanto en el cliente
// como en el servidor para verificar que las modificaciones
// implementadas no introduzcan errores y que el sistema continúe
// operando correctamente.
//
// BIBLIOGRAFÍA
//
// [1] Microsoft. (s. f.). Introduction to GitHub. Microsoft Learn.
//     Recuperado el 2 de junio de 2026, de
//     https://learn.microsoft.com/en-us/training/modules/introduction-to-github/
//
// [2] Microsoft. (s. f.). Clonar un repositorio de Git en Visual Studio.
//     Microsoft Learn. Recuperado el 2 de junio de 2026, de
//     https://learn.microsoft.com/es-es/visualstudio/version-control/
//     git-clone-repository?view=vs-2022
//
// [3] Mejía, D. (s. f.). AD_PA01_2024A [Repositorio de código fuente].
//     GitHub. Recuperado el 2 de junio de 2026, de
//     https://github.com/rk2k33/AD_PA01_2024A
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