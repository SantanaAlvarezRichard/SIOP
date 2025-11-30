Imports System.Web.UI
Imports Claro.PDV.Common
Public Class Ajax
#Region "Publicos"
    Public Shared Sub lanzaScript(ByRef page As Page, ByVal Script As String, Optional ByVal key As String = "key", Optional ByVal tag As Boolean = True)
        Dim oAjaxValores As AjaxValores = AjaxValores.obtiene(page)
        With oAjaxValores
            .Page = page
            .Key = key
            .Script = Script
            .Tag = tag
        End With
        AjaxValores.guarda(page, oAjaxValores)
    End Sub
    Public Shared Sub lanzaScript(ByVal oControl As System.Web.UI.Control, ByVal type As System.Type, ByVal key As String, ByVal Script As String, Optional ByVal tag As Boolean = True)
        ScriptManager.RegisterClientScriptBlock(oControl, type, key, Script, tag)
    End Sub
    Public Shared Sub Ejecutar(ByRef page As Page)
        Dim oAjaxValores As AjaxValores = AjaxValores.obtiene(page)
        With oAjaxValores
            If .Page IsNot Nothing Then
                ScriptManager.RegisterClientScriptBlock(page, .Page.GetType, .Key, .Script, .Tag)
                AjaxValores.limpia(page)
            End If
        End With
    End Sub
    Public Shared Sub alert(ByVal page As Page, ByVal mensaje As String)
        lanzaScript(page, "alert('" & mensaje & "')")
    End Sub
#End Region
End Class
Public Class noAjax
    Public Shared Sub lanzaScript(ByVal page As Page, ByVal Script As String, Optional ByVal tag As Boolean = True, Optional ByVal key As String = "key")
        Dim oAjaxValores As AjaxValores = AjaxValores.obtiene(page, False)
        With oAjaxValores
            .Page = page
            .Key = key
            .Script = Script
            .Tag = tag
        End With
        AjaxValores.guarda(page, oAjaxValores, False)
    End Sub
    Public Shared Sub alert(ByVal page As Page, ByVal mensaje As String)
        lanzaScript(page, "alert('" & mensaje & "')")
    End Sub
    Public Shared Sub Ejecutar(ByRef page As Page)
        Dim oAjaxValores As AjaxValores = AjaxValores.obtiene(page, False)
        Dim Script As String = String.Empty, script1 = String.Empty, script2 As String
        script2 = String.Empty
        With oAjaxValores
            If .Page IsNot Nothing Then
                If .Tag Then
                    script1 = "<script language='javascript'>"
                    script2 = "</script>"
                    Script = String.Concat(script1, .Script, script2)
                End If
                page.ClientScript.RegisterStartupScript(.Page.GetType, .Key, Script)
                AjaxValores.limpia(page, False)
            End If
        End With
    End Sub
End Class
Public Class AjaxValores
#Region "Constructores"
    Public Sub New()
    End Sub
    Public Sub New(ByVal page As System.Web.UI.Page, ByVal key As String, ByVal script As String, Optional ByVal tag As Boolean = True)
        Me.Page = page
        Me.Key = key
        Me.Script = script
        Me.Tag = tag
    End Sub
#End Region
#Region "Atributos"
    Private m_page As System.Web.UI.Page
    Private m_key As String = "key"
    Private m_script As List(Of String) = New List(Of String)
    Private m_tag As Boolean = True
#End Region
#Region "Propiedades"
    Public Property Page() As System.Web.UI.Page
        Get
            If Me.m_page IsNot Nothing Then
                Return Me.m_page
            Else
                Return Nothing
            End If
        End Get
        Set(ByVal value As System.Web.UI.Page)
            If Me.m_page Is Nothing Then
                Me.m_page = value
            End If
        End Set
    End Property
    Public Property Key() As String
        Get
            Return Me.m_key
        End Get
        Set(ByVal value As String)
            Me.m_key = value
        End Set
    End Property
    Public Property Tag() As Boolean
        Get
            Return Me.m_tag
        End Get
        Set(ByVal value As Boolean)
            Me.m_tag = value
        End Set
    End Property
    Public Property Script As String
        Get
            Return construye()
        End Get
        Set(ByVal value As String)
            Me.m_script.Add(value)
        End Set
    End Property
#End Region
#Region "Funciones"
#Region "Privados"
    Private Function construye() As String
        Dim strRetorno As String = String.Empty
        If Me.Tag Then
            For Each s As String In Me.m_script
                Dim strScript As String = String.Empty
                strScript = limpia(s)
                strRetorno = String.Concat(strRetorno, strScript)
            Next
        Else
            For Each s As String In Me.m_script
                Dim strFinal As String = String.Empty
                If s.EndsWith(">") Or s.EndsWith(";") Then
                    strFinal = String.Empty
                Else
                    strFinal = ";"
                End If
                strRetorno = String.Concat(strRetorno, s, strFinal)
            Next

        End If
        Return strRetorno
    End Function
    Private Function limpia(ByVal valor As String)
        Dim strRetorno As String = String.Empty
        Dim strScriptInicio As String = "<script"
        Dim strScriptFinal As String = "</script>"
        Dim strFinalTag As String = ">"
        Dim strFinalLinea As String = ";"

        If Me.Tag And Not valor.LastIndexOf(strScriptInicio).Equals(-1) Then
            Dim indexFinal As Integer = valor.IndexOf(strFinalTag)
            Dim indexInicial As Integer = valor.LastIndexOf(strScriptInicio)
            If indexFinal > indexInicial Then
                valor = valor.Remove(0, indexFinal - indexInicial + 1)
            End If
        ElseIf Me.Tag And Not valor.LastIndexOf(strScriptFinal).Equals(-1) Then
            Dim indexInicial As Integer = valor.LastIndexOf(strScriptFinal)
            valor = valor.Remove(indexInicial, strScriptFinal.Length)
        ElseIf Me.Tag And Not valor.EndsWith(strFinalLinea) Then
            valor = String.Concat(valor, strFinalLinea)
        Else
            Return valor
        End If
        strRetorno = limpia(valor)
        Return strRetorno
    End Function

    Private Shared Function sesion(Optional ByVal ajax As Boolean = True)

        If ajax Then
            'Return Common..Sesion.AJAXVALORES
            Return Claro.SIOP.Common.Comunes.Sesion.AJAXVALORES
        Else
            'Return Constantes.Sesion.NOAJAXVALORES
            Return Claro.SIOP.Common.Comunes.Sesion.NOAJAXVALORES
        End If
    End Function
#End Region
#Region "Públicos"
    Public Shared Function obtiene(ByRef page As Page, Optional ByVal ajax As Boolean = True) As AjaxValores
        Dim oAjaxValores As AjaxValores = page.Session(sesion(ajax))
        If oAjaxValores Is Nothing Then
            oAjaxValores = New AjaxValores
        End If
        Return oAjaxValores
    End Function
    Public Shared Sub guarda(ByRef page As Page, ByRef objeto As AjaxValores, Optional ByVal ajax As Boolean = True)
        If objeto Is Nothing Then
            objeto = New AjaxValores
        End If
        page.Session.Add(sesion(ajax), objeto)
    End Sub
    Public Shared Sub limpia(ByVal page As Page, Optional ByVal ajax As Boolean = True)
        page.Session.Add(sesion(ajax), Nothing)
    End Sub
#End Region
#End Region
End Class
