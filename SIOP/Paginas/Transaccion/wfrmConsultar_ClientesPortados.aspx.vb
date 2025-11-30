Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmConsultar_ClientesPortados
    Inherits System.Web.UI.Page


    Private Ls_CLientesPort As List(Of clbeClientePortado) = Nothing
    Private objPortabilidad As clbcPortabilidad = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmConsultar_ClientesPortados))
    Private CadReporte As StringBuilder = Nothing

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            ltrmensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
        Else

            If Not IsPostBack() Then
                CargarCombos()
                txtDesde.Text = DateTime.Today.ToShortDateString()
                txtHasta.Text = DateTime.Today.ToShortDateString()
                Session("_#wfrmCLientesPOrtados") = Nothing
            Else
                Me.sm.RegisterPostBackControl(Me.btnExportar)

                Ls_CLientesPort = New List(Of clbeClientePortado)
                Ls_CLientesPort = Session("_#wfrmCLientesPOrtados")
                If Not Ls_CLientesPort Is Nothing Then
                    If Ls_CLientesPort.Count > 0 Then

                        ScriptManager.RegisterStartupScript(Me.upConsultar, GetType(System.Web.UI.Page), "Script_" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "f_MostrarResultados();", True)
                    End If
                End If
            End If
        End If



    End Sub


    Protected Sub CargarListaDesplegable(ByVal ddl As DropDownList, ByVal parametro As String)

        log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarListaDesplegable", "ddl", ddl.ID))
        log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarListaDesplegable", "parametro", parametro))
        Dim strResponseCode As String = String.Empty
        Dim strResponseMsg As String = String.Empty
        Dim strKeyParametro As String
        Try

            strKeyParametro = ConfigurationManager.AppSettings("valParametro_Porta")

            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarListaDesplegable", "strKeyParametro", strKeyParametro))

            Dim Ls_Parametros As New List(Of clbeParametroDet)

            objPortabilidad = New clbcPortabilidad()

            Ls_Parametros = objPortabilidad.GetParametros(strKeyParametro, strResponseCode, strResponseMsg)
            If Ls_Parametros.Count > 0 Then
                ddl.DataSource = Ls_Parametros.Where(Function(x) x.COM_PARAMETRO_DET = parametro).ToList().OrderBy(Function(x) Convert.ToInt32(x.VALOR))
                ddl.DataTextField = "DES_PARAMETRO_DET"
                ddl.DataValueField = "VALOR"
                ddl.DataBind()
            Else
                SIOP.Utils.mensaje(Me, "Error al Obtener los Datos")
                Exit Sub
            End If
            

        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarListaDesplegable", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try

    End Sub

    Protected Sub CargarCombos()

        CargarListaDesplegable(ddlTipoDocIdentidad, "ID_GWP")
        CargarListaDesplegable(ddlTipoEstado, "ID_ESTADO")
        CargarListaDesplegable(ddlTipoOperador, "ID_OPERADOR")

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click

        log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "btnBuscar_Click", "Inicio Buscar Clientes Portados"))


        ScriptManager.RegisterStartupScript(Me.upConsultar, GetType(System.Web.UI.Page), "Script_" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "f_OcultarResultados();", True)


        Dim strFechaInicial, strFechaFinal As String
        Try
            strFechaInicial = txtDesde.Text
            strFechaFinal = txtHasta.Text

            CargarClientes(strFechaInicial, strFechaFinal)

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "btnBuscar_Click", "Fin Buscar Clientes Portados"))

        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnBuscar_Click", "Error", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try

    End Sub


    Public Function ValidaFechas(ByVal FechaInicial, ByVal FechaFinal, ByRef Msj) As Boolean

        If FechaInicial.ToString.Length < 1 Then
            Msj += "Ingrese Fecha Inicial \n"
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidaFechas() Reporte de Pagos Doble - Msj" & Msj))
            Return False
        End If
        If FechaFinal.ToString.Length < 1 Then
            Msj += "Ingrese Fecha Final \n"
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidaFechas() Reporte de Pagos Doble - Msj" & Msj))
            Return False
        End If
        If Convert.ToDateTime(FechaInicial) > Convert.ToDateTime(FechaFinal) Then
            Msj += "Fecha  de Inicio no debe ser mayor que Fecha Final \n"
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidaFechas() Reporte de Pagos Doble - Msj" & Msj))
            Return False
        End If

        Return True
    End Function


    Private Sub CargarClientes(ByVal FechaInicial As String, ByVal FechaFinal As String)
        Try

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "CargarClientes", "Inicio Cargar CLientes Portados"))

            Dim strMensaje As String = String.Empty
            Dim strMsgRespuesta As String = String.Empty
            Dim strCodRespuesta As String = String.Empty
            Dim GestionadoIni As String = String.Empty
            Dim GestionadoFin As String = String.Empty
            Dim TipoPort As String = String.Empty


            objPortabilidad = New clbcPortabilidad()
            Ls_CLientesPort = New List(Of clbeClientePortado)
            Dim oCliConsulta As New clbeClientePortado()
            If ValidaFechas(FechaInicial, FechaFinal, strMensaje) Then

                SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultarClientes", "Consultar Clientes Portados")

                log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarClientes", "FechaInicial", FechaInicial))
                log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarClientes", "FechaFinal", FechaFinal))

                GestionadoIni = txtMin.Text.Trim()
                GestionadoFin = txtMax.Text.Trim()

                oCliConsulta.TipoDocumentoIden = ddlTipoDocIdentidad.SelectedValue
                oCliConsulta.NroDocumentoIden = txtNumDocIdentidad.Text.Trim
                oCliConsulta.NroLinea = txtLinea.Text.Trim
                oCliConsulta.OperadorReceptor = IIf(ddlTipoOperador.SelectedValue.ToString() = "-1", "", ddlTipoOperador.SelectedValue)
                oCliConsulta.Servicios = IIf(chkSinServActivos.Checked, "0", "")
                oCliConsulta.FlagDisputa = IIf(chkSinReclamos.Checked, "0", "")

                If (chkPortIn.Checked And Not chkPortOut.Checked) Then
                    TipoPort = "2"
                ElseIf (Not chkPortIn.Checked And chkPortOut.Checked) Then
                    TipoPort = "1"
                Else
                    TipoPort = ""
                End If

                oCliConsulta.TipoPort = TipoPort
                oCliConsulta.Estado = IIf(ddlTipoEstado.SelectedValue.ToString() = "-1", "", ddlTipoEstado.SelectedValue)
                oCliConsulta.Deuda = IIf(txtDeuda.Text.Trim.Length > 0, txtDeuda.Text.Trim, "0")


                Ls_CLientesPort = objPortabilidad.ConsultarClientePortado(oCliConsulta, FechaInicial, FechaFinal, GestionadoIni, GestionadoFin, strCodRespuesta, strMsgRespuesta)


                Session("_#wfrmCLientesPOrtados") = Ls_CLientesPort

                If Not Ls_CLientesPort Is Nothing Then
                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarClientes", "Ls_CLientesPort.count", Ls_CLientesPort.Count))
                    CargarGrilla()
                Else
                    Throw New Exception("Error al Obtener los Datos")
                End If


            Else
                log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarClientes", "strMensaje", strMensaje))
                SIOP.Utils.mensaje(Me, strMensaje)
            End If

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "CargarClientes", "Fin Cargar CLientes Portados"))

        Catch Ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarClientes", "Error", Ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, Ex.Message.ToString())
        End Try

    End Sub

    Private Sub CargarGrilla()

        Try
            Ls_CLientesPort = New List(Of clbeClientePortado)
            Ls_CLientesPort = Session("_#wfrmCLientesPOrtados")

            dgClientesPort.DataSource = Ls_CLientesPort
            dgClientesPort.DataBind()

            ScriptManager.RegisterStartupScript(Me.upConsultar, GetType(System.Web.UI.Page), "Script_" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "f_MostrarResultados();", True)

        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarGrilla", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try

    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnEliminar.Click
        Try

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "Inicio Eliminar CLientes Portados"))

            Dim Check As CheckBox
            Dim strCodeRespuesta As String
            Dim strMsgRespuestas As String
            Dim Cont_Error As Integer
            Dim Cont_Exito As Integer
            Dim Cont_Checked As Integer = 0
            objPortabilidad = New clbcPortabilidad()
            Dim oCliEliminar As New clbeClientePortado()
            Ls_CLientesPort = New List(Of clbeClientePortado)

            SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultarClientes", "Consultar Clientes Portados")

            For Each Row As GridViewRow In Me.dgClientesPort.Rows
                Check = CType(Row.Cells(12).Controls(1), CheckBox)

                If (Check.Checked) Then

                    Cont_Checked = Cont_Checked + 1
                    oCliEliminar.CustomerId = dgClientesPort.DataKeys(Row.RowIndex).Values("CustomerId")
                    oCliEliminar.TipoDocumentoIden = dgClientesPort.DataKeys(Row.RowIndex).Values("TipoDocumentoIden")
                    oCliEliminar.NroDocumentoIden = IIf(Row.Cells(5).Text = "&nbsp;", "", Row.Cells(5).Text)
                    oCliEliminar.NroLinea = IIf(Row.Cells(6).Text = "&nbsp;", "", Row.Cells(6).Text)
                    oCliEliminar.TipoPort = IIf(dgClientesPort.DataKeys(Row.RowIndex).Values("TipoPort") = "2", "PORTIN", "PORTOUT")
                    oCliEliminar.Estado = "0"

                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "CustomerId", oCliEliminar.CustomerId))
                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "TipoDocumentoIden", oCliEliminar.TipoDocumentoIden))
                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "NroDocumentoIden", oCliEliminar.NroDocumentoIden))
                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "NroLinea", oCliEliminar.NroLinea))
                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "TipoPort", oCliEliminar.TipoPort))
                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "Estado", oCliEliminar.Estado))

                    objPortabilidad.ActualizarEstadoCliente(oCliEliminar, Session("LOGIN"), strCodeRespuesta, strMsgRespuestas)

                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "Método", "strCodeRespuesta", strCodeRespuesta))
                    log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "Método", "strMsgRespuestas", strMsgRespuestas))


                    If (strCodeRespuesta <> "0") Then
                        Cont_Error = Cont_Error + 1
                    Else
                        Cont_Exito = Cont_Exito + 1
                    End If
                End If
            Next

            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnGrabar_Click", "Cont_Exito", Cont_Exito))
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnGrabar_Click", "Cont_Error", Cont_Error))

            If Cont_Checked = 0 Then
                SIOP.Utils.mensaje(Me, "Seleccione al menos un registro para eliminar")
                Return
            End If

            If (Cont_Error = 0) Then
                SIOP.Utils.mensaje(Me, "Proceso Ejecutado Correctamente")
            Else
                SIOP.Utils.mensaje(Me, String.Format("No fueron eliminados {0} Registro(s)", Cont_Error))
            End If

            CargarClientes(txtDesde.Text, txtHasta.Text)

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "Fin Eliminar CLientes Portados"))

        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnEliminar_Click", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try


    End Sub

    Protected Sub LimpiarControles()
        Try
            chkPortIn.Checked = False
            chkPortOut.Checked = False
            chkSinReclamos.Checked = False
            chkSinServActivos.Checked = False
            txtDesde.Text = DateTime.Today.ToShortDateString()
            txtHasta.Text = DateTime.Today.ToShortDateString()
            txtMin.Text = String.Empty
            txtMax.Text = String.Empty
            txtNumDocIdentidad.Text = String.Empty
            txtLinea.Text = String.Empty
            ddlTipoDocIdentidad.SelectedIndex = 0
            ddlTipoEstado.SelectedIndex = 0
            ddlTipoOperador.SelectedIndex = 0

            Session("_#wfrmCLientesPOrtados") = Nothing
            dgClientesPort.DataSource = Nothing
            dgClientesPort.DataBind()

        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "LimpiarControles", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try

    End Sub

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click
        Try

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "btnExportar_Click", "Inicio Exportar"))

            Ls_CLientesPort = New List(Of clbeClientePortado)
            Ls_CLientesPort = Session("_#wfrmCLientesPOrtados")

            If Not Ls_CLientesPort Is Nothing Then
                log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnExportar_Click", "Ls_CLientesPort.Count", Ls_CLientesPort.Count))
                If Ls_CLientesPort.Count > 0 Then
                    GenerarExcel()
                Else
                    SIOP.Utils.mensaje(Me, "No existen registros para exportar")
                End If
            Else
                SIOP.Utils.mensaje(Me, "No existen registros para exportar")
            End If

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "btnExportar_Click", "Fin Exportar"))
        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnExportar_Click", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Private Sub GenerarExcel()

        CadReporte = New StringBuilder
        CadReporte.Append(GenerarCadReporte())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, Session("LOGIN") & "_" & DateTime.Now.ToShortDateString() & "_" & "Reporte de Clientes Port")

    End Sub

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder

        Try
            lResult.Append("<TABLE>")
            lResult.Append("<TR>")
            lResult.Append("<TD colspan='12' style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            lResult.Append("CONSULTA DE CLIENTES PORTADOS")
            lResult.Append("</TD>")
            lResult.Append("</TR>")

            lResult.Append("<TR><TD colspan='12'></TD></TR>")


            REM ----------------------
            lResult.Append("<TABLE border='1px'>")
            lResult.Append("<TR>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Customer ID</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cliente</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Tipo Doc. Iden.</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nro Doc. Iden.</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nro Linea</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Tipo Portabilidad</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Operador Receptor</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Recibo ID</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Deuda</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha Portabilidad</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha Desac. Linea</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Estado</TD>")


            lResult.Append("</TR>")

            Ls_CLientesPort = New List(Of clbeClientePortado)

           
            Ls_CLientesPort = Session("_#wfrmCLientesPOrtados")



            For Each Rpt As clbeClientePortado In Ls_CLientesPort
                lResult.Append("<tr>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CustomerId & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.Cliente & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.TipoDocumentoDesc & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.NroDocumentoIden & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.NroLinea & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.TipoPort & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.OperadorReceptorDesc & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.Recibo & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.Deuda & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.FechaPortabilidad & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.FechaDesacLinea & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.EstadoDesc & "</td>")

                lResult.Append("</tr>")
            Next

            lResult.Append("</TABLE>")

            Return lResult.ToString

        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "GenerarCadReporte", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            Return ""

        End Try


    End Function


    Protected Sub btnSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSalir.Click
        Response.Redirect("~/redirect.aspx?action=I")
    End Sub
End Class