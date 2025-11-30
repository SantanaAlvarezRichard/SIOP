Imports Microsoft.VisualBasic
Imports System.Web.Configuration


Public Class SIOPconfig
    Public Shared Sub SiopListItem(ByVal eKey As Claro.SIOP.Common.Comunes.SiopConfig, ByRef ddl As DropDownList)
        Dim valor As String = key(eKey)
        Dim pares() As String = valor.Split(";")

        Dim ic As New List(Of ListItem)
        For Each par As String In pares
            Dim elemento() As String = par.Split(",")
            ic.Add(New ListItem(elemento(0), elemento(1)))
        Next

        ddl.Items.Clear()
        For Each li As ListItem In ic
            ddl.Items.Add(li)
        Next
        ddl.DataBind()
    End Sub
    Public Shared Function key(ByVal eKey As Claro.SIOP.Common.Comunes.SiopConfig) As String
        Dim k As String = eKey.ToString
        Dim value As String = String.Empty
        Dim config As System.Configuration.Configuration = WebConfigurationManager.OpenWebConfiguration("~")
        Dim AppSeetings As AppSettingsSection = TryCast(config.GetSection("SIOPconfig"), AppSettingsSection)
        Dim AppSeetingsCollection As KeyValueConfigurationCollection = AppSeetings.Settings

        For Each clave As KeyValueConfigurationElement In AppSeetingsCollection
            If clave.Key.ToString.Equals(k) Then
                Return clave.Value
            End If
        Next
        Throw New Exception("No existe key")
    End Function
End Class
