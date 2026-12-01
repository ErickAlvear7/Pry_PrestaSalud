using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pry_PrestasaludWAP.Examenes
{
    public partial class FrmSolicitudOperadorAdmin : Page
    {
        #region Variables
        DataSet dts = new DataSet();
        Object[] objparam = new Object[1];
        ImageButton imgdescargar = new ImageButton();
        ImageButton imgview = new ImageButton();
        ImageButton imgagendar = new ImageButton();
        string codigoexso = "", codigopers = "", estado = "", codigotitu = "", type = "", Name = "", extension = "",
            codigoprod = "";
        #endregion

        #region Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (Session["usuCodigo"] == null || Session["usuCodigo"].ToString() == "")
                    Response.Redirect("~/Reload.html");
                if (!IsPostBack)
                {
                    Session["Descargado"] = "NO";
                    Lbltitulo.Text = "Administrar Solicitud Exámenes";
                    FunCargaMantenimiento();
                    if (Request["MensajeRetornado"] != null) SIFunBasicas.Basicas.PresentarMensaje(Page, "::PRESTASALUD::", Request["MensajeRetornado"].ToString());
                }
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }
        #endregion

        #region Procedimientos y Funciones
        protected void FunCargaMantenimiento()
        {
            Array.Resize(ref objparam, 3);
            objparam[0] = 0;
            objparam[1] = "";
            objparam[2] = 144;
            dts = new Conexion(2, "").funConsultarSqls("sp_ConsultaDatos", objparam);
            if (dts == null || dts.Tables.Count == 0) throw new InvalidOperationException("No se obtuvo el listado inicial de solicitudes.");
            DataTable datos = dts.Tables[0].Copy();
            AgregarColumnasOrden(datos);
            foreach (DataRow r in datos.Rows)
            {
                r["OrdenCodigo"] = 0; r["EsOrdenAdicional"] = false; r["CodigoPersonaOrden"] = 0;
                r["EstadoOrden"] = ""; r["TipoOrden"] = "Inicial";
                r["NombreTitular"] = r["Cliente"]; r["DocumentoTitular"] = r["NumDocumento"];
            }
            DataSet adicionales = new Conexion(2, "").FunOrdenAdicionalAgenda(Convert.ToInt32(Session["usuCodigo"]), "LISTAR");
            if (adicionales == null || adicionales.Tables.Count == 0) throw new InvalidOperationException("No se obtuvo el listado de órdenes adicionales.");
            foreach (DataRow origen in adicionales.Tables[0].Rows)
            {
                DataRow fila = datos.NewRow();
                foreach (DataColumn columna in datos.Columns)
                    if (adicionales.Tables[0].Columns.Contains(columna.ColumnName)) fila[columna.ColumnName] = origen[columna.ColumnName];
                datos.Rows.Add(fila);
            }
            DateTime? desde = ViewState["AgendaFiltroDesde"] as DateTime?;
            DateTime? hasta = ViewState["AgendaFiltroHasta"] as DateTime?;
            string documento = Convert.ToString(ViewState["AgendaFiltroDocumento"]);
            string proceso = Convert.ToString(ViewState["AgendaFiltroProceso"]);
            datos = FiltrarSolicitudesAgenda(datos, desde, hasta, documento, proceso);
            datos = OrdenarSolicitudesAgenda(datos);
            LblResumenAgenda.Text = HttpUtility.HtmlEncode(datos.Rows.Count + " registro(s) · Desde: "
                + (desde.HasValue ? desde.Value.ToString("dd/MM/yyyy") : "Sin límite") + " · Hasta: "
                + (hasta.HasValue ? hasta.Value.ToString("dd/MM/yyyy") : "Sin límite")
                + " · Documento: " + (documento.Length == 0 ? "Todos" : documento)
                + " · Proceso: " + (proceso.Length == 0 ? "Todos" : proceso));
            int ultimaPagina = datos.Rows.Count == 0 ? 0 : (datos.Rows.Count - 1) / GrdvDatos.PageSize;
            if (GrdvDatos.PageIndex > ultimaPagina) GrdvDatos.PageIndex = ultimaPagina;
            GrdvDatos.DataSource = datos;
            GrdvDatos.DataBind();
        }

        private void FunActualizarEstado(int codigoexso)
        {
            try
            {
                Array.Resize(ref objparam, 11);
                objparam[0] = 21;
                objparam[1] = "";
                objparam[2] = "SRV";
                objparam[3] = "";
                objparam[4] = "";
                objparam[5] = "";
                objparam[6] = int.Parse(Session["usuCodigo"].ToString());
                objparam[7] = codigoexso;
                objparam[8] = 0;
                objparam[9] = 0;
                objparam[10] = 0;
                dts = new Conexion(2, "").funConsultarSqls("sp_ConsultaDatos1", objparam);
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }

        private void FunDownloadDocument(int codigo, int tipoConsulta)
        {
            try
            {
                Array.Resize(ref objparam, 3);
                objparam[0] = codigo;
                objparam[1] = "";
                objparam[2] = tipoConsulta;

                dts = new Conexion(2, "").funConsultarSqls("sp_ConsultaDatos", objparam);

                if (dts == null || dts.Tables.Count == 0 || dts.Tables[0].Rows.Count == 0)
                {
                    if (tipoConsulta == 223)
                    {
                        Lblerror.Text = "La solicitud no tiene un PDF generado.";
                    }
                    else if (tipoConsulta == 225)
                    {
                        Lblerror.Text = "La solicitud no tiene documento adicional DAQUILEMA.";
                    }
                    else
                    {
                        Lblerror.Text = "La solicitud no tiene un archivo adjunto.";
                    }

                    return;
                }

                if (dts.Tables[0].Rows[0]["DataBin"] == DBNull.Value)
                {
                    Lblerror.Text = "El documento no contiene información para descargar.";
                    return;
                }

                byte[] archivo = (byte[])dts.Tables[0].Rows[0]["DataBin"];

                if (archivo == null || archivo.Length == 0)
                {
                    Lblerror.Text = "El documento se encuentra vacío.";
                    return;
                }

                type = dts.Tables[0].Rows[0]["Tipo"].ToString();
                Name = dts.Tables[0].Rows[0]["Nombre"].ToString();

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = type;
                Response.AddHeader("content-disposition", "attachment;filename=\"" + Name + "\"");
                Response.Charset = "";
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.BinaryWrite(archivo);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                Session["Descargado"] = "SI";
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }
        #endregion

        #region Botones y Eventos
        protected void GrdvDatos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (OrdenDeFila(e.Row) > 0)
                    {
                        bool pendiente = Convert.ToString(GrdvDatos.DataKeys[e.Row.RowIndex].Values["EstadoOrden"]) == "ENVIADA";
                        e.Row.Cells[5].BackColor = pendiente ? System.Drawing.Color.LightGoldenrodYellow : System.Drawing.Color.LightGreen;
                        e.Row.Cells[5].Font.Bold = true;
                        e.Row.FindControl("ImgDescargar").Visible = false;
                        e.Row.FindControl("ImgDescargarDaquilema").Visible = false;
                        e.Row.FindControl("ImgCitaAdicional").Visible = false;
                        e.Row.FindControl("BtnResultados").Visible = false;
                        ImageButton agendar = e.Row.FindControl("ImgAgendar") as ImageButton;
                        agendar.Enabled = pendiente;
                        agendar.ToolTip = pendiente ? "Agendar esta orden adicional" : "Orden adicional ya agendada";
                        if (!pendiente) agendar.Style["opacity"] = "0.35";
                        return;
                    }
                    estado = GrdvDatos.DataKeys[e.Row.RowIndex].Values["EstadoCodigo"].ToString();
                    ImageButton btnAgendar = e.Row.FindControl("ImgAgendar") as ImageButton;

                    if (btnAgendar != null)
                    {
                        if (estado == "SRR" || estado == "SRV")
                        {
                            btnAgendar.Enabled = true;
                            btnAgendar.ToolTip = "Agendar solicitud";
                            btnAgendar.Style["opacity"] = "1";
                            btnAgendar.Style["cursor"] = "pointer";
                        }
                        else
                        {
                            btnAgendar.Enabled = false;
                            btnAgendar.ToolTip = "La solicitud ya se encuentra en una etapa posterior";
                            btnAgendar.Style["opacity"] = "0.35";
                            btnAgendar.Style["cursor"] = "not-allowed";
                        }
                    }

                    extension = GrdvDatos.DataKeys[e.Row.RowIndex].Values["Ext"].ToString();

                    switch (estado)
                    {
                        case "SRR":

                            e.Row.Cells[5].BackColor = System.Drawing.Color.LightSeaGreen;
                            break;

                        case "SRV":

                            e.Row.Cells[5].BackColor = System.Drawing.Color.Coral;
                            break;

                        case "SGA":

                            e.Row.Cells[5].BackColor = System.Drawing.Color.LightGreen;
                            break;

                        case "EXR":

                            e.Row.Cells[5].BackColor = System.Drawing.Color.Aquamarine;
                            e.Row.Cells[5].ForeColor = System.Drawing.Color.DarkSlateGray;
                            break;

                        // AUDITADO ACEPTADO
                        case "AUA":

                            e.Row.Cells[5].BackColor = System.Drawing.Color.LightGreen;
                            e.Row.Cells[5].ForeColor = System.Drawing.Color.DarkGreen;
                            break;


                        // AUDITADO RECHAZADO
                        case "AUR":

                            e.Row.Cells[5].BackColor = System.Drawing.Color.LightCoral;
                            e.Row.Cells[5].ForeColor = System.Drawing.Color.DarkRed;
                            break;
                    }

                    e.Row.Cells[5].Font.Bold = true;

                    LinkButton btnResultados = e.Row.FindControl("BtnResultados") as LinkButton;
                    if (btnResultados != null)
                    {
                        if (estado == "SGA")
                        {
                            btnResultados.Enabled = true;
                            btnResultados.ToolTip = "Cargar resultados de exámenes";
                            btnResultados.CssClass = "btn btn-success btn-xs";
                        }
                        else
                        {
                            btnResultados.Enabled = false;
                            btnResultados.ToolTip = "Disponible únicamente cuando la solicitud esté agendada";
                            btnResultados.CssClass = "btn btn-default btn-xs";
                            btnResultados.Style["opacity"] = "0.40";
                            btnResultados.Style["cursor"] = "not-allowed";
                        }
                    }

                    // ==========================================
                    // BOTON AGENDAR PRINCIPAL
                    // ==========================================

                    //ImageButton btnAgendar =
                    //    e.Row.FindControl("ImgAgendar")
                    //    as ImageButton;

                    if (btnAgendar != null)
                    {
                        // Primera cita:
                        // SRR o SRV pueden continuar al agendamiento.
                        if (
                            estado == "SRR" ||
                            estado == "SRV")
                        {
                            btnAgendar.Enabled = true;

                            btnAgendar.ToolTip = "Agendar primera cita";

                            btnAgendar.Style["opacity"] = "1";

                            btnAgendar.Style["cursor"] = "pointer";
                        }
                        else
                        {
                            btnAgendar.Enabled = false;

                            btnAgendar.ToolTip = "La solicitud ya fue agendada";

                            btnAgendar.Style["opacity"] = "0.35";

                            btnAgendar.Style["cursor"] = "not-allowed";
                        }
                    }


                    // ==========================================
                    // BOTON CITA ADICIONAL
                    // ==========================================

                    ImageButton btnCitaAdicional = e.Row.FindControl("ImgCitaAdicional") as ImageButton;

                    if (btnCitaAdicional != null)
                    {
                        // Solo se permite cuando ya existe
                        // una primera cita: estado SGA.
                        if (estado == "SGA")
                        {
                            btnCitaAdicional.Enabled = true;
                            btnCitaAdicional.ToolTip = "Registrar cita adicional";
                            btnCitaAdicional.Style["opacity"] = "1";
                            btnCitaAdicional.Style["cursor"] = "pointer";
                        }
                        else
                        {
                            btnCitaAdicional.Enabled = false;
                            btnCitaAdicional.ToolTip = "Disponible después del primer agendamiento";
                            btnCitaAdicional.Style["opacity"] = "0.35";
                            btnCitaAdicional.Style["cursor"] = "not-allowed";
                        }
                    }

                    ImageButton btnDaquilema = e.Row.FindControl("ImgDescargarDaquilema") as ImageButton;
                    string producto = "";

                    if (e.Row.DataItem != null)
                    {
                        object valorProducto = DataBinder.Eval(e.Row.DataItem, "Producto");
                        if (valorProducto != null)
                        {
                            producto = valorProducto.ToString().Trim();
                        }
                    }

                    bool esDaquilema = producto.IndexOf("DAQUILEMA", StringComparison.OrdinalIgnoreCase) >= 0;

                    if (btnDaquilema != null)
                    {
                        btnDaquilema.Visible = esDaquilema;
                    }
                }
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }

        protected void ImgDescargar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ImageButton boton = (ImageButton)sender;
                GridViewRow gvRow = (GridViewRow)boton.NamingContainer;

                int orden = OrdenDeFila(gvRow);
                if (orden > 0) { Response.Redirect("~/Examenes/VerOrdenAdicionalPdf.ashx?ambito=agenda&orden=" + orden, true); return; }
                codigoexso = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoEXSO"].ToString();
                FunDownloadDocument(int.Parse(codigoexso), 161);
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }
        protected void ImgDescargarPdf_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ImageButton boton = (ImageButton)sender;
                GridViewRow gvRow = (GridViewRow)boton.NamingContainer;
                int orden = OrdenDeFila(gvRow);
                if (orden > 0) { Response.Redirect("~/Examenes/VerOrdenAdicionalPdf.ashx?ambito=agenda&orden=" + orden, true); return; }
                codigoexso = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoEXSO"].ToString();

                FunDownloadDocument(int.Parse(codigoexso), 223);
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }

        protected void ImgDescargarDaquilema_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ImageButton boton = (ImageButton)sender;
                GridViewRow gvRow = (GridViewRow)boton.NamingContainer;
                int orden = OrdenDeFila(gvRow);
                if (orden > 0) { Response.Redirect("~/Examenes/VerOrdenAdicionalPdf.ashx?ambito=agenda&orden=" + orden, true); return; }
                codigoexso = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoEXSO"].ToString();

                FunDownloadDocument(int.Parse(codigoexso), 225);
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }

        protected void ImgAgendar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                GridViewRow filaOrden = (GridViewRow)((Control)sender).NamingContainer;
                int orden = OrdenDeFila(filaOrden);
                if (orden > 0) { AbrirAgendaOrden(orden); return; }
                if (Session["Descargado"] == null || Session["Descargado"].ToString() != "SI")
                {
                    new Funciones().funShowJSMessage("Descargue el Examen Solicitado!", this);
                    return;
                }

                GridViewRow gvRow = (GridViewRow)(sender as Control).Parent.Parent;

                codigoexso = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoEXSO"].ToString();
                codigoprod = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoPROD"].ToString();

                string estadoActual = GrdvDatos.DataKeys[gvRow.RowIndex].Values["EstadoCodigo"].ToString().Trim().ToUpper();

                if (estadoActual != "SRR" && estadoActual != "SRV")
                {
                    new Funciones().funShowJSMessage("La solicitud ya se encuentra en una etapa posterior y no puede volver a agendarse.", this);
                    return;
                }

                if (estadoActual == "SRR")
                {
                    FunActualizarEstado(int.Parse(codigoexso));
                }

                codigopers = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoPERS"].ToString();
                codigotitu = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoTITU"].ToString();

                Response.Redirect("~/Examenes/FrmAgendarExamenes.aspx" + "?CodigoTitular=" + codigotitu + "&CodigoProducto=" + codigoprod + "&CodigoEXSO=" + codigoexso + "&Regresar=1", true);
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }
        protected void ImgCitaAdicional_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ImageButton boton = sender as ImageButton;

                if (boton == null)
                {
                    return;
                }

                GridViewRow gvRow = boton.NamingContainer as GridViewRow;

                if (gvRow == null)
                {
                    return;
                }

                if (OrdenDeFila(gvRow) > 0) throw new InvalidOperationException("Esta acción corresponde a la solicitud inicial. Use Agendar en la fila de la orden adicional.");
                string estadoSolicitud = GrdvDatos.DataKeys[gvRow.RowIndex].Values["EstadoCodigo"].ToString().Trim();

                // Seguridad adicional
                if (estadoSolicitud != "SGA")
                {
                    new Funciones().funShowJSMessage("La cita adicional solamente está disponible para solicitudes ya agendadas.", this);
                    return;
                }

                string codigoEXSO = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoEXSO"].ToString();
                string codigoPROD = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoPROD"].ToString();
                string codigoTITU = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoTITU"].ToString();


                // IMPORTANTE:
                // NO llamar FunActualizarEstado()
                // NO exigir nueva descarga
                // NO generar nueva carta aquí.

                Response.Redirect(
                    "~/Examenes/FrmAgendarExamenes.aspx" +
                    "?CodigoTitular=" + codigoTITU +
                    "&CodigoProducto=" + codigoPROD +
                    "&CodigoEXSO=" + codigoEXSO +
                    "&Regresar=1" +
                    "&CitaAdicional=1",
                    true
                );
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }

        protected void BtnResultados_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton boton = sender as LinkButton;

                if (boton == null)
                {
                    return;
                }

                GridViewRow gvRow = boton.NamingContainer as GridViewRow;

                if (gvRow == null)
                {
                    return;
                }

                if (OrdenDeFila(gvRow) > 0) throw new InvalidOperationException("Esta acción corresponde a la solicitud inicial. Use Agendar en la fila de la orden adicional.");
                string codigoEXSO = GrdvDatos.DataKeys[gvRow.RowIndex].Values["CodigoEXSO"].ToString();
                string estadoSolicitud = GrdvDatos.DataKeys[gvRow.RowIndex].Values["EstadoCodigo"].ToString().Trim();

                if (estadoSolicitud != "SGA")
                {
                    new Funciones().funShowJSMessage("La solicitud debe estar agendada para cargar resultados.", this);
                    return;
                }

                Response.Redirect("~/Examenes/FrmResultadoExamen.aspx?CodigoEXSO=" + codigoEXSO, true);
            }
            catch (Exception ex)
            {
                Lblerror.Text = ex.ToString();
            }
        }
        #endregion
        private static void AgregarColumnasOrden(DataTable t)
        {
            string[] nombres = { "OrdenCodigo", "EsOrdenAdicional", "CodigoPersonaOrden", "EstadoOrden", "NombreTitular", "DocumentoTitular", "TipoOrden" };
            Type[] tipos = { typeof(int), typeof(bool), typeof(int), typeof(string), typeof(string), typeof(string), typeof(string) };
            for (int i = 0; i < nombres.Length; i++) if (!t.Columns.Contains(nombres[i])) t.Columns.Add(nombres[i], tipos[i]);
        }
        private int OrdenDeFila(GridViewRow fila)
        {
            int orden; return int.TryParse(Convert.ToString(GrdvDatos.DataKeys[fila.RowIndex].Values["OrdenCodigo"]), out orden) ? orden : 0;
        }
        private void AbrirAgendaOrden(int orden)
        {
            //if (Session["OrdenAdicionalPdfDescargada_" + orden] == null)
            //    throw new InvalidOperationException("Descargue primero el PDF de esta orden adicional desde la columna Examen.");
            if (Session["OrdenAdicionalPdfDescargada_" + orden] == null)
            {
                Lblerror.Text = "";
                new Funciones().funShowJSMessage(
                    "Descargar primero archivo adjunto", this);
                return;
            }
            DataSet ds = new Conexion(2, "").FunOrdenAdicionalAgenda(Convert.ToInt32(Session["usuCodigo"]), "DETALLE", orden);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count != 1)
                throw new InvalidOperationException("La orden adicional ya no está disponible.");
            DataRow r = ds.Tables[0].Rows[0];
            if (Convert.ToString(r["EstadoOrden"]) != "ENVIADA") throw new InvalidOperationException("Esta orden ya no está pendiente de agendar.");
            if (r["CodigoTITU"] == DBNull.Value) throw new InvalidOperationException("No se pudo identificar al paciente de esta orden.");
            Response.Redirect("~/Examenes/FrmAgendarExamenes.aspx?CodigoTitular=" + Convert.ToInt32(r["CodigoTITU"])
                + "&CodigoProducto=" + Convert.ToInt32(r["CodigoPROD"]) + "&CodigoEXSO=" + Convert.ToInt32(r["CodigoEXSO"])
                + "&Regresar=1&CitaAdicional=1&CodigoOrdenAdicional=" + orden, true);
        }

        protected void GrdvDatos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            e.Cancel = true;
            if (e.NewPageIndex < 0) return;
            try
            {
                Lblerror.Text = "";
                GrdvDatos.PageIndex = e.NewPageIndex;
                FunCargaMantenimiento();
            }
            catch (Exception ex)
            {
                Lblerror.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        protected void BtnConsultarAgenda_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime desde, hasta;
                DateTime? filtroDesde = null, filtroHasta = null;
                if (!string.IsNullOrWhiteSpace(TxtDesdeAgenda.Text))
                {
                    if (!DateTime.TryParseExact(TxtDesdeAgenda.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out desde))
                        throw new InvalidOperationException("Seleccione una fecha Desde válida.");
                    filtroDesde = desde;
                }
                if (!string.IsNullOrWhiteSpace(TxtHastaAgenda.Text))
                {
                    if (!DateTime.TryParseExact(TxtHastaAgenda.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out hasta))
                        throw new InvalidOperationException("Seleccione una fecha Hasta válida.");
                    filtroHasta = hasta;
                }
                if (filtroDesde.HasValue && filtroHasta.HasValue && filtroDesde.Value > filtroHasta.Value)
                    throw new InvalidOperationException("La fecha Desde no puede ser posterior a Hasta.");
                ViewState["AgendaFiltroDesde"] = filtroDesde;
                ViewState["AgendaFiltroHasta"] = filtroHasta;
                ViewState["AgendaFiltroDocumento"] = TxtDocumentoAgenda.Text.Trim();
                ViewState["AgendaFiltroProceso"] = DdlProcesoAgenda.SelectedValue;
                GrdvDatos.PageIndex = 0;
                Lblerror.Text = "";
                FunCargaMantenimiento();
            }
            catch (Exception ex) { Lblerror.Text = HttpUtility.HtmlEncode(ex.Message); }
        }
        protected void BtnLimpiarAgenda_Click(object sender, EventArgs e)
        {
            TxtDesdeAgenda.Text = ""; TxtHastaAgenda.Text = ""; TxtDocumentoAgenda.Text = "";
            DdlProcesoAgenda.SelectedIndex = 0;
            BtnConsultarAgenda_Click(sender, e);
        }
        internal static DataTable FiltrarSolicitudesAgenda(DataTable datos, DateTime? desde, DateTime? hasta, string documento, string proceso)
        {
            DataTable filtrados = datos.Clone();
            foreach (DataRow fila in datos.Rows)
            {
                if (!string.IsNullOrEmpty(documento) && !string.Equals(Convert.ToString(fila["NumDocumento"]).Trim(), documento.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrEmpty(proceso) && !string.Equals(Convert.ToString(fila["EstadoCodigo"]).Trim(), proceso, StringComparison.OrdinalIgnoreCase)) continue;
                if (desde.HasValue || hasta.HasValue)
                {
                    DateTime fecha;
                    if (!LeerFechaSolicitudAgenda(fila["FecSolicitud"], out fecha))
                        throw new InvalidOperationException("No se pudo interpretar la fecha de la solicitud " + fila["CodigoEXSO"] + ". Revise FecSolicitud.");
                    if (desde.HasValue && fecha.Date < desde.Value.Date) continue;
                    if (hasta.HasValue && fecha.Date > hasta.Value.Date) continue;
                }
                filtrados.ImportRow(fila);
            }
            return filtrados;
        }
        internal static bool LeerFechaSolicitudAgenda(object valor, out DateTime fecha)
        {
            if (valor is DateTime) { fecha = (DateTime)valor; return true; }
            // Operación 144: MM/dd/yyyy con hora AM/PM. Orden adicional: yyyy-MM-dd HH:mm:ss.
            // No usar la cultura del servidor para evitar intercambiar día y mes.
            return DateTime.TryParse(Convert.ToString(valor).Trim(), CultureInfo.GetCultureInfo("en-US"), DateTimeStyles.AllowWhiteSpaces, out fecha);
        }

        internal static DataTable OrdenarSolicitudesAgenda(DataTable datos)
        {
            DataTable ordenados = datos.Copy();
            string prefijo = "__OrdenAgenda";
            while (ordenados.Columns.Contains(prefijo + "Fecha") || ordenados.Columns.Contains(prefijo + "Solicitud")
                || ordenados.Columns.Contains(prefijo + "Orden") || ordenados.Columns.Contains(prefijo + "Posicion")) prefijo += "_";
            ordenados.Columns.Add(prefijo + "Fecha", typeof(DateTime));
            ordenados.Columns.Add(prefijo + "Solicitud", typeof(long));
            ordenados.Columns.Add(prefijo + "Orden", typeof(long));
            ordenados.Columns.Add(prefijo + "Posicion", typeof(int));
            for (int i = 0; i < ordenados.Rows.Count; i++)
            {
                DataRow fila = ordenados.Rows[i];
                DateTime fecha;
                if (!LeerFechaSolicitudAgenda(fila["FecSolicitud"], out fecha))
                    throw new InvalidOperationException("No se pudo ordenar la fecha de la solicitud " + fila["CodigoEXSO"] + ". Revise FecSolicitud.");
                fila[prefijo + "Fecha"] = fecha;
                fila[prefijo + "Solicitud"] = Convert.ToInt64(fila["CodigoEXSO"]);
                fila[prefijo + "Orden"] = ordenados.Columns.Contains("OrdenCodigo") && fila["OrdenCodigo"] != DBNull.Value
                    ? Convert.ToInt64(fila["OrdenCodigo"]) : 0L;
                fila[prefijo + "Posicion"] = i;
            }
            ordenados.DefaultView.Sort = prefijo + "Fecha DESC, " + prefijo + "Solicitud DESC, "
                + prefijo + "Orden DESC, " + prefijo + "Posicion ASC";
            DataTable resultado = ordenados.DefaultView.ToTable();
            resultado.Columns.Remove(prefijo + "Fecha");
            resultado.Columns.Remove(prefijo + "Solicitud");
            resultado.Columns.Remove(prefijo + "Orden");
            resultado.Columns.Remove(prefijo + "Posicion");
            return resultado;
        }

    }
}
