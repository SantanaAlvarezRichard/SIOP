Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmAccionesMasivas
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadenaLog4Net As String = String.Empty
    Private StrCadParametros As String = String.Empty
    Private sReadLector As System.IO.StreamReader = Nothing
    Private Ls_Linea As List(Of String) = Nothing
    Private sLine As String = String.Empty
    Private Ls_Numero As List(Of String) = Nothing
    Private StrMensaje As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmAccionesMasivas))
    Private Ls_TipoAccion As List(Of clbeCliente) = Nothing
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
#End Region

#Region "--- Eventos ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'sm.RegisterPostBackControl(btnAccProcesar)
        'sm.RegisterPostBackControl(btnNuevaAcc)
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

    Protected Sub Evento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoAccion.SelectedIndexChanged

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is ddlTipoAccion Then
            PanelTipoAccion(ddlTipoAccion.SelectedValue.ToString)
        End If

    End Sub

    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAccProcesar.Click, btnNuevaAcc.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnAccProcesar Then
            If ddlTipoAccion.SelectedValue <> "0" Then
                If fc_CargarArchivoPlano(ddlTipoAccion.SelectedValue) = True Then
                    CopiarRegistros(ddlTipoAccion.SelectedValue.ToString)
                End If
            Else
                noAjax.alert(Me, "Debe elegir un tipo de accion")

            End If
           
        ElseIf sender Is btnNuevaAcc Then
            Response.Redirect("wfrmAccionesMasivas.aspx")
        End If

    End Sub

#End Region

#Region "--- Metodos ---"

    Sub CopiarRegistros(ByVal TipoAccion As String)
        'nhuaringa acccob cambio
        Dim nombrefile As String = System.IO.Path.GetFileNameWithoutExtension(fileMasivo.PostedFile.FileName).ToString
        Dim extensionFile As String = System.IO.Path.GetExtension(fileMasivo.PostedFile.FileName).ToString.ToLower
        Dim usuario As String = Session("LOGIN")

        Dim file As HtmlInputFile = fileMasivo
        Dim savelocation As String = AppDomain.CurrentDomain.BaseDirectory
        Dim directorio As String = Convert.ToString(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.Directorio_wfrmCargaAccCobranza))
        'Dim extension As String = Right(UCase(file.Value.ToString), 4)
        Dim archivo As String = nombrefile & extensionFile

        If SubirFileFTP_GF(fileMasivo, savelocation, directorio, archivo) Then
            'If CopiarArchivos(fileMasivo.PostedFile.FileName, "D:\Siop AccionesCobranza\Docum\Filemasivo\" + System.IO.Path.GetFileName(fileMasivo.PostedFile.FileName)) = True Then
            noAjax.alert(Me, "El archivo se copio correctamente.")
        Else
            noAjax.alert(Me, "El archivo no se copio correctamente.")
        End If


    End Sub

    Private Sub CambioOFFSETManuala0()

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

            SIOP.Utils.WebRegistrarAuditoria("gConstkeyCAmbioOffsetManuala0", String.Concat("Insertar CambioOffsetManuala0 | usuario : ", Session("LOGIN")))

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
                Entidad.Clientes.CodSegmento = codsegmento
                Entidad.Clientes.usuario = Session("LOGIN")
                Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("AccionesMasivas", "Escalera Cobranza | SubirFileFTP:" _
                                                                                      & " codsegmento: " & Entidad.Clientes.CodSegmento _
                                                                                      & " usuario: " & Entidad.Clientes.usuario)
                log.Info(Entidad.Clientes.cadenaLog4Net)
                Entidad.Clientes = Negocio.EstadoCuenta.CambioOFFSETmanuala0(Entidad.Clientes)
                SIOP.Utils.WebRegistrarAuditoria("AccionesMasivas", String.Concat("Se grabo correctamente ", "CambioOFFSETManuala0"))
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
                MsgScript = "Debe seleccionar por lo menos un segmento."
            End If

            If cambioOFFSET = True Then
                MsgScript = "La operacion se realizo con exito!!"
                Call Me.Inicializar()
            End If

            noAjax.alert(Me, MsgScript)

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("AccionesMasivas", ex.Message.ToString))
            'SIOP.Utils.mensaje(Me, ex.Message.ToString)
            noAjax.alert(Me, Entidad.Clientes.msgError)
        End Try

    End Sub

    Sub PanelTipoAccion(ByVal TipoAccion As String)
        LimpiarFormulario()
        If TipoAccion = "0" Then
            FormularioInvisible()
        ElseIf TipoAccion = "1" Then
            FormularioInvisible()
            PanelTipoAcc1()
        ElseIf TipoAccion = "2" Then
            FormularioInvisible()
            PanelTipoAcc1()
        ElseIf TipoAccion = "3" Then
            FormularioInvisible()
            PanelTipoAcc1()
        ElseIf TipoAccion = "4" Then
            FormularioInvisible()
            PanelTipoAcc1()
        ElseIf TipoAccion = "5" Then
            FormularioInvisible()
            PanelTipoAcc2()
        ElseIf TipoAccion = "6" Then
            FormularioInvisible()
            PanelTipoAcc1()
        End If

    End Sub

    Sub Inicializar()

        log.Info("AccionesCobranza |Inicializacion")
        FormularioInvisible()
        p_PreCarga = Nothing
        Ls_TipoAccion = New List(Of clbeCliente)
        Try
            Ls_TipoAccion = fc_ListarTipoAcciones("0")
            If Not (Ls_TipoAccion Is Nothing) Then
                CargarDropDownList(ddlTipoAccion, Ls_TipoAccion)
            End If
            gvSegmento.DataSource = Nothing
            fileMasivo.Controls.Clear()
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
            .trGrilla.Visible = False
            .trFile.Visible = False
            '.btnNuevaAcc.Enabled = False
            '.btnAccProcesar.Enabled = False
        End With
    End Sub

    Sub LimpiarFormulario()
        With Me
            .fileMasivo.Controls.Clear()
            .gvSegmento.DataSource = Nothing
        End With
    End Sub

    Sub PanelTipoAcc1()
        trGrilla.Visible = False
        btnAccProcesar.Enabled = True
        btnNuevaAcc.Enabled = True
        TrFileVisible(True)
    End Sub

    Sub PanelTipoAcc2()
        trGrilla.Visible = True
        btnAccProcesar.Enabled = True
        btnNuevaAcc.Enabled = True
        TrFileVisible(False)
        'CargarGrillaSegmento()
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

