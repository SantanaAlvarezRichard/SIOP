Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net

Partial Class wfrmAfiliacionDesafiliacion
    Inherits System.Web.UI.Page


    Private Const OperacionAfiliacion As String = "AFILIACIÓN"
    Private Const OperacionDesafiliacion As String = "DESAFILIACIÓN"

    Private Const AfiliacionCuenta As String = "DÉBITO EN CUENTA"
    Private Const AfiliacionTarjeta As String = "DÉBITO EN TARJETA"

    Private Const ObservacionAfiliado As String = "OK"
    Private Const ObservacionDesafiliado As String = "OK"

    Private Const EstadoP As String = "PROCESO"
    Private Const EstadoA As String = "APROBADO"
    Private Const EstadoD As String = "DESAFILIADO"

    Private Const ListaEntidades As String = "ListaEntidades"
    Private webBase As WebBase = Nothing

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmAfiliacionDesafiliacion))
    Dim Comunes As Object

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If sender Is Nothing OrElse e Is Nothing Then
        '    Return
        'End If
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If
        If IsPostBack Then Return

        'Call Me.Buscar()

    End Sub

    Public Sub ObtenerDatos()

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ObtenerDatos()")))
        'LogClaro.Registrar(log, Comunes.EstadosLog.Inicio, "ObtenerDatos()")

        Dim ListaRegistros As List(Of clbeSolicitud) = New List(Of clbeSolicitud)
        dgLista.DataSource = ListaRegistros
        dgLista.DataBind()
        dgLista.Visible = False
        btnProcesar.Enabled = False
        btnExportar.Enabled = False

        Dim objSolicitudNegocio As clbcSolicitud = New clbcSolicitud

        hidMsg.Value = ""
        'hidNroFilas.Value = ""
        Dim nombreArchivoTelefono As String = System.IO.Path.GetFileName(fldArchivo.PostedFile.FileName)
        Dim rutaArchivo As String = ""
        Dim RegistroRepetido As Boolean = False

        rutaArchivo = fldArchivo.Value.ToString
        If IsNothing(fldArchivo.PostedFile) Then
            Utils.mensaje(Me, "Debe seleccionar archivo para procesar")
            btnProcesar.Enabled = False
            Exit Sub
        End If
        If fldArchivo.PostedFile.ContentLength = 0 Then
            Utils.mensaje(Me, "El Archivo debe contener informacion")
            btnProcesar.Enabled = False
            Exit Sub
        End If

        Try
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio de mapeo del archivo")))
            ListaRegistros = New List(Of clbeSolicitud)
            ListaRegistros = cargarArchivo(fldArchivo.PostedFile.InputStream)
            RegistroRepetido = Me.ValidarRegistrosRepetidos(ListaRegistros)

            If RegistroRepetido = False Then
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - llamada a validarRegistrobyBSCS()")))
                'Metodo para Validar desde BSCS
                objSolicitudNegocio.validarRegistrobyBSCS(ListaRegistros, CStr(Session("CadenaAleatoria")))

            Else
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin proceso, registros repetidos")))
                Utils.mensaje(Me, "Error al cargar el Archivo, registros repetidos...")
                btnProcesar.Enabled = False
                Exit Sub
            End If
            hidNombreArchivo.Value = rutaArchivo

            If ListaRegistros.Count > CInt(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.constCargaMaximaAfiliacionDesafiliacion)) Then
                Utils.mensaje(Me, "El cantidad máxima a procesar es de: " & SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.constCargaMaximaAfiliacionDesafiliacion) & " y su archivo contiene: " & ListaRegistros.Count.ToString)
                Session(ListaEntidades) = Nothing
                btnProcesar.Enabled = False
                btnExportar.Enabled = False
                dgLista.DataSource = Nothing
                dgLista.DataBind()
                dgLista.Visible = True
            Else
                Session(ListaEntidades) = ListaRegistros


                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - carga tabla de datos")))

                dgLista.DataSource = ListaRegistros
                dgLista.DataBind()
                dgLista.Visible = True
                btnProcesar.Enabled = True
                btnExportar.Enabled = True
            End If
        Catch ex As Exception
            hidMsg.Value = "Error al grabar archivo. \t Mensaje : " + ex.Message + " trace : " + ex.StackTrace
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Ocurrió un error: " + ex.Message + "  :" + ex.StackTrace)))
            btnProcesar.Enabled = False
            btnExportar.Enabled = False
            Session(ListaEntidades) = Nothing
            Exit Sub
        End Try
    End Sub
    'Private Sub UploadArchivo()

    '    Dim RequestXForm As Object
    '    Dim objFile As Object
    '    Dim strFile As String = String.Empty
    '    Dim strRutaAux As String
    '    Dim strRuta As String
    '    Try
    '        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ABCupload")))
    '        'Instanciando al objeto servidor
    '        RequestXForm = Server.CreateObject("ABCUpload4.XForm")
    '        RequestXForm.MaxUploadSize = 138860800
    '        RequestXForm.AbsolutePath = True
    '        RequestXForm.Overwrite = True

    '        objFile = RequestXForm("MainContent_fldArchivo")(1)
    '        If (objFile.rawfilename <> "") Then
    '            strFile = objFile.rawFileName
    '        End If




    '        Dim strRutaUploadFileServer As String = MapPath("~") + "\TemporalCarga\"
    '        strRutaAux = Date.Now.ToString("ddmmyyyyhhmmss") & strFile
    '        strRuta = strRutaUploadFileServer & strRutaAux
    '        objFile.Save(strRuta)
    '        objFile = Nothing
    '        RequestXForm = Nothing


    '        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - strRutaUploadFileServer: " & strRutaUploadFileServer & " - strRutaAux: " & strRutaAux & " - strRuta: " & strRuta & "strFile: " & strFile)))

    '        'Response.Write("<script language=jscript> parent.ResultadoUpload('1','" & strRutaAux & "','')</script>")
    '    Catch ex As Exception
    '        'Me.ManejaError(ex)
    '        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Exception :" & ex.Message)))
    '        objFile = Nothing
    '        RequestXForm = Nothing
    '        'Response.Write("<script language=jscript> parent.ResultadoUpload('0','" & strRutaAux & "','" & ex.Message & "')</script>")
    '    End Try

    'End Sub


    Function ValidarRegistrosRepetidos(ByVal Lista As List(Of clbeSolicitud)) As Boolean


        'Dim Resultado As Boolean = False
        Dim Item As New clbeSolicitud
        Dim ItemCopia As New clbeSolicitud


        Dim x As Integer
        Dim y As Integer = 0
        For Each Item In Lista

            x = 1

            While x + y < Lista.Count
                If Item.Equals(Lista.Item(x + y)) Then
                    Return True
                End If
                x = x + 1
            End While

            y = y + 1

        Next
        Return False
    End Function



    Function cargarArchivo(ByVal stmArchivo As Stream) As List(Of clbeSolicitud)
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio conversion del archivo")))

        Dim ListaRegistros As New List(Of clbeSolicitud)
        Dim sr As New StreamReader(stmArchivo, Encoding.Default)

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Lectura")))

        Dim strLinea As String = ""
        While (sr.Peek() >= 0)
            strLinea = sr.ReadLine()
            If (strLinea <> "") Then
                Dim arr As String()
                arr = strLinea.Split(",")
                Dim item As New clbeSolicitud
                With item
                    .Tipo_Operacion = arr(0).ToCharArray
                    .Tipo_Afiliacion = arr(1).ToCharArray
                    .Codigo_Cliente = arr(2)
                    .Nro_Telefonico = arr(3)
                    .Entidad_Bancaria = arr(4)
                    .Moneda = arr(5)
                    .Tipo_Cuenta = arr(6)
                    .Numero_Cuenta = arr(7)
                    .Fecha_Expiracion = arr(8)
                    .Monto_Maximo = arr(9)
                    .Fecha_Solicitud = arr(10)
                    .Usuario = Session("Login")
                    .Origen = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.constOrigenAfiliacionDesafiliacion)

                    If Not IsNumeric(.Monto_Maximo) Then
                        .Observacion = "Problema con el Monto Máximo"
                        .CodErr = -90
                    End If
                End With
                ListaRegistros.Add(item)
            End If
        End While
        sr.Close()
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Lectura")))

        Return ListaRegistros
    End Function


    Public Sub SetVisibleLabels(ByVal Band As Boolean)

        lblTotAfiliados.Visible = Band
        lblTotDesafiliados.Visible = Band
        lblTotNoProcesados.Visible = Band
        lblTotRegistros.Visible = Band
        Label1.Visible = Band
        Label2.Visible = Band
        Label3.Visible = Band
        Label4.Visible = Band

    End Sub


    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Me.dgInsercion.DataSource = Nothing
        Me.dgInsercion.DataBind()
        Me.dgInsercion.Visible = False
        Me.ObtenerDatos()
        SetVisibleLabels(False)
        lblTotAfiliados.Text = String.Empty
        lblTotDesafiliados.Text = String.Empty
        lblTotNoProcesados.Text = String.Empty
        lblTotRegistros.Text = String.Empty
        pReporte.Visible = False
    End Sub

    Protected Sub btnProcesar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcesar.Click
        Dim vTelefono, vMonto As String
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnProcesar.Click")))

        Me.dgLista.DataSource = Nothing
        Me.dgLista.DataBind()

        dgLista.Visible = False

        Dim ListaSolicitud As List(Of clbeSolicitud) = New List(Of clbeSolicitud)
        Dim ListaAuxiliar As List(Of clbeSolicitud) = New List(Of clbeSolicitud)
        ListaAuxiliar = TryCast(Session(ListaEntidades), List(Of clbeSolicitud))

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Lista los objetos sin problemas")))
        For Each obj As clbeSolicitud In ListaAuxiliar

            If obj.CodErr = 0 Then
                obj.Usuario = HttpContext.Current.Session("Login").ToString
                ListaSolicitud.Add(obj)

            End If

        Next
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - objetos listados: " + ListaSolicitud.Count.ToString)))

        Dim objProceso As New clbcSolicitud()

        Try

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - objProceso.CargaMasivaAfiliacionDesafiliacion()")))

            objProceso.CargaMasivaAfiliacionDesafiliacion(ListaSolicitud, CStr(Session("CadenaAleatoria")), CInt(SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.constCargaMaximaAfiliacionDesafiliacion)))
        Catch ex As Exception

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - objProceso.CargaMasivaAfiliacionDesafiliacion()", "Error: ", ex)))

        End Try


        SetVisibleLabels(True)
        btnExportar.Enabled = True

        Dim cantAfiliados As Integer = 0
        Dim cantDesafiliados As Integer = 0
        Dim cantNoProcesados As Integer = 0
        Dim i As Integer = 1

        For Each obj As clbeSolicitud In ListaSolicitud
            obj.Nro = Convert.ToString(i)
            If obj.CodErr = 0 Then

                If obj.Tipo_Operacion.Equals(OperacionAfiliacion) Then

                    cantAfiliados = cantAfiliados + 1
                    obj.Observacion = ObservacionAfiliado

                    If obj.Tipo_Afiliacion.Equals(AfiliacionCuenta) Then

                        obj.Estado = EstadoP

                    Else

                        obj.Estado = EstadoA

                    End If


                Else

                    cantDesafiliados = cantDesafiliados + 1
                    obj.Observacion = ObservacionDesafiliado
                    obj.Estado = EstadoD

                End If
            Else
                cantNoProcesados += 1
            End If

            i = i + 1
        Next

        Session(ListaEntidades) = ListaSolicitud

        dgInsercion.DataSource = ListaSolicitud
        dgInsercion.DataBind()
        dgInsercion.Visible = True



        lblTotAfiliados.Text = Convert.ToString(cantAfiliados)
        lblTotDesafiliados.Text = Convert.ToString(cantDesafiliados)
        lblTotNoProcesados.Text = cantNoProcesados.ToString
        lblTotRegistros.Text = Convert.ToString(ListaSolicitud.Count)
        Utils.mensaje(Me, "Se procesó la información con éxito.")
        btnProcesar.Enabled = False
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin btnProcesar.Click")))
        up8.Update()
        pReporte.Visible = True

        vTelefono = String.Empty
        vMonto = String.Empty
        WebBase = New WebBase
        webBase.registrarAuditoria("AuditTransAfilDesDA", "Se genero la Afiliacion, Desafiliacion Masiva ", vTelefono, vMonto)

    End Sub

    Protected Sub dgLista_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgLista.PageIndexChanging

        dgLista.PageIndex = e.NewPageIndex

        Dim ListaRegistros As New List(Of clbeSolicitud)
        ListaRegistros = TryCast(Session(ListaEntidades), List(Of clbeSolicitud))
        dgLista.DataSource = ListaRegistros
        dgLista.DataBind()



    End Sub


    Protected Sub dgInsercion_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgInsercion.PageIndexChanging

        dgInsercion.PageIndex = e.NewPageIndex

        Dim ListaInsercion As New List(Of clbeSolicitud)
        ListaInsercion = TryCast(Session(ListaEntidades), List(Of clbeSolicitud))
        dgInsercion.DataSource = ListaInsercion
        dgInsercion.DataBind()
    End Sub



    Private Sub Exportar()

        Claro.SIOP.Common.Exportar.Excel(Me, GenerarReporte(), "Afiliacion_Desafiliacion")

    End Sub

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExportar.Click
        Exportar()
    End Sub


    Private Sub MostrarExcel()

        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("Content-Disposition", "attachment;filename=Afiliacion_Desafiliacion.xls")
        Response.ContentType = "application/vnd.ms-excel"
        Response.Charset = ""
        Me.EnableViewState = False

        Dim oStringWriter As System.IO.StringWriter
        Dim oHTMLTextWriter As System.Web.UI.HtmlTextWriter
        oStringWriter = New System.IO.StringWriter
        oHTMLTextWriter = New System.Web.UI.HtmlTextWriter(oStringWriter)
        'Response.Charset = ""
        Response.ContentEncoding = System.Text.Encoding.Default
        Response.Write(GenerarReporte())

        Response.End()

    End Sub


    Private Function GenerarReporte() As String

        Dim sb As StringBuilder = New StringBuilder

        sb.Append("<table style='BORDER-RIGHT: #000000 thin solid; BORDER-TOP: #000000 thin solid; BORDER-LEFT: #000000 thin solid; BORDER-BOTTOM: #000000 thin solid' cellspacing='0' width=800 border=1>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 14px; color: darkblue; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=7 align=center style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "AFILIACION Y DESAFILIACION" & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr>")
        sb.Append("<td colspan=7 style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>&nbsp;</td>")
        sb.Append("</tr>")
        sb.Append("<TR>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Código de Cliente</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nro. Telefonico</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad  Bancaria</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo de Cuenta</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Cuenta</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto Máximo</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Solicitud</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo Afiliación</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo Operación</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Observación</TD>")
        sb.Append("</TR>")



        Dim ListaInsercion As New List(Of clbeSolicitud)
        ListaInsercion = TryCast(Session(ListaEntidades), List(Of clbeSolicitud))


        Dim i As Integer = 0
        Dim valor As String = ""

        For Each objSolicitud As clbeSolicitud In ListaInsercion
            sb.Append("<tr>")
            sb.Append("<td align=center>" & (i + 1) & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Codigo_Cliente & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Nro_Telefonico & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Entidad_Bancaria & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Moneda & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Tipo_Cuenta & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Numero_Cuenta & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Monto_Maximo & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Estado & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Fecha_Solicitud & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Tipo_Afiliacion & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Tipo_Operacion & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.Observacion & "</td>")
            sb.Append("</tr>")

            i += 1
        Next

        sb.Append("</table>")

        Return sb.ToString

    End Function
End Class
