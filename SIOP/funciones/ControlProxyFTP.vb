Option Strict Off
Imports System
Imports System.Web
Imports System.Configuration
Imports System.IO
Imports System.Math
Imports System.Data.OleDb

Public NotInheritable Class ControlProxyFTP

    Inherits System.Web.UI.Page

    Const Transfer_Type_ASCCI = 1
    Const Transfer_Type_BINARY = 2


    Public Shared Function putFileFTP(ByVal pRutaArchivoOrigen As String, ByVal pRutaArchivoDestino As String, Optional ByVal pCodAppFTP As String = ConstantesFS.K_COD_APP_FTP) As Boolean
        Dim objFTP As Object
        Dim bResultado As Boolean
        Dim sError As String
        Dim ipFTP As String = ConfigurationManager.AppSettings("IP_TIMFTP1").ToString

        Dim objCuentaSegTIMFTP1 As New CuentaSeguridad(pCodAppFTP)
        Dim userFTP As String = objCuentaSegTIMFTP1.User
        Dim passFTP As String = objCuentaSegTIMFTP1.Password
        objCuentaSegTIMFTP1 = Nothing

        objFTP = HttpContext.Current.Server.CreateObject("NIBLACK.ASPFTP")
        bResultado = objFTP.bQPutFile(ipFTP, userFTP, passFTP, pRutaArchivoOrigen, pRutaArchivoDestino, Transfer_Type_BINARY)

        If (Not bResultado) Then
            Throw New Exception(objFTP.sError)
        Else
            File.Delete(pRutaArchivoOrigen)
        End If

        objFTP = Nothing
        Return bResultado

    End Function

    Public Shared Function putFileFTP_NoDelete(ByVal pRutaArchivoOrigen As String, ByVal pRutaArchivoDestino As String, Optional ByVal pCodAppFTP As String = ConstantesFS.K_COD_APP_FTP) As Boolean
        Dim objFTP As Object
        Dim bResultado As Boolean
        Dim ipFTP As String = ConfigurationManager.AppSettings("IP_TIMFTP1").ToString

        Dim objCuentaSegTIMFTP1 As New CuentaSeguridad(pCodAppFTP)
        Dim userFTP As String = objCuentaSegTIMFTP1.User
        Dim passFTP As String = objCuentaSegTIMFTP1.Password
        objCuentaSegTIMFTP1 = Nothing

        objFTP = HttpContext.Current.Server.CreateObject("NIBLACK.ASPFTP")
        bResultado = objFTP.bQPutFile(ipFTP, userFTP, passFTP, pRutaArchivoOrigen, pRutaArchivoDestino, Transfer_Type_BINARY)

        If (Not bResultado) Then
            Throw New Exception(objFTP.sError)
        End If

        objFTP = Nothing
        Return bResultado
    End Function

End Class
