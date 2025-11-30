Imports log4net
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Entidades.CreacionOCCs
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Common

Public Class wfrmDetalle_ClientesPortados
    Inherits System.Web.UI.Page

    Private Ls_Procesos As List(Of clbeClientePortado) = Nothing
    Private l_Parametros As List(Of clbeClientePortado) = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmDetalle_ClientesPortados))
    Private CadReporte As StringBuilder = Nothing
    Private ListaProcesos As New List(Of clbeProcesoPorta)
    Private ListaProcesosDet As New List(Of clbeClientePortado)


    Public Property p_ListAjuste() As Object
        Get
            Return Session("_#wfrmProcesosPortaDet")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmProcesosPortaDet") = value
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

            Dim oProcesos As New clbcPortabilidad()
            ListaProcesos = New List(Of clbeProcesoPorta)
            ListaProcesosDet = New List(Of clbeClientePortado)


            Dim tipoOCC As String
            Dim fechaDesde As DateTime?
            Dim FechaHasta As DateTime?
            Dim idProceso As Int32? = codProceso
            Dim codError As String
            Dim Mensaje As String

            ListaProcesos = oProcesos.ObtenerProcesoPorta(idProceso, 0, fechaDesde, FechaHasta, codError, Mensaje)

            Dim fechaInicial As String
            Dim fechaFinal As String
            Dim nombreArchivo As String
            Dim tipoPorta As Integer

            If ListaProcesos.Count > 0 Then

                fechaInicial = ListaProcesos.SingleOrDefault().fechaInicial
                fechaFinal = ListaProcesos.SingleOrDefault().fechaFinal
                nombreArchivo = ListaProcesos.SingleOrDefault().nombreArchivo
                tipoPorta = ListaProcesos.SingleOrDefault().tipoProceso

                If tipoPorta = 1 Then
                    lblTipoProceso.Text = "Nombre de Archivo:"
                Else
                    lblTipoProceso.Text = "Rango de Fechas:"
                End If


                lblCodProceso.Text = ListaProcesos.SingleOrDefault().procesoId
                lblArchivo.Text = IIf(tipoPorta = 1, nombreArchivo, fechaInicial & " - " & fechaFinal)
                lblEstado.Text = ListaProcesos.SingleOrDefault().estadoDes
                lblTipoPorta.Text = ListaProcesos.SingleOrDefault().tipoProcesoDes
                lblNumRegistros.Text = ListaProcesos.SingleOrDefault().nroRegistros
                lblNumRegistrosOk.Text = ListaProcesos.SingleOrDefault().nroRegistrosOK
                lblNumRegistrosError.Text = ListaProcesos.SingleOrDefault().nroRegistrosError
                lblFecha.Text = ListaProcesos.SingleOrDefault().fechaReg
                lblUsuario.Text = ListaProcesos.SingleOrDefault().usuarioReg
                lblObervacion.Text = ListaProcesos.SingleOrDefault().observacion

            End If

            ListaProcesosDet = oProcesos.ObtenerDetalleProcesoPorta(idProceso, codError, Mensaje)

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
        l_Parametros = New List(Of clbeClientePortado)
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
            Dim fecha As String = Date.Now.ToString("ddMMyyyyhhmmss")
            Dim nombreArch As String = "Detalle_Portabilidad_" & Request.QueryString("id").ToString() & "_" & fecha

            Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error en Generacion del Excel - Detalle de Proceso Ajuste. Error: ", ex.Message)))
            Utils.mensaje(Me, "Ocurrió un problema en la generaciòn del Excel. Revisar el log")
        End Try
    End Sub

    Private Function GenerarReporte() As String


        Dim lResult As New StringBuilder

        Dim Lista As List(Of clbeClientePortado)
        Lista = p_ListAjuste

        Try


            With lResult.Append("<TABLE>")
                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
                .Append("REPORTE DE LISTADO DE DETALLE DEL PROCESO DE GESTION DE CLIENTES PORTADOS")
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
                .Append("Tipo Portabilidad :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.lblTipoPorta.Text)
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Filtro:")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.lblArchivo.Text)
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
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Item</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo de Cliente</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombres</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro Documento Identidad</TD>")
                .Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Telefono Portado</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cantidad de Lineas</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Operador Cedente</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Operador Receptor</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Portabilidad</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Recibo</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Emision</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Vencimiento</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto Original</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto Saldo</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto Reclamado</TD>")
                .Append("<TD style='width: 50px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Observacion</TD>")

                .Append("</TR>")

                With Lista
                    For c As Integer = 0 To .Count - 1
                        lResult.Append("<tr>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).ProcesoId & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).ProcesoDetId & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).Custnum & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).Cliente & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).NroDocumentoIden & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).NroLinea & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).CantidadLineas & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).OperadorCedente & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).OperadorReceptor & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).FechaPortabilidad & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).Recibo & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).FechaEmision & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).FechaVcto & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).MontoOriginal & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).MontoSaldo & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).MontoReclamo & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).EstadoDesc & "</td>")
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