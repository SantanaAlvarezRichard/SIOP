Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Configuration
Imports System.Web.Configuration
Imports System.Collections.Specialized

Partial Class wfrmGenerarPrebilling
    Inherits System.Web.UI.Page

#Region "Atributos"

    Private utils As Utils
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmGenerarPrebilling))
    Private Ls_Servicios As List(Of clbePrebilling) = Nothing
    Private Ls_Occ As List(Of clbePrebilling) = Nothing
    Private Ls_Planes As List(Of clbePrebilling) = Nothing
    Private Ls_Campnaha As List(Of clbePrebilling) = Nothing
    Private Ls_CampnahaBus As List(Of clbePrebilling) = Nothing
    Private Ls_Tickler As List(Of clbePrebilling) = Nothing
    Private Ls_Motivo As List(Of clbePrebilling) = Nothing
    Private _Item As System.Web.UI.WebControls.ListItem = Nothing
    Private Ls_ciclo As List(Of clbePrebilling) = Nothing
    Private MsgScript As String = String.Empty
    Private webBase As WebBase = Nothing
    Private todoitems As String = String.Empty
#End Region

#Region "Eventos"
    Protected Sub Evento_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then Return
        utils = New Utils
        utils.LimpiarSessionesLocales()
    End Sub
    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            Call Me.Inicializar()
        Else
            Call Me.RecargarPagina()
        End If
    End Sub
#End Region

