Imports System '
Imports System.Web
Imports System.Web.SessionState
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.Diagnostics.Contracts

Partial Class Paginas_Prebilling_wfrmBuscarMotivoActivacion
    Inherits System.Web.UI.Page

    
#Region "Atributos"
    Private Ls_ConsultaLdi As List(Of clbePrebilling) = Nothing
    Protected WithEvents chkMarcar As System.Web.UI.HtmlControls.HtmlInputCheckBox
    Private Ls_SessionCargada As List(Of clbePrebilling) = Nothing
    Private marcadoAutomatico As Boolean = False
    Private comparador As String = String.Empty
    Private datosenvio As String = String.Empty
    Private Posicion As Integer = 0
#End Region

#Region "Eventos"
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If (Session("codUsuario") Is Nothing) Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If Not Page.IsPostBack Then
            Call Me.Consultar()
        Else
            Dim accion As String = hidAccion.Value
            hidAccion.Value = ""
            Select Case accion
                Case "A"
                    aceptar()
                Case "C"
                    Cerrar()
            End Select
        End If
    End Sub
    Private Sub dgLista_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgLista.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim hidMotivoId As Label = CType(e.Item.FindControl("hidMotivoId"), Label)
            Dim lblOpcion As Label = CType(e.Item.FindControl("lblMarcar"), Label)
            Dim chkId As String = "chkMarcar_{0}"
            chkId = String.Format(chkId, hidMotivoId.Text)

            comparador = hidMotivoId.Text

            If Not Ls_SessionCargada.Exists(AddressOf Existe_Fila) Then
                lblOpcion.Text = String.Format("<input type=checkbox id='{0}' name='{0}' value='{1}' onclick='seleccionarItem(this);'>", chkId, hidMotivoId.Text)
            Else
                lblOpcion.Text = String.Format("<input checked type=checkbox id='{0}' name='{0}' value='{1}' onclick='seleccionarItem(this);'>", chkId, hidMotivoId.Text)
            End If
        End If
    End Sub
#End Region

#Region "Privados"

#Region "Function"

    Private Function Existe_Fila(ByVal Rpt As clbePrebilling) As Boolean

        Dim lResult As Boolean = False
        If Rpt Is Nothing Then
            Return lResult
        End If

        If String.Compare(Rpt.CODIGO, comparador) = 0 Then
            lResult = True
        End If

        Return lResult

    End Function

#End Region

#Region "Sub"
    Private Sub CargarSession()

        Ls_SessionCargada = New List(Of clbePrebilling)
        Ls_SessionCargada = Session("motivo")

        If Ls_SessionCargada Is Nothing Then Ls_SessionCargada = New List(Of clbePrebilling)
    End Sub
    Sub Consultar()

        Entidad.Prebilling = New clbePrebilling
        Negocio.Prebilling = New clbcPrebilling
        Ls_ConsultaLdi = New List(Of clbePrebilling)
        Ls_ConsultaLdi = Negocio.Prebilling.ListaMotivo(Entidad.Prebilling)

        Call Me.CargarSession()

        dgLista.DataSource = Ls_ConsultaLdi
        dgLista.DataBind()

        If Ls_ConsultaLdi.Count > 0 Then
            lblMensaje.Text = String.Format("Se encontraron {0} filas.", Ls_ConsultaLdi.Count)
        Else
            lblMensaje.Text = "No se encontraron Motivos"
        End If
    End Sub
    Sub aceptar()

        Dim itemGrid As DataGridItem
        Dim salida As String = ""
        Ls_SessionCargada = New List(Of clbePrebilling)
        For Each itemGrid In dgLista.Items
            If itemGrid.ItemType = ListItemType.Item Or itemGrid.ItemType = ListItemType.AlternatingItem Then
                Dim hidMotivoId As Label = CType(itemGrid.FindControl("hidMotivoId"), Label)
                Dim lblMotivoDes As Label = CType(itemGrid.FindControl("lblMotivoDes"), Label)
                Dim opcion As String = Request.Form("chkMarcar_" + hidMotivoId.Text)
                If opcion <> "" Then
                    Entidad.Prebilling = New clbePrebilling
                    Entidad.Prebilling.CODIGO = hidMotivoId.Text
                    Entidad.Prebilling.DESCRIPCION = lblMotivoDes.Text
                    Ls_SessionCargada.Add(Entidad.Prebilling)
                End If
            End If
        Next

        If dgLista.Items.Count = Ls_SessionCargada.Count Then
            Session("todos_motivo") = "0"
        Else
            Session("todos_motivo") = String.Empty
        End If

        Session("motivo") = Ls_SessionCargada
        hidAccion.Value = "OK_CLOSE"
    End Sub
    Private Sub Cerrar()
        Dim ls_Script As New System.Text.StringBuilder(100)
        ls_Script.Append("<script language='javascript'>")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("window.opener.__doPostBack('btnMostrarActivacion','')")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("window.close();")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("</script>")
        Response.Write(ls_Script.ToString)
        Response.End()
    End Sub
    
#End Region

#End Region



End Class