#End Region

#Region "--- Funciones ---"

    Function SubirFileFTP_GF(ByVal f As HtmlInputFile, ByVal SaveLocation As String, ByVal directorio As String, ByVal archivo As String) As Boolean
        SubirFileFTP_GF = False
        Dim myFile As HttpPostedFile = fileMasivo.PostedFile
        Dim nfilelen As Integer = myFile.ContentLength
        Dim mydata(nfilelen - 1) As Byte
        Dim ruta_origen As String
        Dim rutaDestino As String = ConfigurationManager.AppSettings("RUTA_FTPACC")

        Try
            myFile.InputStream.Read(mydata, 0, nfilelen)
            ruta_origen = SaveLocation & directorio & archivo
            rutaDestino = rutaDestino & archivo
            Entidad.Clientes.usuario = Session("LOGIN")
            Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("AccionesMasivas", " SubirFileFTP |" _
                                                                                  & " TipoAccion: " & ddlTipoAccion.SelectedItem.Text.ToString _
                                                                                  & " ruta_origen: " & ruta_origen _
                                                                                  & " rutaDestino: " & rutaDestino _
                                                                                  & " archivo: " & archivo _
                                                                                  & " usuario: " & Entidad.Clientes.usuario)
            log.Info(Entidad.Clientes.cadenaLog4Net)

            Dim newFile As New System.IO.FileStream(SaveLocation & directorio & archivo, System.IO.FileMode.Create)
            newFile.Write(mydata, 0, mydata.Length)
            newFile.Close()

            SIOP.Utils.WebRegistrarAuditoria("gConstkeyPutFileFTP", String.Concat("Subir Archivo a FTP TipoAccion : ", ddlTipoAccion.SelectedItem.Text.ToString, _
                                                                                  " ruta_origen : ", ruta_origen, _
                                                                                  " rutaDestino : ", rutaDestino, _
                                                                                  " archivo : ", archivo, _
                                                                                  " usuario : ", Entidad.Clientes.usuario))

            ControlProxyFTP.putFileFTP(ruta_origen, rutaDestino, ConstantesFS.K_COD_APP_FTP)



            System.IO.File.Delete(ruta_origen)
            SubirFileFTP_GF = True
        Catch ex As Exception
            SubirFileFTP_GF = False
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error :: " + ex.Message)))
        End Try

    End Function

    Function ObtenerRutaFTP(ByVal accion As String) As String

        Dim Ruta As String
        Ruta = Negocio.Operador.ObtenerRutaFTP(Entidad.Clientes).Item(0).rutaFTP
        Return Ruta
    End Function

    Private Sub ListarSegmento()

        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Ls_Segmento = New List(Of clbeCliente)
        Dim c_consulta As New Consultas
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("AccionesMasivas", "BuscarSegmentos")
        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Segmento = Negocio.EstadoCuenta.consultarSegmento()
        SIOP.Utils.WebRegistrarAuditoria("AccionesMasivas", String.Concat("BuscarSegmentos : ", ""))
        If Ls_Segmento Is Nothing OrElse Ls_Segmento.Count = 0 Then
            noAjax.alert(Me, "No se listaron los segmentos")
        End If
        par_Segmento = Ls_Segmento
        p_Segmento = Ls_Segmento
        Call Me.CargarSegmento()
    End Sub

    Private Sub CargarSegmento()

        Ls_Segmento = New List(Of clbeCliente)
        Ls_Segmento = par_Segmento

        Me.gvSegmento.DataSource = Ls_Segmento
        Me.gvSegmento.DataBind()

    End Sub

    Private Function fc_ListarTipoAcciones(ByVal CodTipoAcc As String) As List(Of clbeCliente)

        fc_ListarTipoAcciones = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        Entidad.Clientes.TipoAccionId = CodTipoAcc
        Entidad.Clientes.ValorAccion = "A"
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("AccionesCobranza_TipoAccion")
        Entidad.Clientes.flag = "T"
        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_ListarTipoAcciones = Negocio.Operador.consultarTipoAccion(Entidad.Clientes)

        Return fc_ListarTipoAcciones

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

    Private Function fc_CargarArchivoPlano(ByVal tipoAccion As String) As Boolean
        If tipoAccion = 5 Then
            CambioOFFSETManuala0()
            fc_CargarArchivoPlano = False
        Else
            Dim lResult As Boolean = False
            Try
                p_PreCarga = Nothing
                If fileMasivo.PostedFile.ContentType <> "text/plain" Then
                    noAjax.alert(Me, "Se debe seleccionar un archivo de carga plano.")
                    Return lResult
                End If
                Dim nombrefile As String = System.IO.Path.GetFileNameWithoutExtension(fileMasivo.PostedFile.FileName).ToString 'nhuaringa acccob cambio
                If validarFormato(nombrefile, tipoAccion) = False Then
                    Return lResult
                End If
                If fileMasivo.PostedFile.ContentLength <= 1 Then
                    noAjax.alert(Me, "El archivo esta vacio no contiene registros.")
                    Return lResult
                End If
                lResult = True
            Catch ex As Exception
                lResult = False
            End Try
            Return lResult
        End If

    End Function

    Function ValidarContenido(ByVal line As List(Of String), ByVal tipoAccion As Integer) As Boolean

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
                    If tipoAccion = 1 Then 'MigracionPrepago

                        resultadoValidacionLinea = validarLinea(sLine, 1)

                        If resultadoValidacionLinea <> "" Then
                            noAjax.alert(Me, resultadoValidacionLinea)
                            ValidarContenido = False
                        End If

                    ElseIf tipoAccion = 2 Then 'DesactivacionMorosidad

                        resultadoValidacionLinea = validarLinea(sLine, 2)

                        If resultadoValidacionLinea <> "" Then
                            noAjax.alert(Me, resultadoValidacionLinea)
                            ValidarContenido = False
                        End If

                    ElseIf tipoAccion = 3 Then 'DesactivacionF07

                        resultadoValidacionLinea = validarLinea(sLine, 2)

                        If resultadoValidacionLinea <> "" Then
                            noAjax.alert(Me, resultadoValidacionLinea)
                            ValidarContenido = False
                        End If

                    ElseIf tipoAccion = 4 Then ' CambioSegmento

                        resultadoValidacionLinea = validarLinea(sLine, 2)

                        If resultadoValidacionLinea <> "" Then
                            noAjax.alert(Me, resultadoValidacionLinea)
                            ValidarContenido = False
                        End If

                    ElseIf tipoAccion = 6 Then ' CambioOffsetSegmento

                        resultadoValidacionLinea = validarLinea(sLine, 3)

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

    Function validarDuplicados(ByVal line As List(Of String), ByVal number As List(Of String)) As String

        validarDuplicados = ""

        For i = 1 To line.Count - 1
            For j = 1 To number.Count - 1
                If Not i = j Then
                    If line(i) = number(j) Then
                        validarDuplicados = line(i)
                        Exit Function
                    End If
                End If
            Next
        Next

        Return validarDuplicados

    End Function

    Function validarFormato(ByVal nombrefile As String, ByVal tipoAccion As Integer) As Boolean
        validarFormato = True

        Entidad.Clientes.TipoAccionId = tipoAccion.ToString
        Entidad.Clientes.flag = "T"
        Try

            Dim formato As String = Negocio.Operador.consultarTipoAccion(Entidad.Clientes).Item(0).FormatoArchivo.ToString
            Dim guion1 As Integer = nombrefile.IndexOf("_")
            Dim guion2 As Integer = formato.IndexOf("_")

            If guion1 < 0 Then
                noAjax.alert(Me, "El archivo seleccionado debe tener el nombre " & formato & " con la fecha de hoy.")
                'noAjax.alert(me,Me, "El nombre del archvo no corresponde al formato")
                validarFormato = False
                Exit Function
            End If

            If Not nombrefile.Substring(0, guion1).ToString.Equals(formato.Substring(0, guion2).ToString) Then
                noAjax.alert(Me, "El archivo seleccionado debe tener el nombre " & formato & " con la fecha de hoy.")
                'noAjax.alert(me,Me, "El nombre del archvo no corresponde al formato")
                validarFormato = False
                Exit Function
            End If

            If Not IsNumeric(nombrefile.Substring(guion1 + 1, 8)) Then
                noAjax.alert(Me, "El archivo seleccionado debe tener el nombre " & formato & " con la fecha de hoy.")
                'noAjax.alert(me,Me, "El nombre del archvo no corresponde al formato")
                validarFormato = False
                Exit Function
            End If

            Dim fechaXrev As String = nombrefile.Substring(guion1 + 1, nombrefile.Length - guion1 - 1)

            If ValidarFormatoFecha(fechaXrev) = False Then
                noAjax.alert(Me, "El archivo seleccionado debe tener el nombre " & formato & " con la fecha de hoy.")
                'noAjax.alert(me,Me, "El nombre del archvo no corresponde al formato")
                validarFormato = False
                Exit Function
            End If

        Catch ex As Exception
            noAjax.alert(Me, ex.ToString)

            validarFormato = False
        End Try

        Return validarFormato

    End Function

    Function ValidarFormatoFecha(ByVal Fecha As String) As Boolean
        ValidarFormatoFecha = True

        Dim anio As String
        Dim mes As String
        Dim dia As String
        Dim lon As Integer

        lon = Fecha.Length
        anio = Fecha.Substring(0, 4)
        mes = Fecha.Substring(4, 2)
        dia = Fecha.Substring(6, 2)

        If CInt(anio) <> Now.Year Then
            ValidarFormatoFecha = False
            Exit Function
        End If

        If CInt(mes) <> Now.Month Then
            ValidarFormatoFecha = False
            Exit Function
        End If

        If CInt(dia) <> Now.Day Then
            ValidarFormatoFecha = False
            Exit Function
        End If

        Return ValidarFormatoFecha

    End Function

#End Region

End Class