Imports Claro.SIOP.Entidades
Imports log4net

Public Class wfrmDetalleProcesoPort
    Inherits System.Web.UI.Page

    Private Ls_CLientesPort As List(Of clbeClientePortado) = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmDetalleProcesoPort))
    Private CadReporte As StringBuilder = Nothing

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            ltrmensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
        Else
            If Not IsPostBack() Then
                CargarDetalle()
            Else
                Me.sm.RegisterPostBackControl(Me.btnExportar)
            End If
        End If
  

    End Sub
    Private Sub CargarDetalle()
        Ls_CLientesPort = New List(Of clbeClientePortado)
        Try

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "CargarDetalle", "Inicio Cargar Detalle"))
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarDetalle", "Request.QueryString(tipo)", Request.QueryString("tipo")))
            If Request.QueryString("tipo") = "Exitoso" Then

                Ls_CLientesPort = Session("_#wfrmPortExitoso")

            Else
                Ls_CLientesPort = Session("_#wfrmPortError")

            End If


            If Not Ls_CLientesPort Is Nothing Then
                log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarDetalle", "Ls_CLientesPort.Count", Ls_CLientesPort.Count))
                If Ls_CLientesPort.Count = 0 Then
                    btnExportar.Visible = False
                End If
            Else
                btnExportar.Visible = False
            End If

            dgResultProceso.DataSource = Ls_CLientesPort
            dgResultProceso.DataBind()

            log.Info(String.Format("[{0}] - [{1}] - [{2}]", CStr(Session("CadenaAleatoria")), "CargarDetalle", "Fin Cargar Detalle"))

        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "CargarDetalle", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try

    End Sub
    Private Sub GenerarExcel()

        CadReporte = New StringBuilder
        CadReporte.Append(GenerarCadReporte())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, Session("LOGIN") & "_" & DateTime.Now.ToShortDateString() & "_" & "Reporte de Clientes Port_" & Request.QueryString("tipo"))

    End Sub

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder

        Try
            lResult.Append("<TABLE>")
            lResult.Append("<TR>")
            lResult.Append("<TD colspan='3' style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            lResult.Append("Reporte de Clientes - Portabilidad")
            lResult.Append("</TD>")
            lResult.Append("</TR>")

            lResult.Append("<TR><TD colspan='3'></TD></TR>")


            REM ----------------------
            lResult.Append("<TABLE border='1px'>")
            lResult.Append("<TR>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer ID</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nro Linea</TD>")
            lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Motivo</TD>")



            lResult.Append("</TR>")

            Ls_CLientesPort = New List(Of clbeClientePortado)

            If Request.QueryString("tipo") = "Exitoso" Then

                Ls_CLientesPort = Session("_#wfrmPortExitoso")

            Else
                Ls_CLientesPort = Session("_#wfrmPortError")

            End If

            For Each Rpt As clbeClientePortado In Ls_CLientesPort
                lResult.Append("<tr>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CustomerId & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.NroLinea & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.DescEstadoError & "</td>")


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

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click
        Try
            Ls_CLientesPort = New List(Of clbeClientePortado)

            If Request.QueryString("tipo") = "Exitoso" Then

                Ls_CLientesPort = Session("_#wfrmPortExitoso")

            Else
                Ls_CLientesPort = Session("_#wfrmPortError")

            End If
            If Not Ls_CLientesPort Is Nothing Then
                If Ls_CLientesPort.Count > 0 Then
                    GenerarExcel()
                Else
                    SIOP.Utils.mensaje(Me, "No existen registros para exportar")
                End If
            Else
                SIOP.Utils.mensaje(Me, "No existen registros para exportar")
            End If
        Catch ex As Exception
            log.Info(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "btnExportar_Click", "Error", ex.Message.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try


    End Sub

End Class