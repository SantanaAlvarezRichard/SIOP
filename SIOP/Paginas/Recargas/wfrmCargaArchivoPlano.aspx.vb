Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmCargaArchivoPlano
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Dim cont As Integer = 0
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmImportaPagoPPV))
    Private Ls_EntidadRec As List(Of clbeCliente) = Nothing

    Dim identidad As Integer
    Dim L_identidad As New List(Of String)
    Dim c1 As Integer = 0
    'nhuaringa RV CAmbio
    Dim ContArchivo As Integer = 0



    Public Property P_ListadoDesEntidad() As Object
        Get

            Return ViewState("P_ListadoNombre")
        End Get
        Set(ByVal value As Object)
            ViewState.Add("P_ListadoNombre", value)
        End Set
    End Property

#End Region

#Region "--- Eventos ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            inicializar()
        End If

    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender

        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)

    End Sub

    Protected Sub rptfile_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptfile.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.Item, ListItemType.AlternatingItem
                Dim X As clbeCliente = e.Item.DataItem
                Dim LBL As Label = e.Item.FindControl("LBLRPT")
                Dim hdn As HiddenField = e.Item.FindControl("rptidentidad")

                'Dim rpt2 As Repeater = e.Item.FindControl("rpt2")

                'Dim LBLNOM As Label = rpt2.FindControl("LBLNOM")

                hdn.Value = X.codigo 'id_Entidad
                LBL.Text = X.descripcion
                Dim x1 As New List(Of Integer)
                For index = 1 To CInt(X.flag)

                    x1.Add(index)
                    'L_identidad.Item(c1) = identidad
                    cont = cont + 1
                Next
                c1 = c1 + 1

                P_ListadoDesEntidad = X.descripcion

                Dim rpt2 As Repeater = e.Item.FindControl("rpt2")

                'rpt2.FindControl("LBLNOM")
                'fc_ObtenerRutaFTP(LBL.Text).Item(0).CNCAV_NOMBRE()

                rpt2.DataSource = x1
                rpt2.DataBind()
                'nhuaringa RV CAmbio
                ContArchivo = 0
        End Select
    End Sub

    Protected Sub evento_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnProcesar.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnProcesar Then
            procesar()
        End If
    End Sub

#End Region

