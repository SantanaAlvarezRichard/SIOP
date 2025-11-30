Imports System.Web.UI.WebControls

Public Class Paginacion

    Public Shared Sub Paginacion_Botones(ByVal _GridView As GridView, ByVal _CommandName As String)

        If _GridView Is Nothing OrElse String.IsNullOrEmpty(_CommandName) Then
            Return
        End If

        Dim _PagerRow As GridViewRow = _GridView.BottomPagerRow

        Select Case _CommandName
            Case "First"
                _GridView.PageIndex = 0
            Case "Previous"
                If _GridView.PageIndex = 0 Then Return
                _GridView.PageIndex -= 1
            Case "Next"
                If _GridView.PageIndex = _GridView.PageCount Then Return
                _GridView.PageIndex += 1
            Case "Last"
                _GridView.PageIndex = _GridView.PageCount
            Case "Ir"
                Dim _txtIr As TextBox = Nothing
                Dim _Val As Int32 = 0
                _txtIr = _PagerRow.FindControl("txtIr")
                If Not IsNumeric(_txtIr.Text) Then
                    Return
                Else
                    _Val = _txtIr.Text
                    If Not (_Val > 0 AndAlso _Val <= _GridView.PageCount) Then
                        Return
                    Else
                        _GridView.PageIndex = _Val - 1
                    End If
                End If
        End Select

    End Sub

    Public Shared Sub Paginacion_Descripcion(ByRef _GridView As GridView, ByRef _Pager As GridViewRow, ByVal _Lista As Object)

        If _Lista Is Nothing Then
            Return
        End If

        Dim _PageSize As Integer = _GridView.PageSize
        Dim _lblNroPagina As Label = Nothing
        Dim _lblTotalPagina As Label = Nothing
        Dim _lblItemInicio As Label = Nothing
        Dim _lblItemFinal As Label = Nothing
        Dim _lblItemTotal As Label = Nothing
        Dim _txtIr As TextBox = Nothing

        Dim TotalItems As Int32 = 0
        Dim TotalPaginas As Int32 = 0
        Dim NroPagina As Int32 = 0
        Dim ItemInicio As Int32 = 0
        Dim ItemFinal As Int32 = 0

        TotalItems = _Lista.Count
        TotalPaginas = TotalItems \ _PageSize + IIf(TotalItems Mod _PageSize = 0, 0, 1)
        NroPagina = _GridView.PageIndex + 1
        ItemInicio = IIf(NroPagina = 1, 1, (NroPagina - 1) * _PageSize + 1)
        ItemFinal = IIf(NroPagina <> TotalPaginas, ItemInicio + (_PageSize - 1), TotalItems)

        _lblNroPagina = _Pager.FindControl("lblNroPagina")
        _lblTotalPagina = _Pager.FindControl("lblTotalPagina")
        _lblItemInicio = _Pager.FindControl("lblItemInicio")
        _lblItemFinal = _Pager.FindControl("lblItemFinal")
        _lblItemTotal = _Pager.FindControl("lblItemTotal")
        _txtIr = _Pager.FindControl("txtIr")

        _lblNroPagina.Text = NroPagina
        _lblTotalPagina.Text = TotalPaginas
        _lblItemTotal.Text = TotalItems
        _lblItemInicio.Text = ItemInicio
        _lblItemFinal.Text = ItemFinal
        _txtIr.MaxLength = Len(CStr(TotalPaginas))
        _txtIr.Width = Int((_txtIr.MaxLength) * 10 * 1.5)

    End Sub

End Class
