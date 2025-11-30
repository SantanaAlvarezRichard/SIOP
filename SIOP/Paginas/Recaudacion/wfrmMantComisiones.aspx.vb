Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmMantComisiones
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantEntidadesRec))
    Private CadReporte As StringBuilder = Nothing

#End Region


#Region "--- LLENAR COMBOS ---"

    Private Sub Combo(_codParametro As Integer, _dataValueField As String, _dataTextField As String, ByVal _ddl As DropDownList)
        Try
            Dim objInput As New clbeParametro()
            objInput.COD_PARAMETRO_DET = _codParametro

            Dim objNeg As New clbcParametro()
            Dim lista As List(Of clbeParametro) = objNeg.consultarParametros(objInput)

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = _dataValueField
                    .DataTextField = _dataTextField
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub ComboEntidad(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcEntidadRec()
            Dim lista As List(Of clbeEntidadRec) = GetListaEntidad()
            lista = (From item In lista Order By item.pDescripEntRec Ascending Distinct Select item).ToList()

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
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Entidad.")
        End Try
    End Sub

    Private Sub ComboServicio(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcServicio()
            Dim lista As List(Of clbeServicio) = GetListaServicios()
            lista = (From item In lista Order By item.pServicioDescripcion Ascending Select item).ToList()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pServicioID"
                    .DataTextField = "pServicioDescripcion"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Servicio.")
        End Try
    End Sub

    Private Sub ComboMedioPago(_codParametro As Integer, _dataValueField As String, _dataTextField As String, ByVal _ddl As DropDownList)
        Try
            Dim objInput As New clbeParametro()
            objInput.COD_PARAMETRO_DET = _codParametro

            Dim objNeg As New clbcParametro()
            Dim lista As List(Of clbeParametro) = objNeg.consultarParametros(objInput)
            lista = (From item In lista Order By item.DES_PARAMETRO_DET Ascending Select item).ToList()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = _dataValueField
                    .DataTextField = _dataTextField
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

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

    Private Function GetListaEntidad() As List(Of clbeEntidadRec)
        Dim objInput As New clbeEntidadRec()
        Dim objLista As New clbcEntidadRec()
        Dim lista As List(Of clbeEntidadRec) = Nothing

        objInput.pEntidadRecID = Nothing
        objInput.pDescripEntRec = Nothing

        Try
            lista = objLista.BusquedaEntidadRec(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar entidades.")
        End Try

        Return lista
    End Function

    Private Function GetListaServicios() As List(Of clbeServicio)
        Dim objInput As New clbeServicio()
        Dim objLista As New clbcServicio()
        Dim lista As List(Of clbeServicio) = Nothing

        objInput.pServicioID = Nothing
        objInput.pServicioDescripcion = Nothing

        Try
            lista = objLista.BusquedaServiciosActivos(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar servicios.")
        End Try

        Return lista
    End Function

    Private Function GetLista(_idEntidad As String, _idServicio As String, _idTipoMedioPago As String) As List(Of clbeComision)
        Dim objInput As New clbeComision()
        Dim objLista As New clbcComision()
        Dim lista As List(Of clbeComision) = Nothing

        objInput.pIdEntidad = _idEntidad
        objInput.pIdServicio = _idServicio
        objInput.pIdMedioPago = _idTipoMedioPago

        Try
            lista = objLista.BusquedaComisiones(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar comisiones.")
        End Try

        Return lista
    End Function

    Private Function GetCod() As String
        Dim objOut As New clbcComision()
        Return objOut.ObtenerCodigo().ToString()
    End Function

    Private Function GetDatos() As clbeComision
        Dim d As New clbeComision

        d.pIdCom = Me.txtCodigo_v2.Text.Trim()
        d.pIdEntidad = Me.ddlEntidad_v2.SelectedValue
        d.pIdServicio = Me.ddlServicio_v2.SelectedValue
        d.pIdMedioPago = Me.ddlTipoMedioPago_v2.SelectedValue
        d.pValorComision = Me.txtValor_v2.Text.Trim()
        d.pUsuario = HttpContext.Current.Session("Login")
        d.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()

        Return d
    End Function

    Private Function GetDatosGrilla(sender As Object) As clbeComision
        Dim datosGrilla As New clbeComision

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaComisiones_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaComisiones_v1
                datosGrilla.pIdCom = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pIdEntidad = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pDescripEntidad = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pIdServicio = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pDescripServicio = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pIdMedioPago = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pDescripMedioPago = .DataKeys(fila).Values(6).ToString()
                datosGrilla.pValorComision = .DataKeys(fila).Values(7).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(8).ToString()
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

        If (Me.ddlEntidad_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Entidad.")
            Me.ddlEntidad_v2.Focus()
            Return False
        End If

        If (Me.ddlServicio_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Servicio.")
            Me.ddlServicio_v2.Focus()
            Return False
        End If

        If (Me.ddlTipoMedioPago_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Medio de Pago.")
            Me.ddlTipoMedioPago_v2.Focus()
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
        Dim lista As List(Of clbeComision) = GetLista(Me.ddlEntidad_v1.SelectedValue, Me.ddlServicio_v1.SelectedValue, Me.ddlTipoMedioPago_v1.SelectedValue)

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE COMISIONES")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Código</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Servicio</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Canal de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Valor</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaComisiones_v1
                For Each i As clbeComision In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pIdCom.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripEntidad.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripServicio.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripMedioPago.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pValorComision.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pUsuario.ToString & "</td>")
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
        Call ComboEntidad(Me.ddlEntidad_v1)
        Call ComboEntidad(Me.ddlEntidad_v2)
        Call ComboServicio(Me.ddlServicio_v1)
        Call ComboServicio(Me.ddlServicio_v2)
        'Call ComboMedioPago(ConfigurationManager.AppSettings("codParametro_MedioPago"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoMedioPago_v1)  ' 37 = Medio de Pago
        'Call ComboMedioPago(ConfigurationManager.AppSettings("codParametro_MedioPago"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoMedioPago_v2)  ' 37 = Medio de Pago
        Call Combo(ConfigurationManager.AppSettings("codParametro_CanalPago"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoMedioPago_v1)    ' 88 = canal de pago
        Call Combo(ConfigurationManager.AppSettings("codParametro_CanalPago"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoMedioPago_v2)    ' 88 = canal de pago
        Call ComboEstado(Me.ddlEstado_v2)

        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub LLenarGrilla()
        Dim aaa = Me.ddlTipoMedioPago_v1.SelectedValue
        With Me.gvListaComisiones_v1
            .DataSource = GetLista(Me.ddlEntidad_v1.SelectedValue, Me.ddlServicio_v1.SelectedValue, Me.ddlTipoMedioPago_v1.SelectedValue)
            .DataBind()

            Dim chkbox As CheckBox
            Dim estado As Int32

            For i As Integer = 0 To .Rows.Count - 1
                estado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                chkbox = .Rows(i).Cells(12).FindControl("chk")
                If (estado = 0) Then
                    chkbox.Checked = False
                Else
                    chkbox.Checked = True
                End If
            Next
        End With
    End Sub

    Private Sub Limpiar_v1()
        Me.ddlEntidad_v2.SelectedIndex = 0
        Me.ddlServicio_v2.SelectedIndex = 0
        Me.ddlTipoMedioPago_v2.SelectedIndex = 0
        Me.gvListaComisiones_v1.DataSource = Nothing
        Me.gvListaComisiones_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigo_v2.Text = ""
        Me.ddlEntidad_v2.SelectedIndex = 0
        Me.ddlServicio_v2.SelectedIndex = 0
        Me.ddlTipoMedioPago_v2.SelectedIndex = 0
        Me.txtValor_v2.Text = ""
        Me.ddlEstado_v2.SelectedIndex = 0
    End Sub

    Private Sub VisibleUserFechaMod(visible As Boolean)
        Dim opcion As String = Nothing

        If (visible) Then
            opcion = "block"
        Else
            opcion = "none"
        End If

        Me.lblResulUser.Text = ""
        Me.lblResulFechaMod.Text = ""
        Me.datosMod.Style.Add("display", opcion)
    End Sub

    Private Sub Agregar(ByRef msgTecnico As String)
        Dim objNeg As New clbcComision

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos())
            Utils.GetRespuesta(Me, objOutput.pCodError, "la comisión", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcComision

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos())
            Utils.GetRespuesta(Me, objOutput.pCodError, "la comisión", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal id As Int32, ByRef msgTecnico As String)
        Dim objNeg As New clbcComision

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(id)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la comisión", Utils.Trx.Eliminar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub InsertAudit(accion As String, btn As String, descripReg As String, msgTecnico As String)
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

    Protected Sub ddl_v1_DataBound(sender As Object, e As EventArgs) Handles ddlEntidad_v1.DataBound, ddlServicio_v1.DataBound, ddlTipoMedioPago_v1.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnBuscar_v1_Click(sender As Object, e As EventArgs) Handles btnBuscar_v1.Click
        Call LLenarGrilla()
        Me.idTabla.Style.Add("display", "block")
    End Sub

    Protected Sub btnNuevo_v1_Click(sender As Object, e As EventArgs) Handles btnNuevo_v1.Click
        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Agregar"
        Call VisibleUserFechaMod(False)
        Me.hddOpcion.Value = Utils.Trx.Nuevo

        Call Limpiar_v2()
        Me.txtCodigo_v2.Text = GetCod()
        Me.ddlEstado_v2.SelectedIndex = 1
    End Sub

    Protected Sub btnLimpiar_v1_Click(sender As Object, e As EventArgs) Handles btnLimpiar_v1.Click
        Call Limpiar_v1()
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Protected Sub imgBtnModificar_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        Call VisibleUserFechaMod(True)

        Dim dato As clbeComision = GetDatosGrilla(sender)
        With dato
            Me.txtCodigo_v2.Text = dato.pIdCom
            Me.ddlEntidad_v2.SelectedValue = .pIdEntidad
            Me.ddlServicio_v2.SelectedValue = .pIdServicio
            Me.ddlTipoMedioPago_v2.SelectedValue = .pIdMedioPago
            Me.txtValor_v2.Text = .pValorComision
            Me.ddlEstado_v2.SelectedValue = .pEstado
            Me.lblResulUser.Text = .pUsuario
            Me.lblResulFechaMod.Text = .pFechaMod
        End With

        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Modificar"
        Me.hddOpcion.Value = Utils.Trx.Modificar
    End Sub

    Protected Sub imgBtnEliminar_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        Me.mpeSeleccion.Enabled = True
        Me.mpeSeleccion.Show()

        Dim dato As clbeComision = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = dato.pIdCom
            Me.lblEntidad_popup.Text = dato.pDescripEntidad
            Me.lblServicio_popup.Text = dato.pDescripServicio
            Me.lblMedioPago_popup.Text = dato.pDescripMedioPago
            Me.lblValor_popup.Text = dato.pValorComision

            Me.hddIdEntidad.Value = dato.pIdEntidad
            Me.hddIdServicio.Value = dato.pIdServicio
            Me.hddIdMedioPago.Value = dato.pIdMedioPago
            Me.hddEstado.Value = dato.pEstado
        End With
    End Sub

    Protected Sub btnSi_popup_Click(sender As Object, e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Codigo=" + Me.lblCodigo_popup.Text.Trim() + " | " + _
                        "Entidad=" + Me.hddIdEntidad.Value.ToString() + " | " + _
                        "Servicio=" + Me.hddIdServicio.Value.ToString() + " | " + _
                        "Tipo Medio de Pago=" + Me.hddIdMedioPago.Value.ToString() + " | " + _
                        "Valor=" + Me.lblValor_popup.Text.Trim() + " | " + _
                        "Estado=" + Me.hddEstado.Value.ToString()

        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Convert.ToInt32(Me.lblCodigo_popup.Text.Trim()), vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaComisiones_v1.SelectRow(-1)
    End Sub

    '***************************************

    Protected Sub ddl_v2_DataBound(sender As Object, e As EventArgs) Handles ddlEntidad_v2.DataBound, ddlServicio_v2.DataBound, ddlTipoMedioPago_v2.DataBound, ddlEstado_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnGuardar_v2_Click(sender As Object, e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Codigo=" + Me.txtCodigo_v2.Text.Trim() + " | " + _
                            "Entidad=" + Me.ddlEntidad_v2.SelectedValue + " | " + _
                            "Servicio=" + Me.ddlServicio_v2.SelectedValue + " | " + _
                            "Tipo Medio de Pago=" + Me.ddlTipoMedioPago_v2.SelectedValue + " | " + _
                            "Valor=" + Me.txtValor_v2.Text.Trim() + " | " + _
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
        ' '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        ' '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Call Limpiar_v2()
        Me.MultiView1.ActiveViewIndex = 0
        Call LLenarGrilla()
        Me.gvListaComisiones_v1.SelectRow(-1)
        Me.idTabla.Style.Add("display", "block")
        Call VisibleUserFechaMod(False)
    End Sub

    Protected Sub btnCancelar_v2_Click(sender As Object, e As EventArgs) Handles btnCancelar_v2.Click
        Me.MultiView1.ActiveViewIndex = 0
        Call Me.Limpiar_v1()
        Me.hddOpcion.Value = ""
        Me.idTabla.Style.Add("display", "none")
        Call VisibleUserFechaMod(False)
    End Sub

#End Region

    Protected Sub btnExportar_v1_Click(sender As Object, e As EventArgs) Handles btnExportar_v1.Click
        If (Me.gvListaComisiones_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Try
            ' EXPORTA A UN ARCHIOVO EXCEL
            Dim nombreArch As String = "ReporteComisiones_" & Format(Now, "yyyyMMdd")
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        Catch ex As Exception
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + "Error al tratar de exportar el archivo: Mensaje: " + ex.Message))
        End Try
    End Sub

End Class
