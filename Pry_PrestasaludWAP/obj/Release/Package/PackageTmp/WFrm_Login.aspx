<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WFrm_Login.aspx.cs" Inherits="Pry_PrestasaludWAP.WFrm_Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Exámenes de asegurabilidad | Ingreso</title>
    <link href="css/Estilos.css" rel="stylesheet" type="text/css" />
    <link href="Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/Logueo.css?v=20261126" rel="stylesheet" type="text/css" />
    <script src="<%= ResolveUrl("~/Scripts/jquery-1.10.2.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Bootstrap/js/bootstrap.min.js") %>"></script>
</head>
<body class="login-page">
    <form id="form1" runat="server">
        <div id="tkid" runat="server"></div>
        <asp:Panel ID="pnlLogueo" runat="server" CssClass="login-shell">
            <asp:Panel ID="pnlDiv1" runat="server" Visible="false" />
            <asp:Panel ID="pnlLogin" runat="server" CssClass="login-card" DefaultButton="btnIngresar">
                <div class="login-art" role="img" aria-label="Sistema de agendamiento de exámenes de asegurabilidad"></div>
                <asp:Panel ID="pnlDatosLogin" runat="server" CssClass="login-content">
                    <asp:Panel ID="pnlDiv2" runat="server" Visible="false" />
                    <h1>Bienvenido</h1>
                    <p class="login-intro">Ingresa tus credenciales para continuar.</p>
                    <div class="login-field">
                        <label for="txtukyxz">Usuario</label>
                        <asp:TextBox ID="txtukyxz" runat="server" CssClass="form-control" autocomplete="off" MaxLength="80" TabIndex="1" />
                    </div>
                    <div class="login-field">
                        <label for="txtppkd">Contraseña</label>
                        <asp:TextBox ID="txtppkd" runat="server" CssClass="form-control" MaxLength="20" TabIndex="2" TextMode="Password" />
                    </div>
                    <div class="login-action">
                        <asp:ImageButton ID="btnIngresar" runat="server" ImageUrl="~/Botones/btnInciarsesion.png" OnClick="btnIngresar_Click" TabIndex="3" CssClass="login-submit" AlternateText="Iniciar sesión" />
                    </div>
                    <div class="login-messages" aria-live="polite">
                        <asp:Label ID="lblError" runat="server" CssClass="login-error" />
                        <asp:Label ID="lblmensaje" runat="server" CssClass="login-notice" />
                    </div>
                </asp:Panel>
            </asp:Panel>
            <asp:Panel ID="pnlDiv0" runat="server" Visible="false" />
            <div class="login-footer">
                <asp:Label ID="lblPie1" runat="server" Text="Plataforma de exámenes de asegurabilidad" />
            </div>
        </asp:Panel>
    </form>
</body>
</html>
