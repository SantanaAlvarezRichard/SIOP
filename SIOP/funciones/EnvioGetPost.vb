Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Text
Imports System.Net
Imports System.IO

Public Class EnvioGetPost

    Public Shared Function GetResponse_POST(ByVal urlBase As String, ByVal postData As Dictionary(Of String, String)) As String
        Dim FirstParam As Boolean = True
        Dim Parametros As New StringBuilder()


        For Each param As KeyValuePair(Of String, String) In postData
            Parametros.Append(If(FirstParam, "?", "&"))
            Parametros.Append(param.Key + "" & System.Web.HttpUtility.UrlEncode(param.Value))
        Next

        Dim wr As System.Net.WebRequest = DirectCast(WebRequest.Create(urlBase), HttpWebRequest)
        'Dim wr As WebRequest = CType(WebRequest.Create("http://localhost:43731/SIOP/Paginas/Cobillng/" & urlBase), HttpWebRequest)

        'wr.Credentials = CredentialCache.DefaultCredentials
        wr.Method = "POST"

        '--- codificamos ---

        Dim encoding As New System.Text.ASCIIEncoding()
        Dim byte1 As Byte() = encoding.GetBytes(Parametros.ToString())
        wr.ContentType = "application/x-www-form-urlencoded"
        wr.ContentLength = byte1.Length

        '--- enviamos parametros

        Dim newStream As System.IO.Stream = wr.GetRequestStream()
        newStream.Write(byte1, 0, byte1.Length)
        newStream.Close()

        '--- obtener respuesta

        Dim response As WebResponse = wr.GetResponse()

        '--- stream con el contenido recibido del servidor

        newStream = response.GetResponseStream
        Dim reader As New StreamReader(newStream)

        '--- leemos el contenido

        Dim responseFromServer As String = reader.ReadToEnd()

        reader.Close()
        newStream.Close()
        response.Close()

        Return responseFromServer

    End Function

    Public Shared Function GetResponse_GET(ByVal urlBase As String, ByVal postData As Dictionary(Of String, String)) As String

        Dim FirstParam As Boolean = True
        Dim Parametros As New StringBuilder()

        For Each param As KeyValuePair(Of String, String) In postData
            Parametros.Append(If(FirstParam, "?", "&"))
            Parametros.Append(param.Key + "" & System.Web.HttpUtility.UrlEncode(param.Value))
        Next

        Dim UrlBaseWithParams As String = urlBase & Parametros.ToString()

        Dim wr As System.Net.WebRequest = DirectCast(WebRequest.Create(urlBase), HttpWebRequest)
        wr.Method = "GET"

        wr.ContentType = "application/x-www-form-urlencoded"

        Dim newStream As System.IO.Stream

        Dim response As WebResponse = wr.GetResponse()
        newStream = wr.GetRequestStream()

        Dim reader As StreamReader = New System.IO.StreamReader(newStream)

        Dim responseFromServer As String = reader.ReadToEnd()

        reader.Close()
        newStream.Close()
        response.Close()

        Return responseFromServer

    End Function

End Class
