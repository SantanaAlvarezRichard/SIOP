Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net

Public Class wfrmReporteAuditoria
    Inherits System.Web.UI.Page
    Private Const ListaReporte As String = "ListaAuditoria"
    'Private ListaErrorExport As List(Of String)
    Private CadReporte As StringBuilder = Nothing
    Private webBase As WebBase = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmAnulacionPago))
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If
        If IsPostBack Then Return
        ListarFiltroEstado()
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

    End Sub

    Private Sub ListarFiltroEstado()
        Try
            ddlFiltroEstado.Items.Clear()
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar todos los estados."))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los ingresados"))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los anulados"))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los intentos de ingreso"))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los intentos de anulación"))
            ddlFiltroEstado.Items.Insert(0, New ListItem("...Seleccione un filtro segun el estado", 0))
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarFiltroEstado", ex.Message.ToString))
        End Try
    End Sub

    Private Function validaFecha(ByVal fecha As String)
        Dim band As Boolean
        Dim fechaValida As Date
        Try
            fechaValida = Convert.ToDateTime(fecha)
            band = True
        Catch ex As Exception
            band = False
        End Try

        Return band
    End Function

    Public Sub Buscar()
        Dim objAuditoria As New clbcInOut()
        Dim ListaAuditoria As List(Of clbeInOut) = New List(Of clbeInOut)
        Dim fechaInicio As Date
        Dim fechaFinal As Date
        Dim user As String
        Dim filtro As Integer
        fechaInicio = txtFecInicio.Text
        fechaFinal = txtFecFin.Text
        user = txtUsuario.Text.ToUpper.Trim
        If user = "" Then
            user = "0"
        End If
        filtro = ddlFiltroEstado.SelectedIndex

        If validaFecha(txtFecInicio.Text) = True And (validaFecha(txtFecFin.Text) = True Or txtFecFin.Text = "") = True Then
            ListaAuditoria = objAuditoria.ReporteAuditoria(fechaInicio, fechaFinal, user, filtro)
            If ListaAuditoria.Count > 0 Then
                Session("ListaAuditoria") = ListaAuditoria
                dgLista.DataSource = ListaAuditoria
                dgLista.DataBind()
                btnProcesar.Enabled = True
                panelGrilla.Visible = True
                lblMensaje.Text = ""
            Else
                lblMensaje.Text = "No existen datos para mostrar con los criterios de busqueda ingresados."
                dgLista.DataSource = Nothing
                dgLista.DataBind()
                btnProcesar.Enabled = False
                panelGrilla.Visible = False

            End If

        Else
            lblMensaje.Text = "La fecha ingresada no es una fecha valida."
            dgLista.DataSource = Nothing
            dgLista.DataBind()
            btnProcesar.Enabled = False
            panelGrilla.Visible = False
        End If
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Buscar()

        webBase.SaveAudit("ConsultaReporteAuditoria", "Consultar reporte Auditoria") 'IDEA-141929 RU01
    End Sub

    Private Sub PopCalendar2_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PopCalendar2.SelectionChanged
        Dim fechaInicio As Date
        Dim fechaFinal As Date
        fechaInicio = txtFecInicio.Text
        fechaFinal = txtFecFin.Text
        If validaFecha(fechaInicio) And validaFecha(fechaFinal) Then
            btnBuscar.Enabled = True
        Else
            btnBuscar.Enabled = False
        End If
    End Sub

    Private Sub ExportarPagina()
        Dim vTelefono, vMonto As String
        vTelefono = String.Empty
        vMonto = String.Empty
        webBase = New WebBase
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarCadReporte())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ReporteAuditoria-" & CStr(Now))

            webBase.registrarAuditoria("gConstkeyRecaudacionReporteAuditoria", "Se realizó la exportacion del reporte de auditoria.", vTelefono, vMonto)

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            '.Error(Utils.RetornarCadenaLog4Net("EstadoCuenta_Exportar", ex.Message.ToString))
        End Try
    End Sub

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnProcesar.Click
        ExportarPagina()
    End Sub

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder
        Dim ListaErr As List(Of clbeInOut) = New List(Of clbeInOut)

        ListaErr = Session(ListaReporte)

        With lResult

            .Append("<TABLE border='1px'>")
            .Append("<TR>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo_Cliente</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Numero_Celular</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cliente</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Servicio</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Canal_Recaudo</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Mensaje</TD>" & vbCrLf)
            .Append("</TR>")

            For Each i As clbeInOut In ListaErr

                .Append("<TR>" & vbCrLf)

                .Append("<TD style='mso-number-format: \@' align=center>" & i.Usuanu & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.EstadoDesc & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.CodCli & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.Celular & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.Monto & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.NomCli & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.DescServicio & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.NomFuente & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.MsgError & "</TD>")

                .Append("</TR>" & vbCrLf)
          
            Next

            .Append("</TABLE>")

        End With

        Return lResult.ToString

    End Function

#Region "--- PAGINACION ---"
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.SourceData(Me.dgLista, Session(ListaReporte))

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.Inicialize(Me.dgLista, Session(ListaReporte))

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgLista.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.DescriptionPager(Me.dgLista, Session(ListaReporte))

    End Sub
#End Region
End Class