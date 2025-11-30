Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.Configuration
Imports Claro.SIOP.Common
Imports log4net

Public Class wfrmAnulacionMasivaOCC
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"
    Private Ls_Occs As List(Of clbeOCC) = Nothing
    Private vCliente As clbeOCC = Nothing
    Private TopeEliminaciones As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.MaximoEliminacionOCCs))
    Private CodigoPeriodo As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.PeriodoActivo_wfrmAnulacionMasivaOCC))
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmAnulacionMasivaOCC))
    Private RowCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
    Private Ls_Seleccionadas As List(Of clbeOCC) = Nothing
    Private NombreAplicativo As String = ConfigurationManager.AppSettings("NombreAplicativo").ToString
    Private oConsultaClienteMigrado As clbcConsultaLineaCuenta
    'Private vClienteCBIO As clbeOCC = Nothing 'INICIATIVA 556
    Private oCBIO As clbcConsultaLineaCuentaCBIO 'INICIATIVA 556
    Private oclbeConsultaDatosClienteRequest As clbeConsultaDatosClienteRequest = Nothing 'INICIATIVA 556
    Private oclbcConsultaCliente As clbcConsultaCliente = Nothing 'INICIATIVA 556
    Private oconsultarDatosOCCResponse As consultarDatosOCCRest.consultarDatosOCCResponseType = Nothing 'INICIATIVA 556
    Private oconsultarDatosOCCRest As Claro.SIOP.WS.consultarDatosOCCRest.consultarDatosOCCRest = Nothing
    Public flagRes As String = String.Empty 'INICIATIVA 556
    Dim oclbcEliminaOCC As clbcEliminaOCC = Nothing 'INICIATIVA 556
    Private Ls_OccsCBIO As List(Of clbeOCC) = Nothing



    Public Property p_ListOCC() As Object
        Get
            Return Session("_#wfrmAnulacionMasivaOCC")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmAnulacionMasivaOCC") = value
        End Set
    End Property

    Public Property par_CodCuenta() As Object
        Get
            Return Session("_#wfrmAnulacionMasivaOCCCodCuenta")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmAnulacionMasivaOCCCodCuenta") = value
        End Set
    End Property

    Public Property par_Cliente() As Object
        Get
            Return Session("_#wfrmAnulacionMasivaOCCCliente")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmAnulacionMasivaOCCCliente") = value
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
        RecargaPagina()
    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvOccs.DataBound
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
    End Sub

    Private Sub wfrmAnulacionMasivaOCC_PreRender(sender As Object, e As System.EventArgs) Handles Me.PreRender
        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)
    End Sub

#End Region
    