#Region "--- Metodos ---"

    Protected Sub rpt2_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptfile.ItemDataBound
        Select Case e.Item.ItemType
            Case ListItemType.Item, ListItemType.AlternatingItem
                Dim rpt As Repeater = sender
                Dim lblnom As Label = e.Item.FindControl("LBLNOM")
                Dim hdnidarch As HiddenField = e.Item.FindControl("rptidarchivo")

                If lblnom IsNot Nothing Then

                    hdnidarch.Value = fc_ObtenerRutaFTP(P_ListadoDesEntidad).Item(ContArchivo).CNCAI_IDARCHIVO
                    lblnom.Text = fc_ObtenerRutaFTP(P_ListadoDesEntidad).Item(ContArchivo).CNCAV_NOMBRE()
                    'nhuaringa RV CAmbio
                    ContArchivo = ContArchivo + 1
                End If
        End Select

    End Sub

    Sub inicializar()
        'PGF=> 05/03/2013 - La fecha de carga debe ser el dia actual por defecto
        pcalFecDesde.SetDateValue(DateTime.Today)

        Ls_EntidadRec = fc_ListarEntidadRec()
        cargarRepeater()
    End Sub

    Sub cargarRepeater()
        rptfile.DataSource = Ls_EntidadRec
        rptfile.DataBind()
    End Sub

    Public Sub LLenarTablaArchivosCargados(ByVal idArchivo As String, ByVal nomarchivo As String, ByVal idservicio As String, ByVal identidad As Integer, ByVal fecCarga As String)
        'GRABANDO EN LA BD => SIOPT_INFO_ARCHIVOCARGA (tabla) 
        Dim objEntReproceso As New clbeReprocesoConciliacion()

        Try
            objEntReproceso.pIdArchivo = idArchivo
            objEntReproceso.pNombreArchivo = nomarchivo
            objEntReproceso.pIdServicio = idservicio
            objEntReproceso.pIdEntidad = identidad
            objEntReproceso.pFechaCargaArchivo = fecCarga
            objEntReproceso.pIdEstadoArchivo = 1 ' 1 = PENDIENTE
            objEntReproceso.pDetalleError = ""
            'objEntReproceso.pIdOrigenArchivo = 2 ' 2 = POR REPROCESO DE RECONCILIACION
            objEntReproceso.pIdOrigenArchivo = 4 ' 4 = Por Recargas Virtuales
            objEntReproceso.pUsuarioCreacion = HttpContext.Current.Session("Login")

            Dim objNegReproceso As New clbcReprocesoConciliacion()
            objNegReproceso.INSERT_ARCHIVOCARGA_RV(objEntReproceso)

            log.Info("---- Correcto: Se grabó información en la Tabla SIOPT_REPROC_ARCHIVOCARGA")
        Catch ex As Exception
            log.Info("---- ERROR: Al grabar información en la Tabla SIOPT_REPROC_ARCHIVOCARGA", ex)
        End Try
    End Sub

    Sub procesar()

        'Dim arrBanco(cont) As String
        'Dim arrNOBanco(cont) As String
        Dim BancoSubioFIle As String = ""
        Dim BancoErrorFile As String = ""
        Dim BancoNosubio As String = ""

        Dim verifica As Boolean = False

        If ValidarFormulario() = True Then
            For Each item As RepeaterItem In rptfile.Items
                Dim lbl As Label = item.FindControl("LBLRPT")
                Dim hdn As HiddenField = item.FindControl("rptidentidad")
                Dim rpt As Repeater = item.FindControl("rpt2")
                Dim idarchivo As String
                Dim nombanco As String = lbl.Text

                Dim c As Integer
                Dim i As Integer = 0
                For Each item1 As RepeaterItem In rpt.Items
                    i += 1
                    Dim file As HtmlInputFile = item1.FindControl("file")
                    Dim hdnidarch As HiddenField = item1.FindControl("rptidarchivo")

                    If ValidarFile(file, nombanco, i) = True Then

                        idarchivo = hdnidarch.Value

                        Dim savelocation As String = AppDomain.CurrentDomain.BaseDirectory
                        Dim directorio As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_wfrmCargaArchivoPlano))
                        Dim extension As String = Right(UCase(file.Value.ToString), 4)
                        Dim archivo As String = System.IO.Path.GetFileNameWithoutExtension(file.PostedFile.FileName).ToString.ToLower & extension

                        LLenarTablaArchivosCargados(idarchivo, archivo, "4", hdn.Value, txtFecDesde.Text.Trim)

                        If SubirFileFTP_GF(file, savelocation, directorio, archivo) = True Then
                            verifica = True
                        Else
                            verifica = False
                        End If
                        SIOP.Utils.WebRegistrarAuditoria("gConstkeysubirFileFTP", String.Concat("SubirFileaFTP de la fecha de pago : ", txtFecDesde.Text))
                    Else
                        BancoNosubio = BancoNosubio + nombanco + " | "
                    End If
                    c = +1
                Next
            Next
            If verifica = True Then
                noAjax.alert(Me, "Se Cargaron Correctamente todos los archivos de las entidades")
            Else
                noAjax.alert(Me, "No se realizo la carga de todos los archivo")
            End If

        End If
    End Sub

    Function SubirFileFTP_GF(ByVal f As HtmlInputFile, ByVal SaveLocation As String, ByVal directorio As String, ByVal archivo As String) As Boolean
        log.Info("inicia SubirFileFTP")
        SubirFileFTP_GF = False
        If ValidarFile_GF(f) = True Then
            Dim myFile As HttpPostedFile = f.PostedFile
            Dim nfilelen As Integer = myFile.ContentLength
            Dim mydata(nfilelen - 1) As Byte
            Dim ruta_origen As String
            Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_DESTINO_RECVIRT")

            Try
                myFile.InputStream.Read(mydata, 0, nfilelen)
                ruta_origen = SaveLocation & directorio & archivo
                rutaDestino = rutaDestino & archivo

                Dim newFile As New System.IO.FileStream(SaveLocation & directorio & archivo, System.IO.FileMode.Create)
                newFile.Write(mydata, 0, mydata.Length)
                newFile.Close()
                log.Info("ruta_origen : " + ruta_origen + " | rutaDestino : " + rutaDestino + " .")
                ControlProxyFTP.putFileFTP(ruta_origen, rutaDestino, ConstantesFS.K_COD_APP_FTP_CONC)
                log.Info("Paso putFileFTP")
                System.IO.File.Delete(ruta_origen)
                SubirFileFTP_GF = True
            Catch ex As Exception
                SubirFileFTP_GF = False
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error :: " + ex.Message)))
            End Try
        End If
    End Function

    Private Function ValidarFile_GF(ByVal f As HtmlInputFile) As Boolean
        Dim rutaArchivo As String
        Dim extension As String
        Dim flag As Integer = 0
        Dim respuesta As Boolean = True

        If f.Value.Trim = "" Then
            noAjax.alert(Me, "Debe seleccionar archivo para procesar.")
            respuesta = False
        Else

            rutaArchivo = f.Value.ToString
            extension = Right(UCase(rutaArchivo), 3)

            If Not (extension.ToLower() = "txt") Then
                noAjax.alert(Me, "La extension del archivo es invalida.")
                respuesta = False

            Else

                If f.PostedFile.ContentLength = 0 Then
                    noAjax.alert(Me, "El Archivo debe contener informacion.")
                    respuesta = False
                End If
            End If
        End If

        If respuesta = False Then
            Return respuesta
        Else
            Return respuesta
        End If

    End Function






