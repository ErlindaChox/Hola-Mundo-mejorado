namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
        }
    }
}

namespace HolaMundoMejorado
{
    public class Form1 : Form
    {
        private Label lblMensaje;
        private Button btnSaludar;

        public Form1()
        {
            // Inicializar los controles
            lblMensaje = new Label();
            btnSaludar = new Button();

            // Configurar Label
            lblMensaje.Text = "Presiona el botón";
            lblMensaje.Location = new System.Drawing.Point(30, 30);
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Configurar Button
            btnSaludar.Text = "Saludar";
            btnSaludar.Location = new System.Drawing.Point(30, 70);
            btnSaludar.Click += BtnSaludar_Click; // Evento Click

            // Agregar controles al formulario
            Controls.Add(lblMensaje);
            Controls.Add(btnSaludar);

            // Configuración general del formulario
            Text = "Hola Mundo Mejorado";
            Size = new System.Drawing.Size(350, 180);
        }

        private void BtnSaludar_Click(object? sender, EventArgs e)
        {
            lblMensaje.Text = "¡Hola, WinForms!";
            btnSaludar.Enabled = false; // Deshabilitar el botón
        }
    }
}
