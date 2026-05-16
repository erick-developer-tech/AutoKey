using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AutoKey
{
    public partial class Form1 : Form
    {
        // Importamos funciones necesarias para usar atajos
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // Identificadores únicos para nuestros atajos
        private const int HOTKEY_INICIAR_ID = 1;
        private const int HOTKEY_DETENER_ID = 2;

        // Valores de teclas virtuales de Windows (Virtual Keys)
        private const int VK_F1 = 0x70; // Tecla F1
        private const int VK_F2 = 0x71; // Tecla F2
        public Form1()
        {
            InitializeComponent();
        }

        // Captura los mensajes del sistema operativo (incluyendo los Hotkeys)
        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == HOTKEY_INICIAR_ID)
                {
                    buttonIniciar.PerformClick();
                }
                else if (id == HOTKEY_DETENER_ID)
                {
                    buttonDetener.PerformClick();
                }
            }
            base.WndProc(ref m);
        }

        private void buttonIniciar_Click(object sender, EventArgs e)
        {
            textBoxRespuestas.Clear(); // Limpia el TextBox de respuestas cada vez que se inicia el proceso
            textBoxRespuestas.AppendText($"Proceso iniciado. Enviando tecla {textBoxLetra}" + Environment.NewLine); // Mensaje de inicio
            timerRepeticion.Interval = (int)numericUpDownTiempo.Value;
            timerRepeticion.Start(); //Inicia el timer

            buttonIniciar.Enabled = false;
            buttonIniciar.BackColor = System.Drawing.Color.LightGray;
            buttonDetener.BackColor = System.Drawing.Color.Salmon; 
        }

        private void buttonDetener_Click(object sender, EventArgs e)
        {
            textBoxRespuestas.Clear(); // Limpia el TextBox de respuestas cada vez que se inicia el proceso
            textBoxRespuestas.AppendText("Proceso detenido." + Environment.NewLine); // Mensaje de detención
            timerRepeticion.Stop(); //Detiene el timer
            buttonIniciar.Enabled = true;
            buttonIniciar.BackColor = System.Drawing.Color.LightGreen;
            buttonDetener.BackColor = System.Drawing.Color.LightGray;
        }

        private void timerRepeticion_Tick(object sender, EventArgs e)
        {
            try
            {
                string letra = textBoxLetra.Text;

                // Validamos que el usuario haya escrito algo para evitar errores
                if (string.IsNullOrEmpty(letra))
                {
                    textBoxRespuestas.Clear();
                    timerRepeticion.Stop(); // Detener el timer si está vacío para evitar bucles de advertencias
                    textBoxRespuestas.AppendText("Por favor, ingresa una letra o palabra para enviar." + Environment.NewLine);
                }
                else
                {
                    SendKeys.Send(letra);
                }
            }
            catch (Exception ex)
            {
                // Detiene el timer en caso de error
                timerRepeticion.Stop();
                textBoxRespuestas.Clear();
                textBoxRespuestas.AppendText($"Error al enviar la tecla: {ex.Message}{Environment.NewLine}");
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                buttonIniciar.PerformClick();
            }
            else if (e.KeyCode == Keys.F2)
            {
                buttonDetener.PerformClick();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 0 significa que no requiere combinar con Alt, Ctrl o Shift
            RegisterHotKey(this.Handle, HOTKEY_INICIAR_ID, 0, VK_F1);
            RegisterHotKey(this.Handle, HOTKEY_DETENER_ID, 0, VK_F2);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Es importante liberar los atajos registrados para evitar conflictos con otras aplicaciones
            UnregisterHotKey(this.Handle, HOTKEY_INICIAR_ID);
            UnregisterHotKey(this.Handle, HOTKEY_DETENER_ID);
        }
    }
}
