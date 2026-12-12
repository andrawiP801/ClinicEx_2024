using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;
using ClinicEx_2024.Clases;
using MySql.Data.MySqlClient;

namespace ClinicEx_2024
{
    public partial class Principal : Form
    {
        private Button buscar,
            miBoton,
            botonRefresh,
            actualizar,
            finalizadia;
        private Label miLabel,
            labelGral,
            labelDireccion,
            labelNombre,
            labelApellidoPaterno,
            labelApellidoMaterno,
            labelFechaNacimiento,
            labelSexo,
            labelConsultasAnteriores;
        public TextBox textBoxNombre,
            textBoxApellidoPaterno,
            textBoxApellidoMaterno;
        private DateTimePicker dateTimePickerFechaNacimiento;
        public ComboBox comboBoxSexo;
        private DataGridView dataGridViewConsultas;
        int idConsulta;
        string textBoxPresionArterial;
        string textBoxTemperatura;
        string textBoxFrecuenciaCardiaca;
        string textBoxFrecuenciaRespiratoria;
        string textBoxPeso;
        string textBoxTalla;
        string datoIMC;
        string textBoxCintura;
        string textBoxSaturacion;
        string textBoxGlucemia;
        string textBoxAlergias;
        string textBoxEstadoN;
        string textBoxPadecimientoActual;
        string textBoxAntecedentesImportancia;
        string textBoxHallazgos;
        string textBoxPruebasDiag;
        string textBoxDiagnostico;
        string textBoxTratamiento;
        string textBoxPronostico;

        public Principal()
        {
            InitializeComponent();
            ConfigurarFormulario();
            ConfigurarControles();
        }

        private void ConfigurarFormulario()
        {
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ColorTranslator.FromHtml("#2984FF");
            Size = new Size(1200, 700);
            Icon = Properties.Resources.Icono;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Layout += Principal_Layout;
        }

        private void ConfigurarControles()
        {
            Controls.Add(
                new PictureBox
                {
                    Location = new Point(5, 5),
                    Size = new Size(75, 75),
                    Image = Properties.Resources.Logo,
                    SizeMode = PictureBoxSizeMode.Zoom
                }
            );

            miLabel = CrearLabel(
                "Consultorio San Francisco",
                new Font("Eras Demi ITC", 15, FontStyle.Bold),
                new Point(0, 10),
                true
            );
            labelGral = CrearLabel(
                "\"Medicina General\"",
                new Font("Eras Demi ITC", 15, FontStyle.Bold),
                new Point(0, 35),
                true
            );
            labelDireccion = CrearLabel(
                "Av. Hidalgo 67 Tequexquináhuac, Texcoco",
                new Font("Eras Demi ITC", 10),
                new Point(0, 60),
                true
            );

            labelNombre = CrearLabel(
                "Nombre*:",
                new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                new Point(400, 90)
            );
            textBoxNombre = CrearTextBox(new Point(400, 120));
            textBoxNombre.Focus();

            labelApellidoPaterno = CrearLabel(
                "Apellido paterno*:",
                new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                new Point(400, 170)
            );
            textBoxApellidoPaterno = CrearTextBox(new Point(400, 200));

            labelApellidoMaterno = CrearLabel(
                "Apellido materno:",
                new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                new Point(400, 250)
            );
            textBoxApellidoMaterno = CrearTextBox(new Point(400, 280));

            labelFechaNacimiento = CrearLabel(
                "Fecha de nacimiento*:",
                new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                new Point(400, 330)
            );
            dateTimePickerFechaNacimiento = CrearDateTimePicker(new Point(400, 360));

            labelSexo = CrearLabel(
                "Sexo:",
                new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                new Point(700, 330)
            );
            comboBoxSexo = CrearComboBox(new Point(700, 360), new[] { "Masculino", "Femenino" });

            miBoton = CrearButton("Registrar", new Point(400, 410), miBotonClick);
            actualizar = CrearButton("Cambios", new Point(400, 410), actualizar_Click);
            buscar = CrearButton("Buscar", new Point(700, 410), buscarClick);
            botonRefresh = CrearButton("Limpiar", new Point(1040, 580), refreshClick);
            finalizadia = CrearButton("Finalizar Día", new Point(1040, 580), finalizadiaClick);
            finalizadia.Size = new Size(120, 40);
            botonRefresh.Hide();
            botonRefresh.Enabled = false;

            labelConsultasAnteriores = CrearLabel(
                "Consultas anteriores:",
                new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                new Point(400, 470)
            );

            dataGridViewConsultas = new DataGridView
            {
                Location = new Point(400, 500),
                Size = new Size(400, 120),
                BackColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true
            };
            dataGridViewConsultas.CellDoubleClick += dataGridViewConsultas_CellDoubleClick;

            Controls.Add(dataGridViewConsultas);
        }

        private Label CrearLabel(string texto, Font fuente, Point ubicacion, bool autoSize = true)
        {
            var label = new Label
            {
                Text = texto,
                Font = fuente,
                Location = ubicacion,
                AutoSize = autoSize
            };
            Controls.Add(label);
            return label;
        }

