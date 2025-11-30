Imports skmMenu
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Partial Class Site
    Inherits System.Web.UI.MasterPage
    Private webBase As WebBase

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ScriptManager.RegisterStartupScript(Me, Me.GetType, "x", "validaVentana('SIOP','" & ConfigurationManager.AppSettings("RutaSite") & "')", True)
        webBase = New WebBase
        If Not webBase.validateSession() Then Exit Sub
        If Not Page.IsPostBack Then
            Dim utils As New Utils
            Try
                Me.mostrarMenu()
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub mostrarMenu()
        Menu1.Items.AddRange(Session("Menu"))
        Menu1.CssClass = "menustyle"
        Menu1.DefaultCssClass = "menuitem"
        Menu1.DefaultMouseOverCssClass = "mouseover"
        Menu1.HighlightTopMenu = True
        Menu1.zIndex = 100
    End Sub

End Class