#Region "--- Metodos ---"

    Sub Inicializar()
        txtCuenta.Text = ""
        txtCliente.Text = ""
        trPie.Visible = False
        trAcciones.Visible = False
        trCliente.Visible = False
        hfMaximoEliminaciones.Value = TopeEliminaciones
        btnVisualizar.Visible = False
        par_Cliente = Nothing
        par_CodCuenta = Nothing
    End Sub

    Private Sub RecargaPagina()
        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")
        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If
        Select Case __EVENTTARGET
            Case "ctl00$MainContent$btnBuscar"
                Call Me.Buscar()
            Case "ctl00$MainContent$btnAccAnular"
                Call Me.Procesar()
        End Select
    End Sub

    Private Sub Procesar()
        If String.Compare(Me.hfValidacion.Value, "0") <> 0 Then Return
        Call Me.ProcesarEliminacion()

        WebBase.SaveAudit("TrxElimMasivaOCCs", "Anulación de OCCS por Nro Cuenta") 'IDEA-141929 RU01
    End Sub

    Private Sub ProcesarEliminacion()
        Try
            
            If Session("flagRespuesta") = 1 Then
                Ls_Seleccionadas = New List(Of clbeOCC)
                Negocio.OCC = New clbcOCC()
                Dim mensaje As String
                Dim nro_occs As String = ""
                'Se agrega a una lista las Occs a eliminar
                mensaje = ""
                btnAccAnular.Enabled = False
                btnCancelar.Enabled = False
                gvOccs.Enabled = False
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio de Eliminaciòn OCC- ")))
                For Each row As GridViewRow In gvOccs.Rows
                    RowCheckBox = row.FindControl("ckbsec")
                    If Not (RowCheckBox IsNot Nothing AndAlso RowCheckBox.Checked) Then
                        Continue For
                    End If
                    Dim occ As New clbeOCC
                    occ.CadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("Anulacion OCC. Cuenta:" + hfNroCuenta.Value + " .Razon Social:" + hfRazonSocial.Value + ". Nro OCC:" + row.Cells(1).Text)
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Eliminaciòn de OCCs - ", occ.CadenaLog4Net)))
                    occ.Motivo_anulacion = HttpUtility.HtmlDecode(txtComentario.Text)
                    occ.Nro_occ = row.Cells(1).Text
                    Ls_OccsCBIO = New List(Of clbeOCC)
                    Ls_OccsCBIO = Session("_#wfrmAnulacionMasivaOCC")
                    For Each elemento As clbeOCC In Ls_OccsCBIO
                        If elemento.Nro_occ = occ.Nro_occ Then
                            occ.categoria = elemento.categoria
                            occ.coIdPub = elemento.coIdPub
                        End If
                    Next

                    occ.Fac_seleccion = row.Cells(2).Text
                    occ.Periodo = Integer.Parse(row.Cells(3).Text)
                    occ.Importe = Decimal.Parse(row.Cells(4).Text)
                    occ.Nombre_occ = HttpUtility.HtmlDecode(row.Cells(5).Text)
                    occ.Comentario = HttpUtility.HtmlDecode(row.Cells(6).Text)
                    occ.Fecha_ingreso = row.Cells(7).Text
                    occ.Cta_contable = row.Cells(8).Text
                    occ.Fecha_validez = row.Cells(9).Text
                    occ.Cuenta = hfNroCuenta.Value 'Session("CustNum")
                    occ.Razon_social = hfRazonSocial.Value
                    occ.Usuario = Session("Login")
                    occ.Aplicativo = NombreAplicativo
                    Ls_Seleccionadas.Add(occ)
                    If nro_occs.Equals("") Then
                        nro_occs = row.Cells(1).Text
                    Else
                        nro_occs = nro_occs & "," & row.Cells(1).Text
                    End If
                Next
                oclbcEliminaOCC = New clbcEliminaOCC()
                oclbcEliminaOCC.AnulaOccsMasivas(Ls_Seleccionadas, Session("CustNum"), mensaje)
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Eliminaciòn de OCCs - ")))
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyAnularOCCs", String.Concat("Anulaciòn de OCCS por Nro Cuenta : ", hfNroCuenta.Value, ",OCCs :", nro_occs))
                BuscarOCCs(hfNroCuenta.Value)
                txtComentario.Text = ""
                Ajax.alert(Me, mensaje)
                btnAccAnular.Enabled = True
                btnCancelar.Enabled = True
                gvOccs.Enabled = True
            Else
                'ASIS
            Ls_Seleccionadas = New List(Of clbeOCC)
            Negocio.OCC = New clbcOCC()
            Dim mensaje As String
            Dim nro_occs As String = ""
            'Se agrega a una lista las Occs a eliminar
            mensaje = ""
            btnAccAnular.Enabled = False
            btnCancelar.Enabled = False
            gvOccs.Enabled = False
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio de Eliminaciòn OCC- ")))
            For Each row As GridViewRow In gvOccs.Rows
                RowCheckBox = row.FindControl("ckbsec")
                If Not (RowCheckBox IsNot Nothing AndAlso RowCheckBox.Checked) Then
                    Continue For
                End If
                Dim occ As New clbeOCC
                occ.CadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("Anulacion OCC. Cuenta:" + hfNroCuenta.Value + " .Razon Social:" + hfRazonSocial.Value + ". Nro OCC:" + row.Cells(1).Text)
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Eliminaciòn de OCCs - ", occ.CadenaLog4Net)))
                occ.Motivo_anulacion = HttpUtility.HtmlDecode(txtComentario.Text)
                occ.Nro_occ = row.Cells(1).Text
                occ.Fac_seleccion = row.Cells(2).Text
                occ.Periodo = Integer.Parse(row.Cells(3).Text)
                occ.Importe = Decimal.Parse(row.Cells(4).Text)
                occ.Nombre_occ = HttpUtility.HtmlDecode(row.Cells(5).Text)
                occ.Comentario = HttpUtility.HtmlDecode(row.Cells(6).Text)
                occ.Fecha_ingreso = row.Cells(7).Text
                occ.Cta_contable = row.Cells(8).Text
                occ.Fecha_validez = row.Cells(9).Text
                occ.Cuenta = hfNroCuenta.Value
                occ.Razon_social = hfRazonSocial.Value
                occ.Usuario = Session("Login")
                occ.Aplicativo = NombreAplicativo
                Ls_Seleccionadas.Add(occ)
                If nro_occs.Equals("") Then
                    nro_occs = row.Cells(1).Text
                Else
                    nro_occs = nro_occs & "," & row.Cells(1).Text
                End If
            Next
            Negocio.OCC.AnulaOccsMasivas(Ls_Seleccionadas, mensaje)
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Eliminaciòn de OCCs - ")))
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyAnularOCCs", String.Concat("Anulaciòn de OCCS por Nro Cuenta : ", hfNroCuenta.Value, ",OCCs :", nro_occs))
            BuscarOCCs(hfNroCuenta.Value)
            txtComentario.Text = ""
            Ajax.alert(Me, mensaje)
            btnAccAnular.Enabled = True
            btnCancelar.Enabled = True
            gvOccs.Enabled = True
            End If
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("Proceso_Anulaciòn_de_OCCs", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Private Sub Buscar()
        If validarFormulario() = True Then
            BuscarOCCs(txtCuenta.Text)

            WebBase.SaveAudit("TrxElimMasivaOCCs", "Consulta de OCCS por Nro Cuenta") 'IDEA-141929 RU01
        End If
    End Sub

    Private Sub BuscarOCCs(ByVal cuenta As String)
        Try
            Entidad.Occs = New clbeOCC()
            Negocio.OCC = New clbcOCC()
            Ls_Occs = New List(Of clbeOCC)
            Entidad.Occs.CadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultarCliente")
            Entidad.Occs.Cuenta = cuenta
            Entidad.Occs.Periodo = CodigoPeriodo
            Entidad.Occs.Dni = 0
            '=============INICIO VALIDA SI LA LINEA ES MIGRADA=============
            Dim strResp As String = String.Empty

            Dim tpoConsulta As String = Convert.ToString(Comunes.TipoConsultaCliente.Custcode)
            Dim csId As String = String.Empty

            oCBIO = New clbcConsultaLineaCuentaCBIO()
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Validar Migracion - Custcode  :", cuenta)))
            oCBIO.ConsultaCuenta(tpoConsulta, cuenta, csId, flagRes, strResp)
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Validar Migracion - flagRespuesta  :", flagRes)))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Validar Migracion - strEjecucionRpta  :", strResp)))

            '===========================FIN=================================

            If flagRes = 1 Then
                Session("flagRespuesta") = flagRes
                oclbeConsultaDatosClienteRequest = New clbeConsultaDatosClienteRequest()
                oclbcConsultaCliente = New clbcConsultaCliente()
                oclbeConsultaDatosClienteRequest.adrType = ConfigurationManager.AppSettings("adrType")
                oclbeConsultaDatosClienteRequest.csId = csId
                oclbeConsultaDatosClienteRequest.csIdPub = String.Empty
                oclbeConsultaDatosClienteRequest.key = ConfigurationManager.AppSettings("sessionChangeRequest_key")
                oclbeConsultaDatosClienteRequest.value = ConfigurationManager.AppSettings("sessionChangeRequest_value")
                vCliente = New clbeOCC()
                vCliente = oclbcConsultaCliente.ConsultaDatosCliente(oclbeConsultaDatosClienteRequest)

                If vCliente Is Nothing Then
                    Ajax.alert(Me, "Cliente no existe.")
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Cliente no existe. Fin Consulta Cliente. Código cuenta :", Entidad.Occs.Cuenta)))
                    LimpiarControles()
                    hfRazonSocial.Value = ""
                    txtCliente.Text = ""
                    hfNroCuenta.Value = ""
                    trCliente.Visible = False
                    btnVisualizar.Visible = False
                    par_Cliente = Nothing
                    par_CodCuenta = Nothing
                    Exit Sub
                Else
                    Session("CustNum") = vCliente.Cuenta 'CUSTNUM 
                    txtCliente.Text = vCliente.Razon_social
                    hfRazonSocial.Value = vCliente.Razon_social
                    par_Cliente = vCliente.Razon_social
                    par_CodCuenta = cuenta
                    hfNroCuenta.Value = cuenta
                    Entidad.Occs.CadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaOCCsxCliente")
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Código Cuenta :", Entidad.Occs.Cuenta)))
                    oconsultarDatosOCCResponse = New consultarDatosOCCRest.consultarDatosOCCResponseType()
                    oconsultarDatosOCCRest = New Claro.SIOP.WS.consultarDatosOCCRest.consultarDatosOCCRest()
                    Dim periodo = ConfigurationManager.AppSettings("periodo")
                    Dim codRespuesta As String = String.Empty
                    Dim descRespuesta As String = String.Empty
                    Ls_Occs = oconsultarDatosOCCRest.consultarDatosOCCs(Session("Login"), vCliente.Cuenta, cuenta, periodo, codRespuesta, descRespuesta)
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultaOCCs", String.Concat("Consulta de OCCS por Nro Cuenta : ", vCliente.Cuenta))
                    btnVisualizar.Visible = True
                    trCliente.Visible = True
                    txtComentario.Text = ""
                    If verificargrilla() = False Then
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs. No Existen OCCs. Código Cuenta :", Entidad.Occs.Cuenta)))
                        LimpiarControles()

                        Exit Sub
                    End If
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs. OCCs listadas - Código Cuenta :", Entidad.Occs.Cuenta)))
                    trPie.Visible = True
                    trTotal.Visible = True
                    trComentario.Visible = True
                    trBotones.Visible = True
                    trAcciones.Visible = True
                    trCliente.Visible = True
                    p_ListOCC = Ls_Occs
                    Call Me.CargarOCCs()
                End If

            Else
                '===================INICIA ASIS
            'Validar existencia de Cuenta
            vCliente = New clbeOCC()
            vCliente = Negocio.OCC.consultarCliente(Entidad.Occs)
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de Cliente. Código cuenta :", Entidad.Occs.Cuenta)))
            If vCliente Is Nothing Then
                Ajax.alert(Me, "Cliente no existe.")
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Cliente no existe. Fin Consulta Cliente. Código cuenta :", Entidad.Occs.Cuenta)))
                LimpiarControles()
                hfRazonSocial.Value = ""
                txtCliente.Text = ""
                hfNroCuenta.Value = ""
                trCliente.Visible = False
                btnVisualizar.Visible = False
                par_Cliente = Nothing
                par_CodCuenta = Nothing
                Exit Sub
            Else

                Dim strRespuesta As String = String.Empty
                Dim flagRespuesta As String = String.Empty

                Dim tipoConsulta As String = Convert.ToString(Comunes.TipoConsultaCliente.CustomerId)

                oConsultaClienteMigrado = New clbcConsultaLineaCuenta()

                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Validar Migracion - CustomerId  :", vCliente.Customerid)))
                oConsultaClienteMigrado.ConsultaCuenta(tipoConsulta, vCliente.Customerid, flagRespuesta, strRespuesta)
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Validar Migracion - flagRespuesta  :", flagRespuesta)))
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Validar Migracion - strEjecucionRpta  :", strRespuesta)))

                If flagRespuesta <> "0" Then
                    log.Info(String.Format("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Cliente existe en ONE :"))
                    LimpiarControles()
                    hfRazonSocial.Value = ""
                    txtCliente.Text = ""
                    hfNroCuenta.Value = ""
                    txtCuenta.Text = ""
                    trCliente.Visible = False
                    btnVisualizar.Visible = False
                    par_Cliente = Nothing
                    par_CodCuenta = Nothing
                    Ajax.alert(Me, IIf(flagRespuesta = "1", ConfigurationManager.AppSettings("ConsultaLineaCuentaWSMsg06"), strRespuesta))
                    Exit Sub
                End If
                txtCliente.Text = vCliente.Razon_social
                hfRazonSocial.Value = vCliente.Razon_social
                par_Cliente = vCliente.Razon_social
                par_CodCuenta = vCliente.Cuenta
                hfNroCuenta.Value = vCliente.Cuenta
                Entidad.Occs.CadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaOCCsxCliente")
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs - Código Cuenta :", Entidad.Occs.Cuenta)))
                Ls_Occs = Negocio.OCC.consultarOCCxCuenta(Entidad.Occs)
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultaOCCs", String.Concat("Consulta de OCCS por Nro Cuenta : ", vCliente.Cuenta))
                btnVisualizar.Visible = True
                trCliente.Visible = True
                txtComentario.Text = ""
                If verificargrilla() = False Then
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs. No Existen OCCs. Código Cuenta :", Entidad.Occs.Cuenta)))
                    LimpiarControles()

                    Exit Sub
                End If
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta de OCCs. OCCs listadas - Código Cuenta :", Entidad.Occs.Cuenta)))
                trPie.Visible = True
                trTotal.Visible = True
                trComentario.Visible = True
                trBotones.Visible = True
                trAcciones.Visible = True
                trCliente.Visible = True
                p_ListOCC = Ls_Occs
                Call Me.CargarOCCs()
            End If
            End If
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsultarOCCs_Para_Anulacion", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Private Sub LimpiarControles()
        txtTotalOccs.Text = ""
        txtComentario.Text = ""
        trTotal.Visible = False
        trComentario.Visible = False
        trBotones.Visible = False
        gvOccs.DataSource = Nothing
        gvOccs.DataBind()
    End Sub

    Private Sub CargarOCCs()
        Ls_Occs = New List(Of clbeOCC)
        Ls_Occs = Session("_#wfrmAnulacionMasivaOCC")
        If Ls_Occs.Count > 0 Then
            hfNroCuenta.Value = Ls_Occs.Item(0).Cuenta
        End If
        txtTotalOccs.Text = Ls_Occs.Count
        Me.gvOccs.DataSource = Ls_Occs
        Me.gvOccs.DataBind()
        verificaFacturadas()
    End Sub
#End Region
    
#Region "--- Funciones ---"

    Private Function verificargrilla() As Boolean
        verificargrilla = True
        If Ls_Occs Is Nothing OrElse Ls_Occs.Count = 0 Then
            Ajax.alert(Me, "El cliente no posee OCCs activas..!")
            verificargrilla = False
        End If
    End Function

    Private Function validarFormulario() As Boolean
        validarFormulario = True
        If txtCuenta.Text.Length = 0 Or txtCuenta.Text.Trim().Equals("") Then
            noAjax.alert(Me, "Debe ingresar el nùmero de Cuenta")
            validarFormulario = False
            Exit Function
        End If
    End Function

    'INICIATIVA-556
    Private Function verificaFacturadas() As Boolean
        'INICIATIVA 556
        For Each row As GridViewRow In gvOccs.Rows

            If row.Cells(10).Text = "SI" Then
                row.Enabled = False
            End If

        Next
    End Function

#End Region
    
End Class