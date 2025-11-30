Imports System.Data.OleDb
Imports System.Web.Security
Imports Claro.SIOP.Common
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports skmMenu


Partial Class Inicio
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(Inicio))
    Private utils As Utils
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not Page.IsPostBack Then

            Dim webBase As New WebBase
            utils = New Utils
            Dim strResp As String = String.Empty
            Dim strValue As String = String.Empty
            Try
                strResp = webBase.LeeDatosUsuario(Request.ServerVariables("LOGON_USER"))
                strValue = utils.CadenaAleatoriaLog4Net(Session("CadenaAleatoria"))
                Session.Add("CadenaAleatoria", strValue)
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Usuario Logueado:" + Session("Login"))))
            Catch ex As Exception
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - webBase.LeeDatosUsuario()", "Error: ", ex)))
            End Try

            Select Case strResp
                Case "OK"
                    Me.lblUsuario.Text = Session("NombreUsuario")
                    Me.lblArea.Text = Session("Area")
                    Me.lblSaludo.Text = String.Concat(utils.Saludo(), ": ", Session("NombreUsuario"), " - ", Session("Area"))
                    Me.formarMenu()
                Case "KO-1" ' NO AUTORIZADO
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - webBase.LeeDatosUsuario()", "Error: Usuario no Autorizado")))
                    Response.Redirect(utils.noAutorizado())
                Case "KO-2" ' NO SE PUEDE LEER LOS DATOS
                    Dim Cad As String = "El servicio para leer datos del usuario no esta disponible temporalmente"
                    Me.lblSaludo.Text = Cad
                    Me.lblSaludo.Visible = True
                    Me.btnIngresar.Enabled = False
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - webBase.LeeDatosUsuario()", "Error: El servicio para leer datos del usuario no esta disponible temporalmente")))
                Case Else
                    Me.lblSaludo.Text = String.Concat("Error: LeeDatosUsuario(). ", strResp.ToString())
                    Me.lblSaludo.Visible = True
                    Me.btnIngresar.Enabled = False
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - webBase.LeeDatosUsuario()", "Error: ", strResp.ToString())))
            End Select
        End If
    End Sub
  
    Private Sub btnIngresar_Click(ByVal sender As System.Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnIngresar.Click
        If Request.QueryString("flag") = 1 Then
            Response.Redirect("Default.aspx")
        Else
            Response.Redirect("Inicio.htm")
        End If

    End Sub

    Private Sub formarMenu()

        Dim oarrmen As New ArrayList
        Dim codAplicacion As String = ConfigurationManager.AppSettings("CodAplicacion")
        Dim strUsuarioId As String = Session("codUsuario")
        Try
            Dim oSeguridad As New clbcSeguridadNegocios
            'Pintada de Log4Net
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - oSeguridad.ListaOpcionesUsuario(", strUsuarioId, codAplicacion, " )")))
            oarrmen = oSeguridad.ListaOpcionesUsuario(strUsuarioId, codAplicacion)

            If (Page.IsPostBack = False) Then
                Dim omenu As clbeWSMenu
                Dim i, j, k, q As Integer
                i = 0

                Dim collp As New skmMenu.MenuItemCollection
                Dim collh As New skmMenu.MenuItemCollection
                Dim colln As New skmMenu.MenuItemCollection
                Dim collb As New skmMenu.MenuItemCollection

                Dim dad As String
                Dim chl As String
                Dim contp As Integer

                contp = 0
                For i = 0 To oarrmen.Count - 1
                    omenu = CType(oarrmen(i), clbeWSMenu)
                    If (omenu.nivel = "2") Then
                        Dim padre As New skmMenu.MenuItem
                        dad = omenu.opcion
                        padre.Text = omenu.descripcion.ToString()
                        padre.ID = omenu.opcion
                        padre.Url = Page.ResolveUrl(omenu.pagina.ToString())
                        padre.Attributes.Add("pare", omenu.padre)
                        collp.Add(padre)
                    ElseIf (omenu.nivel = "3") Then
                        Dim hijo As New skmMenu.MenuItem
                        chl = omenu.opcion
                        hijo.Text = omenu.descripcion.ToString()
                        hijo.ID = omenu.opcion
                        hijo.Url = Page.ResolveUrl(omenu.pagina.ToString())
                        hijo.Attributes.Add("pare", omenu.padre)
                        collh.Add(hijo)

                    ElseIf (omenu.nivel = "4") Then
                        Dim nieto As New skmMenu.MenuItem
                        nieto.Text = omenu.descripcion.ToString()
                        nieto.Url = Page.ResolveUrl(omenu.pagina.ToString())
                        nieto.ID = omenu.opcion
                        nieto.Attributes.Add("pare", omenu.padre)
                        colln.Add(nieto)

                    ElseIf (omenu.nivel = "5") Then
                        Dim bisnieto As New skmMenu.MenuItem
                        bisnieto.Text = omenu.descripcion.ToString()
                        bisnieto.Url = Page.ResolveUrl(omenu.pagina.ToString())
                        bisnieto.ID = omenu.opcion
                        bisnieto.Attributes.Add("pare", omenu.padre)
                        log.Info("Agregando Nivel 4")
                        log.Info(bisnieto.ID & " - " & bisnieto.Text)
                        log.Info("Termino Nivel 4")
                        collb.Add(bisnieto)
                    End If
                Next
                For j = 0 To collp.Count - 1
                    If collp.Item(j).Attributes.Item("pare") = collp.Item(j).ID Then
                        For q = 0 To collh.Count - 1
                            If collh.Item(q).Attributes.Item("pare") = collp.Item(j).ID Then
                                For k = 0 To colln.Count - 1
                                    If colln.Item(k).Attributes.Item("pare") = collh.Item(q).ID Then

                                        For s = 0 To collb.Count - 1
                                            If collb.Item(s).Attributes.Item("pare") = colln.Item(k).ID Then
                                                colln.Item(k).SubItems.Add(collb.Item(s))
                                                log.Info("Formando Nivel 4 de Menu")
                                                log.Info(collb.Item(s).ID & " - " & collb.Item(s).Text)
                                                log.Info("Fin de nivel 4 de Menu")
                                            End If
                                        Next

                                        collh.Item(q).SubItems.Add(colln.Item(k))
                                    End If
                                Next
                                collp.Item(j).SubItems.Add(collh.Item(q))
                            End If
                        Next
                    End If
                Next
                Session.Add("Menu", collp)
            End If
        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - oSeguridad.ListaOpcionesUsuario(", strUsuarioId, codAplicacion, " )", "Error: ", ex)))
        End Try
     
    End Sub


End Class
