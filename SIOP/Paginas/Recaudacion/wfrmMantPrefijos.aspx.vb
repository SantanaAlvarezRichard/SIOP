Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Net

Public Class wfrmMantPrefijos
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantPrefijos))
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

    Private Sub ComboEntidad(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcEntidadRec
            Dim lista As List(Of clbeEntidadRec) = GetListaEntidad()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pEntidadRecID"
                    .DataTextField = "pDescripEntRec"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Entidades Recaudadoras.")
        End Try
    End Sub

    Private Function GetListaEntidad() As List(Of clbeEntidadRec)
        Dim objInput As New clbeEntidadRec()
        Dim objLista As New clbcEntidadRec()
        Dim lista As List(Of clbeEntidadRec) = Nothing

        objInput.pEntidadRecID = Nothing
        objInput.pDescripEntRec = Nothing
        objInput.pEstado = 1

        Try
            lista = objLista.BusquedaEntidadRec(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Entidades Recaudadoras.")
        End Try

        Return lista
    End Function

    Private Sub ComboTipoPago(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcTipoPago()
            Dim lista As List(Of clbeTipoPago) = GetListaTipoPago()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pTipoPagoID"
                    .DataTextField = "pTipoPagoDescripcion"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Tipos de Pago.")
        End Try
    End Sub

    Private Function GetListaTipoPago() As List(Of clbeTipoPago)
        Dim objInput As New clbeTipoPago()
        Dim objLista As New clbcTipoPago()
        Dim lista As List(Of clbeTipoPago) = Nothing

        objInput.pTipoPagoID = Nothing
        objInput.pTipoPagoDescripcion = Nothing

        Try
            lista = objLista.BusquedaTipoPagoActivos(objInput)
            lista = (From item In lista Where item.pEstado = 1 Select item).ToList()
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Tipos de Pago.")
        End Try

        Return lista
    End Function

#End Region


#Region "--- FUNCIONES ---"

    Private Function GetLista(ByVal _idEntRecaudadora As String, ByVal _idTipoPago As String) As List(Of clbePrefijo)
        Dim objInput As New clbePrefijo()
        Dim objLista As New clbcPrefijo()
        Dim lista As List(Of clbePrefijo) = Nothing

        _idEntRecaudadora = IIf(_idEntRecaudadora <> "", _idEntRecaudadora, 0)
        _idTipoPago = IIf(_idTipoPago <> "", _idTipoPago, 0)

        objInput.pIdPrefijo = Nothing
        objInput.pIdEntidades = Convert.ToInt32(_idEntRecaudadora)
        objInput.pIdTipoPago = Convert.ToInt32(_idTipoPago)
        objInput.pDescripcionPref = txtDescripcionPref_v1.Text.ToUpper()
        objInput.pValor = txtValor_v1.Text

        Try
            lista = objLista.BusquedaPrefijos(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Prefijos.")
        End Try

        Return lista
    End Function

    Private Function GetDatos() As clbePrefijo
        Dim d As New clbePrefijo

        d.pIdPrefijo = Convert.ToInt32(Me.txtCodigo_v2.Text.Trim())
        d.pDescripcionPref = Me.txtDescripcionPref_v2.Text.Trim.ToUpper()
        d.pIdEntidades = Convert.ToInt32(Me.ddlEntRecaudadoras_v2.SelectedValue)
        d.pIdTipoPago = Convert.ToInt32(Me.ddlTipoPago_v2.SelectedValue)
        d.pValor = Me.txtValor_v2.Text
        d.pEstado = Convert.ToInt32(Me.ddlEstado_v2.SelectedValue)
        d.pUsuarioMod = HttpContext.Current.Session("Login")

        Return d
    End Function

    Private Function GetDatosGrilla(ByVal sender As Object) As clbePrefijo
        Dim datosGrilla As New clbePrefijo

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaPrefijos_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaPrefijos_v1
                datosGrilla.pIdPrefijo = .DataKeys(fila).Values("pIdPrefijo").ToString()
                datosGrilla.pIdEntidades = .DataKeys(fila).Values("pIdEntidades").ToString()
                datosGrilla.pDescripcionEntid = .DataKeys(fila).Values("pDescripcionEntid").ToString()
                datosGrilla.pIdTipoPago = .DataKeys(fila).Values("pIdTipoPago").ToString()
                datosGrilla.pDescripcionTipPago = .DataKeys(fila).Values("pDescripcionTipPago").ToString()
                datosGrilla.pDescripcionPref = .DataKeys(fila).Values("pDescripcionPref").ToString()
                datosGrilla.pValor = .DataKeys(fila).Values("pValor").ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values("pEstado").ToString()
                datosGrilla.pUsuarioMod = .DataKeys(fila).Values("pUsuarioMod").ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values("pFechaMod").ToString()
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

        If (Me.ddlEntRecaudadoras_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione la Entidad Recaudadora.")
            Me.ddlEntRecaudadoras_v2.Focus()
            Return False
        End If

        If (Me.ddlTipoPago_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione el Tipo de Pago.")
            Me.ddlTipoPago_v2.Focus()
            Return False
        End If

        If (Me.txtDescripcionPref_v2.Text.Length = 0) Then
            Utils.mensaje(Me, "Ingrese Descripción del Prefijo.")
            Me.txtDescripcionPref_v2.Focus()
            Return False
        End If

        If (Me.txtValor_v2.Text.Length = 0) Then
            Utils.mensaje(Me, "Ingrese Valor.")
            Me.txtValor_v2.Focus()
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
        Dim lista As List(Of clbePrefijo) = GetLista(Me.ddlEntRecaudadoras_v1.SelectedValue, Me.ddlTipoPago_v1.SelectedValue)

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE PREFIJOS")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Descr. Prefijo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Valor</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Creación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Creación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaPrefijos_v1
                For Each i As clbePrefijo In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripcionEntid.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pDescripcionTipPago.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pDescripcionPref.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pValor.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pUsuarioCrea.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pFechaCrea.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pUsuarioMod.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pFechaMod.ToString & "</td>")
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
        Me.ddlEntRecaudadoras_v1.Focus()
        Call ComboEntidad(Me.ddlEntRecaudadoras_v1)
        Call ComboTipoPago(Me.ddlTipoPago_v1)
        Call ComboEntidad(Me.ddlEntRecaudadoras_v2)
        Call ComboTipoPago(Me.ddlTipoPago_v2)
        Call ComboEstado(Me.ddlEstado_v2)
        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub LLenarGrilla()

        HttpContext.Current.Cache("EntRecaudadoras_ValorSeleccionado") = Me.ddlEntRecaudadoras_v1.SelectedValue
        HttpContext.Current.Cache("TipoPago_ValorSeleccionado") = Me.ddlTipoPago_v1.SelectedValue

        With Me.gvListaPrefijos_v1
            .DataSource = GetLista(Me.ddlEntRecaudadoras_v1.SelectedValue, Me.ddlTipoPago_v1.SelectedValue)
            .DataBind()

            Dim chkbox As CheckBox
            Dim estado As Int32 = Nothing

            For i As Integer = 0 To .Rows.Count - 1
                estado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                chkbox = .Rows(i).Cells(5).FindControl("chk")

                If (estado = 0) Then
                    chkbox.Checked = False
                Else
                    chkbox.Checked = True
                End If
            Next
        End With
    End Sub

    Private Sub Limpiar_v1()
        Me.ddlEntRecaudadoras_v1.SelectedIndex = 0
        Me.ddlTipoPago_v1.SelectedIndex = 0
        Me.txtDescripcionPref_v1.Text = ""
        Me.txtValor_v1.Text = ""
        Me.gvListaPrefijos_v1.DataSource = Nothing
        Me.gvListaPrefijos_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigo_v2.Text = ""
        Me.txtDescripcionPref_v2.Text = ""
        Me.ddlEntRecaudadoras_v2.SelectedIndex = 0
        Me.ddlTipoPago_v2.SelectedIndex = 0
        Me.txtValor_v2.Text = ""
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
        Dim objNeg As New clbcPrefijo

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Prefijo", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcPrefijo

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Prefijo", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal idPrefijo As Int32, ByRef msgTecnico As String)
        Dim objNeg As New clbcPrefijo

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(idPrefijo)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Prefijo", Utils.Trx.Eliminar)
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
        Me.gvListaPrefijos_v1.PageIndex = 0
        Call LLenarGrilla()
        Me.idTabla.Style.Add("display", "block")
    End Sub

    Protected Sub btnNuevo_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNuevo_v1.Click
        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Agregar"
        Call VisibleUserFechaMod(False)
        Me.hddOpcion.Value = Utils.Trx.Nuevo

        Call Limpiar_v2()
        Me.txtCodigo_v2.Text = 0

        Me.ddlEstado_v2.SelectedIndex = 1
    End Sub

    Protected Sub btnLimpiar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar_v1.Click
        Call Limpiar_v1()
        Me.gvListaPrefijos_v1.PageIndex = 0
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Protected Sub imgBtnModificar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        lblResulUser.Text = ""
        lblResulFechaMod.Text = ""

        Dim dato As clbePrefijo = GetDatosGrilla(sender)
        With dato
            Me.txtCodigo_v2.Text = .pIdPrefijo
            Me.ddlEntRecaudadoras_v2.SelectedValue = .pIdEntidades
            Me.ddlTipoPago_v2.SelectedValue = .pIdTipoPago
            Me.txtDescripcionPref_v2.Text = .pDescripcionPref
            Me.txtValor_v2.Text = .pValor
            Me.ddlEstado_v2.SelectedValue = .pEstado
            Me.lblResulUser.Text = .pUsuarioMod
            Me.lblResulFechaMod.Text = .pFechaMod
        End With

        If lblResulUser.Text <> "" And lblResulFechaMod.Text <> "" Then
            Call VisibleUserFechaMod(True)
        End If

        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Modificar"
        Me.hddOpcion.Value = Utils.Trx.Modificar
    End Sub

    Protected Sub imgBtnEliminar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Me.mpeSeleccion.Enabled = True
        Me.mpeSeleccion.Show()

        Dim dato As clbePrefijo = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = .pIdPrefijo
            Me.lblEntidad_popup.Text = .pDescripcionEntid
            Me.lblTipoPago_popup.Text = .pDescripcionTipPago
            Me.lblDescripcion_popup.Text = .pDescripcionPref
            Me.lblValor_popup.Text = .pValor
            Me.hddEstado.Value = .pEstado
        End With
    End Sub

    Protected Sub btnSi_popup_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Entidad=" + Me.lblEntidad_popup.Text + " | " + _
                        "Tipo Pago=" + Me.lblTipoPago_popup.Text + " | " + _
                        "Descripcion=" + Me.lblDescripcion_popup.Text + " | " + _
                        "Valor=" + Me.lblValor_popup.Text + " | " + _
                        "Estado=" + Me.hddEstado.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Convert.ToInt32(Me.lblCodigo_popup.Text.Trim()), vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaPrefijos_v1.SelectRow(-1)
    End Sub

    '***************************************
    Protected Sub ddlEstado_v2_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEstado_v2.DataBound, ddlEntRecaudadoras_v1.DataBound, ddlEntRecaudadoras_v2.DataBound, ddlTipoPago_v1.DataBound, ddlTipoPago_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnGuardar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            Me.lblCodigo_popup.Text = txtCodigo_v2.Text
            Me.lblEntidad_popup.Text = ddlEntRecaudadoras_v2.SelectedItem.ToString()
            Me.lblTipoPago_popup.Text = ddlTipoPago_v2.SelectedItem.ToString()
            Me.lblDescripcion_popup.Text = txtDescripcionPref_v2.Text
            Me.lblValor_popup.Text = txtValor_v2.Text
            Me.hddEstado.Value = ddlEstado_v2.SelectedItem.ToString()

            vp_descripReg = "Entidad=" + Me.lblEntidad_popup.Text + " | " + _
                            "Tipo Pago=" + Me.lblTipoPago_popup.Text + " | " + _
                            "Descripcion=" + Me.lblDescripcion_popup.Text + " | " + _
                            "Valor=" + Me.lblValor_popup.Text + " | " + _
                            "Estado=" + Me.hddEstado.Value.ToString()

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
        Me.gvListaPrefijos_v1.SelectRow(-1)
        Me.idTabla.Style.Add("display", "block")
        Me.gvListaPrefijos_v1.SetPageIndex(0)
        Call VisibleUserFechaMod(False)
    End Sub

    Protected Sub btnCancelar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar_v2.Click
        Me.MultiView1.ActiveViewIndex = 0
        Me.hddOpcion.Value = ""
        Call VisibleUserFechaMod(False)
    End Sub

#End Region


    Protected Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar_v1.Click
        If (Me.gvListaPrefijos_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        'Michael Salcedo
        If (HttpContext.Current.Cache("EntRecaudadoras_ValorSeleccionado") <> Me.ddlEntRecaudadoras_v1.SelectedValue) Then
            Utils.mensaje(Me, "Los criterios de búsqueda han sido modificados, por favor presionar Buscar")
            Exit Sub
        End If
        If (HttpContext.Current.Cache("TipoPago_ValorSeleccionado") <> Me.ddlTipoPago_v1.SelectedValue) Then
            Utils.mensaje(Me, "Los criterios de búsqueda han sido modificados, por favor presionar Buscar")
            Exit Sub
        End If


        ' EXPORTA A UN ARCHIVO EXCEL
        Dim nombreArch As String = "RptPrefijo_" & Format(Now, "yyyyMMdd")
        CadReporte = New StringBuilder
        CadReporte.Append(GenerarExcel())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
    End Sub

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaPrefijos_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaPrefijos_v1.PageCount) Then
                Me.gvListaPrefijos_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaPrefijos_v1.PageIndex = iNumPag - 0
            End If

            Call LLenarGrilla()
        End If
    End Sub

    Private Sub gvListaPrefijos_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaPrefijos_v1.PageIndexChanging
        Try
            Me.gvListaPrefijos_v1.PageIndex = e.NewPageIndex
            Call LLenarGrilla()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub gvListaPrefijos_v1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaPrefijos_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaPrefijos_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvListaPrefijos_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvListaPrefijos_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaPrefijos_v1.PageIndex + 1
        End If
    End Sub

#End Region
End Class