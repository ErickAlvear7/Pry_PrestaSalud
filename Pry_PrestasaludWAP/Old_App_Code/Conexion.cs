using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
/// <summary>
/// Summary description for Conexion
/// </summary>
public class Conexion
{
    #region Variables
    public SqlConnection Sqlcn;
    public MySqlConnection MySqlcn;
    DataSet ds = new DataSet();
    SegPrincipal objfun = new SegPrincipal();
    DataSet dsDataMenu = new DataSet();
    DataSet dsData = new DataSet();
    String strSelectCommandText = "", mensaje = "", strResul = "";
    DataSet dt = new DataSet();
    int codigoCita = 0, codigo = 0;
    #endregion

    #region Procedimientos y Funciones
    private void ConectarMySqlBDD(String strConexion)
    {
        try
        {
            MySqlcn = new MySqlConnection(strConexion);
            //MySqlcn.Open();
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
            //Agregar un metodo para crear logs de auditoria 
        }
    }

    private void ConectarSqlBDD()
    {
        try
        {
            String conn = ConfigurationManager.ConnectionStrings["ConnecSQL"].ToString();
            Sqlcn = new SqlConnection(new Funciones().funDesencripta(conn));
        }
        catch (Exception ex)
        {
            new Funciones().funCrearLogAuditoria(1, "Conexion-ConectarSqlBDD", ex.ToString(), 0);
            //Console.WriteLine(ex.Message);
        }
    }

    public Conexion(int intTipoConex, String strCadenaConexion)
    {
        switch (intTipoConex)
        {
            case 1:
                ConectarMySqlBDD(strCadenaConexion);
                break;
            case 2:
                ConectarSqlBDD();
                break;
        }
    }
    public String FunBorrarTemporal()
    {        
        try
        {
            String SQL = "Delete from gtx_locks";
            using (SqlCommand command = new SqlCommand(SQL, Sqlcn))
            {
                Sqlcn.Open();
                command.ExecuteNonQuery();
            }
            strResul = "OK";
        }
        catch (Exception ex)
        {

            strResul = ex.Message;
        }
        return strResul;
    }

    
    public DataSet SIWebseg(int intUserID)
    {
        try
        {
            using (SqlCommand command = new SqlCommand("spCarMenXUsr", Sqlcn))
            {
                Sqlcn.Open();
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@usuCodigo", intUserID);
                SqlDataAdapter sqlda = new SqlDataAdapter(command);
                sqlda.Fill(dsDataMenu);
            }
            Sqlcn.Close();
            return dsDataMenu;
        }
        catch (Exception ex)
        {
            return dsDataMenu = null;
        }
    }

    public DataSet CargarMedicoAdmin(int _tipo)
    {
        try
        {
            using (SqlCommand command = new SqlCommand("sp_CargarMedicoAdmin", Sqlcn))
            {
                Sqlcn.Open();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1900;
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@tipo", _tipo);
                SqlDataAdapter sqlda = new SqlDataAdapter(command);
                sqlda.Fill(dsDataMenu);
            }
            Sqlcn.Close();
            return dsDataMenu;
        }
        catch (Exception ex)
        {
            return dsDataMenu = null;
        }
    }

    public DataSet funConsultarSqls(String strSP, object[] objparam)
    {
        try
        {
            strSelectCommandText = "exec " + strSP.ToString() + " ";
            for (int i = 0; i < objparam.GetLength(0); i++)
            {
                if (objparam[i].GetType().ToString() == "System.String")
                {
                    if (i == 0)
                    {
                        strSelectCommandText = strSelectCommandText + "'" + objparam[i].ToString() + "'";
                    }
                    else
                    {
                        strSelectCommandText = strSelectCommandText + ",'" + objparam[i].ToString() + "'";
                    }
                }
                else if (objparam[i].GetType().ToString() == "System.DateTime")
                {
                    if (i == 0)
                    {
                        strSelectCommandText = strSelectCommandText + "'" + objparam[i].ToString() + "'";
                    }
                    else
                    {
                        strSelectCommandText = strSelectCommandText + ",'" + objparam[i].ToString() + "'";
                    }
                }
                else if (i == 0)
                {
                    strSelectCommandText = strSelectCommandText + objparam[i].ToString();
                }
                else
                {
                    strSelectCommandText = strSelectCommandText + "," + objparam[i].ToString();
                }
            }
            new SqlDataAdapter(strSelectCommandText, Sqlcn).Fill(dsData);            
            Sqlcn.Close();
            return dsData;
        }
            catch(Exception ex)
        {
            return dsData = null;
        }
    }

