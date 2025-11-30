Imports Claro.SIOP.Entidades

Public Class MultiCheckComboVB
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Public WriteOnly Property WidthCheckListBox As Integer
        Set(ByVal value As Integer)
            chkList.Width = value
            Panel111.Width = value + 20
        End Set

    End Property


    Public Property Width As Integer
        Set(ByVal value As Integer)
            txtCombo.Width = value
        End Set
        Get
            Return Convert.ToInt32(txtCombo.Width.Value)
        End Get
    End Property

    Public WriteOnly Property Enabled As Boolean
        Set(ByVal value As Boolean)
            txtCombo.Enabled = value
        End Set

    End Property

    Public Property fontSizeCheckBoxList As FontUnit
        Set(ByVal value As FontUnit)
            chkList.Font.Size = value
        End Set
        Get
            Return chkList.Font.Size
        End Get
    End Property

    Public WriteOnly Property fontSizeTextBox As FontUnit
        Set(ByVal value As FontUnit)
            txtCombo.Font.Size = value
        End Set

    End Property

    Public Sub AddItems(ByVal array As ArrayList)
        For i As Integer = 0 To array.Count - 1
            chkList.Items.Add(array(i).ToString)
        Next i

    End Sub

    Public Sub AddItems(ByVal lista As List(Of clbeInOut))
        If lista.Count > 0 Then
            With chkList
                .DataSource = lista
                .DataValueField = "EntidadId"
                .DataTextField = "EntidadNombre"
                .DataBind()
            End With
        End If
        With chkList
            .Items.Insert(0, New ListItem(":. Todos :.", ""))
        End With

    End Sub

    Public Sub unselectAllItems()
        For i As Integer = 0 To i < chkList.Items.Count - 1
            chkList.Items(i).Selected = False
        Next i
    End Sub

    Public Sub ClearAll()
        txtCombo.Text = ""
        chkList.Items.Clear()
    End Sub

    Public Property Text() As String
        Set(ByVal value As String)
            txtCombo.Text = value
        End Set
        Get
            Return hidVal.Value
        End Get
    End Property

    Public Property Description() As String
        Set(ByVal value As String)
            txtCombo.Text = value
        End Set
        Get
            Return txtCombo.Text
        End Get
    End Property

End Class