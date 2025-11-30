Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Web.Services
Imports System.Web.Script.Services
Imports System.IO
Imports Config = System.Configuration.ConfigurationManager

Public Class wfrmConsolidadoConciliacion
    Inherits System.Web.UI.Page

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmConsolidadoConciliacion))
    Private CadReporte As StringBuilder = Nothing

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not (Page.IsPostBack) Then
            Call Inicializar()
        End If
    End Sub

    Private Sub Inicializar()
        Call ListarMoneda("", "", "")
        Call FN_ListarPlataforma()
    End Sub

    Private Function ListarMoneda(ByVal _idMoneda As String, ByVal _nomnbLargo As String, ByVal _nombCorto As String) As List(Of clbeMoneda)
        Dim objInput As New clbeMoneda()
        Dim objLista As New clbcMoneda()
        Dim lista As List(Of clbeMoneda) = Nothing

        Try
            objInput.pMonedaID = _idMoneda
            objInput.pNombreLargo = _nomnbLargo
            objInput.pNombreCorto = _nombCorto
            objInput.pEstado = 1

            lista = objLista.BusquedaMonedasActivos(objInput)
            ddlMoneda_v1.DataSource = lista
            ddlMoneda_v1.DataValueField = "pCodOAC"
            ddlMoneda_v1.DataTextField = "pNombreLargo"
            ddlMoneda_v1.DataBind()
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: ListarMoneda] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al listar las monedas.")
        End Try

        Return lista
    End Function

    Protected Sub btnBuscarXFecha_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscarXFecha.Click
        Try
            ddlLote_v1.Enabled = True

            Dim listaSeguimiento As New List(Of clbeSeguimiento)
            Dim objNegSeguimiento As New clbcSeguimiento
            Dim objEntSeguimiento As New clbeSeguimiento

            objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()

            listaSeguimiento = objNegSeguimiento.ListaLotesxFecha(objEntSeguimiento)

            ddlLote_v1.DataSource = listaSeguimiento
            ddlLote_v1.DataValueField = "pIdLote"
            ddlLote_v1.DataTextField = "pIdLote"
            ddlLote_v1.DataBind()

            ScriptManager.RegisterClientScriptBlock(Me, GetType(System.Web.UI.Page), "BackColor", "cambioColorFecha();", True)


        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: btnBuscarXFecha_Click] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al buscar los Lotes Disponibles para el Reporte.")
        End Try
    End Sub

    Private Sub FN_ListarPlataforma()
        Dim LstPlataforma As New List(Of clbePlataforma)
        Dim OPlataforma As clbePlataforma
        Try
            OPlataforma = New clbePlataforma
            OPlataforma.pPlataformaID = 0
            OPlataforma.pDescripcion = "--Todo--"

            LstPlataforma = New clbcPlataforma().ListaPlataformas()
            LstPlataforma.Add(OPlataforma)

            Me.ddlPlataforma.DataSource = LstPlataforma
            Me.ddlPlataforma.DataValueField = "pPlataformaID"
            Me.ddlPlataforma.DataTextField = "pDescripcion"
            Me.ddlPlataforma.DataBind()

            Me.ddlPlataforma.SelectedValue = 0
        Catch ex As Exception
            log.Error(String.Format("[{0}] - [Error en Método/Función/Evento: ListaPlataformas] : {1}", Session("CadenaAleatoria"), ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al listar plataformas")
        End Try
    End Sub

    Protected Sub ddlLote_v1_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlLote_v1.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddlTipoPago_v1_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlTipoProceso_v1.DataBound, ddlMoneda_v1.DataBound, ddlEntidad_v1.DataBound, ddlTipoPago_v1.DataBound
        sender.Items.Insert(0, "--Todo--")
        sender.Items(0).Value = ""
    End Sub


    Protected Sub ddlLote_v1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlLote_v1.SelectedIndexChanged
        Try
            ddlTipoProceso_v1.Enabled = True

            Dim listaSeguimiento As New List(Of clbeSeguimiento)
            Dim objNegSeguimiento As New clbcSeguimiento
            Dim objEntSeguimiento As New clbeSeguimiento

            objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()

            If ddlLote_v1.SelectedValue <> Nothing Then
                objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
            Else
                objEntSeguimiento.pIdLote = 0
            End If

            If objEntSeguimiento.pIdLote <> 0 Then

                listaSeguimiento = objNegSeguimiento.ListaCodReprxLoteFecha(objEntSeguimiento)

                Me.ddlTipoPago_v1.Enabled = False
                Me.ddlEntidad_v1.Enabled = False
                Me.ddlEntidad_v1.Items.Clear()
                Me.ddlTipoPago_v1.Items.Clear()
                Me.ddlTipoProceso_v1.Items.Clear()

                If listaSeguimiento.Count > 0 Then
                    Me.ddlTipoProceso_v1.DataSource = listaSeguimiento
                    Me.ddlTipoProceso_v1.DataValueField = "pIdReproceso"
                    Me.ddlTipoProceso_v1.DataTextField = "pDesReproceso"
                    Me.ddlTipoProceso_v1.DataBind()
                Else
                    Me.ddlTipoProceso_v1.Items.Insert(0, "--Seleccione--")
                    Me.ddlTipoProceso_v1.Items(0).Value = ""
                End If
            Else
                Me.ddlTipoProceso_v1.Items.Clear()
                Me.ddlEntidad_v1.Items.Clear()
                Me.ddlTipoPago_v1.Items.Clear()

                Me.ddlTipoProceso_v1.Enabled = False
                Me.ddlEntidad_v1.Enabled = False
                Me.ddlTipoPago_v1.Enabled = False

                Me.ddlMoneda_v1.SelectedValue = ""

            End If

        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: ddlLote_v1_SelectedIndexChanged] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al buscar las Entidades Disponibles para el Reporte.")
        End Try
    End Sub

    Protected Sub ddlTipoProceso_v1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlTipoProceso_v1.SelectedIndexChanged
        Try
            ddlEntidad_v1.Enabled = True

            Dim listaSeguimiento As New List(Of clbeSeguimiento)
            Dim objNegSeguimiento As New clbcSeguimiento
            Dim objEntSeguimiento As New clbeSeguimiento

            objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()

            If ddlLote_v1.SelectedValue <> Nothing Then
                objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
            End If

            If ddlTipoProceso_v1.SelectedValue <> Nothing Then
                objEntSeguimiento.pIdReproceso = Convert.ToInt32(ddlTipoProceso_v1.SelectedValue)
            Else
                objEntSeguimiento.pIdReproceso = "-1"
            End If

            If objEntSeguimiento.pIdReproceso <> "-1" Then

                listaSeguimiento = objNegSeguimiento.ListaEntidadxLoteFecha(objEntSeguimiento)

                Me.ddlTipoPago_v1.Enabled = False
                Me.ddlEntidad_v1.Items.Clear()
                Me.ddlTipoPago_v1.Items.Clear()

                If listaSeguimiento.Count > 0 Then
                    Me.ddlEntidad_v1.DataSource = listaSeguimiento
                    Me.ddlEntidad_v1.DataValueField = "pIdEntidad"
                    Me.ddlEntidad_v1.DataTextField = "pEntidad"
                    Me.ddlEntidad_v1.DataBind()
                Else
                    Me.ddlEntidad_v1.Items.Insert(0, "--Seleccione--")
                    Me.ddlEntidad_v1.Items(0).Value = ""
                End If
            Else
                Me.ddlEntidad_v1.Items.Clear()
                Me.ddlTipoPago_v1.Items.Clear()

                Me.ddlEntidad_v1.Enabled = False
                Me.ddlTipoPago_v1.Enabled = False

                Me.ddlMoneda_v1.SelectedValue = ""

            End If

        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: ddlLote_v1_SelectedIndexChanged] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al buscar las Entidades Disponibles para el Reporte.")
        End Try
    End Sub

    Protected Sub ddlEntidad_v1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEntidad_v1.SelectedIndexChanged
        Try
            ddlTipoPago_v1.Enabled = True
            Dim listaSeguimiento As New List(Of clbeSeguimiento)
            Dim objNegSeguimiento As New clbcSeguimiento
            Dim objEntSeguimiento As New clbeSeguimiento

            objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()
            If ddlEntidad_v1.SelectedValue <> Nothing Then
                objEntSeguimiento.pIdEntidad = Convert.ToInt32(ddlEntidad_v1.SelectedValue)
            End If

            If ddlLote_v1.SelectedValue <> Nothing Then
                objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
            End If

            If ddlTipoProceso_v1.SelectedValue <> Nothing Then
                objEntSeguimiento.pIdReproceso = Convert.ToInt32(ddlTipoProceso_v1.SelectedValue)
            Else
                objEntSeguimiento.pIdReproceso = "-1"
            End If

            If objEntSeguimiento.pIdEntidad <> 0 Then
                listaSeguimiento = objNegSeguimiento.ListaTipoPagoxEntidad(objEntSeguimiento)

                If listaSeguimiento.Count > 0 Then
                    ddlTipoPago_v1.DataSource = listaSeguimiento
                    ddlTipoPago_v1.DataValueField = "pIdTipoPago"
                    ddlTipoPago_v1.DataTextField = "pTipoPago"
                    ddlTipoPago_v1.DataBind()
                Else
                    ddlTipoPago_v1.Items.Insert(0, "--Seleccione--")
                    ddlTipoPago_v1.Items(0).Value = ""
                End If
            Else
                ddlTipoPago_v1.Items.Clear()
                ddlTipoPago_v1.Enabled = False
            End If

        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: ddlEntidad_v1_SelectedIndexChanged] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al buscar los Tipos de Pago Disponibles para el Reporte.")
        End Try
    End Sub

    Private Function GetDatosGrilla(ByVal sender As Object) As clbeConsolidadoConciliacion
        Dim datosGrilla As New clbeConsolidadoConciliacion

        Dim PI_CONFIRMACION% = 1

        datosGrilla.pConfirmacion = PI_CONFIRMACION
        datosGrilla.pFechaProceso = txtFechaPago.Text
        datosGrilla.pIdLote = ddlLote_v1.SelectedValue
        datosGrilla.pMoneda = ddlMoneda_v1.SelectedValue
        datosGrilla.pIdReproceso = Me.ddlTipoProceso_v1.SelectedValue

        datosGrilla.pIdTipoPago = 0 'Tipo de Pago
        datosGrilla.pIdEntidad = 0 'Origen de Recaudacion

        Try
            Dim img As Button = CType(sender, Button)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvReporteConsolidado.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvReporteConsolidado
                datosGrilla.pIdTipoPago = .DataKeys(fila).Values("pIdTipoPago").ToString() 'Tipo de Pago
                datosGrilla.pIdEntidad = .DataKeys(fila).Values("pCodOacEntidad").ToString() 'Origen de Recaudacion
            End With
        Catch ex As Exception
            Utils.mensaje(Me, "Error al obtener datos de la grilla.")
        End Try

        Return datosGrilla
    End Function

    Protected Sub btnConfirmar_v1_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dato As clbeConsolidadoConciliacion = GetDatosGrilla(sender)
        Dim objNegocio As New clbcConsolidadoConciliacion()
        Dim msgTecnico As String

        Try
            Dim objOutput As clbeAuditReportConcil = objNegocio.Confirmar(dato)
            msgTecnico = objOutput.pMsgTecnico
            Utils.mensaje(Me, "Confirmación de Conciliación Existosa")
            btnBuscar_v1_Click(sender, e) 'Recargar la Grilla
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try

    End Sub

    Protected Sub btnBuscar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar_v1.Click
        Try
            Dim listaConsolidadoConciliacion As New List(Of clbeConsolidadoConciliacion)
            Dim objNegConsolidadoConciliacion As New clbcConsolidadoConciliacion
            Dim objEntConsolidadoConciliacion As New clbeConsolidadoConciliacion


            objEntConsolidadoConciliacion.pFechaProceso = txtFechaPago.Text.Trim()

            If ddlLote_v1.SelectedValue <> Nothing Then
                objEntConsolidadoConciliacion.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
            End If

            If ddlEntidad_v1.SelectedValue <> Nothing Then
                objEntConsolidadoConciliacion.pCodOacEntidad = ddlEntidad_v1.SelectedValue
            Else
                objEntConsolidadoConciliacion.pCodOacEntidad = Nothing
            End If

            If ddlTipoPago_v1.SelectedValue <> Nothing Then
                objEntConsolidadoConciliacion.pIdTipoPago = Convert.ToInt32(ddlTipoPago_v1.SelectedValue)
            Else
                objEntConsolidadoConciliacion.pIdTipoPago = 0
            End If

            If ddlMoneda_v1.SelectedValue <> Nothing Then
                objEntConsolidadoConciliacion.pCodOacMoneda = ddlMoneda_v1.SelectedValue
            Else
                objEntConsolidadoConciliacion.pCodOacMoneda = Nothing
            End If

            If ddlTipoProceso_v1.SelectedValue <> Nothing Then
                objEntConsolidadoConciliacion.pIdReproceso = Convert.ToInt32(ddlTipoProceso_v1.SelectedValue)
            Else
                objEntConsolidadoConciliacion.pIdReproceso = Nothing
            End If

            If ddlPlataforma.SelectedValue = 0 Then
                objEntConsolidadoConciliacion.PPlataformaID = Nothing
            Else
                objEntConsolidadoConciliacion.PPlataformaID = ddlPlataforma.SelectedValue
            End If

            listaConsolidadoConciliacion = objNegConsolidadoConciliacion.ListaReporteConsolidConcil(objEntConsolidadoConciliacion)

            gvReporteConsolidado.DataSource = listaConsolidadoConciliacion
            gvReporteConsolidado.DataBind()


            ScriptManager.RegisterClientScriptBlock(Me, GetType(Button), "MostrarBtn", "MostrarBtnHojas()", True)

            hdbtnBuscar.Value = "1"

        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: btnBuscar_v1_Click] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al buscar datos para el Reporte de Consolidado.")
        End Try
    End Sub

    Protected Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar_v1.Click
        If (gvReporteConsolidado.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Try
            Dim nombreArch As String = "ReporteConsolidado_" & Format(Now, "yyyyMMdd")
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: btnExportar_v1_Click] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al exportar el Reporte de Consolidado.")
        End Try
    End Sub

    Private Function GenerarExcel() As String
        Dim lResult As New StringBuilder
        Dim lista As List(Of clbeSeguimiento) = GetTodosDatosGrilla()

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE CONSOLIDADO DE CONCILIACIÓN")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Fecha :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
            .Append(Now.ToShortDateString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Hora :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(Now.ToShortTimeString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("</TABLE>")

            .Append("<TABLE border='1px'>")

            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Origen Recaudación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Plataforma</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Lote</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Proceso</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total Recaudación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cantidad Recaudación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total Plataformas</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cantidad Plataformas</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Diferencia</TD>")
            .Append("</TR>")

            With gvReporteConsolidado
                For Each i As clbeSeguimiento In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pEntidad.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pTipoPago.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pPlataforma.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pMoneda.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pIdLote.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pFechaPago & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pTotalImporteEntidadesRecaudadoras.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.PCntRecaudacion.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pTotalImportePlataformas.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.PCntPlataforma.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pTotalDiferencias.ToString() & "</td>")
                    lResult.Append("</tr>")
                Next
            End With

            .Append("</TABLE>")
        End With

        Return lResult.ToString
    End Function

    Private Function GetTodosDatosGrilla() As List(Of clbeSeguimiento)
        Dim listaDatosGrilla As New List(Of clbeSeguimiento)

        For i As Integer = 0 To gvReporteConsolidado.Rows.Count - 1
            Dim datosGrilla As New clbeSeguimiento
            With gvReporteConsolidado
                datosGrilla.pEntidad = .DataKeys(i).Values(1).ToString()
                datosGrilla.pTipoPago = .DataKeys(i).Values(3).ToString()
                datosGrilla.pPlataforma = .DataKeys(i).Values(4).ToString()
                datosGrilla.pMoneda = .DataKeys(i).Values(6).ToString()
                datosGrilla.pTotalImporteEntidadesRecaudadoras = Convert.ToDecimal(.DataKeys(i).Values(7).ToString())
                datosGrilla.PCntRecaudacion = Convert.ToInt32(.DataKeys(i).Values(8).ToString())
                datosGrilla.pTotalImportePlataformas = Convert.ToDecimal(.DataKeys(i).Values(9).ToString())
                datosGrilla.PCntPlataforma = Convert.ToInt32(.DataKeys(i).Values(10).ToString())
                datosGrilla.pTotalDiferencias = Convert.ToDecimal(.DataKeys(i).Values(11).ToString())
                datosGrilla.pIdLote = Convert.ToInt32(.DataKeys(i).Values(13).ToString())
                datosGrilla.pFechaPago = Convert.ToString(.DataKeys(i).Values(14).ToString())
            End With
            listaDatosGrilla.Add(datosGrilla)
        Next

        Return listaDatosGrilla
    End Function

    Protected Sub btnHojasTrabajo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnHojasTrabajo.Click
        Try
            Dim StrValidar As String = String.Empty
            Dim BlnValidar As Boolean = True

            If ddlTipoProceso_v1.SelectedValue = "" Then
                BlnValidar = False
                StrValidar += " - " + Config.AppSettings("Val_FCC_TipProceso") + " \n"
            End If

            If ddlEntidad_v1.SelectedValue = "" Then
                BlnValidar = False
                StrValidar += " - " + Config.AppSettings("Val_FCC_OriRecaudacion") + " \n"
            End If

            If ddlTipoPago_v1.SelectedValue = "" Then
                BlnValidar = False
                StrValidar += " - " + Config.AppSettings("Val_FCC_TipPago") + " \n"
            End If

            If ddlMoneda_v1.SelectedValue = "" Then
                BlnValidar = False
                StrValidar += " - " + Config.AppSettings("Val_FCC_Moneda") + " \n"
            End If

            If BlnValidar Then
                Dim nombreArch As String = "HT_" & getEntidad() & "_" & getPlataforma() & "_" & ddlMoneda_v1.SelectedValue & "_" & Format(Now, "yyyyMMdd")
            GenerarCsvHojasTrabajo(nombreArch)
            Else
                SIOP.Utils.mensaje(Me, StrValidar)
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: btnHojasTrabajo_Click] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al exportar el Reporte de Hoja de Trabajo.")
        End Try
    End Sub
    Private Function getEntidad() As String
        Dim retorno$ = ""
        Dim MaxLen% = 6
        Dim entidad = ddlEntidad_v1.SelectedItem.Text.ToUpper()
        If (entidad.Contains("NACION")) Then
            entidad = "NACION"
        End If
        If (entidad.Contains("FALABELLA")) Then
            entidad = "FALABELLA"
        End If
        If (entidad.Contains("TRUJILLO")) Then
            entidad = "TRUJILLO"
        End If
        If (entidad.Contains("AREQUIPA")) Then
            entidad = "AREQUIPA"
        End If
        If (entidad.Contains("HUANCAYO")) Then
            entidad = "HUANCAYO"
        End If
        Dim lenEntidad = entidad.Length
        If (lenEntidad > MaxLen) Then
            entidad = entidad.Substring(0, MaxLen)
        End If
        retorno = entidad.Trim()
        Return retorno
    End Function
    Private Function getPlataforma() As String
        Dim retorno$ = ""
        Dim tipoPago = ddlTipoPago_v1.SelectedValue
        Select Case tipoPago
            Case 1
                retorno = "SAP"
            Case 2
                retorno = "SGA"
            Case 3
                retorno = "ST"
            Case 4
                retorno = "PPV"
            Case 5
                retorno = "SISACT"
            Case 6
                retorno = "OAC"
            Case 7
                retorno = "PRE"
            Case 8
                retorno = "PRER"
        End Select
        Return retorno
    End Function
    Public Function getReplaceComa(ByVal str As String) As String
        Return str.Replace(",", "")
    End Function
    Private Sub GenerarCsvHojasTrabajo(ByVal nombreArch As String)

        Dim lResult As New StringBuilder

        Dim listER1 As New List(Of clbeEntidadRec)
        Dim listER2 As New List(Of clbeEntidadRec)
        Dim listP1 As New List(Of clbePlataforma)
        Dim listP2 As New List(Of clbePlataforma)

        Dim objBCConsolidadoConciliacion As New clbcConsolidadoConciliacion
        Dim objBEConsolidadoConciliacion As New clbeConsolidadoConciliacion

        objBEConsolidadoConciliacion.pFechaProceso = txtFechaPago.Text
        objBEConsolidadoConciliacion.pIdLote = ddlLote_v1.SelectedValue

        If ddlLote_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
        End If

        If ddlEntidad_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdEntidad = Convert.ToInt32(ddlEntidad_v1.SelectedValue)
        End If

        If ddlTipoPago_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdTipoPago = Convert.ToInt32(ddlTipoPago_v1.SelectedValue)
        End If

        If ddlMoneda_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pMoneda = ddlMoneda_v1.SelectedValue.ToString()
        End If

        If ddlTipoProceso_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdReproceso = Convert.ToInt32(ddlTipoProceso_v1.SelectedValue)
        Else
            objBEConsolidadoConciliacion.pIdReproceso = "-1"
        End If

        Dim objBEAuditReportConcil As New clbeAuditReportConcil
        objBEAuditReportConcil = objBCConsolidadoConciliacion.BusquedaReporteHojasTrabajo(objBEConsolidadoConciliacion, listER1, listER2, listP1, listP2)


        Dim st As New StringBuilder
        Dim linea As String = String.Empty
        Dim delimitadorTitulo As String = ","
        Dim delimitadorCuerpo As String = ","
        Dim arrayTitle1() As String = {"Cod Entidad", "Entidad", "Tipo Pago", "Fecha de Pago", "Dato Pago", "Codigo Cliente", "Moneda", "Monto", "Nro Operacion", "Codigo Sap", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Terminal", "Estado", "Código Transacción"}
        Dim arrayTitle2() As String = {"Cod Entidad", "Entidad", "Tipo Pago", "Origen", "Fecha de Pago", "Dato Pago", "Codigo Cliente", "Nombre Cliente", "Num Operación", "Num Recibo", "Moneda", "Monto", "Codigo SAP", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Terminal", "Estado", "Código Transacción"}

        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle1))
        For Each i As clbeEntidadRec In listER1
            linea = i.pCodOAC & delimitadorCuerpo & i.pDescripEntRec & delimitadorCuerpo & _
                        getReplaceComa(i.pDescripTipoPago.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pFechaPago.ToString()) & delimitadorCuerpo & _
                        "=" & Chr(34) & getReplaceComa(i.pDatoPago.ToString()) & Chr(34) & delimitadorCuerpo & _
                        getReplaceComa(i.pCodCliente.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pMoneda.ToString()) & delimitadorCuerpo & _
                        i.pMonto.ToString() & delimitadorCuerpo & _
                        getReplaceComa(i.NRO_OPERACION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.CODIGO_SAP.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.NRO_TRANSACCION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.DNI.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.TRACE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.TELEFONO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.CODIGO_DRAM.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.IDENTIFICADOR_SERVICIO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pTerminal.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pDescripEstado.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.CODIGO_TRANSACCION.ToString())

            st.AppendLine(linea)
        Next

        st.AppendLine(String.Empty)
        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle1))
        For Each i As clbeEntidadRec In listER2
            linea = i.pCodOAC & delimitadorCuerpo & i.pDescripEntRec & delimitadorCuerpo & _
                             getReplaceComa(i.pDescripTipoPago.ToString()) & delimitadorCuerpo & _
                             getReplaceComa(i.pFechaPago.ToString()) & delimitadorCuerpo & _
                              "=" & Chr(34) & getReplaceComa(i.pDatoPago.ToString()) & Chr(34) & delimitadorCuerpo & _
                              getReplaceComa(i.pCodCliente.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.pMoneda.ToString()) & delimitadorCuerpo & _
                              i.pMonto.ToString() & delimitadorCuerpo & _
                              getReplaceComa(i.NRO_OPERACION.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.CODIGO_SAP.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.NRO_TRANSACCION.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.DNI.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.TRACE.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.TELEFONO.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.CODIGO_DRAM.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.IDENTIFICADOR_SERVICIO.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.pTerminal.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.pDescripEstado.ToString()) & delimitadorCuerpo & _
                              getReplaceComa(i.CODIGO_TRANSACCION.ToString())

            st.AppendLine(linea)
        Next

        st.AppendLine(String.Empty)
        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle2))
        For Each i As clbePlataforma In listP1
            linea = i.CODOAC_ENTIDAD & delimitadorCuerpo & i.DES_ENTIDAD & delimitadorCuerpo & _
                        getReplaceComa(i.pDescripTipoPago.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pOrigen.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pFechaPago.ToString()) & delimitadorCuerpo & _
                        "=" & Chr(34) & getReplaceComa(i.pDatoPago.ToString()) & Chr(34) & delimitadorCuerpo & _
                        getReplaceComa(i.pCodCliente.ToString()) & delimitadorCuerpo & _
                        "=" & Chr(34) & getReplaceComa(i.pNomCliente.ToString()) & Chr(34) & delimitadorCuerpo & _
                        getReplaceComa(i.pNumOperacion.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pNumRecibo.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pMoneda.ToString()) & delimitadorCuerpo & _
                        i.pMonto.ToString() & delimitadorCuerpo & _
                        getReplaceComa(i.CODIGO_SAP.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.NRO_TRANSACCION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.DNI.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.TRACE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.TELEFONO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.CODIGO_DRAM.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.IDENTIFICADOR_SERVICIO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pTerminal.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.pDescripEstado.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.CODIGO_TRANSACCION.ToString())

            st.AppendLine(linea)
        Next

        st.AppendLine(String.Empty)
        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle2))
        For Each i As clbePlataforma In listP2
            linea = i.CODOAC_ENTIDAD & delimitadorCuerpo & i.DES_ENTIDAD & delimitadorCuerpo & _
                                getReplaceComa(i.pDescripTipoPago.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.pOrigen.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.pFechaPago.ToString()) & delimitadorCuerpo & _
                                 "=" & Chr(34) & getReplaceComa(i.pDatoPago.ToString()) & Chr(34) & delimitadorCuerpo & _
                                 getReplaceComa(i.pCodCliente.ToString()) & delimitadorCuerpo & _
                                 "=" & Chr(34) & getReplaceComa(i.pNomCliente.ToString()) & Chr(34) & delimitadorCuerpo & _
                                 getReplaceComa(i.pNumOperacion.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.pNumRecibo.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.pMoneda.ToString()) & delimitadorCuerpo & _
                                 i.pMonto.ToString() & delimitadorCuerpo & _
                                 getReplaceComa(i.CODIGO_SAP.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.NRO_TRANSACCION.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.DNI.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.TRACE.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.TELEFONO.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.CODIGO_DRAM.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.IDENTIFICADOR_SERVICIO.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.pTerminal.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.pDescripEstado.ToString()) & delimitadorCuerpo & _
                                 getReplaceComa(i.CODIGO_TRANSACCION.ToString())

            st.AppendLine(linea)
        Next

        Response.Clear()
        Response.Charset = ""
        Response.ContentType = "text/csv"
        Response.ContentEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1")
        Response.AddHeader("content-disposition", "attachment; filename=" + nombreArch + ".csv")
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        'Response.Output.Write(sw.ToString())
        Response.Output.Write(st.ToString())
        Response.Flush()
        Response.End()

    End Sub

    Private Function GenerarExcelHojasTrabajo() As String

        Dim lResult As New StringBuilder

        Dim listER1 As New List(Of clbeEntidadRec)
        Dim listER2 As New List(Of clbeEntidadRec)
        Dim listP1 As New List(Of clbePlataforma)
        Dim listP2 As New List(Of clbePlataforma)

        Dim objBCConsolidadoConciliacion As New clbcConsolidadoConciliacion
        Dim objBEConsolidadoConciliacion As New clbeConsolidadoConciliacion

        objBEConsolidadoConciliacion.pFechaProceso = txtFechaPago.Text
        objBEConsolidadoConciliacion.pIdLote = ddlLote_v1.SelectedValue

        If ddlLote_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
        End If

        If ddlEntidad_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdEntidad = Convert.ToInt32(ddlEntidad_v1.SelectedValue)
        End If

        If ddlTipoPago_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdTipoPago = Convert.ToInt32(ddlTipoPago_v1.SelectedValue)
        End If

        If ddlMoneda_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pMoneda = ddlMoneda_v1.SelectedValue.ToString()
        End If

        If ddlTipoProceso_v1.SelectedValue <> Nothing Then
            objBEConsolidadoConciliacion.pIdReproceso = Convert.ToInt32(ddlTipoProceso_v1.SelectedValue)
        Else
            objBEConsolidadoConciliacion.pIdReproceso = "-1"
        End If

        Dim objBEAuditReportConcil As New clbeAuditReportConcil
        objBEAuditReportConcil = objBCConsolidadoConciliacion.BusquedaReporteHojasTrabajo(objBEConsolidadoConciliacion, listER1, listER2, listP1, listP2)




        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD colspan='21' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#006100;vertical-align: middle;text-align: center;text-decoration:none' >")
            .Append("REPORTE DE HOJA DE TRABAJO")
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("</TABLE>")


            .Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: right;text-decoration:none'>")
            .Append("Fecha de Proceso : ")
            .Append("</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: left;text-decoration:none'>")
            .Append(txtFechaPago.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: right;text-decoration:none'>")
            .Append("Lote : ")
            .Append("</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: left;text-decoration:none'>")
            .Append(ddlLote_v1.SelectedValue)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: right;text-decoration:none'>")
            .Append("Tipo Proceso : ")
            .Append("</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: left;text-decoration:none'>")
            .Append(ddlTipoProceso_v1.SelectedItem.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: right;text-decoration:none'>")
            .Append("Origen de Recaudacion : ")
            .Append("</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: left;text-decoration:none'>")
            .Append(ddlEntidad_v1.SelectedItem.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: right;text-decoration:none'>")
            .Append("Tipo de Pago : ")
            .Append("</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: left;text-decoration:none'>")
            .Append(ddlTipoPago_v1.SelectedItem.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: right;text-decoration:none'>")
            .Append("Moneda : ")
            .Append("</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 12px;font-weight: bold;vertical-align: middle;text-align: left;text-decoration:none'>")
            .Append(ddlMoneda_v1.SelectedItem.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("</TABLE>")


            .Append("<TABLE>")
            .Append("<TR>")

            'Columna 3: Izquierda
            .Append("<TD>")

            .Append("<TABLE border='1px'>")

            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Tipo Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Fecha de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Dato Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo Cliente</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Moneda</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Monto</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nro Operacion</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo Sap</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nro Transaccion</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >DNI</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Trace</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Telefono</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo DRAM</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador de Servicio</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Terminal</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            Dim SumaMontosListER1 As Decimal = 0
            For Each i As clbeEntidadRec In listER1
                .Append("<tr>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pDescripTipoPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pFechaPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pDatoPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pCodCliente.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pMoneda.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pMonto.ToString() & "</td>")

                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.NRO_OPERACION.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.CODIGO_SAP.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.NRO_TRANSACCION.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.DNI.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.IDENTIFICADOR.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.TRACE.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.TELEFONO.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.CODIGO_DRAM.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.IDENTIFICADOR_SERVICIO.ToString() & "</td>")

                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pTerminal.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pDescripEstado.ToString() & "</td>")
                .Append("</tr>")

                SumaMontosListER1 += i.pMonto
            Next

            .Append("</TABLE>")

            .Append("<TABLE>")

            .Append("<TR>")
            .Append("<TD colspan='8'>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("</TABLE>")

            .Append("<TABLE border='1px'>")

            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Tipo Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Fecha de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Dato de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo Cliente</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Moneda</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Monto</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nro Operacion</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo Sap</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nro Transaccion</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >DNI</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Trace</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Telefono</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo DRAM</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador de Servicio</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Terminal</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            For Each i As clbeEntidadRec In listER2
                lResult.Append("<tr>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pDescripTipoPago.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pFechaPago.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pDatoPago.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pCodCliente.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pMoneda.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pMonto.ToString() & "</td>")

                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.NRO_OPERACION.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.CODIGO_SAP.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.NRO_TRANSACCION.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.DNI.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.IDENTIFICADOR.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.TRACE.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.TELEFONO.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.CODIGO_DRAM.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.IDENTIFICADOR_SERVICIO.ToString() & "</td>")

                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pTerminal.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@; background-color: #FCD5B4;font-size: 10px;' align=center>" & i.pDescripEstado.ToString() & "</td>")
                lResult.Append("</tr>")
            Next

            .Append("</TABLE>")

            .Append("</TD>")
            '*****************

            'Columna 2: Centro
            .Append("<TD>")
            .Append("</TD>")
            '*****************

            'Columna 3: Derecha
            .Append("<TD>")

            .Append("<TABLE border='1px'>")

            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Tipo Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Origen</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Fecha de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Dato Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo de Cliente</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nombre Cliente</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Num Operación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Num Recibo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Moneda</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Monto</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo SAP</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nro Transaccion</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >DNI</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Trace</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Telefono</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo DRAM</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador de Servicio</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Terminal</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            For Each i As clbePlataforma In listP1
                .Append("<tr>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pDescripTipoPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pOrigen.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pFechaPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pDatoPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pCodCliente.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pNomCliente.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pNumOperacion.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pNumRecibo.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pMoneda.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pMonto.ToString() & "</td>")

                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.CODIGO_SAP.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.NRO_TRANSACCION.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.DNI.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.IDENTIFICADOR.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.TRACE.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.TELEFONO.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.CODIGO_DRAM.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.IDENTIFICADOR_SERVICIO.ToString() & "</td>")

                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pTerminal.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #EBF1DE;font-size: 10px;' align=center>" & i.pDescripEstado.ToString() & "</td>")
                .Append("</tr>")
            Next

            .Append("</TABLE>")

            .Append("<TABLE>")

            .Append("<TR>")
            .Append("<TD colspan='12'>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("</TABLE>")

            .Append("<TABLE border='1px'>")

            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Tipo Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Origen</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Fecha de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Dato Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo de Cliente</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nombre Cliente</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Num Operación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Num Recibo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Moneda</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Monto</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo SAP</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Nro Transaccion</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >DNI</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Trace</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Telefono</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Codigo DRAM</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Identificador de Servicio</TD>")

            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Terminal</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: bold;vertical-align: middle;text-align: center;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            For Each i As clbePlataforma In listP2
                .Append("<tr>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pDescripTipoPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pOrigen.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pFechaPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pDatoPago.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pCodCliente.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pNomCliente.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pNumOperacion.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pNumRecibo.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pMoneda.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pMonto.ToString() & "</td>")

                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.CODIGO_SAP.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.NRO_TRANSACCION.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.DNI.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.IDENTIFICADOR.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.TRACE.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.TELEFONO.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.CODIGO_DRAM.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.IDENTIFICADOR_SERVICIO.ToString() & "</td>")


                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pTerminal.ToString() & "</td>")
                .Append("<td style='mso-number-format: \@; background-color: #B8CCE4;font-size: 10px;' align=center>" & i.pDescripEstado.ToString() & "</td>")
                .Append("</tr>")
            Next

            .Append("</TABLE>")

            .Append("</TD>")
            '*****************

            .Append("</TR>")
            .Append("</TABLE>")
        End With

        Return lResult.ToString

    End Function

    Protected Sub btnLimpiar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar_v1.Click
        txtFechaPago.Text = ""
        ddlLote_v1.SelectedIndex = -1
        ddlEntidad_v1.SelectedIndex = -1
        ddlTipoPago_v1.SelectedIndex = -1
        ddlMoneda_v1.SelectedIndex = -1
        ddlTipoProceso_v1.SelectedIndex = -1
        ddlPlataforma.SelectedValue = 0
        ddlLote_v1.Enabled = False
        ddlEntidad_v1.Enabled = False
        ddlTipoPago_v1.Enabled = False
        ddlTipoProceso_v1.Enabled = False
        ScriptManager.RegisterClientScriptBlock(Me, GetType(Button), "MostrarBtn", "FN_LimpiarConsolidado()", True)
    End Sub

    Protected Sub gvReporteConsolidado_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvReporteConsolidado.RowDataBound
        Dim fila% = 0
        If (e.Row.RowType = DataControlRowType.DataRow) Then
            Dim button As Button = e.Row.FindControl("btnConfirmar_v1")
            'Dim confirmacion = e.Row.Cells("pConfirmacion").Text
            fila = e.Row.RowIndex
            Dim pConfirmacion = gvReporteConsolidado.DataKeys(fila).Values("pConfirmacion").ToString() 'Confirmacion
            If (pConfirmacion = "1") Then
                button.Enabled = False
            Else
                button.Enabled = True
            End If
            fila = fila + 1
        End If
    End Sub

End Class