Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmReporteTotalesxMes
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmImportaPagoPPV))
    Private l_Parametros As List(Of clbeCliente) = Nothing
    Private CadReporte As StringBuilder = Nothing

    Private Property p_Reporte() As Object
        Get
            Return Session("consultaRedBloqueo")
        End Get
        Set(ByVal value As Object)
            Session("consultaRedBloqueo") = value
        End Set
    End Property
#End Region

#Region "--- Eventos ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            Inicializar()
        End If
        sm.RegisterPostBackControl(btnExportar)
    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender

        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)

    End Sub

    Protected Sub evento_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnExportar Then

            ExportarDatos()
        End If

    End Sub

#End Region

#Region "--- Metodos ---"

    Sub Inicializar()

    End Sub

    Private Sub ExportarDatos()

        If validarFormulario() = True Then

            p_Reporte = fc_ReporteTotalXMes()
            If p_Reporte Is Nothing Then
                noAjax.alert(Me, "No hay datos con los parametros indicados.")
            Else
                LLamarBotonExportar()
            End If

        End If

    End Sub

    Private Sub LLamarBotonExportar()

        l_Parametros = New List(Of clbeCliente)
        l_Parametros = p_Reporte

        If p_Reporte Is Nothing Then
            noAjax.alert(Me, "Session caducada")
        Else
            Call Me.GenerarExcel()
        End If

    End Sub

    Private Sub GenerarExcel()
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarReporte())
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyExportarReporteTotales", "Se exporto el reporte de totales por mes")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ImportarReporteTotalesxMes")
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ImportarReporteTotalesxMes_Exportar", ex.Message.ToString))
        End Try
    End Sub

#End Region

#Region "--- Funciones ---"

    Function validarFormulario() As Boolean
        validarFormulario = True

        If txtFecDesde.Text = String.Empty Or txtFecHasta.Text = String.Empty Then
            noAjax.alert(Me, "Debe ingresar ambas fechas")
            validarFormulario = False
            Exit Function
        End If

        If txtFecDesde.Text > txtFecHasta.Text Then
            noAjax.alert(Me, "La fecha inicial debe ser menor o igual a la fecha final")
            validarFormulario = False
            Exit Function
        End If

    End Function

    Private Function GenerarReporte() As String

        Dim sb As StringBuilder = New StringBuilder

        sb.Append("<table style='BORDER-RIGHT: #000000 thin solid; BORDER-TOP: #000000 thin solid; BORDER-LEFT: #000000 thin solid; BORDER-BOTTOM: #000000 thin solid' cellspacing='0' width=800 border=1>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 14px; color: darkblue; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=4 align=center style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "REPORTE DE TOTALES" & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 12px; color: Black; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=4 align=left style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "Fecha Inicio" & " : " & txtFecDesde.Text.ToString & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 12px; color: Black; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=4 align=left style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "Fecha Fin" & " : " & txtFecHasta.Text.ToString & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr>")
        sb.Append("<td colspan=4 style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>&nbsp;</td>")
        sb.Append("</tr>")
        sb.Append("<TR>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Item</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad Recaudadora</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Numero total de recargas</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Monto total en S/</TD>")
        sb.Append("</TR>")

        Dim Ls_Pagos As New List(Of clbeCliente)
        Ls_Pagos = p_Reporte

        Dim i As Integer = 0
        Dim valor As String = ""

        For Each objSolicitud As clbeCliente In Ls_Pagos
            sb.Append("<tr>")
            sb.Append("<td align=center>" & (i + 1) & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.CNENV_DESCRIPCION & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.TOTALOPERAC & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.MONTOTOTALPPV & "</td>")
            sb.Append("</tr>")

            i += 1
        Next

        sb.Append("</table>")
        Return sb.ToString

    End Function

    Private Function fc_ReporteTotalXMes() As List(Of clbeCliente)

        fc_ReporteTotalXMes = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultasCobranzas_TipoConsulta")
        Entidad.Clientes.fecinicio = txtFecDesde.Text
        Entidad.Clientes.fecfinal = txtFecHasta.Text
        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_ReporteTotalXMes = Negocio.Operador.ReporteTotalxMes(Entidad.Clientes)
        If fc_ReporteTotalXMes.Count = 0 Then
            Return Nothing
        Else
            Return fc_ReporteTotalXMes
        End If

    End Function

#End Region

End Class