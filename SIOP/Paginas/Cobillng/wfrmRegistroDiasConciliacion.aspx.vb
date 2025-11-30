Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Partial Class wfrmRegistroDiasConciliacion

    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadParametros As String = String.Empty
    Private Ls_Clientes As List(Of clbeCliente) = Nothing
    Private Fila As Int32 = 0
    Private Numeral As Int32 = 0
    Private RowCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
    Private RowLabel As System.Web.UI.WebControls.Label = Nothing
    Private Contador As Integer = 0
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmRegistroDiasConciliacion))
    Private MsgScript As String = String.Empty
    Private SeEjecuto As Boolean = False
    Private CadReporte As StringBuilder = Nothing
    Private l_Parametros As List(Of String) = Nothing
    Private Property p_Consulta() As Object
        Get
            Return Session("_#wfrmRegistroDiasConciliacion")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmRegistroDiasConciliacion") = value
        End Set
    End Property
    Private Property p_Parametros() As Object
        Get
            Return Session("_#parametros")
        End Get
        Set(ByVal value As Object)
            Session("_#parametros") = value
        End Set
    End Property
#End Region

#Region "--- Eventos ---"

    Protected Sub Evento_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then Return

        SIOP.Utils.LimpiarSessionesLocales()

    End Sub
    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvDiasConciliacion.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call VisualizarChecked()
        Call Me.PagerGrid.DescriptionPager(Me.gvDiasConciliacion, p_Consulta)

    End Sub
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.SourceData(Me.gvDiasConciliacion, p_Consulta)

    End Sub
    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.Inicialize(Me.gvDiasConciliacion, p_Consulta)

    End Sub
    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Me.sm.RegisterPostBackControl(Me.btnExportar)

    End Sub
    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
                                btnBuscar.Click, btnExportar.Click, btnGrabar.Click, btnLimpiar.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnBuscar Then
            Call Me.LLamarBotonBuscar()
        ElseIf sender Is btnExportar Then
            Call Me.LLamarBotonExportar()
        ElseIf sender Is btnGrabar Then
            Call Me.LLamarBotonGrabar()
        ElseIf sender Is btnLimpiar Then
            Call Me.Limpiar()
        End If

    End Sub

#End Region

