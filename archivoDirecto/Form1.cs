using System.Text;

namespace archivoDirecto
{
    public partial class Form1 : Form
    {
        const string archivo = "datos.dat";
        const int maxRegistros = 100;
        const int nombreLongitud = 20;
        const int tamañoRegistro = 4 + (nombreLongitud * 2) + 4; // ID + Nombre + Edad

        public Form1()
        {
            InitializeComponent();
        }

        static int CalcularPosicion(int id) => id % maxRegistros;

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id) || !int.TryParse(txtEdad.Text, out int edad))
            {
                MessageBox.Show("ID y Edad deben ser números.");
                return;
            }

            string nombre = txtNombre.Text.PadRight(nombreLongitud).Substring(0, nombreLongitud);

            int posicion = CalcularPosicion(id) * tamañoRegistro;

            using (FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs, Encoding.Unicode))
            {
                fs.Seek(posicion, SeekOrigin.Begin);

                bw.Write(id);

                bw.Write(nombre.ToCharArray());

                bw.Write(edad);
            }

            MessageBox.Show("Registro insertado correctamente.");
            Mostrar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("El ID debe ser un número.");
                return;
            }

            int posicion = CalcularPosicion(id) * tamañoRegistro;

            using (FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read))
            {
                if (fs.Length < posicion + tamañoRegistro)
                {
                    MessageBox.Show("Registro no encontrado.");
                    return;
                }

                fs.Seek(posicion, SeekOrigin.Begin);
                using (BinaryReader br = new BinaryReader(fs, Encoding.UTF8, true))
                {
                    int idLeido = br.ReadInt32();
                    char[] nombreChars = br.ReadChars(nombreLongitud);
                    int edadLeida = br.ReadInt32();

                    if (idLeido == 0)
                    {
                        MessageBox.Show("Registro eliminado.");
                        return;
                    }

                    txtNombre.Text = new string(nombreChars).Trim();
                    txtEdad.Text = edadLeida.ToString();
                }
            }

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            Mostrar();
        }
        private void Mostrar()
        {
            dataGridView1.Rows.Clear();

            using (FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read))
            using (BinaryReader br = new BinaryReader(fs, Encoding.Unicode))
            {
                for (int i = 0; i < maxRegistros; i++)
                {
                    if (fs.Position + tamañoRegistro > fs.Length) break;

                    int id = br.ReadInt32();
                    char[] nombreChars = br.ReadChars(nombreLongitud);
                    int edad = br.ReadInt32();

                    if (id != 0)
                    {
                        string nombre = new string(nombreChars).Trim();
                        dataGridView1.Rows.Add(id, nombre, edad);
                    }
                }
            }
        }
    }
}