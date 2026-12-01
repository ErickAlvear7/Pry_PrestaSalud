<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrmUsuariosCanalExamenes.aspx.cs" Inherits="Pry_PrestasaludWAP.Usuarios.FrmUsuariosCanalExamenes" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Usuarios por campaña y canal</title>
    <link href="../Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background:#f5f7fa; color:#233c4d; }
        .contenido { max-width:1200px; margin:20px auto; padding:0 16px; }
        .bloque { background:white; border:1px solid #d9e3eb; border-radius:5px; padding:20px; margin-bottom:18px; }
        .bloque h2 { font-size:18px; margin:0 0 18px; }
        .campos { display:flex; flex-wrap:wrap; gap:14px; align-items:flex-end; }
        .campos > div { flex:1 1 230px; }
        .campos label { display:block; font-size:13px; }
        .nota { font-size:12px; color:#697f8e; margin:10px 0; }
        .subformulario { margin-top:16px; padding:16px; background:#f5f9fc; border:1px solid #d6e6f0; border-radius:4px; }
        .opciones td { padding:0 22px 12px 0; }
        .opciones label { margin-left:5px; }
        .check { display:inline-flex; align-items:center; gap:7px; margin:12px 22px 12px 0; }
        .check input { margin:0; }
        .acciones { display:flex; flex-wrap:wrap; gap:10px; margin-top:16px; }
        .tabla-contenedor { overflow-x:auto; }
        .table th { background:#f5f7fa; font-size:12px; }
        .table td { font-size:12px; vertical-align:middle !important; }
        .table a { margin-right:12px; }
        .paginador td { padding:8px; }
    </style>
</head>
<body>
<form id="form1" runat="server" enctype="multipart/form-data">
<asp:ScriptManager ID="SmUsuarios" runat="server" />
<div class="contenido">
    <h1 style="font-size:25px;">Usuarios por campaña y canal</h1>
    <asp:Label ID="LblMensaje" runat="server" style="display:block;" />
    <asp:Panel ID="PnlPrincipal" runat="server">
        <div class="bloque">
            <h2>1. Cliente / campaña y canal</h2>
            <div class="campos">
                <div><label>Cliente / campaña</label><asp:DropDownList ID="DdlCampania" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="DdlCampania_Changed" /></div>
                <asp:Button ID="BtnNuevaCampania" runat="server" Text="Nueva campaña" CssClass="btn btn-primary" OnClick="BtnNuevaCampania_Click" CausesValidation="false" />
                <div><label>Producto / canal</label><asp:DropDownList ID="DdlProducto" runat="server" CssClass="form-control" /></div>
                <asp:Button ID="BtnNuevoProducto" runat="server" Text="Nuevo canal" CssClass="btn btn-primary" OnClick="BtnNuevoProducto_Click" CausesValidation="false" />
            </div>
            <asp:Panel ID="PnlCampania" runat="server" Visible="false" CssClass="subformulario">
                <div class="campos">
                    <div><label>Nombre de campaña</label><asp:TextBox ID="TxtCampania" runat="server" MaxLength="250" CssClass="form-control" /></div>
                    <div><label>Descripción</label><asp:TextBox ID="TxtDescripcionCampania" runat="server" MaxLength="250" CssClass="form-control" /></div>
                    <asp:Button ID="BtnGuardarCampania" runat="server" Text="Guardar campaña" CssClass="btn btn-success" OnClick="BtnGuardarCampania_Click" CausesValidation="false" />
                </div>
            </asp:Panel>
            <asp:Panel ID="PnlProducto" runat="server" Visible="false" CssClass="subformulario">
                <div class="campos">
                    <div><label>Nombre del canal</label><asp:TextBox ID="TxtProducto" runat="server" MaxLength="250" CssClass="form-control" /></div>
                    <div><label>Descripción</label><asp:TextBox ID="TxtDescripcionProducto" runat="server" MaxLength="250" CssClass="form-control" /></div>
                    <div><label>Copiar configuración básica de</label><asp:DropDownList ID="DdlProductoBase" runat="server" CssClass="form-control" /></div>
                    <asp:Button ID="BtnGuardarProducto" runat="server" Text="Guardar canal" CssClass="btn btn-success" OnClick="BtnGuardarProducto_Click" CausesValidation="false" />
                </div>
            </asp:Panel>
        </div>
        <div class="bloque">
            <h2>2. Usuario</h2>
            <asp:RadioButtonList ID="RblModo" runat="server" RepeatDirection="Horizontal" CssClass="opciones" AutoPostBack="true" OnSelectedIndexChanged="RblModo_Changed">
                <asp:ListItem Value="NUEVO" Selected="true">Crear usuario</asp:ListItem>
                <asp:ListItem Value="ASIGNAR">Usuario existente</asp:ListItem>
            </asp:RadioButtonList>
            <asp:Panel ID="PnlNuevoUsuario" runat="server">
                <div class="campos">
                    <div><label>Login (máximo 16 caracteres)</label><asp:TextBox ID="TxtLogin" runat="server" MaxLength="16" CssClass="form-control" autocomplete="off" /></div>
                    <div><label>Nombres</label><asp:TextBox ID="TxtNombres" runat="server" MaxLength="80" CssClass="form-control" /></div>
                    <div><label>Apellidos</label><asp:TextBox ID="TxtApellidos" runat="server" MaxLength="80" CssClass="form-control" /></div>
                </div>
                <div class="campos" style="margin-top:14px;">
                    <div><label>Correo</label><asp:TextBox ID="TxtCorreo" runat="server" MaxLength="80" CssClass="form-control" /></div>
                    <div><label>Perfil de acceso</label><asp:DropDownList ID="DdlPerfil" runat="server" CssClass="form-control" /></div>
                    <div><label>Departamento</label><asp:DropDownList ID="DdlDepartamento" runat="server" CssClass="form-control" /></div>
                </div>
                <div class="campos" style="margin-top:14px;">
                    <div><label>Contraseña inicial</label><asp:TextBox ID="TxtClave" runat="server" TextMode="Password" MaxLength="20" CssClass="form-control" autocomplete="new-password" /></div>
                    <div><label>Confirmar contraseña</label><asp:TextBox ID="TxtConfirmarClave" runat="server" TextMode="Password" MaxLength="20" CssClass="form-control" autocomplete="new-password" /></div>
                    <div><label>Fecha de caducidad (opcional)</label><asp:TextBox ID="TxtCaducidad" runat="server" TextMode="Date" CssClass="form-control" /></div>
                </div>
                <asp:CheckBox ID="ChkActivo" runat="server" Checked="true" Text="Usuario activo" CssClass="check" />
                <asp:CheckBox ID="ChkCambiarClave" runat="server" Checked="true" Text="Cambiar clave al ingresar" CssClass="check" />
                <asp:CheckBox ID="ChkCaduca" runat="server" Text="La contraseña caduca" CssClass="check" />
            </asp:Panel>
            <asp:Panel ID="PnlUsuarioExistente" runat="server" Visible="false">
                <div class="campos">
                    <div><label>Buscar por login, nombre o documento</label><asp:TextBox ID="TxtBuscarUsuario" runat="server" MaxLength="100" CssClass="form-control" placeholder="Buscar usuario" /></div>
                    <asp:Button ID="BtnBuscarUsuario" runat="server" Text="Buscar" CssClass="btn btn-primary" OnClick="BtnBuscarUsuario_Click" CausesValidation="false" />
                    <div><label>Usuario</label><asp:DropDownList ID="DdlUsuario" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="DdlUsuario_Changed" /></div>
                </div>
                <p class="nota"><asp:Label ID="LblUsuario" runat="server" /></p>
                <div class="campos" style="margin-top:14px;">
                    <div><label>Nueva contraseña (opcional)</label><asp:TextBox ID="TxtNuevaClave" runat="server" TextMode="Password" MaxLength="20" CssClass="form-control" autocomplete="new-password" /></div>
                    <div><label>Confirmar nueva contraseña</label><asp:TextBox ID="TxtConfirmarNuevaClave" runat="server" TextMode="Password" MaxLength="20" CssClass="form-control" autocomplete="new-password" /></div>
                </div>
                <asp:CheckBox ID="ChkCambiarClaveRestablecida" runat="server" Checked="true" Text="Cambiar la nueva contraseña al ingresar" CssClass="check" />
            </asp:Panel>
            <div class="campos" style="margin-top:14px;">
                <div><label>Ruta del logo del usuario (opcional, máximo 50 caracteres)</label><asp:TextBox ID="TxtLogo" runat="server" MaxLength="50" Text="~/Images/" CssClass="form-control" placeholder="~/Images/unidos1.png" /><asp:FileUpload ID="FuLogo" runat="server" accept="image/png,image/jpeg" /></div>
                <div><label>Ruta del logo del menú (opcional, máximo 50 caracteres)</label><asp:TextBox ID="TxtLogoMenu" runat="server" MaxLength="50" Text="~/Images/" CssClass="form-control" placeholder="~/Images/unidos1.png" /><asp:FileUpload ID="FuLogoMenu" runat="server" accept="image/png,image/jpeg" /></div>
            </div>
            <div class="acciones">
                <asp:Button ID="BtnGuardar" runat="server" Text="Crear usuario y asignar" CssClass="btn btn-success" OnClick="BtnGuardar_Click" CausesValidation="false" UseSubmitBehavior="false" />
                <asp:Button ID="BtnLimpiar" runat="server" Text="Limpiar formulario" CssClass="btn btn-default" OnClick="BtnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>
        <div class="bloque">
            <h2>Usuarios configurados en este mantenimiento</h2>
            <asp:UpdatePanel ID="UpListado" runat="server" UpdateMode="Conditional"><ContentTemplate>
            <div style="margin-bottom:12px;max-width:520px;">
                <label for="<%= TxtFiltroListado.ClientID %>">Buscar usuario, nombre, campaña o canal</label>
                <asp:TextBox ID="TxtFiltroListado" runat="server" CssClass="form-control" MaxLength="100" placeholder="Buscar usuario" oninput="buscarAsignaciones();" onkeydown="if(event.keyCode===13){event.preventDefault();buscarAsignacionesAhora();return false;}" />
                <asp:Button ID="BtnFiltrarListado" runat="server" Text="Buscar" style="display:none" OnClick="BtnFiltrarListado_Click" CausesValidation="false" />
            </div>
            <div class="tabla-contenedor">
                <asp:GridView ID="GrdvAsignaciones" runat="server" CssClass="table table-bordered table-condensed" Width="100%" AutoGenerateColumns="false" DataKeyNames="CodigoUsuario" AllowPaging="true" PageSize="5" OnPageIndexChanging="GrdvAsignaciones_PageIndexChanging" OnRowCommand="GrdvAsignaciones_RowCommand" ShowHeaderWhenEmpty="true" EmptyDataText="No hay usuarios que coincidan con la búsqueda.">
                    <Columns>
                        <asp:TemplateField HeaderText="#"><ItemTemplate><%# GrdvAsignaciones.PageIndex * GrdvAsignaciones.PageSize + Container.DataItemIndex %  GrdvAsignaciones.PageSize + 1 %></ItemTemplate><HeaderStyle HorizontalAlign="Center" /><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                        <asp:BoundField DataField="Login" HeaderText="Usuario" />
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="Campania" HeaderText="Campaña" />
                        <asp:BoundField DataField="Producto" HeaderText="Canal" />
                        <asp:TemplateField HeaderText="Asignación activa"><ItemTemplate>
                        <asp:LinkButton ID="BtnEstado" runat="server" CommandName='<%# Convert.ToBoolean(Eval("Activa")) ? "DesactivarUsuario" : "ActivarUsuario" %>' CommandArgument='<%# Eval("CodigoUsuario") %>' CausesValidation="false" ToolTip='<%# Convert.ToBoolean(Eval("Activa")) ? "Desactivar asignación" : "Activar asignación" %>' OnClientClick="return confirm('¿Cambiar el estado de esta asignación?');" style="font-size:20px;text-decoration:none;" ForeColor='<%# Convert.ToBoolean(Eval("Activa")) ? System.Drawing.Color.Green : System.Drawing.Color.Firebrick %>' Text='<%# Convert.ToBoolean(Eval("Activa")) ? "&#10003;" : "&#10007;" %>' />
                        </ItemTemplate><HeaderStyle HorizontalAlign="Center" /><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                        <asp:TemplateField HeaderText="Editar"><ItemTemplate>
                            <asp:LinkButton ID="BtnEditar" runat="server" Text="&#9998;" ToolTip="Editar asignación y logos" style="font-size:20px;text-decoration:none;" CommandName="SeleccionarUsuario" CommandArgument='<%# Eval("CodigoUsuario") %>' CausesValidation="false" />
                        </ItemTemplate><HeaderStyle HorizontalAlign="Center" /><ItemStyle HorizontalAlign="Center" /></asp:TemplateField>
                    </Columns>
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="Primera" LastPageText="Última" />
                    <PagerStyle CssClass="paginador" />
                </asp:GridView>
            </div>
            </ContentTemplate></asp:UpdatePanel>
        </div>
    </asp:Panel>
</div>
<script type="text/javascript">
    var esperaAsignaciones, recuperarFocoAsignaciones = false, posicionAsignaciones = 0;
    function buscarAsignaciones() {
        window.clearTimeout(esperaAsignaciones);
        esperaAsignaciones = window.setTimeout(buscarAsignacionesAhora, 450);
    }
    function buscarAsignacionesAhora() {
        window.clearTimeout(esperaAsignaciones);
        var campo = document.getElementById('<%= TxtFiltroListado.ClientID %>');
        recuperarFocoAsignaciones = true;
        posicionAsignaciones = campo.selectionStart || campo.value.length;
        document.getElementById('<%= BtnFiltrarListado.ClientID %>').click();
    }
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        if (!recuperarFocoAsignaciones) return;
        recuperarFocoAsignaciones = false;
        var campo = document.getElementById('<%= TxtFiltroListado.ClientID %>');
        if (campo) { campo.focus(); if (campo.setSelectionRange) campo.setSelectionRange(posicionAsignaciones, posicionAsignaciones); }
    });
</script>
</form>
</body>
</html>