        private TextBox CrearTextBox(Point ubicacion)
        {
            var textBox = new TextBox { Location = ubicacion, Size = new Size(400, 40) };
            Controls.Add(textBox);
            return textBox;
        }

        private DateTimePicker CrearDateTimePicker(Point ubicacion)
        {
            var picker = new DateTimePicker
            {
                Location = ubicacion,
                Format = DateTimePickerFormat.Short,
                Width = 150
            };
            picker.ValueChanged += dateTimePickerFechaNacimiento_ValueChanged;
            Controls.Add(picker);
            return picker;
        }

        private ComboBox CrearComboBox(Point ubicacion, string[] items)
        {
            var comboBox = new ComboBox { Location = ubicacion, Width = 100 };
            foreach (var item in items)
            {
                comboBox.Items.Add(item);
            }
            Controls.Add(comboBox);
            return comboBox;
        }

        private Button CrearButton(string texto, Point ubicacion, EventHandler clickEvent)
        {
            var button = new Button
            {
                Text = texto,
                Location = ubicacion,
                Size = new Size(100, 40)
            };
            button.Click += clickEvent;
            Controls.Add(button);
            return button;
        }

        private void Principal_Layout(object sender, LayoutEventArgs e)
        {
            if (miLabel != null)
                CentrarControl(miLabel);
            if (labelGral != null)
                CentrarControl(labelGral);
            if (labelDireccion != null)
                CentrarControl(labelDireccion);
        }

        private void CentrarControl(Control control)
        {
            if (control != null)
            {
                control.Location = new Point(
                    (ClientSize.Width - control.Width) / 2,
                    control.Location.Y
                );
            }
        }

