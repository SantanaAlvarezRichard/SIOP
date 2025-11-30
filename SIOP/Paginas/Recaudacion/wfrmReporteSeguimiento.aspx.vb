Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmReporteSeguimiento
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmReporteSeguimiento))
    Private tipoExec As Integer = 0
    Private datoGrilla As clbeReporteSeguimiento

#End Region

#Region "--- LLENAR COMBOS ---"
    Private Sub ComboEstado(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcReporteSeguimiento()
            Dim lista As List(Of clbeEstado) = objNeg.ListaEstados()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pIdEstado"
                    .DataTextField = "pDescripEstado"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Estado.")
        End Try
    End Sub
#End Region

#Region "--- FUNCIONES ---"
    Private Function GetLista(ByVal _accion As Integer, ByVal _fechaInicio As String, ByVal _fechaFin As String, ByVal _idEstado As String) As List(Of clbeReporteSeguimiento)
        Dim objInput As New clbeReporteSeguimiento()
        Dim objLista As New clbcReporteSeguimiento()
        Dim lista As List(Of clbeReporteSeguimiento) = Nothing

        _idEstado = IIf(_idEstado <> "", _idEstado, 0)

        If _accion <> 0 Then
            objInput.pFechaInicio = _fechaInicio
            objInput.pFechaFin = _fechaFin
            objInput.pEstadoID = Integer.Parse(_idEstado)
        End If

        Try
            lista = objLista.BusquedaSeguimiento(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error al listar Seguimiento de Conciliacion: ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Seguimiento de Conciliacion.")
        End Try

        Return lista
    End Function

    Private Function GetDatosGrilla(ByVal sender As Object) As clbeReporteSeguimiento
        Dim datosGrilla As New clbeReporteSeguimiento

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaSeguimiento_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaSeguimiento_v1
                datosGrilla.pLote = .DataKeys(fila).Values("pLote").ToString()
                datosGrilla.pCodigoReproceso = .DataKeys(fila).Values("pCodigoReproceso").ToString()
                datosGrilla.pEntidadID = .DataKeys(fila).Values("pEntidadID").ToString()
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error al obtener datos de la grilla: ", ex.ToString()))
            Utils.mensaje(Me, "Error al obtener datos de la grilla.")
        End Try

        Return datosGrilla
    End Function
#End Region

#Region "--- METODOS GENERALES ---"
    Private Sub Inicializar()
        Call ComboEstado(Me.ddlEstado_v1)
        Me.txtFechaInicio_v1.Text = Format(Date.Now, "dd/MM/yyyy")
        Me.txtFechaFin_v1.Text = Format(Date.Now, "dd/MM/yyyy")
        LLenarGrilla(1)
    End Sub

    Private Sub LLenarGrilla(pId As Integer)
        With Me.gvListaSeguimiento_v1
            .DataSource = GetLista(pId, Me.txtFechaInicio_v1.Text, Me.txtFechaFin_v1.Text, Me.ddlEstado_v1.SelectedValue)
            .DataBind()

        End With
    End Sub

    Private Sub LlenarGrillaDetalle(ByVal pDatoGrilla As clbeReporteSeguimiento)
        Dim objInput As New clbeReporteSeguimiento()
        Dim objLista As New clbcReporteSeguimiento()
        Dim lista As List(Of clbeReporteSeguimientoDet) = Nothing

        objInput.pLote = pDatoGrilla.pLote
        objInput.pCodigoReproceso = pDatoGrilla.pCodigoReproceso
        objInput.pEntidadID = txtEntidad.Value

        Try
            lista = objLista.BusquedaSeguimientoDetalle(objInput)
            With Me.gvListaSeguimientoDet_v1
                .DataSource = lista
                .DataBind()
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Error al listar Seguimiento Detalle : ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Seguimiento Detalle de Conciliacion.")
        End Try
    End Sub
#End Region

#Region "--- EVENTOS ---"
    Protected Sub imgBtnVer_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Me.MultiView1.ActiveViewIndex = 1

        datoGrilla = GetDatosGrilla(sender)
        txtLote.Value = datoGrilla.pLote
        txtCodReproceso.Value = datoGrilla.pCodigoReproceso
        txtEntidad.Value = datoGrilla.pEntidadID

        LlenarGrillaDetalle(datoGrilla)

    End Sub
#End Region


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Call Inicializar()
        End If
    End Sub

    Protected Sub btnBuscar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar_v1.Click
        Dim fechaInicio As String = Me.txtFechaInicio_v1.Text
        Dim fechaFin As String = Me.txtFechaFin_v1.Text()
        tipoExec = 1
        If fechaInicio <> "" Or fechaFin <> "" Then
            Dim pListFechaInicio() As String = fechaInicio.Split("/")
            Dim pListFechaFin() As String = fechaFin.Split("/")
            Dim pFechaInicioT As String = pListFechaInicio(2) + pListFechaInicio(1) + pListFechaInicio(0)
            Dim pFechaFinT As String = pListFechaFin(2) + pListFechaFin(1) + pListFechaFin(0)

            If Integer.Parse(pFechaInicioT) <= Integer.Parse(pFechaFinT) Then
                Me.gvListaSeguimientoDet_v1.PageIndex = 0
                Me.gvListaSeguimiento_v1.PageIndex = 0
                Call LLenarGrilla(1)
            Else
                SIOP.Utils.mensaje(Me, "Ingrese un rango de fecha válida.")
            End If

        Else
            Me.txtFechaInicio_v1.Focus()
            SIOP.Utils.mensaje(Me, "Ingrese un rango de fecha.")
        End If

    End Sub

    Protected Sub ddlEstado_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEstado_v1.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ButtonCerrar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonCerrar.Click
        Me.gvListaSeguimientoDet_v1.PageIndex = 0
        Me.MultiView1.ActiveViewIndex = 0
    End Sub
#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaSeguimiento_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaSeguimiento_v1.PageCount) Then
                Me.gvListaSeguimiento_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaSeguimiento_v1.PageIndex = iNumPag - 0
            End If

            Call LLenarGrilla(1)
        End If
    End Sub

    Private Sub gvListaEntRec_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaSeguimiento_v1.PageIndexChanging
        Try
            Me.gvListaSeguimiento_v1.PageIndex = e.NewPageIndex
            Call LLenarGrilla(1)
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gvListaSeguimiento_v1_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaSeguimiento_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaSeguimiento_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvListaSeguimiento_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvListaSeguimiento_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaSeguimiento_v1.PageIndex + 1
        End If
    End Sub

    Protected Sub GoPage_consultaDet(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaSeguimientoDet_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaSeguimientoDet_v1.PageCount) Then
                Me.gvListaSeguimientoDet_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaSeguimientoDet_v1.PageIndex = iNumPag - 0
            End If
            datoGrilla = New clbeReporteSeguimiento
            datoGrilla.pLote = Me.txtLote.Value
            datoGrilla.pCodigoReproceso = Me.txtCodReproceso.Value.ToString()

            LlenarGrillaDetalle(datoGrilla)
        End If
    End Sub

    Private Sub gvListaSegDet_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaSeguimientoDet_v1.PageIndexChanging
        Try
            Me.gvListaSeguimientoDet_v1.PageIndex = e.NewPageIndex
            datoGrilla = New clbeReporteSeguimiento
            datoGrilla.pLote = Me.txtLote.Value
            datoGrilla.pCodigoReproceso = Me.txtCodReproceso.Value.ToString()
            LlenarGrillaDetalle(datoGrilla)
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gvListaSeguimientoDet_v1_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaSeguimientoDet_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaSeguimientoDet_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consultaDet")
            _totalPaginas.Text = Me.gvListaSeguimientoDet_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consultaDet")

            For i As Integer = 1 To CInt(Me.gvListaSeguimientoDet_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaSeguimientoDet_v1.PageIndex + 1
        End If
    End Sub
#End Region
End Class