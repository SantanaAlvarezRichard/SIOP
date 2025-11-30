Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net

Partial Class wfrmActualizacionPerfilLocucion
    Inherits System.Web.UI.Page


    Private StrCadenaLog4Net As String = String.Empty
    Private StrCadParametros As String = String.Empty
    Private sReadLector As System.IO.StreamReader = Nothing
    Private Ls_Linea As List(Of String) = Nothing
    Private sLine As String = String.Empty
    Private Ls_Numero As List(Of String) = Nothing
    Private StrMensaje As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmActualizacionPerfilLocucion))
    Private Ls_TipoArchivo As List(Of clbeCliente) = Nothing
    Private RowCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
    Private MsgScript As String = String.Empty
    Private Ls_Segmento As List(Of clbeCliente) = Nothing
    Private Ls_RutaFTP As List(Of clbeCliente) = Nothing
    Private SeEjecuto As Boolean = False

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

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            Inicializar()
        End If

    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender

        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)

    End Sub


    Sub Inicializar()

        log.Info("ActualizacionPerfilLocucion |Inicializacion")
        p_PreCarga = Nothing
        Ls_TipoArchivo = New List(Of clbeCliente)
        Try
            Ls_TipoArchivo = fc_ListarTipoArchivos()
            If Not (Ls_TipoArchivo Is Nothing) Then
                CargarDropDownList(ddlservicio, Ls_TipoArchivo)
            End If
            fldArchivo.Controls.Clear()
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ActualizacionPerfilLocucion_Inicializar", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Private Function fc_ListarTipoArchivos() As List(Of clbeCliente)

        fc_ListarTipoArchivos = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        'Entidad.Clientes.TipoAccionId = CodTipArch
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("Facturacion_PerfilLocucion")
        'Entidad.Clientes.flag = "T"
        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_ListarTipoArchivos = Negocio.Operador.consultarTipoArchivo(Entidad.Clientes)

        Return fc_ListarTipoArchivos

    End Function

    Private Sub CargarDropDownList(ByRef _DropDownList As System.Web.UI.WebControls.DropDownList, ByVal _Datos As Object)

        _DropDownList.DataSource = _Datos
        _DropDownList.DataBind()

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        'If ddltipoproceso.SelectedValue = CodigoBatch Then
        '    Me.SubirFileFTP()
        'Else
        '    Me.ObtenerDatos()
        'End If

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnBuscar Then
            If ddlservicio.SelectedValue <> "0" Then
                If fc_CargarArchivoPlano(ddlservicio.SelectedValue) = True Then
                    CopiarRegistros(ddlservicio.SelectedValue.ToString)
                End If
            Else
                noAjax.alert(Me, "Debe elegir un tipo de archivo")
            End If
        End If
    End Sub

    Private Function fc_CargarArchivoPlano(ByVal tipoArchivo As String) As Boolean

        Dim lResult As Boolean = False
        Dim tamañomaximo As Long
        tamañomaximo = Convert.ToInt64(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.MaxUploadSize_FrmCargaPerfilLocucion))

        WebBase.SaveAudit("TrxActPerfilLocucion", "Cargar archivo plano") 'IDEA-141929 RU01

        Try
            p_PreCarga = Nothing
            If fldArchivo.PostedFile.ContentType <> "text/plain" Then
                noAjax.alert(Me, "Se debe seleccionar un archivo de carga plano.")

                If ddlservicio.SelectedValue = "1" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransActLocucionCargaArchivo", "El archivo de activacion de locucion no es un archivo plano")


                ElseIf ddlservicio.SelectedValue = "2" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransDesLocucionCargaArchivo", "El archivo de desactivacion de locucion no es un archivo plano")

                End If

                Return lResult
            End If
            Dim nombrefile As String = System.IO.Path.GetFileNameWithoutExtension(fldArchivo.PostedFile.FileName).ToString.ToLower
            'If validarFormato(nombrefile, tipoArchivo) = False Then
            '    Return lResult
            'End If
            If fldArchivo.PostedFile.ContentLength < 1 Then
                noAjax.alert(Me, "El archivo esta vacio no contiene registros.")

                If ddlservicio.SelectedValue = "1" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransActLocucionCargaArchivo", "El archivo de activacion de locucion no contiene registros")

                ElseIf ddlservicio.SelectedValue = "2" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransDesLocucionCargaArchivo", "El archivo de desactivacion de locucion no contiene registros")

                End If

                Return lResult
            End If
            'aotane 14.05.2013
            If (fldArchivo.PostedFile.ContentLength) / 1024 > tamañomaximo Then
                Utils.mensaje(Me, "El Archivo no puede superar los " & tamañomaximo & " Kb.", 1)

                If ddlservicio.SelectedValue = "1" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransActLocucionCargaArchivo", "El archivo de activacion de locucion no se cargo por superar los " & tamañomaximo & " Kb.")

                ElseIf ddlservicio.SelectedValue = "2" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransDesLocucionCargaArchivo", "El archivo de desactivacion de locucion no se cargo por superar los " & tamañomaximo & " Kb.")

                End If

                Return lResult
            End If
            lResult = True
        Catch ex As Exception
            lResult = False
        End Try
        Return lResult

    End Function

    Sub CopiarRegistros(ByVal TipoArchivo As String)

        Dim sufijoarchivo As String

        If ddlservicio.SelectedValue = "1" Then
            sufijoarchivo = "ACT_"
        ElseIf ddlservicio.SelectedValue = "2" Then
            sufijoarchivo = "DES_"
        End If

        Dim nombrefile As String = System.IO.Path.GetFileNameWithoutExtension(fldArchivo.PostedFile.FileName).ToString.ToLower
        Dim extensionFile As String = System.IO.Path.GetExtension(fldArchivo.PostedFile.FileName).ToString.ToLower
        Dim usuario As String = Session("LOGIN")

        Dim file As HtmlInputFile = fldArchivo
        Dim savelocation As String = AppDomain.CurrentDomain.BaseDirectory
        Dim directorio As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_wfrmCargaPerfilLocucion))
        'Dim extension As String = Right(UCase(file.Value.ToString), 4)
        Dim archivo As String = sufijoarchivo & nombrefile & extensionFile

        WebBase.SaveAudit("TrxActPerfilLocucion", "Se cargo archivo, copiar registros") 'IDEA-141929 RU01

        If SubirFileFTP_GF(fldArchivo, savelocation, directorio, archivo) Then
            'If CopiarArchivos(fileMasivo.PostedFile.FileName, "D:\Siop AccionesCobranza\Docum\Filemasivo\" + System.IO.Path.GetFileName(fileMasivo.PostedFile.FileName)) = True Then
            noAjax.alert(Me, "El archivo se cargo correctamente.")

            If ddlservicio.SelectedValue = "1" Then
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransActLocucionCargaArchivo", "Se cargo archivo de Activacion Locucion")


            ElseIf ddlservicio.SelectedValue = "2" Then
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransDesLocucionCargaArchivo", "Se cargo archivo de Desactivacion de Locucion")

            End If
        Else
            noAjax.alert(Me, "El archivo no se cargo correctamente.")

            If ddlservicio.SelectedValue = "1" Then
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransActLocucionCargaArchivo", "No se cargo archivo de Activacion Locucion")

            ElseIf ddlservicio.SelectedValue = "2" Then
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransDesLocucionCargaArchivo", "No se cargo archivo de Desactivacion de Locucion")

            End If

        End If

    End Sub

    Function SubirFileFTP_GF(ByVal f As HtmlInputFile, ByVal SaveLocation As String, ByVal directorio As String, ByVal archivo As String) As Boolean
        SubirFileFTP_GF = False
        Dim myFile As HttpPostedFile = fldArchivo.PostedFile
        Dim nfilelen As Integer = myFile.ContentLength
        Dim mydata(nfilelen - 1) As Byte
        Dim ruta_origen As String
        Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_FTPAPL")

        Try
            myFile.InputStream.Read(mydata, 0, nfilelen)
            ruta_origen = SaveLocation & directorio & archivo
            rutaDestino = rutaDestino & archivo
            Entidad.Clientes.usuario = Session("LOGIN")
            Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("Facturacion_PerfilLocucion", " SubirFileFTP |" _
                                                                                  & " TipoArchivo " & ddlservicio.SelectedItem.Text.ToString _
                                                                                  & " ruta_origen: " & ruta_origen _
                                                                                  & " rutaDestino: " & rutaDestino _
                                                                                  & " archivo: " & archivo _
                                                                                  & " usuario: " & Entidad.Clientes.usuario)
            log.Info(Entidad.Clientes.cadenaLog4Net)

            Dim newFile As New System.IO.FileStream(SaveLocation & directorio & archivo, System.IO.FileMode.Create)
            newFile.Write(mydata, 0, mydata.Length)
            newFile.Close()
            ControlProxyFTP.putFileFTP(ruta_origen, rutaDestino, ConstantesFS.K_COD_APP_FTP)
            System.IO.File.Delete(ruta_origen)
            SubirFileFTP_GF = True
        Catch ex As Exception
            SubirFileFTP_GF = False
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error :: " + ex.Message)))
        End Try

    End Function


End Class
