Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net

Partial Class wfrmActualizacionFechaVencimiento
    Inherits System.Web.UI.Page

    Private Const ListaEntidades As String = "ListaEntidades"
    Private Const ListaErrores As String = "ListaErrores"
    Private Const EstadoEjecutando As Integer = 1
    Private Const EstadoLibre As Integer = 0

    Private CodigoMovil As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.CodigoMovil_FrmActualizacionFechaVencimiento))
    Private CodigoFija As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.CodigoFija_FrmActualizacionFechaVencimiento))
    Private CodigoBatch As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.CodigoBatch_FrmActualizacionFechaVencimiento))
    Private Extensiones As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Extension_FrmActualizacionFechaVencimiento))

    Private webBase As WebBase = Nothing
    Private ListaRegistros As New List(Of clbeActualizacionFecha)

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmAfiliacionDesafiliacion))
    Dim Comunes As Object
    Dim ListaAuxError As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)

    Private ListaErrorExport As List(Of String)
    Private CadReporte As StringBuilder = Nothing

    'JVasquez
    Private CodigoBSCS As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.CodigoBSCS_FrmActualizacionFechaVencimiento))
    Private CodigoSGA As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.CodigoSGA_FrmActualizacionFechaVencimiento))
    Private CodigoCOBIL As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.CodigoCOBIL_FrmActualizacionFechaVencimiento)) 'MZA 02.06.2014
    Private CodigoCOBIL_SGA As Integer = Convert.ToInt32(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.CodigoCOBIL_SGA_FrmActualizacionFechaVencimiento)) 'MZA 02.06.2014
    Private NombreBSCS As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.NombreBSCS_FrmActualizacionFechaVencimiento))
    Private NombreSGA As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.NombreSGA_FrmActualizacionFechaVencimiento))
    Private NombreCOBIL As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.NombreCOBIL_FrmActualizacionFechaVencimiento)) 'MZA 02.06.2014
    Private NombreCOBIL_SGA As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.NombreCOBIL_SGA_FrmActualizacionFechaVencimiento)) 'MZA 02.06.2014

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            ltrmensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');window.close();</script>"
            Exit Sub
            Else
            If IsPostBack Then
                Return
            Else
                Dim arr_servicios_main(), arr_servicios_det() As String
                arr_servicios_main = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Facturador_FrmActualizacionFechaVencimiento).Split(",") 'JVasquez
                For i As Integer = 0 To arr_servicios_main.Length - 1
                    arr_servicios_det = arr_servicios_main(i).Split(";")
                    ddlservicio.Items.Insert(i, New ListItem(arr_servicios_det(1), arr_servicios_det(0)))
                Next

                arr_servicios_main = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.TipoaArchivo_FrmActualizacionFechaVencimiento).Split(",")
                For i As Integer = 0 To arr_servicios_main.Length - 1
                    arr_servicios_det = arr_servicios_main(i).Split(";")
                    ddltipoproceso.Items.Insert(i, New ListItem(arr_servicios_det(1), arr_servicios_det(0)))
                Next

            End If
       
            SetVisibleLabels(False)
        End If

    End Sub

    Function cargarArchivo(ByVal stmArchivo As Stream) As List(Of clbeActualizacionFecha)
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio conversion del archivo")))

        ListaRegistros = New List(Of clbeActualizacionFecha)
        Dim sr As New StreamReader(stmArchivo, Encoding.Default)

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Lectura")))

        Dim strLinea As String = ""
        Dim str_Origen_Doc As String = String.Empty

        'JVasquez
        If (ddlservicio.SelectedValue = CodigoBSCS) Then
            str_Origen_Doc = NombreBSCS
        ElseIf (ddlservicio.SelectedValue = CodigoSGA) Then
            str_Origen_Doc = NombreSGA
            'MZA 02.06.2014
        ElseIf (ddlservicio.SelectedValue = CodigoCOBIL) Then
            str_Origen_Doc = NombreCOBIL
        ElseIf (ddlservicio.SelectedValue = CodigoCOBIL_SGA) Then
            str_Origen_Doc = NombreCOBIL_SGA
        End If


        While (sr.Peek() >= 0)
            strLinea = sr.ReadLine()
            If (strLinea.Trim <> "") Then
                Dim arr As String()
                arr = strLinea.Split(",")
                Dim item As New clbeActualizacionFecha
                With item
                    .Documento = arr(0).ToCharArray
                    .FechaEmision = arr(1).ToCharArray
                    .CustomerId = arr(2)
                    .FechaAmpliacion = arr(3).ToCharArray
                    .Tipo_Doc = arr(4)
                    .Origen_Doc = str_Origen_Doc
                    .Login = HttpContext.Current.Session("Login")
                    .IPEquipo = CStr(HttpContext.Current.Request.UserHostAddress)
                    .IPServidor = CStr(HttpContext.Current.Request.ServerVariables("LOCAL_ADDR"))

                End With
                ListaRegistros.Add(item)

            End If
        End While

        sr.Close()
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Lectura")))

        Return ListaRegistros
    End Function

    Public Sub SetVisibleLabels(ByVal Band As Boolean)
        lblTotProcesadosBSCS.Visible = Band
        lblTotNoProcesadosBSCS.Visible = Band
        lblTotBSCS.Visible = Band
        lblTotProcesadosGVNUE.Visible = Band
        lblTotNoProcesadosGVNUE.Visible = Band
        lblTotProcesadosGVNUE.Visible = Band
        Label1.Visible = Band
        Label2.Visible = Band
        Label3.Visible = Band
        Label4.Visible = Band
        Label5.Visible = Band
        Label6.Visible = Band
        Label7.Visible = Band
        Label8.Visible = Band
        pReporte.Visible = Band
        pResumen.Visible = Band
        PagerGridErrores.Visible = Band


    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        If ddltipoproceso.SelectedValue = CodigoBatch Then
            Me.SubirFileFTP()
        Else
        Me.ObtenerDatos()
        End If

        webBase.SaveAudit("gConstkeyTransaccionActualizaFV", "Procesar actualización masiva de fechas de vencimiento") 'IDEA-141929 RU01
    End Sub

    Private Sub SubirFileFTP()

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio SubirFileFTP()")))
        If ValidarFile() = True Then

            Dim myFile As HttpPostedFile = fldArchivo.PostedFile
            Dim nfilelen As Integer = myFile.ContentLength
            Dim mydata(nfilelen - 1) As Byte
            Dim SaveLocation As String = AppDomain.CurrentDomain.BaseDirectory
            Dim directorio, extension, archivo, ruta_origen As String
            Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_DESTINO")

            Try
                extension = Right(UCase(fldArchivo.Value.ToString), 4)
                directorio = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_FrmActualizacionFechaVencimiento))
                archivo = ddlservicio.SelectedItem.Text.ToUpper & "_FECHAVCMTO_" & Format(Now, "yyyyMMddHHMMss") & extension
                myFile.InputStream.Read(mydata, 0, nfilelen)

                ruta_origen = SaveLocation & directorio & archivo
                rutaDestino = rutaDestino & archivo

                Dim newFile As New System.IO.FileStream(SaveLocation & directorio & archivo, System.IO.FileMode.Create)
                newFile.Write(mydata, 0, mydata.Length)
                newFile.Close()

                ControlProxyFTP.putFileFTP(ruta_origen, rutaDestino)

                System.IO.File.Delete(ruta_origen)

                Utils.mensaje(Me, "Se ha cargado correctamente el archivo, se estara informando por correo el termino del proceso.", 1)

            Catch ex As Exception
                Utils.mensaje(Me, "Error al subir el archivo Batch.", 1)
            Finally
                ocultar_resultados()
            End Try

        End If
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin SubirFileFTP()")))
    End Sub

    Private Function ValidarFile() As Boolean
        Dim rutaArchivo As String
        Dim extension As String
        Dim arr_extensiones() As String
        Dim flag As Integer = 0
        Dim respuesta As Boolean = True
        Dim tamañomaximo As Long
        tamañomaximo = Convert.ToInt64(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.MaxUploadSize_FrmActualizacionFechaVencimiento))

        If fldArchivo.Value.Trim = "" Then
            Utils.mensaje(Me, "Debe seleccionar archivo para procesar.", 1)
            respuesta = False
        Else
            arr_extensiones = Extensiones.Split(";")
            rutaArchivo = fldArchivo.Value.ToString
            extension = Right(UCase(rutaArchivo), 4)

            For i As Integer = 0 To arr_extensiones.Length - 1
                If extension = arr_extensiones(i) Then
                    flag = 1
                    Exit For
                End If
            Next

            If flag = 1 Then
                If fldArchivo.PostedFile.ContentLength = 0 Then
                    Utils.mensaje(Me, "El Archivo debe contener informacion.", 1)
                    respuesta = False
                Else
                    If (fldArchivo.PostedFile.ContentLength / 1024) > tamañomaximo Then
                        Utils.mensaje(Me, "El Archivo no puede superar los " & tamañomaximo & " Kb.", 1)
                        respuesta = False
                    End If
                End If
            Else
                Utils.mensaje(Me, "La extension del archivo es invalida.", 1)
                respuesta = False
            End If
        End If

        If respuesta = False Then
            ocultar_resultados()
            Return respuesta
        Else
            Return respuesta
        End If

    End Function

    Public Sub ObtenerDatos()

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ObtenerDatos()")))
        Dim ListaRegistros As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)
        Dim ListActualizarOne As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)
        Session("Se_ListActualizarOne") = ListActualizarOne


        Dim ListActualizarOneError As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)
        Session("Se_ListActualizarOneError") = ListActualizarOneError
        'btnSalir.Enabled = False

        Dim objSolicitudNegocio As clbcActualizacionFecha = New clbcActualizacionFecha

        hidMsg.Value = ""
        Dim rutaArchivo As String = ""
        Dim extension As String = ""
        Dim estado As Integer = 0
        Dim codigorespuesta As Integer = 0 : Dim idestado As Integer = 0
        Dim mensajerespuesta As String = ""

        rutaArchivo = fldArchivo.Value.ToString
        extension = Right(UCase(rutaArchivo), 4)
        If extension = ".TXT" Then
            If IsNothing(fldArchivo.PostedFile) Then
                Utils.mensaje(Me, "Debe seleccionar archivo para procesar.")
                ocultar_resultados()
                Exit Sub
            End If
            If fldArchivo.PostedFile.ContentLength = 0 Then
                Utils.mensaje(Me, "El Archivo debe contener informacion.")
                ocultar_resultados()
                Exit Sub
            End If

            Dim objActualizacionFecha As New clbcActualizacionFecha()

            Try
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Consulta estado del servicio-proceso")))
                idestado = ddlservicio.SelectedValue
                objActualizacionFecha.ConsultarEstadoRegistro(CStr(Session("CadenaAleatoria")), idestado, estado, codigorespuesta, mensajerespuesta)

                If estado = 0 Then 'libre
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Modifica estado del servicio-proceso EN EJECUION")))
                    objActualizacionFecha.ActualizaEstadoRegistro(CStr(Session("CadenaAleatoria")), idestado, EstadoEjecutando, codigorespuesta, mensajerespuesta)

                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio de mapeo del archivo")))
                    ListaRegistros = New List(Of clbeActualizacionFecha)
                    ListaRegistros = cargarArchivo(fldArchivo.PostedFile.InputStream)

                    hidNombreArchivo.Value = rutaArchivo

                    If ListaRegistros.Count = 0 Then
                        Utils.mensaje(Me, "El Archivo debe contener informacion.")
                        ocultar_resultados()
                        objActualizacionFecha.ActualizaEstadoRegistro(CStr(Session("CadenaAleatoria")), idestado, EstadoLibre, codigorespuesta, mensajerespuesta)
                    ElseIf ListaRegistros.Count > CInt(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.constCargaMaxima_FrmActualizacionFechaVencimiento)) Then
                        Utils.mensaje(Me, "La cantidad máxima a procesar es de: " & SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.constCargaMaxima_FrmActualizacionFechaVencimiento) & " y su archivo contiene: " & ListaRegistros.Count.ToString)
                        Session(ListaEntidades) = Nothing
                        'btnSalir.Enabled = False
                        ocultar_resultados()
                        objActualizacionFecha.ActualizaEstadoRegistro(CStr(Session("CadenaAleatoria")), idestado, EstadoLibre, codigorespuesta, mensajerespuesta)
                    Else
                        Session(ListaEntidades) = ListaRegistros
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - carga tabla de datos")))
                        'btnSalir.Enabled = True
                        'Proy-40018 - RF01

                        If ddlservicio.SelectedValue = CodigoBSCS Then
                            objActualizacionFecha.CargaFechasTablaBSCS(ListaRegistros, CStr(Session("CadenaAleatoria")), 10000, mensajerespuesta, codigorespuesta)
                        ElseIf ddlservicio.SelectedValue = CodigoSGA Then 'MZA 02.06.2014
                            objActualizacionFecha.CargaFechasTablaSGA(ListaRegistros, CStr(Session("CadenaAleatoria")), 10000, mensajerespuesta, codigorespuesta)
                        End If

                        'JCORTEZ 27/02/2013 Se actualiza en OAC los registros cargados
                        'objActualizacionFecha.ActualizarFechasOAC(ListaRegistros, CStr(Session("CadenaAleatoria")), 10000, mensajerespuesta, codigorespuesta)

                        Me.procesar(ListaRegistros)

                    End If
                ElseIf estado = 1 Then 'ejecutando
                    Utils.mensaje(Me, "En estos momentos existe un proceso en ejecucion, por favor intentar en unos minutos", 1)
                    ocultar_resultados()
                Else 'error
                    Utils.mensaje(Me, mensajerespuesta)
                    ocultar_resultados()
                End If


            Catch ex As Exception
                hidMsg.Value = "Error al grabar archivo. \t Mensaje : " + ex.Message + " trace : " + ex.StackTrace
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Ocurrió un error: " + ex.Message + "  :" + ex.StackTrace)))
                Utils.mensaje(Me, "El archivo tiene formato incorrecto.")
                ocultar_resultados()
                objActualizacionFecha.ActualizaEstadoRegistro(CStr(Session("CadenaAleatoria")), idestado, EstadoLibre, codigorespuesta, mensajerespuesta)
                'btnSalir.Enabled = False
                Session(ListaEntidades) = Nothing
                objActualizacionFecha = Nothing
                Exit Sub
            End Try
        Else
            ocultar_resultados()
            Utils.mensaje(Me, "Debe seleccionar archivo con extension .TXT")
        End If

    End Sub

    Private Sub ocultar_resultados()
        SetVisibleLabels(False)
        ltrdescripcionsga.Text = ""
        ltrdescripcionsga.Visible = False
    End Sub

    Public Sub procesar(ListaRegistros As List(Of clbeActualizacionFecha))

        Dim vTelefono, vMonto As String
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Procesar")))
        Dim objProceso As New clbcActualizacionFecha()
        Dim ListaActualizacionFecha As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)

        Dim ListaActualizacionFechaOAC As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)

        Dim ListaAuxiliar As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)
        Dim codigorespuesta As Integer = 0 : Dim mensajerespuesta As String = ""

        'jcortez 
        Dim objActualizacionFecha As New clbcActualizacionFecha()
        Dim ListaActualizacionFechaAux As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)
        Dim cantNoProcesadosSGAaux As Integer
        Dim cantNoProcesadosBSCSaux As Integer
        Dim cantNoProcesadosOACaux As Integer
        Dim FlagOAC As String = ConfigurationManager.AppSettings("OACFlag")

        Try
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - objProceso.ActualizaciorFechas()")))
            ListaAuxiliar = Session(ListaEntidades)

            cantNoProcesadosBSCSaux = 0
            cantNoProcesadosSGAaux = 0

            If ddlservicio.SelectedValue = CodigoMovil Then
                ListaActualizacionFecha = objProceso.ActualizarFechas(CStr(Session("CadenaAleatoria")))
                cantNoProcesadosBSCSaux = ListaActualizacionFecha.Count
            ElseIf ddlservicio.SelectedValue = CodigoFija Then
                ListaActualizacionFecha = objProceso.ActualizarFechasSGA(CStr(Session("CadenaAleatoria")))
                cantNoProcesadosSGAaux = ListaActualizacionFecha.Count
            End If

            'JCORTEZ solo si el flag para actualizar OAC esta activo
            If FlagOAC = "1" Then

                'JCORTEZ 27/02/2013 Se actualiza en OAC los registros cargados
                ListaActualizacionFechaAux = objActualizacionFecha.ActualizarFechasOAC(ListaRegistros, CStr(Session("CadenaAleatoria")), 10000, mensajerespuesta, codigorespuesta)

                cantNoProcesadosOACaux = 0

                'se agrega errores de insert 
                For i = 0 To ListaActualizacionFechaAux.Count - 1
                    ListaActualizacionFecha.Add(ListaActualizacionFechaAux.Item(i))
                    cantNoProcesadosOACaux = cantNoProcesadosOACaux + 1
                Next
          
            End If

            Session(ListaErrores) = ListaActualizacionFecha
            dgErrores.DataSource = ListaActualizacionFecha
            dgErrores.DataBind()
            ListaAuxError = ListaActualizacionFecha

        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - objProceso.ActualizarFechas()", "Error: ", ex)))
            objProceso.ActualizaEstadoRegistro(CStr(Session("CadenaAleatoria")), ddlservicio.SelectedValue, EstadoLibre, codigorespuesta, mensajerespuesta)
        End Try

        SetVisibleLabels(True)

        If ListaActualizacionFecha.Count = 0 Then
            dgErrores.Visible = False
            lblTitulo.Visible = False
            PagerGridErrores.Visible = False
            btnExportar.Visible = False
        Else
            dgErrores.Visible = True
            lblTitulo.Visible = True
            PagerGridErrores.Visible = True
            btnExportar.Visible = True
        End If

        vTelefono = String.Empty
        vMonto = String.Empty

        If ddlservicio.SelectedValue = CodigoMovil Then
            pReporte.Visible = True
            ltrdescripcionsga.Visible = False
            ltrdescripcionsga.Text = ""
            Dim cantProcesadosBSCS As Integer = 0
            Dim cantNoProcesadosBSCS As Integer = 0
            Dim cantTotalBSCS As Integer = 0

            Dim cantProcesadosGVNUE As Integer = 0
            Dim cantProcesadosOAC As Integer = 0
            Dim cantNoProcesadosGVNUE As Integer = 0
            Dim cantTotalGVNUE As Integer = 0
            Dim cantBSCSIX As Integer = 0
            Dim cantBSCS7 As Integer = 0
            Dim LstRecibosBSCSIX As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)
            Dim LstRecibosBSCS7 As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)
            LstRecibosBSCSIX = Session("LstRecibosBSCSIX")
            LstRecibosBSCS7 = Session("LstRecibosBSCS7")

            cantBSCSIX = LstRecibosBSCSIX.Count()
            cantBSCS7 = LstRecibosBSCS7.Count()

            Dim i As Integer = 0
            Dim x As Integer = LstRecibosBSCS7.Count

            For Each obj As clbeActualizacionFecha In ListaActualizacionFecha
                If obj.ExistBSCS = "No existe" Then
                    cantNoProcesadosBSCS = cantNoProcesadosBSCS + 1
                End If

                'JCORTEZ solo si el flag para actualizar OAC esta activo
                If FlagOAC = "0" Then
                    If obj.ExistGVNUE = "No existe" Then
                        cantNoProcesadosGVNUE = cantNoProcesadosGVNUE + 1
                    End If
                End If


                i = i + 1
            Next

            cantTotalGVNUE = x
            cantTotalBSCS = x
            cantProcesadosBSCS = cantTotalBSCS - cantNoProcesadosBSCS

            'JCORTEZ solo si el flag para actualizar OAC esta activo
            If FlagOAC = "1" Then
                cantProcesadosOAC = cantBSCSIX + cantBSCS7 - cantNoProcesadosOACaux
            Else
                cantProcesadosGVNUE = cantTotalGVNUE - cantNoProcesadosGVNUE
            End If

            'para los registros de BSCS
            lblTotProcesadosBSCS.Text = Convert.ToString(cantProcesadosBSCS)
            lblTotNoProcesadosBSCS.Text = Convert.ToString(cantNoProcesadosBSCS)
            lblTotBSCS.Text = Convert.ToString(cantTotalBSCS)

            lblActualizaodsIX.Text = 0
            lblNoActualizadosIX.Text = cantBSCSIX
            lblProcesadosIX.Text = cantBSCSIX

            'JCORTEZ solo si el flag para actualizar OAC esta activo
            If FlagOAC = "1" Then
                Label5.Text = "Resumen de OAC:"
                'para los registros de GEVENUE/ OAC
                lblTotProcesadosGVNUE.Text = Convert.ToString(cantProcesadosOAC)
                lblTotNoProcesadosGVNUE.Text = Convert.ToString(cantNoProcesadosOACaux)
                lblTotGVNUE.Text = cantBSCSIX + cantBSCS7
            Else
                Label5.Text = "Resumen de GEVENUE:"
                'para los registros de GEVENUE/ OAC
                lblTotProcesadosGVNUE.Text = Convert.ToString(cantProcesadosGVNUE)
                lblTotNoProcesadosGVNUE.Text = Convert.ToString(cantNoProcesadosGVNUE)
                lblTotGVNUE.Text = Convert.ToString(cantTotalGVNUE)
            End If

            webBase = New WebBase
            'JCORTEZ solo si el flag para actualizar OAC esta activo
            If FlagOAC = "1" Then
                webBase.registrarAuditoria("gConstkeyTransaccionActualizaFV", "Se ha procesado la actualización masiva de fechas de vencimiento de " + Convert.ToString(cantTotalBSCS) + " registros cargados del archivo. Cantidad de BSCS actualizados: " + Convert.ToString(cantProcesadosBSCS) + ". Cantidad de OAC actualizados: " + Convert.ToString(cantProcesadosOAC) + ".", vTelefono, vMonto)
            Else
                webBase.registrarAuditoria("gConstkeyTransaccionActualizaFV", "Se ha procesado la actualización masiva de fechas de vencimiento de " + Convert.ToString(cantTotalBSCS) + " registros cargados del archivo. Cantidad de BSCS actualizados: " + Convert.ToString(cantProcesadosBSCS) + ". Cantidad de Gevenue actualizados: " + Convert.ToString(cantProcesadosGVNUE) + ".", vTelefono, vMonto)
            End If


        ElseIf ddlservicio.SelectedValue = CodigoSGA Then

            Dim cantNoProcesadosSGA As Integer = 0

            Dim cantTotalSGA As Integer = ListaAuxiliar.Count
            'JCORTEZ 27/02/2013 Se toma en cuenta los no cargados solos de SGA 

            'Dim cantProcesadosSGA As Integer = cantTotalSGA - cantNoProcesadosSGA

            cantNoProcesadosSGAaux = cantNoProcesadosSGAaux + cantNoProcesadosSGA


            Dim cantProcesadosSGA As Integer = cantTotalSGA - cantNoProcesadosSGAaux
            Dim cantProcesadosOAC As Integer = cantTotalSGA - cantNoProcesadosOACaux
            Dim cadena As New StringBuilder
            pReporte.Visible = False
            ltrdescripcionsga.Visible = True

            cadena.Append("<table>" & vbCrLf)
            cadena.Append("<tr id='TotRegistros'><td class='TDLeft'>Resumen de SGA: </td></tr>" & vbCrLf)
            cadena.Append("<tr id='TotAfiliados'><td class='TDLeft'>Total de registros Actualizados: " & cantProcesadosSGA & "</td></tr>" & vbCrLf)
            cadena.Append("<tr id='TotDesafiliados'><td class='TDLeft'>Total de registros No Actualizados: " & cantNoProcesadosSGAaux & "</td></tr>" & vbCrLf)
            cadena.Append("<tr id='TotNoProcesados'><td class='TDLeft'>Total de registros Procesados: " & cantTotalSGA & "</td></tr>" & vbCrLf)
            cadena.Append("</table>" & vbCrLf)

            cadena.Append("<tr id='TotRegistros'><td class='TDLeft'></td></tr>" & vbCrLf)

            'JCORTEZ solo si el flag para actualizar OAC esta activo
            If FlagOAC = "1" Then
                cadena.Append("<table>" & vbCrLf)
                cadena.Append("<tr id='TotRegistros'><td class='TDLeft'>Resumen de OAC: </td></tr>" & vbCrLf)
                cadena.Append("<tr id='TotAfiliados'><td class='TDLeft'>Total de registros Actualizados: " & cantProcesadosOAC & "</td></tr>" & vbCrLf)
                cadena.Append("<tr id='TotDesafiliados'><td class='TDLeft'>Total de registros No Actualizados: " & cantNoProcesadosOACaux & "</td></tr>" & vbCrLf)
                cadena.Append("<tr id='TotNoProcesados'><td class='TDLeft'>Total de registros Procesados: " & cantTotalSGA & "</td></tr>" & vbCrLf)
                cadena.Append("</table>" & vbCrLf)
            End If

            ltrdescripcionsga.Text = cadena.ToString

            webBase = New WebBase
            webBase.registrarAuditoria("gConstkeyTransaccionActualizaFV", "Se ha procesado la actualización masiva de fechas de vencimiento de " + Convert.ToString(cantTotalSGA) + " registros cargados del archivo. Cantidad de SGA actualizados: " + Convert.ToString(cantProcesadosSGA) + ".", vTelefono, vMonto)

        Else
            Dim cantProcesadosOAC As Integer = ListaRegistros.Count - cantNoProcesadosOACaux
            lblTotProcesadosBSCS.Visible = False
            lblTotNoProcesadosBSCS.Visible = False
            lblTotBSCS.Visible = False
            ltrdescripcionsga.Visible = False
            ltrdescripcionsga.Text = ""
            Label5.Text = "Resumen de OAC:"
            lblTotProcesadosGVNUE.Text = Convert.ToString(cantProcesadosOAC)
            lblTotNoProcesadosGVNUE.Text = Convert.ToString(cantNoProcesadosOACaux)
            lblTotGVNUE.Text = Convert.ToString(ListaRegistros.Count)

        End If


        Utils.mensaje(Me, "Se ha procesado la actualización.")

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Procesar")))

        objProceso.ActualizaEstadoRegistro(CStr(Session("CadenaAleatoria")), ddlservicio.SelectedValue, EstadoLibre, codigorespuesta, mensajerespuesta)

    End Sub
   
    Protected Sub dgErrores_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgErrores.PageIndexChanging
        dgErrores.PageIndex = e.NewPageIndex
        Dim ListaRegistros As New List(Of clbeActualizacionFecha)
        ListaRegistros = TryCast(Session(ListaEntidades), List(Of clbeActualizacionFecha))
        dgErrores.DataSource = ListaRegistros
        dgErrores.DataBind()
    End Sub
   
    Private Sub CrearArchivo(ByVal ruta As String)
        If Not File.Exists(ruta) Then
            Dim newFile As New FileStream(ruta, System.IO.FileMode.Create)
            newFile.Close()
        End If
    End Sub

    Private Sub EscribirArchivo(ByVal ruta As String, ByVal cadena As String)
        Dim writer As StreamWriter
        writer = File.AppendText(ruta)
        writer.WriteLine(cadena)
        writer.Close()
    End Sub

    Private Sub ExportarPagina()
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarCadReporte())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "EstadoCuenta")
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(Utils.RetornarCadenaLog4Net("EstadoCuenta_Exportar", ex.Message.ToString))
        End Try
    End Sub

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click
        ExportarPagina()
    End Sub

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder
        Dim ListaErr As List(Of clbeActualizacionFecha) = New List(Of clbeActualizacionFecha)

        ListaErr = Session(ListaErrores)

        With lResult

            .Append("<TABLE border='1px'>")
            .Append("<TR>")
            .Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Documento</TD>")
            .Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fec. de Emision</TD>")
            .Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Customer ID</TD>")
            .Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fec. de Ampliacion</TD>")
            .Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Respuesta Operación</TD>" & vbCrLf)
            .Append("</TR>")

            For Each i As clbeActualizacionFecha In ListaErr

                .Append("<TR>" & vbCrLf)

                .Append("<TD align=center>" & i.Documento & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.FechaEmision & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.CustomerId & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.FechaAmpliacion & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.Estado_Desc & "</TD>")

                .Append("</TR>" & vbCrLf)

            Next

            .Append("</TABLE>")

        End With

        Return lResult.ToString

    End Function

    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.SourceData(Me.dgErrores, Session(ListaErrores))

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.Inicialize(Me.dgErrores, Session(ListaErrores))

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgErrores.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.DescriptionPager(Me.dgErrores, Session(ListaErrores))

    End Sub

End Class
