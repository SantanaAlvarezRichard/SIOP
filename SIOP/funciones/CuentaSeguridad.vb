Imports System
Imports System.Configuration

Public Class CuentaSeguridad
    Protected _KeyAcuerdoCorp As String
    Protected _User As String
    Protected _Password As String
    Protected _Tipo As Type

    Public ReadOnly Property User() As String
        Get
            Return _User
        End Get

    End Property

    Public ReadOnly Property Password() As String
        Get
            Return _Password
        End Get

    End Property

    Public Sub New(ByVal pCodAplicacion As String)
        Inicializar_Cuenta_FTP(pCodAplicacion)
    End Sub


    Protected Sub Inicializar_Cuenta_FTP(ByVal pCodAplicacion As String)

        Try
            If pCodAplicacion = "1" Then 'USRSIOP
                _KeyAcuerdoCorp = ConfigurationManager.AppSettings("SERV_TIMFTP1").ToString()
            ElseIf pCodAplicacion = "2" Then 'USRCONC
                _KeyAcuerdoCorp = ConfigurationManager.AppSettings("SERV_TIMFTP1_CONC").ToString()
            Else 'default
                _KeyAcuerdoCorp = ConfigurationManager.AppSettings("SERV_TIMFTP1").ToString()
            End If

            Dim objUser = CreateObject("Seguridad_Test_UTL.clsSeguridad")
            _User = objUser.Usuario(_KeyAcuerdoCorp)
            _Password = objUser.Password(_KeyAcuerdoCorp)
            objUser = Nothing

        Catch ex As Exception
            Throw New ApplicationException("Error al leer los Parámetros de Conexion al SERV_TIMFTP1")
        End Try

    End Sub

End Class
