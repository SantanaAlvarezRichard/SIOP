Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts

Partial Class PagerControl

    Inherits System.Web.UI.UserControl

#Region "--- Declaraciones ---"

    Public Grilla As GridView = Nothing
    Public Source As Object = Nothing
    Private LsItem As ListItem = Nothing
    Private IrPase As Boolean = False
    Public Event ChangePager As EventHandler
    Public Event InicializePager As EventHandler

#End Region

#Region "--- Funciones ---"

    Private Function ExisteItem(ByVal ddlCombo As DropDownList, ByVal Size As Integer) As Integer

        Dim lResult As Integer = 0
        If ddlCombo Is Nothing Then
            Return lResult
        End If

        For Each i As ListItem In ddlCombo.Items
            If Size = CInt(i.Value) Then
                Return Size
            End If
        Next

        lResult = CInt(ddlCombo.Items(0).Value)

        Return lResult

    End Function

#End Region

#Region "--- Eventos ---"

    Protected Sub Evento_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles _
                                      ddlPagerSize.SelectedIndexChanged, ddlPagina.SelectedIndexChanged

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        REM Lanzamos el evento Click para WebForm que contiene el Pager
        RaiseEvent ChangePager(Me, EventArgs.Empty)

        REM Verificamos que los datos necesarios no sean nothing
        If Grilla Is Nothing OrElse Source Is Nothing Then Return

        REM Verificamos el tipo de dropdownlist
        If sender Is ddlPagerSize Then
            Grilla.PageSize = Me.ddlPagerSize.SelectedValue
        Else
            Call Me.Botones(Grilla, "Pagina")
        End If

        REM Volvemos a cargar los datos
        Call Me.RecargarCargar()

        REM Referenciamos la descripcion del GridView
        'Call Me.DescriptionPager(Grilla, Source)

    End Sub

    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As ImageClickEventArgs) Handles _
                                btnFirst.Click, btnPrevious.Click, btnNext.Click, btnLast.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        REM Lanzamos el evento Click para WebForm que contiene el Pager
        RaiseEvent ChangePager(Me, EventArgs.Empty)

        REM Verificamos que los datos necesarios no sean nothing
        If Grilla Is Nothing OrElse Source Is Nothing Then Return

        REM Paginazación del GridView
        Call Me.Botones(Grilla, sender.CommandName)

        REM Volvemos a cargar los datos
        Call Me.RecargarCargar()

        REM Referenciamos la descripcion del GridView
        'Call Me.DescriptionPager(Grilla, Source)

    End Sub

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        REM Lanzamos el evento Inicializar para WebForm que contiene el Pager
        RaiseEvent InicializePager(Me, EventArgs.Empty)

    End Sub


#End Region

