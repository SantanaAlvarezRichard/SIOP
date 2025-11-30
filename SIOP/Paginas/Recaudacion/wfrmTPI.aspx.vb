Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net

Public Class wfrmTPI
    Inherits System.Web.UI.Page
    Private Const ListaReporte As String = "ListaTPI"
    Private ListaErrorExport As List(Of String)
    Private CadReporte As StringBuilder = Nothing
    Private webBase As WebBase = Nothing
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If
        If IsPostBack Then Return
        ListarTipoBusqueda()
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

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
        Dim objTPI As New clbcInOut()
        Dim ListaTPI As List(Of clbeInOut) = New List(Of clbeInOut)
        Dim fechaInicio As Date
        Dim fechaFinal As Date
        Dim tipobusqueda As Integer
        fechaInicio = txtFecInicio.Text
        fechaFinal = txtFecFin.Text
        tipobusqueda = ddlTipoBusqueda.SelectedIndex

        If validaFecha(txtFecInicio.Text) = True And (validaFecha(txtFecFin.Text) = True Or txtFecFin.Text = "") = True Then
            ListaTPI = objTPI.ReporteTPI(fechaInicio, fechaFinal, tipobusqueda)
            If ListaTPI.Count > 0 Then
                Session("ListaTPI") = ListaTPI
                dgLista.DataSource = ListaTPI
                dgLista.DataBind()
                btnProcesar.Enabled = True
                panelGrilla.Visible = True
            Else
                lblMensaje.Text = "No existen datos para mostrar con los criterios de búsqueda ingresados."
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
        lblMensaje.Text = Nothing
        lblMensajeAnulacion.Text = Nothing
        Buscar()

        webBase.SaveAudit("ConsultaReporteTPI", "Consultar Reporte TPI") 'IDEA-141929 RU01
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

    Private Sub ListarTipoBusqueda()
        Try
            ddlTipoBusqueda.Items.Clear()
            ddlTipoBusqueda.Items.Add(New ListItem("Por Fecha de Emisión."))
            ddlTipoBusqueda.Items.Add(New ListItem("Por Fecha de Pago."))
            ddlTipoBusqueda.Items.Insert(0, New ListItem("...Seleccione un tipo", 0))
            ddlTipoBusqueda.SelectedIndex = 2
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub
    
    Private Sub ExportarPagina()
        Dim vTelefono, vMonto As String
        vTelefono = String.Empty
        vMonto = String.Empty
        WebBase = New WebBase
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarCadReporte())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ReporteTPI-" & CStr(Now))

            webBase.registrarAuditoria("gConstkeyRecaudacionReporteTPI", "Se realizó la exportacion del reporte de TPI.", vTelefono, vMonto)

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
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
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >IDCON</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >SERIE_RECIBO_GENERAL</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >CORRELATIVO_RECIBO_GENERAL</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >RECIBO_HRE</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >FECHA_EMISION</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >IMPORTE_DE_PAGO</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >FECHA_PAGO</TD>" & vbCrLf)
            .Append("</TR>")

            For Each i As clbeInOut In ListaErr

                .Append("<TR>" & vbCrLf)

                .Append("<TD align=center>" & i.IdCor & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.SerSut & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.NroDocumento & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.Recibo & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.xFechaEmision & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.Monto & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.FecPago & "</TD>")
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