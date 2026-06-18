namespace Unidad6
{
    public partial class Form1 : Form
    {
        private readonly List<Contacto> _contactos = new();
        private readonly string _rutaArchivo;

        public Form1()
        {
            InitializeComponent();
            _rutaArchivo = Path.Combine(Application.StartupPath, "contactos.dat");
            ActualizarTabla();
            Escribir("Practica lista. Agrega contactos y guardalos en un archivo binario.");
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                Contacto contacto = CrearContacto();
                _contactos.Add(contacto);
                ActualizarTabla();
                LimpiarCampos();
                Escribir($"Contacto agregado: {contacto.Nombre}");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato invalido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_contactos.Count == 0)
                {
                    throw new InvalidOperationException("No hay contactos para guardar.");
                }

                using FileStream archivo = new(_rutaArchivo, FileMode.Create, FileAccess.Write);
                using BinaryWriter escritor = new(archivo);

                escritor.Write(_contactos.Count);

                foreach (Contacto contacto in _contactos)
                {
                    escritor.Write(contacto.Nombre);
                    escritor.Write(contacto.Telefono);
                    escritor.Write(contacto.Correo);
                }

                Escribir($"Archivo binario guardado. Contactos: {_contactos.Count}");
                MessageBox.Show("Contactos guardados correctamente.", "Unidad 6", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError($"No hay permiso para guardar: {ex.Message}");
            }
            catch (IOException ex)
            {
                MostrarError($"Error al escribir el archivo: {ex.Message}");
            }
        }

        private void btnLeer_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_rutaArchivo))
                {
                    throw new FileNotFoundException("Todavia no existe el archivo binario. Primero guarda contactos.");
                }

                List<Contacto> contactosLeidos = new();

                using FileStream archivo = new(_rutaArchivo, FileMode.Open, FileAccess.Read);
                using BinaryReader lector = new(archivo);

                int total = lector.ReadInt32();

                for (int i = 0; i < total; i++)
                {
                    contactosLeidos.Add(new Contacto
                    {
                        Nombre = lector.ReadString(),
                        Telefono = lector.ReadString(),
                        Correo = lector.ReadString()
                    });
                }

                _contactos.Clear();
                _contactos.AddRange(contactosLeidos);
                ActualizarTabla();
                Escribir($"Archivo binario leido. Contactos recuperados: {_contactos.Count}");
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "Archivo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (EndOfStreamException ex)
            {
                MostrarError($"El archivo esta incompleto o danado: {ex.Message}");
            }
            catch (IOException ex)
            {
                MostrarError($"Error al leer el archivo: {ex.Message}");
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            _contactos.Clear();
            ActualizarTabla();
            txtMensajes.Clear();
            LimpiarCampos();
            Escribir("Pantalla limpia. El archivo guardado no se elimina.");
        }

        private Contacto CrearContacto()
        {
            string nombre = txtNombre.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("Escribe el nombre del contacto.");
            }

            if (string.IsNullOrWhiteSpace(telefono))
            {
                throw new ArgumentException("Escribe el telefono del contacto.");
            }

            if (!correo.Contains('@') || !correo.Contains('.'))
            {
                throw new ArgumentException("Escribe un correo valido.");
            }

            return new Contacto
            {
                Nombre = nombre,
                Telefono = telefono,
                Correo = correo
            };
        }

        private void ActualizarTabla()
        {
            dgvContactos.DataSource = null;
            dgvContactos.DataSource = _contactos.ToList();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtNombre.Focus();
        }

        private void Escribir(string mensaje)
        {
            txtMensajes.AppendText($"{DateTime.Now:HH:mm:ss} - {mensaje}{Environment.NewLine}");
        }

        private void MostrarError(string mensaje)
        {
            Escribir(mensaje);
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
