using System;
using System.Linq;
using System.Windows.Forms;
using System.Net.Sockets;
using Protocolo;

namespace Cliente
{
    // Formulario principal del sistema Hoy No Circula
    public partial class FrmValidador : Form
    {
        // Cliente TCP utilizado para conectarse al servidor
        private TcpClient remoto;

        // Flujo de comunicación con el servidor
        private NetworkStream flujo;

        // Objeto que implementa las operaciones del protocolo
        private Protocolo.Protocolo protocolo;

        public FrmValidador()
        {
            InitializeComponent();

            // Inicializa la clase Protocolo
            protocolo = new Protocolo.Protocolo();
        }

        // Se ejecuta al cargar el formulario
        private void FrmValidador_Load(object sender, EventArgs e)
        {
            try
            {
                // Intenta conectarse al servidor local
                remoto = new TcpClient("127.0.0.1", 8080);
                flujo = remoto.GetStream();
            }
            catch (SocketException ex)
            {
                MessageBox.Show(
                    "No se pudo establecer conexión " + ex.Message,
                    "ERROR");
            }

            // Deshabilita los controles hasta que el usuario inicie sesión
            panPlaca.Enabled = false;
            chkLunes.Enabled = false;
            chkMartes.Enabled = false;
            chkMiercoles.Enabled = false;
            chkJueves.Enabled = false;
            chkViernes.Enabled = false;
            chkDomingo.Enabled = false;
            chkSabado.Enabled = false;
        }

        // Procesa el inicio de sesión del usuario
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtPassword.Text;

            // Verifica que los campos no estén vacíos
            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show(
                    "Se requiere el ingreso de usuario y contraseña",
                    "ADVERTENCIA");
                return;
            }

            // Construye el pedido de autenticación
            Pedido pedido = new Pedido
            {
                Comando = "INGRESO",
                Parametros = new[] { usuario, contraseña }
            };

            // Envía la solicitud al servidor
            Respuesta respuesta =
                protocolo.HazOperacion(pedido, flujo);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            // Verifica si el acceso fue concedido
            if (respuesta.Estado == "OK" &&
                respuesta.Mensaje == "ACCESO_CONCEDIDO")
            {
                panPlaca.Enabled = true;
                panLogin.Enabled = false;

                MessageBox.Show(
                    "Acceso concedido",
                    "INFORMACIÓN");

                txtModelo.Focus();
            }
            else if (respuesta.Estado == "NOK" &&
                     respuesta.Mensaje == "ACCESO_NEGADO")
            {
                panPlaca.Enabled = false;
                panLogin.Enabled = true;

                MessageBox.Show(
                    "No se pudo ingresar, revise credenciales",
                    "ERROR");

                txtUsuario.Focus();
            }
        }

        // Realiza la consulta de una placa
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string modelo = txtModelo.Text;
            string marca = txtMarca.Text;
            string placa = txtPlaca.Text;

            // Construye el pedido de consulta
            Pedido pedido = new Pedido
            {
                Comando = "CALCULO",
                Parametros = new[] { modelo, marca, placa }
            };

            Respuesta respuesta =
                protocolo.HazOperacion(pedido, flujo);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            // Maneja errores enviados por el servidor
            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show(
                    "Error en la solicitud.",
                    "ERROR");

                chkLunes.Checked = false;
                chkMartes.Checked = false;
                chkMiercoles.Checked = false;
                chkJueves.Checked = false;
                chkViernes.Checked = false;
            }
            else
            {
                var partes = respuesta.Mensaje.Split(' ');

                MessageBox.Show(
                    "Se recibió: " + respuesta.Mensaje,
                    "INFORMACIÓN");

                // Obtiene el indicador binario enviado por el servidor
                byte resultado = Byte.Parse(partes[1]);

                // Marca el día correspondiente
                switch (resultado)
                {
                    case 0b00100000:
                        chkLunes.Checked = true;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00010000:
                        chkMartes.Checked = true;
                        chkLunes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00001000:
                        chkMiercoles.Checked = true;
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00000100:
                        chkJueves.Checked = true;
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkViernes.Checked = false;
                        break;

                    case 0b00000010:
                        chkViernes.Checked = true;
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        break;

                    default:
                        chkLunes.Checked = false;
                        chkMartes.Checked = false;
                        chkMiercoles.Checked = false;
                        chkJueves.Checked = false;
                        chkViernes.Checked = false;
                        break;
                }
            }
        }

        // Solicita al servidor el número de consultas realizadas
        private void btnNumConsultas_Click(object sender, EventArgs e)
        {
            string mensaje = "hola";

            Pedido pedido = new Pedido
            {
                Comando = "CONTADOR",
                Parametros = new[] { mensaje }
            };

            Respuesta respuesta =
                protocolo.HazOperacion(pedido, flujo);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show(
                    "Error en la solicitud.",
                    "ERROR");
            }
            else
            {
                var partes = respuesta.Mensaje.Split(' ');

                MessageBox.Show(
                    "El número de pedidos recibidos en este cliente es "
                    + partes[0],
                    "INFORMACIÓN");
            }
        }

        // Libera los recursos de red al cerrar la aplicación
        private void FrmValidador_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (flujo != null)
                flujo.Close();

            if (remoto != null)
                if (remoto.Connected)
                    remoto.Close();
        }
    }
}