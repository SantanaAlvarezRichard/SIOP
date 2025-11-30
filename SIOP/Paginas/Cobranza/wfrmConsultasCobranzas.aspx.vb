Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.IO

Public Class wfrmConsultasCobranzas
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadenaLog4Net As String = String.Empty

    Private Ls_Linea As List(Of String) = Nothing
    Private sLine As String = String.Empty
    Private Ls_Numero As List(Of String) = Nothing
    Private StrMensaje As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmConsultasCobranzas))
    Private Ls_TipoAccion As List(Of clbeCliente) = Nothing
    Private RowCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
    Private Ls_Segmento As List(Of clbeCliente) = Nothing
    Private Ls_Campana As List(Of clbeCliente) = Nothing
    Private MsgScript As String = String.Empty

    Private Property tipoConsulta() As Object
        Get
            Return Session("_#tipoConsulta")
        End Get
        Set(ByVal value As Object)
            Session("_#tipoConsulta") = value
        End Set
    End Property

    Private Property p_PreCarga() As Object
        Get
            Return Session("_p_PreCarga")
        End Get
        Set(ByVal value As Object)
            Session("_p_PreCarga") = value
        End Set
    End Property

    Private Property par_Segmento() As Object
        Get
            Return Session("_#Segmento")
        End Get
        Set(ByVal value As Object)
            Session("_#Segmento") = value
        End Set
    End Property

    Public Property p_Segmento() As Object
        Get
            Return Session("_#p_Segmento")
        End Get
        Set(ByVal value As Object)
            Session("_#p_Segmento") = value
        End Set
    End Property

    Private Property par_Campana() As Object
        Get
            Return Session("_#Campana")
        End Get
        Set(ByVal value As Object)
            Session("_#Campana") = value
        End Set
    End Property

    Public Property p_Campana() As Object
        Get
            Return Session("_#p_Campana")
        End Get
        Set(ByVal value As Object)
            Session("_#p_Campana") = value
        End Set
    End Property
#End Region

#Region "--- Eventos ---"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'sm.RegisterPostBackControl(btnAccProcesar)
        'sm.RegisterPostBackControl(btnNuevaAcc)

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If IsPostBack Then
            'Call Me.RecargaPagina()
        Else
            Call Me.Inicializar()
        End If

    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)
    End Sub

    Protected Sub Evento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoConsulta.SelectedIndexChanged
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is ddlTipoConsulta Then
            PanelTipoAccion(ddlTipoConsulta.SelectedValue.ToString)
        End If

    End Sub

    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNuevaAcc.Click
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If  sender Is btnNuevaAcc Then
            Response.Redirect("wfrmConsultasCobranzas.aspx")

        End If
        'TrFileVisible(True)
    End Sub

    Protected Sub btnAccProcesar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAccProcesar.Click
        If fc_CargarArchivoPlano(ddlTipoConsulta.SelectedValue) Then
            CopiarRegistros(ddlTipoConsulta.SelectedValue.ToString)
        End If
    End Sub

#End Region

