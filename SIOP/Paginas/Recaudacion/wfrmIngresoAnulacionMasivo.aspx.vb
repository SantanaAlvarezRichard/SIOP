Imports System.IO
Imports log4net
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.WS
Imports System.Web.Script.Serialization
Imports System.Collections

Public Class wfrmIngresoAnulacionMasivo
    Inherits System.Web.UI.Page
#Region "--- VARIABLES ---"
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmIngresoAnulacionMasivo))
    Private IrPase As Boolean = False
    Private CadReporte As StringBuilder = Nothing
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio Load Page ")))
        If Not (Page.IsPostBack) Then
            Inicializar()
            txtFechaDesde.Text = Date.Now.ToString("dd/MM/yyyy")
            txtFechaHasta.Text = Date.Now.ToString("dd/MM/yyyy")
            gvDescargaIngresoAnulacion.DataSource = Nothing
            gvDescargaIngresoAnulacion.DataBind()
        End If
        If (gvDescargaIngresoAnulacion.Rows.Count > 0) Then
            ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAlerta", "$('#divPaginacionConsultar').show();Fnc_EjecutarPaginacion();", True)
        End If
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin Load Page ")))
    End Sub

    Protected Sub ddlCanal_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlCanal.SelectedIndexChanged
        Dim sCodCanal As String = ddlCanal.SelectedItem.Value.ToString.Trim
        CargarTitulosGrilla(sCodCanal)
        btnProcesar.Visible = False
        btnCancelar.Visible = False
        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "$('#lblFile').val('');", True)
    End Sub

    Protected Sub ddlTipoAjuste_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlTipoAjuste.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub


    Protected Sub btnCancelar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar.Click
        Dim sCodCanal As String = ddlCanal.SelectedItem.Value.ToString.Trim
        CargarTitulosGrilla(sCodCanal)
    End Sub

    Protected Sub btnProcesar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnProcesar.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del botón btnProcesar_Click()")))
        Dim sPerfiles As String
        Dim sPerfilesXJerarquia As String
        Dim sArrayPerfiles() As String
        Dim sArrayPerfilesXJerarquia() As String
        Dim sPerfilAutorizado As String
        If (gvCargaIngreAnul.Rows.Count >= 1) Then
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
                Dim objListDetProcesar As New List(Of clbeDetalleProcesarIngresoAnulaciones)
                Dim dtDatos As New DataTable
                Dim sNamesColumns As String = ConfigurationManager.AppSettings(ddlCanal.SelectedValue)
                Dim arr_columnsWebConfig As String() = sNamesColumns.Split(",")
                For i As Integer = 0 To arr_columnsWebConfig.Length - 1
                    dtDatos.Columns.Add(arr_columnsWebConfig(i).ToString.Trim)
                Next
                dtDatos.Columns.Add("Estado|1")
                Dim FechaActual As Date
                Dim ArreMontos As List(Of Double) = New List(Of Double)
                For Each row As GridViewRow In gvCargaIngreAnul.Rows
                    If row.RowType = DataControlRowType.DataRow Then
                        Dim sEstadoNuevo As String = "Pendiente"
                        Dim chkRow As CheckBox = TryCast(row.Cells(0).FindControl("chkSelector"), CheckBox)
                        Dim objDetProcesar As New clbeDetalleProcesarIngresoAnulaciones
                        If chkRow.Checked Then
                            sEstadoNuevo = "Enviado a Procesar"            
                            Dim cbleAnulaDetalle As New clbeProcesarListDetalleIngresoExtornoRequest
                            Dim sCodigoDeudor As String = 10
                            Dim iTelef As Long = 0
                            Dim sNroDoc As String = ""
                            Dim mImport As String = "0"
                            Dim sDocAutori As String = ""
                            Dim sMone As String = ""
                            Dim strTrace As String = ""
                            Dim sFechaTrans As String = "01/01/1900"
                            Dim sHoraTrans As String = "00:00:00"
                            Dim sCodTrans As String = ""
                            If arr_columnsWebConfig.Length > 0 Then
                                If (ddlCanal.SelectedValue = "1" Or ddlCanal.SelectedValue = "2") Then
                                    sCodigoDeudor = row.Cells(10).Text
                                    iTelef = row.Cells(2).Text
                                    sMone = row.Cells(8).Text
                                    mImport = row.Cells(3).Text
                                    sFechaTrans = row.Cells(4).Text
                                    sHoraTrans = row.Cells(5).Text
                                    strTrace = row.Cells(7).Text
                                    sCodTrans = row.Cells(9).Text
                                    sDocAutori = row.Cells(6).Text
                                ElseIf (ddlCanal.SelectedValue = "3") Then
                                    sCodigoDeudor = row.Cells(8).Text
                                    iTelef = row.Cells(1).Text
                                    sMone = row.Cells(7).Text
                                    mImport = row.Cells(2).Text
                                    sFechaTrans = row.Cells(3).Text
                                    sHoraTrans = row.Cells(4).Text
                                    strTrace = row.Cells(6).Text
                                    sDocAutori = row.Cells(5).Text
                                Else
                                    sCodigoDeudor = row.Cells(3).Text
                                    sNroDoc = row.Cells(4).Text
                                    sMone = row.Cells(8).Text
                                    mImport = row.Cells(7).Text
                                    sFechaTrans = row.Cells(5).Text
                                    sHoraTrans = row.Cells(10).Text
                                    strTrace = row.Cells(11).Text
                                    sCodTrans = row.Cells(9).Text
                                    sDocAutori = row.Cells(6).Text
                                End If
                            End If
                            If (sHoraTrans.Trim = "") Then
                                sHoraTrans = "00:00:00"
                            End If
                            objDetProcesar.sCodDeudor = Server.HtmlDecode(sCodigoDeudor)
                            objDetProcesar.sCodRecarga = Server.HtmlDecode(sNroDoc)
                            objDetProcesar.sTelefono = iTelef.ToString()
                            objDetProcesar.sCustomerId = ConfigurationManager.AppSettings("sCustomerIdDetalle")
                            objDetProcesar.sNroDoc = Server.HtmlDecode(sNroDoc)
                            objDetProcesar.sTipoLinea = ""
                            objDetProcesar.sMoneda = Server.HtmlDecode(sMone)
                            Dim dImporte As Decimal = 0
                            dImporte = Convert.ToDouble(mImport)
                            ArreMontos.Add(dImporte)
                            objDetProcesar.sImporte = mImport
                            objDetProcesar.sImporteProc = 0
                            objDetProcesar.sFecPago = Server.HtmlDecode(sFechaTrans)
                            objDetProcesar.sHoraPago = Server.HtmlDecode(sHoraTrans)
                            objDetProcesar.sTrace = Server.HtmlDecode(strTrace)
                            objDetProcesar.sCodTransac = Server.HtmlDecode(sCodTrans)
                            objDetProcesar.sDocAutorizado = Server.HtmlDecode(sDocAutori)
                            objDetProcesar.sCodEstadoProc = ConfigurationManager.AppSettings("strKeyEstProcesar")
                            objDetProcesar.sDesEstadoProc = ConfigurationManager.AppSettings("strKeyDesEstProcesar")
                            objDetProcesar.sUsuReg = ConfigurationManager.AppSettings("LoginPrueba")
                            FechaActual = Date.Today
                            objListDetProcesar.Add(objDetProcesar)
                        Else
                            sEstadoNuevo = row.Cells(arr_columnsWebConfig.Length + 1).Text.ToString.Trim
                        End If
                        Dim FilaDT As DataRow = dtDatos.NewRow()
                        Dim indice As Integer = 0
                        While (indice <= arr_columnsWebConfig.Length - 1)
                            Dim sNoombreColumna, sValorCelda As String
                            sNoombreColumna = arr_columnsWebConfig(indice).Trim
                            sValorCelda = row.Cells(indice + 1).Text.ToString.Trim
                            sValorCelda = Server.HtmlDecode(sValorCelda)
                            FilaDT(sNoombreColumna) = IIf(sValorCelda = "", "", sValorCelda)
                            indice = indice + 1
                        End While
                        FilaDT("Estado|1") = sEstadoNuevo
                        dtDatos.Rows.Add(FilaDT)
                    End If
                Next
                Dim LogLstDetProcesar As String = New JavaScriptSerializer().Serialize(objListDetProcesar)
                log.Info(String.Format("Info LogLstDetProcesar: {0}", LogLstDetProcesar))
                ArreMontos.Sort()
                Dim objCabProcesar As New clbeCabeceraProcesarIngresoAnulaciones
                Dim sListadoPerfil As String = ""
                Dim dMonto As Double = 0
                Dim sUnidad As String = ""
                Dim sModalidad As String = ""
                Dim sTipoTelefono As String = ""
                Dim sArchivoEnvioName As String = ""
                Dim sEntidadDes As String = ""
                Dim sEntidadCod As String = "0"
                If (ddlCanal.SelectedValue = "1" Or ddlCanal.SelectedValue = "2") Then
                    sListadoPerfil = sPerfilAutorizado
                    If (ArreMontos.Count > 0) Then
                        dMonto = ArreMontos(ArreMontos.Count - 1)
                    End If
                    sUnidad = ConfigurationManager.AppSettings("strKeyUnidadProcesar")
                    sModalidad = ConfigurationManager.AppSettings("strKeyModalidadProcesar")
                    sTipoTelefono = ""
                    sArchivoEnvioName = "ENT_"
                ElseIf (ddlCanal.SelectedValue = "3") Then
                    sArchivoEnvioName = ddlCanal.SelectedItem.Text + "_"
                Else
                    sArchivoEnvioName = ddlCanal.SelectedItem.Text + "_"
                    sEntidadDes = ""
                    sEntidadCod = "0"
                End If
                objCabProcesar.slstPerfil = sListadoPerfil
                objCabProcesar.dMonto = dMonto
                objCabProcesar.sUnidad = sUnidad
                objCabProcesar.sModalidad = sModalidad
                objCabProcesar.sTipoTelefono = sTipoTelefono
                objCabProcesar.sCanal = ddlCanal.SelectedValue.Trim
                objCabProcesar.sTipoOperacion = ddlTipoAjuste.SelectedItem.Text
                Dim sNombreFile As String = ""
                Dim sNomFile As String = lblFile.Text
                Dim VectPathFile As String() = {}
                VectPathFile = sNomFile.Split("\")
                If (VectPathFile.Length > 0) Then
                    sNombreFile = VectPathFile(VectPathFile.Length - 1)
                End If
                objCabProcesar.sNomArcCarga = sNombreFile
                Dim sFechaActual As String
                FechaActual = Date.Today
                sFechaActual = Format(FechaActual, "dd/MM/yyyy")
                sArchivoEnvioName = sArchivoEnvioName + "" + ddlTipoAjuste.SelectedItem.Text.ToUpper + "_" + sFechaActual + ".xls"
                objCabProcesar.sNomArcEnvio = sArchivoEnvioName + ""
                objCabProcesar.sTipoEjecucion = ConfigurationManager.AppSettings("strTipoEjecucionProcesar")
                objCabProcesar.sLote = ConfigurationManager.AppSettings("strLoteProcesar")
                objCabProcesar.sOperacionDes = ddlTipoAjuste.SelectedItem.Text
                objCabProcesar.sOperacionCod = ddlTipoAjuste.SelectedValue
                objCabProcesar.sFecConc = Format(FechaActual, "dd/MM/yyyy")
                objCabProcesar.sProcesoDes = ConfigurationManager.AppSettings("strDesProcesar")
                objCabProcesar.sProcesoCod = ConfigurationManager.AppSettings("strCodProcesar")
                objCabProcesar.sEntidadDes = sEntidadDes
                objCabProcesar.sEntidadCod = sEntidadCod
                objCabProcesar.sTipoPagoDes = ConfigurationManager.AppSettings("strTipoPagoDesProcesar")
                objCabProcesar.sTipoPagoCod = ConfigurationManager.AppSettings("strTipoPagoCodProcesar")
                objCabProcesar.sCodigoDeudor = ConfigurationManager.AppSettings("strCodigoDeudorProcesar")
                objCabProcesar.sEstadoProceso = ConfigurationManager.AppSettings("strEstadoProcesoProcesar")
                objCabProcesar.sFecCarga = Format(FechaActual, "dd/MM/yyyy")
                objCabProcesar.sFecEnvioSap = Format(FechaActual, "dd/MM/yyyy")
                objCabProcesar.sUsuarioReg = ConfigurationManager.AppSettings("LoginPrueba")
                objCabProcesar.sTbIngrAnuDet = ConfigurationManager.AppSettings("strTbIngrAnuDetProcesar")
                Dim LogLstCABProcesar As String = New JavaScriptSerializer().Serialize(objCabProcesar)
                log.Info(String.Format("Info LogLstCABProcesar: {0}", LogLstCABProcesar))
                If objListDetProcesar.Count > 0 Then
                    ProcesarIngresoAnulacion(objCabProcesar, objListDetProcesar, dtDatos)
                Else
                    Dim sMensajeAlerta As String = ""
                    sMensajeAlerta = ConfigurationManager.AppSettings("strMensajeAlerta")
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- botón btnProcesar_Click(), Mensaje: ") + sMensajeAlerta))
                    Utils.mensaje(Me, sMensajeAlerta)
                End If
            Catch ex As Exception
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- botón btnProcesar_Click(), Error: ") + ex.ToString))
                Dim sMensaje As String
                sMensaje = ex.ToString.Substring(0, 100) + "..."
                ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAlert1", "OnReady_CargaMasiva();", True)
                Utils.mensaje(Me, sMensaje)
            End Try
        End If
        ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAlert2", "OnReady_CargaMasiva();", True)
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del botón btnProcesar_Click()")))
    End Sub
    Protected Sub btnCargar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCargar.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del Botón: btnCargar_Click()")))
        Dim _clbeResultado As New clbeResultado
        _clbeResultado = ValidarFile()
        If _clbeResultado.blResultado Then
            _clbeResultado = CargarFile()
            If _clbeResultado.blResultado Then
                Dim dtDatos As New DataTable
                dtDatos = LeerArchivo(ddlCanal.SelectedValue.Trim)
                If dtDatos.Rows.Count > 0 Then
                    gvCargaIngreAnul.DataSource = dtDatos
                    gvCargaIngreAnul.DataBind()
                    Me.gvCargaIngreAnul.PageIndex = 0
                    btnProcesar.Visible = True
                    btnCancelar.Visible = True
                End If
                lblFile.Text = fldArchivo.PostedFile.FileName.Trim
            Else
                Utils.mensaje(Me, _clbeResultado.sMensaje, 1)
            End If
        Else
            Utils.mensaje(Me, _clbeResultado.sMensaje, 1)
        End If

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del Botón: btnCargar_Click()")))
    End Sub

    Protected Sub gvCargaIngreAnul_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvCargaIngreAnul.RowDataBound
        Try
            If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvCargaIngreAnul.DataSource Is Nothing) Then
                Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
                Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")
                Dim listTamPag As DropDownList = e.Row.FindControl("ddlTamanoPagina")
                Dim sNroPag As Object = Session("NroPagina")
                If sNroPag IsNot Nothing Then
                    Dim datosIndex() As Integer = TryCast(Session("NroPagina"), Integer())
                    _totalPaginas.Text = datosIndex(1).ToString()
                    For i As Integer = 1 To datosIndex(1)
                        list.Items.Add(i.ToString())
                    Next
                    list.SelectedValue = datosIndex(0).ToString()
                    listTamPag.SelectedValue = Session("PaginaSize")
                    Dim _nroPag As Label = e.Row.FindControl("lblnroPagina")
                    _nroPag.Text = datosIndex(0).ToString()
                End If
            End If
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Metodo: gvCargaIngreAnul_RowDataBound()-Error:" + ex.ToString)))
        End Try
    End Sub


    Protected Sub btnBuscarConsulta_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscarConsulta.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del boton btnBuscarConsulta_Click()")))
        Dim sFechaIni, sFechaFin, sCodCanal, sCodTipoAjuste As String
        sFechaIni = txtFechaDesde.Text
        sFechaFin = txtFechaHasta.Text
        sCodCanal = ddlCanalConsulta.SelectedValue
        sCodTipoAjuste = ddlTipoAjusteConsulta.SelectedValue
        gvDescargaIngresoAnulacion.DataSource = Nothing
        gvDescargaIngresoAnulacion.DataBind()
        ConsultarProcesoIngresoAnulacion(sFechaIni, sFechaFin, sCodCanal, sCodTipoAjuste, gvDescargaIngresoAnulacion)
        ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAlertaConsultar", "OnReady_Consulta();", True)
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del boton btnBuscarConsulta_Click()")))
    End Sub

    Public Sub cargar_grilla_descarga_prueba()
        Dim dtDatosRegistros As New DataTable()
        dtDatosRegistros.Columns.Add("Entidad Bancaria|1")
        dtDatosRegistros.Columns.Add("Telefono|1")
        dtDatosRegistros.Columns.Add("Importe|1")
        dtDatosRegistros.Columns.Add("Fecha Transacción|1")
        dtDatosRegistros.Columns.Add("Hora Transacción|1")
        dtDatosRegistros.Columns.Add("Documento SAP|1")
        dtDatosRegistros.Columns.Add("Trace|1")
        dtDatosRegistros.Columns.Add("Estado|1")
        dtDatosRegistros.Columns.Add("Motivo|1")

        For i As Integer = 1 To 10
            Dim FilaDT As DataRow = dtDatosRegistros.NewRow()
            FilaDT("Entidad Bancaria|1") = "Entidad Bancaria" + i.ToString
            FilaDT("Telefono|1") = "Telefono" + i.ToString
            FilaDT("Importe|1") = "Importe" + i.ToString
            FilaDT("Fecha Transacción|1") = "Fecha Transacción" + i.ToString
            FilaDT("Hora Transacción|1") = "Hora Transacción" + i.ToString
            FilaDT("Documento SAP|1") = "Documento SAP" + i.ToString
            FilaDT("Trace|1") = "Trace" + i.ToString
            FilaDT("Estado|1") = "Estado" + i.ToString
            FilaDT("Motivo|1") = "Motivo" + i.ToString
            dtDatosRegistros.Rows.Add(FilaDT)
        Next
        gvDescargaIngresoAnulacion.DataSource = dtDatosRegistros
        gvDescargaIngresoAnulacion.DataBind()

    End Sub

    Private Sub ddlTipoAjusteConsulta_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoAjusteConsulta.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnExportarConsultar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportarConsultar.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del botón btnExportarConsultar_Click()")))
        If (Me.gvDescargaIngresoAnulacion.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
        Else
            Dim sCanal, sTipoAjuste As String
            sCanal = ddlCanalConsulta.SelectedItem.Text
            sTipoAjuste = ddlTipoAjusteConsulta.SelectedItem.Text
            Dim nombreArch As String = sCanal & "_" & sTipoAjuste & "_" & Format(Now, "yyyyMMdd")
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        End If
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del botón btnExportarConsultar_Click()")))
    End Sub

    Private Function ValidarFile() As clbeResultado
        Dim _clbeResultado As New clbeResultado
        Dim rutaArchivo As String
        Dim extension As String
        Dim flag As Integer = 0
        Dim respuesta As Boolean = True
        Dim tamanoMaximo As Long
        Try
            tamanoMaximo = Convert.ToInt64(ConfigurationManager.AppSettings("MaxUploadSizeIngresoAnulacion"))
            If fldArchivo.Value.Trim = "" Then
                _clbeResultado.sMensaje = "Debe seleccionar archivo para procesar."
                _clbeResultado.blResultado = False
            Else
                rutaArchivo = fldArchivo.Value.ToString
                extension = Right(UCase(rutaArchivo), 4)
                If extension = ".TXT" Then
                    If fldArchivo.PostedFile.ContentLength = 0 Then
                        _clbeResultado.sMensaje = ConfigurationManager.AppSettings("sMensajeErrorFile")
                        _clbeResultado.blResultado = False
                    Else
                        If (fldArchivo.PostedFile.ContentLength / 1024) > tamanoMaximo Then
                            _clbeResultado.sMensaje = ConfigurationManager.AppSettings("sMensajeErrorFile")
                            _clbeResultado.blResultado = False
                        Else
                            _clbeResultado.blResultado = True
                        End If
                    End If
                Else
                    _clbeResultado.sMensaje = ConfigurationManager.AppSettings("sMensajeErrorFile")
                    _clbeResultado.blResultado = False
                End If
            End If
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + ex.ToString() + "-Metodo: ValidarFile()")))
        End Try
        If _clbeResultado.blResultado = False Then
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Metodo: ValidarFile()-" + _clbeResultado.sMensaje)))
        End If
        Return _clbeResultado
    End Function

    Private Function CargarFile() As clbeResultado
        Dim _clbeResultado As New clbeResultado
        Dim sPathDestino As String = ""
        Dim sNameFileNew As String = ""
        Dim sExtensionFileNew As String = ""
        Dim sFileNew As String = ""
        Try
            Dim _saveLocationAplication As String = AppDomain.CurrentDomain.BaseDirectory
            Dim _directorioTEMP As String = ConfigurationManager.AppSettings("DirectorioTEMP_ReprocesoConciliacion")
            If Not (Directory.Exists(_saveLocationAplication + _directorioTEMP)) Then
                Directory.CreateDirectory(_saveLocationAplication + _directorioTEMP)
            End If
            sExtensionFileNew = Right(UCase(fldArchivo.Value.ToString), 4)
            sPathDestino = _saveLocationAplication + Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_FrmActualizacionFechaVencimiento))
            sNameFileNew = ConfigurationManager.AppSettings("NombreFileCargaMasivoArchivoIngresoAnulacion").ToString()
            sFileNew = sPathDestino & sNameFileNew & sExtensionFileNew
            System.IO.File.Delete(sFileNew)
            fldArchivo.PostedFile.SaveAs(sFileNew)
            _clbeResultado = ValidarColumnas(ddlCanal.SelectedValue.Trim, ddlCanal.SelectedItem.Text)
        Catch ex As Exception
            Dim sTextoResultado As String = ""
            sTextoResultado = "sPathDestino:" + sPathDestino + ",sNameFileNew:" + sNameFileNew + ",sExtensionFileNew:" + sExtensionFileNew + ",sFileNew:" + sFileNew
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + ex.ToString() + "-Metodo: CargarFile() -Variables-" + sTextoResultado)))
            _clbeResultado.sMensaje = "Error al cargar el archivo: " + ex.ToString()
            _clbeResultado.blResultado = False
        End Try
        If _clbeResultado.blResultado = False Then
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Metodo: CargarFile()-" + _clbeResultado.sMensaje)))
        End If
        Return _clbeResultado
    End Function

    Private Function ValidarColumnas(ByVal sCodCanal As String, ByVal sTextCanal As String) As clbeResultado
        Dim _clbeResultado As New clbeResultado
        Try
            If sCodCanal.Trim <> "" Then
                Dim sNamesColumns As String = ConfigurationManager.AppSettings(sCodCanal)
                Dim arr_columnsFile As String() = {}
                Dim arr_columnsWebConfig As String() = sNamesColumns.Split(",")
                Dim iCantidadColumnasArchivo As Integer = 0
                Dim SaveLocation As String = AppDomain.CurrentDomain.BaseDirectory
                Dim directorio, extension, archivo, ruta As String
                extension = Right(UCase(fldArchivo.Value.ToString), 4)
                directorio = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_FrmActualizacionFechaVencimiento))
                archivo = ConfigurationManager.AppSettings("NombreFileCargaMasivoArchivoIngresoAnulacion").ToString() & extension
                ruta = SaveLocation & directorio & archivo
                Dim sr As New StreamReader(ruta)
                Dim strLinea As String = ""
                Dim iCantidadLineas As Integer = 1
                Dim iNroMaxFilas As Integer = 0
                iNroMaxFilas = Convert.ToInt32(ConfigurationManager.AppSettings("NroMaxLineasFile").ToString().Trim)
                While (sr.Peek() >= 0)
                    strLinea = sr.ReadLine()
                    If (strLinea.Trim <> "") Then
                        If (iCantidadLineas <= iNroMaxFilas) Then
                            arr_columnsFile = strLinea.Split(";")
                            Dim sTelefono, sImporte, sFechaTrasaccion, sDNI, sDocAutorizado As String
                            Dim sMoneda As String = ""
                            If arr_columnsFile.Length > 0 Then
                                iCantidadColumnasArchivo = arr_columnsFile.Length
                                If iCantidadColumnasArchivo > 0 Then
                                    If arr_columnsWebConfig.Length = iCantidadColumnasArchivo Then
                                        _clbeResultado.blResultado = True
                                    Else
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "No coinciden las columnas para Canal " + sTextCanal
                                        Exit While
                                    End If
                                Else
                                    _clbeResultado.blResultado = False
                                    _clbeResultado.sMensaje = "Archivo sin datos."
                                End If
                                If (sCodCanal = "1" Or sCodCanal = "2") Then
                                    sTelefono = arr_columnsFile(1).Trim
                                    If sTelefono.Length = 9 Then
                                        If IsNumeric(sTelefono) = False Then
                                            _clbeResultado.blResultado = False
                                            _clbeResultado.sMensaje = "Telefono no es numero."
                                            Exit While
                                        End If
                                    Else
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Telefono no tiene 9 digitos."
                                        Exit While
                                    End If
                                    sImporte = arr_columnsFile(2).Trim
                                    If IsNumeric(sImporte) = False Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Importe no es numerico."
                                        Exit While
                                    End If
                                    sFechaTrasaccion = arr_columnsFile(3).Trim
                                    If sFechaTrasaccion.Length = 10 Then
                                        If IsDate(sFechaTrasaccion) = False Then
                                            _clbeResultado.blResultado = False
                                            _clbeResultado.sMensaje = "Fecha Trasaccion no tiene el formato correcto."
                                            Exit While
                                        End If
                                    Else
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Fecha Trasaccion no tiene la longitud correcta."
                                        Exit While
                                    End If
                                    sMoneda = arr_columnsFile(7).Trim
                                    If sMoneda = "" Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Moneda es incorrecta."
                                        Exit While
                                    End If
                                    sDocAutorizado = arr_columnsFile(5).Trim
                                    If sDocAutorizado = "" And ddlTipoAjuste.SelectedValue = "7" Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Documento Autorizado es Obligatorio."
                                        Exit While
                                    End If
                                ElseIf (sCodCanal = "3") Then
                                    sTelefono = arr_columnsFile(0).Trim
                                    If sTelefono.Length = 9 Then
                                        If IsNumeric(sTelefono) = False Then
                                            _clbeResultado.blResultado = False
                                            _clbeResultado.sMensaje = "Telefono no es numero."
                                            Exit While
                                        End If
                                    Else
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Telefono no tiene 9 digitos."
                                        Exit While
                                    End If
                                    sImporte = arr_columnsFile(1).Trim
                                    If IsNumeric(sImporte) = False Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Importe no es numerico."
                                        Exit While
                                    End If
                                    sFechaTrasaccion = arr_columnsFile(2).Trim
                                    If sFechaTrasaccion.Length = 10 Then
                                        If IsDate(sFechaTrasaccion) = False Then
                                            _clbeResultado.blResultado = False
                                            _clbeResultado.sMensaje = "Fecha Trasaccion no tiene el formato correcto."
                                            Exit While
                                        End If
                                    Else
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Fecha Trasaccion no tiene la longitud correcta."
                                        Exit While
                                    End If
                                    sMoneda = arr_columnsFile(6).Trim
                                    If sMoneda = "" Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Moneda es incorrecta."
                                        Exit While
                                    End If
                                    sDocAutorizado = arr_columnsFile(4).Trim
                                    If sDocAutorizado = "" And ddlTipoAjuste.SelectedValue = "7" Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Documento Autorizado es Obligatorio."
                                        Exit While
                                    End If
                                Else
                                    sDNI = arr_columnsFile(3).Trim
                                    If sDNI.Length = 8 Then
                                        If IsNumeric(sDNI) = False Then
                                            _clbeResultado.blResultado = False
                                            _clbeResultado.sMensaje = "DNI no es numero."
                                            Exit While
                                        End If
                                    Else
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "DNI no tiene 8 digitos."
                                        Exit While
                                    End If
                                    sFechaTrasaccion = arr_columnsFile(4).Trim
                                    If sFechaTrasaccion.Length = 10 Then
                                        If IsDate(sFechaTrasaccion) = False Then
                                            _clbeResultado.blResultado = False
                                            _clbeResultado.sMensaje = "Fecha Trasaccion no tiene el formato correcto."
                                            Exit While
                                        End If
                                    Else
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Fecha Trasaccion no tiene la longitud correcta."
                                        Exit While
                                    End If
                                    sImporte = arr_columnsFile(6).Trim
                                    If IsNumeric(sImporte) = False Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Importe no es numerico."
                                        Exit While
                                    End If
                                    sMoneda = arr_columnsFile(7).Trim
                                    If sMoneda = "" Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Moneda es incorrecta."
                                        Exit While
                                    End If
                                    sDocAutorizado = arr_columnsFile(5).Trim
                                    If sDocAutorizado = "" And ddlTipoAjuste.SelectedValue = "7" Then
                                        _clbeResultado.blResultado = False
                                        _clbeResultado.sMensaje = "Documento Autorizado es Obligatorio."
                                        Exit While
                                    End If
                                End If
                            End If
                        Else
                            _clbeResultado.blResultado = False
                            _clbeResultado.sMensaje = "Archivo tiene más de 1000 lineas."
                            Exit While
                        End If
                        iCantidadLineas = iCantidadLineas + 1
                    End If
                End While
                sr.Close()
            End If
        Catch ex As Exception
            Dim sTextoResultado As String = ""
            sTextoResultado = "-sCodCanal:" + sCodCanal + ",sTextCanal" + sTextCanal
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + ex.ToString() + "-Metodo: ValidarColumnas()-Parametros-" + sTextoResultado)))
        End Try
        If _clbeResultado.blResultado = False Then
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Metodo: ValidarColumnas()-" + _clbeResultado.sMensaje)))
        End If
        Return _clbeResultado
    End Function

    Function LeerArchivo(ByVal sCodCanal As String) As DataTable
        Dim dtRegistros As New DataTable
        Try
            Dim sKeyColumns As String = ConfigurationManager.AppSettings(sCodCanal)
            Dim arr_columnsWebConfig As String() = sKeyColumns.Split(",")
            Dim SaveLocation As String = AppDomain.CurrentDomain.BaseDirectory
            Dim directorio, extension, archivo, ruta As String
            extension = Right(UCase(fldArchivo.Value.ToString), 4)
            directorio = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_FrmActualizacionFechaVencimiento))
            archivo = ConfigurationManager.AppSettings("NombreFileCargaMasivoArchivoIngresoAnulacion").ToString() & extension
            ruta = SaveLocation & directorio & archivo
            Dim sr As New StreamReader(ruta)
            For i As Integer = 0 To arr_columnsWebConfig.Length - 1
                dtRegistros.Columns.Add(arr_columnsWebConfig(i).ToString.Trim)
            Next
            dtRegistros.Columns.Add("Estado|1")
            Try
                Dim strLinea As String = ""
                While (sr.Peek() >= 0)
                    strLinea = sr.ReadLine()
                    If (strLinea.Trim <> "") Then
                        Dim arr As String()
                        arr = strLinea.Split(";")
                        Dim FilaDT As DataRow = dtRegistros.NewRow()
                        Dim indice As Integer = 0
                        While (indice <= arr_columnsWebConfig.Length - 1)
                            Dim sNoombreColumna, sValorCelda As String
                            sNoombreColumna = arr_columnsWebConfig(indice).Trim
                            sValorCelda = arr(indice).ToString.Trim
                            FilaDT(sNoombreColumna) = IIf(sValorCelda = "", "", sValorCelda)
                            indice = indice + 1
                        End While
                        FilaDT("Estado|1") = "Pendiente"
                        dtRegistros.Rows.Add(FilaDT)
                    End If
                End While
                sr.Close()
            Catch ex As Exception
                sr.Close()
                log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Metodo: LeerArchivo()- Parametro: sCodCanal-" + sCodCanal + "-Error:" + ex.ToString())))
                Utils.mensaje(Me, "Error en la información del archivo, no tiene los datos completos, " + ex.ToString(), 1)
            End Try
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Metodo: LeerArchivo()- Parametro: sCodCanal-" + sCodCanal + "-Error:" + ex.ToString())))
        End Try
        Return dtRegistros
    End Function

    Private Sub Inicializar()
        Combo(ConfigurationManager.AppSettings("codParametro_Operacion"), "VALOR", "DES_PARAMETRO_DET", ddlTipoAjuste, "COMBO")
        Combo(ConfigurationManager.AppSettings("codParametro_Canal"), "VALOR", "DES_PARAMETRO_DET", ddlCanal, "COMBO")
        Try
            If ddlCanal.Items.Count > 0 Then
                Dim sCodCanal, sCodCanalKey As String
                sCodCanal = ""
                sCodCanal = ddlCanal.SelectedValue.ToString
                sCodCanalKey = ConfigurationManager.AppSettings(sCodCanal).ToString
                If sCodCanalKey.Trim <> "" Then
                    CargarTitulosGrilla(sCodCanal)
                    btnProcesar.Visible = False
                    btnCancelar.Visible = False
                End If
            End If
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + ex.ToString() + "-Metodo: Inicializar()")))
        End Try
        CargarComboTamanoPagina(ddlTamanoPagina)
        Combo(ConfigurationManager.AppSettings("codParametro_Operacion"), "VALOR", "DES_PARAMETRO_DET", ddlTipoAjusteConsulta, "COMBO")
        Combo(ConfigurationManager.AppSettings("codParametro_Canal"), "VALOR", "DES_PARAMETRO_DET", ddlCanalConsulta, "COMBO")
        CargarComboTamanoPagina(ddlTamanoPaginaConsultar)
    End Sub

    Public Sub CargarTitulosGrilla(ByVal sCodCanal As String)
        Try
            Dim sNamesColumns As String = ConfigurationManager.AppSettings(sCodCanal)
            Dim arr_columnsFile As String() = sNamesColumns.Split(",")
            Dim dtRegistros As New DataTable
            For i As Integer = 0 To arr_columnsFile.Length - 1
                Dim sArreDato As String() = arr_columnsFile(i).Split("|")
                If sArreDato.Length > 0 Then
                    If sArreDato(1).Trim = "1" Then
                        dtRegistros.Columns.Add(sArreDato(0).Trim)
                    End If
                End If
            Next
            dtRegistros.Columns.Add("Estado")
            Dim dRow As DataRow = dtRegistros.NewRow()
            dtRegistros.Rows.Add(dRow)
            gvCargaIngreAnul.DataSource = dtRegistros
            gvCargaIngreAnul.DataBind()
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + ex.ToString() + "-Metodo: CargarTitulosGrilla(), Con param CodCanal: " + sCodCanal)))
        End Try

    End Sub

    Private Sub Combo(ByVal _codParametro As Integer, ByVal _dataValueField As String, ByVal _dataTextField As String, ByVal _ddl As DropDownList, ByVal _comentario As String)
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio carga del combo: " + _ddl.ClientID.ToString())))
        Try
            Dim objInput As New clbeParametro()
            objInput.COD_PARAMETRO_DET = _codParametro
            objInput.DES_COMENTARIO = _comentario

            Dim objNeg As New clbcParametro()
            Dim lista As List(Of clbeParametro) = objNeg.consultarParametros(objInput)

            If (lista IsNot Nothing) Then
                If lista.Count > 0 Then
                    With _ddl
                        .DataSource = lista
                        .DataValueField = _dataValueField
                        .DataTextField = _dataTextField
                        .DataBind()
                    End With
                End If
            End If
            
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + ex.ToString() + "-Combo: " + _ddl.ClientID.ToString())))
        End Try
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin carga del combo: " + _ddl.ClientID.ToString())))
    End Sub

    Private Sub CargarComboTamanoPagina(ByVal _ddl As DropDownList)
        Try
            Dim sTamanosPaginas As String = ConfigurationManager.AppSettings("TamanosPaginas")
            If (sTamanosPaginas.Trim.Length > 0) Then
                Dim sArreTamanoPaginas As String()
                sArreTamanoPaginas = sTamanosPaginas.Split(",")
                For i = 0 To sArreTamanoPaginas.Length - 1
                    Dim lstItem As New ListItem
                    lstItem.Text = sArreTamanoPaginas(i).Trim
                    lstItem.Value = sArreTamanoPaginas(i).Trim
                    _ddl.Items.Add(lstItem)
                Next
                _ddl.SelectedIndex = 0
            End If
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + ex.ToString() + "-Metodo: CargarComboTamanoPagina(), Con param _ddl: " + _ddl.ClientID.ToString())))
        End Try
    End Sub

    Private Function GenerarExcel() As String
        Dim lResult As New StringBuilder
        Try
            With lResult.Append("<TABLE>")
                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")
                .Append("<TR>")
                .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
                .Append("REPORTE DE ESTRUCTURA DE ARCHIVO")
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
                Dim sStyleHeader As String = "style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' "
                .Append("<TABLE border='1px'>")
                .Append("<TR>")
                Dim sColumnas As String = HiddenFieldColumnas.Value
                Dim arreColumnas As String() = sColumnas.Split("#")
                If (arreColumnas.Length > 0) Then
                    For j As Integer = 0 To arreColumnas.Length - 1
                        If (arreColumnas(j).Trim() <> "") Then
                            Dim sArreNameColumn As String() = arreColumnas(j).Split("|")
                            If (sArreNameColumn.Length > 0) Then
                                If sArreNameColumn(1).Trim = "1" Then
                                    Dim sTextHeader As String = sArreNameColumn(0).Trim()
                                    .Append("<TD " + sStyleHeader + " >" + sTextHeader + "</TD>")
                                End If
                            End If
                        End If
                    Next
                End If
                .Append("</TR>")
                If gvDescargaIngresoAnulacion.Rows.Count > 0 Then
                    For Each FilaRow As GridViewRow In gvDescargaIngresoAnulacion.Rows
                        Dim chkRow As CheckBox = TryCast(FilaRow.Cells(0).FindControl("chkSelectorConsulta"), CheckBox)
                        If chkRow.Checked Then
                            lResult.Append("<tr>")
                            Dim sStyleFila As String = "style='mso-number-format: \@'"
                            If (arreColumnas.Length > 0) Then
                                For x As Integer = 0 To arreColumnas.Length - 1
                                    If (arreColumnas(x).Trim() <> "") Then
                                        Dim sArreName As String() = arreColumnas(x).Split("|")
                                        If (sArreName.Length > 0) Then
                                            If sArreName(1).Trim = "1" Then
                                                Dim sValorCelda As String = ""
                                                sValorCelda = FilaRow.Cells(x).Text.ToString
                                                lResult.Append("<td " + sStyleFila + " align=center>" & sValorCelda & "</td>")
                                            End If
                                        End If
                                    End If
                                Next
                            End If
                            lResult.Append("</tr>")
                        End If
                    Next
                End If
                .Append("</TABLE>")
            End With
        Catch ex As Exception
            log.Error(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Metodo - GenerarExcel()-Error: " + ex.ToString)))
        End Try
        Return lResult.ToString
    End Function

    Private Sub ProcesarIngresoAnulacion(ByVal objCAB As clbeCabeceraProcesarIngresoAnulaciones, ByVal objlstDET As List(Of clbeDetalleProcesarIngresoAnulaciones), ByVal dtDatos As DataTable)
        log.Info("[ProcesarIngresoAnulacion] Inicio")
        Dim objProcesarIngresoExtornoRequest As New clbeProcesarIngresoExtornoRequest
        Dim objProcesarIngresoExtornoResponse As New clbeProcesarIngresoExtornoResponse
        Dim objBEAuditoriaREST As New clbeAuditoriaRequest
        Dim objHeaderRequest As New DataPowerRest.HeaderRequest
        Dim objAuditRequest As New AuditRequest
        Dim objServiceIngresoExtornoRest As New RestIngresoExtornoWS
        Dim idTransaccion As String = DateTime.Now.ToString("yyyyMMddHHmmssfff")
        Try
            Dim ipLocal As String = HttpContext.Current.Request.UserHostAddress
            log.Info(String.Format("Info ipLocal: {0}", ipLocal))
            Dim ipServidor As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
            log.Info(String.Format("Info ipServidor: {0}", ipServidor))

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
            objArg1.Key = "Key1"
            objArg1.Value = "Valu1"
            Dim objArg2 As New Arg
            objArg2.Key = "Key2"
            objArg2.Value = "Value2"
            objHeaderRequest.VarArg.Arg.Add(objArg1)
            objHeaderRequest.VarArg.Arg.Add(objArg2)
            objProcesarIngresoExtornoRequest.MessageRequest.Header.HeaderRequest = objHeaderRequest
            Dim LogObjHeaderRequest As String = New JavaScriptSerializer().Serialize(objHeaderRequest)
            log.Info(String.Format("Info LogObjHeaderRequest: {0}", LogObjHeaderRequest))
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
            Dim LogObjProcesarIngresoExtornoRequest As String = New JavaScriptSerializer().Serialize(objProcesarIngresoExtornoRequest)
            log.Info(String.Format("Info LogObjProcesarIngresoExtornoRequest: {0}", LogObjProcesarIngresoExtornoRequest))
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
            Dim LogObjBEAuditoriaREST As String = New JavaScriptSerializer().Serialize(objBEAuditoriaREST)
            log.Info(String.Format("Info LogObjBEAuditoriaREST: {0}", LogObjBEAuditoriaREST))
            objProcesarIngresoExtornoResponse = objServiceIngresoExtornoRest.ProcesarIngresoExtorno(objProcesarIngresoExtornoRequest, objBEAuditoriaREST)
            Dim LogObjProcesarIngresoExtornoResponse As String = New JavaScriptSerializer().Serialize(objProcesarIngresoExtornoResponse)
            log.Info(String.Format("Info LogObjProcesarIngresoExtornoResponse: {0}", LogObjProcesarIngresoExtornoResponse))
            Dim codigo_valida As String = ""
            codigo_valida = IIf(IsNothing(objProcesarIngresoExtornoResponse.MessageResponse.Body.sValidacion), "", objProcesarIngresoExtornoResponse.MessageResponse.Body.sValidacion)
            If (codigo_valida.ToLower) = "ok" Then
                codigo_valida = "0"
            End If
            If (codigo_valida = "1") Then
                Dim sKeyValue As String = ConfigurationManager.AppSettings("gConstKeyProcesoExtorno").ToString()
                ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAutenticacion", "ValidaLogin('gConstKeyStrCodTransac','" + sKeyValue + "')", True)
            End If
            Dim sMensaje As String = ""
            Dim codigo_rpta As String = ""
            codigo_rpta = IIf(IsNothing(objProcesarIngresoExtornoResponse.MessageResponse.Body.sCodigoRpta), "", objProcesarIngresoExtornoResponse.MessageResponse.Body.sCodigoRpta)
            If (codigo_rpta = "0") Then
                sMensaje = "Procesado Correctamente."
                gvCargaIngreAnul.DataSource = dtDatos
                gvCargaIngreAnul.DataBind()
                Dim sMensajeAuditoria As String = ConfigurationManager.AppSettings("strOpcAudPRIAMensajeProcesar")
                Utils.WebRegistrarAuditoria("strOpcAudIARM", sMensajeAuditoria)
            Else
                sMensaje = IIf(IsNothing(objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.message), "", objProcesarIngresoExtornoResponse.MessageResponse.Header.HeaderResponse.Status.message)
                If (sMensaje = "") Then
                    sMensaje = IIf(IsNothing(objProcesarIngresoExtornoResponse.MessageResponse.Body.sMensajeRespuesta), "", objProcesarIngresoExtornoResponse.MessageResponse.Body.sMensajeRespuesta)
            End If
            End If
            Utils.mensaje(Me, sMensaje)
        Catch ex As Exception
            log.ErrorFormat("Error [ProcesarIngresoAnulacion]: {0} ", ex.Message)
            Utils.mensaje(Me, ex.ToString)
        Finally
            WebBase.SaveAudit("strOpcAudIARM", ConfigurationManager.AppSettings("strOpcAudPRIAMensajeProcesar")) 'IDEA-141929 RU01

            objProcesarIngresoExtornoRequest = Nothing
            objProcesarIngresoExtornoResponse = Nothing
            objBEAuditoriaREST = Nothing
            objHeaderRequest = Nothing
            objAuditRequest = Nothing
        End Try
        log.Info("[ProcesarIngresoAnulacion] Fin")
    End Sub

    Private Sub ConsultarProcesoIngresoAnulacion(ByVal sFechaInicio As String, ByVal sFechaFin As String, ByVal sCodCanal As String, ByVal sCodTipoAjuste As String, ByVal grvListadoConsulta As GridView)
        log.Info("[ConsultarProcesoIngresoAnulacion] Inicio")
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio ConsultarProcesoIngresoAnulacion() - Parametros- sFechaInicio:" + sFechaInicio + "-sFechaFin:" + sFechaFin + "-sCodCanal:" + sCodCanal + "-sCodTipoAjuste:" + sCodTipoAjuste)))
        Dim objConsultarProcRequest As New clbeConsProcIngresoExtornoRequest
        Dim objConsultarProcResponse As New clbeConsProcIngresoExtornoResponse
        Dim objBEAuditoriaREQ As New clbeAuditoriaRequest
        Dim objHeaderReq As New DataPowerRest.HeaderRequest
        Dim objConsultarProcRest As New RestIngresoExtornoWS
        Dim idTransaccion As String = DateTime.Now.ToString("yyyyMMddHHmmssfff")
        Try
            Dim ipLocal As String = HttpContext.Current.Request.UserHostAddress
            log.Info(String.Format("Info ipLocal: {0}", ipLocal))
            Dim ipServidor As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
            log.Info(String.Format("Info ipServidor: {0}", ipServidor))

            Dim strUserId As String = HttpContext.Current.Session("LOGIN")
            Dim usuarioWS As String = HttpContext.Current.Session("LOGIN")
            Dim strIpApp As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
            objHeaderReq.consumer = ConfigurationManager.AppSettings("consumer")
            objHeaderReq.country = ConfigurationManager.AppSettings("country")
            objHeaderReq.dispositivo = ConfigurationManager.AppSettings("dispositivo")
            objHeaderReq.language = ConfigurationManager.AppSettings("language")
            objHeaderReq.modulo = ConfigurationManager.AppSettings("modulo")
            objHeaderReq.msgType = ConfigurationManager.AppSettings("msgType")
            objHeaderReq.operation = ConfigurationManager.AppSettings("strOperationconsulta")
            objHeaderReq.pid = idTransaccion
            objHeaderReq.system = ConfigurationManager.AppSettings("system")
            objHeaderReq.timestamp = DateTime.Now
            objHeaderReq.userId = strUserId
            objHeaderReq.wsIp = strIpApp
            Dim objArg1 As New Arg
            objArg1.Key = "Key 1"
            objArg1.Value = "Value 1"
            Dim objArg2 As New Arg
            objArg2.Key = "Key 2"
            objArg2.Value = "Value 2"
            objHeaderReq.VarArg.Arg.Add(objArg1)
            objHeaderReq.VarArg.Arg.Add(objArg2)
            objConsultarProcRequest.MessageRequest.Header.HeaderRequest = objHeaderReq

            objConsultarProcRequest.MessageRequest.Body.sFechaInicio = sFechaInicio
            objConsultarProcRequest.MessageRequest.Body.sFechaFin = sFechaFin
            objConsultarProcRequest.MessageRequest.Body.sCodCanal = sCodCanal
            objConsultarProcRequest.MessageRequest.Body.sCodAjuste = sCodTipoAjuste

            Dim LogConsultarProcRequest As String = New JavaScriptSerializer().Serialize(objConsultarProcRequest)
            log.Info(String.Format("Info objConsultarProcRequest: {0}", LogConsultarProcRequest))

            objBEAuditoriaREQ = New clbeAuditoriaRequest
            objBEAuditoriaREQ.idTransaccion = idTransaccion
            objBEAuditoriaREQ.ipApplication = strIpApp
            objBEAuditoriaREQ.usuarioAplicacion = usuarioWS
            objBEAuditoriaREQ.applicationCodeWS = ConfigurationManager.AppSettings("strCodigoAplicacion")
            objBEAuditoriaREQ.userId = strUserId
            objBEAuditoriaREQ.idTransaccionNegocio = objHeaderReq.pid
            objBEAuditoriaREQ.applicationCode = ConfigurationManager.AppSettings("strCodigoAplicacion")

            objBEAuditoriaREQ.timestamp = DateTime.Now
            objBEAuditoriaREQ.msgid = ConfigurationManager.AppSettings("strMsgid")
            objBEAuditoriaREQ.accept = ConfigurationManager.AppSettings("strAccept")
            objBEAuditoriaREQ.applicationName = ConfigurationManager.AppSettings("system")

            Dim LogBEAuditoriaREQ As String = New JavaScriptSerializer().Serialize(objBEAuditoriaREQ)
            log.Info(String.Format("Info objBEAuditoriaREQ: {0}", LogBEAuditoriaREQ))

            objConsultarProcResponse = objConsultarProcRest.ConsultarProcesoIngresoExtorno(objConsultarProcRequest, objBEAuditoriaREQ)

            Dim LogConsultarProcResponse As String = New JavaScriptSerializer().Serialize(objConsultarProcResponse)
            log.Info(String.Format("Info objConsultarProcResponse: {0}", LogConsultarProcResponse))

            If (objConsultarProcResponse.MessageResponse.Body.sCodigoError.Trim = "0") Then
                If objConsultarProcResponse.MessageResponse.Body.lstConsutaProcesoIngresoAnulacion.Count > 0 Then

                    Dim dtDatos As New DataTable
                    If (ddlCanalConsulta.SelectedValue = "1") Then
                        dtDatos.Columns.Add("Nro Teléfono|1")
                        dtDatos.Columns.Add("Importe|1")
                        dtDatos.Columns.Add("Fecha Transacción|1")
                        dtDatos.Columns.Add("Hora Transacción|1")
                        dtDatos.Columns.Add("Nro Trace|1")
                        dtDatos.Columns.Add("Doc Autorizado|1")
                        dtDatos.Columns.Add("Estado Proceso|1")
                        dtDatos.Columns.Add("Motivo|1")
                    ElseIf (ddlCanalConsulta.SelectedValue = "2") Then
                        dtDatos.Columns.Add("Ent.Bancaria|1")
                        dtDatos.Columns.Add("Teléfono|1")
                        dtDatos.Columns.Add("Importe|1")
                        dtDatos.Columns.Add("Fecha Transacción|1")
                        dtDatos.Columns.Add("Hora Transacción|1")
                        dtDatos.Columns.Add("Documento SAP|1")
                        dtDatos.Columns.Add("Trace|1")
                        dtDatos.Columns.Add("Estado|1")
                        dtDatos.Columns.Add("Motivo|1")
                    ElseIf (ddlCanalConsulta.SelectedValue = "3") Then
                        dtDatos.Columns.Add("Teléfono|1")
                        dtDatos.Columns.Add("Importe|1")
                        dtDatos.Columns.Add("Fecha Transacción|1")
                        dtDatos.Columns.Add("Hora Transacción|1")
                        dtDatos.Columns.Add("Documento SAP|1")
                        dtDatos.Columns.Add("Trace|1")
                        dtDatos.Columns.Add("Estado Proceso|1")

                    ElseIf (ddlCanalConsulta.SelectedValue = "4") Then
                        dtDatos.Columns.Add("Ent.Bancaria|1")
                        dtDatos.Columns.Add("Nro Documento Identidad|1")
                        dtDatos.Columns.Add("Fecha Transacción|1")
                        dtDatos.Columns.Add("Documento SAP|1")
                        dtDatos.Columns.Add("Importe|1")
                        dtDatos.Columns.Add("Moneda|1")
                        dtDatos.Columns.Add("Estado|1")
                        dtDatos.Columns.Add("Motivo|1")
                    End If

                    dtDatos.Columns.Add("id_con_cab|0")
                    dtDatos.Columns.Add("ciacv_canal|0")
                    dtDatos.Columns.Add("nom_arc_carga|0")
                    dtDatos.Columns.Add("nom_arc_envio|0")
                    dtDatos.Columns.Add("tipo_ejecucion|0")
                    dtDatos.Columns.Add("Nro Lote|0")
                    dtDatos.Columns.Add("operacion_des|0")
                    dtDatos.Columns.Add("operacion_cod|0")
                    dtDatos.Columns.Add("fec_conc|0")
                    dtDatos.Columns.Add("proceso_des|0")
                    dtDatos.Columns.Add("proceso_cod|0")
                    dtDatos.Columns.Add("entidad_cod|0")
                    dtDatos.Columns.Add("tipo_pago_des|0")
                    dtDatos.Columns.Add("tipo_pago_cod|0")
                    dtDatos.Columns.Add("codigo_deudor|0")
                    dtDatos.Columns.Add("estado_proceso|0")
                    dtDatos.Columns.Add("fec_carga|0")
                    dtDatos.Columns.Add("fec_envio_sap|0")
                    dtDatos.Columns.Add("estado_reg|0")
                    dtDatos.Columns.Add("id_con_det|0")
                    dtDatos.Columns.Add("d_id_con_cab|0")
                    dtDatos.Columns.Add("d_cod_deudor|0")
                    dtDatos.Columns.Add("d_cod_recarga|0")
                    dtDatos.Columns.Add("d_customer_id|0")
                    dtDatos.Columns.Add("d_nro_linea|0")
                    dtDatos.Columns.Add("d_cod_transac|0")
                    dtDatos.Columns.Add("d_cod_estadoproc|0")
                    dtDatos.Columns.Add("d_doc_sunat|0")
                    dtDatos.Columns.Add("d_estado_operacion|0")
                    dtDatos.Columns.Add("d_estado_sap|0")
                    dtDatos.Columns.Add("d_estado_sunat|0")
                    dtDatos.Columns.Add("d_cod_interaccion|0")
                    dtDatos.Columns.Add("d_estado_reg|0")
                    For Each item As clbeConsProcListIngresoExtornoResponse In objConsultarProcResponse.MessageResponse.Body.lstConsutaProcesoIngresoAnulacion
                        Dim clbeEntidades As New clbeConsProcListIngresoExtornoResponse
                        Dim Fila As DataRow = dtDatos.NewRow

                        If (ddlCanalConsulta.SelectedValue = "1") Then
                            Fila("Nro Teléfono|1") = item.sTelefono
                            Fila("Importe|1") = item.sImporte
                            Fila("Fecha Transacción|1") = item.sFecPago
                            Fila("Hora Transacción|1") = item.sHoraPago
                            Fila("Nro Trace|1") = item.sTrace
                            Fila("Doc Autorizado|1") = item.sDocAutorizado
                            Fila("Estado Proceso|1") = item.sDesEstadoProc
                            Fila("Motivo|1") = Server.HtmlDecode(item.sMotivo)
                        ElseIf (ddlCanalConsulta.SelectedValue = "2") Then
                            Fila("Ent.Bancaria|1") = item.sEntidadDes
                            Fila("Teléfono|1") = item.sTelefono
                            Fila("Importe|1") = item.sImporte
                            Fila("Fecha Transacción|1") = item.sFecPago
                            Fila("Hora Transacción|1") = item.sHoraPago
                            Fila("Documento SAP|1") = item.sDocSAP
                            Fila("Trace|1") = item.sTrace
                            Fila("Estado|1") = item.sDesEstadoProc
                            Fila("Motivo|1") = Server.HtmlDecode(item.sMotivo)
                        ElseIf (ddlCanalConsulta.SelectedValue = "3") Then
                            Fila("Teléfono|1") = item.sTelefono
                            Fila("Importe|1") = item.sImporte
                            Fila("Fecha Transacción|1") = item.sFecPago
                            Fila("Hora Transacción|1") = item.sHoraPago
                            Fila("Documento SAP|1") = item.sDocSAP
                            Fila("Trace|1") = item.sTrace
                            Fila("Estado Proceso|1") = item.sDesEstadoProc

                        ElseIf (ddlCanalConsulta.SelectedValue = "4") Then
                            Fila("Ent.Bancaria|1") = item.sEntidadDes
                            Fila("Nro Documento Identidad|1") = item.sNroDoc
                            Fila("Fecha Transacción|1") = item.sFecPago
                            Fila("Documento SAP|1") = item.sDocSAP
                            Fila("Importe|1") = item.sImporteProc
                            Fila("Moneda|1") = item.sMoneda
                            Fila("Estado|1") = item.sDesEstadoProc
                            Fila("Motivo|1") = Server.HtmlDecode(item.sMotivo)
                        End If

                        Fila("id_con_cab|0") = item.sIdConCab
                        Fila("ciacv_canal|0") = item.sCiavCanal
                        Fila("nom_arc_carga|0") = item.sNomArcCarga
                        Fila("nom_arc_envio|0") = item.sNomArcEnvio
                        Fila("tipo_ejecucion|0") = item.sTipoEjecucion
                        Fila("Nro Lote|0") = item.sIaciLote
                        Fila("operacion_des|0") = item.sOperacionDes
                        Fila("operacion_cod|0") = item.sOperacionCod
                        Fila("fec_conc|0") = item.sFecConc
                        Fila("proceso_des|0") = item.sProcesoDes
                        Fila("proceso_cod|0") = item.sProcesoCod
                        Fila("entidad_cod|0") = item.sEntidadCod
                        Fila("tipo_pago_des|0") = item.sTipoPagoDes
                        Fila("tipo_pago_cod|0") = item.sTipoPagoCod
                        Fila("codigo_deudor|0") = item.sCodigoDeudor
                        Fila("estado_proceso|0") = item.sEstadoProceso
                        Fila("fec_carga|0") = item.sFechaCarga
                        Fila("fec_envio_sap|0") = item.sFechaEnvioSAP
                        Fila("estado_reg|0") = item.sEstadoReg
                        Fila("id_con_det|0") = item.sIdConDet
                        Fila("d_id_con_cab|0") = item.sDIdConCab
                        Fila("d_cod_deudor|0") = item.sCodDeudor
                        Fila("d_cod_recarga|0") = item.sCodRecarga
                        Fila("d_customer_id|0") = item.sCustomerId
                        Fila("d_nro_linea|0") = item.sNroLinea
                        Fila("d_cod_transac|0") = item.sCodTrans
                        Fila("d_cod_estadoproc|0") = item.sCodEstadoProc
                        Fila("d_doc_sunat|0") = item.sDocSunat
                        Fila("d_estado_operacion|0") = item.sEstadoOperacion
                        Fila("d_estado_sap|0") = item.sEstadoSAP
                        Fila("d_estado_sunat|0") = item.sEstadoSunat
                        Fila("d_cod_interaccion|0") = item.sCodInteraccion
                        Fila("d_estado_reg|0") = item.sDEstadoReg
                        dtDatos.Rows.Add(Fila)
                    Next
                    Dim sNamesColumns As String = ""
                    For indice1 As Integer = 0 To dtDatos.Columns.Count - 1
                        sNamesColumns = sNamesColumns + "#" + dtDatos.Columns(indice1).ColumnName
                    Next
                    HiddenFieldColumnas.Value = sNamesColumns
                    grvListadoConsulta.DataSource = dtDatos
                    grvListadoConsulta.DataBind()
                    Dim sMensaje As String = ConfigurationManager.AppSettings("strOpcAudPRIAMensajeConsultarProc")
                    Utils.WebRegistrarAuditoria("strOpcAudIARM", sMensaje)
                End If
            Else
                Dim sMensaje As String
                sMensaje = objConsultarProcResponse.MessageResponse.Body.sMensajeError.Substring(0, 100) + "..."
                Utils.mensaje(Me, sMensaje)
            End If
          
        Catch ex As Exception
            Dim sMensaje As String
            sMensaje = ex.ToString.Substring(0, 100) + "..."
            ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAlertaConsultar2", "OnReady_Consulta();", True)
            Utils.mensaje(Me, sMensaje)
            log.ErrorFormat("Error [ConsultarProcesoIngresoAnulacion()]: {0} ", ex.Message)
        Finally
            WebBase.SaveAudit("strOpcAudIARM", ConfigurationManager.AppSettings("strOpcAudPRIAMensajeConsultarProc")) 'IDEA-141929 RU01

            objConsultarProcRequest = Nothing
            objConsultarProcResponse = Nothing
            objBEAuditoriaREQ = Nothing
            objConsultarProcRest = Nothing
            log.Info("[ConsultarProcesoIngresoAnulacion] Fin")
        End Try
    End Sub


    Protected Sub btnLimpiarConsulta_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiarConsulta.Click
        gvDescargaIngresoAnulacion.DataSource = Nothing
        gvDescargaIngresoAnulacion.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.Page.GetType, "myFuncionAlertaConsultar2", "OnReady_Consulta();", True)
    End Sub
End Class