        private void miBotonClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxNombre.Text) || string.IsNullOrWhiteSpace(textBoxApellidoPaterno.Text) || comboBoxSexo.SelectedItem == null || string.IsNullOrWhiteSpace(comboBoxSexo.SelectedItem.ToString()))
            {
                MessageBox.Show("Por favor, llene todos los campos requeridos.", "Campos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            DateTime fechaNacimiento = dateTimePickerFechaNacimiento.Value.Date;
            DateTime currentDate = DateTime.Today;
            if (fechaNacimiento >= currentDate)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser hoy o en el futuro.", "Fecha de Nacimiento Inválida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (CalculateAge(fechaNacimiento) > 120)
            {
                MessageBox.Show("La fecha de nacimiento no es válida.", "Fecha de Nacimiento Inválida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            CPacientes objP = new CPacientes();
            string nombre = textBoxNombre.Text;
            string apellidoP = textBoxApellidoPaterno.Text;
            string apellidoM = textBoxApellidoMaterno.Text;
            string sexo = comboBoxSexo.SelectedItem.ToString();
            int pacienteID = objP.GuardarPaciente(nombre, apellidoP, apellidoM, fechaNacimiento, sexo);
            if (pacienteID == -1)
            {
                MessageBox.Show("El paciente ya está registrado en la base de datos.", "Registro Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (pacienteID > 0)
            {
                MessageBox.Show("Paciente agregado con éxito.", "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                nombre = textBoxNombre.Text;
                string apellidoPaterno = textBoxApellidoPaterno.Text;
                string apellidoMaterno = textBoxApellidoMaterno.Text;
                fechaNacimiento = dateTimePickerFechaNacimiento.Value;
                sexo = comboBoxSexo.SelectedItem.ToString();
                int edad = CalculateAge(fechaNacimiento);
                pacienteID = objP.BuscarPaciente(nombre, apellidoPaterno, fechaNacimiento);
                MainForm mainForm = new MainForm();
                mainForm.PacienteID = pacienteID;
                mainForm.Nombre = nombre;
                mainForm.ApellidoPaterno = apellidoPaterno;
                mainForm.ApellidoMaterno = apellidoMaterno;
                mainForm.Sexo = sexo;
                mainForm.Edad = edad;
                mainForm.FechaNac = fechaNacimiento;
                mainForm.Show();
                textBoxNombre.Text = "";
                textBoxApellidoPaterno.Text = "";
                textBoxApellidoMaterno.Text = "";
                dateTimePickerFechaNacimiento.Value = DateTime.Now;
                comboBoxSexo.SelectedIndex = -1;
                buscar.Text = "Buscar";
                buscar.Location = new Point(700, 410);
                buscar.Width = 100;
                if (dataGridViewConsultas.DataSource != null)
                {
                    dataGridViewConsultas.DataSource = null;
                }
                else
                {
                    dataGridViewConsultas.Rows.Clear();
                }
                dataGridViewConsultas.Columns.Clear();
                miBoton.Enabled = true;
                finalizadia.Show();
                finalizadia.Enabled = true;
                botonRefresh.Enabled = false;
                botonRefresh.Hide();
                textBoxNombre.Focus();
                Hide();
                mainForm.FormClosed += (object? s, FormClosedEventArgs args) =>
                {
                    Show();
                };
            }
            else
            {
                MessageBox.Show("No se pudo agregar el paciente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }
        private void dateTimePickerFechaNacimiento_ValueChanged(object sender, EventArgs e)
        {
            DateTime birthDate = dateTimePickerFechaNacimiento.Value;
            DateTime currentDate = DateTime.Today;

            if (birthDate > currentDate)
            {
                labelFechaNacimiento.Text = "La fecha de nacimiento no puede ser en el futuro.";
                return;
            }

            int age = CalculateAge(birthDate);

            if (age > 120)
            {
                labelFechaNacimiento.Text = "La fecha de nacimiento no es válida.";
            }
            else
            {
                labelFechaNacimiento.Text = "Edad: " + age.ToString() + " años";
            }
        }

        private int CalculateAge(DateTime birthDate)
        {
            var currentDate = DateTime.Now;
            var age = currentDate.Year - birthDate.Year;
            if (birthDate > currentDate.AddYears(-age))
                age--;
            return age;
        }

        private CConexion conexion = new CConexion();
        private int pacienteeID;
        private bool reporteEnProceso;

        private MySqlCommand PrepararComando(string query, params (string, object)[] parametros)
        {
            var cmd = new MySqlCommand(query, conexion.establecerConexion());
            foreach (var (nombre, valor) in parametros)
            {
                cmd.Parameters.AddWithValue(nombre, valor);
            }
            return cmd;
        }

        public void CargarDatosConsulta(int pacienteID, DateTime fechaConsulta) { }

        private void buscarClick(object sender, EventArgs e)
        {
            if (buscar.Text == "Buscar")
            {
                if (string.IsNullOrWhiteSpace(textBoxNombre.Text) || string.IsNullOrWhiteSpace(textBoxApellidoPaterno.Text))
                {
                    string camposFaltantes = "";
                    if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
                    {
                        camposFaltantes += "Nombre, ";
                    }
                    if (string.IsNullOrWhiteSpace(textBoxApellidoPaterno.Text))
                    {
                        camposFaltantes += "Apellido Paterno, ";
                    }
                    camposFaltantes = camposFaltantes.TrimEnd(',', ' ');
                    MessageBox.Show("Por favor, llene los siguientes campos: " + camposFaltantes + ".", "Campos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                CPacientes objP = new CPacientes();
                string nombre = textBoxNombre.Text;
                string apellidoP = textBoxApellidoPaterno.Text;
                DateTime fechaNacimiento = dateTimePickerFechaNacimiento.Value;
                int pacienteID = objP.BuscarPaciente(nombre, apellidoP, fechaNacimiento);
                if (pacienteID != 0)
                {
                    botonRefresh.Enabled = true;
                    botonRefresh.Show();
                    finalizadia.Hide();
                    finalizadia.Enabled = false;
                    var paciente = objP.ObtenerDatosPaciente(pacienteID);
                    MessageBox.Show("Paciente encontrado");
                    buscar.Size = new Size(150, 40);
                    buscar.Text = "Nueva Consulta";
                    buscar.Location = new Point(650, 415);
                    miBoton.Hide();
                    textBoxApellidoMaterno.Text = paciente.ApellidoM;
                    comboBoxSexo.SelectedItem = paciente.Sexo;
                    textBoxNombre.Enabled = false;
                    textBoxApellidoPaterno.Enabled = false;
                    textBoxApellidoMaterno.Enabled = false;
                    dateTimePickerFechaNacimiento.Enabled = false;
                    comboBoxSexo.Enabled = false;
                    DataTable consultas = objP.GetConsultasPorPaciente(pacienteID);
                    dataGridViewConsultas.DataSource = consultas;
                    dataGridViewConsultas.Columns["Nombre"].HeaderText = "Nombre del Paciente";
                    dataGridViewConsultas.Columns["FechaConsulta"].HeaderText = "Fecha de la Consulta";
                    if (!dataGridViewConsultas.Columns.Contains("Imprimir"))
                    {
                        DataGridViewLinkColumn imprimirColumn = new DataGridViewLinkColumn();
                        imprimirColumn.Name = "Imprimir";
                        imprimirColumn.HeaderText = "Imprimir";
                        imprimirColumn.Text = "PDF";
                        imprimirColumn.UseColumnTextForLinkValue = true;
                        dataGridViewConsultas.Columns.Add(imprimirColumn);
                    }
                    dataGridViewConsultas.CellContentClick -= dataGridViewConsultas_CellContentClick;
                    dataGridViewConsultas.CellContentClick += dataGridViewConsultas_CellContentClick;
                    Color customColor = ColorTranslator.FromHtml("#28ffd5");
                    Color alternateColor = Color.FromArgb(customColor.A, Math.Min(255, customColor.R / 2 + 127), Math.Min(255, customColor.G / 2 + 127), Math.Min(255, customColor.B / 2 + 127));
                    dataGridViewConsultas.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 7.75f, FontStyle.Bold);
                    dataGridViewConsultas.ColumnHeadersDefaultCellStyle.BackColor = customColor;
                    dataGridViewConsultas.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                    dataGridViewConsultas.EnableHeadersVisualStyles = false;
                    dataGridViewConsultas.ColumnHeadersHeight = 28;
                    dataGridViewConsultas.DefaultCellStyle.Font = new Font("Tahoma", 7.75f);
                    dataGridViewConsultas.DefaultCellStyle.BackColor = Color.White;
                    dataGridViewConsultas.DefaultCellStyle.ForeColor = Color.Black;
                    dataGridViewConsultas.DefaultCellStyle.SelectionBackColor = Color.Navy;
                    dataGridViewConsultas.DefaultCellStyle.SelectionForeColor = Color.White;
                    dataGridViewConsultas.AlternatingRowsDefaultCellStyle.BackColor = alternateColor;
                    dataGridViewConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewConsultas.RowHeadersVisible = false;
                    dataGridViewConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridViewConsultas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dataGridViewConsultas.GridColor = Color.LightGray;
                }
                else
                {
                    MessageBox.Show("El Paciente no está Registrado");
                    miBoton.Enabled = true;
                }
            }
            else if (buscar.Text == "Nueva Consulta")
            {
                CPacientes cPacientes = new CPacientes();
                string nombre2 = textBoxNombre.Text;
                string apellidoPaterno = textBoxApellidoPaterno.Text;
                string apellidoMaterno = textBoxApellidoMaterno.Text;
                DateTime fechaNacimiento2 = dateTimePickerFechaNacimiento.Value;
                string sexo = comboBoxSexo.SelectedItem.ToString();
                int edad = CalculateAge(fechaNacimiento2);
                int pacienteID2 = cPacientes.BuscarPaciente(nombre2, apellidoPaterno, fechaNacimiento2);
                MainForm mainForm = new MainForm();
                mainForm.PacienteID = pacienteID2;
                mainForm.Nombre = nombre2;
                mainForm.ApellidoPaterno = apellidoPaterno;
                mainForm.ApellidoMaterno = apellidoMaterno;
                mainForm.Sexo = sexo;
                mainForm.Edad = edad;
                mainForm.FechaNac = fechaNacimiento2;
                mainForm.Show();
                textBoxNombre.Text = "";
                textBoxApellidoPaterno.Text = "";
                textBoxApellidoMaterno.Text = "";
                dateTimePickerFechaNacimiento.Value = DateTime.Now;
                comboBoxSexo.SelectedIndex = -1;
                buscar.Text = "Buscar";
                textBoxNombre.Enabled = true;
                textBoxApellidoPaterno.Enabled = true;
                textBoxApellidoMaterno.Enabled = true;
                dateTimePickerFechaNacimiento.Enabled = true;
                comboBoxSexo.Enabled = true;
                buscar.Location = new Point(700, 410);
                buscar.Width = 100;
                if (dataGridViewConsultas.DataSource != null)
                {
                    dataGridViewConsultas.DataSource = null;
                }
                else
                {
                    dataGridViewConsultas.Rows.Clear();
                }
                dataGridViewConsultas.Columns.Clear();
                miBoton.Enabled = true;
                miBoton.Show();
                finalizadia.Show();
                finalizadia.Enabled = true;
                botonRefresh.Enabled = false;
                botonRefresh.Hide();
                textBoxNombre.Focus();
                Hide();
                mainForm.FormClosed += (object? s, FormClosedEventArgs args) =>
                {
                    Show();
                };
            }
        }

        private void ReemplazarTextoEnHojaDeExcel(
            dynamic sheet,
            string placeholder,
            string text
        )
        {
            dynamic range = sheet.UsedRange;
            dynamic foundRange = range.Find(
                What: placeholder,
                LookIn: -4163,
                LookAt: 2,
                SearchOrder: 1,
                SearchDirection: 1,
                MatchCase: false,
                MatchByte: false
            );

            while (foundRange != null)
            {
                foundRange.Value2 = text;
                foundRange = range.FindNext(foundRange);
            }
        }
        private void dataGridViewConsultas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (
                dataGridViewConsultas.Columns["Imprimir"] == null
                || e.ColumnIndex != dataGridViewConsultas.Columns["Imprimir"].Index
                || e.RowIndex < 0
            )
            {
                return;
            }

            CPacientes cPacientes = new CPacientes();
            string nombre = textBoxNombre.Text;
            string apellidoPaterno = textBoxApellidoPaterno.Text;
            string apellidoMaterno = textBoxApellidoMaterno.Text;
            DateTime fechaNacimiento = dateTimePickerFechaNacimiento.Value;
            string sexo = comboBoxSexo.SelectedItem.ToString();
            int edad = CalculateAge(fechaNacimiento);
            int pacienteID = cPacientes.BuscarPaciente(nombre, apellidoPaterno, fechaNacimiento);
            DateTime fechaConsulta = Convert.ToDateTime(
                dataGridViewConsultas.Rows[e.RowIndex].Cells["FechaConsulta"].Value
            );

            string query =
                "SELECT * FROM Consultas WHERE ID_Paciente = @ID_Paciente AND FechaConsulta = @FechaConsulta LIMIT 1";
            MySqlCommand cmd = PrepararComando(query);
            cmd.Parameters.AddWithValue("@ID_Paciente", pacienteID);
            cmd.Parameters.AddWithValue("@FechaConsulta", fechaConsulta);

            conexion.establecerConexion();
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    idConsulta = int.Parse(reader["ID_Consulta"].ToString());
                    textBoxPresionArterial = reader["PresionArterial"].ToString();
                    textBoxTemperatura = reader["Temperatura"].ToString();
                    textBoxFrecuenciaCardiaca = reader["FrecuenciaCardiaca"].ToString();
                    textBoxFrecuenciaRespiratoria = reader["FrecuenciaRespiratoria"].ToString();
                    textBoxPeso = reader["Peso"].ToString();
                    textBoxTalla = reader["Talla"].ToString();
                    datoIMC = reader["IMC"].ToString();
                    textBoxCintura = reader["CircunferenciaCintura"].ToString();
                    textBoxSaturacion = reader["SaturacionOxigeno"].ToString();
                    textBoxGlucemia = reader["Glucemia"].ToString();
                    textBoxAlergias = reader["Alergias"].ToString();
                    textBoxEstadoN = reader["EstadoNutricional"].ToString();
                    textBoxPadecimientoActual = reader["PadecimientoActual"].ToString();
                    textBoxAntecedentesImportancia = reader["AntecedentesImportancia"].ToString();
                    textBoxHallazgos = reader["HallazgosExploracionFisica"].ToString();
                    textBoxPruebasDiag = reader["PruebasDiagnosticasRealizadas"].ToString();
                    textBoxDiagnostico = reader["Diagnostico"].ToString();
                    textBoxTratamiento = reader["Tratamiento"].ToString();
                    textBoxPronostico = reader["Pronostico"].ToString();
                }
            }

            try
            {
                string plantillaPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    @"Resources\PruebaFormato.xlsx"
                );

                if (!File.Exists(plantillaPath))
                {
                    MessageBox.Show("No se ha encontrado el archivo de la plantilla.");
                    return;
                }

                dynamic excelApp = ExcelCom.CrearApp();
                dynamic workbook = null;
                dynamic sheet = null;

                try
                {
                    workbook = excelApp.Workbooks.Open(plantillaPath);
                    sheet = workbook.Sheets[1];

                    string formattedDate = fechaNacimiento.ToString("dd/MM/yyyy");
                    string formattedDate2 = fechaConsulta.ToString("dd/MM/yyyy");

                    ReemplazarTextoEnHojaDeExcel(sheet, "{consulta}", "EXPEDIENTE: " + pacienteID);
                    ReemplazarTextoEnHojaDeExcel(
                        sheet,
                        "{Nombre}",
                        nombre.ToUpper() + " " + apellidoPaterno.ToUpper() + " " + apellidoMaterno.ToUpper()
                    );
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Edad}", edad.ToString());
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Sexo}", sexo);
                    ReemplazarTextoEnHojaDeExcel(sheet, "{fechaNacimiento}", formattedDate);
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Fecha}", formattedDate2);
                    ReemplazarTextoEnHojaDeExcel(sheet, "{PA}", textBoxPresionArterial + " mmHg");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{TEMP}", textBoxTemperatura + " °C");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{FC}", textBoxFrecuenciaCardiaca + " ppm");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{FR}", textBoxFrecuenciaRespiratoria + " rpm");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Peso}", textBoxPeso + " kg");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Talla}", textBoxTalla + " cm");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{IMC}", datoIMC);
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Cintura}", textBoxCintura + " cm");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{SAT}", textBoxSaturacion + " O2");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Glucosa}", textBoxGlucemia + " mg/dl");
                    ReemplazarTextoEnHojaDeExcel(sheet, "{Al}", "Alergias: " + textBoxAlergias);
                    ReemplazarTextoEnHojaDeExcel(sheet, "{eNutricional}", textBoxEstadoN);

                    ExcelCom.RellenarMedico(sheet);
                    ExcelCom.ReemplazarTextoLargo(sheet, "{PadecimientoActual}", textBoxPadecimientoActual);
                    ExcelCom.ReemplazarTextoLargo(sheet, "{AntecedentesImportancia}", textBoxAntecedentesImportancia);
                    ExcelCom.ReemplazarTextoLargo(sheet, "{Hallazgos}", textBoxHallazgos);
                    ExcelCom.ReemplazarTextoLargo(sheet, "{PruebasDiag}", textBoxPruebasDiag);
                    ExcelCom.ReemplazarTextoLargo(sheet, "{Diagnostico}", textBoxDiagnostico);
                    ExcelCom.ReemplazarTextoLargo(sheet, "{Tratamiento}", textBoxTratamiento);
                    ExcelCom.ReemplazarTextoLargo(sheet, "{Pronostico}", textBoxPronostico);

                    string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    string pdfPath = Path.Combine(folderPath, "ConsultaImpresa.pdf");
                    sheet.ExportAsFixedFormat(ExcelCom.xlTypePDF, pdfPath);

                    Process.Start(new ProcessStartInfo { FileName = pdfPath, UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al imprimir el documento: " + ex.Message);
                    try
                    {
                        string carpetaLog = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                            "ClinicEx"
                        );
                        Directory.CreateDirectory(carpetaLog);
                        File.AppendAllText(
                            Path.Combine(carpetaLog, "errorLog.txt"),
                            $"{DateTime.Now}\n{ex.Message}\n{ex.StackTrace}\n\n"
                        );
                    }
                    catch (Exception) { }
                }
                finally
                {
                    try
                    {
                        if (workbook != null)
                            workbook.Close(false);
                        excelApp.Quit();
                    }
                    catch (Exception) { }
                    ExcelCom.Liberar(sheet, workbook, excelApp);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            }
            finally
            {
                conexion.cerrarConexion();
            }
        }

                                
  
             private void dataGridViewConsultas_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                Clases.CPacientes objP = new Clases.CPacientes();

                string nombre = textBoxNombre.Text;
                string apellidoPaterno = textBoxApellidoPaterno.Text;
                string apellidoMaterno = textBoxApellidoMaterno.Text;
                DateTime fechaNacimiento = dateTimePickerFechaNacimiento.Value;
                string sexo = comboBoxSexo.SelectedItem.ToString();
                int edad = CalculateAge(fechaNacimiento);

                int pacienteID = objP.BuscarPaciente(nombre, apellidoPaterno, fechaNacimiento);
                DateTime fechaConsulta = Convert.ToDateTime(
                    dataGridViewConsultas.Rows[e.RowIndex].Cells["FechaConsulta"].Value
                );
                MainForm nform = new MainForm
                {
                    PacienteID = pacienteID,
                    Nombre = nombre,
                    ApellidoPaterno = apellidoPaterno,
                    ApellidoMaterno = apellidoMaterno,
                    Sexo = sexo,
                    Edad = edad,
                    FechaConsulta = fechaConsulta,
                    FechaNac = fechaNacimiento,
                };

                nform.Show();
                this.Hide();
                nform.FormClosed += (s, args) => this.Show();
            }
        }

        private void refreshClick(object? sender, EventArgs e)
        {
            textBoxNombre.Enabled = true;
            textBoxApellidoPaterno.Enabled = true;
            textBoxApellidoMaterno.Enabled = true;
            dateTimePickerFechaNacimiento.Enabled = true;
            comboBoxSexo.Enabled = true;
            textBoxNombre.Text = "";
            textBoxApellidoPaterno.Text = "";
            textBoxApellidoMaterno.Text = "";
            miBoton.Show();
            dateTimePickerFechaNacimiento.Value = DateTime.Now;
            comboBoxSexo.SelectedIndex = -1;
            buscar.Text = "Buscar";
            buscar.Location = new Point(700, 410);
            buscar.Width = 100;
            if (dataGridViewConsultas.DataSource != null)
            {
                dataGridViewConsultas.DataSource = null;
            }
            else
            {
                dataGridViewConsultas.Rows.Clear();
            }
            dataGridViewConsultas.Columns.Clear();
            miBoton.Enabled = true;
            finalizadia.Show();
            finalizadia.Enabled = true;
            botonRefresh.Enabled = false;
            botonRefresh.Hide();
            textBoxNombre.Focus();
        }

        private void actualizar_Click(object sender, EventArgs e)
        {
            string nombre = textBoxNombre.Text;
            string apellidoP = textBoxApellidoPaterno.Text;
            DateTime fechaNacimiento = dateTimePickerFechaNacimiento.Value;
            if (actualizar.Text == "Cambios")
            {
                CPacientes objP = new CPacientes();
                pacienteeID = objP.BuscarPaciente(nombre, apellidoP, fechaNacimiento);
                textBoxNombre.Enabled = true;
                textBoxApellidoPaterno.Enabled = true;
                textBoxApellidoMaterno.Enabled = true;
                dateTimePickerFechaNacimiento.Enabled = true;
                comboBoxSexo.Enabled = true;
                actualizar.Text = "Guardar";
            }
            else if (actualizar.Text == "Guardar" && pacienteeID != 0)
            {
                string apellidoM = textBoxApellidoMaterno.Text;
                string sexo = comboBoxSexo.SelectedItem?.ToString() ?? "";
                string query = "UPDATE Pacientes SET Nombre = @Nombre, ApellidoP = @ApellidoP, ApellidoM = @ApellidoM, FechaN = @FechaNacimiento, Sexo = @Sexo WHERE ID_Paciente = @ID_Paciente";
                MySqlCommand cmd = PrepararComando(query, ("@ID_Paciente", pacienteeID), ("@Nombre", nombre), ("@ApellidoP", apellidoP), ("@ApellidoM", apellidoM), ("@FechaNacimiento", fechaNacimiento), ("@Sexo", sexo));
                try
                {
                    conexion.establecerConexion();
                    int num = cmd.ExecuteNonQuery();
                    conexion.cerrarConexion();
                    if (num > 0)
                    {
                        MessageBox.Show("Paciente actualizado correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el paciente con el ID proporcionado.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar los datos del paciente: " + ex.Message);
                }
                finally
                {
                    conexion.cerrarConexion();
                }
                actualizar.Text = "Cambios";
                textBoxNombre.Enabled = false;
                textBoxApellidoPaterno.Enabled = false;
                textBoxApellidoMaterno.Enabled = false;
                dateTimePickerFechaNacimiento.Enabled = false;
                comboBoxSexo.Enabled = false;
            }
            else
            {
                MessageBox.Show("No se encontró el paciente con el ID proporcionado.");
            }
        }

        private void finalizadiaClick(object? sender, EventArgs e)
        {
            if (reporteEnProceso)
            {
                MessageBox.Show("El reporte ya se está generando. Por favor, espera.");
                return;
            }
            reporteEnProceso = true;
            try
            {
                DateTime fechaHoy = DateTime.Today;
                string queryConsultas = "SELECT * FROM Consultas WHERE FechaConsulta = @FechaHoy";
                MySqlCommand mySqlCommand = PrepararComando(queryConsultas);
                mySqlCommand.Parameters.AddWithValue("@FechaHoy", fechaHoy);
                conexion.establecerConexion();
                List<(int, int, string, decimal, int, int, decimal, decimal, decimal, decimal, decimal, decimal, string)> consultas = new List<(int, int, string, decimal, int, int, decimal, decimal, decimal, decimal, decimal, decimal, string)>();
                using (MySqlDataReader reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        consultas.Add((
                            LeerInt(reader, "ID_Consulta"),
                            LeerInt(reader, "ID_Paciente"),
                            LeerTexto(reader, "PresionArterial"),
                            LeerDecimal(reader, "Temperatura"),
                            LeerInt(reader, "FrecuenciaCardiaca"),
                            LeerInt(reader, "FrecuenciaRespiratoria"),
                            LeerDecimal(reader, "Peso"),
                            LeerDecimal(reader, "Talla"),
                            LeerDecimal(reader, "IMC"),
                            LeerDecimal(reader, "CircunferenciaCintura"),
                            LeerDecimal(reader, "SaturacionOxigeno"),
                            LeerDecimal(reader, "Glucemia"),
                            LeerTexto(reader, "Diagnostico")
                        ));
                    }
                }
                if (consultas.Count == 0)
                {
                    MessageBox.Show("No hay consultas registradas para hoy.");
                    conexion.cerrarConexion();
                    reporteEnProceso = false;
                    return;
                }
                Dictionary<int, (string, string, string, int, string, string)> pacientesDict = new Dictionary<int, (string, string, string, int, string, string)>();
                foreach (var consulta in consultas)
                {
                    if (pacientesDict.ContainsKey(consulta.Item2))
                    {
                        continue;
                    }
                    string queryPaciente = "SELECT Nombre, ApellidoP, ApellidoM, FechaN, Sexo FROM Pacientes WHERE ID_Paciente = @IDPaciente";
                    MySqlCommand mySqlCommand2 = PrepararComando(queryPaciente);
                    mySqlCommand2.Parameters.AddWithValue("@IDPaciente", consulta.Item2);
                    using MySqlDataReader reader2 = mySqlCommand2.ExecuteReader();
                    if (reader2.Read())
                    {
                        int ordFechaN = reader2.GetOrdinal("FechaN");
                        int edad = reader2.IsDBNull(ordFechaN) ? 0 : CalculateAgerd(reader2.GetDateTime(ordFechaN));
                        pacientesDict[consulta.Item2] = (LeerTexto(reader2, "Nombre"), LeerTexto(reader2, "ApellidoP"), LeerTexto(reader2, "ApellidoM"), edad, LeerTexto(reader2, "Sexo"), reader2.IsDBNull(ordFechaN) ? "" : reader2.GetDateTime(ordFechaN).ToString("dd/MM/yyyy"));
                    }
                }
                conexion.cerrarConexion();
                string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), $"ReporteDiario_{DateTime.Now:yyyy-MM-dd}.xlsx");
                if (File.Exists(fileName))
                {
                    if (MessageBox.Show("El reporte ya ha sido generado. ¿Desea sobrescribirlo?", "Archivo existente", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    {
                        MessageBox.Show("El proceso ha sido cancelado.");
                        reporteEnProceso = false;
                        return;
                    }
                    try
                    {
                        using FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                        fs.Close();
                    }
                    catch (IOException)
                    {
                        MessageBox.Show("El archivo ya está abierto en otra aplicación. Por favor, ciérrelo antes de continuar.", "Archivo en uso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        reporteEnProceso = false;
                        return;
                    }
                }
                string pathArchivo = GenerarReporteDiario(consultas, pacientesDict);
                if (!string.IsNullOrEmpty(pathArchivo) && File.Exists(pathArchivo))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = pathArchivo,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("El proceso ha sido cancelado.");
                }
            }
            catch (Exception ex2)
            {
                MessageBox.Show("Error al generar el reporte: " + ex2.Message);
                RegistrarError(ex2);
            }
            finally
            {
                try { conexion.cerrarConexion(); } catch (Exception) { }
                reporteEnProceso = false;
            }
        }

        // Lectura tolerante a NULL (bases restauradas de versiones anteriores pueden traer campos vacíos).
        private static string LeerTexto(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i)) ?? "";
        }

        private static decimal LeerDecimal(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0m : Convert.ToDecimal(r.GetValue(i));
        }

        private static int LeerInt(MySqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));
        }

        private static void RegistrarError(Exception ex)
        {
            try
            {
                string carpetaLog = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "ClinicEx"
                );
                Directory.CreateDirectory(carpetaLog);
                File.AppendAllText(
                    Path.Combine(carpetaLog, "errorLog.txt"),
                    $"{DateTime.Now}\n{ex.Message}\n{ex.StackTrace}\n\n"
                );
            }
            catch (Exception) { }
        }

        public static string GenerarReporteDiario(
            List<(int idConsulta, int idPaciente, string presion, decimal temp, int fc, int fr, decimal peso, decimal talla, decimal imc, decimal cintura, decimal sat, decimal glucemia, string diag)> consultas,
            Dictionary<int, (string nombre, string apellidoP, string apellidoM, int edad, string sexo, string fechaN)> pacientesDict
        )
        {
            dynamic excelApp = null;
            dynamic workbook = null;
            dynamic sheet = null;
            try
            {
                string plantillaPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Resources",
                    "ReporteDiario.xlsx"
                );
                if (!File.Exists(plantillaPath))
                {
                    MessageBox.Show("No se ha encontrado la plantilla de Excel.");
                    return "";
                }

                excelApp = ExcelCom.CrearApp();
                workbook = excelApp.Workbooks.Open(plantillaPath);
                sheet = workbook.Sheets[1];

                string formattedDate = DateTime.Now.ToString("dd/MM/yyyy");
                ReemplazarTextoEnHojaDeExcelrd(sheet, "{Fecha}", formattedDate);

                int filaInicio = 6;
                int numeracion = 1;
                foreach (var consulta in consultas)
                {
                    pacientesDict.TryGetValue(consulta.idPaciente, out var paciente);
                    sheet.Cells[filaInicio, 1].Value2 = numeracion++;
                    sheet.Cells[filaInicio, 2].Value2 = $"{paciente.nombre} {paciente.apellidoP} {paciente.apellidoM}";
                    sheet.Cells[filaInicio, 5].Value2 = paciente.edad.ToString();
                    sheet.Cells[filaInicio, 6].Value2 = paciente.sexo;
                    sheet.Cells[filaInicio, 7].Value2 = consulta.presion + " mmHg";
                    sheet.Cells[filaInicio, 8].Value2 = consulta.temp + " °C";
                    sheet.Cells[filaInicio, 9].Value2 = consulta.fc + " ppm";
                    sheet.Cells[filaInicio, 10].Value2 = consulta.fr + " rpm";
                    sheet.Cells[filaInicio, 11].Value2 = consulta.glucemia + " mg/dl";
                    sheet.Cells[filaInicio, 12].Value2 = consulta.peso + " kg";
                    sheet.Cells[filaInicio, 13].Value2 = consulta.talla + " cm";
                    sheet.Cells[filaInicio, 14].Value2 = consulta.imc;
                    sheet.Cells[filaInicio, 15].Value2 = consulta.sat + " O2";
                    sheet.Cells[filaInicio, 16].Value2 = consulta.cintura + " cm";
                    sheet.Cells[filaInicio, 17].NumberFormat = "@";
                    sheet.Cells[filaInicio, 17].Value2 = paciente.fechaN ?? "";
                    sheet.Cells[filaInicio, 18].Value2 = consulta.diag;
                    ExcelCom.MarcarBordes(sheet.Range[sheet.Cells[filaInicio, 1], sheet.Cells[filaInicio, 23]]);
                    filaInicio++;
                }

                string fileName = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    $"ReporteDiario_{DateTime.Now:yyyy-MM-dd}.xlsx"
                );
                try
                {
                    workbook.SaveAs(fileName);
                }
                catch (COMException)
                {
                    MessageBox.Show(
                        "No se reemplazó el archivo. El proceso ha sido cancelado.",
                        "Operación cancelada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Asterisk
                    );
                    return "";
                }
                return fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte: " + ex.Message);
                RegistrarError(ex);
                return "";
            }
            finally
            {
                try
                {
                    if (workbook != null)
                        workbook.Close(false);
                    if (excelApp != null)
                        excelApp.Quit();
                }
                catch (Exception) { }
                ExcelCom.Liberar(sheet, workbook, excelApp);
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public static int CalculateAgerd(DateTime birthDate)
        {
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }
            return age;
        }

        private static void ReemplazarTextoEnHojaDeExcelrd(dynamic sheet, string buscar, string reemplazar)
        {
            sheet.Cells.Replace(
                buscar,
                reemplazar,
                ExcelCom.xlPart,
                ExcelCom.xlByRows,
                false,
                Type.Missing,
                false,
                false
            );
        }
    }
}
