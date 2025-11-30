
Partial Class redirect
    Inherits System.Web.UI.Page
    Private utils As Utils
    Private webBase As WebBase

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        webBase = New WebBase
        Dim utils = New Utils
        If Not webBase.validateSession() Then Exit Sub
        If Not Page.IsPostBack Then
            'Dim sUrl As String = ConfigurationManager.AppSettings("RutaSite")
            Select Case CStr(Request.QueryString("action"))
                Case "I" 'inicio                    
                    'Response.Write(utils.printScript(String.Concat("window.top.location.href = '", sUrl, "/Default.aspx';")))
                    'Response.End()
                    Response.Redirect("~/Default.aspx")
                Case "C" ' cerrar
                    utils = New Utils
                    FormsAuthentication.SignOut()
                    utils.LimpiarSessiones()
                    'Response.Write(utils.printScript(String.Concat("window.top.location.href = '", sUrl, "/sessionOut.aspx';")))
                    Response.Redirect("~/sessionOut.aspx")
            End Select
        End If
    End Sub
End Class