#Region "--- Metodos ---"

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "ctl00$MainContent$btnAccProcesar"
                Call Me.LLamarBotonProcesar()
        End Select

    End Sub

    Private Sub LLamarBotonProcesar()

        If String.Compare(Me.hddValidacion.Value, "0") = 0 Then Return

        Call Me.procesar()

    End Sub

    Sub procesar()
        If fc_CargarArchivoPlano(ddlTipoConsulta.SelectedValue) Then
            CopiarRegistros(ddlTipoConsulta.SelectedValue.ToString)
        End If
    End Sub

    Private Sub mailsmasivos()

        Try
            Entidad.Clientes = New clbeCliente
            Negocio.EstadoCuenta = New clbcEstadoCuenta

            If gvSegmento.Rows.Count = 0 Then
                noAjax.alert(Me, "No hay ningun segmento seleccinado")
                Exit Sub
            End If
            Dim checks As Boolean = False
            Dim codsegmento As String
            Dim cambioOFFSET As Boolean = False
            Entidad.Clientes.flag = 0
            For Each Row As GridViewRow In Me.gvSegmento.Rows

                RowCheckBox = Row.FindControl("CheckBoxSelected")

                If Not (RowCheckBox IsNot Nothing AndAlso RowCheckBox.Checked) Then
                    Continue For
                End If
                checks = True


                codsegmento = Row.Cells(0).Text

                If String.IsNullOrEmpty(codsegmento) Then
                    noAjax.alert(Me, "Error : No se encontro el segmento")
                    Exit Sub
                End If
                Entidad.Clientes.tipoCliente = ddlTipoCliente.SelectedItem.Text
                Entidad.Clientes.CodSegmento = codsegmento
                Entidad.Clientes.fechaInicio = txtFecDesde.Text.Trim
                Entidad.Clientes.fechaFinal = txtFecHasta.Text.Trim
                Entidad.Clientes.fechaVencimiento = txtDias.Text.Trim
                Entidad.Clientes.saldodoc = txtSaldo.Text.Trim
                Entidad.Clientes.usuario = Session("LOGIN")
                Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaCobranzas", "Escalera Cobranza – Migración Especial:" _
                                                                                  & " tipoCliente: " & Entidad.Clientes.tipoCliente _
                                                                                  & " CodSegmento: " & Entidad.Clientes.CodSegmento _
                                                                                  & " fechaInicio: " & Entidad.Clientes.fechaInicio _
                                                                                  & " fechaFinal: " & Entidad.Clientes.fechaFinal _
                                                                                  & " fechaVencimiento: " & Entidad.Clientes.fechaVencimiento _
                                                                                  & " saldodoc: " & Entidad.Clientes.saldodoc _
                                                                                  & " usuario: " & Entidad.Clientes.usuario)
                log.Info(Entidad.Clientes.cadenaLog4Net)

                SIOP.Utils.WebRegistrarAuditoria("gConstkeyMailMasivo", String.Concat("Insertar Mail Masivo tipoCliente : ", Entidad.Clientes.tipoCliente, _
                                                                                 " CodSegmento : ", Entidad.Clientes.CodSegmento, _
                                                                                 " fechaInicio : ", Entidad.Clientes.fechaInicio, _
                                                                                 " fechaFinal : ", Entidad.Clientes.fechaFinal, _
                                                                                 " fechaFinal : ", Entidad.Clientes.fechaFinal, _
                                                                                 " fechaVencimiento : ", Entidad.Clientes.fechaVencimiento, _
                                                                                 " saldodoc : ", Entidad.Clientes.saldodoc, _
                                                                                 " usuario : ", Entidad.Clientes.usuario))


                Entidad.Clientes = Negocio.EstadoCuenta.mailsmasivos(Entidad.Clientes)

                If Entidad.Clientes.rpta = "OK" Then
                    cambioOFFSET = True
                    Entidad.Clientes.flag = 1
                Else
                    cambioOFFSET = False
                    MsgScript = Entidad.Clientes.msgError
                    Exit For
                End If

            Next

            If checks = False Then
                MsgScript = "Debe seleccionar por lo menor un segmento."
            End If

            If cambioOFFSET = True Then
                MsgScript = "La operacion se realizo con exito!!"
                Call Me.Inicializar()
            End If

            noAjax.alert(Me, MsgScript)

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsultaCobranzas", ex.Message.ToString))
            noAjax.alert(Me, ex.Message.ToString)
        End Try

    End Sub

    Private Sub EscaleraCobranzaMigracionEsp()

        Try
            Entidad.Clientes = New clbeCliente
            Negocio.EstadoCuenta = New clbcEstadoCuenta

            If gvCampana.Rows.Count = 0 Then
                noAjax.alert(Me, "No hay ningun campaña seleccinada")
                Exit Sub
            End If
            Dim checks As Boolean = False
            Dim campana As String
            Dim cambioOFFSET As Boolean = False
            Dim fecemiini As String = txtFecDesde.Text.Trim
            Dim fecinifin As String = txtFecHasta.Text.Trim
            Entidad.Clientes.flag = 0
            For Each Row As GridViewRow In Me.gvCampana.Rows

                RowCheckBox = Row.FindControl("CheckBoxSelected")

                If Not (RowCheckBox IsNot Nothing AndAlso RowCheckBox.Checked) Then
                    Continue For
                End If
                checks = True
                campana = Row.Cells(0).Text
                If String.IsNullOrEmpty(campana) Then
                    noAjax.alert(Me, "Error : No se encontro la campaña")
                    Exit Sub
                End If
                Entidad.Clientes.campana = campana
                Entidad.Clientes.fechaInicio = fecemiini
                Entidad.Clientes.fechaFinal = fecinifin
                Entidad.Clientes.usuario = Session("LOGIN")
                Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaCobranzas", "Escalera Cobranza – Migración Especial:" _
                                                                                  & " campaña: " & Entidad.Clientes.campana _
                                                                                  & " fechaInicio: " & Entidad.Clientes.fechaInicio _
                                                                                  & " fechaFinal: " & Entidad.Clientes.fechaFinal _
                                                                                  & " usuario: " & Entidad.Clientes.usuario)
                log.Info(Entidad.Clientes.cadenaLog4Net)

                SIOP.Utils.WebRegistrarAuditoria("gConstkeyEscCobranzaMigraEspecial", String.Concat("Insertar Escalera Cobranza – Migración Especial campaña : ", Entidad.Clientes.campana, _
                                                                                 " fechaInicio : ", Entidad.Clientes.fechaInicio, _
                                                                                 " fechaFinal : ", Entidad.Clientes.fechaFinal, _
                                                                                 " usuario : ", Entidad.Clientes.usuario))


                Entidad.Clientes = Negocio.EstadoCuenta.EscaleraCobranzaMigracionEsp(Entidad.Clientes)

                If Entidad.Clientes.rpta = "OK" Then
                    cambioOFFSET = True
                    Entidad.Clientes.flag = 1
                Else
                    cambioOFFSET = False
                    MsgScript = Entidad.Clientes.msgError
                    Exit For
                End If
            Next
            If checks = False Then
                MsgScript = "Debe seleccionar por lo menor una campaña"
            End If

            If cambioOFFSET = True Then
                MsgScript = "La operacion se realizo con exito!!"
                Call Me.Inicializar()
            End If
            noAjax.alert(Me, MsgScript)

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsultaCobranzas", ex.Message.ToString))
            noAjax.alert(Me, ex.Message.ToString)
        End Try

    End Sub

    Private Function EscaleraCobranza(ByVal tipoCons As String) As Boolean
        Dim lResult As Boolean = False
        Try
            p_PreCarga = Nothing
            Dim nombrefile As String = System.IO.Path.GetFileNameWithoutExtension(fileMasivo.PostedFile.FileName).ToString 'nhuaringa acccob cambio
            lResult = True
            p_PreCarga = Ls_Numero
            Return lResult
        Catch ex As Exception
            noAjax.alert(Me, ex.ToString)
            lResult = False
            Return lResult
        End Try

    End Function

    Sub PanelTipoAccion(ByVal TipoConsulta As String)
        LimpiarFormulario()
        If TipoConsulta = "0" Then
            FormularioInvisible()
        ElseIf TipoConsulta = "7" Then
            FormularioInvisible()
            PanelTipoCon1()
        ElseIf TipoConsulta = "8" Then
            TrFileVisible(False)
            FormularioInvisible()
            PanelTipoCon2()
        ElseIf TipoConsulta = "9" Then
            TrFileVisible(False)
            FormularioInvisible()
            PanelTipoCon3()
        End If

    End Sub

    Sub Inicializar()

        log.Info("AccionesCobranza | Inicializacion")
        FormularioInvisible()
        p_PreCarga = Nothing
        Ls_TipoAccion = New List(Of clbeCliente)
        Try
            Ls_TipoAccion = fc_ListarTipoAcciones("0")
            If Not (Ls_TipoAccion Is Nothing) Then
                CargarDropDownList(ddlTipoConsulta, Ls_TipoAccion)
            End If
            Entidad.Clientes.flag = "D"
            Dim MaxDiasFechas As String = Negocio.Operador.consultarTipoAccion(Entidad.Clientes).Item(0).FormatoArchivo.ToString
            hddDias.Value = MaxDiasFechas
            Entidad.Clientes.TipoAccionId = "7"
            Entidad.Clientes.flag = "T"
            Dim formatoEscalera As String = Negocio.Operador.consultarTipoAccion(Entidad.Clientes).Item(0).FormatoArchivo.ToString
            hddFormatoEsc.Value = formatoEscalera
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("EscaleraCobranza_Inicializar", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Private Sub CargarDropDownList(ByRef _DropDownList As System.Web.UI.WebControls.DropDownList, ByVal _Datos As Object)

        _DropDownList.DataSource = _Datos
        _DropDownList.DataBind()

    End Sub

    Sub FormularioInvisible()
        With Me
            .trFechas.Visible = False
            .trGrilla.Visible = False
            .trFile.Visible = False
            .trGrillasegm.Visible = False
            .trDiasSaldo.Visible = False
            .trCliente.Visible = False
            '.fileMasivo.Disabled = True

            '.btnNuevaAcc.Enabled = False
            '.btnAccProcesar.Enabled = False
        End With
    End Sub

    Sub LimpiarFormulario()
        With Me
            .fileMasivo.Controls.Clear()
            .gvCampana.DataSource = Nothing
            .gvSegmento.DataSource = Nothing
            .txtFecDesde.Text = String.Empty
            .txtFecHasta.Text = String.Empty
            .ddlTipoCliente.SelectedValue = 0
            .txtDias.Text = String.Empty
            .txtSaldo.Text = String.Empty
        End With
    End Sub

    Sub PanelTipoCon1()
        TrFileVisible(True)
        'trFile.Visible = True
        trGrilla.Visible = False
        trGrillasegm.Visible = False
        trDiasSaldo.Visible = False
        trFechas.Visible = True
        trCliente.Visible = False
        btnAccProcesar.Enabled = True
        'Me.btnAccProcesar.Disabled = False
        btnNuevaAcc.Enabled = True
        'fileMasivo.Disabled = False

    End Sub

    Sub PanelTipoCon2()
        trGrilla.Visible = True
        trGrillasegm.Visible = False
        trFechas.Visible = True
        trDiasSaldo.Visible = False
        trCliente.Visible = False
        btnAccProcesar.Enabled = True
        'Me.btnAccProcesar.Disabled = False
        btnNuevaAcc.Enabled = True
        TrFileVisible(False)
        ListarCampana()
    End Sub

    Sub PanelTipoCon3()
        trGrilla.Visible = False
        trGrillasegm.Visible = True
        trFechas.Visible = True
        trDiasSaldo.Visible = True
        trCliente.Visible = True
        btnAccProcesar.Enabled = True
        'Me.btnAccProcesar.Disabled = False
        btnNuevaAcc.Enabled = True
        TrFileVisible(False)
        ListarSegmento()
    End Sub

    Sub TrFileVisible(ByVal accion As Boolean)
        Dim a As String
        If accion = True Then
            a = "true"
        Else
            a = "false"
        End If
        'ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), "aaa", "trFileVisible('" & a & "')", True)

        trFile.Visible = accion

    End Sub

    Private Sub CargarCampana()

        Ls_Campana = New List(Of clbeCliente)
        Ls_Campana = par_Campana

        Me.gvCampana.DataSource = Ls_Campana
        Me.gvCampana.DataBind()

    End Sub

    Private Sub ListarCampana()
        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Ls_Campana = New List(Of clbeCliente)
        Dim c_consulta As New Consultas
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaCobranzas", "Listar Campañas")
        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Campana = Negocio.EstadoCuenta.consultarCampana()
        SIOP.Utils.WebRegistrarAuditoria("ConsultaCobranzas", String.Concat("BuscarCampañas : ", ""))
        If Ls_Campana Is Nothing OrElse Ls_Campana.Count = 0 Then
            noAjax.alert(Me, "No se listaron las campañas")
        End If
        par_Campana = Ls_Campana
        p_Campana = Ls_Campana
        Call Me.CargarCampana()
    End Sub

    Private Sub CargarSegmento()

        Ls_Segmento = New List(Of clbeCliente)
        Ls_Segmento = par_Segmento

        Me.gvSegmento.DataSource = Ls_Segmento
        Me.gvSegmento.DataBind()

    End Sub

    Private Sub ListarSegmento()
        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Ls_Segmento = New List(Of clbeCliente)
        Dim c_consulta As New Consultas
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaCobranzas", "Listar Segmentos")
        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Segmento = Negocio.EstadoCuenta.consultarSegmento()
        SIOP.Utils.WebRegistrarAuditoria("ConsultaCobranzas", String.Concat("BuscarSegmentos : ", ""))
        If Ls_Segmento Is Nothing OrElse Ls_Segmento.Count = 0 Then
            noAjax.alert(Me, "No se listaron los segmentos")
        End If
        par_Segmento = Ls_Segmento
        p_Segmento = Ls_Segmento
        Call Me.CargarSegmento()
    End Sub

    Sub CopiarRegistros(ByVal TipoAccion As String)
        If TipoAccion = 7 Then
            Dim nombrefile As String = System.IO.Path.GetFileNameWithoutExtension(fileMasivo.PostedFile.FileName).ToString 'nhuaringa acccob cambio
            Dim extensionFile As String = System.IO.Path.GetExtension(fileMasivo.PostedFile.FileName).ToString.ToLower
            Dim usuario As String = Session("LOGIN")

            Dim file As HtmlInputFile = fileMasivo
            Dim myFile As HttpPostedFile = fileMasivo.PostedFile

            Dim savelocation As String = AppDomain.CurrentDomain.BaseDirectory
            Dim origenFile As String = System.IO.Path.GetDirectoryName(fileMasivo.PostedFile.FileName).ToString 'nhuaringa acccbo cambio
            Dim directorio As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_wfrmCargaAccCobranza))
            Dim archivo As String = nombrefile

            Dim DesdeCompl As String = txtFecDesde.Text.Substring(6, 4) & txtFecDesde.Text.Substring(3, 2) & txtFecDesde.Text.Substring(0, 2)
            Dim HastaCompl As String = txtFecHasta.Text.Substring(6, 4) & txtFecHasta.Text.Substring(3, 2) & txtFecHasta.Text.Substring(0, 2)
            Dim nomArchivoMod As String = archivo & "_" & DesdeCompl & "_" & HastaCompl & extensionFile


           If SubirFileFTP_GF(file, savelocation, directorio, archivo & extensionFile, nomArchivoMod) = True Then

                noAjax.alert(Me, "El archivo se copio correctamente.")
                LimpiarFormulario()
            Else
                LimpiarFormulario()
                noAjax.alert(Me, "El archivo no se copio correctamente.")
                LimpiarFormulario()
            End If
        End If


    End Sub
