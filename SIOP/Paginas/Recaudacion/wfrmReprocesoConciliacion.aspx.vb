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
Imports Claro.SIOP.Common.Comunes
Imports System.Web.Services
Imports System.Web.Script.Services

Public Class wfrmCargaArchivo
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmCargaArchivo))
    Private webBase As WebBase = Nothing
    Private CadReporte As StringBuilder = Nothing
#End Region

#Region " LLENAR COMBOS "

    Private Sub Combo(_codParametro As Integer, _dataValueField As String, _dataTextField As String, ByVal _ddl As DropDownList)
        Try
            Dim objInput As New clbeParametro()
            objInput.COD_PARAMETRO_DET = _codParametro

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
        Dim listaSinCajas As List(Of clbeEntidadRec) = Nothing

        objInput.pEntidadRecID = Nothing
        objInput.pDescripEntRec = Nothing
        objInput.pEstado = 1

        Try
            lista = objLista.BusquedaEntidadRec(objInput)

            listaSinCajas = (From ite In lista
                             Where ite.pEntidadRecID <> ConfigurationManager.AppSettings("strIdCajas_Entidad")
                             Select ite).ToList()

        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Entidades Recaudadoras.")
        End Try

        Return listaSinCajas
    End Function

#End Region

#Region "--- METODOS GENERALES ---"

    Private Sub Inicializar()
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - -----------------------------------------------------------------------------------------------------------------------")))
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Cargando página CARGA DE ARCHIVOS ")))
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - -----------------------------------------------------------------------------------------------------------------------")))

        ComboEntidad(Me.ddlEntidad_TabCargaArchivo)
        ComboEntidad(Me.ddlEntidad_TabConsulta)

        Call Combo(ConfigurationManager.AppSettings("codParametro_EstadoArchivo"), "VALOR", "DES_PARAMETRO_DET", Me.ddlEstado_TabConsulta)         ' 135 = ESTADOS DE ARCHIVO
    End Sub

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

    Private Sub InicioItemDropDownList(ddl As DropDownList, isValidated As Boolean)
        If Not isValidated Then
            ddl.Items.Insert(0, "-- Todos --")
            ddl.Items(0).Value = "-1"
        Else
            ddl.Items.Insert(0, "-- Seleccione Opción --")
            ddl.Items(0).Value = ""
        End If
    End Sub

    Private Sub SubirFileFTP(ByVal SaveLocation As String, ByVal directorio As String, ByVal archivo As String, ByRef desError As String)

        Dim myFile As HttpPostedFile = fldArchivo.PostedFile
        Dim nfilelen As Integer = myFile.ContentLength
        Dim mydata(nfilelen - 1) As Byte
        Dim ruta_origen As String
        Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_DESTINO_OAC")
        Dim msjConfirmacion As Boolean = True
        Try
            myFile.InputStream.Read(mydata, 0, nfilelen)
            ruta_origen = SaveLocation & directorio & archivo
            rutaDestino = rutaDestino & archivo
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
                MensajeRes("Se ha cargado correctamente el archivo.")
            Else
                MensajeRes("Error en la carga de archivo.")
            End If
        Catch ex As Exception
            desError &= "Metodo SubirFileFTP() falló - " & ex.Message.ToString()
            Utils.mensaje(Me, "Error al subir el archivo Batch.", 1)
        End Try

    End Sub



    Public Function LLenarTablaArchivosCargados(strError As String) As Integer
        Dim objEntCargaArchivo As New clbeReprocesoConciliacion()
        Dim fileInfo As New FileInfo(fldArchivo.PostedFile.FileName)
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim iIdCargaArchivo As Integer
        Try
            objEntCargaArchivo.pLote = 0
            objEntCargaArchivo.pIdArchivo = nReproceso.ValidaArchivo(fileInfo.Name.ToUpper, Me.ddlEntidad_TabCargaArchivo.SelectedValue, Convert.ToString(Comunes.TipoProceso.ProcesoAutomatico))
            objEntCargaArchivo.pIdEntidad = Convert.ToInt32(Me.ddlEntidad_TabCargaArchivo.SelectedValue)
            objEntCargaArchivo.pNombreArchivo = fileInfo.Name.ToUpper.ToString()
            objEntCargaArchivo.pCodTipoProceso = Comunes.TipoProceso.ProcesoAutomatico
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

    Private Sub Consulta(_fechaIni As String, _fechaFin As String, _entidad As String, _estado As String)
        Try
            Dim nReproceso As New clbcReprocesoConciliacion()
            Dim lista As List(Of clbeReprocesoConciliacion) = nReproceso.ConsultarArchivosConciliacionOAC(_fechaIni, _fechaFin, _entidad, _estado)

            For Each item In lista
                If item.pLote = 0 Then
                    item.pstrLote = "-"
                Else
                    item.pstrLote = item.pLote.ToString()
                End If
            Next

            Me.gvArchivosConciliacion.DataSource = lista
            Me.gvArchivosConciliacion.DataBind()

            If (lista.Count > 0) Then
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Se encontró " & lista.Count & " registro(s) y se procedió a llenarlo en la grilla.")))
            Else
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Se encontró " & lista.Count & " registro.")))
            End If

        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: Al realizar la búsqueda.")))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
        End Try
    End Sub

    Private Sub ExportarPagina()
        Try
            Dim nReproceso As New clbcReprocesoConciliacion()
            Dim lista As List(Of clbeReprocesoConciliacion) = GetTodosDatosGrilla()

            If (lista.Count > 0) Then
                Dim nombreArch As String = "RptArchivosCargados_" & Format(Now, "yyyyMMdd")
                CadReporte = New StringBuilder
                CadReporte.Append(GenerarReporte(lista))
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Correcto: Se exportó información a un archivo excel.")))
                Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
            Else
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- No existe registros en la tabla para exportar.")))
                Mensaje(Me, "No existe registros en la tabla para exportar.")
            End If
        Catch ex As Exception
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + "Error al tratar de exportar el archivo: Mensaje: " + ex.Message))
        End Try
    End Sub

    Private Sub LimpiarCarga()
        Me.ddlEntidad_TabCargaArchivo.SelectedIndex = 0
        Me.fldArchivo.Dispose()
    End Sub

    Private Function GetTodosDatosGrilla() As List(Of clbeReprocesoConciliacion)
        Dim listado As New List(Of clbeReprocesoConciliacion)
        Dim nReproceso As New clbcReprocesoConciliacion()
        Try

            listado = nReproceso.ConsultarArchivosConciliacionOAC(hidFecIni.Value, hidFecFin.Value, hidEntidad.Value, hidEstado.Value)

            For Each item In listado
                If item.pLote = 0 Then
                    item.pstrLote = "-"
                Else
                    item.pstrLote = item.pLote.ToString()
                End If
            Next

        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Error: Al obtener los datos filtrados.")))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] --- Descripción del Error: " & ex.Message.ToString())))
        End Try
        Return listado
    End Function

