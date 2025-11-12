using MaterialSkin;
using MaterialSkin.Controls;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Reports
{
    public partial class Reporte : MaterialSkin.Controls.MaterialForm
    {
        DB.prototipo7DataContext connec = new DB.prototipo7DataContext(Conexion.CADENA);
        public Reporte()
        {
            InitializeComponent();
            var skinManager = MaterialSkinManager.Instance;

            skinManager.AddFormToManage(this);

            // Tema oscuro
            skinManager.Theme = MaterialSkinManager.Themes.DARK;

            // Paleta morada (equilibrada)
            skinManager.ColorScheme = new ColorScheme(
                Primary.DeepPurple700,   // Primary
                Primary.DeepPurple900,   // DarkPrimary (barra título/toolbar)
                Primary.DeepPurple200,   // LightPrimary
                Accent.Purple200,        // Accent (botones/accent)
                TextShade.WHITE          // Texto en DARK
            );
            //Elementos
            materialLabelTexto.FontType = MaterialSkinManager.fontType.H6;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarMaterialComboBoxReportes();
        }

        public class ComboReporte
        {
            public int Id { get; set; }
            public string Texto { get; set; }
        }

        // Diccionario para mapear Id -> acción
        private readonly Dictionary<int, Action> _accionesPorReporte = new Dictionary<int, Action>();

        private void CargarMaterialComboBoxReportes()
        {
            // 1) Fuente de datos (lo que se ve en el Combo)
            var opciones = new List<ComboReporte>
               {
                new ComboReporte { Id = 0, Texto = "-- Seleccione un reporte --" },
                new ComboReporte { Id = 1, Texto = "Alumnos por curso (asistencias)" },            // vw_AlumnosPorCurso_Asistencias
                new ComboReporte { Id = 2, Texto = "Alumnos por semestre y jornada" },             // vw_AlumnosPorSemestreJornada
                new ComboReporte { Id = 3, Texto = "Asistencias por día" },                        // vw_AsistenciasPorDia
                new ComboReporte { Id = 4, Texto = "Alumnos presentes por día" },                  // vw_AlumnosPresentesPorDia
                new ComboReporte { Id = 5, Texto = "Cursos asignados por alumno" },                // vw_CursosAsignadosPorAlumno
                new ComboReporte { Id = 6, Texto = "Alumnos sin asistencias" },                    // vw_AlumnosSinAsistencias
                new ComboReporte { Id = 7, Texto = "Alumnos por carrera" },                        // vw_AlumnosPorCarrera
                new ComboReporte { Id = 8, Texto = "Asistencia profesores por día" },              // vw_AsistenciaProfesoresPorDia
                new ComboReporte { Id = 9, Texto = "Asistencias por congreso" },                   // vw_AsistenciasPorCongreso
                new ComboReporte { Id = 10, Texto = "Asistencias por tipo de congreso y año" }     // vw_AsistenciasPorTipoCongresoAnio
            };

            materialComboBoxReportes.DisplayMember = "Texto";
            materialComboBoxReportes.ValueMember = "Id";
            materialComboBoxReportes.DataSource = opciones;

            // 2) Mapa de acciones (Id -> método Cargar_...)
            _accionesPorReporte.Clear();
            _accionesPorReporte[1] = Cargar_AlumnosPorCurso_Asistencias;
            _accionesPorReporte[2] = Cargar_AlumnosPorSemestreJornada;
            _accionesPorReporte[3] = Cargar_AsistenciasPorDia;
            _accionesPorReporte[4] = Cargar_AlumnosPresentesPorDia;
            _accionesPorReporte[5] = Cargar_CursosAsignadosPorAlumno;
            _accionesPorReporte[6] = Cargar_AlumnosSinAsistencias;
            _accionesPorReporte[7] = Cargar_AlumnosPorCarrera;
            _accionesPorReporte[8] = Cargar_AsistenciaProfesoresPorDia;
            _accionesPorReporte[9] = Cargar_AsistenciasPorCongreso;
            _accionesPorReporte[10] = Cargar_AsistenciasPorTipoCongresoAnio;

            // Selección inicial
            materialComboBoxReportes.SelectedValue = 0;

        }

        private void materialButtonMostrar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener el item seleccionado del combo
                if (materialComboBoxReportes.SelectedItem is ComboReporte item)
                {
                    int id = item.Id;

                    // Si es la opción por defecto, limpiar el ListView y salir
                    if (id == 0)
                    {
                        materialListView1.Items.Clear();
                        materialListView1.Columns.Clear();
                        return;
                    }

                    // Ejecutar la acción asociada al Id (las Cargar_... que ya tienes)
                    if (_accionesPorReporte.TryGetValue(id, out var accion) && accion != null)
                    {
                        // Feedback visual de carga
                        var cursorPrev = Cursor.Current;
                        Cursor.Current = Cursors.WaitCursor;

                        try
                        {
                            accion.Invoke();   // ← Esto llena el MaterialListView
                        }
                        finally
                        {
                            Cursor.Current = cursorPrev;
                        }
                    }
                    else
                    {
                        // Si no existe mapeo, limpiar para evitar confusiones
                        materialListView1.Items.Clear();
                        materialListView1.Columns.Clear();
                        MessageBox.Show("No hay acción configurada para este reporte.", "Aviso",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    materialListView1.Items.Clear();
                    materialListView1.Columns.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar el reporte.\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string SanitizarNombreArchivo(string s)
        {
            foreach (char c in System.IO.Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Trim();
        }

        private void materialButtonExportar_Click(object sender, EventArgs e)
        {
            try
            {
                if (materialListView1.Columns.Count == 0 || materialListView1.Items.Count == 0)
                {
                    MessageBox.Show("No hay datos para exportar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string titulo = (materialComboBoxReportes.SelectedItem is ComboReporte it && it.Id != 0)
                                ? it.Texto : "Reporte";

                using (var sfd = new SaveFileDialog()
                {
                    Title = "Guardar reporte en PDF",
                    Filter = "PDF (*.pdf)|*.pdf",
                    FileName = $"{SanitizarNombreArchivo(titulo)}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        ExportListViewToPdf_QuestPDF(materialListView1, sfd.FileName, titulo);
                        MessageBox.Show("PDF generado correctamente.", "OK",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar a PDF.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