#End Region

#Region "--- Funciones ---"


    Private Function fc_ListarTipoAcciones(ByVal CodTipoAcc As String) As List(Of clbeCliente)

        fc_ListarTipoAcciones = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        Entidad.Clientes.TipoAccionId = CodTipoAcc
        Entidad.Clientes.ValorAccion = "C"
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultasCobranzas_TipoConsulta")
        Entidad.Clientes.flag = "T"
        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_ListarTipoAcciones = Negocio.Operador.consultarTipoAccion(Entidad.Clientes)

        Return fc_ListarTipoAcciones

    End Function

    Function SubirFileFTP_GF(ByVal f As HtmlInputFile, ByVal SaveLocation As String, ByVal directorio As String, ByVal archivo As String, ByVal nomArchivoMod As String) As Boolean
        SubirFileFTP_GF = False
        Dim myFile As HttpPostedFile = fileMasivo.PostedFile
        Dim nfilelen As Integer = myFile.ContentLength
        Dim mydata(nfilelen - 1) As Byte
        Dim ruta_origen As String
        Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_FTPACC")

        Try
            myFile.InputStream.Read(mydata, 0, nfilelen)
            ruta_origen = SaveLocation & directorio & nomArchivoMod
            rutaDestino = rutaDestino & nomArchivoMod
            Entidad.Clientes.usuario = Session("LOGIN")
            Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaCobranzas", "Escalera Cobranza | SubirFileFTP:" _
                                                                                  & " ruta_origen: " & ruta_origen _
                                                                                  & " rutaDestino: " & rutaDestino _
                                                                                  & " nomArchivoModif.: " & nomArchivoMod _
                                                                                  & " usuario: " & Entidad.Clientes.usuario)
            log.Info(Entidad.Clientes.cadenaLog4Net)
            Dim newFile As New System.IO.FileStream(SaveLocation & directorio & nomArchivoMod, System.IO.FileMode.Create)
            newFile.Write(mydata, 0, mydata.Length)
            newFile.Close()

            SIOP.Utils.WebRegistrarAuditoria("gConstkeyFTPEscaleraCobranza", String.Concat("Subir escalera de cobranza ruta_origen : ", ruta_origen, _
                                                                                 " rutaDestino : ", rutaDestino, _
                                                                                 " directorio : ", directorio, _
                                                                                 " archivo : ", nomArchivoMod, _
                                                                                 " usuario : ", Entidad.Clientes.usuario))



            ControlProxyFTP.putFileFTP(ruta_origen, rutaDestino, ConstantesFS.K_COD_APP_FTP)
            System.IO.File.Delete(ruta_origen)
            SubirFileFTP_GF = True
        Catch ex As Exception
            SubirFileFTP_GF = False
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error :: " + ex.Message)))
        End Try

    End Function

    Private Function CopiarArchivos(ByVal origen As String, ByVal destino As String) As Boolean


        CopiarArchivos = False

        Try
            FileCopy(origen, destino)
            CopiarArchivos = True
        Catch ex As Exception
            CopiarArchivos = False
        End Try

        Return CopiarArchivos
    End Function

    Private Function fc_CargarArchivoPlano(ByVal tipoCons As String) As Boolean
        fc_CargarArchivoPlano = True
        If tipoCons = 7 Then
            tipoConsulta = "1"
            fc_CargarArchivoPlano = EscaleraCobranza(tipoCons)
        ElseIf tipoCons = 8 Then
            tipoConsulta = "2"
            If Not validarEscaleraMigra() = True Then
                fc_CargarArchivoPlano = False
                Exit Function
            Else
                EscaleraCobranzaMigracionEsp()
            End If
        ElseIf tipoCons = 9 Then
            tipoConsulta = "2"
            If Not validarMailMasivo() = True Then
                fc_CargarArchivoPlano = False
                Exit Function
            Else
                mailsmasivos()
            End If
        End If
    End Function

    Function validarEscalera() As Boolean
        validarEscalera = True
        Try
            If fileMasivo.Value Is Nothing Then
                noAjax.alert(Me, "Debe seleccionar un archivos con el formato 'escaleracobranza.txt'")
                validarEscalera = False
                Exit Function
            End If

            If txtFecDesde.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Debe ingresar la fecha inicial")
                validarEscalera = False
                Exit Function
            End If

            If txtFecHasta.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Debe ingresar la fecha final")
                validarEscalera = False
                Exit Function
            End If

            If CDate(txtFecDesde.Text) > CDate(txtFecHasta.Text) Then
                noAjax.alert(Me, "La fecha de inicio debe ser menor o igual a la fecha final.")
                validarEscalera = False
                Exit Function
            End If

            Entidad.Clientes.flag = "D"
            Dim formato As String = Negocio.Operador.consultarTipoAccion(Entidad.Clientes).Item(0).FormatoArchivo.ToString

            If DateDiff(DateInterval.Day, CDate(txtFecDesde.Text), CDate(txtFecHasta.Text)) > CInt(formato) Then
                noAjax.alert(Me, "El numero de dias maximo para el rango de fechas es " & formato)
                validarEscalera = False
                Exit Function
            End If

        Catch ex As Exception
            noAjax.alert(Me, "Error al validar la operacion")
            validarEscalera = False
        End Try

        Return validarEscalera

    End Function

    Function validarEscaleraMigra() As Boolean
        validarEscaleraMigra = True

        Try
            If gvCampana.Rows.Count = 0 Then
                noAjax.alert(Me, "No hay campañas seleccionadas")
                validarEscaleraMigra = False
                Exit Function
            End If

            If txtFecDesde.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Debe ingresar la fecha inicial")
                validarEscaleraMigra = False
                Exit Function
            End If

            If txtFecHasta.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Debe ingresar la fecha final")
                validarEscaleraMigra = False
                Exit Function
            End If

            If CDate(txtFecDesde.Text) > CDate(txtFecHasta.Text) Then
                noAjax.alert(Me, "La fecha de inicio debe ser menor o igual a la fecha final.")
                validarEscaleraMigra = False
                Exit Function
            End If

            Entidad.Clientes.flag = "D"
            Dim formato As String = Negocio.Operador.consultarTipoAccion(Entidad.Clientes).Item(0).FormatoArchivo.ToString

            If DateDiff(DateInterval.Day, CDate(txtFecDesde.Text), CDate(txtFecHasta.Text)) > CInt(formato) Then
                noAjax.alert(Me, "El numero de dias maximo para el rango de fechas es " & formato)
                validarEscaleraMigra = False
                Exit Function
            End If

        Catch ex As Exception
            noAjax.alert(Me, "Error al validar la operacion")
            validarEscaleraMigra = False
        End Try

        Return validarEscaleraMigra

    End Function

    Function validarMailMasivo() As Boolean
        validarMailMasivo = True

        Try
            If gvSegmento.Rows.Count = 0 Then
                noAjax.alert(Me, "No hay segmentos seleccionadas")
                validarMailMasivo = False
                Exit Function
            End If

            If ddlTipoCliente.SelectedValue = 0 Then
                noAjax.alert(Me, "Debe seleccionar un tipo de cliente")
                validarMailMasivo = False
                Exit Function
            End If

            If txtFecDesde.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Debe ingresar la fecha inicial")
                validarMailMasivo = False
                Exit Function
            End If

            If txtFecHasta.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Debe ingresar la fecha final")
                validarMailMasivo = False
                Exit Function
            End If

            Entidad.Clientes.flag = "D"
            Dim formato As String = Negocio.Operador.consultarTipoAccion(Entidad.Clientes).Item(0).FormatoArchivo.ToString

            If DateDiff(DateInterval.Day, CDate(txtFecDesde.Text), CDate(txtFecHasta.Text)) > CInt(formato) Then
                noAjax.alert(Me, "El numero de dias maximo para el rango de fechas es " & formato)
                validarMailMasivo = False
                Exit Function
            End If


            If CDate(txtFecDesde.Text) > CDate(txtFecHasta.Text) Then
                noAjax.alert(Me, "La fecha de inicio debe ser menor o igual a la fecha final.")
                validarMailMasivo = False
                Exit Function
            End If

            If txtDias.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Ingrese los el nro de dias vencidos")
                validarMailMasivo = False
                Exit Function
            End If

            If txtSaldo.Text.Trim = String.Empty Then
                noAjax.alert(Me, "Ingrese el monto del saldo doc.")
                validarMailMasivo = False
                Exit Function
            End If

        Catch ex As Exception
            noAjax.alert(Me, "Error al validar la operacion")
            validarMailMasivo = False
        End Try

        Return validarMailMasivo

    End Function

    Function validarFormato(ByVal nombrefile As String, ByVal tipoCons As Integer) As Boolean
        validarFormato = True
        Entidad.Clientes.TipoAccionId = tipoCons.ToString
        Entidad.Clientes.flag = "T"
        Dim formato As String = Negocio.Operador.consultarTipoAccion(Entidad.Clientes).Item(0).FormatoArchivo.ToString
        Dim formatoapli As String = nombrefile + ".txt" 'nhuaringa acccob cambio
        Try
            If tipoCons = 7 Then 'EscaleraCobranza
                If Not formatoapli.Equals(formato) Then
                    noAjax.alert(Me, "El archivo seleccionado debe tener el nombre " & formato)
                    validarFormato = False
                    Exit Function
                End If
            End If
        Catch ex As Exception
            noAjax.alert(Me, ex.ToString)
            validarFormato = False
        End Try
        Return validarFormato
    End Function

    Function ValidarContenido(ByVal line As List(Of String), ByVal tipoCons As Integer) As Boolean

        ValidarContenido = True

        Ls_Numero = New List(Of String)

        Dim i As Integer = 0

        For Each sLine As String In line
            If i > 0 Then
                Try
                    If String.IsNullOrEmpty(sLine) Then
                        noAjax.alert(Me, "Existen espacios en blanco en el archivo.")
                        ValidarContenido = False
                    End If

                    sLine = Trim(sLine)
                    Dim resultadoValidacionLinea As String
                    If tipoCons = 7 Then 'MigracionPrepago

                        'resultadoValidacionLinea = validarLinea(sLine, 1)

                        'If resultadoValidacionLinea <> "" Then
                        '    noAjax.alert(Me,resultadoValidacionLinea)
                        '    ValidarContenido = False
                        'End If

                    ElseIf tipoCons = 8 Then 'DesactivacionMorosidad

                        resultadoValidacionLinea = validarLinea(sLine, 2)

                        If resultadoValidacionLinea <> "" Then
                            noAjax.alert(Me, resultadoValidacionLinea)
                            ValidarContenido = False
                        End If

                    ElseIf tipoCons = 9 Then 'DesactivacionF07

                        resultadoValidacionLinea = validarLinea(sLine, 2)

                        If resultadoValidacionLinea <> "" Then
                            noAjax.alert(Me, resultadoValidacionLinea)
                            ValidarContenido = False
                        End If

                    End If

                Catch ex As Exception
                    noAjax.alert(Me, "El nombre del archvo no corresponde al formato")
                    ValidarContenido = False
                End Try
            End If
            Ls_Numero.Add(sLine)
            i = 1
        Next
        Return ValidarContenido
    End Function

    Function validarLinea(ByVal texto As String, ByVal tipo As Integer) As String
        validarLinea = ""

        If tipo = 1 Then
            If Not IsNumeric(texto) Then
                validarLinea = "Existen registros en el archivo que no son numericos."
                Exit Function
            End If

            If texto.Length <> 9 Then
                validarLinea = "Existen nros. de telefono que en el archivo que no son numericos."
                Exit Function
            End If
        ElseIf tipo = 2 Then
            If texto.Length < 11 Then
                validarLinea = "Existen registros que no son validos."
                Exit Function
            End If

            Dim ubicacionEspacio As Integer = texto.IndexOf(" ")

            If ubicacionEspacio <> 9 Then
                validarLinea = "Existen nros. de telefono que en el archivo que no son numericos."
                Exit Function
            End If

            If Not IsNumeric(texto.Substring(0, ubicacionEspacio)) Then
                validarLinea = "Existen registros en el archivo que no son numericos."
                Exit Function
            End If

            If texto.Substring(ubicacionEspacio + 1, texto.Length - ubicacionEspacio - 1) = "" Then
                validarLinea = "Existen registros en el archivo que no son correctos."
                Exit Function
            End If
        ElseIf tipo = 3 Then

            Dim ubicacionEspacio As Integer = texto.IndexOf(" ")
            Dim ubicacionEspacio2 As Integer = texto.Substring(ubicacionEspacio + 1, texto.Length - ubicacionEspacio - 1).IndexOf(" ") + ubicacionEspacio + 1

            If Not IsNumeric(texto.Substring(ubicacionEspacio + 1, ubicacionEspacio2 - ubicacionEspacio - 1)) Then
                validarLinea = "Existen registros en el archivo que no son correctos."
                Exit Function
            End If


        End If

        Return validarLinea

    End Function

#End Region

End Class