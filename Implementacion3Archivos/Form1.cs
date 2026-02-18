using System.IO;
using System.Windows.Forms;

namespace Implementacion3Archivos
{
    public partial class Form1 : Form
    {
        private string rutaArchivoActual;
        ArchivoSecuencialService sec = new ArchivoSecuencialService();
        ArchivoIndexadoService ind = new ArchivoIndexadoService();
        ArchivoDirectoService dir = new ArchivoDirectoService();

        public Form1()
        {
            InitializeComponent();

            cmbArchivo.Items.AddRange(new string[]
            {
                "Archivo Secuencial",
                "Archivo Indexado",
                "Archivo Directo"
            });

            cmbArchivo.SelectedIndex = 0;
            ConfigurarDgvDATAS();
            ConfigurarDgvProperties();
            ConfigurarDgvIndice();
        }

        private void ConfigurarDgvDATAS()
        {
            DgvDATAS.VirtualMode = false;
            DgvDATAS.ReadOnly = true;
            DgvDATAS.AllowUserToAddRows = false;
            DgvDATAS.AllowUserToDeleteRows = false;
            DgvDATAS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvDATAS.MultiSelect = false;
            DgvDATAS.RowHeadersVisible = false;
            DgvDATAS.Columns.Clear();
            DgvDATAS.Columns.Add("Matricula", "Matrícula");
            DgvDATAS.Columns.Add("Nombre", "Nombre");
            DgvDATAS.Columns.Add("Celular", "Celular");
        }

        private void ConfigurarDgvProperties()
        {
            DgvPropiedades.Columns.Clear();
            DgvPropiedades.Columns.Add("Propiedad", "Propiedad");
            DgvPropiedades.Columns.Add("Valor", "Valor");

            DgvPropiedades.ReadOnly = true;
            DgvPropiedades.AllowUserToAddRows = false;
            DgvPropiedades.AllowUserToDeleteRows = false;
            DgvPropiedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvPropiedades.RowHeadersVisible = false;
        }

        private void ConfigurarDgvIndice()
        {
            DgvIndice.Columns.Clear();
            DgvIndice.Columns.Add("Clave", "Clave");
            DgvIndice.Columns.Add("Posicion", "Posición");

            DgvIndice.ReadOnly = true;
            DgvIndice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvIndice.MultiSelect = false;
            DgvIndice.AllowUserToAddRows = false;
            DgvIndice.AllowUserToDeleteRows = false;
            DgvIndice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvIndice.RowHeadersVisible = false;
        }

        private void cmbArchivo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DgvIndice.Rows.Clear();
            MessageBox.Show($"Tipo de archivo cambiado a: {cmbArchivo.SelectedItem}");
        }

        private void btnCrearCarpeta_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                fbd.Description = "Seleccione la ubicación donde se creará la carpeta";

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string rutaBase = fbd.SelectedPath;
                    string nombreCarpeta = Microsoft.VisualBasic.Interaction.InputBox(
                        "Ingrese el nombre de la nueva carpeta:",
                        "Crear carpeta");

