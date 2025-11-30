Imports Microsoft.VisualBasic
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
Imports System.Xml
Imports System.Web.Configuration


Public Class Utils
    Inherits System.Web.UI.Page

    Public Function noAutorizado() As String
        Return String.Concat(System.Configuration.ConfigurationManager.AppSettings.Item("RutaSite").ToString(), "/noAutorizado.aspx")
    End Function

    Public Function Saludo() As String
        If Hour(Now) < 12 Then
            Return "Buenos Días "
        ElseIf Hour(Now) < 19 Then
            Return "Buenas Tardes "
        Else
            Return "Buenas Noches"
        End If
    End Function

    Public Function printScript(ByVal cad As String) As String
        cad = String.Concat("<script language='javascript'> ", cad, "</script>")
        Return cad
    End Function

    Public Function CalculodeMb(ByVal tamanio As Integer) As Decimal
        Dim tamanioMb As Decimal
        tamanioMb = (tamanio) / 1048576
        Return tamanioMb
    End Function

    Public Function CalculodeKb(ByVal tamanioMinimo As Integer) As Integer
        Dim tamanioMinimokb As Integer
        tamanioMinimokb = (tamanioMinimo) / 1024
        Return tamanioMinimokb
    End Function

    Public Sub LimpiarSessiones()
        Session("LOGIN") = Nothing
        Session("IdUsuario") = Nothing
        Session("codUsuario") = Nothing
        Session("codPerfil") = Nothing
        Session("NombreUsuario") = Nothing
        Session("EmailUsuario") = Nothing
        Session("IdArea") = Nothing
        Session("Area") = Nothing
        Session("Menu") = Nothing
        Session("IngresaLogin") = Nothing
        Session("CadenaAleatoria") = Nothing
    End Sub

    Public Shared Sub LimpiarSessionesLocales()

        Dim _LOGIN As String = HttpContext.Current.Session("LOGIN")
        Dim _IdUsuario As String = HttpContext.Current.Session("IdUsuario")
        Dim _codUsuario As String = HttpContext.Current.Session("codUsuario")
        Dim _codPerfil As String = HttpContext.Current.Session("codPerfil")
        Dim _NombreUsuario As String = HttpContext.Current.Session("NombreUsuario")
        Dim _EmailUsuario As String = HttpContext.Current.Session("_EmailUsuario")
        Dim _IdArea As String = HttpContext.Current.Session("IdArea")
        Dim _Area As String = HttpContext.Current.Session("Area")
        Dim _Menu As Object = HttpContext.Current.Session("Menu")
        Dim _CadenaAleatoria As String = HttpContext.Current.Session("CadenaAleatoria")

        HttpContext.Current.Session.Clear()

        HttpContext.Current.Session("LOGIN") = _LOGIN
        HttpContext.Current.Session("IdUsuario") = _IdUsuario
        HttpContext.Current.Session("codUsuario") = _codUsuario
        HttpContext.Current.Session("codPerfil") = _codPerfil
        HttpContext.Current.Session("NombreUsuario") = _NombreUsuario
        HttpContext.Current.Session("_EmailUsuario") = _EmailUsuario
        HttpContext.Current.Session("IdArea") = _IdArea
        HttpContext.Current.Session("Area") = _Area
        HttpContext.Current.Session("Menu") = _Menu
        HttpContext.Current.Session("CadenaAleatoria") = _CadenaAleatoria

        'Dim _LOGIN As String = Session("LOGIN")
        'Dim _IdUsuario As String = Session("IdUsuario")
        'Dim _codUsuario As String = Session("codUsuario")
        'Dim _codPerfil As String = Session("codPerfil")
        'Dim _NombreUsuario As String = Session("NombreUsuario")
        'Dim _EmailUsuario As String = Session("_EmailUsuario")
        'Dim _IdArea As String = Session("IdArea")
        'Dim _Area As String = Session("Area")
        'Dim _Menu As Object = Session("Menu")
        'Dim _CadenaAleatoria As String = Session("CadenaAleatoria")

        'Session.Clear()

        'Session("LOGIN") = _LOGIN
        'Session("IdUsuario") = _IdUsuario
        'Session("codUsuario") = _codUsuario
        'Session("codPerfil") = _codPerfil
        'Session("NombreUsuario") = _NombreUsuario
        'Session("_EmailUsuario") = _EmailUsuario
        'Session("IdArea") = _IdArea
        'Session("Area") = _Area
        'Session("Menu") = _Menu
        'Session("CadenaAleatoria") = _CadenaAleatoria

    End Sub

    Public Function CadenaAleatoriaLog4Net(ByVal Cadena As String) As String
        Dim strValue As String = String.Empty
        If Cadena Is Nothing Or Cadena = String.Empty Then
            Dim objAleatorio As Random = New Random
            Try
                Dim i As Integer = 0
                Do While (i < 8)
                    strValue = (strValue + objAleatorio.Next(0, 10).ToString)
                    i = (i + 1)
                Loop
            Catch ex As Exception
                Return String.Empty
            Finally
                objAleatorio = Nothing
            End Try
        Else
            strValue = Cadena
        End If
        Return strValue
    End Function

    Public Function ObtenerRutaApp() As String
        Dim strBaseDirectory As String = AppDomain.CurrentDomain.BaseDirectory.ToString()
        Return strBaseDirectory
    End Function

    Public Function ObtenerListaValoresXML(ByVal vstrNombreFuncion As String) As String
        Dim strArchivo, strRuta As String
        strArchivo = "SIOPConfig.config"
        strRuta = ObtenerRutaApp()
        strRuta += strArchivo
        Dim porcentaje As String = String.Empty
        Dim doc As XmlDocument = New XmlDocument
        doc.Load(strRuta)
        Dim nodeList As XmlNodeList = doc.SelectNodes("/SIOPconfig")
        For Each Node In nodeList
            porcentaje = Node.ChildNodes.Item(0).InnerText
        Next
        Return porcentaje
    End Function

    Public Shared Sub mensaje(ByRef oPage As Page, ByRef strMensaje As String, Optional ByVal flag_limite_caracteres As Integer = 0)

        If String.IsNullOrEmpty(strMensaje) Then
            Return
        End If

        strMensaje = Trim(strMensaje)
        strMensaje = strMensaje.Replace("'", "")
        strMensaje = strMensaje.Replace("(", "")
        strMensaje = strMensaje.Replace(")", "")

        If flag_limite_caracteres = 0 Then
            If strMensaje.Length > 250 Then
                strMensaje = Left(strMensaje, 250)
        End If
        End If

        ScriptManager.RegisterClientScriptBlock(oPage, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", strMensaje), True)

    End Sub

    Private Shared ReadOnly Property CadenaLog() As String
        Get

            Return String.Concat("[", HttpContext.Current.Session("CadenaAleatoria"), "]")
        End Get
    End Property

    Public Shared Function RetornarCadenaLog4Net(ByVal Descripcion As String, Optional ByVal Parametros As String = "") As String

        Dim lResult As String = String.Empty
        Dim lParametros As String = String.Empty
        If String.IsNullOrEmpty(Descripcion) Then
            Return lResult
        End If

        If Not String.IsNullOrEmpty(Parametros) Then
            lParametros = String.Concat(" : ", Parametros)
        End If

        lResult = String.Concat(CadenaLog, " - ", Descripcion, lParametros)

        Return lResult

    End Function

    Public Shared Function WebRegistrarAuditoria(ByVal KeyTransaccion As String, ByVal Mensaje As String, Optional ByVal Telefono As String = "", Optional ByVal Monto As String = "") As Boolean

        Dim lResult As Boolean = False
        Dim oAuditoria As WebBase = Nothing
        If String.IsNullOrEmpty(KeyTransaccion) OrElse String.IsNullOrEmpty(Mensaje) Then
            Return lResult
        End If

        Try
            oAuditoria = New WebBase
            lResult = oAuditoria.registrarAuditoria(KeyTransaccion, Mensaje, Telefono, Monto)
        Catch ex As Exception
        End Try

        Return lResult

    End Function


    Enum EstadoProceso
        Pendiente = 1
        EnEjecucion = 2
        FinalizadoOK = 3
        FinalizadoError = 4
    End Enum

    Enum EstadoRegistro
        Activar = 1
        Borrar = 0
    End Enum

    Enum Trx
        Nuevo = 1
        Modificar = 2
        Eliminar = 3
    End Enum

    Public Shared Sub GetRespuestaAgregar(pag As Page, codError As Int32, texto As String)
        If (codError = 0) Then
            SIOP.Utils.mensaje(pag, "Se agregó correctamente " + texto + ".")
        ElseIf (codError = 1) Then
            SIOP.Utils.mensaje(pag, "Ya existe " + texto + ".")
        Else
            SIOP.Utils.mensaje(pag, "No se agregó " + texto + ".")
        End If
    End Sub

    Public Shared Sub GetRespuestaModificar(pag As Page, codError As Int32, texto As String)
        If (codError = 0) Then
            SIOP.Utils.mensaje(pag, "Se modificó correctamente " + texto + ".")
        ElseIf (codError = 1) Then
            SIOP.Utils.mensaje(pag, "No se modificó porque ya existe " + texto + ".")
        Else
            SIOP.Utils.mensaje(pag, "No se modificó " + texto + ".")
        End If
    End Sub

    Public Shared Sub GetRespuestaEliminar(pag As Page, codError As Int32, texto As String)
        If (codError = 0) Then
            SIOP.Utils.mensaje(pag, "Se eliminó correctamente " + texto + ".")
        ElseIf (codError = -2292) Then
            SIOP.Utils.mensaje(pag, "No se puede eliminar " + texto + ", se utiliza en otros mantenimientos del sistema.")
        Else
            SIOP.Utils.mensaje(pag, "No se eliminó " + texto + ".")
        End If
    End Sub

    Public Shared Sub GetRespuesta(pag As Page, codError As Int32, texto As String, opcionTrx As Trx)
        If opcionTrx = Trx.Nuevo Then
            GetRespuestaAgregar(pag, codError, texto)
        ElseIf opcionTrx = Trx.Modificar Then
            GetRespuestaModificar(pag, codError, texto)
        ElseIf opcionTrx = Trx.Eliminar Then
            GetRespuestaEliminar(pag, codError, texto)
        End If
    End Sub

    Public Shared Function GetPageName() As String
        Dim arrResult As String() = HttpContext.Current.Request.RawUrl.Split("/")
        Dim result As String = arrResult(arrResult.GetUpperBound(0))
        arrResult = result.Split("?")
        Return arrResult(arrResult.GetLowerBound(0))
    End Function

End Class
