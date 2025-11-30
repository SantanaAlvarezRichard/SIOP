Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.Collections
Imports System.Collections.Generic
Imports log4net
Imports System.Net
Imports System.Diagnostics.Contracts
Imports System.Configuration

Public Class wrfmReportePagosDoble
    Inherits System.Web.UI.Page

    Private Ls_PagosDobles As List(Of clbePagosDobles) = Nothing
    Private oPagosDobles As New clbcPagosDoblesMasivo()
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wrfmReportePagosDoble))
    Private CadReporte As StringBuilder = Nothing


    Protected Sub Evento_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Reporte de Pagos Doble - Usuario" & Session("LOGIN")))

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
            Return
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If IsPostBack Then
            Me.sm.RegisterPostBackControl(Me.btnExportar)
        Else
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio PageLoad() Reporte de Pagos Doble - Usuario" & Session("LOGIN")))
            Call Me.Inicializar()
        End If
    End Sub

    Private Sub Inicializar()

        Try
            Session("_#wfrmPagosDobles") = Nothing

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try


    End Sub


    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click

        log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnBuscar_Click() Reporte de Pagos Doble - Usuario" & Session("LOGIN")))
        Dim strFechaInicial, strFechaFinal As String
        Try
            strFechaInicial = txtFechaInicio.Text
            strFechaFinal = txtFechaFin.Text

            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnBuscar_Click() Reporte de Pagos Doble - Fecha Inicial" & strFechaInicial))
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnBuscar_Click() Reporte de Pagos Doble - Fecha Final" & strFechaFinal))

            CargarPagos(strFechaInicial, strFechaFinal)

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePagosDobles_btnBuscar_Click", ex.Message.ToString))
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
            Msj += "Fecha  de Inicio no debe ser mayor que Fecha y Hora \n"
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidaFechas() Reporte de Pagos Doble - Msj" & Msj))
            Return False
        End If
        log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidaFechas() Reporte de Pagos Doble - Diferencia Dias" & DateDiff(DateInterval.Day, FechaInicial, FechaFinal)))
        If DateDiff(DateInterval.Day, FechaInicial, FechaFinal) > ConfigurationManager.AppSettings("ConstDiasRangoPagosDobles") Then
            Msj += "El rango de fechas no debe exceder los " & ConfigurationManager.AppSettings("ConstDiasRangoPagosDobles") & " días  \n"
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidaFechas() Reporte de Pagos Doble - Msj" & Msj))
            Return False
        End If

        Return True
    End Function

    Private Sub CargarPagos(ByVal FechaInicial As String, ByVal FechaFinal As String)
        Try
            Dim strMensaje As String = String.Empty

            If ValidaFechas(FechaInicial, FechaFinal, strMensaje) Then

                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio CargarPagos() Reporte de Pagos Doble - Fecha Final" & Format(Convert.ToDateTime(FechaInicial), "yyyy/MM/dd")))
                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio CargarPagos() Reporte de Pagos Doble - Fecha Final" & Format(Convert.ToDateTime(FechaFinal), "yyyy/MM/dd")))

                Ls_PagosDobles = New List(Of clbePagosDobles)
                Ls_PagosDobles = oPagosDobles.consultarPagosDobles(Format(Convert.ToDateTime(FechaInicial), "yyyy/MM/dd"), Format(Convert.ToDateTime(FechaFinal), "yyyy/MM/dd"), ConfigurationManager.AppSettings("CodAplicacion"), ConfigurationManager.AppSettings("NombreAplicativo"))
                Session("_#wfrmPagosDobles") = Ls_PagosDobles

                If Not Ls_PagosDobles Is Nothing Then
                    log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio CargarPagos() Reporte de Pagos Doble - Ls_PagosDobles.Count" & Ls_PagosDobles.Count))
                    CargarGrilla()
                Else
                    Throw New Exception("Error al Obtener los Datos")
                End If
               

            Else
                SIOP.Utils.mensaje(Me, strMensaje)
            End If

        Catch Ex As Exception

            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePagosDobles_CargarPagos", Ex.Message.ToString))
            SIOP.Utils.mensaje(Me, Ex.Message.ToString())
        End Try

    End Sub
    Private Sub CargarGrilla()

        Try
            Ls_PagosDobles = New List(Of clbePagosDobles)
            Ls_PagosDobles = Session("_#wfrmPagosDobles")

            dgPagosDobles.DataSource = Ls_PagosDobles
            dgPagosDobles.DataBind()

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePagosDobles_CargarGrilla", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try

    End Sub

    Protected Sub dgPagosDobles_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgPagosDobles.PageIndexChanging

        dgPagosDobles.PageIndex = e.NewPageIndex
        CargarGrilla()

    End Sub
    Private Sub GenerarExcel()

        CadReporte = New StringBuilder
        CadReporte.Append(GenerarCadReporte())
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyExportarPagosDobles", "Exportar Reporte de Pagos Doble - NP")
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, Session("LOGIN") & "_" & DateTime.Now.ToShortDateString() & "_" & "Reporte de Pagos Doble")

    End Sub

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder

        Try
            lResult.Append("<TABLE>")
            lResult.Append("<TR>")
            lResult.Append("<TD colspan='4' style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            lResult.Append("Reporte de pagos Doble - NP")
            lResult.Append("</TD>")
            lResult.Append("</TR>")

            lResult.Append("<TR><TD colspan='4'></TD></TR>")

            lResult.Append("<TR>")
            lResult.Append("<TD colspan='4' style='mso-number-format: \@'  style='font-weight: bold;'>")
            lResult.Append("Desde : ")
            lResult.Append(txtFechaInicio.Text)
            lResult.Append("</TD>")
            lResult.Append("</TR>")


            lResult.Append("<TR>")
            lResult.Append("<TD colspan='4' style='mso-number-format: \@' style='font-weight: bold;'>")
            lResult.Append("Hasta : ")
            lResult.Append(txtFechaFin.Text)
            lResult.Append("</TD>")
            lResult.Append("</TR>")
            lResult.Append("<TR><TD colspan='4'></TD></TR>")
            lResult.Append("</TABLE>")
            REM ----------------------
            lResult.Append("<TABLE border='1px'>")
            lResult.Append("<TR>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código de Cuenta del Cliente</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha de Último pago realizado por débito</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Importe en Soles</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Importe en Dólares</TD>")


            lResult.Append("</TR>")

            Ls_PagosDobles = New List(Of clbePagosDobles)
            Ls_PagosDobles = Session("_#wfrmPagosDobles")

            For Each Rpt As clbePagosDobles In Ls_PagosDobles
                lResult.Append("<tr>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.Cuenta & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.FechaUltimoPago & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.ImporteSoles & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.ImporteDolares & "</td>")

                lResult.Append("</tr>")
            Next

            lResult.Append("</TABLE>")

            Return lResult.ToString

        Catch ex As Exception

            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePagosDobles_GenerarCadReporte", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            Return ""

        End Try
    

    End Function

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click
        Try
            Ls_PagosDobles = New List(Of clbePagosDobles)
            Ls_PagosDobles = Session("_#wfrmPagosDobles")
            If Not Ls_PagosDobles Is Nothing Then
                If Ls_PagosDobles.Count > 0 Then
                    GenerarExcel()
                Else
                    SIOP.Utils.mensaje(Me, "No existen registros para exportar")
                End If
            Else
                SIOP.Utils.mensaje(Me, "No existen registros para exportar")
            End If
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePagosDobles_btnExportar_Click", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
       

    End Sub

    Protected Sub btnSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSalir.Click
       Response.Redirect("~/redirect.aspx?action=I")
    End Sub
End Class