                    if (string.IsNullOrWhiteSpace(nombreCarpeta))
                    {
                        MessageBox.Show("Debe ingresar un nombre válido.",
                            "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string rutaNuevaCarpeta = Path.Combine(rutaBase, nombreCarpeta);

                    if (Directory.Exists(rutaNuevaCarpeta))
                    {
                        MessageBox.Show("La carpeta ya existe.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    Directory.CreateDirectory(rutaNuevaCarpeta);
                    MessageBox.Show("Carpeta creada correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la carpeta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Archivos CSV|*.csv|Archivos TXT|*.txt|Archivos DAT|*.dat|Todos|*.*";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        rutaArchivoActual = ofd.FileName;
                        DgvDATAS.Rows.Clear();
                        DgvIndice.Rows.Clear();

                        switch (cmbArchivo.SelectedItem.ToString())
                        {
                            case "Archivo Secuencial":
                                CargarGrid(sec.LeerTodo(rutaArchivoActual));
                                break;

                            case "Archivo Indexado":
                                CargarGrid(ind.LeerTodo(rutaArchivoActual));
                                CargarIndice(ind.ObtenerIndice(rutaArchivoActual));
                                break;

                            case "Archivo Directo":
                                CargarGrid(dir.LeerTodo(rutaArchivoActual));
                                CargarClavesPosiciones(dir.ObtenerClaveNumeroRegistro(rutaArchivoActual));
                                break;
                        }

                        MessageBox.Show("Archivo cargado correctamente.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarGrid(List<string[]> datos)
        {
            DgvDATAS.Rows.Clear();
            foreach (var fila in datos)
            {
                if (fila.Length >= 3)
                    DgvDATAS.Rows.Add(fila[0], fila[1], fila[2]);
            }
        }

        private void CargarIndice(Dictionary<string, int> indice)
        {
            DgvIndice.Rows.Clear();
            foreach (var item in indice)
            {
                DgvIndice.Rows.Add(item.Key, item.Value);
            }
        }

        private void CargarPosiciones(Dictionary<int, long> posiciones)
        {
            DgvIndice.Rows.Clear();
            foreach (var item in posiciones)
            {
                DgvIndice.Rows.Add(item.Key, item.Value);
            }
        }

        private void CargarClavesPosiciones(Dictionary<string, int> clavesPosiciones)
        {
            DgvIndice.Rows.Clear();
            foreach (var item in clavesPosiciones)
            {
                DgvIndice.Rows.Add(item.Key, $"Registro {item.Value}");
            }
        }

        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Todos los archivos (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string rutaOriginal = ofd.FileName;
                    string carpeta = Path.GetDirectoryName(rutaOriginal);
                    string extension = Path.GetExtension(rutaOriginal);

                    string nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                        "Ingrese el nuevo nombre del archivo (sin extensión):",
                        "Renombrar archivo");

                    if (string.IsNullOrWhiteSpace(nuevoNombre))
                    {
                        MessageBox.Show("Nombre no válido.");
                        return;
                    }

                    string nuevaRuta = Path.Combine(carpeta, nuevoNombre + extension);

                    if (File.Exists(nuevaRuta))
                    {
                        MessageBox.Show("Ya existe un archivo con ese nombre.");
                        return;
                    }

                    File.Move(rutaOriginal, nuevaRuta);

                    if (rutaOriginal == rutaArchivoActual)
                        rutaArchivoActual = nuevaRuta;

                    MessageBox.Show("Archivo renombrado correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al renombrar: " + ex.Message);
            }
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog1 = new OpenFileDialog();
                openFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Archivos CSV (*.csv)|*.csv|Archivos de datos (*.dat)|*.dat|Todos los archivos (*.*)|*.*";
                openFileDialog1.Title = "Seleccionar archivo a mover";

                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string rutaOrigen = openFileDialog1.FileName;

                    FolderBrowserDialog folderBrowserDialog1 = new FolderBrowserDialog();
                    folderBrowserDialog1.Description = "Seleccione la carpeta de destino";

                    if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string carpetaDestino = folderBrowserDialog1.SelectedPath;
                        string nombreArchivo = Path.GetFileName(rutaOrigen);
                        string rutaDestino = Path.Combine(carpetaDestino, nombreArchivo);

                        if (File.Exists(rutaDestino))
                        {
                            DialogResult resultado = MessageBox.Show("El archivo ya existe en la carpeta de destino. ¿Desea reemplazarlo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (resultado == DialogResult.No)
                            {
                                return;
                            }
                            File.Delete(rutaDestino);
                        }

                        File.Move(rutaOrigen, rutaDestino);

                        if (rutaOrigen == rutaArchivoActual)
                            rutaArchivoActual = rutaDestino;

                        MessageBox.Show("Archivo movido exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mover el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Todos los archivos (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filepath = ofd.FileName;
                    DialogResult resultado = MessageBox.Show("¿Desea eliminarlo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {
                        File.Delete(filepath);

                        if (filepath == rutaArchivoActual)
                        {
                            rutaArchivoActual = string.Empty;
                            DgvDATAS.Rows.Clear();
                            DgvIndice.Rows.Clear();
                        }

                        MessageBox.Show("Archivo eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog1 = new OpenFileDialog();
                openFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Archivos CSV (*.csv)|*.csv|Archivos de datos (*.dat)|*.dat|Todos los archivos (*.*)|*.*";
                openFileDialog1.Title = "Seleccionar archivo a copiar";

                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string rutaOrigen = openFileDialog1.FileName;

                    FolderBrowserDialog folderBrowserDialog1 = new FolderBrowserDialog();
                    folderBrowserDialog1.Description = "Seleccione la carpeta de destino";

                    if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string carpetaDestino = folderBrowserDialog1.SelectedPath;
                        string nombreArchivo = Path.GetFileName(rutaOrigen);
                        string rutaDestino = Path.Combine(carpetaDestino, nombreArchivo);

                        if (File.Exists(rutaDestino))
                        {
                            DialogResult resultado = MessageBox.Show("El archivo ya existe en la carpeta de destino. ¿Desea reemplazarlo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (resultado == DialogResult.No)
                            {
                                return;
                            }
                            File.Delete(rutaDestino);
                        }

                        File.Copy(rutaOrigen, rutaDestino);
                        MessageBox.Show("Archivo copiado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al copiar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Propiedades(Propiedades propiedades)
        {
            DgvPropiedades.Rows.Clear();

            FileInfo info = new FileInfo(propiedades.Ruta);

            DgvPropiedades.Rows.Add("Nombre", info.Name);
            DgvPropiedades.Rows.Add("Tipo", info.Extension);
            DgvPropiedades.Rows.Add("Ubicación", info.FullName);
            DgvPropiedades.Rows.Add("Carpeta contenedora", info.DirectoryName);
            DgvPropiedades.Rows.Add("Tamaño", (info.Length / 1024.0).ToString("F2") + " KB");
            DgvPropiedades.Rows.Add("Fecha de creación", info.CreationTime.ToString());
            DgvPropiedades.Rows.Add("Último acceso", info.LastAccessTime.ToString());

            int registros = 0;
            switch (cmbArchivo.SelectedItem.ToString())
            {
                case "Archivo Secuencial":
                    registros = sec.ObtenerRegistros(rutaArchivoActual);
                    break;
                case "Archivo Indexado":
                    registros = ind.ObtenerRegistros(rutaArchivoActual);
                    break;
                case "Archivo Directo":
                    registros = dir.ObtenerRegistros(rutaArchivoActual);
                    break;
            }

            DgvPropiedades.Rows.Add("Registros", registros);
        }

        private void btnPropiedades_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaArchivoActual))
                {
                    MessageBox.Show("No hay ningún archivo cargado.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Propiedades propiedades = new Propiedades { Ruta = rutaArchivoActual };
                Propiedades(propiedades);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCrearArchivo_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Archivo CSV|*.csv|Archivo TXT|*.txt|Archivo DAT|*.dat";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    rutaArchivoActual = sfd.FileName;

                    switch (cmbArchivo.SelectedItem.ToString())
                    {
                        case "Archivo Secuencial":
                            sec.CrearArchivo(rutaArchivoActual);
                            break;
                        case "Archivo Indexado":
                            ind.CrearArchivo(rutaArchivoActual);
                            break;
                        case "Archivo Directo":
                            dir.CrearArchivo(rutaArchivoActual);
                            break;
                    }

                    DgvDATAS.Rows.Clear();
                    DgvIndice.Rows.Clear();
                    DgvPropiedades.Rows.Clear();

                    MessageBox.Show("Archivo creado correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear archivo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaArchivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string criterio = txtBuscar.Text;
                string resultado = null;

                switch (cmbArchivo.SelectedItem.ToString())
                {
                    case "Archivo Secuencial":
                        resultado = sec.Buscar(rutaArchivoActual, criterio);
                        break;
                    case "Archivo Indexado":
                        resultado = ind.Buscar(rutaArchivoActual, criterio);
                        break;
                    case "Archivo Directo":
                        resultado = dir.Buscar(rutaArchivoActual, criterio);
                        break;
                }

                MessageBox.Show(resultado ?? "No encontrado", "Resultado de búsqueda",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaArchivoActual))
                {
                    MessageBox.Show("Debe crear o abrir un archivo primero.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string matricula = txtClave.Text;
                string nombre = txtInformacion.Text;
                string celular = txtInformacion2.Text;

                if (string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show("La matrícula y nombre son obligatorios.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                switch (cmbArchivo.SelectedItem.ToString())
                {
                    case "Archivo Secuencial":
                        sec.Agregar(rutaArchivoActual, matricula, nombre, celular);
                        break;
                    case "Archivo Indexado":
                        ind.Agregar(rutaArchivoActual, matricula, nombre, celular);
                        break;
                    case "Archivo Directo":
                        dir.Agregar(rutaArchivoActual, matricula, nombre, celular);
                        break;
                }

                CargarGrid(ObtenerDatos());
                
                // Recargar el índice/posiciones según el tipo de archivo
                switch (cmbArchivo.SelectedItem.ToString())
                {
                    case "Archivo Indexado":
                        CargarIndice(ind.ObtenerIndice(rutaArchivoActual));
                        break;
                    case "Archivo Directo":
                        CargarClavesPosiciones(dir.ObtenerClaveNumeroRegistro(rutaArchivoActual));
                        break;
                }

                MessageBox.Show("Información agregada exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtClave.Clear();
                txtInformacion.Clear();
                txtInformacion2.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaArchivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string matricula = txtClave.Text;

                if (string.IsNullOrWhiteSpace(matricula))
                {
                    MessageBox.Show("Debe ingresar una matrícula.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                switch (cmbArchivo.SelectedItem.ToString())
                {
                    case "Archivo Secuencial":
                        sec.Eliminar(rutaArchivoActual, matricula);
                        break;
                    case "Archivo Indexado":
                        ind.Eliminar(rutaArchivoActual, matricula);
                        break;
                    case "Archivo Directo":
                        dir.Eliminar(rutaArchivoActual, matricula);
                        break;
                }

                CargarGrid(ObtenerDatos());
                
                // Recargar el índice/posiciones según el tipo de archivo
                switch (cmbArchivo.SelectedItem.ToString())
                {
                    case "Archivo Indexado":
                        CargarIndice(ind.ObtenerIndice(rutaArchivoActual));
                        break;
                    case "Archivo Directo":
                        CargarClavesPosiciones(dir.ObtenerClaveNumeroRegistro(rutaArchivoActual));
                        break;
                }

                MessageBox.Show("Información eliminada exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtClave.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaArchivoActual))
                {
                    MessageBox.Show("No hay archivo cargado.");
                    return;
                }

                if (DgvDATAS.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para guardar.");
                    return;
                }

                switch (cmbArchivo.SelectedItem.ToString())
                {
                    case "Archivo Secuencial":
                        sec.CrearArchivo(rutaArchivoActual);
                        break;
                    case "Archivo Indexado":
                        ind.CrearArchivo(rutaArchivoActual);
                        break;
                    case "Archivo Directo":
                        dir.CrearArchivo(rutaArchivoActual);
                        break;
                }

                foreach (DataGridViewRow row in DgvDATAS.Rows)
                {
                    if (row.IsNewRow) continue;

                    string matricula = row.Cells[0].Value?.ToString();
                    string nombre = row.Cells[1].Value?.ToString();
                    string celular = row.Cells[2].Value?.ToString();

                    if (string.IsNullOrWhiteSpace(matricula)) continue;

                    switch (cmbArchivo.SelectedItem.ToString())
                    {
                        case "Archivo Secuencial":
                            sec.Agregar(rutaArchivoActual, matricula, nombre, celular);
                            break;
                        case "Archivo Indexado":
                            ind.Agregar(rutaArchivoActual, matricula, nombre, celular);
                            break;
                        case "Archivo Directo":
                            dir.Agregar(rutaArchivoActual, matricula, nombre, celular);
                            break;
                    }
                }

                MessageBox.Show("Cambios guardados correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string[]> ObtenerDatos()
        {
            try
            {
                switch (cmbArchivo.SelectedItem.ToString())
                {
                    case "Archivo Secuencial":
                        return sec.LeerTodo(rutaArchivoActual);
                    case "Archivo Indexado":
                        return ind.LeerTodo(rutaArchivoActual);
                    case "Archivo Directo":
                        return dir.LeerTodo(rutaArchivoActual);
                    default:
                        return new List<string[]>();
                }
            }
            catch
            {
                return new List<string[]>();
            }
        }
    }
}