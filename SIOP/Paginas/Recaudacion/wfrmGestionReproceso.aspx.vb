Imports System.Web
Imports System.IO
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports log4net

Imports System.Net
Imports System.Net.FileWebRequest
Imports System.Net.FileWebResponse
Imports System.Net.FtpWebRequest
Imports System.Net.FtpWebResponse
Imports System.Web.Services
Imports System.Web.Script.Services

Public Class wfrmGestionReproceso
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmCargaArchivo))
    Private webBase As WebBase = Nothing
    Private CadReporte As StringBuilder = Nothing


#End Region

#Region " LLENAR COMBOS "

    Private Sub ComboEntidad(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcEntidadRec
            Dim lista As List(Of clbeEntidadRec) = GetListaEntidad()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pEntidadRecID"
                    .DataTextField = "pDescripEntRec"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Entidades Recaudadoras.")
        End Try
    End Sub

    Private Function GetListaEntidad() As List(Of clbeEntidadRec)
        Dim objInput As New clbeEntidadRec()
        Dim objLista As New clbcEntidadRec()
        Dim lista As List(Of clbeEntidadRec) = Nothing

        objInput.pEntidadRecID = Nothing
        objInput.pDescripEntRec = Nothing
        objInput.pEstado = 1

        Try
            lista = objLista.BusquedaEntidadRec(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Entidades Recaudadoras.")
        End Try

        Return lista
    End Function

    Private Sub CheckListTipoPago(ByVal _chkList As CheckBoxList)
        Try
            Dim objNeg As New clbcTipoPago()
            Dim lista As List(Of clbeTipoPago) = GetListaTipoPago()
            lista = (From item In lista Where item.pEstado = 1 Order By item.pTipoPagoDescripcion Ascending Select item).ToList()

            If lista.Count > 0 Then
                With _chkList
                    .DataSource = lista
                    .DataValueField = "pTipoPagoID"
                    .DataTextField = "pTipoPagoDescripcion"
                    .DataBind()
                End With
            Else
                _chkList.Items.Clear()
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo tipo de pago.")
        End Try
    End Sub

#End Region

#Region "--- METODOS GENERALES ---"

    Private Sub Inicializar()
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - -----------------------------------------------------------------------------------------------------------------------")))
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Cargando página GESTIÖN DE REPROCESO ")))
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - -----------------------------------------------------------------------------------------------------------------------")))

        ComboEntidad(Me.ddlEntidad)
        CheckListTipoPago(Me.chklTipoPago)

        divFecha.Style.Add("display", "none")
        divArchivo.Style.Add("display", "block")
    End Sub

    Private Sub LimpiarCarga()
        Me.ddlEntidad.SelectedIndex = 0
        Me.fldArchivo.Dispose()
        Me.txtFecha.Text = Format(Date.Now, "dd/MM/yyyy")
        Me.chklTipoPago.ClearSelection()
        Me.divFecha.Style.Add("display", "none")
        Me.divArchivo.Style.Add("display", "block")
        Me.panelBotones.Style.Add("display", "none")
        Me.chklTipoPago.Enabled = True
    End Sub

    Private Sub SubirFileFTP(ByVal SaveLocation As String, ByVal directorio As String, ByVal archivo As String, ByRef desError As String, ByRef msjRespuesta As String)
        Dim ruta_origen As String
        Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_DESTINO_OAC")
        Try
            ruta_origen = SaveLocation & directorio & archivo
            rutaDestino = rutaDestino & archivo
            Dim msjConfirmacion As Boolean = True

            Try
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Enviando el archivo " & archivo & " al FTP " & rutaDestino)))
                ControlProxyFTP.putFileFTP_NoDelete(ruta_origen, rutaDestino, ConstantesFS.K_COD_APP_FTP)
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Correcto: Se envió el archivo " & archivo & " al FTP cuya ruta es " & rutaDestino)))
            Catch ex As Exception
                desError &= "Envio a Servidor FTP falló - " & ex.Message.ToString()
                msjConfirmacion = False
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: No se envió el archivo " & archivo & " al FTP cuya ruta es " & rutaDestino)))
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
            End Try

            Try
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Inicio: Borrar archivo " & archivo & " de la carpeta temporal " & ruta_origen)))
                System.IO.File.Delete(ruta_origen)
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Correcto: Se borro el archivo " & archivo & " de la carpeta temporal " & ruta_origen)))
            Catch ex As Exception
                msjConfirmacion = False
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: No se borro el archivo " & archivo & " de la carpeta temporal " & ruta_origen)))
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
            End Try

            If msjConfirmacion Then
                msjRespuesta = "Se ha cargado correctamente el/los archivo.|"
            Else
                msjRespuesta = "Error en la carga de archivo.|"
            End If
        Catch ex As Exception
            desError &= "Metodo SubirFileFTP() falló - " & ex.Message.ToString()
            Utils.mensaje(Me, "Error al subir el archivo Batch.", 1)
        End Try

    End Sub

    Private Sub SubirFileTempFTP(ByVal SaveLocation As String, ByVal directorio As String, ByVal archivo As String, ByRef desError As String)
        Dim myFile As HttpPostedFile = fldArchivo.PostedFile
        Dim nfilelen As Integer = myFile.ContentLength
        Dim mydata(nfilelen - 1) As Byte
        Dim ruta_origen As String
        Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_DESTINO_OAC")
        Try
            myFile.InputStream.Read(mydata, 0, nfilelen)
            ruta_origen = SaveLocation & directorio & archivo
            rutaDestino = rutaDestino & archivo
            Dim msjConfirmacion As Boolean = True
            Try
                Dim newFile As New System.IO.FileStream(SaveLocation & directorio & archivo, System.IO.FileMode.Create)
                newFile.Write(mydata, 0, mydata.Length)
                newFile.Close()
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Correcto: Se creó el archivo " & archivo & " en la carpeta temporal " & ruta_origen)))

            Catch ex As Exception
                desError &= " Creación de Archivo Temporal falló - " & ex.Message.ToString()
                msjConfirmacion = False
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: No creó el archivo " & archivo & " en la carpeta temporal " & ruta_origen)))
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
            End Try
        Catch ex As Exception
            desError &= "Metodo SubirFileFTP() falló - " & ex.Message.ToString()
            Utils.mensaje(Me, "Error al subir el archivo Batch.", 1)
        End Try
    End Sub

    Public Function LLenarTablaArchivosCargados(strError As String, nombreArchivo As String, strIdEntidad As String, codReproceso As Integer) As Integer
        Dim objEntCargaArchivo As New clbeReprocesoConciliacion()
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim iIdCargaArchivo As Integer
        Try
            objEntCargaArchivo.pLote = 0 'prueba falta
            objEntCargaArchivo.pIdArchivo = nReproceso.ValidaArchivo(nombreArchivo.ToUpper, strIdEntidad, Comunes.TipoProceso.Reproceso)
            objEntCargaArchivo.pIdEntidad = Convert.ToInt32(strIdEntidad)
            objEntCargaArchivo.pNombreArchivo = nombreArchivo.ToUpper.ToString()
            objEntCargaArchivo.pCodTipoProceso = codReproceso
            objEntCargaArchivo.pObservacion = strError
            objEntCargaArchivo.pIdEstadoArchivo = IIf(strError.Equals(String.Empty), Comunes.EstadoArchivo.Pendiente, Comunes.EstadoArchivo.NoExiste)
            objEntCargaArchivo.pUsuarioCreacion = HttpContext.Current.Session("Login")
            objEntCargaArchivo.pIpCliente = CStr(HttpContext.Current.Request.UserHostAddress)
            objEntCargaArchivo.pIpHost = CStr(System.Net.Dns.GetHostName)

            Dim objNegReproceso As New clbcReprocesoConciliacion()
            iIdCargaArchivo = objNegReproceso.RegistroArchivoCargadoOAC(objEntCargaArchivo)

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Correcto: Se grabó información en la Tabla SIOPT_ARCHIVOS_CARGA.")))
        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: Al grabar información en la Tabla SIOPT_ARCHIVOS_CARGA.")))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
        End Try

        Return iIdCargaArchivo
    End Function

    Public Sub RegistrarReprocesoyTipoPago(ByVal idArchivo As Integer, ByRef result As Integer, ByVal idEntidad As Integer, ByVal tiposPago As String, ByRef strError As String)
        Dim objReproceConciliacion As New clbeReprocesoConciliacion()
        Dim objReproceTipoPago As New clbeReprocesoConciliacion()
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim arrayTipoPago As New ArrayList()
        Dim tipoPagos As String()
        Dim pResultado As Integer
        tipoPagos = tiposPago.Split("|")
        Try
            objReproceConciliacion.pIdArchivoCarga = idArchivo
            objReproceConciliacion.pIdEntidad = idEntidad
            objReproceConciliacion.pFechaConciliacion = txtFecha.Text
            objReproceConciliacion.pIdEstado = IIf(strError.Equals(String.Empty), Comunes.EstadoArchivo.Pendiente, Comunes.EstadoArchivo.NoExiste)
            objReproceConciliacion.pIpCliente = CStr(HttpContext.Current.Request.UserHostAddress)
            objReproceConciliacion.pIpHost = CStr(System.Net.Dns.GetHostName)
            objReproceConciliacion.pUsuarioCreacion = HttpContext.Current.Session("Login")

            For Each tipoPago In tipoPagos
                arrayTipoPago.Add(tipoPago)
            Next

            objReproceConciliacion.arrayTipoPago = arrayTipoPago

            Dim strTipoPago As String = String.Empty
            Dim iPendienteReg As Int32 = 0
            Dim strEntidadCajas As String = ConfigurationManager.AppSettings("codParametro_FlagEntidadSICAR")

            ExisteTipoPago(objReproceConciliacion, strTipoPago, iPendienteReg, pResultado)
            If iPendienteReg > 0 Then
                nReproceso.RegistraReprocesoyTipoPago(objReproceConciliacion)
            End If

            If strTipoPago.Length > 0 And iPendienteReg > 0 And pResultado = 1 Then
                MensajeRes("Se registro correctamente el reproceso. El tipo de pago " + strTipoPago + " ya fue registrado para su reproceso.")
                result = 1
            ElseIf strTipoPago.Length > 0 And iPendienteReg = 0 And pResultado = 1 Then
                MensajeRes("El tipo de pago " + strTipoPago + " ya fue registrado para su reproceso.")
                result = 1
            ElseIf strTipoPago.Length = 0 And iPendienteReg = 0 And pResultado = 1 Then
                MensajeRes("Se registro correctamente el reproceso.")
                result = 1
            ElseIf pResultado = 0 Then
                MensajeRes("No se pudo registrar el reproceso.")
                result = 1
            End If

            If ddlEntidad.SelectedValue <> strEntidadCajas Then
                result = 0
            End If

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Correcto: Se grabó información en las Tablas SIOPT_REPROCESO y SIOPT_REPROCESO_TIPOPAGO.")))
        Catch ex As Exception
            result = -1
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: Al grabar información en las Tablas SIOPT_REPROCESO y SIOPT_REPROCESO_TIPOPAGO.")))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
        End Try

    End Sub

#End Region

#Region "--- FUNCIONES ---"
    Private Sub Mostrar_Focus(ByVal txt As String)
        Dim StrScript As String
        StrScript = "<script>"
        StrScript &= "document.getElementById('" + txt + "').focus();"
        StrScript &= "</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "ClientScritRepro", StrScript)
    End Sub

    Private Function GetListaTipoPago() As List(Of clbeTipoPago)
        Dim objInput As New clbeTipoPago()
        Dim objLista As New clbcTipoPago()
        Dim lista As List(Of clbeTipoPago) = Nothing

        objInput.pTipoPagoID = Nothing
        objInput.pTipoPagoDescripcion = Nothing

        Try
            lista = objLista.BusquedaTipoPagoActivos(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar tipo de pagos.")
        End Try

        Return lista
    End Function


    Private Sub Mensaje(ByRef oPage As Page, ByRef strMensaje As String, Optional ByVal flag_limite_caracteres As Integer = 0)
        If String.IsNullOrEmpty(strMensaje) Then
            Return
        End If

        strMensaje = Trim(strMensaje)
        strMensaje = strMensaje.Replace("'", "")
        strMensaje = strMensaje.Replace("(", "")
        strMensaje = strMensaje.Replace(")", "")

        If flag_limite_caracteres = 0 Then
            If strMensaje.Length > 70 Then
                strMensaje = Left(strMensaje, 100)
            End If
        End If

        ScriptManager.RegisterClientScriptBlock(oPage, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", strMensaje), True)

    End Sub

    Private Sub MensajeRes(ByVal mensaje As String)
        noAjax.lanzaScript(Me, "window.onload = function() {alert('" + mensaje + "');}")
    End Sub

    Private Function ValidarCargarArchivo() As Boolean
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim iResultado As Integer

        If Not ValidaSeleccion() Then
            Return False
        End If

        If fldArchivo.Value.Trim = String.Empty Then
            MensajeRes("Debe seleccionar un archivo para procesar.")
            Return False
        Else
            Dim fileInfo As New FileInfo(fldArchivo.PostedFile.FileName)
            iResultado = nReproceso.ValidaArchivo(fileInfo.Name.ToUpper, ddlEntidad.SelectedValue, Convert.ToString(Comunes.TipoProceso.Reproceso))

            If iResultado <> -1 Then
                If Not iResultado > 0 Then
                    MensajeRes("El nombre del archivo no tiene el formato correcto.")
                    Return False
                End If

                If iResultado = -2 Then
                    MensajeRes("El nombre del archivo no coincide con el formato de la entidad seleccionada.")
                    Return False
                End If

                If iResultado = -3 Then
                    MensajeRes("El nombre del archivo no se encuentra registrado o activo.")
                    Return False
                End If
            End If
        End If

        Return True
    End Function


    Private Function ValidaCajas() As Boolean

        If Not ValidaSeleccion() Then
            Return False
        End If

        If txtFecha.Text = String.Empty Then
            MensajeRes("Seleccionar fecha.")
            Return False
        ElseIf Not Convert.ToDateTime(Me.txtFecha.Text).Date < Date.Now.Date.AddDays(-1) Then
            MensajeRes("La fecha seleccionada debe ser menor a " + String.Format(Date.Now.Date.AddDays(-1), "DD/MM/YYYY"))
            Return False
        End If

        Return True
    End Function

    Private Function ValidaSeleccion() As Boolean

        If Me.ddlEntidad.SelectedIndex = 0 Then
            MensajeRes("Debe seleccionar entidad.")
            Return False
        ElseIf Me.chklTipoPago.SelectedValue.Length = 0 Then
            MensajeRes("Debe seleccionar al menos una forma de pago.")
            Return False
        End If

        Return True
    End Function

    Private Function ValidarFile() As Boolean
        Dim respuesta As Boolean = True

        Dim rutaArchivo As String
        Dim extension As String
        Dim flag As Integer = 0

        If fldArchivo.Value.Trim = "" Then
            MensajeRes("Debe seleccionar archivo para cargar.")
            respuesta = False
        Else

            rutaArchivo = fldArchivo.Value.ToString
            extension = Right(UCase(rutaArchivo), 3)

            If Not (extension.ToLower() = "txt") Then
                MensajeRes("La extension del archivo es inválida.")
                respuesta = False
            Else
                If fldArchivo.PostedFile.ContentLength = 0 Then
                    MensajeRes("El archivo debe contener información.")
                    respuesta = False
                End If
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                Dim archivoMaxLen As Int32 = Convert.ToInt32(ConfigurationManager.AppSettings("gConstkeymaxRequestLengthCargaArchivo"))
                Dim tamArch As Int32 = Convert.ToInt32(fldArchivo.PostedFile.ContentLength)

                If (Convert.ToDouble(tamArch / 1024) > archivoMaxLen) Then
                    MensajeRes("El archivo no puede superar los " & archivoMaxLen.ToString() & " Kb.")
                    respuesta = False
                End If
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            End If
        End If

        Return respuesta
    End Function

    Private Function ExisteArchivoCargado(ByVal nombreArchivo As String, ByRef idEntidad As String) As Boolean
        Dim exito As Boolean = True
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim cteTodos As String = "-1"
        Dim bNoExiste As Boolean = False, bErrado As Boolean = False, bConciliado As Boolean, bExtraido As Boolean

        Dim listaArchivo As List(Of clbeReprocesoConciliacion) = nReproceso.ExisteArchivoCargadoOAC(Convert.ToUInt32(idEntidad), nombreArchivo.ToUpper(), Convert.ToInt32(cteTodos))


        If (listaArchivo.Count > 0) Then

            Dim lista_NoExiste As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                        Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.NoExiste
                                                                        Select ite).ToList()

            Dim lista_Errado As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                        Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.Errado
                                                                        Select ite).ToList()

            Dim lista_Conciliado As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                          Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.Conciliado
                                                                          Select ite).ToList()

            Dim lista_Extraido As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                          Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.Extraido
                                                                          Select ite).ToList()

            If lista_NoExiste.Count > 0 Then
                Dim idArchivoCargado As Integer = 0
                For Each listaNoExiste As clbeReprocesoConciliacion In lista_NoExiste
                    If listaNoExiste.pObservacion = "" Then
                        idArchivoCargado = listaNoExiste.pIdArchivoCarga
                        nReproceso.EliminarArchivoCargadoOAC(idArchivoCargado)
                    End If
                Next
                bNoExiste = True
            End If

            If lista_Errado.Count > 0 Then
                bErrado = True
            End If

            If lista_Conciliado.Count > 0 Then
                bConciliado = True
            End If

            If lista_Extraido.Count > 0 Then
                bExtraido = True
            End If

            If bNoExiste = False AndAlso bErrado = False AndAlso bConciliado = False AndAlso bExtraido = False Then
                MensajeRes("El archivo a cargar ya fue subido, no es posible cargarlo.")
                exito = False
            End If

        End If

        Return exito


    End Function

    Private Sub ExisteTipoPago(ByVal e As clbeReprocesoConciliacion, ByRef tipoPag As String, ByRef pendienteReg As Int32, ByRef pResultado As Integer)
        Dim nReproceso As New clbcReprocesoConciliacion()
        Try
            Dim listaExisteTipoPagos As List(Of clbeReprocesoConciliacion) = nReproceso.ConsultarTiposPagPorReproceso(e)
            Dim listTipoEncontrado As List(Of clbeReprocesoConciliacion)
            Dim iItem As Integer
            Dim listadoTipoPago As New ArrayList

            For Each tp In e.arrayTipoPago
                listadoTipoPago.Add(tp)
            Next

            Dim idx As Integer = 0
            For Each iItem In listadoTipoPago
                listTipoEncontrado = (From p In listaExisteTipoPagos
                                       Where p.pIdTipoPago = iItem
                                       Select p).ToList()

                If listTipoEncontrado.Count > 0 Then
                    tipoPag += listTipoEncontrado(0).pDescripTipoPago + ", "
                    idx = e.arrayTipoPago.IndexOf(listTipoEncontrado(0).pIdTipoPago.ToString())
                    e.arrayTipoPago.RemoveAt(idx)
                Else
                    pendienteReg += 1
                End If
            Next

            If tipoPag.Length > 0 Then
                tipoPag = tipoPag.Substring(0, tipoPag.Length - 2)
            End If
            pResultado = 1
        Catch ex As Exception
            pResultado = 0
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error en valida ExisteTipoPago - Reproceso.")))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
        End Try
    End Sub

