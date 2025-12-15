using ClosedXML.Excel;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebAppPruebaFinal.Models;


namespace WebAppPruebaFinal.Views
{
    public partial class GestionEstudiantes : System.Web.UI.Page
    {
        private readonly HttpClient httpClient = new HttpClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEstudiantes();
                DeshabilitarFormulario();
            }
        }

        // Buscar estudiante por carnet
        public async void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarCarnet.Text))
            {
                MostrarMensajeBusqueda("Por favor ingrese un carnet.", true);
                return;
            }

            try
            {
                string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/BuscarEstudiante/" + txtBuscarCarnet.Text;
                var respuesta = await httpClient.GetAsync(url);

                if (respuesta.IsSuccessStatusCode)
                {
                    var json = await respuesta.Content.ReadAsStringAsync();
                    var estudiante = JsonConvert.DeserializeObject<Estudiante>(json);

                    CargarDatosEstudiante(estudiante);
                    HabilitarFormulario(true); // Modo edición
                    MostrarMensajeBusqueda("Estudiante encontrado.", false);
                }
                else if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MostrarMensajeBusqueda("No se encontró un estudiante con ese carnet. ¿Desea registrar uno nuevo?", true);
                    HabilitarFormulario(false); // Modo creación
                    LimpiarFormulario();
                    txtCarnet.Text = txtBuscarCarnet.Text;
                }
                else
                {
                    lblError.Text = "Error al buscar el estudiante.";
                    lblError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error en el sistema: " + ex.Message;
                lblError.Visible = true;
            }
        }

        // Nuevo estudiante
        public void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            HabilitarFormulario(false); // Modo creación
            txtBuscarCarnet.Text = "";
            lblMensajeBusqueda.Visible = false;
        }

        // Guardar nuevo estudiante
        public async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                Estudiante estudiante = new Estudiante
                {
                    Carnet = txtCarnet.Text,
                    PrimerNombre = txtPrimerNombre.Text,
                    SegundoNombre = string.IsNullOrWhiteSpace(txtSegundoNombre.Text) ? "" : txtSegundoNombre.Text,
                    PrimerApellido = txtPrimerApellido.Text,
                    SegundoApellido = string.IsNullOrWhiteSpace(txtSegundoApellido.Text) ? "" : txtSegundoApellido.Text,
                    Carrera = txtCarrera.Text,
                    Email = txtEmail.Text,
                    Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? "" : txtTelefono.Text,
                    FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text),
                    Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? "" : txtDireccion.Text,
                    UsuarioCreacion = "Admin"
                };

                string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/CrearEstudiante";
                var json = JsonConvert.SerializeObject(estudiante);
                var contenido = new StringContent(json, Encoding.UTF8, "application/json");

                var respuesta = await httpClient.PostAsync(url, contenido);

                if (respuesta.IsSuccessStatusCode)
                {
                    lblMensaje.Text = "Estudiante creado exitosamente.";
                    lblMensaje.Visible = true;
                    LimpiarFormulario();
                    DeshabilitarFormulario();
                    CargarEstudiantes();
                }
                else
                {
                    var errorContent = await respuesta.Content.ReadAsStringAsync();
                    lblError.Text = "Error al crear estudiante: " + errorContent;
                    lblError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error en el sistema: " + ex.Message;
                lblError.Visible = true;
            }
        }

        // Actualizar estudiante
        public async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                Estudiante estudiante = new Estudiante
                {
                    EstudianteID = int.Parse(hfEstudianteID.Value),
                    Carnet = txtCarnet.Text,
                    PrimerNombre = txtPrimerNombre.Text,
                    SegundoNombre = string.IsNullOrWhiteSpace(txtSegundoNombre.Text) ? "" : txtSegundoNombre.Text,
                    PrimerApellido = txtPrimerApellido.Text,
                    SegundoApellido = string.IsNullOrWhiteSpace(txtSegundoApellido.Text) ? "" : txtSegundoApellido.Text,
                    Carrera = txtCarrera.Text,
                    Email = txtEmail.Text,
                    Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? "" : txtTelefono.Text,
                    FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text),
                    Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? "" : txtDireccion.Text,
                    UsuarioModificacion = "Admin"
                };

                string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/ActualizarEstudiante";
                var json = JsonConvert.SerializeObject(estudiante);
                var contenido = new StringContent(json, Encoding.UTF8, "application/json");

                var respuesta = await httpClient.PutAsync(url, contenido);

                if (respuesta.IsSuccessStatusCode)
                {
                    lblMensaje.Text = "Estudiante actualizado exitosamente.";
                    lblMensaje.Visible = true;
                    LimpiarFormulario();
                    DeshabilitarFormulario();
                    CargarEstudiantes();
                }
                else
                {
                    var errorContent = await respuesta.Content.ReadAsStringAsync();
                    lblError.Text = "Error al actualizar estudiante: " + errorContent;
                    lblError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error en el sistema: " + ex.Message;
                lblError.Visible = true;
            }
        }

        // Eliminar estudiante
        public async void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int estudianteID = int.Parse(hfEstudianteID.Value);
                string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/EliminarEstudiante/" + estudianteID + "?usuarioModificacion=Admin";

                var respuesta = await httpClient.DeleteAsync(url);

                if (respuesta.IsSuccessStatusCode)
                {
                    lblMensaje.Text = "Estudiante eliminado exitosamente.";
                    lblMensaje.Visible = true;
                    LimpiarFormulario();
                    DeshabilitarFormulario();
                    CargarEstudiantes();
                }
                else
                {
                    var errorContent = await respuesta.Content.ReadAsStringAsync();
                    lblError.Text = "Error al eliminar estudiante: " + errorContent;
                    lblError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error en el sistema: " + ex.Message;
                lblError.Visible = true;
            }
        }

        // Cancelar
        public void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            DeshabilitarFormulario();
            txtBuscarCarnet.Text = "";
            lblMensajeBusqueda.Visible = false;
        }

        // Exportar a PDF
        protected async void btnExportarPDF_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Obtener estudiantes desde la API
                string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/ListarEstudiantes";
                var respuesta = await httpClient.GetAsync(url);

                if (!respuesta.IsSuccessStatusCode)
                {
                    lblError.Text = "No se pudo obtener la lista de estudiantes.";
                    lblError.Visible = true;
                    return;
                }

                var json = await respuesta.Content.ReadAsStringAsync();
                var estudiantes = JsonConvert.DeserializeObject<List<Estudiante>>(json);

                // 2. Crear PDF EN MEMORIA (NO en disco)
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var writer = new PdfWriter(ms))
                    {
                        using (var pdf = new PdfDocument(writer))
                        {
                            var documentop = new Document(pdf);

                            documentop.Add(new Paragraph("Reporte de Estudiantes"));
                            documentop.Add(new Paragraph("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy")));
                            documentop.Add(new Paragraph("-------------------------------------"));

                            foreach (var est in estudiantes)
                            {
                                documentop.Add(new Paragraph("Carnet: " + est.Carnet));
                                documentop.Add(new Paragraph("Nombre: " + est.PrimerNombre));
                                documentop.Add(new Paragraph("Apellido: " + est.PrimerApellido));
                                documentop.Add(new Paragraph("Carrera: " + est.Carrera));
                                documentop.Add(new Paragraph("Email: " + est.Email));
                                documentop.Add(new Paragraph("Teléfono: " + est.Telefono));
                                documentop.Add(new Paragraph("-------------------------------------"));
                            }

                            documentop.Close();
                        }
                    }

                    // 3. Descargar PDF
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment; filename=ReporteEstudiantes.pdf");
                    Response.BinaryWrite(ms.ToArray());
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error al exportar PDF: " + ex.Message;
                lblError.Visible = true;
            }
        }

        // Exportar a Excel

