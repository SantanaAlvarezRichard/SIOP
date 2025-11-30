Imports log4net
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Entidades.CreacionOCCs
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Common


Public Class wfrmDetalleCreacionOCCs
    Inherits System.Web.UI.Page

    Private Ls_Ajustes As List(Of clbeCreacionOCCDet) = Nothing
    Private l_Parametros As List(Of clbeCreacionOCCDet) = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmDetalleCreacionOCCs))
    Private CadReporte As StringBuilder = Nothing
    Private ListaRegistros As New List(Of clbeOCC)
    Private ListaProcesos As New List(Of clbeCreacionOCCCab)
    Private ListaProcesosDet As New List(Of clbeCreacionOCCDet)


    Public Property p_ListAjuste() As Object
        Get
            Return Session("_#wfrmDetalleAjuste")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmDetalleAjuste") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If


        If Page.IsPostBack = False Then
            cargarDetalle()
        End If

        If Not IsPostBack Then

        Else
            Dim accion As String = hfAccion.Value
            hfAccion.Value = "A"
            Select Case accion
                Case "E"
                    Exportar_Archivo()
                Case "R"
                    cargarDetalle()
            End Select
        End If
    End Sub
    Private Sub cargarDetalle()
        Try
            Dim codProceso As Integer
            codProceso = Integer.Parse(Request.QueryString("id").ToString())
            hfCodProceso.Value = codProceso

            Dim oProcesos As New clbcCreacionOCC()
            ListaProcesos = New List(Of clbeCreacionOCCCab)
            ListaProcesosDet = New List(Of clbeCreacionOCCDet)


            Dim tipoOCC As String
            Dim fechaDesde As DateTime?
            Dim FechaHasta As DateTime?
            Dim idProceso As Int32? = codProceso
            Dim codError As String
            Dim Mensaje As String

            ListaProcesos = oProcesos.ObtenerProcesosOCCs(idProceso, tipoOCC, fechaDesde, FechaHasta, codError, Mensaje)

            If ListaProcesos.Count > 0 Then

                lblCodProceso.Text = ListaProcesos.SingleOrDefault().idproceso
                lblArchivo.Text = ListaProcesos.SingleOrDefault().nombre_archivo
                lblEstado.Text = ListaProcesos.SingleOrDefault().estado
                lblTipoOCC.Text = ListaProcesos.SingleOrDefault().tipo_occ
                lblNumRegistros.Text = ListaProcesos.SingleOrDefault().nro_registros
                lblNumRegistrosOk.Text = ListaProcesos.SingleOrDefault().registrosOk
                lblNumRegistrosError.Text = ListaProcesos.SingleOrDefault().registrosError
                lblFecha.Text = ListaProcesos.SingleOrDefault().fechaProceso
                lblUsuario.Text = ListaProcesos.SingleOrDefault().usuario

            End If

            ListaProcesosDet = oProcesos.ObtenerOCCs(idProceso)

            WebBase.SaveAudit("ConsultaCreacionOCCs", "Consultar detalle de proceso OCCs") 'IDEA-141929 RU01

            p_ListAjuste = ListaProcesosDet
            txtTotalRegistros.Text = ListaProcesosDet.Count
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio de Carga de Detalle de Proceso OCC. Código Proceso : " & codProceso)))
            If ListaProcesosDet.Count > 0 Then
                panelGrilla.Visible = True
                btnExportar.Visible = True
                PagerGridResultados.Visible = True
                txtTotalRegistros.Visible = True
                gvDetalle.DataSource = ListaProcesosDet
                gvDetalle.DataBind()
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Se muestran los Resultados encontrados.")))
            Else
                lblMensaje.Text = "No hay resultados para mostrar"
                PagerGridResultados.Visible = False
                txtTotalRegistros.Visible = False
                gvDetalle.DataSource = Nothing
                btnExportar.Visible = False
                gvDetalle.DataBind()
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - No se encontro resultados para el Código de Proceso consultado.")))
            End If

        Catch ex As Exception

        End Try
    End Sub


    Private Sub Exportar_Archivo()
        l_Parametros = New List(Of clbeCreacionOCCDet)
        l_Parametros = p_ListAjuste

        If p_ListAjuste Is Nothing Then
            noAjax.alert(Me, "Session caducada")
        Else
            Call Me.GenerarExcel()
        End If
    End Sub

    Private Sub GenerarExcel()
        Try
            CadReporte = New StringBuilder
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Generar Excel - Detalle de Proceso Ajuste ")))
            CadReporte.Append(GenerarReporte())
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Generación Excel - Detalle de Proceso Ajuste")))
            Exportar.Excel(Me, CadReporte.ToString, "DetalleAjuste")
        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error en Generacion del Excel - Detalle de Proceso Ajuste. Error: ", ex.Message)))
            Utils.mensaje(Me, "Ocurrió un problema en la generaciòn del Excel. Revisar el log")
        End Try
    End Sub

    Private Function GenerarReporte() As String


        Dim lResult As New StringBuilder

        Dim Lista As List(Of clbeCreacionOCCDet)
        Lista = p_ListAjuste

        Try


            With lResult.Append("<TABLE>")
                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
                .Append("REPORTE DE LISTADO DE DETALLE DE PROCESO DE OCC")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Código de Proceso :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.lblCodProceso.Text)
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Nombre Archivo:")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.lblArchivo.Text)
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Tipo OCC :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.lblTipoOCC.Text)
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Estado :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.lblEstado.Text)
                .Append("</TD>")
                .Append("</TR>")

             
                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Numero de Registros :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.lblNumRegistros.Text)
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")
                .Append("</TABLE>")

                .Append("<TABLE border='1px'>")

                .Append("<TR>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cod. Proceso</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Cuenta</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Carga</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Periodo</TD>")
                .Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Comentario</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Origen</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Observacion</TD>")

                .Append("</TR>")

                With Lista
                    For c As Integer = 0 To .Count - 1
                        lResult.Append("<tr>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).occcn_id & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).Cuenta & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).fecha_carga & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).periodo & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).monto & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).comentario & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).origen & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).estadoDes & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).observacion & "</td>")
                        lResult.Append("</tr>")
                    Next
                End With

                .Append("</TABLE>")
            End With
        Catch ex As Exception

        End Try

        Return lResult.ToString
    End Function

#Region "Paginación"
    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles gvDetalle.DataBound
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is gvDetalle Then
            Call Me.PagerGridResultados.DescriptionPager(Me.gvDetalle, p_ListAjuste)
        End If
    End Sub
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridResultados.ChangePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGridResultados Then
            Call Me.PagerGridResultados.SourceData(Me.gvDetalle, p_ListAjuste)
        End If
    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridResultados.InicializePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGridResultados Then
            Call Me.PagerGridResultados.Inicialize(Me.gvDetalle, p_ListAjuste)
        End If
    End Sub
#End Region

End Class