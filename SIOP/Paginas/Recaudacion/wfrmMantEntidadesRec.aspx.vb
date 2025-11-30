Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Net

Public Class wfrmMantEntidadesRec
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantEntidadesRec))
    Private CadReporte As StringBuilder = Nothing
    Private ip As String = Dns.GetHostEntry(My.Computer.Name).AddressList.FirstOrDefault(Function(i) i.AddressFamily = Sockets.AddressFamily.InterNetwork).ToString()
    Private hostname As String = Dns.GetHostName()

#End Region


#Region "--- LLENAR COMBOS ---"

    Private Sub ComboEstado(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcEstado()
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

    Private Function GetLista(ByVal _idEntidadRec As String, ByVal _nomnbLargo As String) As List(Of clbeEntidadRec)
        Dim objInput As New clbeEntidadRec()
        Dim objLista As New clbcEntidadRec()
        Dim lista As List(Of clbeEntidadRec) = Nothing

        objInput.pEntidadRecID = _idEntidadRec
        objInput.pDescripEntRec = _nomnbLargo
        objInput.pEstado = 0

        Try
            lista = objLista.BusquedaEntidadRec(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Entidades Recaudadoras.")
        End Try

        Return lista
    End Function

    Private Function GetCod() As String
        Dim objOut As New clbcEntidadRec()
        Return objOut.ObtenerCodigo().ToString()
    End Function

    Private Function GetDatos() As clbeEntidadRec
        Dim d As New clbeEntidadRec

        d.pEntidadRecID = Me.txtCodigo_v2.Text.Trim()
        d.pDescripEntRec = Me.txtNombreLargo_v2.Text.Trim.ToUpper()
        d.pCodBSCS = Me.txtCodigoBSCS_v2.Text.Trim.ToUpper()
        d.pCodSGA = Me.txtCodigoSGA_v2.Text.Trim.ToUpper()
        d.pCodSAP = Me.txtCodigoSAP_v2.Text.Trim()
        d.pCodOAC = Me.txtCodigoOAC_v2.Text.Trim()

        d.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()
        d.pUsuario = HttpContext.Current.Session("Login")
        Return d
    End Function

    Private Function GetDatosGrilla(ByVal sender As Object) As clbeEntidadRec
        Dim datosGrilla As New clbeEntidadRec

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaEntRec_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaEntRec_v1
                datosGrilla.pEntidadRecID = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pDescripEntRec = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pCodBSCS = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pCodSGA = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pCodSAP = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pCodOAC = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(6).ToString()
                datosGrilla.pUsuario = .DataKeys(fila).Values(9).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(10).ToString()
            End With
        Catch ex As Exception
            Utils.mensaje(Me, "Error al obtener datos de la grilla.")
        End Try

        Return datosGrilla
    End Function

    Private Function ValidarGuardar() As Boolean
        If (Me.txtCodigo_v2.Text.Length = 0) Then
            Utils.mensaje(Me, "Ingrese Código.")
            Me.txtCodigo_v2.Focus()
            Return False
        End If

        If (Me.ddlEstado_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Estado.")
            Me.ddlEstado_v2.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function GenerarExcel() As String
        Dim lResult As New StringBuilder
        Dim lista As List(Of clbeEntidadRec) = GetLista(Me.txtCodigo_v1.Text, Me.txtNombreLargo_v1.Text)

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE ENTIDADES RECAUDADORAS")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Fecha :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
            .Append(Now.ToShortDateString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='1' style='font-weight: bold; color:#00086E'>")
            .Append("Hora :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(Now.ToShortTimeString())
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("</TABLE>")

            .Append("<TABLE border='1px'>")

            .Append("<TR>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre Largo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >SGA</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >OAC</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >SAP</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Creación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Creación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaEntRec_v1
                For Each i As clbeEntidadRec In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripEntRec.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCodSGA.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pCodOAC.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pCodSAP.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pUsuario.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pFechaCre.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pUsuarioMod.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pFechaMod.ToString() & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & IIf(i.pEstado.ToString() = "1", "ACTIVO", "INACTIVO") & "</td>")
                    lResult.Append("</tr>")
                Next
            End With

            .Append("</TABLE>")
        End With

        Return lResult.ToString
    End Function

#End Region


#Region "--- METODOS GENERALES ---"

    Private Sub Inicializar()
        Me.txtCodigo_v1.Focus()
        Call ComboEstado(Me.ddlEstado_v2)
        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub LLenarGrilla()
        With Me.gvListaEntRec_v1
            .DataSource = GetLista(Me.txtCodigo_v1.Text, Me.txtNombreLargo_v1.Text)
            .DataBind()

            Dim chkbox As CheckBox
            Dim estado As Int32

            For i As Integer = 0 To .Rows.Count - 1
                estado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                chkbox = .Rows(i).Cells(9).FindControl("chk")
                If (estado = 0) Then
                    chkbox.Checked = False
                Else
                    chkbox.Checked = True
                End If
            Next
        End With
    End Sub

    Private Sub Limpiar_v1()
        Me.txtCodigo_v1.Text = ""
        Me.txtNombreLargo_v1.Text = ""
        Me.gvListaEntRec_v1.DataSource = Nothing
        Me.gvListaEntRec_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigo_v2.Text = ""
        Me.txtNombreLargo_v2.Text = ""
        Me.txtCodigoBSCS_v2.Text = ""
        Me.txtCodigoSGA_v2.Text = ""
        Me.txtCodigoSAP_v2.Text = ""
        Me.txtCodigoOAC_v2.Text = ""
        Me.ddlEstado_v2.SelectedIndex = 0
    End Sub

    Private Sub VisibleUserFechaMod(ByVal visible As Boolean)
        Dim opcion As String = Nothing

        If (visible) Then
            opcion = "block"
        Else
            opcion = "none"
        End If

        Me.datosMod.Style.Add("display", opcion)
    End Sub

    Private Sub Agregar(ByRef msgTecnico As String)
        Dim objNeg As New clbcEntidadRec

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la entidad recaudadora", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcEntidadRec

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la entidad recaudadora", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal id As Int32, ByRef msgTecnico As String)
        Dim objNeg As New clbcEntidadRec

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(id)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la entidad recaudadora", Utils.Trx.Eliminar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub InsertAudit(ByVal accion As String, ByVal btn As String, ByVal descripReg As String, ByVal msgTecnico As String)
        Dim objProc As New clbcAuditReportConcil
        Dim objInput As New clbeAuditReportConcil

        objInput.pUsuario = HttpContext.Current.Session("Login")
        objInput.pAccion = accion
        objInput.pForm = Utils.GetPageName()
        objInput.pBoton = btn
        objInput.pDescripReg = descripReg
        objInput.pObservacion = ""
        objInput.pMsgTecnico = msgTecnico

        Try
            Dim exito As Int32 = objProc.InsertAudit(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

#End Region


#Region "--- PAGINAR GRILLA ---"

#End Region


#Region "--- EVENTOS DE LA PAGINA ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not (Page.IsPostBack) Then
            Call Inicializar()
        End If
    End Sub

#End Region


#Region "--- EVENTOS ---"

    Protected Sub btnBuscar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar_v1.Click
        Me.gvListaEntRec_v1.PageIndex = 0
        Call LLenarGrilla()
        Me.idTabla.Style.Add("display", "block")
    End Sub

    Protected Sub btnNuevo_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNuevo_v1.Click
        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Agregar"
        Call VisibleUserFechaMod(False)
        Me.hddOpcion.Value = Utils.Trx.Nuevo

        Call Limpiar_v2()
        Me.txtCodigo_v2.Text = GetCod()
        Me.ddlEstado_v2.SelectedIndex = 1
        Me.txtCodigo_v2.Focus()
    End Sub

    Protected Sub btnLimpiar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar_v1.Click
        Call Limpiar_v1()
        Me.gvListaEntRec_v1.PageIndex = 0
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Protected Sub imgBtnModificar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        lblResulUser.Text = ""
        lblResulFechaMod.Text = ""

        Dim dato As clbeEntidadRec = GetDatosGrilla(sender)
        With dato
            Me.txtCodigo_v2.Text = dato.pEntidadRecID
            Me.txtNombreLargo_v2.Text = .pDescripEntRec
            Me.txtCodigoBSCS_v2.Text = .pCodBSCS
            Me.txtCodigoSGA_v2.Text = .pCodSGA
            Me.txtCodigoSAP_v2.Text = .pCodSAP
            Me.txtCodigoOAC_v2.Text = .pCodOAC
            Me.ddlEstado_v2.SelectedValue = .pEstado
            Me.lblResulUser.Text = .pUsuario
            Me.lblResulFechaMod.Text = .pFechaMod
        End With

        If lblResulUser.Text <> "" And lblResulFechaMod.Text <> "" Then
            Call VisibleUserFechaMod(True)
        End If

        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Modificar"
        Me.hddOpcion.Value = Utils.Trx.Modificar
        Me.txtCodigo_v2.Focus()
    End Sub

    Protected Sub imgBtnEliminar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Me.mpeSeleccion.Enabled = True
        Me.mpeSeleccion.Show()

        Dim dato As clbeEntidadRec = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = dato.pEntidadRecID
            Me.lblNombLargo_popup.Text = .pDescripEntRec

            Me.lblCodSGA_popup.Text = .pCodSGA
            Me.lblCodSAP_popup.Text = .pCodSAP
            Me.lblCodOAC_popup.Text = .pCodOAC
            Me.hddEstado.Value = .pEstado
        End With
    End Sub

    Protected Sub btnSi_popup_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Codigo=" + Me.lblCodigo_popup.Text.Trim() + " | " + _
                        "Nomb Largo=" + Me.lblNombLargo_popup.Text + " | " + _
                        "Cod SGA=" + Me.lblCodSGA_popup.Text + " | " + _
                        "Cod OAC=" + Me.lblCodOAC_popup.Text + " | " + _
                        "Cod SAP=" + Me.lblCodSAP_popup.Text + " | " + _
                        "Estado=" + Me.hddEstado.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Convert.ToInt32(Me.lblCodigo_popup.Text.Trim()), vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaEntRec_v1.SelectRow(-1)
    End Sub

    '***************************************

    Protected Sub ddlEstado_v2_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEstado_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnGuardar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Codigo=" + Me.txtCodigo_v2.Text.Trim() + " | " + _
                            "Nomb Largo=" + Me.txtNombreLargo_v2.Text.Trim() + " | " + _
                            "Cod SGA=" + Me.txtCodigoSGA_v2.Text.Trim() + " | " + _
                            "Cod BSCS=" + Me.txtCodigoBSCS_v2.Text.Trim() + " | " + _
                            "Cod OAC=" + Me.txtCodigoOAC_v2.Text.Trim() + " | " + _
                            "Cod SAP=" + Me.txtCodigoSAP_v2.Text.Trim() + " | " + _
                            "Estado=" + Me.ddlEstado_v2.SelectedValue.ToString()

            If (Me.hddOpcion.Value = Utils.Trx.Nuevo) Then
                Call Agregar(vp_msgTecnico)
                Call Limpiar_v1()
                vp_accion = ConfigurationManager.AppSettings("accionInserto").ToString()

            ElseIf (Me.hddOpcion.Value = Utils.Trx.Modificar) Then
                Call Modificar(vp_msgTecnico)
                vp_accion = ConfigurationManager.AppSettings("accionModifico").ToString()

            End If
        End If

        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Call Limpiar_v2()
        Me.MultiView1.ActiveViewIndex = 0
        Call LLenarGrilla()
        Me.gvListaEntRec_v1.SelectRow(-1)
        Me.idTabla.Style.Add("display", "block")
        Me.gvListaEntRec_v1.SetPageIndex(0)
        Call VisibleUserFechaMod(False)
    End Sub

    Protected Sub btnCancelar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar_v2.Click
        Me.MultiView1.ActiveViewIndex = 0
        Me.hddOpcion.Value = ""
        Call VisibleUserFechaMod(False)
    End Sub

#End Region


    Protected Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar_v1.Click
        If (Me.gvListaEntRec_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Dim nombreArch As String = "RptEntRecaudadoras_" & Format(Now, "yyyyMMdd")
        CadReporte = New StringBuilder
        CadReporte.Append(GenerarExcel())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
    End Sub

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaEntRec_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaEntRec_v1.PageCount) Then
                Me.gvListaEntRec_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaEntRec_v1.PageIndex = iNumPag - 0
            End If

            Call LLenarGrilla()
        End If
    End Sub

    Private Sub gvListaEntRec_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaEntRec_v1.PageIndexChanging
        Try
            Me.gvListaEntRec_v1.PageIndex = e.NewPageIndex
            Call LLenarGrilla()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub gvListaEntRec_v1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaEntRec_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaEntRec_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvListaEntRec_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvListaEntRec_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaEntRec_v1.PageIndex + 1
        End If
    End Sub

#End Region

End Class