#End Region

#Region "-- EVENTO LOAD --"

    Private Sub seteaCheckBoxes()
        Dim checkBoxes_Select$ = ""
        If Not (HttpContext.Current.Cache("checks") = Nothing) Then
            checkBoxes_Select = HttpContext.Current.Cache("checks")
        End If

        If (checkBoxes_Select <> "") Then
            Dim checks = checkBoxes_Select
            Dim oArrayValues = checks.ToString().Split(";")
            If (oArrayValues.Count > 0) Then
                Me.chklTipoPago.ClearSelection()
                For Each oCheck In oArrayValues
                    For index = 0 To chklTipoPago.Items.Count - 1
                        Dim oItem = chklTipoPago.Items(index)
                        If (Integer.Parse(oItem.Value) = Integer.Parse(oCheck.Replace("""", ""))) Then
                            oItem.Selected = True
                        End If
                    Next
                Next
            End If
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then
            seteaCheckBoxes()
            Return
        End If

        SIOP.Utils.LimpiarSessionesLocales()

        If Not (IsPostBack) Then
            Inicializar()
            Me.txtFecha.Text = Format(Date.Now, "dd/MM/yyyy")
        End If

        If Not Request.QueryString("Metodo") Is Nothing Then
            Select Case (Request.QueryString("Metodo"))
                Case "ReprocesoArchivos"
                    ReprocesoArchivos(Request.QueryString("sCadenaRutaArchivos"), Request.QueryString("sIdEntidad"), Request.QueryString("sTipoPago"))
                Case "EliminarTemporal"
                    EliminarTemporal(Request.QueryString("sRutaArchivo"))
            End Select
        End If

    End Sub

#End Region

#Region "-- EVENTOS --"

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        noAjax.Ejecutar(sender)
    End Sub

    Private Sub ddlEntidad_DataBound(sender As Object, e As System.EventArgs) Handles ddlEntidad.DataBound
        sender.Items.Insert(0, "-- Seleccione Opción --")
        sender.Items(0).Value = ""
    End Sub

    Private Sub ddlEntidad_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlEntidad.SelectedIndexChanged
        Try
            If ddlEntidad.SelectedValue = ConfigurationManager.AppSettings("strIdCajas_Entidad") Then
                divFecha.Style.Add("display", "block")
                divArchivo.Style.Add("display", "none")
                panelBotones.Style.Add("display", "block")
                Me.chklTipoPago.ClearSelection()

            Else
                divFecha.Style.Add("display", "none")
                divArchivo.Style.Add("display", "block")
                panelBotones.Style.Add("display", "none")
            End If

            Me.chklTipoPago.ClearSelection()
            Me.chklTipoPago.Enabled = True
            Me.txtFecha.Text = Format(Date.Now, "dd/MM/yyyy")
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
        End Try
    End Sub
    Private Sub btnAnadir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAnadir.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón añadir - btnAñadir_Click")))
        Me.chklTipoPago.Enabled = False
        Try
            If ddlEntidad.SelectedValue <> ConfigurationManager.AppSettings("strIdCajas_Entidad") Then
                Dim fileInfo As New FileInfo(Me.fldArchivo.PostedFile.FileName)

                Dim FilePeso% = fldArchivo.PostedFile.ContentLength / 1020
                Dim maxPeso% = 19999
                If (Not (HttpContext.Current.Session("FilePeso") Is Nothing)) Then
                    FilePeso = Convert.ToInt32(HttpContext.Current.Session("FilePeso")) + FilePeso
                Else
                    If (Not (HttpContext.Current.Session("arregloRutas") Is Nothing)) Then
                        Dim oArray = HttpContext.Current.Session("arregloRutas").ToString().Split(",")
                        Dim countArray = oArray.Count()
                        If (countArray > 1) Then
                            For index = 0 To countArray - 2
                                Dim pathFile$ = oArray(index)
                                If (countArray = 1) Then
                                    pathFile = pathFile.Replace("[", "")
                                    pathFile = pathFile.Replace("]", "")
                                ElseIf (index = 0) Then
                                    pathFile = pathFile.Replace("[", "")
                                ElseIf (index = (countArray - 1)) Then
                                    pathFile = pathFile.Replace("]", "")
                                End If
                                pathFile = pathFile.Replace("""", "")
                                If (File.Exists(pathFile) = True) Then
                                    Dim oFile As New FileInfo(pathFile)
                                    Dim oPeso% = oFile.Length / 1020
                                    FilePeso = FilePeso + oPeso
                                End If
                            Next
                        End If
                    End If
                End If
                If (FilePeso > maxPeso) Then
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - El peso de los archivos supero el tamaño maximo")))
                    ScriptManager.RegisterClientScriptBlock(Me, GetType(System.Web.UI.Page), "alerta", "alert('El peso de los archivos supero el tamaño maximo');", True)
                    chklTipoPago.Enabled = True
                    If (Not (HttpContext.Current.Session("arregloRutas") Is Nothing)) Then
                        Dim oArray = HttpContext.Current.Session("arregloRutas").ToString().Split(",")
                        Dim countArray = oArray.Count()
                        Dim cadenaArray$ = ""
                        If (countArray = 1) Then
                            cadenaArray = "[ ]"
                        Else
                            chklTipoPago.Enabled = False
                            For index = 0 To countArray - 2
                                If (index = 0) Then
                                    cadenaArray = oArray(index)
                                Else
                                    cadenaArray = cadenaArray + "," + oArray(index)
                                End If
                            Next
                            If Not (cadenaArray.Contains("]")) Then
                                cadenaArray = cadenaArray + "]"
                            End If
                        End If
                        HttpContext.Current.Session("arregloRutas") = cadenaArray
                    End If
                    Return
                Else
                    HttpContext.Current.Session("FilePeso") = FilePeso
                End If

                If (ValidarCargarArchivo() = True AndAlso ExisteArchivoCargado(fileInfo.Name.ToUpper, Me.ddlEntidad.SelectedValue.ToString) = True) Then
                    Dim _saveLocationAplication As String = AppDomain.CurrentDomain.BaseDirectory
                    Dim _directorioTEMP As String = ConfigurationManager.AppSettings("DirectorioTEMP_ReprocesoConciliacion")

                    If Not (Directory.Exists(_saveLocationAplication + _directorioTEMP)) Then
                        Directory.CreateDirectory(_saveLocationAplication + _directorioTEMP)
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Correcto: Se creó la carpeta " & _directorioTEMP & " en la ruta " & _saveLocationAplication)))
                    Else
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Correcto: Si existe la carpeta " & _directorioTEMP & " en la ruta " & _saveLocationAplication)))
                    End If

                    If ValidarFile() Then
                        Dim desError As String = String.Empty
                        'crea el archivo txt en la carpeta temporal del servidor y luego lo envia al FTP
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método SubirFileFTP()")))
                        SubirFileTempFTP(_saveLocationAplication, _directorioTEMP, fileInfo.Name.ToUpper.ToString(), desError)
                        Me.btnReprocesar.Disabled = False
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método SubirFileFTP()")))
                    End If
                End If
            End If

        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error: " + ex.Message.ToString())))
        End Try
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del botón añadir - btnAñadir_Click")))
    End Sub

    Sub ReprocesoArchivos(ByVal strCadenaRutaArchivos As String, ByVal strIdEntidad As String, ByVal tiposPago As String)
        Dim listaRutas As String()
        Dim msjRespuesta As String = String.Empty
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim codReproceso As Integer
        codReproceso = nReproceso.generarCodReproceso()
        listaRutas = strCadenaRutaArchivos.Split("|")

        For Each rutaArchivo In listaRutas
            If rutaArchivo <> "" Then

                Dim nombreArchivo As String = rutaArchivo.Substring(rutaArchivo.LastIndexOf("\") + 1).ToString()
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón reprocesar - btnReprocesar_Click")))
                Dim resultado As Int32
                Try
                    'crea el directorio para el almacenamiento del archivo txt en el servidor
                    Dim _saveLocationAplication As String = AppDomain.CurrentDomain.BaseDirectory
                    Dim _directorioTEMP As String = ConfigurationManager.AppSettings("DirectorioTEMP_ReprocesoConciliacion")

                    If Not (Directory.Exists(_saveLocationAplication + _directorioTEMP)) Then
                        Directory.CreateDirectory(_saveLocationAplication + _directorioTEMP)
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Correcto: Se creó la carpeta " & _directorioTEMP & " en la ruta " & _saveLocationAplication)))
                    Else
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Correcto: Si existe la carpeta " & _directorioTEMP & " en la ruta " & _saveLocationAplication)))
                    End If

                    Dim desError As String = String.Empty
                    Dim idCargaArchivo As Integer

                    'crea el archivo txt en la carpeta temporal del servidor y luego lo envia al FTP
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método |()")))
                    SubirFileFTP(_saveLocationAplication, _directorioTEMP, nombreArchivo.ToUpper(), desError, msjRespuesta)
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método SubirFileFTP()")))

                    'Guardamos el archivo
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método LLenarTablaArchivosCargados()")))
                    idCargaArchivo = LLenarTablaArchivosCargados(desError, nombreArchivo, strIdEntidad, codReproceso)
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método LLenarTablaArchivosCargados()")))

                    'Guardamos reproceso y reprocesotipopago
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método RegistrarReprocesoyTipoPago()")))
                    RegistrarReprocesoyTipoPago(idCargaArchivo, resultado, strIdEntidad, tiposPago, desError)
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método RegistrarReprocesoyTipoPago()")))

                    '*******************************************************************************************
                    Call LimpiarCarga()
                    webBase = New WebBase
                    webBase.registrarAuditoria("gConstkeyTransReprocConcCargaArchivo", "Carga de archivo: " & rutaArchivo.ToString(), "", "")

                Catch ex As Exception
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error: " + ex.Message.ToString())))
                End Try
            End If
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del botón reprocesar - btnReprocesar_Click")))

        Next

        ' If ((msjRespuesta.ToUpper()).Contains("ERROR")) Then
        Me.chklTipoPago.ClearSelection()
        HttpContext.Current.Cache("checks") = ""
        ' End If

        Response.Write(msjRespuesta.ToString)
    End Sub

    Sub EliminarTemporal(ByVal strRutasArchivos As String)
        Dim listaRutas As String()
        listaRutas = strRutasArchivos.Split("|")
        For Each rutaArchivo In listaRutas
            If rutaArchivo <> "" Then
                Dim archivo As String = rutaArchivo.Substring(rutaArchivo.LastIndexOf("\") + 1).ToString()
                archivo = archivo.ToUpper
                Dim _saveLocationAplication As String = AppDomain.CurrentDomain.BaseDirectory
                Dim _directorioTEMP As String = ConfigurationManager.AppSettings("DirectorioTEMP_ReprocesoConciliacion")
                Dim ruta_origen As String
                Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_DESTINO_OAC")
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón eliminarTemp - btnEliminarTemp_Click")))
                Try
                    ruta_origen = _saveLocationAplication & _directorioTEMP & archivo
                    rutaDestino = rutaDestino & archivo
                    Try
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Inicio: Borrar archivo " & archivo & " de la carpeta temporal " & ruta_origen)))
                        System.IO.File.Delete(ruta_origen)
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Correcto: Se borro el archivo " & archivo & " de la carpeta temporal " & ruta_origen)))
                    Catch ex As Exception

                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: No se borro el archivo " & archivo & " de la carpeta temporal " & ruta_origen)))
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
                    End Try
                Catch ex As Exception
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error: " + ex.Message.ToString())))
                End Try
            End If
        Next
    End Sub

    Private Sub btnReprocesarSICAR_Click(sender As Object, e As EventArgs) Handles btnReprocesarSICAR.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón reprocesar - btnReprocesar_Click")))
        Dim arrayTipoPago As New ArrayList()
        Dim tiposPago As String = ""
        Dim cont As Integer = 0
        Dim resultado As Int32
        Try
            If ddlEntidad.SelectedValue = ConfigurationManager.AppSettings("strIdCajas_Entidad") Then
                If ValidaCajas() Then
                    ' Dim item As ListItem
                    For Each item In chklTipoPago.Items
                        If item.Selected Then
                            tiposPago = tiposPago & item.Value + "|"
                        End If
                    Next

                    tiposPago = tiposPago.Substring(0, tiposPago.Length - 1)

                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método RegistrarReprocesoyTipoPago()")))
                    RegistrarReprocesoyTipoPago(Nothing, resultado, ddlEntidad.SelectedValue, tiposPago, "")
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método RegistrarReprocesoyTipoPago()")))
                    Call LimpiarCarga()
                    webBase = New WebBase
                    webBase.registrarAuditoria("gConstkeyTransReprocConcCargaArchivo", "Reproceso de SICAR ", "", "")
                    If resultado = 0 Then
                        MensajeRes("Se registro correctamente el reproceso.")
                    ElseIf resultado = -1 Then
                        MensajeRes("No se pudo registrar correctamente.")
                    End If
                End If
            End If
        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error: " + ex.Message.ToString())))
        End Try
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del botón reprocesar - btnReprocesar_Click")))
    End Sub
#End Region


#Region "Web Methods"
    <WebMethod(True)>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function WMValidaNombreArchivo(ByVal nombreArchivo As String, ByVal codigoEntidad As String) As String
        Dim respuesta As String = ""
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim cteTodos As String = "-1"
        Dim bNoExiste As Boolean = False, bErrado As Boolean = False, bConciliado As Boolean, bExtraido As Boolean

        Try

            Dim iResultado As Integer
            iResultado = nReproceso.ValidaArchivo(nombreArchivo.ToUpper, codigoEntidad, Convert.ToString(Comunes.TipoProceso.Reproceso))

            If iResultado <> -1 Then
                If Not iResultado > 0 Then
                    respuesta = "El nombre del archivo no tiene el formato correcto."
                End If

                If iResultado = -2 Then
                    respuesta = "El nombre del archivo no coincide con el formato de la entidad seleccionada."
                End If

                If iResultado = -3 Then
                    respuesta = "El nombre del archivo no se encuentra registrado o activo."
                End If

            End If

            If respuesta = String.Empty Then

                Dim listaArchivo As List(Of clbeReprocesoConciliacion) = nReproceso.ExisteArchivoCargadoOAC(Convert.ToUInt32(codigoEntidad), nombreArchivo.ToUpper(), Convert.ToInt32(cteTodos))

                If (listaArchivo.Count > 0) Then

                    Dim lista_NoExiste As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                                Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.NoExiste
                                                                                Select ite).ToList()

                    Dim lista_Errado As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                                Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.Errado
                                                                                Select ite).ToList()

                    Dim lista_Conciliado As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                                Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.Conciliado
                                                                                Select ite).ToList()

                    Dim lista_Extraido As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivo
                                                                          Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.Extraido
                                                                          Select ite).ToList()
                    If lista_NoExiste.Count > 0 Then
                        bNoExiste = True
                    End If

                    If lista_Errado.Count > 0 Then
                        bErrado = True
                    End If

                    If lista_Conciliado.Count > 0 Then
                        bConciliado = True
                    End If

                    If lista_Extraido.Count > 0 Then
                        bExtraido = True
                    End If

                    If bNoExiste = False AndAlso bErrado = False AndAlso bConciliado = False AndAlso bExtraido = False Then
                        respuesta = "El archivo a cargar ya fue subido, no es posible cargarlo."
                    End If

                End If

            End If

            Return respuesta

        Catch ex As Exception
            Return respuesta
        End Try
    End Function

    <WebMethod(True)>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function WMAsignarSesion(ByVal dato As String, ByVal checks As String) As String
        Dim respuesta As String = ""
        Try
            HttpContext.Current.Session("arregloRutas") = dato
            HttpContext.Current.Cache("checks") = checks
            respuesta = "exito"
            Return respuesta
        Catch ex As Exception
            Return respuesta
        End Try
    End Function

    <WebMethod(True)>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function WMObtenerSesion(ByVal accion As String) As String
        Dim respuesta As String = ""
        Try
            If accion = 1 Then
                respuesta = HttpContext.Current.Session("arregloRutas")
            ElseIf accion = 2 Then
                HttpContext.Current.Session("arregloRutas") = ""
                respuesta = ""
            End If

            Return respuesta
        Catch ex As Exception
            Return respuesta
        End Try
    End Function

#End Region

End Class