protected async void btnExportarExcel_Click(object sender, EventArgs e)
    {
        try
        {
            // 1. Consumir API
            string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/ListarEstudiantes";
            var respuesta = await httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
            {
                lblError.Text = "No se pudo obtener la lista de estudiantes.";
                lblError.Visible = true;
                return;
            }

            var json = await respuesta.Content.ReadAsStringAsync();
            var estudiantes = JsonConvert.DeserializeObject<List<Estudiante>>(json);

            // 2. Crear Excel en memoria
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Estudiantes");

                // Encabezados
                worksheet.Cell(1, 1).Value = "Carnet";
                worksheet.Cell(1, 2).Value = "Nombre";
                worksheet.Cell(1, 3).Value = "Apellido";
                worksheet.Cell(1, 4).Value = "Carrera";
                worksheet.Cell(1, 5).Value = "Email";
                worksheet.Cell(1, 6).Value = "Teléfono";

                int fila = 2;

                foreach (var est in estudiantes)
                {
                    worksheet.Cell(fila, 1).Value = est.Carnet;
                    worksheet.Cell(fila, 2).Value = est.PrimerNombre;
                    worksheet.Cell(fila, 3).Value = est.PrimerApellido;
                    worksheet.Cell(fila, 4).Value = est.Carrera;
                    worksheet.Cell(fila, 5).Value = est.Email;
                    worksheet.Cell(fila, 6).Value = est.Telefono;
                    fila++;
                }

                worksheet.Columns().AdjustToContents();

                // 3. Enviar Excel al navegador
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("Content-Disposition",
                        "attachment; filename=ReporteEstudiantes.xlsx");

                    Response.BinaryWrite(stream.ToArray());
                    Response.End();
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = "Error al exportar a Excel: " + ex.Message;
            lblError.Visible = true;
        }
    }
    // Cargar estudiantes en GridView
    private async void CargarEstudiantes()
        {
            try
            {
                string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/ListarEstudiantes";
                var respuesta = await httpClient.GetAsync(url);

                if (respuesta.IsSuccessStatusCode)
                {
                    var json = await respuesta.Content.ReadAsStringAsync();
                    var estudiantes = JsonConvert.DeserializeObject<List<Estudiante>>(json);
                    gvEstudiantes.DataSource = estudiantes;
                    gvEstudiantes.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error al cargar estudiantes: " + ex.Message;
                lblError.Visible = true;
            }
        }

        // Seleccionar estudiante del GridView
        public async void gvEstudiantes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int estudianteID = int.Parse(e.CommandArgument.ToString());

                try
                {
                    string url = ConfigurationManager.AppSettings["ApiUrl"] + "/api/Estudiante/ListarEstudiantes";
                    var respuesta = await httpClient.GetAsync(url);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        var json = await respuesta.Content.ReadAsStringAsync();
                        var estudiantes = JsonConvert.DeserializeObject<List<Estudiante>>(json);
                        var estudiante = estudiantes.Find(est => est.EstudianteID == estudianteID);

                        if (estudiante != null)
                        {
                            CargarDatosEstudiante(estudiante);
                            HabilitarFormulario(true);
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblError.Text = "Error en el sistema: " + ex.Message;
                    lblError.Visible = true;
                }
            }
        }

        // Métodos auxiliares
        private void CargarDatosEstudiante(Estudiante estudiante)
        {
            hfEstudianteID.Value = estudiante.EstudianteID.ToString();
            txtCarnet.Text = estudiante.Carnet;
            txtPrimerNombre.Text = estudiante.PrimerNombre;
            txtSegundoNombre.Text = estudiante.SegundoNombre;
            txtPrimerApellido.Text = estudiante.PrimerApellido;
            txtSegundoApellido.Text = estudiante.SegundoApellido;
            txtCarrera.Text = estudiante.Carrera;
            txtEmail.Text = estudiante.Email;
            txtTelefono.Text = estudiante.Telefono;
            txtFechaNacimiento.Text = estudiante.FechaNacimiento.ToString("yyyy-MM-dd");
            txtDireccion.Text = estudiante.Direccion;
        }

        private void LimpiarFormulario()
        {
            hfEstudianteID.Value = "";
            txtCarnet.Text = "";
            txtPrimerNombre.Text = "";
            txtSegundoNombre.Text = "";
            txtPrimerApellido.Text = "";
            txtSegundoApellido.Text = "";
            txtCarrera.Text = "";
            txtEmail.Text = "";
            txtTelefono.Text = "";
            txtFechaNacimiento.Text = "";
            txtDireccion.Text = "";
            lblMensaje.Visible = false;
            lblError.Visible = false;
        }

        private void HabilitarFormulario(bool esEdicion)
        {
            txtCarnet.Enabled = true;
            txtPrimerNombre.Enabled = true;
            txtSegundoNombre.Enabled = true;
            txtPrimerApellido.Enabled = true;
            txtSegundoApellido.Enabled = true;
            txtCarrera.Enabled = true;
            txtEmail.Enabled = true;
            txtTelefono.Enabled = true;
            txtFechaNacimiento.Enabled = true;
            txtDireccion.Enabled = true;

            btnGuardar.Visible = !esEdicion;
            btnActualizar.Visible = esEdicion;
            btnEliminar.Visible = esEdicion;
            btnCancelar.Visible = true;
        }

        private void DeshabilitarFormulario()
        {
            txtCarnet.Enabled = false;
            txtPrimerNombre.Enabled = false;
            txtSegundoNombre.Enabled = false;
            txtPrimerApellido.Enabled = false;
            txtSegundoApellido.Enabled = false;
            txtCarrera.Enabled = false;
            txtEmail.Enabled = false;
            txtTelefono.Enabled = false;
            txtFechaNacimiento.Enabled = false;
            txtDireccion.Enabled = false;

            btnGuardar.Visible = false;
            btnActualizar.Visible = false;
            btnEliminar.Visible = false;
            btnCancelar.Visible = false;
        }

        private void MostrarMensajeBusqueda(string mensaje, bool esError)
        {
            lblMensajeBusqueda.Text = mensaje;
            lblMensajeBusqueda.CssClass = esError ? "text-danger" : "text-success";
            lblMensajeBusqueda.Visible = true;
        }
    }

}