Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Configuration
Imports System.Globalization
Imports System.IO
Imports System.Reflection
Imports System.Text
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Microsoft.VisualBasic
Imports Claro.SIOP.Entidades.DataPowerRest
Imports Claro.SIOP.Entidades.AuditRest
Imports Claro.SIOP.Entidades.AuditRest.AuditResponse

Public Class WebBase
    Inherits System.Web.UI.Page
    Dim utils As New Utils


    Public Function registrarAuditoria(ByVal CodTransac As String, _
                                      ByVal vTexto As String, ByVal vTelefono As String, ByVal vMonto As String) As Boolean

            Dim vCodTransac, vServicio, vIPCliente, vNombreCliente, vCodEmpleado, _
            vIPServidor, vNombreServidor As String

            vCodTransac = CStr(ConfigurationManager.AppSettings(CodTransac.Trim))
            vServicio = CStr(ConfigurationManager.AppSettings("SIOP_Serv"))
            vIPCliente = CStr(HttpContext.Current.Request.UserHostAddress)
            vNombreCliente = CStr(System.Net.Dns.GetHostName)
            vIPServidor = CStr(HttpContext.Current.Request.ServerVariables("LOCAL_ADDR"))
            vNombreServidor = CStr(HttpContext.Current.Request.ServerVariables("SERVER_NAME"))
            vCodEmpleado = HttpContext.Current.Session("Login")
    
            Return New clbcSeguridadNegocios().registrarAuditoria(vCodTransac, vServicio, _
                                                        vIPCliente, vNombreCliente, _
                                                        vIPServidor, vNombreServidor, _
                                                        vCodEmpleado, vTelefono, _
                                                        vMonto, vTexto)
        Return True

    End Function

    Public Function validateSession() As Boolean
        'If Session("CodUsuario") = String.Empty Or Session("CodUsuario") = Nothing Then
        '    Dim ruta As String = ConfigurationManager.AppSettings("RutaSite")
        '    Response.Write("<script language='javascript'>")
        '    Response.Write("if (window.opener != null){window.close;}")
        '    Response.Write("else if (window.parent != null){window.parent.top.location.href = '" & ruta & "';}")
        '    Response.Write("window.top.location.href = '" & ruta & "';")
        '    Response.Write("</script>")
        '    Return False
        'End If
        Return True
    End Function

    Public Function LeeDatosUsuario(ByVal strDomainUser As String) As String
        utils.LimpiarSessiones()
        Dim salida As String = "OK"
        Dim strLogin As String = Me.CurrentUser(strDomainUser)
        Dim codAplicacion As String = ConfigurationManager.AppSettings("CodAplicacion")
            Try
                Dim oSeguridad As New clbcSeguridadNegocios
                Dim oUsuario As clbeUsuario
                oUsuario = oSeguridad.datosUsuarioLogin(strLogin, codAplicacion)
                If Not oUsuario Is Nothing Then
                    With oUsuario
                        If .Resultado = 1 Then
                            HttpContext.Current.Session("IdUsuario") = .UsuarioId.Trim
                            HttpContext.Current.Session("CodUsuario") = .UsuarioId.Trim
                            HttpContext.Current.Session("CodPerfil") = .Perfil.Trim
                            HttpContext.Current.Session("NombreUsuario") = (.NombreCompleto).Trim.ToUpper
                            HttpContext.Current.Session("EmailUsuario") = .Email
                            HttpContext.Current.Session("IdArea") = .AreaID.Trim
                            HttpContext.Current.Session("Area") = IIf(.AreaUsuario.Trim Is Nothing, "TODOS", .AreaUsuario.ToUpper.Trim)
                            HttpContext.Current.Session("Login") = .Login.Trim
                        End If
                    End With
                Else
                    salida = "KO-1" 'No Autorizado
                End If
            Catch ex As Exception
                If ex.Message.IndexOf("") <> -1 Then
                    salida = "KO-2" 'El servicio para leer datos del usuario no esta disponible temporalmente
                Else
                    salida = ex.Message.ToString.Replace("'", Chr(34))

                End If
            End Try
      Return salida
    End Function

    Public Property ObtenerListaOpciones() As String
        Get
            Dim salida As String = String.Empty
            If Not HttpContext.Current.Session("ListaOpciones") Is Nothing Then
                salida = CType(HttpContext.Current.Session("ListaOpciones"), String)
            End If
            Return salida
        End Get
        Set(ByVal Value As String)
            If Value Is Nothing Then
                HttpContext.Current.Session.Remove("ListaOpciones")
            Else
                HttpContext.Current.Session("ListaOpciones") = Value
            End If
        End Set
    End Property

    Public Function getWebSitePath() As String
        Dim str As String = Replace(ConfigurationManager.AppSettings("RutaSite"), "\"c, "/"c)
        str = Replace(Server.MapPath(str.Substring(str.LastIndexOf("/") + 1)), "/", "\")
        Return str
    End Function

    Public Function getWebSitePath_WPG() As String
        Dim str As String = Replace(ConfigurationManager.AppSettings("RutaSite"), "\"c, "/"c)
        str = Replace(Server.MapPath(str.Substring(str.LastIndexOf("/") + 1)), "/", "\")
        str = str.Substring(0, str.Length - 4)
        Return str
    End Function


#Region "Private Properties"
    Private ReadOnly Property CurrentUser(ByVal strDomainUser As String) As String
        Get
            Dim strUser As String = ConfigurationManager.AppSettings("LoginPrueba")
            If strUser = String.Empty Then
                strUser = Trim(Mid(strDomainUser, InStr(1, strDomainUser, "\", vbTextCompare) + 1, 20))
            End If
            If strUser <> String.Empty Then strUser = strUser.ToUpper
            Return strUser
        End Get
    End Property
#End Region


#Region "Private Functions"

    Private Function ListarAccesosPagina(ByVal strCodUsuario As String) As String
        Dim objOpciones As Object
        Dim rsConsulta As ADODB.Recordset
        Dim codAplicacion As String
        Dim strClaves As String = String.Empty
        codAplicacion = CType(ConfigurationManager.AppSettings("CodAplicacion"), Integer)
        rsConsulta = CreateObject("ADODB.Recordset")
        objOpciones = CreateObject("Segu_DB.Acceso")
        rsConsulta = objOpciones.GetOpcionesPagina(strCodUsuario, codAplicacion)
        objOpciones = Nothing
        If Not (rsConsulta.EOF And rsConsulta.BOF) Then
            strClaves = String.Empty
            While Not rsConsulta.EOF
                strClaves = String.Concat(strClaves, CType(rsConsulta("clave").Value, String), ",")
                rsConsulta.MoveNext()
            End While
        End If
        rsConsulta.Close()
        rsConsulta = Nothing
        strClaves = UCase(strClaves)
        Return strClaves
    End Function

    Private Sub llenarOpcionesPagina()
        Dim strPermisos As String
        ''If ConfigurationManager.AppSettings("FlagPrueba") = "1" Then
        ''strPermisos = ConfigurationManager.AppSettings("strCadenaOpcionesPagina")
        ''Else
            strPermisos = ListarAccesosPagina(Session("CodUsuario"))
        ''End If

        Me.ObtenerListaOpciones = String.Concat(",", strPermisos)
    End Sub

#End Region

	''' <summary>
    ''' IDEA-141929
    ''' Global Hitss
    ''' RU01
    ''' Fecha: 24/10/2023
    ''' </summary>
    ''' <param name="transaction"></param>
    ''' <param name="description"></param>
    ''' <param name="phone"></param>
    ''' <param name="amount"></param>
    ''' <remarks></remarks>
    Public Shared Sub SaveAudit(ByVal transaction As String, ByVal description As String, Optional ByVal phone As String = "", Optional ByVal amount As String = "0")
        Dim request As New HeaderRequest
        request.consumer = CStr(ConfigurationManager.AppSettings("consumer"))
        request.country = CStr(ConfigurationManager.AppSettings("country"))
        request.dispositivo = CStr(ConfigurationManager.AppSettings("dispositivo"))
        request.language = CStr(ConfigurationManager.AppSettings("language"))
        request.modulo = CStr(ConfigurationManager.AppSettings("modulo"))
        request.msgType = CStr(ConfigurationManager.AppSettings("msgType"))
        request.operation = CStr(ConfigurationManager.AppSettings("auditOperation"))
        request.pid = DateTime.Now.ToString("yyyyMMddHHmmssfff")
        request.system = CStr(ConfigurationManager.AppSettings("system"))
        request.timestamp = DateTime.Now
        request.userId = HttpContext.Current.Session("Login")
        request.wsIp = CStr(HttpContext.Current.Request.ServerVariables("LOCAL_ADDR"))

        Dim requestBody As New clbeAuditRecordRequest
        requestBody.Transaction = CStr(ConfigurationManager.AppSettings(transaction))
        requestBody.Service = CStr(ConfigurationManager.AppSettings("ServiceId"))
        requestBody.IpClient = CStr(HttpContext.Current.Request.UserHostAddress)
        requestBody.ClientName = CStr(ConfigurationManager.AppSettings("CodAplicacion"))
        requestBody.IpServer = request.wsIp
        requestBody.ServerName = CStr(System.Net.Dns.GetHostName)
        requestBody.UserAccount = request.userId
        requestBody.Phone = phone
        requestBody.Amount = amount
        requestBody.Text = description

        Dim auditRecord As New ClbeAuditRecord(Of ClbeAuditRecordRequest)
        auditRecord.RegistroRequest = requestBody

        Dim body As New ClbeAuditBody(Of ClbeAuditRecordRequest)
        body.RecordRequest = auditRecord

        Dim auditHeader As New ClbeAuditHeader(Of HeaderRequest)
        auditHeader.HeaderRequest = request

        Dim messageRequest As New ClbeAuditMessageRequest(Of HeaderRequest, ClbeAuditRecordRequest)
        messageRequest.Header = auditHeader
        messageRequest.Body = body

        Dim auditRequest As New ClbeAuditRequest(Of HeaderRequest, ClbeAuditRecordRequest)
        auditRequest.MessageRequest = messageRequest

        ClbcAuditProcess.SaveAudit(auditRequest)

    End Sub
End Class
