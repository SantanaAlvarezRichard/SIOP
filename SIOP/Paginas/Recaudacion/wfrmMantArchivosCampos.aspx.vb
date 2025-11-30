Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmMantArchivosCampos
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantArchivosCampos))
    Private CadReporte As StringBuilder = Nothing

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

    Private Function GetLista(_id As String, _descrip As String) As List(Of clbeCamposArchivo)
        Dim objInput As New clbeCamposArchivo()
        Dim objLista As New clbcCamposArchivo()
        Dim lista As List(Of clbeCamposArchivo) = Nothing

        objInput.pCampoID = _id
        objInput.pDescripcion = _descrip

        Try
            lista = objLista.BusquedaCamposArchivo(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Campos Archivo.")
        End Try

        Return lista
    End Function

    Private Function GetCod() As String
        Dim objOut As New clbcCamposArchivo()
        Return objOut.ObtenerCodigo().ToString()
    End Function

    Private Function GetDatos() As clbeCamposArchivo
        Dim s As New clbeCamposArchivo
        s.pCampoID = Me.txtCodigo_v2.Text.Trim()
        s.pDescripcion = Me.txtDescripcion_v2.Text.Trim()
        s.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()
        s.pUsuario = HttpContext.Current.Session("Login")

        Return s
    End Function

    Private Function GetDatosGrilla(sender As Object) As clbeCamposArchivo
        Dim datosGrilla As New clbeCamposArchivo

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaCamposArchivo_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaCamposArchivo_v1
                datosGrilla.pCampoID = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pDescripcion = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pUsuario = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(4).ToString()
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

        If (Me.txtDescripcion_v2.Text.Length = 0) Then
            Utils.mensaje(Me, "Ingrese Nombre Largo.")
            Me.txtDescripcion_v2.Focus()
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
        Dim lista As List(Of clbeCamposArchivo) = GetLista(Me.txtCodigo_v1.Text.Trim(), Me.txtDescripcion_v1.Text.Trim())

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE CAMPOS DE ARCHIVO")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Descripción</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaCamposArchivo_v1
                For Each i As clbeCamposArchivo In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pCampoID.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripcion.ToString & "</td>")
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
        Me.txtCodigo_v1.Focus()
        Call ComboEstado(Me.ddlEstado_v2)
        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub LLenarGrilla()
        With Me.gvListaCamposArchivo_v1
            .DataSource = GetLista(Me.txtCodigo_v1.Text.Trim(), Me.txtDescripcion_v1.Text.Trim())
            .DataBind()

            Dim chkbox As CheckBox
            Dim estado As Int32 = Nothing

            For i As Integer = 0 To .Rows.Count - 1
                estado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                chkbox = .Rows(i).Cells(2).FindControl("chk")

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
        Me.txtDescripcion_v1.Text = ""
        Me.gvListaCamposArchivo_v1.DataSource = Nothing
        Me.gvListaCamposArchivo_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigo_v2.Text = ""
        Me.txtDescripcion_v2.Text = ""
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
        Dim objNeg As New clbcCamposArchivo

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos())
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Campo Archivo", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcCamposArchivo

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos())
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Campo Archivo", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal idServicio As String, ByRef msgTecnico As String)
        Dim objNeg As New clbcCamposArchivo

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(idServicio)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Campo Archivo", Utils.Trx.Eliminar)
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

        Dim dato As clbeCamposArchivo = GetDatosGrilla(sender)
        With dato
            Me.txtCodigo_v2.Text = .pCampoID
            Me.txtDescripcion_v2.Text = .pDescripcion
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

        Dim dato As clbeCamposArchivo = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = .pCampoID
            Me.lblDescripcion_popup.Text = .pDescripcion
            Me.HiddenFieldIndexGrilla.Value = .pEstado
        End With
    End Sub

    Protected Sub btnSi_popup_Click(sender As Object, e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Codigo=" + Me.lblCodigo_popup.Text.Trim() + " | " + _
                        "Descripcion=" + Me.lblDescripcion_popup.Text.Trim() + " | " + _
                        "Estado=" + Me.HiddenFieldIndexGrilla.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Me.lblCodigo_popup.Text.Trim(), vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaCamposArchivo_v1.SelectRow(-1)
    End Sub

    '***************************************

    Protected Sub ddlEstado_v2_DataBound(sender As Object, e As EventArgs) Handles ddlEstado_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnGuardar_v2_Click(sender As Object, e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Codigo=" + Me.txtCodigo_v2.Text.Trim() + " | " + _
                            "Descripcion=" + Me.txtDescripcion_v2.Text.Trim() + " | " + _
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
        Me.gvListaCamposArchivo_v1.SelectRow(-1)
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
        If (Me.gvListaCamposArchivo_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Try
            ' EXPORTA A UN ARCHIOVO EXCEL
            Dim nombreArch As String = "ReporteCamposArchivo_" & Format(Now, "yyyyMMdd")
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        Catch ex As Exception
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + "Error al tratar de exportar el archivo: Mensaje: " + ex.Message))
        End Try
    End Sub

End Class