#Region "--- Metodos ---"

    Private Sub Ocultar(ByVal Operacion As Integer)

        If Operacion = 1 Then
            _btnFirst.Enabled = False
            _btnPrevious.Enabled = False
            _btnNext.Enabled = False
            _btnLast.Enabled = False
        ElseIf Operacion = 2 Then
            _btnFirst.Enabled = False
            _btnPrevious.Enabled = False
        ElseIf Operacion = 3 Then
            _btnNext.Enabled = False
            _btnLast.Enabled = False
        Else
            _btnFirst.Enabled = True
            _btnPrevious.Enabled = True
            _btnNext.Enabled = True
            _btnLast.Enabled = True
        End If

    End Sub

    Private Sub RecargarCargar()

        Grilla.DataSource = Source
        Grilla.DataBind()

    End Sub

    Private Sub Botones(ByVal _GridView As GridView, ByVal _CommandName As String)

        If _GridView Is Nothing OrElse String.IsNullOrEmpty(_CommandName) Then
            Return
        End If

        Select Case _CommandName
            Case "First"
                _GridView.PageIndex = 0
            Case "Previous"
                _GridView.PageIndex -= 1
            Case "Next"
                _GridView.PageIndex += 1
            Case "Last"
                _GridView.PageIndex = _GridView.PageCount
            Case "Pagina"
                _GridView.PageIndex = CInt(ddlPagina.SelectedValue) - 1
        End Select

    End Sub

    Private Sub Descripcion(ByRef _GridView As GridView, ByRef _Panel As Panel, ByVal _Lista As Object)

        If _Lista Is Nothing Then
            Return
        End If

        Dim _PageSize As Integer = _GridView.PageSize
        Dim _lblNroPagina As Label = Nothing
        Dim _lblTotalPagina As Label = Nothing
        Dim _lblItemInicio As Label = Nothing
        Dim _lblItemFinal As Label = Nothing
        Dim _lblItemTotal As Label = Nothing
        Dim _ddlPagina As DropDownList = Nothing
        Dim _ddlPagerSize As DropDownList = Nothing

        Dim TotalItems As Integer = 0
        Dim TotalPaginas As Integer = 0
        Dim NroPagina As Integer = 0
        Dim ItemInicio As Integer = 0
        Dim ItemFinal As Integer = 0

        TotalItems = _Lista.Count
        TotalPaginas = TotalItems \ _PageSize + IIf(TotalItems Mod _PageSize = 0, 0, 1)
        NroPagina = _GridView.PageIndex + 1
        ItemInicio = IIf(NroPagina = 1, 1, (NroPagina - 1) * _PageSize + 1)
        ItemFinal = IIf(NroPagina <> TotalPaginas, ItemInicio + (_PageSize - 1), TotalItems)

        _lblNroPagina = _Panel.FindControl("lblNroPagina")
        _lblTotalPagina = _Panel.FindControl("lblTotalPagina")
        _lblItemInicio = _Panel.FindControl("lblItemInicio")
        _lblItemFinal = _Panel.FindControl("lblItemFinal")
        _lblItemTotal = _Panel.FindControl("lblItemTotal")
        _ddlPagina = _Panel.FindControl("ddlPagina")
        _ddlPagerSize = _Panel.FindControl("ddlPagerSize")

        _lblNroPagina.Text = NroPagina
        _lblTotalPagina.Text = TotalPaginas
        _lblItemTotal.Text = TotalItems
        _lblItemInicio.Text = ItemInicio
        _lblItemFinal.Text = ItemFinal

        If TotalItems > 5 Then
            REM ------------------------------------
            _ddlPagina.Items.Clear()
            For i As Integer = 1 To TotalPaginas
                LsItem = New ListItem
                LsItem.Value = i
                _ddlPagina.Items.Add(LsItem)
            Next
            _ddlPagina.SelectedValue = NroPagina
            REM ------------------------------------
            _ddlPagerSize.Items.Clear()
            _ddlPagerSize.Items.Add(5)
            _ddlPagerSize.Items.Add(10)
            If TotalItems > 10 And TotalItems <= 15 Then
                _ddlPagerSize.Items.Add(15)
            ElseIf TotalItems > 15 And TotalItems <= 20 Then
                _ddlPagerSize.Items.Add(15)
                _ddlPagerSize.Items.Add(20)
            ElseIf TotalItems > 20 Then
                _ddlPagerSize.Items.Add(15)
                _ddlPagerSize.Items.Add(20)
                _ddlPagerSize.Items.Add(50)
            End If
            _ddlPagerSize.SelectedValue = ExisteItem(_ddlPagerSize, _GridView.PageSize)
            REM ------------------------------------
            Call Me.Ocultar(0)

            If TotalPaginas = 1 Then
                Call Me.Ocultar(1)
            Else
                If NroPagina = 1 Then
                    Call Me.Ocultar(2)
                ElseIf NroPagina = TotalPaginas Then
                    Call Me.Ocultar(3)
                End If
            End If
            'Page.Visible = Boolean.TrueString
            Me.Visible = True
        Else
            Me.Visible = False
            'Page.Visible = Boolean.FalseString
        End If
    End Sub

    Public Sub SourceData(ByRef _GridView As GridView, ByRef _OrigenDatos As Object)

        If _GridView Is Nothing OrElse _OrigenDatos Is Nothing Then
            Return
        End If

        Grilla = _GridView
        Source = _OrigenDatos

    End Sub

    Public Sub DescriptionPager(ByVal _GridView As GridView, ByVal _OrigenDatos As Object)

        If _GridView Is Nothing OrElse _OrigenDatos Is Nothing Then
            Me.Visible = False
            Return
        End If

        IrPase = Boolean.FalseString

        For Each row As GridViewRow In _GridView.Rows
            If row.RowType = DataControlRowType.DataRow Then
                IrPase = Boolean.TrueString
                GoTo Continuar
            End If
        Next

Continuar:
        If Not IrPase Then Return

        Call Me.Descripcion(_GridView, pnlPagBody, _OrigenDatos)

    End Sub

    Public Sub Inicialize(ByVal _GridView As GridView, ByVal _OrigenDatos As Object)

        If _GridView Is Nothing OrElse _OrigenDatos Is Nothing Then
            Me.Visible = False
        End If

    End Sub

#End Region

End Class