#End Region

#Region "--- FUNCIONES ---"

    Private Sub Mostrar_Focus(ByVal txt As String)
        Dim StrScript As String
        StrScript = "<script>"
        StrScript &= "document.getElementById('" + txt + "').focus();"
        StrScript &= "</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "ClientScript", StrScript)
    End Sub

    Private Sub MensajeRes(ByVal mensaje As String)
        noAjax.lanzaScript(Me, "window.onload = function() {alert('" + mensaje + "');}")
    End Sub

    Private Function ValidarCargarArchivo() As Boolean
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim iResultado As Integer
        Dim cNombreArch As String

        If Me.ddlEntidad_TabCargaArchivo.SelectedIndex = 0 Then
            MensajeRes("Debe seleccionar una entidad.")
            Return False
        Else
            If fldArchivo.Value.Trim = "" Then
                MensajeRes("Debe seleccionar archivo para procesar.")
                Return False
            End If
        End If

        Dim arrayNombreArch As String() = fldArchivo.Value.Trim.Split(New Char() {"\"c})
        cNombreArch = arrayNombreArch(arrayNombreArch.Length - 1)

        iResultado = nReproceso.ValidaArchivo(cNombreArch.ToUpper, ddlEntidad_TabCargaArchivo.SelectedValue, Convert.ToString(Comunes.TipoProceso.ProcesoAutomatico))

        If Not iResultado > 0 Then
            MensajeRes("El nombre del archivo no tiene el formato correcto.")
            Return False
        End If

        If iResultado = -1 Then
            MensajeRes("El nombre del archivo debe tener la fecha actual.")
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

        Return True
    End Function

    Private Function ExisteArchivoCargado() As Boolean
        Dim exito As Boolean = True
        Dim nReproceso As New clbcReprocesoConciliacion()
        Dim fileInfo As New FileInfo(Me.fldArchivo.PostedFile.FileName)
        Dim cteTodos As String = "-1"
        Dim bErrado As Boolean = False, bNoExiste As Boolean = False

        Dim listaArchivos As List(Of clbeReprocesoConciliacion) = nReproceso.ExisteArchivoCargadoOAC(Me.ddlEntidad_TabCargaArchivo.SelectedValue, fileInfo.Name.ToUpper, cteTodos)

        If (listaArchivos.Count > 0) Then

            Dim lista_NoExiste As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivos
                                                                        Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.NoExiste
                                                                        Select ite).ToList()

            Dim lista_Errado As List(Of clbeReprocesoConciliacion) = (From ite In listaArchivos
                                                                        Where ite.pIdEstadoArchivo = Comunes.EstadoArchivo.Errado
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

            'If (bErrado Or bNoExiste) Then
            If Not (bNoExiste) Then
                MensajeRes("El archivo a cargar ya fue subido, no es posible cargarlo.")
                exito = False
            End If

        End If

        fileInfo = Nothing
        Return exito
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
                    MensajeRes("El Archivo debe contener información.")
                    respuesta = False
                End If
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                Dim archivoMaxLen As Int32 = Convert.ToInt32(ConfigurationManager.AppSettings("gConstkeymaxRequestLengthCargaArchivo"))
                Dim tamArch As Int32 = Convert.ToInt32(fldArchivo.PostedFile.ContentLength)

                If (Convert.ToDouble(tamArch / 1024) > archivoMaxLen) Then
                    MensajeRes("El Archivo no puede superar los " & archivoMaxLen.ToString() & " Kb.")
                    respuesta = False
                End If
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            End If
        End If

        Return respuesta
    End Function

    Private Function ValidarTabConsulta() As Boolean

        If (Me.txtFechaInicial_TabConsulta.Text = "" OrElse Me.txtFechaFinal_TabConsulta.Text = "") Then
            Mensaje(Me, "Debe ingresar información necesaria: Rango de fechas.")
            Return False
        Else

            If (Convert.ToDateTime(Me.txtFechaInicial_TabConsulta.Text) > Convert.ToDateTime(Me.txtFechaFinal_TabConsulta.Text)) Then
                Mensaje(Me, "La fecha inicial " & Me.txtFechaInicial_TabConsulta.Text & " debe ser menor o igual a la fecha final " & Me.txtFechaFinal_TabConsulta.Text)
                Return False
            End If

            If (Convert.ToDateTime(Me.txtFechaInicial_TabConsulta.Text) > Date.Now) Then
                Mensaje(Me, "La fecha inicial " & Me.txtFechaInicial_TabConsulta.Text & " debe ser menor o igual a la fecha actual " & Format(Date.Now, "dd/MM/yyyy"))
                Return False
            End If

            If (Convert.ToDateTime(Me.txtFechaFinal_TabConsulta.Text) > Date.Now) Then
                Mensaje(Me, "La fecha final " & Me.txtFechaFinal_TabConsulta.Text & " debe ser como máximo igual a la fecha actual " & Format(Date.Now, "dd/MM/yyyy"))
                Return False
            End If

            Return True
        End If
    End Function

    Private Function GenerarReporte(_lista As List(Of clbeReprocesoConciliacion)) As String

        Dim lResult As New StringBuilder

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='10' style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("Reporte de Archivos Cargados")
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("</TABLE>")

            .Append("<TABLE border='1px'>")
            .Append("<TR>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'  >ID Carga</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'  >Nro. Lote</TD>")
            .Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre Archivo</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Carga</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Observación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo de Proceso</TD>")
            .Append("</TR>")

            For Each Rpt As clbeReprocesoConciliacion In _lista
                lResult.Append("<tr>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pIdArchivoCarga.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pstrLote.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pNombreArchivo.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pDescripEntidad.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pFechaCargaArchivo.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pDescripEstadoArchivo.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pDetalleError.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.pDescripTipoProceso.ToString() & "</td>")
                lResult.Append("</tr>")
            Next
            .Append("</TABLE>")

        End With

        Return lResult.ToString
    End Function

#End Region

#Region "-- EVENTO LOAD --"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then Return

        SIOP.Utils.LimpiarSessionesLocales()

        If Not (Page.IsPostBack) Then

            Inicializar()

            Me.txtFechaInicial_TabConsulta.Text = Format(Date.Now, "dd/MM/yyyy")
            Me.txtFechaFinal_TabConsulta.Text = Format(Date.Now, "dd/MM/yyyy")
        End If

    End Sub
#End Region

#Region "--- EVENTOS - TAB_CARGA_ARCHIVO ---"

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
            noAjax.Ejecutar(sender)
    End Sub

    Private Sub ddlEntidad_TabConsulta_DataBound(sender As Object, e As System.EventArgs) Handles ddlEntidad_TabCargaArchivo.DataBound
        InicioItemDropDownList(sender, True)
    End Sub

    Private Sub btnCargarArchivo_TabCargaArchivo_Click(sender As Object, e As System.EventArgs) Handles btnCargarArchivo_TabCargaArchivo.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón Cargar Archivo - btnCargarArchivo_TabCargaArchivo_Click")))
        'Me.fldArchivo.Disabled = True
        Try
            If (ValidarCargarArchivo() = True AndAlso ExisteArchivoCargado() = True) Then

                ' CREA EL DIRECTORIO PARA EL ALMACENAMIENTO DEL ARCHIVO TXT EN EL SERVIDOR
                Dim _saveLocationAplication As String = AppDomain.CurrentDomain.BaseDirectory
                Dim _directorioTEMP As String = ConfigurationManager.AppSettings("DirectorioTEMP_ReprocesoConciliacion")

                If Not (Directory.Exists(_saveLocationAplication + _directorioTEMP)) Then
                    Directory.CreateDirectory(_saveLocationAplication + _directorioTEMP)
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Correcto: Se creó la carpeta " & _directorioTEMP & " en la ruta " & _saveLocationAplication)))
                Else
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Correcto: Si existe la carpeta " & _directorioTEMP & " en la ruta " & _saveLocationAplication)))
                End If

                If ValidarFile() Then

                    fldArchivo.Style.Add("disabled", "true")

                    Dim fileInfo As New FileInfo(fldArchivo.PostedFile.FileName)
                    Dim desError As String = String.Empty
                    '*******************************************************************************************
                    ' CREA EL ARCHIVO TXT EN LA CARPETA TEMPORAL DEL SERVIDOR Y LUEGO LO ENVIA AL FTP
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método SubirFileFTP()")))
                    SubirFileFTP(_saveLocationAplication, _directorioTEMP, fileInfo.Name.ToUpper.ToString(), desError)
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método SubirFileFTP()")))
                    '*******************************************************************************************        

                    '*******************************************************************************************
                    'GRABAR INFORMACION EN LA TABLA SIOPT_ARCHIVOS_CARGA
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método LLenarTablaArchivosCargados()")))
                    LLenarTablaArchivosCargados(desError)
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método LLenarTablaArchivosCargados()")))
                    '*******************************************************************************************

                    Call LimpiarCarga()
                    webBase = New WebBase
                    webBase.registrarAuditoria("gConstkeyTransReprocConcCargaArchivo", "Carga de archivo: " & fldArchivo.PostedFile.FileName.ToString(), "", "")
                End If
            End If

            Me.btnCargarArchivo_TabCargaArchivo.Enabled = True
        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error: " + ex.Message.ToString())))
        End Try

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del botón Cargar Archivo - btnCargarArchivo_TabCargaArchivo_Click")))
    End Sub

#End Region

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvArchivosConciliacion.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvArchivosConciliacion.PageCount) Then
                Me.gvArchivosConciliacion.PageIndex = iNumPag - 1
            Else
                Me.gvArchivosConciliacion.PageIndex = iNumPag - 0
            End If

            Call Consulta(Me.txtFechaInicial_TabConsulta.Text.Trim(), Me.txtFechaFinal_TabConsulta.Text.Trim(), Me.ddlEntidad_TabConsulta.SelectedValue.ToString().Trim(), Me.ddlEstado_TabConsulta.SelectedValue.ToString().Trim())
        End If
    End Sub

    Private Sub gvArchivosConciliacion_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvArchivosConciliacion.PageIndexChanging
        Try
            Me.gvArchivosConciliacion.PageIndex = e.NewPageIndex
            Consulta(Me.txtFechaInicial_TabConsulta.Text.Trim(), Me.txtFechaFinal_TabConsulta.Text.Trim(), Me.ddlEntidad_TabConsulta.SelectedValue.ToString().Trim(), Me.ddlEstado_TabConsulta.SelectedValue.ToString().Trim())
        Catch ex As Exception
        End Try
    End Sub

    Private Sub gvArchivosConciliacion_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvArchivosConciliacion.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvArchivosConciliacion.DataSource Is Nothing) Then
            ' LLENA EL NUMERO TOTAL DE PAGINAS QUE TIENE EL GRIDVIEW
            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvArchivosConciliacion.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvArchivosConciliacion.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvArchivosConciliacion.PageIndex + 1
        End If
    End Sub

    Private Sub btnBuscar_TabConsulta_Click(sender As Object, e As System.EventArgs) Handles btnBuscar_TabConsulta.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón Buscar - btnBuscar_TabConsulta_Click")))

        If (ValidarTabConsulta() = True) Then
            '*******************************************************************************************
            hidFecIni.Value = txtFechaInicial_TabConsulta.Text.Trim()
            hidFecFin.Value = txtFechaFinal_TabConsulta.Text.Trim()
            hidEntidad.Value = ddlEntidad_TabConsulta.SelectedValue.ToString().Trim()
            hidEstado.Value = ddlEstado_TabConsulta.SelectedValue.ToString().Trim()

            ' REALIZA LA BUSQUEDA DE LOS ARCHIVOS CARGADOS
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Inicio del método Consulta()")))
            Consulta(Me.txtFechaInicial_TabConsulta.Text.Trim(), Me.txtFechaFinal_TabConsulta.Text.Trim(), Me.ddlEntidad_TabConsulta.SelectedValue.ToString().Trim(), Me.ddlEstado_TabConsulta.SelectedValue.ToString().Trim())
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Fin del método Consulta()")))


            If (Me.gvArchivosConciliacion.Rows.Count > 0) Then
                Me.btnExportarDetalle.Enabled = True
            Else
                Dim msjEmpty As Label = TryCast(gvArchivosConciliacion.Controls(0).Controls(0).FindControl("lblMensajeEmpty"), Label)
                msjEmpty.Text = "No existe información a Mostrar"
                Me.btnExportarDetalle.Enabled = False
            End If

            webBase = New WebBase
            webBase.registrarAuditoria("gConstkeyTransReprocConcCargaArchivo", "Consulta de archivos cargados.", "", "")

            Session("index") = Nothing
            Session("index_bkp") = Nothing
        End If

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del botón Buscar - btnBuscar_TabConsulta_Click")))

    End Sub

    Private Sub btnNuevaBusqueda_Click(sender As Object, e As System.EventArgs) Handles btnNuevaBusqueda.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón Nueva Búsqueda - btnNuevaBusqueda_Click")))
        Me.ddlEntidad_TabConsulta.SelectedIndex = 0
        Me.ddlEstado_TabConsulta.SelectedIndex = 0
        hidFecIni.Value = ""
        hidFecFin.Value = ""
        hidEntidad.Value = ""
        hidEstado.Value = ""
        Me.txtFechaInicial_TabConsulta.Text = Format(Date.Now, "dd/MM/yyyy")
        Me.txtFechaFinal_TabConsulta.Text = Format(Date.Now, "dd/MM/yyyy")

        Me.gvArchivosConciliacion.DataSource = Nothing
        Me.gvArchivosConciliacion.DataBind()

        Dim msjEmpty As Label = TryCast(gvArchivosConciliacion.Controls(0).Controls(0).FindControl("lblMensajeEmpty"), Label)
        msjEmpty.Text = ""

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Correcto: Se limpió los controles del TAB CONSULTA.")))
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del botón Nueva Búsqueda - btnNuevaBusqueda_Click")))
    End Sub

    Private Sub ddlEntidad_TabConsulta_DataBound1(sender As Object, e As System.EventArgs) Handles ddlEntidad_TabConsulta.DataBound, ddlEstado_TabConsulta.DataBound
        InicioItemDropDownList(sender, False)
    End Sub

    Private Sub btnExportarDetalle_Click(sender As Object, e As System.EventArgs) Handles btnExportarDetalle.Click
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del botón Exportar Excel - btnExportarExcel_Click")))
        If (Me.gvArchivosConciliacion.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Call Me.ExportarPagina()
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del botón Exportar Excel - btnExportarExcel_Click")))
    End Sub

#End Region

#Region "Web Methods"
    <WebMethod(True)>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function WMValidaNombreArchivo(ByVal nombreArchivo As String, ByVal codigoEntidad As String) As String
        Dim respuesta As String = ""
        Try

            Dim nReproceso As New clbcReprocesoConciliacion()
            Dim iResultado As Integer

            iResultado = nReproceso.ValidaArchivo(nombreArchivo.ToUpper, codigoEntidad, Convert.ToString(Comunes.TipoProceso.ProcesoAutomatico))

            If Not iResultado > 0 Then
                respuesta = "El nombre del archivo no tiene el formato correcto."
            End If

            If iResultado = -1 Then
                respuesta = "El nombre del archivo debe tener la fecha actual."
            End If

            If iResultado = -2 Then
                respuesta = "El nombre del archivo no coincide con el formato de la entidad seleccionada."
            End If

            If iResultado = -3 Then
                respuesta = "El nombre del archivo no se encuentra registrado o activo."
            End If

            Return respuesta
        Catch ex As Exception
            Return respuesta
        End Try
    End Function
#End Region


End Class