#Region "Metodos"
    Private Sub Limpiar()
        Session.Remove("todos_servicios")
        Session.Remove("todos_occ")
        Session.Remove("todos_planes")
        Session.Remove("todos_campanas")
        Session.Remove("todos_campanas_business")
        Session.Remove("todos_tickler")
        Session.Remove("todos_motivo")

        Session.Remove("servicios")
        Session.Remove("occ")
        Session.Remove("planes")
        Session.Remove("campanas")
        Session.Remove("campanas_business")
        Session.Remove("tickler")
        Session.Remove("motivo")

        With Me
            .lstServicios.Items.Clear()
            .lstOcc.Items.Clear()
            .lstPlanes.Items.Clear()
            .lstCampanha.Items.Clear()
            .lstCampanhaBus.Items.Clear()
            .lstTickler.Items.Clear()
            .lstMotivo.Items.Clear()
            .dllCiclo.SelectedValue = "01"
        End With

    End Sub
    Private Sub ValidarSession(ByVal nombre As String, ByVal objeto As Object)
        Session.Add(nombre, objeto)
    End Sub
    Private Sub ObtenerServicio()
        Ls_Servicios = New List(Of clbePrebilling)
        Ls_Servicios = Session.Item("servicios")
        todoitems = Session("todos_servicios")

        Call CargarListBox(Me.lstServicios, Ls_Servicios)
    End Sub
    Private Sub ObtenerOcc()
        Ls_Occ = New List(Of clbePrebilling)
        Ls_Occ = Session.Item("occ")
        todoitems = Session("todos_occ")

        Call CargarListBox(Me.lstOcc, Ls_Occ)
    End Sub
    Private Sub ObtenerPlanes()
        Ls_Planes = New List(Of clbePrebilling)
        Ls_Planes = Session.Item("planes")
        todoitems = Session("todos_planes")

        Call CargarListBox(Me.lstPlanes, Ls_Planes)
    End Sub
    Private Sub ObtenerCampanas()
        Ls_Campnaha = New List(Of clbePrebilling)
        Ls_Campnaha = Session.Item("campanas")
        todoitems = Session("todos_campanas")

        Call CargarListBox(Me.lstCampanha, Ls_Campnaha)
    End Sub
    Private Sub ObtenerCampanasBusiness()
        Ls_CampnahaBus = New List(Of clbePrebilling)
        Ls_CampnahaBus = Session.Item("campanas_business")
        todoitems = Session("todos_campanas_business")

        Call CargarListBox(Me.lstCampanhaBus, Ls_CampnahaBus)
    End Sub
    Private Sub ObtenerTickler()
        Ls_Tickler = New List(Of clbePrebilling)
        Ls_Tickler = Session.Item("tickler")
        todoitems = Session("todos_tickler")

        Call CargarListBox(Me.lstTickler, Ls_Tickler)
    End Sub
    Private Sub ObtenerMotivo()
        Ls_Motivo = New List(Of clbePrebilling)
        Ls_Motivo = Session.Item("motivo")
        todoitems = Session("todos_motivo")

        Call CargarListBox(Me.lstMotivo, Ls_Motivo)
    End Sub
    Private Sub CargarListBox(ByVal Lista As ListBox, ByVal Ls As List(Of clbePrebilling))
        If Lista IsNot Nothing AndAlso Lista.Items.Count <> 0 Then
            Lista.Items.Clear()
        End If

        If Ls Is Nothing OrElse Ls.Count = 0 Then
            Return
        End If

        If String.Compare(todoitems, "0") = 0 Then
            _Item = New ListItem
            _Item.Value = "00000"
            _Item.Text = "Todos"
            Lista.Items.Add(_Item)
            For Each Entidad.Prebilling In Ls
                _Item = New ListItem
                _Item.Value = Entidad.Prebilling.CODIGO
                _Item.Text = Entidad.Prebilling.DESCRIPCION
                _Item.Enabled = False
                Lista.Items.Add(_Item)
            Next
        Else
            For Each Entidad.Prebilling In Ls
                _Item = New ListItem
                _Item.Value = Entidad.Prebilling.CODIGO
                _Item.Text = Entidad.Prebilling.DESCRIPCION
                Lista.Items.Add(_Item)
            Next
        End If
    End Sub
    Private Sub RecargarPagina()
        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            __EVENTTARGET = String.Empty
        End If

        Select Case __EVENTTARGET
            Case "ctl00$MainContent$btnGenerar"
                Call Me.LLamarBotonGenerar()
            Case "ctl00$MainContent$btnLimpiar"
                Call Me.Limpiar()
            Case "btnMostrarServicio"
                If Session("servicios") Is DBNull.Value Then
                    Call Me.ValidarSession(nombre:="servicios", objeto:=Session)
                Else
                    Call Me.ObtenerServicio()
                End If
            Case "btnMostrarOcc"
                If Session("occ") Is DBNull.Value Then
                    Call Me.ValidarSession(nombre:="occ", objeto:=Session)
                Else
                    Call Me.ObtenerOcc()
                End If
            Case "btnMostrarPlanes"
                If Session("planes") Is DBNull.Value Then
                    Call Me.ValidarSession(nombre:="planes", objeto:=Session)
                Else
                    Call Me.ObtenerPlanes()
                End If
            Case "btnMostrarCampanas"
                If Session("campanas") Is DBNull.Value Then
                    Call Me.ValidarSession(nombre:="campanas", objeto:=Session)
                Else
                    Call Me.ObtenerCampanas()
                End If
            Case "btnMostrarCampanasBu"
                If Session("campanas_business") Is DBNull.Value Then
                    Call Me.ValidarSession(nombre:="campanas_business", objeto:=Session)
                Else
                    Call Me.ObtenerCampanasBusiness()
                End If
            Case "btnMostrarTickler"
                If Session("tickler") Is DBNull.Value Then
                    Call Me.ValidarSession(nombre:="tickler", objeto:=Session)
                Else
                    Call Me.ObtenerTickler()
                End If
            Case "btnMostrarActivacion"
                If Session("motivo") Is DBNull.Value Then
                    Call Me.ValidarSession(nombre:="motivo", objeto:=Session)
                Else
                    Call Me.ObtenerMotivo()
                End If
        End Select
    End Sub
    Private Sub Inicializar()
        Entidad.Prebilling = New clbePrebilling
        Negocio.Prebilling = New clbcPrebilling

        Ls_ciclo = Negocio.Prebilling.ListaCiclo(Entidad.Prebilling)
        If Ls_ciclo IsNot Nothing Then Ls_ciclo = Ls_ciclo.FindAll(AddressOf FindAll_FiltrarCiclo)

        Me.dllCiclo.DataSource = Ls_ciclo
        Me.dllCiclo.DataBind()
    End Sub
    Private Sub LLamarBotonGenerar()
        If String.Compare(Me.hddValidacion.Value, "0") <> 0 Then Return
        Call Me.Generar()
    End Sub
    Private Sub Generar()
        Dim vTelefono, vMonto, vciclo As String
        utils = New Utils
        Entidad.Prebilling = New clbePrebilling
        Negocio.Prebilling = New clbcPrebilling

        Entidad.Prebilling.CICLO = Me.dllCiclo.SelectedValue
        Entidad.Prebilling.SERVICIOS = ObtenerDato(Me.lstServicios)
        Entidad.Prebilling.OCC = ObtenerDato(Me.lstOcc)
        Entidad.Prebilling.PLANES = ObtenerDato(Me.lstPlanes)
        Entidad.Prebilling.CAMPANAS = ObtenerDato(Me.lstCampanha)
        Entidad.Prebilling.CAMPANASBU = ObtenerDato(Me.lstCampanhaBus)
        Entidad.Prebilling.TICKLER = ObtenerDato(Me.lstTickler)
        Entidad.Prebilling.MOTIVO = ObtenerDato(Me.lstMotivo)
        Entidad.Prebilling.PORCENTAJE = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.PorcPrebilling)
        Entidad.Prebilling.cadenaLog4Net = "Ciclo: " + Entidad.Prebilling.CICLO + _
                                           " Servicios: " + Entidad.Prebilling.SERVICIOS + _
                                           " Occ: " + Entidad.Prebilling.OCC + _
                                           " Planes: " + Entidad.Prebilling.PLANES + _
                                           " Campañas Consumer: " + Entidad.Prebilling.CAMPANAS + _
                                           " Campañas Business: " + Entidad.Prebilling.CAMPANASBU + _
                                           " Tickler: " + Entidad.Prebilling.TICKLER + _
                                           " Motivo de Activacion: " + Entidad.Prebilling.MOTIVO + _
                                           " Porcentaje: " + Entidad.Prebilling.PORCENTAJE

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Generar Muestra Prebilling: Negocio.Prebilling.InsertarDatos()")))
        vciclo = Entidad.Prebilling.CICLO
        Entidad.Prebilling = Negocio.Prebilling.InsertarDatos(Entidad.Prebilling)
        If String.Compare(Entidad.Prebilling.MSG, "OK") <> 0 Then
            MsgScript = String.Format("alert('{0}');", "Error : No se grabo")
        Else
            Call Me.Limpiar()
            MsgScript = String.Format("alert('{0}');", "Se grabo correctamente")
        End If
        ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alertaerror", MsgScript, True)

        vTelefono = String.Empty
        vMonto = String.Empty        
        webBase = New WebBase
        webBase.registrarAuditoria("AuditTransGenPreb", "Se genero muestra Pre-billing: CICLO: " & vciclo, vTelefono, vMonto)
    End Sub
#End Region

#Region "Funciones"
    Private Function ObtenerDato(ByVal Lista As ListBox) As String
        Dim lResult As String = String.Empty
        Dim contador As Integer = 0

        For Each i As ListItem In Lista.Items
            If i.Value = "00000" AndAlso i.Text = "Todos" Then
                lResult = "Todos"
                GoTo Salir
            End If
        Next

        For Each i As ListItem In Lista.Items
            contador += 1
            If contador <> Lista.Items.Count Then
                lResult &= String.Concat(i.Value, ",")
            Else
                lResult &= i.Value
            End If
        Next
Salir:
        Return lResult
    End Function
    Private Function FindAll_FiltrarCiclo(ByVal Rpt As clbePrebilling) As Boolean
        Dim lResult As Boolean = False
        If Rpt Is Nothing Then
            Return lResult
        End If

        If Not (Rpt.CICLO = "96" OrElse Rpt.CICLO = "97" OrElse Rpt.CICLO = "98") Then
            lResult = True
        End If

        Return lResult
    End Function
#End Region

End Class
