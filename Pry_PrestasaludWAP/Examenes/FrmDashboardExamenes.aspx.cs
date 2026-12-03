using System;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Pry_PrestasaludWAP.Examenes
{
    public partial class FrmDashboardExamenes : Page
    {
        private long totalAgenda, totalAceptados, totalRechazados;
        private static readonly CultureInfo Espanol = CultureInfo.GetCultureInfo("es-EC");
        protected override void OnInit(EventArgs e) { ViewStateUserKey = Session.SessionID; base.OnInit(e); }
        private int Actor { get { int valor; if (!int.TryParse(Convert.ToString(Session["usuCodigo"]), out valor) || valor <= 0) throw new InvalidOperationException("La sesión expiró."); return valor; } }
        private static int Codigo(DropDownList combo) { int valor; if (!int.TryParse(combo.SelectedValue, out valor) || valor < 0) throw new InvalidOperationException("Filtro no válido."); return valor; }
        private DataSet Consultar(string accion, int anio = 0, int mes = 0)
        { return new Conexion(2, "").FunDashboardExamenes(Actor, accion, anio, mes, Codigo(DdlCampania), Codigo(DdlCanal)); }
        private static DataTable Tabla(DataSet datos)
        { if (datos == null || datos.Tables.Count == 0) throw new InvalidOperationException("La consulta no devolvió información."); return datos.Tables[0]; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["usuCodigo"] == null) { Response.Redirect("~/Reload.html", false); Context.ApplicationInstance.CompleteRequest(); PnlDashboard.Visible = false; return; }
            try
            {
                new Conexion(2, "").ValidarPermisoDashboardExamenes(Actor);
                if (!IsPostBack)
                {
                    for (int mes = 1; mes <= 12; mes++) DdlMes.Items.Add(new ListItem(Espanol.DateTimeFormat.GetMonthName(mes), mes.ToString(CultureInfo.InvariantCulture)));
                    DdlMes.SelectedValue = DateTime.Today.Month.ToString(CultureInfo.InvariantCulture); TxtAnio.Text = DateTime.Today.Year.ToString(CultureInfo.InvariantCulture);
                    DdlCampania.Items.Add(new ListItem("Todas", "0")); DdlCanal.Items.Add(new ListItem("Todos", "0"));
                    Enlazar(DdlCampania, Tabla(Consultar("CAMPANIAS")), "Seleccione campaña");
                    if (DdlCampania.Items.Count != 2) throw new InvalidOperationException("No se obtuvo la campaña SEGUROS UNIDOS.");
                    DdlCampania.Items.RemoveAt(0); DdlCampania.SelectedIndex = 0; DdlCampania.Enabled = false;
                    CargarCanales(); CargarDashboard();
                }
            }
            catch (Exception ex) { MostrarError(ex); PnlDashboard.Visible = false; }
        }
        private static void Enlazar(DropDownList combo, DataTable datos, string titulo)
        { combo.Items.Clear(); combo.DataSource = datos; combo.DataValueField = "Codigo"; combo.DataTextField = "Descripcion"; combo.DataBind(); combo.Items.Insert(0, new ListItem(titulo, "0")); }
        private void CargarCanales() { DdlCanal.Items.Clear(); DdlCanal.Items.Add(new ListItem("Todos", "0")); Enlazar(DdlCanal, Tabla(Consultar("PRODUCTOS")), "Todos"); }
        protected void DdlCampania_Changed(object sender, EventArgs e)
        { try { new Conexion(2, "").ValidarPermisoDashboardExamenes(Actor); CargarCanales(); CargarDashboard(); } catch (Exception ex) { MostrarError(ex); } }
        protected void BtnConsultar_Click(object sender, EventArgs e)
        { try { CargarDashboard(); } catch (Exception ex) { MostrarError(ex); } }
        protected void ChkMostrarMeses_Changed(object sender, EventArgs e)
        { try { CargarDashboard(); } catch (Exception ex) { MostrarError(ex); } }
        private void MostrarError(Exception ex)
        {
            PnlResultados.Visible = false;
            LblError.Text = "No se pudo consultar el dashboard. Verifique los filtros, el permiso del menú y la instalación del procedimiento.";
            System.Diagnostics.Trace.TraceWarning("DashboardExamenes: {0}", ex.GetType().Name);
        }
        private void CargarDashboard()
        {
            int anio, mes; if (!int.TryParse(TxtAnio.Text, out anio) || anio < 1753 || anio > 9998 || !int.TryParse(DdlMes.SelectedValue, out mes) || mes < 1 || mes > 12)
                throw new InvalidOperationException("Seleccione un mes y año válidos.");
            DataSet anual = Consultar("ANUAL", anio, mes);
            if (anual == null || anual.Tables.Count < 2 || anual.Tables[0].Rows.Count != 1 || anual.Tables[1].Rows.Count != 12)
                throw new InvalidOperationException("Actualice el procedimiento del dashboard para la vista anual.");
            DataRow filaMes = null;
            foreach (DataRow fila in anual.Tables[1].Rows) if (Convert.ToDateTime(fila["Dia"]).Month == mes) { filaMes = fila; break; }
            if (filaMes == null) throw new InvalidOperationException("No se obtuvo el mes seleccionado.");
            DataRow resumen = anual.Tables[0].NewRow();
            foreach (string campo in new[] { "SolicitudesAgendadas", "PacientesAceptados", "PacientesRechazados" }) resumen[campo] = filaMes[campo];
            resumen["FechaConsulta"] = anual.Tables[0].Rows[0]["FechaConsulta"];
            MostrarDatos(resumen, anual.Tables[1], anio, mes, anual.Tables[0].Rows[0]);
        }
        private void MostrarDatos(DataRow resumen, DataTable diario, int anio, int mes, DataRow resumenAnual)
        {
            long mesAgenda = Convert.ToInt64(resumen["SolicitudesAgendadas"]), mesAceptados = Convert.ToInt64(resumen["PacientesAceptados"]), mesRechazados = Convert.ToInt64(resumen["PacientesRechazados"]);
            totalAgenda = Convert.ToInt64(resumenAnual["SolicitudesAgendadas"]); totalAceptados = Convert.ToInt64(resumenAnual["PacientesAceptados"]); totalRechazados = Convert.ToInt64(resumenAnual["PacientesRechazados"]);
            long agenda = 0, aceptados = 0, rechazados = 0;
            foreach (DataRow dia in diario.Rows) { agenda += Convert.ToInt64(dia["SolicitudesAgendadas"]); aceptados += Convert.ToInt64(dia["PacientesAceptados"]); rechazados += Convert.ToInt64(dia["PacientesRechazados"]); }
            if (agenda != totalAgenda || aceptados != totalAceptados || rechazados != totalRechazados) throw new InvalidOperationException("No coinciden el resumen y los días.");
            LblAgendadas.Text = mesAgenda.ToString("N0", Espanol); LblAceptados.Text = mesAceptados.ToString("N0", Espanol); LblRechazados.Text = mesRechazados.ToString("N0", Espanol); LblDefinitivas.Text = (mesAceptados + mesRechazados).ToString("N0", Espanol);
            LblPeriodo.Text = HttpUtility.HtmlEncode(new DateTime(anio, mes, 1).ToString("MMMM yyyy", Espanol) + " · Campaña: " + DdlCampania.SelectedItem.Text + " · Canal: " + DdlCanal.SelectedItem.Text + " · Corte: " + Convert.ToDateTime(resumen["FechaConsulta"]).ToString("dd/MM/yyyy HH:mm:ss", Espanol));
            LitLecturaMes.Text = LecturaMes(mesAgenda, mesAceptados, mesRechazados, anio, mes);
            LblAnioDetalle.Text = anio.ToString(CultureInfo.InvariantCulture);
            if (!diario.Columns.Contains("MesNombre")) diario.Columns.Add("MesNombre", typeof(string));
            foreach (DataRow fila in diario.Rows) fila["MesNombre"] = Convert.ToDateTime(fila["Dia"]).ToString("MMMM", Espanol);
            LitGraficoMensual.Text = GraficoMensualColumnas(diario, mes, ChkMostrarMeses.Checked);
            LblError.Text = ""; PnlResultados.Visible = true;
        }
        private static string Numero(double valor) { return valor.ToString("0.##", CultureInfo.InvariantCulture); }
        internal static string GraficoMensualColumnas(DataTable datos, int mesSeleccionado, bool mostrarTodos = true)
        {
            string[] campos = { "SolicitudesAgendadas", "PacientesAceptados", "PacientesRechazados" };
            string[] titulos = { "Solicitudes agendadas", "Pacientes aceptados", "Pacientes rechazados" };
            string[] colores = { "#4f91e9", "#2aaa7a", "#e67477" };
            long[] totales = new long[3]; long maximo = 1; var visibles = new System.Collections.Generic.List<DataRow>();
            foreach (DataRow fila in datos.Rows)
            {
                bool actividad = false;
                for (int i = 0; i < 3; i++) { long valor = Convert.ToInt64(fila[campos[i]]); if (valor < 0) throw new InvalidOperationException("Cantidad no válida."); totales[i] += valor; maximo = Math.Max(maximo, valor); if (valor > 0) actividad = true; }
                if (mostrarTodos || actividad) visibles.Add(fila);
            }
            var html = new System.Text.StringBuilder("<div class='columnas-mes'><div class='columnas-leyenda'>");
            for (int i = 0; i < 3; i++) html.Append("<span><i class='gh-punto' style='background:").Append(colores[i]).Append("'></i>").Append(titulos[i]).Append("</span>");
            html.Append("</div>");
            if (visibles.Count == 0) html.Append("<div class='gh-vacio'>No hay meses con movimiento para los filtros seleccionados. Activa «Mostrar los 12 meses» para ver el año completo.</div>");
            else
            {
                const double izquierda = 46, derecha = 970, baseY = 302, altura = 220;
                double paso = Math.Max(1, Math.Ceiling(maximo / 4d)), escala = paso * 4, grupo = (derecha - izquierda) / visibles.Count, barra = Math.Min(17, grupo / 5), separacion = 3;
                html.Append("<div class='columnas-marco'><svg class='columnas-svg' viewBox='0 0 1000 352' role='img' aria-label='Comparativo de solicitudes y auditorías por mes'><title>Comparativo mensual: solicitudes agendadas, pacientes aceptados y pacientes rechazados. Apelables excluidos.</title>");
                for (int n = 0; n <= 4; n++)
                {
                    double y = baseY - n * altura / 4;
                    html.Append("<line x1='46' x2='970' y1='").Append(Numero(y)).Append("' y2='").Append(Numero(y)).Append("' stroke='#e8eef5'/><text x='37' y='").Append(Numero(y + 4)).Append("' text-anchor='end' font-size='11' fill='#8494a8'>").Append(Numero(n * paso)).Append("</text>");
                }
                int indice = 0;
                foreach (DataRow fila in visibles)
                {
                    DateTime fecha = Convert.ToDateTime(fila["Dia"]); double centro = izquierda + (indice + 0.5) * grupo, inicio = centro - (3 * barra + 2 * separacion) / 2;
                    if (fecha.Month == mesSeleccionado) html.Append("<rect x='").Append(Numero(izquierda + indice * grupo + 2)).Append("' y='25' width='").Append(Numero(grupo - 4)).Append("' height='315' fill='#edf5ff' rx='5'/>");
                    string mes = HttpUtility.HtmlEncode(fecha.ToString("MMM", Espanol));
                    for (int i = 0; i < 3; i++)
                    {
                        long valor = Convert.ToInt64(fila[campos[i]]); double alto = valor / escala * altura, x = inicio + i * (barra + separacion), y = baseY - alto;
                        string etiqueta = HttpUtility.HtmlEncode(fecha.ToString("MMMM", Espanol) + " · " + titulos[i] + ": " + valor.ToString("N0", Espanol));
                        html.Append("<rect class='columna-dato' x='").Append(Numero(x)).Append("' y='").Append(Numero(y)).Append("' width='").Append(Numero(barra)).Append("' height='").Append(Numero(alto)).Append("' rx='2' fill='").Append(colores[i]).Append("'><title>").Append(etiqueta).Append("</title></rect>");
                        if (valor > 0) html.Append("<text class='valor-columna' x='").Append(Numero(x + barra / 2)).Append("' y='").Append(Numero(y - 7)).Append("' transform='rotate(-50 ").Append(Numero(x + barra / 2)).Append(" ").Append(Numero(y - 7)).Append(")' text-anchor='start' font-size='10' font-weight='600' fill='#36526d'>").Append(valor.ToString("N0", Espanol)).Append("</text>");
                    }
                    html.Append("<text x='").Append(Numero(centro)).Append("' y='326' text-anchor='middle' font-size='12' fill='#526d88'>").Append(mes).Append("</text>"); indice++;
                }
                html.Append("</svg></div><div class='columnas-nota'>La escala se ajusta a la cantidad máxima del año. Los meses sin actividad se muestran sin columnas coloreadas.</div>");
            }
            html.Append("<div class='columnas-total'><b>Total del año</b>");
            for (int i = 0; i < 3; i++) html.Append("<span>").Append(titulos[i]).Append(": <b>").Append(totales[i].ToString("N0", Espanol)).Append("</b></span>");
            html.Append("<span>Auditorías definitivas: <b>").Append((totales[1] + totales[2]).ToString("N0", Espanol)).Append("</b></span></div></div>");
            return html.ToString();
        }
        internal static string LecturaMes(long solicitudes, long aceptados, long rechazados, int anio, int mes)
        {
            if (solicitudes < 0 || aceptados < 0 || rechazados < 0) throw new InvalidOperationException("Cantidad no válida.");
            string periodo = new DateTime(anio, mes, 1).ToString("MMMM yyyy", Espanol);
            long definitivas = aceptados + rechazados;
            string titulo, texto;
            if (solicitudes == 0 && definitivas == 0)
            {
                titulo = "Sin movimiento en " + periodo;
                texto = "No se encontraron solicitudes agendadas ni decisiones definitivas para los filtros seleccionados. Puedes elegir otro mes o canal.";
            }
            else if (definitivas == 0)
            {
                titulo = "Sin decisiones definitivas en " + periodo;
                texto = "Hay " + solicitudes.ToString("N0", Espanol) + (solicitudes == 1 ? " solicitud agendada." : " solicitudes agendadas.") + " Las auditorías pendientes o rechazadas apelables no se suman como aceptadas ni rechazadas.";
            }
            else
            {
                titulo = "Resultados definitivos de " + periodo;
                texto = "Se cuentan " + aceptados.ToString("N0", Espanol) + " pacientes aceptados y " + rechazados.ToString("N0", Espanol) + " rechazados: " + definitivas.ToString("N0", Espanol) + " decisiones definitivas. El detalle inferior permite comparar los meses del año. Los apelables se excluyen de estos resultados.";
            }
            return "<section class='lectura-mes' aria-live='polite'><strong>" + HttpUtility.HtmlEncode(titulo) + "</strong><p>" + HttpUtility.HtmlEncode(texto) + "</p></section>";
        }
    }
}