#End Region

#Region "--- Funciones ---"

    Function SubirFileFTP(ByVal f As HtmlInputFile, ByVal bank As String, ByVal i As Integer) As Boolean
        SubirFileFTP = False
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio SubirFileFTP()")))
        Dim myFile As HttpPostedFile = f.PostedFile
        Dim nfilelen As Integer = myFile.ContentLength
        Dim mydata(nfilelen - 1) As Byte
        Dim SaveLocation As String = AppDomain.CurrentDomain.BaseDirectory
        Dim directorio, extension, archivo, ruta_origen As String
        'Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_DESTINO")

        Dim ls_rutaFTP As List(Of clbeCliente) = fc_ObtenerRutaFTP(bank)
        If ls_rutaFTP.Item(0).CNCAV_RUTA = String.Empty Then
            noAjax.alert(Me, "No se recupero la rutaDestino del FTP para el banco " + bank)
            Exit Function
        End If
        Dim rutaDestino As String = ls_rutaFTP.Item(0).CNCAV_RUTA


        Try
            extension = Right(UCase(f.Value.ToString), 4)
            directorio = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_wfrmCargaArchivoPlano))
            archivo = System.IO.Path.GetFileNameWithoutExtension(f.PostedFile.FileName).ToString.ToLower & extension
            myFile.InputStream.Read(mydata, 0, nfilelen)

            ruta_origen = SaveLocation & directorio & archivo
            rutaDestino = rutaDestino & archivo



            Dim newFile As New System.IO.FileStream(SaveLocation & directorio & archivo, System.IO.FileMode.Create)
            newFile.Write(mydata, 0, mydata.Length)
            newFile.Close()

            'nhuaringa recarga virtual
            'activar para subir en DEsarrollo

            ControlProxyFTP.putFileFTP(ruta_origen, rutaDestino, ConstantesFS.K_COD_APP_FTP_CONC)
            System.IO.File.Delete(ruta_origen)

            SubirFileFTP = True

        Catch ex As Exception
            SubirFileFTP = False
        Finally

        End Try

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin SubirFileFTP()")))

    End Function

    Private Function ValidarFormulario() As Boolean
        ValidarFormulario = True

        If txtFecDesde.Text = "" Then
            noAjax.alert(Me, "Debe ingresar una fecha para procesar")
            ValidarFormulario = False
            Exit Function

        End If

        Return ValidarFormulario


    End Function

    Private Function ValidarFile(ByVal f As HtmlInputFile, ByVal bank As String, ByVal i As Integer) As Boolean
        ValidarFile = True

        If f.PostedFile.FileName = "" Then
            ValidarFile = False
        Else
            If f.PostedFile.ContentType <> "text/plain" Then
                noAjax.alert(Me, "No es un archivo plano.")
                ValidarFile = False
                Exit Function
            End If

            If f.PostedFile.ContentLength = 0 Then
                noAjax.alert(Me, "El Archivo del banco " + bank + "debe contener informacion.")
                ValidarFile = False
                Exit Function
            End If



        End If

    End Function

    Private Function CopiarFileABD(ByVal banco As String, ByVal nomfile As HtmlInputFile) As Boolean
        CopiarFileABD = True

        Return CopiarFileABD
    End Function

    Private Function fc_ListarEntidadRec() As List(Of clbeCliente)

        fc_ListarEntidadRec = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("CargarArchivoPlano_EntidadRecaudadora")

        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_ListarEntidadRec = Negocio.Operador.consultarEntidadRec(Entidad.Clientes)


        If fc_ListarEntidadRec.Item(0).descripcion = "[Seleccione]" Then
            fc_ListarEntidadRec.RemoveAt(0)
        End If
        Return fc_ListarEntidadRec

    End Function

    Private Function fc_ObtenerRutaFTP(ByVal DesEntidad As String) As List(Of clbeCliente)

        fc_ObtenerRutaFTP = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("CargarArchivoPlano_ObtenerRutaFTP")
        Entidad.Clientes.Banco = DesEntidad
        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_ObtenerRutaFTP = Negocio.Operador.SelRutaFTPxEntidad(Entidad.Clientes)

        If fc_ObtenerRutaFTP.Count = 0 Then
            Return Nothing
        Else
            Return fc_ObtenerRutaFTP
        End If


    End Function

#End Region
  
End Class