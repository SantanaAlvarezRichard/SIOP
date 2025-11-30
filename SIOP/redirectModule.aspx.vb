Imports AjaxControlToolkit
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Entidades
Imports log4net

Public Class redirectModule
    Inherits System.Web.UI.Page

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(redirectModule))

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If
        Dim formulario As String = Request.QueryString("form").ToString
        Dim strInvocacionDEAU As String = String.Empty
        strInvocacionDEAU = ConfigurationManager.AppSettings("strInvocacionDEAU")

            Dim rutaSiteModulo As String = ""
            Dim opciones As String = ""
            Dim url As String = ""
            Dim nombreModulo As String = ""

            Dim objPrincipal As New clbcParametro
            Dim objEntidad As New List(Of clbeParametro)

            objEntidad = objPrincipal.consultaPaginaModulo(formulario)

        log.InfoFormat("Link redirect:{0}", formulario)

        If Not objEntidad Is Nothing Then
            If objEntidad.Count > 0 Then
                nombreModulo = objEntidad.Item(0).nombre_modulo
                url = objEntidad.Item(0).url_modulo
            'Cadena aleatoria para log4net

            'Abre modulo
            If Not url.Equals("") Then

                url = String.Concat(url, "?cadLog=", Session("CadenaAleatoria"))

                rutaSiteModulo = ConfigurationManager.AppSettings(String.Concat("RutaSite", nombreModulo)).ToString()
                opciones = ConfigurationManager.AppSettings(String.Concat("opcionesPage", nombreModulo)).ToString()

                ScriptManager.RegisterClientScriptBlock(Me, GetType(System.Web.UI.Page), "w_open", String.Format("window.open({0},{1},{2},{3}).focus();", "'" & rutaSiteModulo & url & "'", "'" & nombreModulo & "'", "'" & opciones & "'", "true"), True)
            End If
        Else
            url = ""
            Dim strPagina As String = ConfigurationManager.AppSettings("strPaginaURL")
            Dim strPaginaID As String = ConfigurationManager.AppSettings("strPaginaID")
                Dim ArrPagina = strPaginaID.Split("|")
                Dim StrID As String = String.Empty

                For Each Item In ArrPagina
                    If (formulario.Contains(Item) = True) Then
                        StrID = Item
                        Exit For
                    End If
                Next

                If StrID = "DA" Then
                    strPagina = ConfigurationManager.AppSettings("strPaginaURL")
                    strPagina = strPagina & "?form=" & formulario & "&Usuario=" & Session("Login")
                    ScriptManager.RegisterClientScriptBlock(Me, GetType(System.Web.UI.Page), "DEAU", String.Format("window.open('{0}','{1}','{2}');", strPagina, "", "status=no,scrollbars=yes,menubar=yes,width=1000,height=640,top=2,left=0,resizable=yes,left=(screen.width/2)-(1000/2),top=(screen.height/2)-(640/2)"), True)
                Else
                    strPagina = ConfigurationManager.AppSettings("StrPaginaABASTURL")
                strPagina = strPagina & "?form=" & formulario & "&Usuario=" & Session("Login")
                ScriptManager.RegisterClientScriptBlock(Me, GetType(System.Web.UI.Page), "DEAU", String.Format("window.open('{0}','{1}','{2}');", strPagina, "", "status=no,scrollbars=yes,menubar=yes,width=1000,height=640,top=2,left=0,resizable=yes,left=(screen.width/2)-(1000/2),top=(screen.height/2)-(640/2)"), True)
            End If
                
        End If
        Else
            url = ""
            Dim strPagina As String = ConfigurationManager.AppSettings("strPaginaURL")
            Dim strPaginaID As String = ConfigurationManager.AppSettings("strPaginaID")
            Dim ArrPagina = strPagina.Split("|")

            For Each Item In ArrPagina
                If (formulario.Contains(Item) = True) Then
                    strPagina = strPagina & "?form=" & formulario & "&Usuario=" & Session("Login")
                    ScriptManager.RegisterClientScriptBlock(Me, GetType(System.Web.UI.Page), "DEAU", String.Format("window.open('{0}','{1}','{2}');", strPagina, "", "status=no,scrollbars=yes,menubar=yes,width=1000,height=640,top=2,left=0,resizable=yes,left=(screen.width/2)-(1000/2),top=(screen.height/2)-(640/2)"), True)
                    Return
                ElseIf (formulario.Contains(Item)) Then
                    strPagina = ConfigurationManager.AppSettings("StrPaginaABASTURL")
                    strPagina = strPagina & "?form" & formulario & "&Usuario=" & Session("Login")
                    ScriptManager.RegisterClientScriptBlock(Me, GetType(System.Web.UI.Page), "DEAU", String.Format("window.open('{0}','{1}','{2}');", strPagina, "", "status=no,scrollbars=yes,menubar=yes,width=1000,height=640,top=2,left=0,resizable=yes,left=(screen.width/2)-(1000/2),top=(screen.height/2)-(640/2)"), True)
                    Return
                End If
            Next
        End If
    End Sub
End Class