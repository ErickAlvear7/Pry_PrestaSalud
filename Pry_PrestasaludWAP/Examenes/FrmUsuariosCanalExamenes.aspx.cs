using System;
using System.Data;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pry_PrestasaludWAP.Usuarios
{
    public partial class FrmUsuariosCanalExamenes : Page
    {
        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }
        private int Actor
        {
            get
            {
                int codigo;
                if (!int.TryParse(Convert.ToString(Session["usuCodigo"]), out codigo) || codigo <= 0)
                    throw new InvalidOperationException("La sesión expiró.");
                return codigo;
            }
        }
        private string Terminal { get { return Convert.ToString(Session["MachineName"]); } }
        private DataSet Consultar(string accion, int campania = 0, int usuario = 0, string texto = "")
        { return new Conexion(2, "").FunConsultarUsuariosCanalExamenes(Actor, accion, campania, usuario, texto); }
        private static DataTable Tabla(DataSet ds)
        {
            if (ds == null || ds.Tables.Count == 0) throw new InvalidOperationException("La consulta no devolvió información.");
            return ds.Tables[0];
        }
        private void Aviso(string texto, bool error = false)
        { LblMensaje.Text = HttpUtility.HtmlEncode(texto); LblMensaje.CssClass = error ? "alert alert-danger" : "alert alert-success"; }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                new Conexion(2, "").ValidarPermisoUsuariosCanalExamenes(Actor);
                if (!IsPostBack)
                {
                    CargarCampanias(); CargarProductos();
                    Enlazar(DdlProductoBase, Tabla(Consultar("PRODUCTOS")), "Codigo", "Descripcion", "Seleccione producto base");
                    SeleccionarSiExiste(DdlProductoBase, "331");
                    CargarPerfilDepartamento();
                    TxtCaducidad.Text = "";
                    CargarListado();
                }
            }
            catch (Exception ex) { PnlPrincipal.Visible = false; Aviso(ex.Message, true); }
        }
        private static void Enlazar(DropDownList combo, DataTable datos, string valor, string texto, string titulo)
        {
            combo.Items.Clear(); combo.DataSource = datos; combo.DataValueField = valor; combo.DataTextField = texto; combo.DataBind();
            combo.Items.Insert(0, new ListItem("-- " + titulo + " --", "0"));
        }
        private static void SeleccionarSiExiste(DropDownList combo, string valor)
        { if (combo.Items.FindByValue(valor) != null) { combo.ClearSelection(); combo.SelectedValue = valor; } }
        private static int Codigo(DropDownList combo)
        { int n; return int.TryParse(combo.SelectedValue, out n) ? n : 0; }
        private void CargarCampanias(int seleccion = 0)
        {
            Enlazar(DdlCampania, Tabla(Consultar("CAMPANIAS")), "Codigo", "Descripcion", "Seleccione campaña");
            SeleccionarSiExiste(DdlCampania, seleccion.ToString());
        }
        private void CargarProductos(int seleccion = 0)
        {
            if (Codigo(DdlCampania) <= 0) { DdlProducto.Items.Clear(); DdlProducto.Items.Add(new ListItem("-- Seleccione campaña --", "0")); return; }
            Enlazar(DdlProducto, Tabla(Consultar("PRODUCTOS", Codigo(DdlCampania))), "Codigo", "Descripcion", "Seleccione canal");
            SeleccionarSiExiste(DdlProducto, seleccion.ToString());
        }
        private void CargarPerfilDepartamento()
        {
            Enlazar(DdlPerfil, Tabla(new Conexion(2, "").funConsultarSqls("sp_CargaCombos", new object[] { 0 })), "per_Codigo", "per_Descripcion", "Seleccione perfil");
            Enlazar(DdlDepartamento, Tabla(new Conexion(2, "").funConsultarSqls("sp_CargaCombos", new object[] { 1 })), "Codigo", "Descripcion", "Seleccione departamento");
            DataTable config = Tabla(Consultar("CONFIGURACION"));
            if (config.Rows.Count == 1)
            {
                SeleccionarSiExiste(DdlPerfil, Convert.ToString(config.Rows[0]["Perfil"]));
                SeleccionarSiExiste(DdlDepartamento, Convert.ToString(config.Rows[0]["Departamento"]));
            }
        }
        private void CargarListado()
        {
            DataTable origen = Tabla(Consultar("LISTADO"));
            DataTable datos = origen.Clone();
            string filtro = TxtFiltroListado.Text.Trim();
            foreach (DataRow fila in origen.Rows)
            {
                bool coincide = filtro.Length == 0;
                foreach (string columna in new[] { "Login", "Nombre", "Campania", "Producto" })
                    if (Convert.ToString(fila[columna]).IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0) coincide = true;
                if (coincide) datos.ImportRow(fila);
            }
            int ultima = datos.Rows.Count == 0 ? 0 : (datos.Rows.Count - 1) / GrdvAsignaciones.PageSize;
            if (GrdvAsignaciones.PageIndex > ultima) GrdvAsignaciones.PageIndex = ultima;
            GrdvAsignaciones.DataSource = datos; GrdvAsignaciones.DataBind();
        }
        protected void DdlCampania_Changed(object sender, EventArgs e)
        { try { CargarProductos(); } catch (Exception ex) { Aviso(ex.Message, true); } }
        protected void BtnNuevaCampania_Click(object sender, EventArgs e)
        { PnlCampania.Visible = !PnlCampania.Visible; PnlProducto.Visible = false; }
        protected void BtnNuevoProducto_Click(object sender, EventArgs e)
        {
            if (Codigo(DdlCampania) <= 0) { Aviso("Seleccione la campaña a la que pertenecerá el canal.", true); return; }
            PnlProducto.Visible = !PnlProducto.Visible; PnlCampania.Visible = false;
        }
        protected void BtnGuardarCampania_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtCampania.Text)) throw new InvalidOperationException("Ingrese el nombre de campaña.");
                DataRow r = Tabla(new Conexion(2, "").FunCrearMaestroCanalExamenes(Actor, "CAMPANIA", TxtCampania.Text.Trim(), TxtDescripcionCampania.Text.Trim(), 0, 0, Terminal)).Rows[0];
                CargarCampanias(Convert.ToInt32(r["Codigo"])); CargarProductos();
                PnlCampania.Visible = false; TxtCampania.Text = ""; TxtDescripcionCampania.Text = "";
                Aviso("Campaña creada y seleccionada.");
            }
            catch (Exception ex) { Aviso(ex.Message, true); }
        }
        protected void BtnGuardarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                if (Codigo(DdlCampania) <= 0 || Codigo(DdlProductoBase) <= 0 || string.IsNullOrWhiteSpace(TxtProducto.Text))
                    throw new InvalidOperationException("Complete campaña, nombre del canal y producto base.");
                DataRow r = Tabla(new Conexion(2, "").FunCrearMaestroCanalExamenes(Actor, "PRODUCTO", TxtProducto.Text.Trim(), TxtDescripcionProducto.Text.Trim(), Codigo(DdlCampania), Codigo(DdlProductoBase), Terminal)).Rows[0];
                CargarProductos(Convert.ToInt32(r["Codigo"]));
                Enlazar(DdlProductoBase, Tabla(Consultar("PRODUCTOS")), "Codigo", "Descripcion", "Seleccione producto base");
                PnlProducto.Visible = false; TxtProducto.Text = ""; TxtDescripcionProducto.Text = "";
                Aviso("Canal creado y seleccionado. Configure sus requisitos y exámenes antes de utilizarlo.");
            }
            catch (Exception ex) { Aviso(ex.Message, true); }
        }
        private void MostrarModo()
        {
            bool nuevo = RblModo.SelectedValue == "NUEVO";
            PnlNuevoUsuario.Visible = nuevo; PnlUsuarioExistente.Visible = !nuevo;
            BtnGuardar.Text = nuevo ? "Crear usuario y asignar" : "Guardar asignación";
        }
        protected void RblModo_Changed(object sender, EventArgs e)
        { MostrarModo(); }
        protected void BtnBuscarUsuario_Click(object sender, EventArgs e)
        {
            try { Enlazar(DdlUsuario, Tabla(Consultar("USUARIOS", texto: TxtBuscarUsuario.Text.Trim())), "Codigo", "Descripcion", "Seleccione usuario"); LblUsuario.Text = ""; }
            catch (Exception ex) { Aviso(ex.Message, true); }
        }
        protected void DdlUsuario_Changed(object sender, EventArgs e)
        { try { if (Codigo(DdlUsuario) > 0) CargarUsuario(Codigo(DdlUsuario)); } catch (Exception ex) { Aviso(ex.Message, true); } }
        private void CargarUsuario(int usuario)
        {
            TxtNuevaClave.Text = ""; TxtConfirmarNuevaClave.Text = ""; ChkCambiarClaveRestablecida.Checked = true;
            DataSet ds = Consultar("DETALLE", usuario: usuario);
            DataTable t = Tabla(ds); if (t.Rows.Count != 1) throw new InvalidOperationException("Usuario no disponible.");
            DataRow r = t.Rows[0];
            TxtLogo.Text = string.IsNullOrWhiteSpace(Convert.ToString(r["Logo"])) ? "~/Images/" : Convert.ToString(r["Logo"]);
            TxtLogoMenu.Text = string.IsNullOrWhiteSpace(Convert.ToString(r["LogoMenu"])) ? "~/Images/" : Convert.ToString(r["LogoMenu"]);
            LblUsuario.Text = HttpUtility.HtmlEncode(Convert.ToString(r["Login"]) + " · " + r["Nombres"] + " " + r["Apellidos"]
                + (Convert.ToBoolean(r["Activo"]) ? "" : " · Usuario inactivo"));
            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count == 1)
            {
                int camp = Convert.ToInt32(ds.Tables[1].Rows[0]["Campania"]);
                CargarCampanias(camp); CargarProductos(ds.Tables[1].Rows[0]["Producto"] == DBNull.Value ? 0 : Convert.ToInt32(ds.Tables[1].Rows[0]["Producto"]));
            }
            else if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 1)
                Aviso("El usuario tiene varias selecciones anteriores. Elija la campaña y el único canal que conservará.");
        }
        private static string NormalizarRutaLogo(string valor)
        {
            string ruta = (valor ?? "").Trim();
            if (ruta == "" || ruta.Equals("~/Images/", StringComparison.OrdinalIgnoreCase)) return "";
            if (ruta.IndexOf('/') < 0 && ruta.IndexOf('\\') < 0) ruta = "~/Images/" + ruta;
            if (ruta.Length > 50) throw new InvalidOperationException("La ruta del logo no debe superar 50 caracteres.");
            return ruta;
        }
        private static byte[] PrepararLogo(FileUpload archivo)
        {
            if (!archivo.HasFile) return null;
            string extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (extension != ".png" && extension != ".jpg" && extension != ".jpeg")
                throw new InvalidOperationException("Seleccione una imagen PNG o JPG.");
            if (archivo.PostedFile.ContentLength <= 0 || archivo.PostedFile.ContentLength > 2 * 1024 * 1024)
                throw new InvalidOperationException("Cada logo debe pesar como máximo 2 MB.");
            try
            {
                using (var entrada = new MemoryStream(archivo.FileBytes))
                using (var imagen = System.Drawing.Image.FromStream(entrada, true, true))
                {
                    if (imagen.RawFormat.Guid != System.Drawing.Imaging.ImageFormat.Png.Guid
                        && imagen.RawFormat.Guid != System.Drawing.Imaging.ImageFormat.Jpeg.Guid)
                        throw new InvalidOperationException("El archivo debe ser una imagen PNG o JPG válida.");
                    if (imagen.Width > 4096 || imagen.Height > 4096 || (long)imagen.Width * imagen.Height > 12000000)
                        throw new InvalidOperationException("La imagen es demasiado grande; máximo 4096 píxeles por lado y 12 megapíxeles.");
                    using (var limpia = new System.Drawing.Bitmap(imagen.Width, imagen.Height))
                    using (var dibujo = System.Drawing.Graphics.FromImage(limpia))
                    using (var salida = new MemoryStream())
                    {
                        dibujo.DrawImage(imagen, 0, 0, imagen.Width, imagen.Height);
                        limpia.Save(salida, System.Drawing.Imaging.ImageFormat.Png);
                        return salida.ToArray();
                    }
                }
            }
            catch (InvalidOperationException) { throw; }
            catch (Exception) { throw new InvalidOperationException("No se pudo leer la imagen. Seleccione un PNG o JPG válido."); }
        }
        private string GuardarLogo(byte[] imagen, List<string> creados, string rutaActual)
        {
            if (imagen == null) return rutaActual;
            // 50 caracteres: compatible con ambos campos existentes en la base.
            string ruta = "~/Images/LogosExamenes/" + Guid.NewGuid().ToString("N").Substring(0, 23) + ".png";
            string fisico = Server.MapPath(ruta);
            Directory.CreateDirectory(Path.GetDirectoryName(fisico));
            using (var destino = new FileStream(fisico, FileMode.CreateNew, FileAccess.Write))
            {
                creados.Add(fisico);
                destino.Write(imagen, 0, imagen.Length);
            }
            return ruta;
        }
        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            var creados = new List<string>();
            bool confirmado = false;
            bool guardadoIniciado = false;
            try
            {
                if (Codigo(DdlCampania) <= 0 || Codigo(DdlProducto) <= 0) throw new InvalidOperationException("Seleccione campaña y canal.");
                bool nuevo = RblModo.SelectedValue == "NUEVO";
                if (!nuevo && Codigo(DdlUsuario) <= 0) throw new InvalidOperationException("Seleccione el usuario existente.");
                string clave = "";
                DateTime fecha = DateTime.Today.AddYears(1);
                if (nuevo)
                {
                    if (string.IsNullOrWhiteSpace(TxtLogin.Text) || TxtLogin.Text.Trim().Length > 16
                        || string.IsNullOrWhiteSpace(TxtNombres.Text) || string.IsNullOrWhiteSpace(TxtApellidos.Text)
                        || Codigo(DdlPerfil) <= 0 || Codigo(DdlDepartamento) <= 0)
                        throw new InvalidOperationException("Complete login, nombres, apellidos, perfil y departamento.");
                    if (string.IsNullOrEmpty(TxtClave.Text) || TxtClave.Text.Length > 20 || TxtClave.Text != TxtConfirmarClave.Text)
                        throw new InvalidOperationException("Ingrese y confirme la misma contraseña (máximo 20 caracteres).");
                    if ((ChkCaduca.Checked || !string.IsNullOrWhiteSpace(TxtCaducidad.Text))
                        && (!DateTime.TryParseExact(TxtCaducidad.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha) || fecha.Year < 1753))
                        throw new InvalidOperationException("Seleccione una fecha de caducidad válida.");
                    if (ChkCaduca.Checked && fecha.Date < DateTime.Today) throw new InvalidOperationException("La fecha de caducidad ya pasó.");
                    clave = new Funciones().EncriptaMD5(TxtClave.Text);
                }
                if (!nuevo && (!string.IsNullOrEmpty(TxtNuevaClave.Text) || !string.IsNullOrEmpty(TxtConfirmarNuevaClave.Text)))
                {
                    if (string.IsNullOrWhiteSpace(TxtNuevaClave.Text) || TxtNuevaClave.Text.Length > 20 || TxtNuevaClave.Text != TxtConfirmarNuevaClave.Text)
                        throw new InvalidOperationException("Ingrese y confirme la misma nueva contraseña (máximo 20 caracteres).");
                    clave = new Funciones().EncriptaMD5(TxtNuevaClave.Text);
                }
                new Conexion(2, "").ValidarPermisoUsuariosCanalExamenes(Actor);
                byte[] imagenUsuario = PrepararLogo(FuLogo);
                byte[] imagenMenu = PrepararLogo(FuLogoMenu);
                string rutaUsuario = GuardarLogo(imagenUsuario, creados, NormalizarRutaLogo(TxtLogo.Text));
                string rutaMenu = GuardarLogo(imagenMenu, creados, NormalizarRutaLogo(TxtLogoMenu.Text));
                object[] datos ={Actor,nuevo?"NUEVO":"ASIGNAR",nuevo?0:Codigo(DdlUsuario),Codigo(DdlPerfil),Codigo(DdlDepartamento),
                    TxtNombres.Text.Trim().ToUpper(),TxtApellidos.Text.Trim().ToUpper(),TxtLogin.Text.Trim(),clave,TxtCorreo.Text.Trim(),
                    Codigo(DdlCampania),Codigo(DdlProducto),nuevo?ChkCambiarClave.Checked:ChkCambiarClaveRestablecida.Checked,ChkCaduca.Checked,fecha,Terminal,ChkActivo.Checked,rutaUsuario,rutaMenu};
                guardadoIniciado = true;
                DataTable resultado = Tabla(new Conexion(2, "").FunGuardarUsuarioCanalExamenes(datos));
                if (resultado.Rows.Count != 1 || Convert.ToString(resultado.Rows[0]["Resultado"]) != "OK-ASIGNADO")
                    throw new InvalidOperationException("No se confirmó la asignación.");
                confirmado = true;
                if (!nuevo && clave.Length > 0 && (!resultado.Columns.Contains("ClaveActualizada") || !Convert.ToBoolean(resultado.Rows[0]["ClaveActualizada"])))
                    throw new InvalidOperationException("La asignación se guardó, pero no se confirmó el cambio de contraseña. Actualice el procedimiento de guardado incluido y vuelva a intentarlo.");
                int usuario = Convert.ToInt32(resultado.Rows[0]["Codigo"]);
                TxtClave.Text = ""; TxtConfirmarClave.Text = ""; TxtNuevaClave.Text = ""; TxtConfirmarNuevaClave.Text = "";
                RblModo.SelectedValue = "ASIGNAR"; MostrarModo();
                Enlazar(DdlUsuario, Tabla(Consultar("USUARIOS", usuario: usuario)), "Codigo", "Descripcion", "Seleccione usuario");
                SeleccionarSiExiste(DdlUsuario, usuario.ToString()); CargarUsuario(usuario); CargarListado();
                Aviso(nuevo ? "Usuario creado y asociado correctamente." : clave.Length > 0 ? "Asignación y nueva contraseña guardadas correctamente." : "Asignación guardada correctamente.");
            }
            catch (Exception ex) { Aviso(ex is UnauthorizedAccessException ? "La aplicación no tiene permiso para guardar imágenes en Images/LogosExamenes." : ex.Message, true); }
            finally
            {
                if (!confirmado && !guardadoIniciado) foreach (string archivo in creados)
                        try { File.Delete(archivo); } catch (Exception) { System.Diagnostics.Trace.TraceWarning("No se pudo retirar un logo no confirmado."); }
            }
        }
        protected void BtnLimpiar_Click(object sender, EventArgs e)
        {
            TxtLogin.Text = ""; TxtNombres.Text = ""; TxtApellidos.Text = ""; TxtCorreo.Text = ""; TxtClave.Text = ""; TxtConfirmarClave.Text = "";
            TxtNuevaClave.Text = ""; TxtConfirmarNuevaClave.Text = ""; ChkCambiarClaveRestablecida.Checked = true;
            TxtLogo.Text = "~/Images/"; TxtLogoMenu.Text = "~/Images/";
            TxtCaducidad.Text = ""; ChkCaduca.Checked = false;
            TxtBuscarUsuario.Text = ""; DdlUsuario.Items.Clear(); LblUsuario.Text = "";
            RblModo.SelectedValue = "NUEVO"; MostrarModo();
            DdlCampania.SelectedIndex = 0; CargarProductos(); PnlCampania.Visible = false; PnlProducto.Visible = false;
            LblMensaje.Text = ""; LblMensaje.CssClass = "";
        }
        protected void BtnFiltrarListado_Click(object sender, EventArgs e)
        {
            try { GrdvAsignaciones.EmptyDataText = "No hay usuarios que coincidan con la búsqueda."; GrdvAsignaciones.PageIndex = 0; CargarListado(); }
            catch (Exception) { GrdvAsignaciones.EmptyDataText = "No se pudo consultar el listado. Intente nuevamente."; GrdvAsignaciones.DataSource = null; GrdvAsignaciones.DataBind(); }
        }
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            // Row actions must refresh the form outside the partial listing.
            foreach (GridViewRow fila in GrdvAsignaciones.Rows)
            {
                Control seleccionar = fila.FindControl("BtnEditar");
                Control desactivar = fila.FindControl("BtnEstado");
                if (seleccionar != null) SmUsuarios.RegisterPostBackControl(seleccionar);
                if (desactivar != null) SmUsuarios.RegisterPostBackControl(desactivar);
            }
        }
        protected void GrdvAsignaciones_PageIndexChanging(object sender, GridViewPageEventArgs e)
        { e.Cancel = true; try { GrdvAsignaciones.PageIndex = Math.Max(0, e.NewPageIndex); CargarListado(); } catch (Exception ex) { Aviso(ex.Message, true); } }
        protected void GrdvAsignaciones_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SeleccionarUsuario" && e.CommandName != "DesactivarUsuario" && e.CommandName != "ActivarUsuario") return;
            try
            {
                int usuario; if (!int.TryParse(Convert.ToString(e.CommandArgument), out usuario) || usuario <= 0) throw new InvalidOperationException("Usuario no válido.");
                if (e.CommandName == "SeleccionarUsuario")
                {
                    RblModo.SelectedValue = "ASIGNAR"; MostrarModo();
                    Enlazar(DdlUsuario, Tabla(Consultar("USUARIOS", usuario: usuario)), "Codigo", "Descripcion", "Seleccione usuario");
                    SeleccionarSiExiste(DdlUsuario, usuario.ToString()); CargarUsuario(usuario); return;
                }
                bool activar = e.CommandName == "ActivarUsuario";
                int campania = 0, producto = 0;
                if (activar)
                {
                    DataTable detalle = Tabla(Consultar("DETALLE", usuario: usuario));
                    if (detalle.Rows.Count != 1 || !Convert.ToBoolean(detalle.Rows[0]["Activo"]))
                        throw new InvalidOperationException("La cuenta de usuario está inactiva. Actívela en el mantenimiento habitual de usuarios.");
                    DataTable listado = Tabla(Consultar("LISTADO"));
                    if (!listado.Columns.Contains("CodigoCampania") || !listado.Columns.Contains("CodigoProducto"))
                        throw new InvalidOperationException("Actualice el procedimiento de consulta antes de activar la asignación.");
                    foreach (DataRow fila in listado.Rows)
                        if (Convert.ToInt32(fila["CodigoUsuario"]) == usuario)
                        { campania = Convert.ToInt32(fila["CodigoCampania"]); producto = fila["CodigoProducto"] == DBNull.Value ? 0 : Convert.ToInt32(fila["CodigoProducto"]); break; }
                    if (campania <= 0 || producto <= 0)
                        throw new InvalidOperationException("Use el lápiz para seleccionar campaña y canal antes de activar.");
                }
                object[] datos = { Actor, activar ? "ASIGNAR" : "DESACTIVAR", usuario, 0, 0, "", "", "", "", "", campania, producto, false, false, DateTime.Today, Terminal, true };
                DataTable resultado = Tabla(new Conexion(2, "").FunGuardarUsuarioCanalExamenes(datos));
                if (resultado.Rows.Count != 1 || Convert.ToString(resultado.Rows[0]["Resultado"]) != (activar ? "OK-ASIGNADO" : "OK-DESACTIVADO"))
                    throw new InvalidOperationException("No se confirmó el cambio de estado.");
                CargarListado(); Aviso(activar ? "Asignación activada." : "Asignación desactivada.");
            }
            catch (Exception ex) { Aviso(ex.Message, true); }
        }
    }
}