    public DataSet FunInsertDatatableSQL(object[] objparam, DataTable dt)
    {        
        try
        {            
            using (SqlCommand cmd = new SqlCommand("sp_NuevoHorario"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_horacod", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_nombre", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_descripcion", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_intervalo", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_horadesde", TimeSpan.ParseExact(objparam[4].ToString(), @"hh\:mm", CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@in_horahasta", TimeSpan.ParseExact(objparam[5].ToString(), @"hh\:mm", CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@in_estado", objparam[6]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[7]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[8]);
                cmd.Parameters.AddWithValue("@EmptyHorario", dt);
                Sqlcn.Open();
                //cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    public DataSet FuConsultarSOLOFacturasNew(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_ReporteFacturacionMedico"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.CommandTimeout = 190;
                cmd.Parameters.AddWithValue("@in_horacod", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_nombre", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_descripcion", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_intervalo", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_horadesde", TimeSpan.ParseExact(objparam[4].ToString(), @"hh\:mm", CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@in_horahasta", TimeSpan.ParseExact(objparam[5].ToString(), @"hh\:mm", CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@in_estado", objparam[6]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[7]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[8]);
                cmd.Parameters.AddWithValue("@EmptyHorario", dt);
                Sqlcn.Open();
                //cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }
    //public DataSet FunConsultarSQLNOVA(object[] objparam)
    //{

    //    try
    //    {
    //        using (SqlCommand cmd = new SqlCommand("sp_ReportesExpertDoctorNova", Sqlcn))
    //        {
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.CommandTimeout = 500;

    //            cmd.Parameters.Add("@in_tipo", SqlDbType.Int).Value = Convert.ToInt32(objparam[0]);
    //            cmd.Parameters.Add("@in_fechadesde", SqlDbType.VarChar, 10).Value = objparam[1].ToString();
    //            cmd.Parameters.Add("@in_fechahasta", SqlDbType.VarChar, 10).Value = objparam[2].ToString();
    //            cmd.Parameters.Add("@in_codigocamp", SqlDbType.VarChar, 50).Value = objparam[3].ToString();

    //            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
    //            {
    //                ds.Clear();
    //                da.SelectCommand.CommandTimeout = 500; // por si acaso
    //                Sqlcn.Open();
    //                da.Fill(ds);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ds = null;
    //    }
    //    finally
    //    {
    //        if (Sqlcn.State != ConnectionState.Closed)
    //            Sqlcn.Close();
    //    }

    //    return ds;
    //}
    public DataSet FunConsultarSQLNOVA(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_ReportesExpertDoctorNova", Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 500;

                cmd.Parameters.Add("@in_tipo", SqlDbType.Int).Value = Convert.ToInt32(objparam[0]);
                cmd.Parameters.Add("@in_fechadesde", SqlDbType.VarChar, 10).Value = objparam[1].ToString();
                cmd.Parameters.Add("@in_fechahasta", SqlDbType.VarChar, 10).Value = objparam[2].ToString();

                // CORRECTO: en tu SP es INT
                cmd.Parameters.Add("@in_codigocamp", SqlDbType.Int).Value = Convert.ToInt32(objparam[3]);

                // NUEVO: tipo de fecha ("R" o "C")
                cmd.Parameters.Add("@in_tipofecha", SqlDbType.Char, 1).Value = objparam[4].ToString();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    ds.Clear();
                    da.SelectCommand.CommandTimeout = 500;

                    // Recomendado: no abrir manualmente, el adapter lo maneja
                    da.Fill(ds);
                }
            }
        }
        catch (Exception)
        {
            ds = null;
        }
        finally
        {
            if (Sqlcn.State != ConnectionState.Closed)
                Sqlcn.Close();
        }

        return ds;
    }

    //NEW NOVA NPM
    public DataSet FunConsultarSQLNOVANPM(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_ReportesExpertDoctorNpm"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.CommandTimeout = 500;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_fechadesde", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_fechahasta", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_codigocamp", objparam[3].ToString());
                Sqlcn.Open();
                //cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }


    //public DataSet FunReportesDoctorV1(object[] objparam)
    //{
    //    try
    //    {
    //        using (SqlCommand cmd = new SqlCommand("sp_ReportesExpertDoctor"))
    //        {
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Connection = Sqlcn;
    //            cmd.CommandTimeout = 500; //este es el timeout
    //            cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
    //            cmd.Parameters.AddWithValue("@in_fechadesde", objparam[1].ToString());
    //            cmd.Parameters.AddWithValue("@in_fechahasta", objparam[2].ToString());
    //            cmd.Parameters.AddWithValue("@in_codigocamp", objparam[3]);
    //            cmd.Parameters.AddWithValue("@in_tipocliente", objparam[4].ToString());
    //            Sqlcn.Open();
    //            //cmd.ExecuteNonQuery();
    //            SqlDataAdapter da = new SqlDataAdapter(cmd);
    //            da.Fill(ds);
    //            return ds;
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        return ds = null;
    //    }
    //}
    // Reemplazar SOLO FunReportesDoctorV1 dentro de Conexion.
    public DataSet FunReportesDoctorV1(object[] objparam)
    {
        bool abrioConexion = false;
        try
        {
            if (objparam == null || objparam.Length < 5)
                throw new ArgumentException("Faltan parámetros para consultar el reporte.");

            using (SqlCommand cmd = new SqlCommand("dbo.sp_ReportesExpertDoctor", Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 500;
                cmd.Parameters.Add("@in_tipo", SqlDbType.Int).Value = Convert.ToInt32(objparam[0]);
                cmd.Parameters.Add("@in_fechadesde", SqlDbType.VarChar, 10).Value = Convert.ToString(objparam[1]);
                cmd.Parameters.Add("@in_fechahasta", SqlDbType.VarChar, 10).Value = Convert.ToString(objparam[2]);
                cmd.Parameters.Add("@in_codigocamp", SqlDbType.Int).Value = Convert.ToInt32(objparam[3]);
                cmd.Parameters.Add("@in_tipocliente", SqlDbType.VarChar, 2).Value = Convert.ToString(objparam[4]);

                if (Sqlcn.State == ConnectionState.Closed)
                {
                    Sqlcn.Open();
                    abrioConexion = true;
                }

                DataSet resultado = new DataSet();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                    adaptador.Fill(resultado);
                return resultado;
            }
        }
        catch (SqlException ex)
        {
            System.Diagnostics.Trace.TraceError("FunReportesDoctorV1: {0}", ex.ToString());
            throw new InvalidOperationException(
                "Error SQL " + ex.Number + " al consultar el reporte: " + ex.Message, ex);
        }
        finally
        {
            if (abrioConexion && Sqlcn.State != ConnectionState.Closed)
                Sqlcn.Close();
        }
    }

    //nuevo metodo agregado para reporte odonto
    // AÑADIR dentro de la clase Conexion. No reemplazar funConsultarSqls.
    public DataSet FunReporteExpertOdonto(object[] parametros)
    {
        bool abrioConexion = false;
        try
        {
            if (parametros == null || parametros.Length != 6)
                throw new ArgumentException("El reporte odontológico requiere seis parámetros.");

            using (SqlCommand cmd = new SqlCommand("dbo.sp_ReportesExpertOdonto", Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                // Conserva el timeout predeterminado de SqlDataAdapter/funConsultarSqls.
                cmd.CommandTimeout = 500;
                cmd.Parameters.Add("@in_tipo", SqlDbType.Int).Value = Convert.ToInt32(parametros[0]);
                cmd.Parameters.Add("@in_codigocam", SqlDbType.Int).Value = Convert.ToInt32(parametros[1]);
                cmd.Parameters.Add("@in_tipoagenda", SqlDbType.VarChar, 2).Value = Convert.ToString(parametros[2]);
                cmd.Parameters.Add("@in_tipocliente", SqlDbType.VarChar, 2).Value = Convert.ToString(parametros[3]);
                cmd.Parameters.Add("@in_fechadesde", SqlDbType.VarChar, 10).Value = Convert.ToString(parametros[4]);
                cmd.Parameters.Add("@in_fechahasta", SqlDbType.VarChar, 10).Value = Convert.ToString(parametros[5]);

                if (Sqlcn.State == ConnectionState.Closed)
                {
                    Sqlcn.Open();
                    abrioConexion = true;
                }
                DataSet resultado = new DataSet();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                    adaptador.Fill(resultado);
                return resultado;
            }
        }
        catch (SqlException ex)
        {
            System.Diagnostics.Trace.TraceError("sp_ReportesExpertOdonto: {0}", ex.ToString());
            throw new InvalidOperationException(
                "Error SQL " + ex.Number + " en el reporte odontológico: " + ex.Message, ex);
        }
        finally
        {
            if (abrioConexion && Sqlcn.State != ConnectionState.Closed)
                Sqlcn.Close();
        }
    }


    public DataSet FunInsertarTurnos(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoTurno"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_turncodigo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_turnnombre", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_turndescripcion", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_turnestado", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[4]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[5]);
                cmd.Parameters.AddWithValue("@EmptyTurno", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        } 
    }

    public DataSet FunInsertarPrestadoraEspeci(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevaEspeciPrestadora"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_prescodigo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[1]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[2]);
                //cmd.Parameters.AddWithValue("@in_tipo", objparam[3]);
                cmd.Parameters.AddWithValue("@EmptyEspeciPres", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    public DataSet FunInsertarTurnoMedico(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoTurnoMedico"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_medicod", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_prescodigo", int.Parse(objparam[1].ToString()));
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[2]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[3]);
                cmd.Parameters.AddWithValue("@EmptyTurnoMed", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch
        {
            return ds = null;
        }
    }

    public DataSet FunInsertarTitulares(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoTitular"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_codigopersona", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigotitular", int.Parse(objparam[1].ToString()));
                cmd.Parameters.AddWithValue("@in_codigoproducto", int.Parse(objparam[2].ToString()));
                cmd.Parameters.AddWithValue("@in_tipoidentificacion", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_numerodocumento", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_primernombre", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_segundonombre", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_primerapellido", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_segundopellido", objparam[8].ToString());
                cmd.Parameters.AddWithValue("@in_genero", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_estadocivil", objparam[10].ToString());
                cmd.Parameters.AddWithValue("@in_fechanacimiento", objparam[11].ToString());
                cmd.Parameters.AddWithValue("@in_ciudcod", int.Parse(objparam[12].ToString()));
                cmd.Parameters.AddWithValue("@in_direccion", objparam[13].ToString());
                cmd.Parameters.AddWithValue("@in_telefonocasa", objparam[14].ToString());
                cmd.Parameters.AddWithValue("@in_telefonooficina", objparam[15].ToString());
                cmd.Parameters.AddWithValue("@in_celular", objparam[16].ToString());
                cmd.Parameters.AddWithValue("@in_email", objparam[17].ToString());
                cmd.Parameters.AddWithValue("@in_estado", objparam[18]);
                cmd.Parameters.AddWithValue("@in_fechainicobertura", objparam[19]);
                cmd.Parameters.AddWithValue("@in_fechafincobertura", objparam[20]);
                cmd.Parameters.AddWithValue("@in_usucodigo", int.Parse(objparam[21].ToString()));
                cmd.Parameters.AddWithValue("@in_terminal", objparam[22].ToString());
                cmd.Parameters.AddWithValue("@EmptyBeneficiario", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }
    public DataSet FunNewTitular(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NewTitularHU"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_tipodocumento", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_numerodocumento", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_nombres", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_primernom", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_segundonom", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_primerape", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_segundoape", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_email", objparam[8].ToString());
                cmd.Parameters.AddWithValue("@in_fonocasa", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_fonooficina", objparam[10].ToString());
                cmd.Parameters.AddWithValue("@in_celular", objparam[11].ToString());
                cmd.Parameters.AddWithValue("@in_fechanacimiento", objparam[12].ToString());
                cmd.Parameters.AddWithValue("@in_estado", objparam[13].ToString());
                cmd.Parameters.AddWithValue("@in_genero", objparam[14].ToString());
                cmd.Parameters.AddWithValue("@in_contrato", int.Parse(objparam[15].ToString()));
                cmd.Parameters.AddWithValue("@in_fechavigenciaini", objparam[16]);
                cmd.Parameters.AddWithValue("@in_fechavigenciafin", objparam[17]);
                cmd.Parameters.AddWithValue("@in_tipoplan", objparam[18].ToString());
                cmd.Parameters.AddWithValue("@in_codigoproducto", int.Parse(objparam[19].ToString()));
                cmd.Parameters.AddWithValue("@in_codigotitular", int.Parse(objparam[20].ToString()));
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[21].ToString());
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[22].ToString());
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[23].ToString());
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[24].ToString());
                cmd.Parameters.AddWithValue("@in_auxv5", objparam[25].ToString());
                cmd.Parameters.AddWithValue("@in_auxi1", int.Parse(objparam[26].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi2", int.Parse(objparam[27].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi3", int.Parse(objparam[28].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi4", int.Parse(objparam[29].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi5", int.Parse(objparam[30].ToString()));
                cmd.Parameters.AddWithValue("@in_usucodigo", int.Parse(objparam[31].ToString()));
                cmd.Parameters.AddWithValue("@in_terminal", objparam[32].ToString());

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            if (!File.Exists(@"F:\log_errores\error_trycatch.txt"))
            {
                StreamWriter _log = File.AppendText(@"F:\log_errores\error_trycatch.txt");
                _log.WriteLine("Error" + "|" + "Fecha_Registro");
                _log.Close();
            }

            StreamWriter _writer = File.AppendText(@"F:\log_errores\error_trycatch.txt");

            _writer.WriteLine(ex.Message + "|" + DateTime.Now);
            _writer.Close();
            return ds = null;
        }
    }

    public DataSet FunInsertarParametros(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoParametro"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_codparametro", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_parametro", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_descripcion", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_estadoparametro", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[4]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[5]);
                cmd.Parameters.AddWithValue("@EmptyParametro", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }
    public DataSet FunSelectDatos(String strSql, String strTipoConex)
    {
        
        try
        {
            switch (strTipoConex)
            {
                case "MYSQL":
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(strSql, MySqlcn))
                    {
                        adapter.Fill(dt);
                    }
                    MySqlcn.Close();
                    break;
                case "SQL":
                    using (SqlDataAdapter adapter = new SqlDataAdapter(strSql, Sqlcn))
                    {
                        adapter.Fill(dt);
                    }
                    Sqlcn.Close();
                    break;
            }
            return dt;
        }
        catch (Exception ex)
        {
            return dt = null;
        }
    }

    public DataSet FunInsertarClienteProducto(object[] objparam, DataTable dt)
    {
        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoClienteProducto"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_codigocamp", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_nombrecamp", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_descripcioncamp", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_logoc", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_logop", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_estadocamp", objparam[5]);
                cmd.Parameters.AddWithValue("@in_codigogrupo", int.Parse(objparam[6].ToString()));
                cmd.Parameters.AddWithValue("@in_asisanual", int.Parse(objparam[7].ToString()));
                cmd.Parameters.AddWithValue("@in_asismes", int.Parse(objparam[8].ToString()));
                cmd.Parameters.AddWithValue("@in_tipofecha", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[10].ToString());
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[11].ToString());
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[12].ToString());
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[13].ToString());
                cmd.Parameters.AddWithValue("@in_auxi1", int.Parse(objparam[14].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi2", int.Parse(objparam[15].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi3", int.Parse(objparam[16].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi4", int.Parse(objparam[17].ToString()));
                cmd.Parameters.AddWithValue("@in_usucodigo", int.Parse(objparam[18].ToString()));
                cmd.Parameters.AddWithValue("@in_terminal", objparam[19].ToString());
                cmd.Parameters.AddWithValue("@in_tipopres", objparam[20].ToString());
                cmd.Parameters.AddWithValue("@EmptyProducto", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch(Exception ex)
        {
            return ds = null;
        }
    }

    public DataSet FunInsertarMedicoEspePresta(object[] objparam, DataTable dt)
    {
        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoMedico"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 190;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_medicod", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_medinombre", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_mediapellido", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_medigenero", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_medidireccion", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_meditelefono1", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_meditelefono2", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_medicelular1", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_medicelular2", objparam[8].ToString());
                cmd.Parameters.AddWithValue("@in_mediemail1", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_mediemail2", objparam[10].ToString());
                cmd.Parameters.AddWithValue("@in_estado", objparam[11]);
                cmd.Parameters.AddWithValue("@in_enviar1", objparam[12]);
                cmd.Parameters.AddWithValue("@in_enviar2", objparam[13]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[14]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[15].ToString());
                cmd.Parameters.AddWithValue("@in_tipo", objparam[16].ToString());
                cmd.Parameters.AddWithValue("@EmptyMediEspePresta", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch(Exception ex)
        {
            new Funciones().funCrearLogAuditoria(1, "FrmNuevoMedico", ex.ToString(), 1);
            return ds = null;
        }
    }

    public DataSet FunInsertarTurnoOdonto(object[] objparam, DataTable dt)
    {
        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoTurnoOdonto"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_medicod", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_prescodigo", int.Parse(objparam[1].ToString()));
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[2]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[3]);
                cmd.Parameters.AddWithValue("@EmptyTurnoMed", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch
        {
            return ds = null;
        }
    }

    public DataSet FunInsertarProcePresta(object[] objparam, DataTable dt)
    {
       
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoProcePrestadora"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[1]);
                cmd.Parameters.AddWithValue("@EmptyProcePresta", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch
        {
            return ds = null;
        }
    }

    public string FunAgendaCitaMedica(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_AgendaMedica"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigoproducto", int.Parse(objparam[1].ToString()));  
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[2]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[3]);                
                cmd.Parameters.AddWithValue("@in_observacion", objparam[4]);
                cmd.Parameters.AddWithValue("@in_fuente", objparam[5]);
                cmd.Parameters.AddWithValue("@in_tipopago", objparam[6]);
                cmd.Parameters.AddWithValue("@EmptyCitaMedica", dt);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                mensaje = "";
            }
        }
        catch (Exception ex)
        {
            mensaje = ex.ToString();
        }
        return mensaje;
    }
    //public DataSet FunCodigoCita(object[] objparam, DataTable dt)
    //{
    //    try
    //    {
    //        using (SqlCommand cmd = new SqlCommand("sp_AgendaMedica"))
    //        {
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Connection = Sqlcn;
    //            cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
    //            cmd.Parameters.AddWithValue("@in_codigoproducto", int.Parse(objparam[1].ToString()));
    //            cmd.Parameters.AddWithValue("@in_usucodigo", objparam[2]);
    //            cmd.Parameters.AddWithValue("@in_terminal", objparam[3]);
    //            cmd.Parameters.AddWithValue("@in_observacion", objparam[4]);
    //            cmd.Parameters.AddWithValue("@in_fuente", objparam[5]);
    //            cmd.Parameters.AddWithValue("@in_tipopago", objparam[6]);
    //            cmd.Parameters.AddWithValue("@in_Copago", objparam[7]);
    //            cmd.Parameters.AddWithValue("@EmptyCitaMedica", dt);
    //            Sqlcn.Open();
    //            SqlDataAdapter da = new SqlDataAdapter(cmd);
    //            da.Fill(ds);
    //            mensaje = "";
    //            //int codCita = int.Parse(ds.Tables[0].Rows[0][0].ToString());
    //        }
    //        return ds;
    //    }

    //    catch (Exception ex)
    //    {
    //        return ds = null;
    //    }

    //}

    // Sustituir SOLO este método en la clase Conexion.
    // Requiere los using de System.Data y System.Data.SqlClient ya utilizados por la clase.
    public DataSet FunCodigoCita(object[] objparam, DataTable dt)
    {
        bool abrioConexion = false;
        try
        {
            if (dt == null || !dt.Columns.Contains("Observacion"))
                throw new ArgumentException("No se recibió la tabla de citas con su observación.");

            bool requiereTextoLargo = false;
            foreach (DataRow fila in dt.Rows)
            {
                if (Convert.ToString(fila["Observacion"]).Length > 250)
                { requiereTextoLargo = true; break; }
            }

            string procedimiento = requiereTextoLargo ? "dbo.sp_AgendaMedicaExamenes" : "dbo.sp_AgendaMedica";
            string tipoTabla = requiereTextoLargo ? "dbo.EmptyCitaMedicaExamenType" : "dbo.EmptyCitaMedicaType";
            using (SqlCommand cmd = new SqlCommand(procedimiento, Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigoproducto", int.Parse(objparam[1].ToString()));
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[2]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[3]);
                cmd.Parameters.AddWithValue("@in_observacion", objparam[4]);
                cmd.Parameters.AddWithValue("@in_fuente", objparam[5]);
                cmd.Parameters.AddWithValue("@in_tipopago", objparam[6]);
                cmd.Parameters.AddWithValue("@in_Copago", objparam[7]);
                SqlParameter tabla = cmd.Parameters.Add("@EmptyCitaMedica", SqlDbType.Structured);
                tabla.TypeName = tipoTabla;
                tabla.Value = dt;
                if (Sqlcn.State == ConnectionState.Closed)
                { Sqlcn.Open(); abrioConexion = true; }
                DataSet resultado = new DataSet();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                    adaptador.Fill(resultado);
                mensaje = "";
                return resultado;
            }
        }
        catch (Exception ex)
        {
            mensaje = ex.Message;
            throw new InvalidOperationException("No se pudo guardar la cita. Revise el detalle del error antes de reintentar.", ex);
        }
        finally
        {
            if (abrioConexion && Sqlcn.State != ConnectionState.Closed) Sqlcn.Close();
        }
    }

    public DataSet FunCodigoCitalINK(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_AgendaMedicaLink"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_preecod", objparam[1]);
                cmd.Parameters.AddWithValue("@in_medicod", objparam[2]);
                cmd.Parameters.AddWithValue("@in_especod", objparam[3]);
                cmd.Parameters.AddWithValue("@in_tipocliente", objparam[4]);
                cmd.Parameters.AddWithValue("@in_titucod", objparam[5]);
                cmd.Parameters.AddWithValue("@in_benecod", objparam[6]);
                cmd.Parameters.AddWithValue("@in_paren", objparam[7]);
                cmd.Parameters.AddWithValue("@in_fechacita", objparam[8]);
                cmd.Parameters.AddWithValue("@in_diacita", objparam[9]);
                cmd.Parameters.AddWithValue("@in_horacita", objparam[10]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[11]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[12]);
                cmd.Parameters.AddWithValue("@in_observacion", objparam[13]);
                cmd.Parameters.AddWithValue("@in_codigoproducto", objparam[14]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                mensaje = "";
            }
            return ds;
        }

        catch (Exception ex)
        {
            return ds = null;
        }

    }

    public DataSet FunCodigoCitaMedilink(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_AgendaMedicaMedilink"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_preecod", objparam[1]);
                cmd.Parameters.AddWithValue("@in_especod", objparam[2]);
                cmd.Parameters.AddWithValue("@in_medicod", objparam[3]);
                cmd.Parameters.AddWithValue("@in_tipocliente", objparam[4]);
                cmd.Parameters.AddWithValue("@in_titucod", objparam[5]);
                cmd.Parameters.AddWithValue("@in_benecod", objparam[6]);
                cmd.Parameters.AddWithValue("@in_paren", objparam[7]);
                cmd.Parameters.AddWithValue("@in_fechacita", objparam[8]);
                cmd.Parameters.AddWithValue("@in_diacita", objparam[9]);
                cmd.Parameters.AddWithValue("@in_horacita", objparam[10]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[11]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[12]);
                cmd.Parameters.AddWithValue("@in_observacion", objparam[13]);
                cmd.Parameters.AddWithValue("@in_codigoproducto", objparam[14]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                mensaje = "";
            }
            return ds;
        }

        catch (Exception ex)
        {
            return ds = null;
        }

    }
    public string FunAgendaCitaOdonto(object[] objparam, DataTable dt)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_AgendaOdonto"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigoproducto", int.Parse(objparam[1].ToString()));  
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[2]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[3]);
                cmd.Parameters.AddWithValue("@in_observacion", objparam[4]);
                cmd.Parameters.AddWithValue("@EmptyCitaMedica", dt);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                mensaje = "";
            }
        }
        catch (Exception ex)
        {
            mensaje = ex.ToString();
        }
        return mensaje;
    }

    public int FunGetCodigoCita(object[] objparam)
    {
        
        try
        {            
            using (SqlCommand cmd = new SqlCommand("sp_CargarAgendarHoras"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_preecod", int.Parse(objparam[1].ToString()));
                cmd.Parameters.AddWithValue("@in_medicod", int.Parse(objparam[2].ToString()));
                cmd.Parameters.AddWithValue("@in_especod", int.Parse(objparam[3].ToString()));
                cmd.Parameters.AddWithValue("@in_fechacita", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_diacita", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_horacita", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_detallecita", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_hodecodigo", int.Parse(objparam[8].ToString()));
                cmd.Parameters.AddWithValue("@in_tipocita", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_titucita", int.Parse(objparam[10].ToString()));
                cmd.Parameters.AddWithValue("@in_benecita", int.Parse(objparam[11].ToString()));
                cmd.Parameters.AddWithValue("@in_parencodigo", objparam[12].ToString());
                cmd.Parameters.AddWithValue("@in_longitud", objparam[13].ToString());
                cmd.Parameters.AddWithValue("@in_latitud", objparam[14].ToString());
                cmd.Parameters.AddWithValue("@in_usucodigo", int.Parse(objparam[15].ToString()));
                cmd.Parameters.AddWithValue("@in_terminal", objparam[16].ToString());
                cmd.Parameters.AddWithValue("@in_observacion", objparam[16].ToString());
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                codigoCita = int.Parse(ds.Tables[0].Rows[0][0].ToString());
            }
        }
        catch 
        {
            codigoCita = 0;
        }
        return codigoCita; 
    }

    public DataSet FunGetDatosTituBene(object[] objparam)
    {       
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_CargarTitularEdit"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigoTitular", int.Parse(objparam[1].ToString()));
                cmd.Parameters.AddWithValue("@in_codigoPersona", int.Parse(objparam[2].ToString()));
                cmd.Parameters.AddWithValue("@in_codigoProducto", int.Parse(objparam[3].ToString()));
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch
        {
            return ds = null;
        }
    }

    public DataSet FunInsertarProductoProcedimiento(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoProceProducto"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_usucodigo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_terminal", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_codigoproducto", int.Parse(objparam[2].ToString()));
                cmd.Parameters.AddWithValue("@in_asisanual", int.Parse(objparam[3].ToString()));
                cmd.Parameters.AddWithValue("@in_asismes", int.Parse(objparam[4].ToString()));
                cmd.Parameters.AddWithValue("@in_tipo", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_tipofecha", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[8].ToString());
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[10].ToString());
                cmd.Parameters.AddWithValue("@in_auxi1", int.Parse(objparam[11].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi2", int.Parse(objparam[12].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi3", int.Parse(objparam[13].ToString()));
                cmd.Parameters.AddWithValue("@in_auxi4", int.Parse(objparam[14].ToString()));
                cmd.Parameters.AddWithValue("@EmptyProceProducto", dt);

                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch
        {
            return ds = null;
        }
    }

    public DataSet FunInsertarPresupuesto(object[] objparam, DataTable dt)
    {        
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_RegistrarPresupuesto"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigocita", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_codigomedico", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_estado", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_tiporegistro", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_observacion", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[6]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[7]);
                cmd.Parameters.AddWithValue("@EmptyPresupuesto", dt);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    public DataSet FunInsertPresupuestoCab(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_InserPresupuestoCab"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigocita", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_codigomedico", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_estado", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_tiporegistro", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[8].ToString());
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[10].ToString());
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[11].ToString());
                cmd.Parameters.AddWithValue("@in_auxi4", objparam[12].ToString());
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[13]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[14]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    public string FunInsertPresupuestoDet(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_InsertPresupuestoDet"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigocabecera", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_codigoprestadora", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_codigocita", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_codigohico", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_observacion", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_codigopsde", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_codigoprocedimiento", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_procedimiento", objparam[8].ToString());
                cmd.Parameters.AddWithValue("@in_pieza", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_pvp", objparam[10].ToString());
                cmd.Parameters.AddWithValue("@in_costo", objparam[11].ToString());
                cmd.Parameters.AddWithValue("@in_cobertura", objparam[12].ToString());
                cmd.Parameters.AddWithValue("@in_total", objparam[13].ToString());
                cmd.Parameters.AddWithValue("@in_prioridad", objparam[14].ToString());
                cmd.Parameters.AddWithValue("@in_autorizado", objparam[15].ToString());
                cmd.Parameters.AddWithValue("@in_realizado", objparam[16].ToString());
                cmd.Parameters.AddWithValue("@in_inicial", objparam[17].ToString());
                cmd.Parameters.AddWithValue("@in_realizar", objparam[18].ToString());
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[19].ToString());
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[20].ToString());
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[21].ToString());
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[22].ToString());
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[23].ToString());
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[24].ToString());
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[25].ToString());
                cmd.Parameters.AddWithValue("@in_auxi4", objparam[26].ToString());
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[27]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[28]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds.Tables[0].Rows[0][0].ToString();
            }
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }

    public string FunInsertarSupervisorOdonto(object[] objparam, DataTable dt)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoSupervisorOdonto"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_codsupervisor", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_descripcion", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_estado", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[3]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[4]);
                cmd.Parameters.AddWithValue("@EmptySupervisorOdonto", dt);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                mensaje = "";
            }
        }
        catch (Exception ex)
        {
            mensaje = ex.ToString();
        }
        return mensaje;
    }

    public DataSet FunInsertTextEditor(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_InsertEditor"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", int.Parse(objparam[0].ToString()));
                cmd.Parameters.AddWithValue("@in_codigo", int.Parse(objparam[1].ToString()));
                cmd.Parameters.AddWithValue("@in_texteditor", objparam[2].ToString());
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
        return ds;
    }

    public DataSet FunConsultaDatos1(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_ConsultaDatos1"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.CommandTimeout = 200;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0].ToString());
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[1].ToString());
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[2].ToString());
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[3].ToString());
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[4].ToString());
                cmd.Parameters.AddWithValue("@in_auxv5", objparam[5].ToString());
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[6].ToString());
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[7].ToString());
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[8].ToString());
                cmd.Parameters.AddWithValue("@in_auxi4", objparam[9].ToString());
                cmd.Parameters.AddWithValue("@in_auxi5", objparam[10].ToString());
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
        return ds;
    }

    public DataSet FunRepGerenCabecera(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_RepGerenMedCab1"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_codigocamp", objparam[1]);
                cmd.Parameters.AddWithValue("@in_codigoprod", objparam[2]);
                cmd.Parameters.AddWithValue("@in_cliente", objparam[3]);
                cmd.Parameters.AddWithValue("@in_producto", objparam[4]);
                cmd.Parameters.AddWithValue("@in_tipoagenda", objparam[5]);
                cmd.Parameters.AddWithValue("@in_tipocliente", objparam[6]);
                cmd.Parameters.AddWithValue("@in_codtipocli", objparam[7]);
                cmd.Parameters.AddWithValue("@in_fechadesde", objparam[8]);
                cmd.Parameters.AddWithValue("@in_fechahasta", objparam[9]);
                cmd.Parameters.AddWithValue("@in_logocab", objparam[10]);
                cmd.Parameters.AddWithValue("@in_logopie", objparam[11]);
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[12]);
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[13]);
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[14]);                
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[15]);
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[16]);
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[17]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    public DataSet FunRepGerenMedicos(string Sp, object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand(Sp))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_codigocamp", objparam[1]);
                cmd.Parameters.AddWithValue("@in_codigoprod", objparam[2]);                
                cmd.Parameters.AddWithValue("@in_fechadesde", objparam[3]);
                cmd.Parameters.AddWithValue("@in_fechahasta", objparam[4]);
                cmd.Parameters.AddWithValue("@in_codtipocli", objparam[5]);
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[6]);
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[7]);
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[8]);
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[9]);
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[10]);
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[11]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }
    public DataSet FunInsertSolictudExamen(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevaSolicitudExamen"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_prodcodigo", objparam[1]);
                cmd.Parameters.AddWithValue("@in_tipoidentificacion", objparam[2]);
                cmd.Parameters.AddWithValue("@in_numerodocumento", objparam[3]);
                cmd.Parameters.AddWithValue("@in_primernombre", objparam[4]);
                cmd.Parameters.AddWithValue("@in_segundonombre", objparam[5]);
                cmd.Parameters.AddWithValue("@in_primerapellido", objparam[6]);
                cmd.Parameters.AddWithValue("@in_segundopellido", objparam[7]);
                cmd.Parameters.AddWithValue("@in_genero", objparam[8]);
                cmd.Parameters.AddWithValue("@in_estadocivil", objparam[9]);
                cmd.Parameters.AddWithValue("@in_fechanacimiento", objparam[10]);
                cmd.Parameters.AddWithValue("@in_ciudcod", objparam[11]);
                cmd.Parameters.AddWithValue("@in_direccion", objparam[12]);
                cmd.Parameters.AddWithValue("@in_telefonocasa", objparam[13]);
                cmd.Parameters.AddWithValue("@in_telefonooficina", objparam[14]);
                cmd.Parameters.AddWithValue("@in_celular", objparam[15]);
                cmd.Parameters.AddWithValue("@in_email", objparam[16]);
                cmd.Parameters.AddWithValue("@in_exgccodigo", objparam[17]);
                cmd.Parameters.AddWithValue("@in_codigousuario", objparam[18]);
                DateTime ahora = DateTime.Now;

                DateTime dtmfechasolicita = new DateTime(
                    ahora.Year,
                    ahora.Month,
                    ahora.Day,
                    ahora.Hour,
                    ahora.Minute,
                    0
                );

                objparam[19] = dtmfechasolicita;
                cmd.Parameters.Add("@in_fechasolcita", SqlDbType.DateTime).Value = objparam[19];
                //cmd.Parameters.AddWithValue("@in_observacion", objparam[20]);
                cmd.Parameters.Add("@in_observacion",SqlDbType.NVarChar,-1).Value = objparam[20] != null ? objparam[20].ToString() : "";
                cmd.Parameters.AddWithValue("@in_docautoizacion", objparam[21]);
                cmd.Parameters.AddWithValue("@in_namedoc", objparam[22]);
                cmd.Parameters.AddWithValue("@in_typedoc", objparam[23]);
                cmd.Parameters.AddWithValue("@in_ext", objparam[24]);
                cmd.Parameters.AddWithValue("@in_exsecodigo", objparam[25]);
                cmd.Parameters.AddWithValue("@in_costo", objparam[26]);
                cmd.Parameters.AddWithValue("@in_pvp", objparam[27]);
                cmd.Parameters.AddWithValue("@in_adicional", objparam[28]);
                cmd.Parameters.AddWithValue("@in_exsocodigo", objparam[29]);
                cmd.Parameters.AddWithValue("@in_estado", objparam[30]);
                cmd.Parameters.Add("@in_auxv1", SqlDbType.VarChar, 50).Value = objparam[31];
                cmd.Parameters.Add("@in_auxv2", SqlDbType.VarChar, 50).Value = objparam[32];
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[33]);
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[34]);
                cmd.Parameters.AddWithValue("@in_auxv5", objparam[35]);
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[36]);
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[37]);
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[38]);
                cmd.Parameters.AddWithValue("@in_auxi4", objparam[39]);
                cmd.Parameters.AddWithValue("@in_auxi5", objparam[40]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[41]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[42]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    public DataSet FunInsertGrupoExamen(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoGrupoExamen"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_prescodigo", objparam[1]);
                cmd.Parameters.AddWithValue("@in_grexcodigo", objparam[2]);
                cmd.Parameters.AddWithValue("@in_exascodigo", objparam[3]);
                cmd.Parameters.AddWithValue("@in_exsecodigo", objparam[4]);
                cmd.Parameters.AddWithValue("@in_grupoexamen", objparam[5]);
                cmd.Parameters.AddWithValue("@in_descripcion", objparam[6]);
                cmd.Parameters.AddWithValue("@in_estado", objparam[7]);
                cmd.Parameters.AddWithValue("@in_valor", objparam[8]);
                cmd.Parameters.AddWithValue("@in_pvp", objparam[9]);
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[10]);
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[11]);
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[12]);
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[13]);
                cmd.Parameters.AddWithValue("@in_auxv5", objparam[14]);
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[15]);
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[16]);
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[17]);
                cmd.Parameters.AddWithValue("@in_auxi4", objparam[18]);
                cmd.Parameters.AddWithValue("@in_auxi5", objparam[19]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[20]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[21]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    public int FunNewGrupoExamenProducto(object[] objparam)
    {

        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoGrupoExamenProducto"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_exgccodigo", objparam[1]);
                cmd.Parameters.AddWithValue("@in_prodcodigo", objparam[2]);
                cmd.Parameters.AddWithValue("@in_grupoexamen", objparam[3]);
                cmd.Parameters.AddWithValue("@in_observacion", objparam[4]);
                cmd.Parameters.AddWithValue("@in_estado", objparam[5]);
                cmd.Parameters.AddWithValue("@in_exvacodigo", objparam[6]);
                cmd.Parameters.AddWithValue("@in_campo", objparam[7]);
                cmd.Parameters.AddWithValue("@in_field", objparam[8]);
                cmd.Parameters.AddWithValue("@in_operador", objparam[9]);
                cmd.Parameters.AddWithValue("@in_valor", objparam[10]);
                cmd.Parameters.AddWithValue("@in_exaccodigo", objparam[11]);
                cmd.Parameters.AddWithValue("@in_exsecodigo", objparam[12]);
                cmd.Parameters.AddWithValue("@in_costo", objparam[13]);
                cmd.Parameters.AddWithValue("@in_pvp", objparam[14]);
                cmd.Parameters.AddWithValue("@in_monto", objparam[15]);
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[16]);
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[17]);
                cmd.Parameters.AddWithValue("@in_auxv3", objparam[18]);
                cmd.Parameters.AddWithValue("@in_auxv4", objparam[19]);
                cmd.Parameters.AddWithValue("@in_auxv5", objparam[20]);
                cmd.Parameters.AddWithValue("@in_auxi1", objparam[21]);
                cmd.Parameters.AddWithValue("@in_auxi2", objparam[22]);
                cmd.Parameters.AddWithValue("@in_auxi3", objparam[23]);
                cmd.Parameters.AddWithValue("@in_auxi4", objparam[24]);
                cmd.Parameters.AddWithValue("@in_auxi5", objparam[25]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[26]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[27]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                codigo = int.Parse(ds.Tables[0].Rows[0]["Codigo"].ToString());
            }
        }
        catch(Exception ex)
        {
            codigo = 0;
        }
        return codigo;
    }

    public DataSet FunRegistroExamenes(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_RegistroExamenes"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_exsocodigo", objparam[1]);
                cmd.Parameters.AddWithValue("@in_examen1", objparam[2]);
                cmd.Parameters.AddWithValue("@in_nameexamen1", objparam[3]);
                cmd.Parameters.AddWithValue("@in_typeexamen1", objparam[4]);
                cmd.Parameters.AddWithValue("@in_extexamen1", objparam[5]);
                cmd.Parameters.AddWithValue("@in_examen2", objparam[6]);
                cmd.Parameters.AddWithValue("@in_nameexamen2", objparam[7]);
                cmd.Parameters.AddWithValue("@in_typeexamen2", objparam[8]);
                cmd.Parameters.AddWithValue("@in_extexamen2", objparam[9]);
                cmd.Parameters.AddWithValue("@in_examen3", objparam[10]);
                cmd.Parameters.AddWithValue("@in_nameexamen3", objparam[11]);
                cmd.Parameters.AddWithValue("@in_typeexamen3", objparam[12]);
                cmd.Parameters.AddWithValue("@in_extexamen3", objparam[13]);
                cmd.Parameters.AddWithValue("@in_examen4", objparam[14]);
                cmd.Parameters.AddWithValue("@in_nameexamen4", objparam[15]);
                cmd.Parameters.AddWithValue("@in_typeexamen4", objparam[16]);
                cmd.Parameters.AddWithValue("@in_extexamen4", objparam[17]);
                cmd.Parameters.AddWithValue("@in_examen5", objparam[18]);
                cmd.Parameters.AddWithValue("@in_nameexamen5", objparam[19]);
                cmd.Parameters.AddWithValue("@in_typeexamen5", objparam[20]);
                cmd.Parameters.AddWithValue("@in_extexamen5", objparam[21]);
                cmd.Parameters.AddWithValue("@in_observacion", objparam[22]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[23]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[24]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch(Exception ex)
        {
            return ds = null;
        }
    }

    public DataSet FunNuevoUsuarioAdmin(object[] objparam)
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("sp_NuevoUsuarioAdmin"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = Sqlcn;
                cmd.Parameters.AddWithValue("@in_tipo", objparam[0]);
                cmd.Parameters.AddWithValue("@in_codigoperm", objparam[1]);
                cmd.Parameters.AddWithValue("@in_codigousua", objparam[2]);
                cmd.Parameters.AddWithValue("@in_descripcion", objparam[3]);
                cmd.Parameters.AddWithValue("@in_estado", objparam[4]);
                cmd.Parameters.AddWithValue("@in_codigopede", objparam[5]);
                cmd.Parameters.AddWithValue("@in_codigopresta", objparam[6]);
                cmd.Parameters.AddWithValue("@in_codigociudad", objparam[7]);
                cmd.Parameters.AddWithValue("@in_estadopresta", objparam[8]);
                cmd.Parameters.AddWithValue("@in_codigotip", objparam[9]);
                cmd.Parameters.AddWithValue("@in_auxv1", objparam[10]);
                cmd.Parameters.AddWithValue("@in_auxv2", objparam[11]);
                cmd.Parameters.AddWithValue("@in_usucodigo", objparam[12]);
                cmd.Parameters.AddWithValue("@in_terminal", objparam[13]);
                Sqlcn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                return ds;
            }
        }
        catch (Exception ex)
        {
            return ds = null;
        }
    }

    // Añadir dentro de la clase Conexion. No sustituir los métodos existentes.
    public DataSet FunMantenimientoExamenes(object[] datos)
    {
        bool abrio = false;
        try
        {
            if (datos == null || datos.Length != 15)
                throw new ArgumentException("Se requieren los 15 parámetros del mantenimiento.");
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Examen_Mantenimiento", Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                string[] nombres = {"@Accion","@Ciudad","@Prestador","@Examen","@Relacion","@Nombre","@Detalle",
                "@PVP","@RED","@Activo","@Usuario","@Terminal","@Direccion","@Telefono","@Email"};
                SqlDbType[] tipos = {SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Int,SqlDbType.Int,SqlDbType.Int,
                SqlDbType.VarChar,SqlDbType.VarChar,SqlDbType.Decimal,SqlDbType.Decimal,SqlDbType.Bit,
                SqlDbType.Int,SqlDbType.VarChar,SqlDbType.VarChar,SqlDbType.VarChar,SqlDbType.VarChar};
                int[] longitudes = { 25, 0, 0, 0, 0, 500, 1000, 0, 0, 0, 0, 50, 150, 10, 80 };
                for (int i = 0; i < nombres.Length; i++)
                {
                    SqlParameter parametro = cmd.Parameters.Add(nombres[i], tipos[i]);
                    if (longitudes[i] > 0) parametro.Size = longitudes[i];
                    if (tipos[i] == SqlDbType.Decimal) { parametro.Precision = 18; parametro.Scale = 2; }
                    parametro.Value = datos[i] ?? DBNull.Value;
                }
                if (Sqlcn.State == ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                DataSet resultado = new DataSet();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd)) adaptador.Fill(resultado);
                return resultado;
            }
        }
        finally
        {
            if (abrio && Sqlcn.State != ConnectionState.Closed) Sqlcn.Close();
        }
    }
 
    public DataSet FunMantenimientoSubexamenes(object[] datos)
    {
        bool abrio = false;
        try
        {
            if (datos == null || datos.Length != 16)
                throw new ArgumentException("Se requieren los 16 parámetros del mantenimiento.");
            using (SqlCommand cmd = new SqlCommand("dbo.sp_Examen_Subcategorias", Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                string[] nombres = {"@Accion","@Examen","@Subexamen","@Relacion","@Nombre","@Informacion","@Orden",
                "@Seleccionable","@Activo","@PVP","@RED","@Usuario","@Terminal","@Ciudad","@Prestador","@Nota"};
                SqlDbType[] tipos = {SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Int,SqlDbType.Int,SqlDbType.VarChar,
                SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Bit,SqlDbType.Bit,SqlDbType.Decimal,SqlDbType.Decimal,
                SqlDbType.Int,SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Int,SqlDbType.VarChar};
                int[] longitudes = { 25, 0, 0, 0, 300, 1000, 0, 0, 0, 0, 0, 0, 50, 0, 0, 250 };
                for (int i = 0; i < nombres.Length; i++)
                {
                    SqlParameter parametro = cmd.Parameters.Add(nombres[i], tipos[i]);
                    if (longitudes[i] > 0) parametro.Size = longitudes[i];
                    if (tipos[i] == SqlDbType.Decimal) 
                    {
                        parametro.Precision = 18; parametro.Scale = 2; 
                    }
                    parametro.Value = datos[i] ?? DBNull.Value;
                }
                if (Sqlcn.State == ConnectionState.Closed) 
                { 
                    Sqlcn.Open(); abrio = true; 
                }
                DataSet resultado = new DataSet();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd)) adaptador.Fill(resultado);
                return resultado;
            }
        }
        finally
        {
            if (abrio && Sqlcn.State != ConnectionState.Closed) Sqlcn.Close();
        }
    }
    // Añadir dentro de la clase Conexion, junto a sus otros métodos.
    // NO reemplazar funConsultarSqls: las otras pantallas lo conservan.
    public DataSet FunConsultarHistorialCitas(int codigoTitular)
    {
        if (codigoTitular <= 0)
            throw new System.ArgumentException("El código del titular no es válido.");

        bool abrio = false;
        try
        {
            // Misma llamada POSICIONAL que el método anterior: código, texto vacío, operación 32.
            // Los nombres siguientes son parámetros del comando, no se asumen nombres del SP.
            using (var comando = new System.Data.SqlClient.SqlCommand(
                "EXEC dbo.sp_ConsultaDatos @pTitular, @pTexto, @pOperacion;", Sqlcn))
            {
                comando.CommandType = CommandType.Text;
                comando.CommandTimeout = 120;
                comando.Parameters.Add("@pTitular", System.Data.SqlDbType.Int).Value = codigoTitular;
                comando.Parameters.Add("@pTexto", System.Data.SqlDbType.VarChar, 1).Value = "";
                comando.Parameters.Add("@pOperacion", System.Data.SqlDbType.Int).Value = 32;

                if (Sqlcn.State == System.Data.ConnectionState.Closed)
                {
                    Sqlcn.Open();
                    abrio = true;
                }

                var resultado = new DataSet();
                using (var adaptador = new SqlDataAdapter(comando))
                    adaptador.Fill(resultado);

                if (resultado.Tables.Count == 0)
                    throw new System.InvalidOperationException(
                        "La operación 32 no devolvió una tabla. Servidor: " + Sqlcn.DataSource
                        + "; base: " + Sqlcn.Database + "; titular: " + codigoTitular + ".");

                return resultado;
            }
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException(
                "Error SQL " + ex.Number + " al consultar el historial. Servidor: " + Sqlcn.DataSource
                + "; base: " + Sqlcn.Database + "; titular: " + codigoTitular
                + "; procedimiento: " + ex.Procedure + "; línea: " + ex.LineNumber
                + ". " + ex.Message, ex);
        }
        finally
        {
            if (abrio && Sqlcn.State != ConnectionState.Closed)
                Sqlcn.Close();
        }
    }
    // Añadir dentro de la clase Conexion. Conservar todos los métodos actuales.
    public System.Data.DataSet FunSeguimientoExamenesCliente(object[] datos)
    {
        if (datos == null || datos.Length != 8)
            throw new System.ArgumentException("Se requieren los ocho parámetros del seguimiento de cliente.");
        bool abrio = false;
        try
        {
            using (var cmd = new System.Data.SqlClient.SqlCommand("dbo.sp_Examen_Cliente_Seguimiento", Sqlcn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                string[] nombres = { "@Usuario", "@Desde", "@Hasta", "@Documento", "@Estado", "@Pagina", "@Tamano", "@Solicitud" };
                System.Data.SqlDbType[] tipos = { System.Data.SqlDbType.Int, System.Data.SqlDbType.Date, System.Data.SqlDbType.Date,
                System.Data.SqlDbType.VarChar, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.Int,
                System.Data.SqlDbType.Int, System.Data.SqlDbType.Int };
                for (int i = 0; i < nombres.Length; i++)
                {
                    var parametro = cmd.Parameters.Add(nombres[i], tipos[i]);
                    if (tipos[i] == System.Data.SqlDbType.VarChar) parametro.Size = 20;
                    parametro.Value = datos[i] ?? System.DBNull.Value;
                }
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                var ds = new System.Data.DataSet();
                using (var adaptador = new System.Data.SqlClient.SqlDataAdapter(cmd)) adaptador.Fill(ds);
                return ds;
            }
        }
        finally
        {
            if (abrio && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close();
        }
    }

    // Agregar dentro de Conexion; conservar los métodos existentes.
    public System.Data.DataSet FunInformeOrdenCliente(int usuario, int solicitud, int persona,
        string accion, string texto = null, System.DateTime? versionAuditoria = null)
    {
        bool abrio = false;
        try
        {
            using (var comando = new System.Data.SqlClient.SqlCommand("dbo.sp_Examen_Cliente_InformeOrden", Sqlcn))
            {
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.Add("@Usuario", System.Data.SqlDbType.Int).Value = usuario;
                comando.Parameters.Add("@Solicitud", System.Data.SqlDbType.Int).Value = solicitud;
                comando.Parameters.Add("@Persona", System.Data.SqlDbType.Int).Value = persona;
                comando.Parameters.Add("@Accion", System.Data.SqlDbType.VarChar, 12).Value = accion;
                comando.Parameters.Add("@Texto", System.Data.SqlDbType.NVarChar, -1).Value = (object)texto ?? System.DBNull.Value;
                comando.Parameters.Add("@VersionAuditoria", System.Data.SqlDbType.DateTime).Value = versionAuditoria.HasValue
                    ? (object)versionAuditoria.Value : System.DBNull.Value;
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                var ds = new System.Data.DataSet();
                using (var adaptador = new System.Data.SqlClient.SqlDataAdapter(comando)) adaptador.Fill(ds);
                return ds;
            }
        }
        finally { if (abrio && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
    }
    // AGREGAR DENTRO DE Conexion. Conservar FunCodigoCita y todos los métodos existentes.
    public void ValidarPermisoAgendaOrden(int usuario)
    {
        System.Data.DataSet permisos;
        bool estabaCerrada = Sqlcn.State == System.Data.ConnectionState.Closed;
        try { permisos = SIWebseg(usuario); }
        finally { if (estabaCerrada && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
        if (permisos != null && permisos.Tables.Count > 0 && permisos.Tables[0].Columns.Contains("TAR_PROGRAMA"))
        {
            foreach (System.Data.DataRow fila in permisos.Tables[0].Rows)
            {
                string ruta = Convert.ToString(fila["TAR_PROGRAMA"]).Replace('\\', '/').Split('?', '#')[0].Trim().TrimEnd('/');
                string pagina = ruta.Substring(ruta.LastIndexOf('/') + 1);
                if (pagina.Equals("FrmSolicitudOperadorAdmin.aspx", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmSolicitudOperadorAdmin", StringComparison.OrdinalIgnoreCase)) return;
            }
        }
        throw new InvalidOperationException("El usuario no tiene permiso para administrar el agendamiento de exámenes.");
    }
    public System.Data.DataSet FunOrdenAdicionalCliente(int usuario, int orden, string accion,
        byte[] pdf = null, string nombre = null, string textoConfirmado = null, DateTime? versionAuditoria = null)
    {
        bool abrio = false;
        try
        {
            using (var c = new System.Data.SqlClient.SqlCommand("dbo.sp_Examen_OrdenAdicional_Cliente", Sqlcn))
            {
                c.CommandType = System.Data.CommandType.StoredProcedure;
                c.Parameters.Add("@Usuario", System.Data.SqlDbType.Int).Value = usuario;
                c.Parameters.Add("@Orden", System.Data.SqlDbType.Int).Value = orden;
                c.Parameters.Add("@Accion", System.Data.SqlDbType.VarChar, 12).Value = accion;
                c.Parameters.Add("@Pdf", System.Data.SqlDbType.VarBinary, -1).Value = (object)pdf ?? DBNull.Value;
                c.Parameters.Add("@Nombre", System.Data.SqlDbType.VarChar, 200).Value = (object)nombre ?? DBNull.Value;
                c.Parameters.Add("@TextoConfirmado", System.Data.SqlDbType.NVarChar, -1).Value = (object)textoConfirmado ?? DBNull.Value;
                c.Parameters.Add("@VersionAuditoria", System.Data.SqlDbType.DateTime).Value = versionAuditoria.HasValue ? (object)versionAuditoria.Value : DBNull.Value;
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                var ds = new System.Data.DataSet(); using (var a = new System.Data.SqlClient.SqlDataAdapter(c)) a.Fill(ds); return ds;
            }
        }
        finally { if (abrio && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
    }
    public System.Data.DataSet FunOrdenAdicionalAgenda(int usuario, string accion, int orden = 0)
    {
        ValidarPermisoAgendaOrden(usuario);
        bool abrio = false;
        try
        {
            using (var c = new System.Data.SqlClient.SqlCommand("dbo.sp_Examen_OrdenAdicional_Agenda", Sqlcn))
            {
                c.CommandType = System.Data.CommandType.StoredProcedure;
                c.Parameters.Add("@Usuario", System.Data.SqlDbType.Int).Value = usuario;
                c.Parameters.Add("@Accion", System.Data.SqlDbType.VarChar, 12).Value = accion;
                c.Parameters.Add("@Orden", System.Data.SqlDbType.Int).Value = orden;
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                var ds = new System.Data.DataSet(); using (var a = new System.Data.SqlClient.SqlDataAdapter(c)) a.Fill(ds); return ds;
            }
        }
        finally { if (abrio && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
    }
    public System.Data.DataSet FunAgendarOrdenAdicional(int orden, Guid token, object[] parametros, System.Data.DataTable citas)
    {
        int usuario = Convert.ToInt32(parametros[2]); ValidarPermisoAgendaOrden(usuario);
        if (citas == null || citas.Rows.Count == 0) throw new ArgumentException("No se recibieron las citas de la orden.");
        bool abrio = false;
        try
        {
            using (var c = new System.Data.SqlClient.SqlCommand("dbo.sp_Examen_OrdenAdicional_Agendar", Sqlcn))
            {
                c.CommandType = System.Data.CommandType.StoredProcedure;
                c.Parameters.Add("@Orden", System.Data.SqlDbType.Int).Value = orden;
                c.Parameters.Add("@Token", System.Data.SqlDbType.UniqueIdentifier).Value = token;
                c.Parameters.Add("@in_codigoproducto", System.Data.SqlDbType.Int).Value = Convert.ToInt32(parametros[1]);
                c.Parameters.Add("@in_usucodigo", System.Data.SqlDbType.Int).Value = usuario;
                c.Parameters.Add("@in_terminal", System.Data.SqlDbType.VarChar, 50).Value = parametros[3];
                c.Parameters.Add("@in_observacion", System.Data.SqlDbType.VarChar, 250).Value = parametros[4];
                c.Parameters.Add("@in_tipopago", System.Data.SqlDbType.VarChar, 50).Value = parametros[6];
                c.Parameters.Add("@in_Copago", System.Data.SqlDbType.VarChar, 50).Value = parametros[7];
                var tvp = c.Parameters.Add("@EmptyCitaMedica", System.Data.SqlDbType.Structured);
                tvp.TypeName = "dbo.EmptyCitaMedicaExamenType"; tvp.Value = citas;
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                var ds = new System.Data.DataSet(); using (var a = new System.Data.SqlClient.SqlDataAdapter(c)) a.Fill(ds); return ds;
            }
        }
        finally { if (abrio && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
    }
    // Agregar dentro de Conexion. No reemplazar la clase ni los métodos existentes.
    public void ValidarPermisoUsuariosCanalExamenes(int usuario)
    {
        if (usuario <= 0) throw new InvalidOperationException("La sesión expiró.");
        System.Data.DataSet ds;
        bool cerrar = Sqlcn.State == System.Data.ConnectionState.Closed;
        try { ds = SIWebseg(usuario); }
        finally { if (cerrar && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Columns.Contains("TAR_PROGRAMA"))
            foreach (System.Data.DataRow fila in ds.Tables[0].Rows)
            {
                string ruta = Convert.ToString(fila["TAR_PROGRAMA"]).Trim().Replace('\\', '/').Split('?', '#')[0].TrimEnd('/');
                string pagina = ruta.Substring(ruta.LastIndexOf('/') + 1);
                if (pagina.Equals("FrmUsuarioAdmin.aspx", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmUsuarioAdmin", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmNuevoUsuario.aspx", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmNuevoUsuario", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmUsuariosCanalExamenes.aspx", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmUsuariosCanalExamenes", StringComparison.OrdinalIgnoreCase)) return;
            }
        throw new InvalidOperationException("No tiene permiso para administrar usuarios y canales.");
    }

    //Creacion usuarios para examenes
    private System.Data.DataSet EjecutarUsuariosCanal(string procedimiento, System.Data.SqlClient.SqlParameter[] parametros)
    {
        bool cerrar = false;
        try
        {
            using (var cmd = new System.Data.SqlClient.SqlCommand(procedimiento, Sqlcn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parametros);
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); cerrar = true; }
                var ds = new System.Data.DataSet();
                using (var da = new System.Data.SqlClient.SqlDataAdapter(cmd)) da.Fill(ds);
                return ds;
            }
        }
        finally { if (cerrar && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
    }
    private static System.Data.SqlClient.SqlParameter ParametroUsuariosCanal(string nombre, System.Data.SqlDbType tipo, int longitud, object valor)
    {
        if (longitud > 0 && valor != null && valor != DBNull.Value && Convert.ToString(valor).Length > longitud)
            throw new ArgumentException("El campo " + nombre + " admite hasta " + longitud + " caracteres.");
        var p = new System.Data.SqlClient.SqlParameter(nombre, tipo);
        if (longitud > 0) p.Size = longitud;
        p.Value = valor ?? DBNull.Value; return p;
    }
    public System.Data.DataSet FunResolverCanalUsuarioExamenes(int usuario, int solicitud = 0)
    {
        return EjecutarUsuariosCanal("dbo.sp_Examen_CanalUsuario_Resolver", new[]{
        ParametroUsuariosCanal("@Usuario",System.Data.SqlDbType.Int,0,usuario),
        ParametroUsuariosCanal("@Solicitud",System.Data.SqlDbType.Int,0,solicitud)});
    }
    public System.Data.DataSet FunConsultarUsuariosCanalExamenes(int actor, string accion, int campania = 0, int usuario = 0, string texto = "")
    {
        ValidarPermisoUsuariosCanalExamenes(actor);
        return EjecutarUsuariosCanal("dbo.sp_Examen_CanalUsuario_Consultar", new[]{
        ParametroUsuariosCanal("@Actor",System.Data.SqlDbType.Int,0,actor),
        ParametroUsuariosCanal("@Accion",System.Data.SqlDbType.VarChar,20,accion),
        ParametroUsuariosCanal("@Campania",System.Data.SqlDbType.Int,0,campania),
        ParametroUsuariosCanal("@Usuario",System.Data.SqlDbType.Int,0,usuario),
        ParametroUsuariosCanal("@Texto",System.Data.SqlDbType.VarChar,100,texto)});
    }
    public System.Data.DataSet FunCrearMaestroCanalExamenes(int actor, string accion, string nombre, string descripcion, int campania, int productoBase, string terminal)
    {
        ValidarPermisoUsuariosCanalExamenes(actor);
        return EjecutarUsuariosCanal("dbo.sp_Examen_CanalUsuario_Maestro", new[]{
        ParametroUsuariosCanal("@Actor",System.Data.SqlDbType.Int,0,actor),
        ParametroUsuariosCanal("@Accion",System.Data.SqlDbType.VarChar,20,accion),
        ParametroUsuariosCanal("@Nombre",System.Data.SqlDbType.VarChar,250,nombre),
        ParametroUsuariosCanal("@Descripcion",System.Data.SqlDbType.VarChar,250,descripcion),
        ParametroUsuariosCanal("@Campania",System.Data.SqlDbType.Int,0,campania),
        ParametroUsuariosCanal("@ProductoBase",System.Data.SqlDbType.Int,0,productoBase),
        ParametroUsuariosCanal("@Terminal",System.Data.SqlDbType.VarChar,50,terminal)});
    }
     
    //Examenes
    public System.Data.DataSet FunGuardarUsuarioCanalExamenes(object[] datos)
    {
        if (datos == null || (datos.Length != 17 && datos.Length != 18 && datos.Length != 19)) throw new ArgumentException("Faltan datos de usuario/asignación.");
        ValidarPermisoUsuariosCanalExamenes(Convert.ToInt32(datos[0]));
        string[] nombres = { "@Actor", "@Modo", "@Usuario", "@Perfil", "@Departamento", "@Nombres", "@Apellidos", "@Login", "@ClaveCifrada", "@Correo", "@Campania", "@Producto", "@CambiarClave", "@Caduca", "@FechaCaduca", "@Terminal", "@Activo", "@Logo", "@LogoMenu" };
        System.Data.SqlDbType[] tipos = { System.Data.SqlDbType.Int, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.Int, System.Data.SqlDbType.Int, System.Data.SqlDbType.Int, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.Int, System.Data.SqlDbType.Int, System.Data.SqlDbType.Bit, System.Data.SqlDbType.Bit, System.Data.SqlDbType.DateTime, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.Bit, System.Data.SqlDbType.VarChar, System.Data.SqlDbType.VarChar };
        int[] longitudes = { 0, 12, 0, 0, 0, 80, 80, 16, 150, 80, 0, 0, 0, 0, 0, 80, 0, 50, 50 };
        var ps = new System.Data.SqlClient.SqlParameter[19];
        for (int i = 0; i < ps.Length; i++) ps[i] = ParametroUsuariosCanal(nombres[i], tipos[i], longitudes[i], i < datos.Length ? datos[i] : null);
        return EjecutarUsuariosCanal("dbo.sp_Examen_CanalUsuario_Guardar", ps);
    }

    public System.Data.DataSet FunLogoMenuUsuarioExamenes(int usuario)
    {
        return EjecutarUsuariosCanal("dbo.sp_Examen_CanalUsuario_LogoMenu", new[]{
        ParametroUsuariosCanal("@Usuario",System.Data.SqlDbType.Int,0,usuario)});
    }

    //patanlla nueva solicitud examenes cliente
    public void ValidarPermisoSolicitudExamenCliente(int usuario)
    {
        if (usuario <= 0) throw new InvalidOperationException("La sesión expiró.");
        if (Sqlcn == null) throw new InvalidOperationException("No se pudo configurar la conexión.");
        System.Data.DataSet ds;
        bool cerrar = Sqlcn.State == System.Data.ConnectionState.Closed;
        try { ds = SIWebseg(usuario); }
        finally { if (cerrar && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Columns.Contains("TAR_PROGRAMA"))
            foreach (System.Data.DataRow fila in ds.Tables[0].Rows)
            {
                string ruta = Convert.ToString(fila["TAR_PROGRAMA"]).Trim().Replace((char)92, '/').Split('?', '#')[0].TrimEnd('/');
                string pagina = ruta.Substring(ruta.LastIndexOf('/') + 1);
                if (pagina.Equals("FrmSolicitudExamenCliente.aspx", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmSolicitudExamenCliente", StringComparison.OrdinalIgnoreCase)) return;
            }
        throw new InvalidOperationException("No tiene acceso a la nueva solicitud de exámenes del cliente.");
    }
   
    public DataSet FunContextoSolicitudExamenCliente(int usuario, string accion, int campania = 0, int producto = 0, int solicitud = 0)
    {
        ValidarPermisoSolicitudExamenCliente(usuario);
        if (Sqlcn == null) throw new InvalidOperationException("No se pudo configurar la conexión.");
        bool cerrar = false;
        try
        {
            using (var comando = new System.Data.SqlClient.SqlCommand("dbo.sp_Examen_SolicitudCliente_Contexto", Sqlcn))
            {
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.Add("@Usuario", System.Data.SqlDbType.Int).Value = usuario;
                comando.Parameters.Add("@Accion", System.Data.SqlDbType.VarChar, 20).Value = accion;
                comando.Parameters.Add("@Campania", System.Data.SqlDbType.Int).Value = campania;
                comando.Parameters.Add("@Producto", System.Data.SqlDbType.Int).Value = producto;
                comando.Parameters.Add("@Solicitud", System.Data.SqlDbType.Int).Value = solicitud;
                var datos = new System.Data.DataSet();
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); cerrar = true; }
                using (var adaptador = new System.Data.SqlClient.SqlDataAdapter(comando)) adaptador.Fill(datos);
                return datos;
            }
        }
        finally
        {
            if (cerrar && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close();
        }
    }

    //dashboard
  
    public void ValidarPermisoDashboardExamenes(int usuario)
    {
        if (usuario <= 0) throw new InvalidOperationException("La sesión expiró.");
        if (Sqlcn == null) throw new InvalidOperationException("No se pudo configurar la conexión.");
        System.Data.DataSet ds;
        bool cerrar = Sqlcn.State == System.Data.ConnectionState.Closed;
        try { ds = SIWebseg(usuario); }
        finally { if (cerrar && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Columns.Contains("TAR_PROGRAMA"))
            foreach (System.Data.DataRow fila in ds.Tables[0].Rows)
            {
                string ruta = Convert.ToString(fila["TAR_PROGRAMA"]).Trim().Replace((char)92, '/').Split('?', '#')[0].TrimEnd('/');
                string pagina = ruta.Substring(ruta.LastIndexOf('/') + 1);
                if (pagina.Equals("FrmDashboardExamenes.aspx", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmDashboardExamenes", StringComparison.OrdinalIgnoreCase)) return;
            }
        throw new InvalidOperationException("No tiene acceso a este dashboard de exámenes.");
    }
    public System.Data.DataSet FunDashboardExamenes(int usuario, string accion, int anio = 0, int mes = 0, int campania = 0, int producto = 0)
    {
        ValidarPermisoDashboardExamenes(usuario);
        if (Sqlcn == null) throw new InvalidOperationException("No se pudo configurar la conexión.");
        bool cerrar = false;
        try
        {
            using (var comando = new System.Data.SqlClient.SqlCommand("dbo.sp_Examen_Dashboard", Sqlcn))
            {
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.Add("@Usuario", System.Data.SqlDbType.Int).Value = usuario;
                comando.Parameters.Add("@Accion", System.Data.SqlDbType.VarChar, 20).Value = accion;
                comando.Parameters.Add("@Anio", System.Data.SqlDbType.Int).Value = anio;
                comando.Parameters.Add("@Mes", System.Data.SqlDbType.Int).Value = mes;
                comando.Parameters.Add("@Campania", System.Data.SqlDbType.Int).Value = campania;
                comando.Parameters.Add("@Producto", System.Data.SqlDbType.Int).Value = producto;
                var datos = new System.Data.DataSet();
                if (Sqlcn.State == System.Data.ConnectionState.Closed) { Sqlcn.Open(); cerrar = true; }
                using (var adaptador = new System.Data.SqlClient.SqlDataAdapter(comando)) adaptador.Fill(datos);
                return datos;
            }
        }
        finally { if (cerrar && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
    }

    //PARA EXAMENES LABORATORIO PRESTA

    public void ValidarPermisoLaboratorioNormal(int usuario)
    {
        if (usuario <= 0) throw new InvalidOperationException("La sesión expiró.");
        if (Sqlcn == null) throw new InvalidOperationException("No se pudo configurar la conexión.");
        System.Data.DataSet ds;
        bool cerrar = Sqlcn.State == System.Data.ConnectionState.Closed;
        try { ds = SIWebseg(usuario); }
        finally { if (cerrar && Sqlcn.State != System.Data.ConnectionState.Closed) Sqlcn.Close(); }
        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Columns.Contains("TAR_PROGRAMA"))
            foreach (System.Data.DataRow fila in ds.Tables[0].Rows)
            {
                string ruta = Convert.ToString(fila["TAR_PROGRAMA"]).Trim().Replace((char)92, '/').Split('?', '#')[0].TrimEnd('/');
                string pagina = ruta.Substring(ruta.LastIndexOf('/') + 1);
                if (pagina.Equals("FrmLaboratorioNormal.aspx", StringComparison.OrdinalIgnoreCase)
                    || pagina.Equals("FrmLaboratorioNormal", StringComparison.OrdinalIgnoreCase)) return;
            }
        throw new InvalidOperationException("No tiene acceso a configurar laboratorio normal.");
    }

    public DataSet FunLabNormalMantenimiento(object[] datos)
    {
        bool abrio = false;
        try
        {
            if (datos == null || datos.Length != 15)
                throw new ArgumentException("Se requieren los 15 parámetros del mantenimiento.");
            ValidarPermisoLaboratorioNormal(Convert.ToInt32(datos[10]));
            using (SqlCommand cmd = new SqlCommand("dbo.sp_LabNormal_Mantenimiento", Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                string[] nombres = {"@Accion","@Ciudad","@Prestador","@Examen","@Relacion","@Nombre","@Detalle",
                "@PVP","@RED","@Activo","@Usuario","@Terminal","@Direccion","@Telefono","@Email"};
                SqlDbType[] tipos = {SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Int,SqlDbType.Int,SqlDbType.Int,
                SqlDbType.VarChar,SqlDbType.VarChar,SqlDbType.Decimal,SqlDbType.Decimal,SqlDbType.Bit,
                SqlDbType.Int,SqlDbType.VarChar,SqlDbType.VarChar,SqlDbType.VarChar,SqlDbType.VarChar};
                int[] longitudes = { 25, 0, 0, 0, 0, 500, 1000, 0, 0, 0, 0, 50, 150, 10, 80 };
                for (int i = 0; i < nombres.Length; i++)
                {
                    SqlParameter parametro = cmd.Parameters.Add(nombres[i], tipos[i]);
                    if (longitudes[i] > 0) parametro.Size = longitudes[i];
                    if (tipos[i] == SqlDbType.Decimal) { parametro.Precision = 18; parametro.Scale = 2; }
                    parametro.Value = datos[i] ?? DBNull.Value;
                }
                if (Sqlcn.State == ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                DataSet resultado = new DataSet();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd)) adaptador.Fill(resultado);
                return resultado;
            }
        }
        finally
        {
            if (abrio && Sqlcn.State != ConnectionState.Closed) Sqlcn.Close();
        }
    }


    public DataSet FunLabNormalSubcategorias(object[] datos)
    {
        bool abrio = false;
        try
        {
            if (datos == null || datos.Length != 16)
                throw new ArgumentException("Se requieren los 16 parámetros del mantenimiento.");
            ValidarPermisoLaboratorioNormal(Convert.ToInt32(datos[11]));
            using (SqlCommand cmd = new SqlCommand("dbo.sp_LabNormal_Subcategorias", Sqlcn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                string[] nombres = {"@Accion","@Examen","@Subexamen","@Relacion","@Nombre","@Informacion","@Orden",
                "@Seleccionable","@Activo","@PVP","@RED","@Usuario","@Terminal","@Ciudad","@Prestador","@Nota"};
                SqlDbType[] tipos = {SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Int,SqlDbType.Int,SqlDbType.VarChar,
                SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Bit,SqlDbType.Bit,SqlDbType.Decimal,SqlDbType.Decimal,
                SqlDbType.Int,SqlDbType.VarChar,SqlDbType.Int,SqlDbType.Int,SqlDbType.VarChar};
                int[] longitudes = { 25, 0, 0, 0, 300, 1000, 0, 0, 0, 0, 0, 0, 50, 0, 0, 250 };
                for (int i = 0; i < nombres.Length; i++)
                {
                    SqlParameter parametro = cmd.Parameters.Add(nombres[i], tipos[i]);
                    if (longitudes[i] > 0) parametro.Size = longitudes[i];
                    if (tipos[i] == SqlDbType.Decimal) { parametro.Precision = 18; parametro.Scale = 2; }
                    parametro.Value = datos[i] ?? DBNull.Value;
                }
                if (Sqlcn.State == ConnectionState.Closed) { Sqlcn.Open(); abrio = true; }
                DataSet resultado = new DataSet();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd)) adaptador.Fill(resultado);
                return resultado;
            }
        }
        finally
        {
            if (abrio && Sqlcn.State != ConnectionState.Closed) Sqlcn.Close();
        }
    }

    private DataSet EjecutarLabNormalLectura(string sp, SqlParameter[] parametros)
    {
        bool abrir = false;
        try { using (var cmd = new SqlCommand(sp, Sqlcn)) { cmd.CommandType = CommandType.StoredProcedure; cmd.Parameters.AddRange(parametros); if (Sqlcn.State == ConnectionState.Closed) { Sqlcn.Open(); abrir = true; } var ds = new DataSet(); using (var da = new SqlDataAdapter(cmd)) da.Fill(ds); return ds; } }
        finally { if (abrir && Sqlcn.State != ConnectionState.Closed) Sqlcn.Close(); }
    }
    public DataSet FunLabNormalContexto(int usuario, string accion, int ciudad, int prestador, int pree = 0)
    {
        if (accion != "ES_LAB") ValidarPermisoLaboratorioNormal(usuario);
        return EjecutarLabNormalLectura("dbo.sp_LabNormal_Contexto", new[] { new SqlParameter("@Usuario", SqlDbType.Int) { Value = usuario }, new SqlParameter("@Accion", SqlDbType.VarChar, 25) { Value = accion }, new SqlParameter("@Ciudad", SqlDbType.Int) { Value = ciudad }, new SqlParameter("@Prestador", SqlDbType.Int) { Value = prestador }, new SqlParameter("@Pree", SqlDbType.Int) { Value = pree } });
    }
    public DataSet FunLabNormalListar(int usuario, int ciudad, int prestador)
    {
        if (usuario <= 0) throw new InvalidOperationException("La sesión expiró.");
        return EjecutarLabNormalLectura("dbo.sp_LabNormal_Listar", new[] { new SqlParameter("@CIUD_COD", SqlDbType.Int) { Value = ciudad }, new SqlParameter("@PRES_COD", SqlDbType.Int) { Value = prestador }, new SqlParameter("@Usuario", SqlDbType.Int) { Value = usuario } });
    }



    #endregion
}