<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="GestionEstudiante.aspx.cs" Inherits="WebAppPruebaFinal.Views.GestionEstudiantes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Gestión de Estudiantes</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f8f9fa; padding: 20px; }
        .container-main { margin-top: 30px; max-width: 1200px; }
        .card { box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1); margin-bottom: 20px; }
        .card-header { background-color: #3498db; color: white; font-weight: bold; }
        .search-section { background-color: #e3f2fd; padding: 20px; border-radius: 5px; margin-bottom: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container container-main">
            <h1 class="text-center mb-4">Sistema de Gestión de Estudiantes</h1>

            <!-- Sección de Búsqueda -->
            <div class="search-section">
                <div class="row">
                    <div class="col-md-8">
                        <asp:Label ID="lblBuscar" runat="server" Text="Buscar Estudiante por Carnet:" CssClass="form-label"></asp:Label>
                        <asp:TextBox ID="txtBuscarCarnet" runat="server" CssClass="form-control" placeholder="Ingrese el carnet"></asp:TextBox>
                    </div>
                    <div class="col-md-4 d-flex align-items-end">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primary me-2" OnClick="btnBuscar_Click" CausesValidation="false" />
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-success" OnClick="btnNuevo_Click" CausesValidation="false" />
                    </div>
                </div>
                <div class="row mt-3">
                    <div class="col-md-12">
                        <asp:Label ID="lblMensajeBusqueda" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>

            <!-- Formulario de Estudiante -->
            <div class="card">
                <div class="card-header">Datos del Estudiante</div>
                <div class="card-body">
                    <asp:HiddenField ID="hfEstudianteID" runat="server" />
                    
                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Carnet:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtCarnet" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCarnet" runat="server" ControlToValidate="txtCarnet" 
                                ErrorMessage="El carnet es requerido" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Email:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                                ErrorMessage="El email es requerido" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Primer Nombre:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtPrimerNombre" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPrimerNombre" runat="server" ControlToValidate="txtPrimerNombre" 
                                ErrorMessage="El primer nombre es requerido" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Segundo Nombre:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtSegundoNombre" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Primer Apellido:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtPrimerApellido" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPrimerApellido" runat="server" ControlToValidate="txtPrimerApellido" 
                                ErrorMessage="El primer apellido es requerido" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Segundo Apellido:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtSegundoApellido" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Carrera:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtCarrera" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCarrera" runat="server" ControlToValidate="txtCarrera" 
                                ErrorMessage="La carrera es requerida" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Teléfono:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Fecha de Nacimiento:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvFechaNacimiento" runat="server" ControlToValidate="txtFechaNacimiento" 
                                ErrorMessage="La fecha de nacimiento es requerida" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6 mb-3">
                            <asp:Label runat="server" Text="Dirección:" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mt-3">
                        <div class="col-md-12">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-success me-2" OnClick="btnGuardar_Click" Visible="false" />
                            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-warning me-2" OnClick="btnActualizar_Click" Visible="false" />
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger me-2" OnClick="btnEliminar_Click" Visible="false" 
                                OnClientClick="return confirm('¿Está seguro de eliminar este estudiante?');" />
                            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" Visible="false" />
                        </div>
                    </div>

                    <div class="row mt-3">
                        <div class="col-md-12">
                            <asp:Label ID="lblMensaje" runat="server" ForeColor="Green" Visible="false"></asp:Label>
                            <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Botones de Exportación -->
            <div class="card">
                <div class="card-header">Reportes y Exportación</div>
                <div class="card-body">
                    <asp:Button ID="btnExportarPDF" runat="server" Text="Exportar a PDF" CssClass="btn btn-danger me-2" OnClick="btnExportarPDF_Click" CausesValidation="false" />
                    <asp:Button ID="btnExportarExcel" runat="server" Text="Exportar a Excel" CssClass="btn btn-success" OnClick="btnExportarExcel_Click" CausesValidation="false" />
                </div>
            </div>

            <!-- GridView de Estudiantes -->
            <div class="card">
                <div class="card-header">Lista de Estudiantes</div>
                <div class="card-body">
                    <asp:GridView ID="gvEstudiantes" runat="server" CssClass="table table-striped table-hover" 
                        AutoGenerateColumns="False" OnRowCommand="gvEstudiantes_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Carnet" HeaderText="Carnet" />
                            <asp:BoundField DataField="PrimerNombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="PrimerApellido" HeaderText="Apellido" />
                            <asp:BoundField DataField="Carrera" HeaderText="Carrera" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:Button ID="btnSeleccionar" runat="server" Text="Seleccionar" 
                                        CssClass="btn btn-sm btn-primary" CommandName="Seleccionar" 
                                        CommandArgument='<%# Eval("EstudianteID") %>' CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>