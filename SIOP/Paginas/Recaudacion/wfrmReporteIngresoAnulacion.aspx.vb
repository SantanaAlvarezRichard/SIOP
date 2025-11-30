Imports System
Imports System.Web
Imports System.Xml
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports Claro.SIOP.Entidades.IngresoExtornoRest
Imports Claro.SIOP.WS
Imports System.Web.Script.Serialization
Imports Claro.SIOP

Public Class wfrmReporteIngresoAnulacion
    Inherits System.Web.UI.Page
    Private g_telef_buscar As String

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmReporteIngresoAnulacion))
    Private CadReporte As StringBuilder = Nothing
    Private flagValidarAutorización = False


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not (Page.IsPostBack) Then
            Inicializar()
            Session("lista_telefonos_procesar") = Nothing
            If flagValidarAutorización Then
                ValidarAutorizacion()
            End If
        End If

        Registrar()
    End Sub

    Private Sub Inicializar()
        Combo(ConfigurationManager.AppSettings("codParametro_Operacion"), "VALOR", "DES_PARAMETRO_DET", ddlOperacion_v1, "COMBO") ' 141 = Operacion
    End Sub

    Private Sub Combo(ByVal _codParametro As Integer, ByVal _dataValueField As String, ByVal _dataTextField As String, ByVal _ddl As DropDownList, ByVal _comentario As String)
        Try
            Dim objInput As New clbeParametro()
            objInput.COD_PARAMETRO_DET = _codParametro
            objInput.DES_COMENTARIO = _comentario

            Dim objNeg As New clbcParametro()
            Dim lista As List(Of clbeParametro) = objNeg.consultarParametros(objInput)

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = _dataValueField
                    .DataTextField = _dataTextField
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub ddlOperacion_v1_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlOperacion_v1.DataBound, ddlLote_v1.DataBound, ddlEntidad_v1.DataBound, ddlTipoPago_v1.DataBound, ddlTipoProceso_v1.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnBuscarXFecha_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscarXFecha.Click
        ddlLote_v1.Enabled = True

        Dim listaSeguimiento As New List(Of clbeSeguimiento)
        Dim objNegSeguimiento As New clbcSeguimiento
        Dim objEntSeguimiento As New clbeSeguimiento

        If ddlOperacion_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdOperacion = Convert.ToInt32(ddlOperacion_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdOperacion = 0
        End If
        objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()

        Try
            listaSeguimiento = objNegSeguimiento.ListaLote_ErecCaj(objEntSeguimiento)

            ddlLote_v1.DataSource = listaSeguimiento
            ddlLote_v1.DataValueField = "pIdLote"
            ddlLote_v1.DataTextField = "pIdLote"
            ddlLote_v1.DataBind()

        Catch ex As Exception
            log.Error(String.Concat("[ListaLote_ErecCaj] - ", ex.ToString()))
        End Try
    End Sub

    Protected Sub ddlLote_v1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlLote_v1.SelectedIndexChanged
        Me.ddlTipoProceso_v1.Enabled = True
        Me.ddlEntidad_v1.Enabled = False
        Me.ddlTipoPago_v1.Enabled = False

        Dim listaSeguimiento As New List(Of clbeSeguimiento)
        Dim objNegSeguimiento As New clbcSeguimiento
        Dim objEntSeguimiento As New clbeSeguimiento

        If ddlOperacion_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdOperacion = Convert.ToInt32(ddlOperacion_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdOperacion = 0
        End If
        objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()
        If ddlLote_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdLote = 0
        End If

        If objEntSeguimiento.pIdLote <> 0 Then
            Try
                listaSeguimiento = objNegSeguimiento.ListaCodRepr_ErecCaj(objEntSeguimiento)

                ddlTipoProceso_v1.DataSource = listaSeguimiento
                ddlTipoProceso_v1.DataValueField = "pIdReproceso"
                ddlTipoProceso_v1.DataTextField = "pDesReproceso"
                ddlTipoProceso_v1.DataBind()

                Me.ddlTipoPago_v1.Items.Clear()
                Me.ddlEntidad_v1.Items.Clear()

                Me.ddlEntidad_v1.Enabled = False
                Me.ddlTipoPago_v1.Enabled = False
            Catch ex As Exception
                log.Error(String.Concat("[ListaCodRepr_ErecCaj] - ", ex.ToString()))
            End Try
        Else

            Me.ddlEntidad_v1.Items.Clear()
            Me.ddlTipoPago_v1.Items.Clear()
            Me.ddlTipoProceso_v1.Items.Clear()

            Me.ddlEntidad_v1.Enabled = False
            Me.ddlTipoPago_v1.Enabled = False
            Me.ddlTipoProceso_v1.Enabled = False
        End If
    End Sub

    Protected Sub ddlTipoProceso_v1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlTipoProceso_v1.SelectedIndexChanged
        Me.ddlEntidad_v1.Enabled = True
        Me.ddlTipoPago_v1.Enabled = False

        Dim listaSeguimiento As New List(Of clbeSeguimiento)
        Dim objNegSeguimiento As New clbcSeguimiento
        Dim objEntSeguimiento As New clbeSeguimiento

        If ddlOperacion_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdOperacion = Convert.ToInt32(ddlOperacion_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdOperacion = 0
        End If
        objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()
        If ddlLote_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdLote = 0
        End If

        If ddlTipoProceso_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdReproceso = ddlTipoProceso_v1.SelectedValue
        Else
            objEntSeguimiento.pIdReproceso = "-1"
        End If

        If objEntSeguimiento.pIdReproceso <> "-1" Then
            Try
                listaSeguimiento = objNegSeguimiento.ListaEntidad_ErecCaj(objEntSeguimiento)

                ddlEntidad_v1.DataSource = listaSeguimiento
                ddlEntidad_v1.DataValueField = "pCodOacEntidad"
                ddlEntidad_v1.DataTextField = "pEntidad"
                ddlEntidad_v1.DataBind()

                Me.ddlTipoPago_v1.Items.Clear()
                Me.ddlTipoPago_v1.Enabled = False
            Catch ex As Exception
                log.Error(String.Concat("[ListaEntidad_ErecCaj] - ", ex.ToString()))
            End Try
        Else

            Me.ddlEntidad_v1.Items.Clear()
            Me.ddlTipoPago_v1.Items.Clear()
            Me.ddlEntidad_v1.Enabled = False
            Me.ddlTipoPago_v1.Enabled = False
        End If
    End Sub

    Protected Sub ddlEntidad_v1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEntidad_v1.SelectedIndexChanged
        ddlTipoPago_v1.Enabled = True

        Dim listaSeguimiento As New List(Of clbeSeguimiento)
        Dim objNegSeguimiento As New clbcSeguimiento
        Dim objEntSeguimiento As New clbeSeguimiento

        If ddlOperacion_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdOperacion = Convert.ToInt32(ddlOperacion_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdOperacion = 0
        End If
        objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()
        If ddlLote_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdLote = 0
        End If
        If ddlTipoProceso_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdReproceso = ddlTipoProceso_v1.SelectedValue
        Else
            objEntSeguimiento.pIdReproceso = "-1"
        End If
        If ddlEntidad_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pCodOacEntidad = ddlEntidad_v1.SelectedValue.ToString()
        Else
            objEntSeguimiento.pCodOacEntidad = "0"
        End If

        If objEntSeguimiento.pCodOacEntidad <> "0" Then
            Try
                listaSeguimiento = objNegSeguimiento.ListaTipoPago_ErecCaj(objEntSeguimiento)

                ddlTipoPago_v1.DataSource = listaSeguimiento
                ddlTipoPago_v1.DataValueField = "pIdTipoPago"
                ddlTipoPago_v1.DataTextField = "pTipoPago"
                ddlTipoPago_v1.DataBind()

            Catch ex As Exception
                log.Error(String.Concat("[ListaTipoPago_ErecCaj] - ", ex.ToString()))
            End Try
        Else
            Me.ddlTipoPago_v1.Items.Clear()
            Me.ddlTipoPago_v1.Enabled = False
        End If
    End Sub

    Private Sub LlenarGrilla(ByVal pPageNumber As Integer, ByVal pGenerar As Boolean)
        Dim listaSeguimiento As New List(Of clbeSeguimiento)
        Dim objNegSeguimiento As New clbcSeguimiento
        Dim objEntSeguimiento As New clbeSeguimiento

        Dim objCantidad As New clbeSeguimiento

        If ddlOperacion_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdOperacion = Convert.ToInt32(ddlOperacion_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdOperacion = 0
        End If
        objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()

        If ddlLote_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdLote = 0
        End If

        If ddlEntidad_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pCodOacEntidad = ddlEntidad_v1.SelectedValue.ToString()
        Else
            objEntSeguimiento.pCodOacEntidad = "0"
        End If

        If ddlTipoPago_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdTipoPago = Convert.ToInt32(ddlTipoPago_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdTipoPago = 0
        End If

        If ddlTipoProceso_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdReproceso = ddlTipoProceso_v1.SelectedValue
        Else
            objEntSeguimiento.pIdReproceso = "-1"
        End If

        objEntSeguimiento.pPageSize = 8
        objEntSeguimiento.pPageNumber = pPageNumber

        Try
            ''validar que si es Tipo de Pago Recarga Virtual invocar al servicio
            Dim Dtable As DataTable = Nothing

            Dim listaSeguimiento_ws As New List(Of clbeConsConciListadoIngresoExtornoResponse)


            Dim objCantidad_ws As New clbeConsConciListadoIngresoExtornoResponse
            If objEntSeguimiento.pIdTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString() Then
                listaSeguimiento_ws = ConsultarConciliacionIngresoExtorno(objEntSeguimiento)

                If pGenerar Then
                    If listaSeguimiento_ws.Count > 0 Then
                        For Each objCantidad_ws In listaSeguimiento_ws
                            Dim datosIndex(1) As Integer
                            Dim cantidadPaginas As Integer
                            Dim resto As Integer

                            If objCantidad_ws.ptotal_filas >= 8 Then
                                cantidadPaginas = Int(objCantidad_ws.ptotal_filas / 8)
                                resto = objCantidad_ws.ptotal_filas Mod 8
                            Else
                                cantidadPaginas = 1
                                resto = 0
                            End If

                            If resto > 0 Then
                                datosIndex(1) = cantidadPaginas + 1
                            ElseIf resto = 0 Then
                                datosIndex(1) = cantidadPaginas
                            End If

                            datosIndex(0) = 1
                            Session("NroPagina") = datosIndex
                            Exit For
                        Next
                    End If
                End If

                MostrarDatosGrilla_WS(ddlOperacion_v1.SelectedValue, ddlEntidad_v1.SelectedValue, ddlTipoPago_v1.SelectedValue, listaSeguimiento_ws, Dtable)

                LlenarTable()

                gvReporteIngreAnul.DataSource = Dtable
                gvReporteIngreAnul.DataBind()

                LlenarHidden()
            Else
            listaSeguimiento = objNegSeguimiento.ListaReporteIngresAnul(objEntSeguimiento)

            If pGenerar Then
                If listaSeguimiento.Count > 0 Then
                    For Each objCantidad In listaSeguimiento
                        Dim datosIndex(1) As Integer
                        Dim cantidadPaginas As Integer
                        Dim resto As Integer

                        If objCantidad.pCantidadFilas >= 8 Then
                            cantidadPaginas = Int(objCantidad.pCantidadFilas / 8)
                            resto = objCantidad.pCantidadFilas Mod 8
                        Else
                            cantidadPaginas = 1
                            resto = 0
                        End If

                        If resto > 0 Then
                            datosIndex(1) = cantidadPaginas + 1
                        ElseIf resto = 0 Then
                            datosIndex(1) = cantidadPaginas
                        End If

                        datosIndex(0) = 1
                        Session("NroPagina") = datosIndex
                        Exit For
                    Next
                End If
            End If

            MostrarDatosGrilla(ddlOperacion_v1.SelectedValue, ddlEntidad_v1.SelectedValue, ddlTipoPago_v1.SelectedValue, listaSeguimiento, Dtable)

            gvReporteIngreAnul.DataSource = Dtable
            gvReporteIngreAnul.DataBind()


            End If

        Catch ex As Exception
            log.Error(String.Concat("[ListaReporteIngresAnul] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se presentó un error en el proceso. Vuelva a intentar en unos minutos.")
        End Try
    End Sub

    Private Sub MostrarDatosGrilla(ByVal idOperacion As String, ByVal idCodOacEntidad As String, ByVal idTipoPago As String, ByVal listaSeguimiento As List(Of clbeSeguimiento), ByRef Dtable As DataTable)

        Dim bAgregarColumnas As Boolean = False
        Dtable = New DataTable
        For Each obj As clbeSeguimiento In listaSeguimiento
            Dim newRow As DataRow
            newRow = Dtable.NewRow

            '**************************************************************'
            '**************************************************************'
            '**************************************************************'

            'Solo Cajas - Pagos en General
            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_Cajas").ToString()) Then
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Punto de Venta")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Estado")
                            Dtable.Columns.Add("Número de Cuenta")
                            bAgregarColumnas = True
                        End If

                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Punto de Venta") = obj.pPuntoVenta
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Importe") = obj.pImporte
                        newRow("Moneda") = obj.pMoneda
                        newRow("Estado") = obj.pServicio
                        newRow("Número de Cuenta") = obj.pNumCuenta

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Punto de Venta")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Estado")
                            Dtable.Columns.Add("Número de Cuenta")
                            bAgregarColumnas = True
                        End If

                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Punto de Venta") = obj.pPuntoVenta
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Importe") = obj.pImporte
                        newRow("Moneda") = obj.pMoneda
                        newRow("Estado") = obj.pServicio
                        newRow("Número de Cuenta") = obj.pNumCuenta

                    End If
                End If

                '**************************************************************'

                'Solo Cajas - DAC
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_DAC").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Código SAP")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Punto de Venta")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Cuenta Mayor")
                            Dtable.Columns.Add("Forma Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Código SAP") = obj.pCodSap
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Punto de Venta") = obj.pPuntoVenta
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Cuenta Mayor") = obj.pCuentaMayor
                        newRow("Forma Pago") = obj.pFormaPago

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Código SAP")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Número Documento")
                            Dtable.Columns.Add("Fecha Documento")
                            Dtable.Columns.Add("Cuenta Mayor")
                            Dtable.Columns.Add("Forma Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Código SAP") = obj.pCodSap
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Número Documento") = obj.pNumDocumento
                        newRow("Fecha Documento") = obj.pFechaDocumento
                        newRow("Cuenta Mayor") = obj.pCuentaMayor
                        newRow("Forma Pago") = obj.pFormaPago

                    End If
                End If

                '**************************************************************'

                'Solo Cajas - Renta Adelantada
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RentaAdelantada").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número DRAM")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Número de Cuenta")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Canal")
                            Dtable.Columns.Add("Aplicación de pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Número DRAM") = obj.pNumDram
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Número de Cuenta") = obj.pNumCuenta
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Canal") = obj.pCanal
                        newRow("Aplicación de pago") = obj.pAplicPago

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número DRAM")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Número de Cuenta")
                            Dtable.Columns.Add("Fecha Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Número DRAM") = obj.pNumDram
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Número de Cuenta") = obj.pNumCuenta
                        newRow("Fecha Pago") = obj.pFechaPago

                    End If
                End If

                '**************************************************************'

                'Solo Cajas - Recargas Otros Servicios(Excepto DTH Prepago)
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número Servicio")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Número Servicio") = obj.pNumServicio
                        newRow("Trace") = obj.pTrace
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número Servicio")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Número Servicio") = obj.pNumServicio
                        newRow("Trace") = obj.pTrace
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago

                    End If
                End If

                '**************************************************************'

                'Solo Cajas - Recargas DTH Prepago
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número Recarga")
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Número Recarga") = obj.pNumRecarga
                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Número Recarga")
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Número Recarga") = obj.pNumRecarga
                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago

                    End If
                End If

                '**************************************************************'
                '**************************************************************'
                '**************************************************************'

                'Solo ATM - Pagos en General
            ElseIf (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_Atm").ToString()) Then
                'Pagos en General
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Customer_Id")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Servicio")
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Número Documento")
                            bAgregarColumnas = True
                        End If

                        newRow("Customer_Id") = obj.pCustomerId
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Servicio") = obj.pServicio
                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Número Documento") = obj.pNumDocumento

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Customer_Id")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Servicio")
                            Dtable.Columns.Add("Número Operación")
                            bAgregarColumnas = True
                        End If

                        newRow("Customer_Id") = obj.pCustomerId
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Servicio") = obj.pServicio
                        newRow("Número Operación") = obj.pNumOperacion

                    End If
                End If

                '**************************************************************'

                'Solo ATM - Recargas (Otros Servicios)
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then
                    'If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            'Dtable.Columns.Add("Customer_Id")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.pTelefono
                        'newRow("Customer_Id") = obj.pCustomerId
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace

                    End If
                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            'Dtable.Columns.Add("Customer_Id")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Documento Autorizado")
                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.pTelefono
                        'newRow("Customer_Id") = obj.pCustomerId
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace
                        newRow("Documento Autorizado") = obj.pDocAutorizado

                    End If

                    'Solo ATM - Recargas (DTH - PREPAGO)
                ElseIf (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString()) Then

                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("DNI")
                            Dtable.Columns.Add("Numero Documento")
                            Dtable.Columns.Add("Numero Operación")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Terminal")
                            bAgregarColumnas = True
                        End If

                        newRow("DNI") = obj.pDni
                        newRow("Numero Documento") = obj.pNumDocumento
                        newRow("Numero Operación") = obj.pNumOperacion
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Terminal") = obj.pTerminal

                    End If
                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("DNI")
                            Dtable.Columns.Add("Recibo")
                            Dtable.Columns.Add("Numero Operación")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Doc. Autorizado")
                            bAgregarColumnas = True
                        End If

                        newRow("DNI") = obj.pDni
                        newRow("Recibo") = obj.pRecibo
                        newRow("Numero Operación") = obj.pNumOperacion
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Doc. Autorizado") = obj.pDocAutorizado

                    End If

                End If

                '**************************************************************'
                '**************************************************************'
                '**************************************************************'

                'Solo Mi Claro - Alignet - Pagos en General
            ElseIf (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_MiClaro").ToString()) Then
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Identificador Servicio")
                            bAgregarColumnas = True
                        End If

                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Importe") = obj.pImporte
                        newRow("Identificador Servicio") = obj.pIdentificadorServicio

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Número de Cuenta")
                            bAgregarColumnas = True
                        End If

                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Importe") = obj.pImporte
                        newRow("Número de Cuenta") = obj.pNumCuenta

                    End If
                End If

                '**************************************************************'
                '**************************************************************'
                '**************************************************************'
            Else

                'Solo Entidades Bancarias - DAC
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_DAC").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Dato Pago")
                            Dtable.Columns.Add("Código SAP")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            bAgregarColumnas = True
                        End If

                        newRow("Dato Pago") = obj.pDatoPago
                        newRow("Código SAP") = obj.pCodSap
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Dato Pago")
                            Dtable.Columns.Add("Código SAP")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Número de Asiento")
                            bAgregarColumnas = True
                        End If

                        newRow("Dato Pago") = obj.pDatoPago
                        newRow("Código SAP") = obj.pCodSap
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Número de Asiento") = obj.pNumDocumento

                    End If
                End If

                '**************************************************************'

                'Solo Entidades Bancarias - Pagos en General
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Dato Pago")
                            Dtable.Columns.Add("Customer Id")
                            Dtable.Columns.Add("Recibo")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Código Transacción") 
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 
                                Dtable.Columns.Add("Cta. Corriente")
                            End If
                            bAgregarColumnas = True
                        End If

                        newRow("Dato Pago") = obj.pDatoPago
                        newRow("Customer Id") = obj.pCustomerId
                        newRow("Recibo") = obj.pRecibo
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Importe") = obj.pImporte
                        newRow("Moneda") = obj.pMoneda
                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Código Transacción") = obj.pCodTransaccion
                        If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                            newRow("Cta. Corriente") = obj.pCtaCorriente
                        End If

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Dato Pago")
                            Dtable.Columns.Add("Customer Id")
                            Dtable.Columns.Add("Recibo")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Código Transacción") 
                            bAgregarColumnas = True
                        End If

                        newRow("Dato Pago") = obj.pDatoPago
                        newRow("Customer Id") = obj.pCustomerId
                        newRow("Recibo") = obj.pRecibo
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Importe") = obj.pImporte
                        newRow("Moneda") = obj.pMoneda
                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Código Transacción") = obj.pCodTransaccion 

                    End If
                End If

                '**************************************************************'

                'Solo Entidades Bancarias - Recargas DTH Prepago
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoPRETUPS").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("DNI")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaQiwi").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCellPower").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 
                                Dtable.Columns.Add("Recibo")
                            End If
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Número Operación")
                            Dtable.Columns.Add("Código Transacción")
                            'idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCellPower").ToString() Or
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                 idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                                 idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 
                                Dtable.Columns.Add("Nombre del Cliente")
                            End If
                            bAgregarColumnas = True
                        End If



                        newRow("DNI") = obj.pDni
                        If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaQiwi").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCellPower").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 
                            newRow("Recibo") = obj.pRecibo
                        End If
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Número Operación") = obj.pNumOperacion
                        newRow("Código Transacción") = obj.pCodTransaccion 
                        'idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCellPower").ToString() Or
                        If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                            idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 
                            newRow("Nombre del Cliente") = obj.pNombreCliente
                        End If

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("DNI")
                            Dtable.Columns.Add("Recibo")

                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            If Not (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString()) Then
                                Dtable.Columns.Add("Número Operación")
                            End If
                            Dtable.Columns.Add("Código Transacción") 
                            Dtable.Columns.Add("Número Transacción")
                            bAgregarColumnas = True
                        End If
                        newRow("DNI") = obj.pDni
                        newRow("Recibo") = obj.pRecibo
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        If Not (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString()) Then
                            newRow("Número Operación") = obj.pNumOperacion
                        End If
                        newRow("Código Transacción") = obj.pCodTransaccion
                        newRow("Número Transacción") = obj.pNumTransaccion

                    End If
                End If

                '**************************************************************'

                'Solo Entidades Bancarias - Recargas Otros Servicios(Excepto DTH Prepago)
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServiciosPRETUPS").ToString()) Then 
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Código Transacción")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaFinanciero").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 'MSG 19/06 
                                Dtable.Columns.Add("Número Operación")
                            End If
                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.pTelefono
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace
                        newRow("Código Transacción") = obj.pCodTransaccion
                        If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaFinanciero").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 'MSG 19/06
                            newRow("Número Operación") = obj.pNumOperacion
                        End If
                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Código Transacción") 
                            Dtable.Columns.Add("Documento Autorizado")
                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.pTelefono
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace
                        newRow("Código Transacción") = obj.pCodTransaccion 
                        newRow("Documento Autorizado") = obj.pDocAutorizado

                    End If
                End If

                '**************************************************************'

                'Solo Entidades Bancarias - Renta Adelantada
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RentaAdelantada").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Dato Pago")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Número DRAM")
                            bAgregarColumnas = True
                        End If

                        newRow("Dato Pago") = obj.pDatoPago
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Número DRAM") = obj.pNumDram

                    End If

                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Dato Pago")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Número DRAM")
                            Dtable.Columns.Add("Número Operación")
                            bAgregarColumnas = True
                        End If

                        newRow("Dato Pago") = obj.pDatoPago
                        newRow("Fecha Pago") = obj.pFechaPago
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Número DRAM") = obj.pNumDram
                        newRow("Número Operación") = obj.pNumOperacion

                    End If
                End If
            End If

            '**************************************************************'
            '**************************************************************'
            '**************************************************************'

            Dtable.Rows.Add(newRow)
        Next
    End Sub

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim datosIndex() As Integer = TryCast(Session("NroPagina"), Integer())

        datosIndex(0) = oIraPag.SelectedValue
        LlenarGrilla(datosIndex(0), False)
        Session("NroPagina") = datosIndex

    End Sub

    Private Sub gvReporteIngreAnul_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvReporteIngreAnul.PageIndexChanging
        Try
            Dim nuevoValor As Integer = 0
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub gvReporteIngreAnul_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvReporteIngreAnul.RowDataBound
 
        Dim IdTipoPago As Integer
        IdTipoPago = Convert.ToInt32(ddlTipoPago_v1.SelectedValue)
        ''si es diferente de recargas virtuales ocultar los checks
        If (IdTipoPago <> ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then
            e.Row.Cells(0).Visible = False
        End If

  
        Dim flag As Boolean = False
        Dim pos As Integer = 0

        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvReporteIngreAnul.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")
            Dim datosIndex() As Integer = TryCast(Session("NroPagina"), Integer())

            _totalPaginas.Text = datosIndex(1).ToString()

            For i As Integer = 1 To datosIndex(1)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = datosIndex(0).ToString()

        End If

    End Sub

#End Region

    Protected Sub btnLimpiar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar_v1.Click
        Me.ddlOperacion_v1.SelectedValue = ""
        Me.txtFechaPago.Text = ""
        Me.ddlLote_v1.Items.Clear()
        Me.ddlTipoProceso_v1.Items.Clear()
        Me.ddlEntidad_v1.Items.Clear()
        Me.ddlTipoPago_v1.Items.Clear()
        Me.ddlLote_v1.Enabled = False
        Me.ddlTipoProceso_v1.Enabled = False
        Me.ddlEntidad_v1.Enabled = False
        Me.ddlTipoPago_v1.Enabled = False
        Me.gvReporteIngreAnul.DataSource = Nothing
        Me.gvReporteIngreAnul.DataBind()
        'ScriptManager.RegisterClientScriptBlock(Me.Page, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');",), True)
    End Sub

    Protected Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar_v1.Click
        If (Me.gvReporteIngreAnul.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Try
            Dim nombreArch As String = "RptIngrYAnul_" & Format(Now, "yyyyMMdd")
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        Catch ex As Exception
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + "Error al tratar de exportar el archivo: Mensaje: " + ex.Message))
        End Try
    End Sub

    Private Function GenerarExcel() As String
        Dim lResult As New StringBuilder
        Dim objNegSeguimiento As New clbcSeguimiento
        Dim objEntSeguimiento As New clbeSeguimiento

        If ddlOperacion_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdOperacion = Convert.ToInt32(ddlOperacion_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdOperacion = 0
        End If
        objEntSeguimiento.pFechaPago = txtFechaPago.Text.Trim()

        If ddlLote_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdLote = Convert.ToInt32(ddlLote_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdLote = 0
        End If

        If ddlEntidad_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pCodOacEntidad = ddlEntidad_v1.SelectedValue.ToString()
        Else
            objEntSeguimiento.pCodOacEntidad = "0"
        End If

        If ddlTipoPago_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdTipoPago = Convert.ToInt32(ddlTipoPago_v1.SelectedValue)
        Else
            objEntSeguimiento.pIdTipoPago = 0
        End If

        If ddlTipoProceso_v1.SelectedValue <> Nothing Then
            objEntSeguimiento.pIdReproceso = ddlTipoProceso_v1.SelectedValue
        Else
            objEntSeguimiento.pIdReproceso = "-1"
        End If

        objEntSeguimiento.pPageSize = 0
        objEntSeguimiento.pPageNumber = 0

        Dim lista As List(Of clbeSeguimiento) = objNegSeguimiento.ListaReporteIngresAnul(objEntSeguimiento)

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE " & Me.ddlOperacion_v1.SelectedItem.ToString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Lote :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
            .Append(ddlLote_v1.SelectedItem.ToString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Entidad :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
            .Append(ddlEntidad_v1.SelectedItem.ToString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Tipo Pago :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
            .Append(ddlTipoPago_v1.SelectedItem.ToString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Fecha de Proceso:")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
            .Append(txtFechaPago.Text)
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("</TABLE>")

            .Append("<TABLE border='1px'>")

            Dim bAgregarColumnas As Boolean = False
            Dim idCodOacEntidad As String = ddlEntidad_v1.SelectedValue
            Dim idTipoPago As String = ddlTipoPago_v1.SelectedValue
            Dim idOperacion As String = ddlOperacion_v1.SelectedValue

            For Each i As clbeSeguimiento In lista


                '**************************************************************'
                '**************************************************************'
                '**************************************************************'

                'Solo Cajas - Pagos en General
                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_Cajas").ToString()) Then
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Punto de Venta</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Cuenta</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pPuntoVenta.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pServicio.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumCuenta.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Punto de Venta</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Cuenta</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pPuntoVenta.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pServicio.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumCuenta.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'


                    'Solo Cajas - DAC
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_DAC").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Sap</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Punto de Venta</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cuenta Mayor</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Forma de Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodSap.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pPuntoVenta.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCuentaMayor.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFormaPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Sap</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Documento</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Documento</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cuenta Mayor</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Forma de Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodSap.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDocumento.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaDocumento.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCuentaMayor.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFormaPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'


                    'Solo Cajas - Renta Adelantada
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RentaAdelantada").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número DRAM</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Cuenta</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Canal</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Aplicación de pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDram.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumCuenta.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCanal.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pAplicPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número DRAM</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Cuenta</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDram.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumCuenta.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'


                    'Solo Cajas - Recargas Otros Servicios(Excepto DTH Prepago)
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Servicio</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Trace</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumServicio.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTrace.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Servicio</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Trace</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumServicio.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTrace.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'


                    'Solo Cajas - Recargas DTH Prepago
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Recarga</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumRecarga.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Recarga</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumRecarga.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'
                    '**************************************************************'
                    '**************************************************************'


                    'Solo ATM - Pagos en General
                ElseIf (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_Atm").ToString()) Then
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer_Id</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Servicio</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Documento</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCustomerId.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pServicio.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDocumento.ToString & "</td>")
                            lResult.Append("</tr>")
                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer_Id</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Servicio</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCustomerId.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pServicio.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'


                    'Solo ATM - Recargas
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then
                        ' If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then

                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Teléfono</TD>")
                                '.Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer_Id</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Trace</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTelefono.ToString & "</td>")
                            'lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCustomerId.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTrace.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Teléfono</TD>")
                                '.Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer_Id</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Trace</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Documento Autorizado</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTelefono.ToString & "</td>")
                            'lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCustomerId.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTrace.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDocAutorizado.ToString & "</td>")
                            lResult.Append("</tr>")
                        End If

                        'Solo ATM - Recargas (DTH - PREPAGO)
                    ElseIf (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString()) Then

                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >DNI</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Numero Documento</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Numero Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Terminal</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDni.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDocumento.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTerminal.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >DNI</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Recibo</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Numero Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Doc. Autorizado</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDni.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pRecibo.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDocAutorizado.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                    End If



                    '**************************************************************'
                    '**************************************************************'
                    '**************************************************************'


                    'Solo Mi Claro - Alignet - Pagos en General
                ElseIf (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_MiClaro").ToString()) Then
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Identificador Servicio</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdentificadorServicio.ToString & "</td>")
                            lResult.Append("</tr>")
                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Cuenta</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumCuenta.ToString & "</td>")
                            lResult.Append("</tr>")
                        End If
                    End If

                    '**************************************************************'
                    '**************************************************************'
                    '**************************************************************'
                Else

                    'Solo Entidades Bancarias - DAC
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_DAC").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Dato Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Sap</TD>")
                                ' .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Área Control + Sap</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDatoPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodSap.ToString & "</td>")
                            ' lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pAreaControlSap.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("</tr>")
                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Dato Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Sap</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Asiento</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDatoPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodSap.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDocumento.ToString & "</td>")
                            lResult.Append("</tr>")
                        End If
                    End If

                    '**************************************************************'

                    'Solo Entidades Bancarias - Pagos en General
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_PagosEnGeneral").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then

                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Dato Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer Id</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Recibo</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Transacción</TD>") 'MSG 19/06
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cta. Corriente</TD>")
                                End If
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDatoPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCustomerId.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pRecibo.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodTransaccion.ToString & "</td>") 'MSG 19/06
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCtaCorriente.ToString & "</td>")
                            End If
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Dato Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer Id</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Recibo</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Transacción</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDatoPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCustomerId.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pRecibo.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodTransaccion.ToString & "</td>")
                            lResult.Append("</tr>")
                        End If
                    End If

                    '**************************************************************'

                    'Solo Entidades Bancarias - Recargas DTH Prepago
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSGA").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoSWITCH").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasDTHPrepagoPRETUPS").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >DNI</TD>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaQiwi").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCellPower").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Recibo</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Transacción</TD>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                                    idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre del Cliente</TD>")
                                End If

                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDni.ToString & "</td>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaQiwi").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCellPower").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pRecibo.ToString & "</td>")
                            End If

                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodTransaccion.ToString & "</td>")

                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNombreCliente.ToString & "</td>")
                            End If

                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >DNI</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Recibo</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                If Not (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                        idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                        idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Transacción</TD>") 
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Transacción</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDni.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pRecibo.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            If Not (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBCP").ToString() Or
                                        idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaScotiabank").ToString() Or
                                        idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaBN").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodTransaccion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumTransaccion.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'

                    'Solo Entidades Bancarias - Recargas Otros Servicios(Excepto DTH Prepago)
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServiciosPRETUPS").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Teléfono</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Trace</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Transacción</TD>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaFinanciero").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                End If
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTelefono.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTrace.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodTransaccion.ToString & "</td>")

                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaFinanciero").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            End If
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Teléfono</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hora Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Trace</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código Transacción</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Documento Autorizado</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTelefono.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pHoraPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTrace.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodTransaccion.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDocAutorizado.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If

                    '**************************************************************'

                    'Solo Entidades Bancarias - Renta Adelantada
                    If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RentaAdelantada").ToString()) Then
                        'Ingreso
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Dato Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número DRAM</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDatoPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDram.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If

                        'Anulacion
                        If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                            If bAgregarColumnas = False Then
                                .Append("<TR>")
                                If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Codigo Entidad</TD>")
                                    .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
                                End If
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Dato Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número DRAM</TD>")
                                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número Operación</TD>")
                                .Append("</TR>")
                                bAgregarColumnas = True
                            End If

                            lResult.Append("<tr>")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadGrupoDAC").ToString()) Then
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pIdEntidad.ToString & "</td>")
                                lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pEntidad.ToString & "</td>")
                            End If
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDatoPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pFechaPago.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMoneda.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pImporte.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumDram.ToString & "</td>")
                            lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNumOperacion.ToString & "</td>")
                            lResult.Append("</tr>")

                        End If
                    End If
                End If

                '**************************************************************'
                '**************************************************************'
                '**************************************************************'

            Next


            .Append("</TABLE>")
        End With

        Return lResult.ToString()
    End Function

    Protected Sub gvReporteIngreAnul_PreRender(sender As Object, e As EventArgs) Handles gvReporteIngreAnul.PreRender
        Dim a As GridView
        Dim r As GridViewRow

        a = TryCast(sender, GridView)
        r = TryCast(a.BottomPagerRow, GridViewRow)

        If r IsNot Nothing Then
            r.Visible = True
        End If


    End Sub

    Protected Sub Go_Primera(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim datosIndex() As Integer = TryCast(Session("NroPagina"), Integer())
            datosIndex(0) = 1
            Session("NroPagina") = datosIndex
            LlenarGrilla(1, False)
            Dim list As DropDownList
            list = CType(gvReporteIngreAnul.BottomPagerRow.FindControl("paginasDropDownList_consulta"), DropDownList)
            list.SelectedValue = 1
        Catch ex As Exception
            Throw ex
        End Try


    End Sub

    Protected Sub Go_Atraz(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim datosIndex() As Integer = TryCast(Session("NroPagina"), Integer())
            Dim list As DropDownList
            datosIndex(0) = datosIndex(0) - 1

            If datosIndex(0) > 0 Then
                LlenarGrilla(datosIndex(0), False)
                list = CType(gvReporteIngreAnul.BottomPagerRow.FindControl("paginasDropDownList_consulta"), DropDownList)
                list.SelectedValue = datosIndex(0)
                Session("NroPagina") = datosIndex
            End If

        Catch ex As Exception
            Throw
        End Try


    End Sub

    Protected Sub Go_Siguiente(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim datosIndex() As Integer = TryCast(Session("NroPagina"), Integer())
            Dim list As DropDownList
            datosIndex(0) = datosIndex(0) + 1

            If datosIndex(0) < datosIndex(1) + 1 Then
                LlenarGrilla(datosIndex(0), False)
                List = CType(gvReporteIngreAnul.BottomPagerRow.FindControl("paginasDropDownList_consulta"), DropDownList)
                List.SelectedValue = datosIndex(0)
                Session("NroPagina") = datosIndex
            End If
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub Go_Ultimo(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            Dim datosIndex() As Integer = TryCast(Session("NroPagina"), Integer())
            LlenarGrilla(datosIndex(1), False)
            datosIndex(0) = datosIndex(1)
            Session("NroPagina") = datosIndex
            Dim list As DropDownList
            list = CType(gvReporteIngreAnul.BottomPagerRow.FindControl("paginasDropDownList_consulta"), DropDownList)
            list.SelectedValue = datosIndex(1)

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Private Sub Registrar()

        For Each row As GridViewRow In gvReporteIngreAnul.Rows
            Dim list = CType(gvReporteIngreAnul.BottomPagerRow.FindControl("paginasDropDownList_consulta"), DropDownList)
            ScriptManager.GetCurrent(Me).RegisterAsyncPostBackControl(list)
            Exit For
        Next

    End Sub

    Protected Sub btnGenerar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGenerar_v1.Click
        Me.gvReporteIngreAnul.PageIndex = 0
        LlenarGrilla(1, True)
    End Sub

    Protected Sub Ejecutar(sender As Object, e As EventArgs) Handles btnTrigger.Click
        Dim i As Integer = 0
    End Sub

    Private Sub LlenarHidden()

        
        Dim flag As Boolean = False
        Dim pos As Integer = 0
        Dim flagImporte As Boolean = False
        Dim posImporte As Integer = 0

        Dim flagFechaPago As Boolean = False
        Dim posFechaPago As Integer = 0

        Dim flagHoraPago As Boolean = False
        Dim posHoraPago As Integer = 0

        Dim flagTrace As Boolean = False
        Dim posTrace As Integer = 0

        Dim flagEstadoProc As Boolean = False
        Dim posEstadoProc As Integer = 0

        Dim flagDocAutorizado As Boolean = False
        Dim posDocAutorizado As Integer = 0

        Dim flagMoneda As Boolean = False
        Dim posMoneda As Integer = 0

        Dim flagCodTransac As Boolean = False
        Dim posCodTransac As Integer = 0

        Dim flagNumOperacion As Boolean = False
        Dim posNumOperacion As Integer = 0

        Dim headerText As String
        
        Try
            For i As Integer = 0 To gvReporteIngreAnul.Rows(0).Cells.Count - 1

                headerText = HttpUtility.HtmlDecode(gvReporteIngreAnul.HeaderRow.Cells(i).Text)

                If headerText = "Teléfono" Then
                    flag = True
                    pos = i
                End If

                If headerText = "Importe" Then
                    flagImporte = True
                    posImporte = i
                End If

                If headerText = "Fecha Pago" Then
                    flagFechaPago = True
                    posFechaPago = i
                End If

                If headerText = "Hora Pago" Then
                    flagHoraPago = True
                    posHoraPago = i
                End If

                If headerText = "Trace" Then
                    flagTrace = True
                    posTrace = i

                End If

                If headerText = "Estado del Proceso" Then
                    flagEstadoProc = True
                    posEstadoProc = i

                End If

                If headerText = "Documento Autorizado" Then
                    flagDocAutorizado = True
                    posDocAutorizado = i

                End If

                If headerText = "Moneda" Then
                    flagMoneda = True
                    posMoneda = i

                End If

                If headerText = "Código Transacción" Then
                    flagCodTransac = True
                    posCodTransac = i

                End If

                If headerText = "Número Operación" Then
                    flagNumOperacion = True
                    posNumOperacion = i

                End If

            Next
            

            For i As Integer = 0 To gvReporteIngreAnul.Rows.Count - 1

                If flag Then
                    Dim hdId As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdId"), HiddenField)
                    hdId.Value = gvReporteIngreAnul.Rows(i).Cells(pos).Text
                End If

                If flagImporte Then
                    Dim hdImporte As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdImporte"), HiddenField)
                    hdImporte.Value = gvReporteIngreAnul.Rows(i).Cells(posImporte).Text
                End If

                If flagFechaPago Then
                    Dim hdFechaPago As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdFechaPago"), HiddenField)
                    hdFechaPago.Value = gvReporteIngreAnul.Rows(i).Cells(posFechaPago).Text
                End If

                If flagHoraPago Then
                    Dim hdHoraPago As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdHoraPago"), HiddenField)
                    hdHoraPago.Value = gvReporteIngreAnul.Rows(i).Cells(posHoraPago).Text
                End If

                If flagTrace Then
                    Dim hdTrace As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdTrace"), HiddenField)
                    hdTrace.Value = gvReporteIngreAnul.Rows(i).Cells(posTrace).Text
                End If

                If flagEstadoProc Then
                    Dim hdEstadoProc As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdEstadoProc"), HiddenField)
                    Dim estadoproceso = HttpUtility.HtmlDecode(gvReporteIngreAnul.Rows(i).Cells(posEstadoProc).Text).Trim()
                    
                    hdEstadoProc.Value = estadoproceso

                    Dim chk_seleccion As CheckBox = CType(gvReporteIngreAnul.Rows(i).FindControl("chkSelect"), CheckBox)

                    If (estadoproceso.Equals("")) Then
                        chk_seleccion.Enabled = True
                    Else
                        chk_seleccion.Enabled = False
                    End If

                End If

                If flagDocAutorizado Then
                    Dim hdDocAutorizado As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdDocAutorizado"), HiddenField)
                    hdDocAutorizado.Value = gvReporteIngreAnul.Rows(i).Cells(posDocAutorizado).Text
                End If

                If flagMoneda Then
                    Dim hdMoneda As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdMoneda"), HiddenField)
                    hdMoneda.Value = gvReporteIngreAnul.Rows(i).Cells(posMoneda).Text
                End If

                If flagCodTransac Then
                    Dim hdCodTransac As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdCodTransac"), HiddenField)
                    hdCodTransac.Value = gvReporteIngreAnul.Rows(i).Cells(posCodTransac).Text
                End If

                If flagNumOperacion Then
                    Dim hdNumOperacion As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdNumOperacion"), HiddenField)
                    hdNumOperacion.Value = gvReporteIngreAnul.Rows(i).Cells(posNumOperacion).Text


                End If
            Next
            upd.Update()


        Catch ex As Exception
            log.Error(String.Concat("[LlenarHidden] - ", ex.ToString()))
        End Try

    End Sub


    Public Sub LlenarTable()

        
        Dim lista As New List(Of clbeConsConciListadoIngresoExtornoResponse)
        Dim codEntidad As String = ddlEntidad_v1.SelectedValue
        Dim codTipoOperacion As String = ddlOperacion_v1.SelectedValue

        Try
            For i = 0 To gvReporteIngreAnul.Rows.Count - 1
                
                Dim fila As New clbeConsConciListadoIngresoExtornoResponse()
                Dim chk_seleccion As CheckBox = CType(gvReporteIngreAnul.Rows(i).FindControl("chkSelect"), CheckBox)
                Dim hdId As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdId"), HiddenField)
                Dim hdMoneda As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdMoneda"), HiddenField)
                Dim hdImporte As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdImporte"), HiddenField)
                Dim hdFechaPago As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdFechaPago"), HiddenField)
                Dim hdHoraPago As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdHoraPago"), HiddenField)
                Dim hdTrace As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdTrace"), HiddenField)
                Dim hdCodTransac As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdEstadoProc"), HiddenField)
                Dim hdEstadoProc As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdEstadoProc"), HiddenField)

                'obtnego los datos de los campos de la grilla
                fila.ptelefono = hdId.Value
                fila.pImporte = hdImporte.Value
                fila.pFechaPago = hdFechaPago.Value
                fila.pHoraPago = hdHoraPago.Value
                fila.pTrace = hdTrace.Value
                fila.pciadv_des_estado_proc = HttpUtility.HtmlDecode(hdEstadoProc.Value).Trim()
                fila.pMoneda = hdMoneda.Value
                fila.pcod_transaccion = HttpUtility.HtmlDecode(hdCodTransac.Value).Trim()

                If codEntidad = ConfigurationManager.AppSettings("gstrCodEntidadCanalATM") Then
                    If codTipoOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion") Then
                        Dim hdDocAutorizado As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdDocAutorizado"), HiddenField)
                        fila.pdoc_autorizado = hdDocAutorizado.Value
                    End If
                Else

                    If codTipoOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion") Then
                        Dim hdDocAutorizado As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdDocAutorizado"), HiddenField)
                        fila.pdoc_autorizado = hdDocAutorizado.Value
                    Else
                        Dim hdNumOperacion As HiddenField = CType(gvReporteIngreAnul.Rows(i).FindControl("hdNumOperacion"), HiddenField)
                        fila.pNumOperacion = hdNumOperacion.Value
                    End If
                End If



                If Not IsNothing(Session("lista_telefonos_procesar")) Then
                    'lista = CType(Session("lista_telefonos_procesar"), List(Of clbeSeguimiento))
                    lista = CType(Session("lista_telefonos_procesar"), List(Of clbeConsConciListadoIngresoExtornoResponse))
                    'lista.Add(fila)
                End If

                Dim index As Integer = 0
                Dim Encontrado As Boolean = False
                
                For Each obj As clbeConsConciListadoIngresoExtornoResponse In lista 'Session("lista_telefonos_procesar")
                    If g_telef_buscar = obj.ptelefono Then
                        Encontrado = True
                        Exit For
                    End If
                    index = index + 1
                Next


                If (chk_seleccion.Checked) And fila.pciadv_des_estado_proc.ToString().Equals("") Then
                    Dim valor As String = hdId.Value

                    ''buscar y si no existe agregar
                    If (Encontrado = False) Then
                        lista.Add(fila)
                        Session("lista_telefonos_procesar") = lista
                    End If
                Else
                    ''buscar y quitar de la lista

                    If (Encontrado = True) Then
                        lista.RemoveAt(index)
                        Session("lista_telefonos_procesar") = lista
                    End If
                End If
            Next


        Catch ex As Exception
            log.Error(String.Concat("[LlenarTable] - ", ex.ToString()))
        End Try
    End Sub

    Private Function ConsultarConciliacionIngresoExtorno(ByVal objEntSeguimiento As clbeSeguimiento) As List(Of clbeConsConciListadoIngresoExtornoResponse)

        Dim objLista_response As List(Of clbeConsConciListadoIngresoExtornoResponse) '' = Nothing

        Dim idTransaccion As String = DateTime.Now.ToString("yyyyMMddHHmmssfff")

        Dim CodError As String
        Dim DesError As String

        Dim objProcesarIngresoExtornoRequest As New clbeConsConciIngresoExtornoRequest
        Dim objProcesarIngresoExtornoResponse As New clbeConsConciIngresoExtornoResponse
        Dim objBEAuditoriaREST As New clbeAuditoriaRequest
        Dim objHeaderRequest As New DataPowerRest.HeaderRequest
        Dim objAuditRequest As New AuditRequest
        Dim objServiceIngresoExtornoRest As New RestIngresoExtornoWS

        log.Info("[Inicio: ListarIngresoExtorno]")

        Try

            Try

                Dim strUserId As String = HttpContext.Current.Session("LOGIN")
                Dim usuario As String = HttpContext.Current.Session("LOGIN")
                Dim strIpApp As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
                objHeaderRequest.consumer = ConfigurationManager.AppSettings("consumer")
                objHeaderRequest.country = ConfigurationManager.AppSettings("country")
                objHeaderRequest.dispositivo = ConfigurationManager.AppSettings("dispositivo")
                objHeaderRequest.language = ConfigurationManager.AppSettings("language")
                objHeaderRequest.modulo = ConfigurationManager.AppSettings("modulo")
                objHeaderRequest.msgType = ConfigurationManager.AppSettings("msgType")
                objHeaderRequest.operation = ConfigurationManager.AppSettings("strOperationconsulta")
                objHeaderRequest.pid = idTransaccion
                objHeaderRequest.system = ConfigurationManager.AppSettings("system")
                objHeaderRequest.timestamp = DateTime.Now
                objHeaderRequest.userId = strUserId
                objHeaderRequest.wsIp = strIpApp
                Dim objArg1 As New Arg
                objArg1.Key = ConfigurationManager.AppSettings("gstrKey1")
                objArg1.Value = ConfigurationManager.AppSettings("gstrValue1")
                Dim objArg2 As New Arg
                objArg2.Key = ConfigurationManager.AppSettings("gstrKey2")
                objArg2.Value = ConfigurationManager.AppSettings("gstrValue2")

                objHeaderRequest.VarArg.Arg.Add(objArg1)
                objHeaderRequest.VarArg.Arg.Add(objArg2)


                objProcesarIngresoExtornoRequest.MessageRequest.Header.HeaderRequest = objHeaderRequest
                '--Parametros Request Body
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sIdOperacion = objEntSeguimiento.pIdOperacion
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sFechaPago = objEntSeguimiento.pFechaPago
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sIdlote = objEntSeguimiento.pIdLote
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sCodAcentidad = objEntSeguimiento.pCodOacEntidad
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sIdTipoPago = objEntSeguimiento.pIdTipoPago
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sPageSize = objEntSeguimiento.pPageSize
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sPageNumber = objEntSeguimiento.pPageNumber
                objProcesarIngresoExtornoRequest.MessageRequest.Body.sCodRepr = objEntSeguimiento.pIdReproceso

                objBEAuditoriaREST = New clbeAuditoriaRequest
                objBEAuditoriaREST.idTransaccion = idTransaccion
                objBEAuditoriaREST.ipApplication = strIpApp
                objBEAuditoriaREST.usuarioAplicacion = usuario
                objBEAuditoriaREST.applicationCodeWS = ConfigurationManager.AppSettings("strCodigoAplicacion")
                objBEAuditoriaREST.userId = strUserId
                objBEAuditoriaREST.idTransaccionNegocio = objHeaderRequest.pid
                objBEAuditoriaREST.applicationCode = ConfigurationManager.AppSettings("strCodigoAplicacion")

                objBEAuditoriaREST.timestamp = DateTime.Now
                objBEAuditoriaREST.msgid = ConfigurationManager.AppSettings("strMsgid")
                objBEAuditoriaREST.accept = ConfigurationManager.AppSettings("strAccept")
                objBEAuditoriaREST.applicationName = ConfigurationManager.AppSettings("system")

                Dim LogReportRequest As String = New JavaScriptSerializer().Serialize(objProcesarIngresoExtornoResponse)

                objProcesarIngresoExtornoResponse = objServiceIngresoExtornoRest.ConsultarConciliacionIngresoExtorno(objProcesarIngresoExtornoRequest, objBEAuditoriaREST)
                Dim LogIngresoExtornoResponse As String = New JavaScriptSerializer().Serialize(objProcesarIngresoExtornoResponse)
                log.Info(String.Format("Info ConsultarConciliacionIngresoExtorno: {0}", LogIngresoExtornoResponse))

                CodError = objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.code
                DesError = objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.message

                If objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.code.Equals("0") Then
                    log.Info(String.Format("[ConsultaIngresoExtorno Header HeaderResponse]: Consumer: {0}, Pid: {1}, Status Code: {2}, Status Message: {3}, Status Msgid: {4}, Status Type: {5}, TimeStamp: {6}, VarArg: {7}", objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Consumer, objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Pid, objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.code, objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.message, objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.msgid, objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.type, objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Timestamp, objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.VarArg))

                    If objProcesarIngresoExtornoResponse.MessageResponse.Body.sCodError.Equals("0") Then
                        objLista_response = New List(Of clbeConsConciListadoIngresoExtornoResponse)
                        objLista_response.AddRange(objProcesarIngresoExtornoResponse.MessageResponse.Body.lstMostrarIngreso)

                        log.InfoFormat("info [ConsultarConciliacionIngresoExtorno]: po_coderror {0} ", objProcesarIngresoExtornoResponse.MessageResponse.Body.sCodError)
                        log.InfoFormat("info [ConsultarConciliacionIngresoExtorno]: po_msjerror {0} ", objProcesarIngresoExtornoResponse.MessageResponse.Body.sMsjError)

                    Else
                        log.ErrorFormat("error [ConsultarConciliacionIngresoExtorno]: {0} ", objProcesarIngresoExtornoResponse.MessageResponse.Body.sMsjError)
                    End If
                Else
                    log.ErrorFormat("Error [ConsultarConciliacionIngresoExtorno]: {0} ", objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.message)

                End If
            Catch ex As Exception
                log.ErrorFormat("Error [ConsultarConciliacionIngresoExtorno]: {0} ", ex.Message)
            Finally
                objProcesarIngresoExtornoRequest = Nothing
                objProcesarIngresoExtornoResponse = Nothing
                objBEAuditoriaREST = Nothing
                objHeaderRequest = Nothing
                objAuditRequest = Nothing
            End Try


            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del botón btnProcesar_Click()")))

        Catch ex As Exception
            log.ErrorFormat("Error [ConsultarConciliacionIngresoExtorno]: {0} ", ex.Message)
        Finally
            log.Info("[ConsultarConciliacionIngresoExtorno] Fin")

        End Try

        Return objLista_response
    End Function

    Protected Sub btnProcesar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnProcesar_v1.Click
        Dim usuario As String = Session("Login")

        Try
            LlenarTable()

            ValidarAutorizacion()

        Catch ex As Exception
            log.Error(String.Concat("[ValidarAutorizacion] - ", ex.ToString()))
        End Try
        
    End Sub

    Private Function ObtenerMayorMonto() As Double
        Dim lista As New List(Of clbeConsConciListadoIngresoExtornoResponse)
        lista = CType(Session("lista_telefonos_procesar"), List(Of clbeConsConciListadoIngresoExtornoResponse))
        Dim monto_mayor As Double = 0
        Dim smonto_mayor As String = "0"
        Try
            For Each obj As clbeConsConciListadoIngresoExtornoResponse In lista 'Session("lista_telefonos_procesar")
                If monto_mayor < obj.pImporte Then
                    monto_mayor = obj.pImporte
                    smonto_mayor = monto_mayor.ToString
                    'Exit For
                End If
            Next
        Catch ex As Exception
            log.Error(String.Concat("[Function ObtenerMayorMonto] - ", ex.ToString()))
        End Try
        Return monto_mayor
    End Function


    Private Sub ValidarAutorizacion()
        Dim usuario As String = Session("Login")

        Dim sPerfiles As String
        Dim sPerfilesXJerarquia As String
        Dim sArrayPerfiles() As String
        Dim sArrayPerfilesXJerarquia() As String
        Dim sPerfilAutorizado As String
        Dim bResultado As Boolean


        Try

            sPerfiles = CType(Session("codPerfil"), String)
            sPerfilesXJerarquia = ConfigurationManager.AppSettings("strOpcPerfilesIngresoExtorno")

            sPerfilAutorizado = ""
            If sPerfiles.Length > 0 Then
                If sPerfilesXJerarquia.Length > 0 Then
                    sArrayPerfiles = sPerfiles.Split(","c)
                    sArrayPerfilesXJerarquia = sPerfilesXJerarquia.Split("|"c)

                    For Each sPerfilJerarquico As String In sArrayPerfilesXJerarquia
                        For Each sPerfil As String In sArrayPerfiles
                            If sPerfilJerarquico = sPerfil Then
                                sPerfilAutorizado = sPerfilJerarquico
                                Exit For
                            End If
                        Next
                        If sPerfilAutorizado <> "" Then
                            Exit For
                        End If
                    Next

                    If sPerfilAutorizado = "" Then
                        sPerfilAutorizado = "1"
                    End If
                Else
                    sPerfilAutorizado = "1"
                End If
            Else
                sPerfilAutorizado = "1"
            End If

            ''Invocar el servicio procesar para que primero evalue los perfiles

            bResultado = RealizarExtornoIngreso(sPerfilAutorizado)

            If Not bResultado Then

                ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAutenticacion", "ValidaLogin('gConstKeyStrCodTransac')", True)

                'sino cambiar el estado de proceso a Enviado a Procesar
            Else
                Dim headerText As String = String.Empty
                Dim pos As Integer = 0
                Dim flag As Boolean = False

                For i As Integer = 0 To gvReporteIngreAnul.Rows(0).Cells.Count - 1

                    headerText = HttpUtility.HtmlDecode(gvReporteIngreAnul.HeaderRow.Cells(i).Text)

                    If headerText = "Estado del Proceso" Then
                        flag = True
                        pos = i
                        Exit For
                    End If
                Next
                ''cambiar el estado a Enviado a Procesar

                If (flag) Then
                    Dim dtDatos As New DataTable
                    For Each row As GridViewRow In gvReporteIngreAnul.Rows
                        If row.RowType = DataControlRowType.DataRow Then
                            Dim sEstadoNuevo As String = ""
                            Dim chkRow As CheckBox = TryCast(row.Cells(0).FindControl("chkSelect"), CheckBox)
                            Dim hdEstadoProc As HiddenField = TryCast(row.Cells(pos).FindControl("hdEstadoProc"), HiddenField)

                            If chkRow.Checked Then
                                '--Cambiar valor estado
                                sEstadoNuevo = "Enviado a Procesar"
                                hdEstadoProc.Value = sEstadoNuevo
                                gvReporteIngreAnul.Rows(row.RowIndex).Cells(pos).Text = sEstadoNuevo
                                row.Enabled = False
                                chkRow.Checked = False
                            End If
                        End If
                    Next
                    upd.Update()
                End If

            End If


        Catch ex As Exception
            log.Error(String.Concat("[ValidarAutorizacion] - ", ex.ToString()))
        End Try
    End Sub


    Public Function RealizarExtornoIngreso(ByVal strPerfil As String) As Boolean
        Dim smonto_mayor As Double = 0
        Dim Fecha_Actual As String = DateTime.Now.ToString("dd/MM/yyyy")
        Dim Hora_Actual As String = DateTime.Now.ToString("hh:mm:ss")
        Dim usuario As String = Session("Login")

        smonto_mayor = ObtenerMayorMonto()

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del botón btnProcesar_Click()")))

        Dim lista As New List(Of clbeConsConciListadoIngresoExtornoResponse)
        lista = CType(Session("lista_telefonos_procesar"), List(Of clbeConsConciListadoIngresoExtornoResponse))

        Try

            '---Armar el obj request
            Dim objRequestPocesar As New clbeProcesarIngresoExtornoRequest
            Dim objListDetProcesar As New List(Of clbeDetalleProcesarIngresoAnulaciones)

            Dim codEntidad As String = ddlEntidad_v1.SelectedValue
            Dim strDesEntidad As String = ddlEntidad_v1.SelectedItem.Text
            Dim strCodCanal As String = ""
            Dim strsCodigoDeudor As String = ""
            Dim strCodParamCanal As String = ""

            If codEntidad = ConfigurationManager.AppSettings("gstrCodEntidadCanalATM") Then
                strCodCanal = ConfigurationManager.AppSettings("gstrCodCanalATM")
                strCodParamCanal = ConfigurationManager.AppSettings("gstrCodParamCanalATM")
            Else
                strCodCanal = ConfigurationManager.AppSettings("gstrCodCanalENTIDADES")
                strCodParamCanal = ConfigurationManager.AppSettings("gstrCodParamCanalENTIDADES")
            End If
            ''para obtener el codDeudor, deboobtener de la tabla parametro
            Dim objInput As New clbeParametro()
            objInput.COD_PARAMETRO_DET = strCodParamCanal
            objInput.DES_COMENTARIO = String.Empty

            Dim objNeg As New clbcParametro()
            Dim listapar As List(Of clbeParametro) = objNeg.consultarParametros(objInput)
            Dim objfila As New clbeParametro

            If listapar.Count > 0 Then
                For Each objCantidad_ws In listapar
                    If objCantidad_ws.DES_PARAMETRO_DET.ToUpper = strDesEntidad.ToUpper Then
                        strsCodigoDeudor = objCantidad_ws.VALOR
                        Exit For
                    End If
                Next
            End If

            For Each row As clbeConsConciListadoIngresoExtornoResponse In lista

                Dim cbleAnulaDetalle As New clbeProcesarListDetalleIngresoExtornoRequest
                Dim objDetProcesar As New clbeDetalleProcesarIngresoAnulaciones

                Dim sTelef As String = 1
                Dim sNroDoc As String = 1
                Dim sImport As String = ""
                Dim sDocAutori As String = ""
                Dim sCustomerId As String = 0
                Dim sMone As String = ""
                Dim strTrace As String = ""
                Dim fecha_pago As String = ""
                Dim hora_pago As String = ""
                Dim sCodTransac As String = ""
                Dim sCodRecarga As String = 0

                sTelef = row.ptelefono
                sImport = row.pImporte
                sCustomerId = row.pcustomer_id
                sDocAutori = row.pdoc_autorizado
                strTrace = row.pTrace
                fecha_pago = row.pFechaPago
                hora_pago = row.pHoraPago
                sCodTransac = row.pcod_transaccion
                sMone = row.pMoneda

                objDetProcesar.sCodDeudor = strsCodigoDeudor
                objDetProcesar.sCodRecarga = String.Empty
                objDetProcesar.sTelefono = sTelef
                objDetProcesar.sCustomerId = sCustomerId '' "1"
                objDetProcesar.sNroDoc = String.Empty
                objDetProcesar.sTipoLinea = String.Empty
                objDetProcesar.sMoneda = sMone 
                objDetProcesar.sImporte = sImport
                objDetProcesar.sImporteProc = String.Empty
                objDetProcesar.sFecPago = fecha_pago ''.Substring(0, 10) 
                objDetProcesar.sHoraPago = hora_pago
                objDetProcesar.sTrace = strTrace
                objDetProcesar.sCodTransac = sCodTransac
                objDetProcesar.sDocAutorizado = sDocAutori
                objDetProcesar.sCodEstadoProc = ConfigurationManager.AppSettings("gstrKeyCodEstadoProceso")
                objDetProcesar.sDesEstadoProc = ConfigurationManager.AppSettings("gstrKeyDesEstadoProceso")

                objDetProcesar.sUsuReg = usuario ''ConfigurationManager.AppSettings("LoginPrueba") '' "A" '-------?


                objListDetProcesar.Add(objDetProcesar)

            Next


            '---Armar el obj REQUEST CAB 
            Dim objCabProcesar As New clbeCabeceraProcesarIngresoAnulaciones
            Dim sProcesoDes As String = ""
            objCabProcesar.slstPerfil = strPerfil
            objCabProcesar.dMonto = smonto_mayor
            objCabProcesar.sUnidad = ConfigurationManager.AppSettings("gstrKeyUnidad")
            objCabProcesar.sModalidad = ConfigurationManager.AppSettings("gstrKeyModalidad")
            objCabProcesar.sTipoTelefono = ConfigurationManager.AppSettings("gstrKeyTipoTelefono")
            objCabProcesar.sCanal = strCodCanal
            objCabProcesar.sTipoOperacion = ddlOperacion_v1.SelectedValue
            objCabProcesar.sNomArcCarga = String.Empty
            objCabProcesar.sNomArcEnvio = String.Empty
            objCabProcesar.sTipoEjecucion = ConfigurationManager.AppSettings("gstrKeyTipoEjecucion")
            objCabProcesar.sLote = ddlLote_v1.SelectedValue
            objCabProcesar.sOperacionDes = ddlOperacion_v1.SelectedItem.Text
            objCabProcesar.sOperacionCod = ddlOperacion_v1.SelectedValue
            objCabProcesar.sFecConc = txtFechaPago.Text.Trim()
            If ddlTipoProceso_v1.SelectedItem.Text = ConfigurationManager.AppSettings("gstrPROCESO_AUT_TILDE") Then
                sProcesoDes = ConfigurationManager.AppSettings("gstrPROCESO_AUT") '"PROCESO AUTOMATICO"
            End If
            objCabProcesar.sProcesoDes = sProcesoDes
            objCabProcesar.sProcesoCod = ddlTipoProceso_v1.SelectedValue
            objCabProcesar.sEntidadDes = ddlEntidad_v1.SelectedItem.Text
            objCabProcesar.sEntidadCod = ddlEntidad_v1.SelectedValue
            objCabProcesar.sTipoPagoDes = ddlTipoPago_v1.SelectedItem.Text
            objCabProcesar.sTipoPagoCod = ddlTipoPago_v1.SelectedValue
            objCabProcesar.sCodigoDeudor = strsCodigoDeudor
            objCabProcesar.sEstadoProceso = ConfigurationManager.AppSettings("gstrKeyEstadoProceso") '"1" '--?
            objCabProcesar.sFecCarga = Fecha_Actual
            objCabProcesar.sFecEnvioSap = Fecha_Actual
            objCabProcesar.sUsuarioReg = usuario
            objCabProcesar.sTbIngrAnuDet = ConfigurationManager.AppSettings("gstrKeyTbIngrAnuDet")


            Dim codigo_valida As String = ""
            If objListDetProcesar.Count > 0 Then
                ProcesarIngresoAnulacion(objCabProcesar, objListDetProcesar, codigo_valida)
            End If
            If codigo_valida = "0" Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            Dim sMensaje As String
            sMensaje = ex.ToString.Substring(0, 100) + "..."
            Utils.mensaje(Me, sMensaje)
            Return False
        End Try

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del botón btnProcesar_Click()")))
    End Function


    Private Sub MostrarDatosGrilla_WS(ByVal idOperacion As String, ByVal idCodOacEntidad As String, ByVal idTipoPago As String, ByVal listaSeguimiento As List(Of clbeConsConciListadoIngresoExtornoResponse), ByRef Dtable As DataTable)

        Dim bAgregarColumnas As Boolean = False
        Dtable = New DataTable
        For Each obj As clbeConsConciListadoIngresoExtornoResponse In listaSeguimiento
            Dim newRow As DataRow
            newRow = Dtable.NewRow

            'Solo ATM - Pagos en General
            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_Atm").ToString()) Then

                'Solo ATM - Recargas (Otros Servicios)
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString()) Then

                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Código Transacción")

                            Dtable.Columns.Add("Estado del Proceso")
                            Dtable.Columns.Add("Documento SAP")
                            Dtable.Columns.Add("Motivo")

                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.ptelefono
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = CDate(Left(obj.pFechaPago, 10)).ToString("dd/MM/yyyy")
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace
                        newRow("Código Transacción") = obj.pcod_transaccion

                        newRow("Estado del Proceso") = obj.pciadv_des_estado_proc
                        newRow("Documento SAP") = obj.pciadv_doc_sap
                        newRow("Motivo") = obj.pciadv_motivo

                    End If
                    'Anulacion
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Código Transacción")
                            Dtable.Columns.Add("Documento Autorizado")

                            Dtable.Columns.Add("Estado del Proceso")
                            Dtable.Columns.Add("Documento SAP")
                            Dtable.Columns.Add("Motivo")

                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.ptelefono
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = CDate(Left(obj.pFechaPago, 10)).ToString("dd/MM/yyyy")
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace
                        newRow("Código Transacción") = obj.pcod_transaccion
                        newRow("Documento Autorizado") = obj.pdoc_autorizado

                        newRow("Estado del Proceso") = obj.pciadv_des_estado_proc
                        newRow("Documento SAP") = obj.pciadv_doc_sap
                        newRow("Motivo") = obj.pciadv_motivo

                    End If
                End If

            Else

                'Solo Entidades Bancarias - Recargas Otros Servicios(Excepto DTH Prepago)
                If (idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServicios").ToString() Or idTipoPago = ConfigurationManager.AppSettings("codTipoPago_RecargasOtrosServiciosPRETUPS").ToString()) Then
                    'Ingreso
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionIngreso").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Código Transacción")
                            If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaFinanciero").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 'MSG 19/06 
                                Dtable.Columns.Add("Número Operación")
                            End If

                            Dtable.Columns.Add("Estado del Proceso")
                            Dtable.Columns.Add("Documento SAP")
                            Dtable.Columns.Add("Motivo")

                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.ptelefono
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = CDate(Left(obj.pFechaPago, 10)).ToString("dd/MM/yyyy")
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace
                        newRow("Código Transacción") = obj.pcod_transaccion
                        If (idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaFinanciero").ToString() Or
                                idCodOacEntidad = ConfigurationManager.AppSettings("codOacEntidad_EntidadBancariaCajaHuancayo").ToString()) Then 'MSG 19/06
                            newRow("Número Operación") = obj.pNumOperacion
                        End If

                        newRow("Estado del Proceso") = obj.pciadv_des_estado_proc
                        newRow("Documento SAP") = obj.pciadv_doc_sap
                        newRow("Motivo") = obj.pciadv_motivo

                    End If

                    'Anulacion - 
                    If (idOperacion = ConfigurationManager.AppSettings("codOperacionAnulacion").ToString()) Then

                        If bAgregarColumnas = False Then
                            Dtable.Columns.Add("Teléfono")
                            Dtable.Columns.Add("Moneda")
                            Dtable.Columns.Add("Importe")
                            Dtable.Columns.Add("Fecha Pago")
                            Dtable.Columns.Add("Hora Pago")
                            Dtable.Columns.Add("Trace")
                            Dtable.Columns.Add("Código Transacción")
                            Dtable.Columns.Add("Documento Autorizado")
 
                            Dtable.Columns.Add("Estado del Proceso")
                            Dtable.Columns.Add("Documento SAP")
                            Dtable.Columns.Add("Motivo")

                            bAgregarColumnas = True
                        End If

                        newRow("Teléfono") = obj.ptelefono
                        newRow("Moneda") = obj.pMoneda
                        newRow("Importe") = obj.pImporte
                        newRow("Fecha Pago") = CDate(Left(obj.pFechaPago, 10)).ToString("dd/MM/yyyy")
                        newRow("Hora Pago") = obj.pHoraPago
                        newRow("Trace") = obj.pTrace
                        newRow("Código Transacción") = obj.pcod_transaccion
                        newRow("Documento Autorizado") = obj.pdoc_autorizado

                        newRow("Estado del Proceso") = obj.pciadv_des_estado_proc
                        newRow("Documento SAP") = obj.pciadv_doc_sap
                        newRow("Motivo") = obj.pciadv_motivo
   

                    End If
                End If

            End If

            Dtable.Rows.Add(newRow)
        Next
    End Sub

    Private Sub ProcesarIngresoAnulacion(ByVal objCAB As clbeCabeceraProcesarIngresoAnulaciones, ByVal objlstDET As List(Of clbeDetalleProcesarIngresoAnulaciones), ByRef codigo_valida As String)
        '--------------------------------Servicio POST - ProcesarIngresoExtorno
        '-----------------------------------------------------------------------------
        Dim objProcesarIngresoExtornoRequest As New clbeProcesarIngresoExtornoRequest
        Dim objProcesarIngresoExtornoResponse As New clbeProcesarIngresoExtornoResponse
        Dim objBEAuditoriaREST As New clbeAuditoriaRequest
        Dim objHeaderRequest As New DataPowerRest.HeaderRequest
        Dim objAuditRequest As New AuditRequest
        Dim objServiceIngresoExtornoRest As New RestIngresoExtornoWS
        Dim codigo_rpta As String

        Dim idTransaccion As String = DateTime.Now.ToString("yyyyMMddHHmmssfff")
        Try
            '----Header
            Dim strUserId As String = HttpContext.Current.Session("LOGIN")
            Dim usuario As String = HttpContext.Current.Session("LOGIN")
            Dim strIpApp As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
            objHeaderRequest.consumer = ConfigurationManager.AppSettings("consumer")
            objHeaderRequest.country = ConfigurationManager.AppSettings("country")
            objHeaderRequest.dispositivo = ConfigurationManager.AppSettings("dispositivo")
            objHeaderRequest.language = ConfigurationManager.AppSettings("language")
            objHeaderRequest.modulo = ConfigurationManager.AppSettings("modulo")
            objHeaderRequest.msgType = ConfigurationManager.AppSettings("msgType")
            objHeaderRequest.operation = ConfigurationManager.AppSettings("strOperationconsulta")
            objHeaderRequest.pid = idTransaccion
            objHeaderRequest.system = ConfigurationManager.AppSettings("system")
            objHeaderRequest.timestamp = DateTime.Now
            objHeaderRequest.userId = strUserId
            objHeaderRequest.wsIp = strIpApp
            Dim objArg1 As New Arg
            objArg1.Key = ConfigurationManager.AppSettings("gstrKey1")
            objArg1.Value = ConfigurationManager.AppSettings("gstrValue1")
            Dim objArg2 As New Arg
            objArg2.Key = ConfigurationManager.AppSettings("gstrKey2")
            objArg2.Value = ConfigurationManager.AppSettings("gstrValue2")
            objHeaderRequest.VarArg.Arg.Add(objArg1)
            objHeaderRequest.VarArg.Arg.Add(objArg2)
            objProcesarIngresoExtornoRequest.MessageRequest.Header.HeaderRequest = objHeaderRequest
            '-----Body 
            objProcesarIngresoExtornoRequest.MessageRequest.Body.slstPerfil = objCAB.slstPerfil
            objProcesarIngresoExtornoRequest.MessageRequest.Body.dMonto = objCAB.dMonto
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sUnidad = objCAB.sUnidad
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sModalidad = objCAB.sModalidad
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sTipoTelefono = objCAB.sTipoTelefono
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sCanal = objCAB.sCanal
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sTipoOperacion = objCAB.sTipoOperacion
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sNomArcCarga = objCAB.sNomArcCarga
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sNomArcEnvio = objCAB.sNomArcEnvio
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sTipoEjecucion = objCAB.sTipoEjecucion
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sLote = objCAB.sLote
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sOperacionDes = objCAB.sOperacionDes
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sOperacionCod = objCAB.sOperacionCod
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sFecConc = objCAB.sFecConc
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sProcesoDes = objCAB.sProcesoDes
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sProcesoCod = objCAB.sProcesoCod
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sEntidadDes = objCAB.sEntidadDes
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sEntidadCod = objCAB.sEntidadCod
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sTipoPagoDes = objCAB.sTipoPagoDes
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sTipoPagoCod = objCAB.sTipoPagoCod
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sCodigoDeudor = objCAB.sCodigoDeudor
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sEstadoProceso = objCAB.sEstadoProceso
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sFecCarga = objCAB.sFecCarga
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sFecEnvioSap = objCAB.sFecEnvioSap
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sUsuarioReg = objCAB.sUsuarioReg
            objProcesarIngresoExtornoRequest.MessageRequest.Body.sTbIngrAnuDet = objCAB.sTbIngrAnuDet

            For Each item As clbeDetalleProcesarIngresoAnulaciones In objlstDET
                Dim cbleAnulaDetalle As New clbeProcesarListDetalleIngresoExtornoRequest

                cbleAnulaDetalle.sCodDeudor = item.sCodDeudor
                cbleAnulaDetalle.sCodRecarga = item.sCodRecarga
                cbleAnulaDetalle.sTelefono = item.sTelefono
                cbleAnulaDetalle.sCustomerId = item.sCustomerId
                cbleAnulaDetalle.sNroDoc = item.sNroDoc
                cbleAnulaDetalle.sTipoLinea = item.sTipoLinea
                cbleAnulaDetalle.sMoneda = item.sMoneda
                cbleAnulaDetalle.sImporte = item.sImporte
                cbleAnulaDetalle.sImporteProc = item.sImporteProc
                cbleAnulaDetalle.sFecPago = item.sFecPago
                cbleAnulaDetalle.sHoraPago = item.sHoraPago.Trim
                cbleAnulaDetalle.sTrace = item.sTrace
                cbleAnulaDetalle.sCodTransac = item.sCodTransac
                cbleAnulaDetalle.sDocAutorizado = item.sDocAutorizado
                cbleAnulaDetalle.sCodEstadoProc = item.sCodEstadoProc
                cbleAnulaDetalle.sDesEstadoProc = item.sDesEstadoProc
                cbleAnulaDetalle.sUsuReg = item.sUsuReg
                objProcesarIngresoExtornoRequest.MessageRequest.Body.lstAnulaDetalle.Add(cbleAnulaDetalle)
            Next

            objBEAuditoriaREST = New clbeAuditoriaRequest
            objBEAuditoriaREST.idTransaccion = idTransaccion
            objBEAuditoriaREST.ipApplication = strIpApp
            objBEAuditoriaREST.usuarioAplicacion = usuario
            objBEAuditoriaREST.applicationCodeWS = ConfigurationManager.AppSettings("strCodigoAplicacion")
            objBEAuditoriaREST.userId = strUserId
            objBEAuditoriaREST.idTransaccionNegocio = objHeaderRequest.pid
            objBEAuditoriaREST.applicationCode = ConfigurationManager.AppSettings("strCodigoAplicacion")
            objBEAuditoriaREST.timestamp = DateTime.Now
            objBEAuditoriaREST.msgid = ConfigurationManager.AppSettings("strMsgid")
            objBEAuditoriaREST.accept = ConfigurationManager.AppSettings("strAccept")

            objProcesarIngresoExtornoResponse = objServiceIngresoExtornoRest.ProcesarIngresoExtorno(objProcesarIngresoExtornoRequest, objBEAuditoriaREST)
            codigo_rpta = objProcesarIngresoExtornoResponse.MessageResponse.Body.sCodigoRpta
            codigo_valida = objProcesarIngresoExtornoResponse.MessageResponse.Body.sValidacion
            If (codigo_valida.ToLower) = "ok" Then
                codigo_valida = "1"
            End If

            Dim sMensaje As String = ""
            Dim strCodTransac As String = ConfigurationManager.AppSettings("strOpcAudPRIA")
            Dim strvProceso As String = ConfigurationManager.AppSettings("strOpcAudPRIA_Des")
            Dim webBase = New WebBase
            If (objProcesarIngresoExtornoResponse.MessageResponse.Body.sCodigoRpta = "0") Then
                'registrar auditoria
                webBase.registrarAuditoria(strCodTransac, strvProceso, "", "")

                sMensaje = "Procesado Correctamente."
                Session("lista_telefonos_procesar") = Nothing

            Else
                sMensaje = objProcesarIngresoExtornoResponse.MessageResponse.Body.sMensajeRespuesta
            End If
 
            If (IsNothing(sMensaje)) Then
                sMensaje = ""
            End If

            Utils.mensaje(Me, sMensaje)
        Catch ex As Exception
            log.ErrorFormat("Error [ProcesarIngresoAnulacion]: {0} ", ex.Message)
            Utils.mensaje(Me, ex.ToString)
        Finally
            objProcesarIngresoExtornoRequest = Nothing
            objProcesarIngresoExtornoResponse = Nothing
            objBEAuditoriaREST = Nothing
            objHeaderRequest = Nothing
            objAuditRequest = Nothing
        End Try

    End Sub


  

End Class