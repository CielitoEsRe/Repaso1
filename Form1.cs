namespace Repaso1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Leer()
        {
        }

        private void Guardar()
        {
        }
        private void leeer()
        {
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Leer();
        }
        private void Mostrar(){
            dataGridView1.DataSource = null;
            
        }


        private void buttonIngresarEmpleado_Click(object sender, EventArgs e)
        {
            Empleado empleado = new Empleado();

        }
    }
}