#Region "--- Metodos ---"

    Private Sub GenerarExcel()

        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarCadReporte())
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionExportarConciliacion", "Exportar Conciliacion Bancaria")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "CalendarioConciliacion")
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("RegistroDiasConciliacion_Exportar", ex.Message.ToString))
        End Try

    End Sub
    Private Sub VisualizarChecked()

        Dim MyCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
        Dim MyLabel As System.Web.UI.WebControls.Label = Nothing

        For Each Row As GridViewRow In Me.gvDiasConciliacion.Rows

            MyCheckBox = CType(Row.FindControl("ckbsec"), System.Web.UI.WebControls.CheckBox)
            MyLabel = CType(Row.FindControl("lblfechaConciliacion"), System.Web.UI.WebControls.Label)

            If MyCheckBox Is Nothing OrElse MyLabel Is Nothing Then
                Continue For
            End If

            If IsDate(MyLabel.Text) Then
                MyCheckBox.Visible = Boolean.FalseString
            Else
                MyCheckBox.Visible = Boolean.TrueString
            End If

        Next

    End Sub
    Private Sub Buscar(Optional ByVal _fechaInicio As String = "", Optional ByVal _fechaFinal As String = "")

        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Ls_Clientes = New List(Of clbeCliente)

        Entidad.Clientes.action = 1
        Entidad.Clientes.fechaInicio = IIf(String.IsNullOrEmpty(_fechaInicio), Me.txtFecDesde.Text, _fechaInicio)
        Entidad.Clientes.fechaFinal = IIf(String.IsNullOrEmpty(_fechaFinal), Me.txtFecHasta.Text, _fechaFinal)
        StrCadParametros = String.Concat("action = ", Entidad.Clientes.action, ", fechaInicio = ", Entidad.Clientes.fechaInicio, ", fechafinal = ", Entidad.Clientes.fechaFinal)
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("RegistroDiasConciliacion_Buscar", StrCadParametros)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Clientes = Negocio.EstadoCuenta.consultarRegistroConciliacion(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionBuscarConciliacion", String.Concat("Consultar Registros Conciliacion : ", StrCadParametros))
        
        WebBase.SaveAudit("TrxCalendarioConciliacion", String.Format("Consultar Registros Conciliacion : {0}", StrCadParametros)) 'IDEA-141929 RU01

        If Not SeEjecuto Then
            If String.IsNullOrEmpty(_fechaInicio) OrElse String.IsNullOrEmpty(_fechaFinal) Then
                MsgScript = String.Empty
                If Entidad.Clientes.respuesta <> 0 Then
                    MsgScript = Entidad.Clientes.msgError
                ElseIf Ls_Clientes Is Nothing OrElse Ls_Clientes.Count = 0 Then
                    MsgScript = "¡ No se encontraron Datos ... !"
                End If
                If Not String.IsNullOrEmpty(MsgScript) Then
                    SIOP.Utils.mensaje(Me, MsgScript)
                End If
            End If
        End If

        l_Parametros = New List(Of String)

        l_Parametros.Add(Me.txtFecDesde.Text)
        l_Parametros.Add(Me.txtFecHasta.Text)

        p_Parametros = l_Parametros

        If Not (Ls_Clientes Is Nothing OrElse Ls_Clientes.Count = 0) Then
            Call Me.OrdenarPrevio(Ls_Clientes)
        End If

        p_Consulta = Ls_Clientes

        Call Me.CargarConciliacion()

    End Sub
    Private Sub OrdenarPrevio(ByRef Rpt As List(Of clbeCliente))


        Dim lSort As System.Collections.Generic.IEnumerable(Of clbeCliente)

        lSort = From Tabla In Rpt Order By CDate(Tabla.fechaRegistro) Ascending

        Rpt = lSort.ToList


    End Sub
    Private Sub CargarConciliacion()

        Ls_Clientes = New List(Of clbeCliente)
        Ls_Clientes = p_Consulta

        Me.gvDiasConciliacion.DataSource = Ls_Clientes
        Me.gvDiasConciliacion.DataBind()

    End Sub
    Private Sub Limpiar()

        txtFecDesde.Text = String.Empty
        txtFecHasta.Text = String.Empty
        p_Consulta = Nothing
        p_Parametros = Nothing
        gvDiasConciliacion.DataSource = p_Consulta
        gvDiasConciliacion.DataBind()

    End Sub
    Private Sub Grabar()

        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta

        Entidad.Clientes.action = 2
        Entidad.Clientes.usuario = Session("LOGIN")
        Entidad.Clientes.diasAprobacion = Me.SeleccionDias()
        StrCadParametros = String.Concat("action = ", Entidad.Clientes.action, ", diasAprobacion = ", Entidad.Clientes.diasAprobacion, ", usuario = ", Entidad.Clientes.usuario)
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("RegistroDiasConciliacion_Grabar", String.Concat("action = ", Entidad.Clientes.action, ", diasAprobacion = ", Entidad.Clientes.diasAprobacion, ", usuario = ", Entidad.Clientes.usuario))

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Entidad.Clientes = Negocio.EstadoCuenta.registrarConciliacion(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionActConciliacion", String.Concat("Grabar conciliacion bancaria : ", StrCadParametros))

        WebBase.SaveAudit("TrxCalendarioConciliacion", String.Format("Grabar conciliacion bancaria : {0}", StrCadParametros)) 'IDEA-141929 RU01

        If Entidad.Clientes.respuesta <> 0 Then
            SeEjecuto = Boolean.FalseString
            MsgScript = Entidad.Clientes.msgError
        Else
            SeEjecuto = Boolean.TrueString
            Call Me.Buscar(Session("wfrmRegistroDiasConciliacion_fechaInicio"), Session("wfrmRegistroDiasConciliacion_fechaFinal"))
            MsgScript = "Se grabo correctamente"
        End If

        SIOP.Utils.mensaje(Me, MsgScript)

    End Sub
    Private Sub LLamarBotonGrabar()

        If String.Compare(Me.hddValidacion.Value, "GRABAR") <> 0 Then Return

        Try
            Call Me.Grabar()
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("RegistroDiasConciliacion_Grabar", ex.Message.ToString))
        End Try

    End Sub
    Private Sub LLamarBotonBuscar()

        If String.Compare(Me.hddValidacion.Value, "BUSCAR") <> 0 Then Return

        Try
            Call Me.Buscar()
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("RegistroDiasConciliacion_Buscar", ex.Message.ToString))
        End Try

    End Sub
    Private Sub LLamarBotonExportar()

        If String.Compare(Me.hddValidacion.Value, "EXPORTAR") <> 0 Then Return

        Ls_Clientes = New List(Of clbeCliente)
        Ls_Clientes = p_Consulta

        If Ls_Clientes Is Nothing OrElse Ls_Clientes.Count = 0 Then
            SIOP.Utils.mensaje(Me, "Session caducada")
        End If

        Call Me.GenerarExcel()

    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder

        lResult.Append("<TABLE>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='6' style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
        lResult.Append("Calendario de conciliación - Recaudación OLD")
        lResult.Append("</TD>")
        lResult.Append("</TR>")

        lResult.Append("<TR>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='2'>")
        lResult.Append("Rango de Fechas :")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='4' style='font-weight: bold'>")
        lResult.Append(String.Concat(p_Parametros.Item(0), " - ", p_Parametros.Item(1)))
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='6'>")
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("</TABLE>")

        lResult.Append("<TABLE border='1px'>")
        REM ----------------------
        lResult.Append("<TR>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro.</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha Registro</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha Aprobación</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
        lResult.Append("</TR>")

        Dim i As Integer = 1

        For Each Rpt As clbeCliente In Ls_Clientes
            Rpt.item = i
            lResult.Append("<tr>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.item & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaRegistro & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaAprobacion & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.usuario & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.montoTotal & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.status & "</td>")
            lResult.Append("</tr>")
            i += 1
        Next

        lResult.Append("</TABLE>")

        Return lResult.ToString

    End Function
    Private Function SeleccionDias() As String

        SeleccionDias = String.Empty
        Contador = 0
        Dim Fecha As String = String.Empty

        For Each Row As GridViewRow In Me.gvDiasConciliacion.Rows
            RowCheckBox = Row.FindControl("ckbsec")
            If RowCheckBox IsNot Nothing AndAlso RowCheckBox.Checked Then
                RowLabel = Row.FindControl("lblfechaPago")
                If RowLabel Is Nothing Then Continue For
                Contador += 1
                Fecha = String.Empty
                Fecha = CambiarFormatoFecha(RowLabel.Text)
                If Not String.IsNullOrEmpty(Fecha) Then
                    SeleccionDias &= String.Concat(Fecha, ";")
                End If
            End If
        Next

        If Contador <> 0 Then SeleccionDias &= "#;"

        Return SeleccionDias

    End Function
    Private Function ValidarSeleccion() As Boolean

        Dim lResult As Boolean = Boolean.FalseString
        MsgScript = String.Empty
        If gvDiasConciliacion Is Nothing OrElse Me.gvDiasConciliacion.Rows Is Nothing Then
            MsgScript = "Error : Debe tener registros para la conciliación"
            GoTo Salir
        End If
        For Each Row As GridViewRow In Me.gvDiasConciliacion.Rows
            RowCheckBox = Row.FindControl("ckbsec")
            If RowCheckBox IsNot Nothing AndAlso RowCheckBox.Checked Then
                lResult = Boolean.TrueString : GoTo Salir
            End If
        Next
        If Not lResult Then
            MsgScript = "Error : Debe seleccionar al menos 1 fecha para la conciliación"
        End If
Salir:
        SIOP.Utils.mensaje(Me, MsgScript)
        Return lResult

    End Function
    Private Function CambiarFormatoFecha(ByVal Rpt As String) As String

        Dim lResult As String = String.Empty
        Dim Fecha As Date = Now
        Dim Anho As String = String.Empty
        Dim Mes As String = String.Empty
        Dim Dia As String = String.Empty

        If Not IsDate(Rpt) Then
            GoTo Salir
        Else
            Fecha = CDate(Rpt)
        End If

        Anho = CStr(Microsoft.VisualBasic.DateAndTime.Year(Fecha))
        Mes = CStr(Microsoft.VisualBasic.DateAndTime.Month(Fecha))
        Dia = CStr(Microsoft.VisualBasic.DateAndTime.Day(Fecha))

        Mes = IIf(Mes.Length = 1, String.Concat("0", Mes), Mes)
        Dia = IIf(Dia.Length = 1, String.Concat("0", Dia), Dia)

        lResult = String.Concat(Anho, Mes, Dia)

Salir:
        Return lResult

    End Function

#End Region

  
End Class
