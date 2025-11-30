Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Linq

Public Class wfrmMantProductos
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantProductos))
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

    Private Sub ComboServicio(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcServicio()
            Dim lista As List(Of clbeServicio) = GetListaServicios()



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

#End Region


#Region "--- FUNCIONES ---"

    Private Function GetLista(_idProducto As String, _descripProducto As String, _descripServicio As String) As List(Of clbeProducto)
        Dim objInput As New clbeProducto()
        Dim objLista As New clbcProducto()
        Dim lista As List(Of clbeProducto) = Nothing

        objInput.pProductoID = _idProducto
        objInput.pProductoDescripcion = _descripProducto
        objInput.pServicioDescripcion = _descripServicio

        Try
            lista = objLista.BusquedaProductosActivos(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar productos.")
        End Try

        Return lista
    End Function

    Private Function GetListaServicios() As List(Of clbeServicio)
        Dim objInput As New clbeServicio()
        Dim objLista As New clbcServicio()
        Dim lista As List(Of clbeServicio) = Nothing
        Dim q As List(Of clbeServicio) = Nothing
        objInput.pServicioID = Nothing
        objInput.pServicioDescripcion = Nothing

        Try
            lista = objLista.BusquedaServiciosActivos(objInput)
            lista = (From item In lista Order By item.pServicioDescripcion Ascending Select item).ToList()
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar servicios.")
        End Try

        Return lista
    End Function

    Private Function GetCod() As String
        Dim objOut As New clbcProducto()
        Return objOut.ObtenerCodigo().ToString()
    End Function

    Private Function GetDatos() As clbeProducto
        Dim d As New clbeProducto

        d.pProductoID = Me.txtCodigo_v2.Text.Trim()
        d.pProductoDescripcion = Me.txtDescripcion_v2.Text.Trim()
        d.pServicioID = Me.ddlServicio_v2.SelectedValue.ToString()
        d.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()
        d.pUsuario = HttpContext.Current.Session("Login")

        Return d
    End Function

    Private Function GetDatosGrilla(sender As Object) As clbeProducto
        Dim datosGrilla As New clbeProducto

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaProductos_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaProductos_v1
                datosGrilla.pProductoID = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pProductoDescripcion = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pServicioID = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pServicioDescripcion = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pUsuario = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(6).ToString()

                Session("idServicio_Old") = .DataKeys(fila).Values(2).ToString()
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

        If (Me.ddlServicio_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Servicio.")
            Me.ddlEstado_v2.Focus()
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
        Dim lista As List(Of clbeProducto) = GetLista(Me.txtCodigo_v1.Text.Trim(), Me.txtProducto_v1.Text.Trim(), Me.txtServicio_v1.Text.Trim())

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE PRODUCTOS")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Producto</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Servicio</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaProductos_v1
                For Each i As clbeProducto In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pProductoID.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pProductoDescripcion.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pServicioDescripcion.ToString & "</td>")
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
        Call ComboServicio(Me.ddlServicio_v2)
        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub LLenarGrilla()
        With Me.gvListaProductos_v1
            .DataSource = GetLista(Me.txtCodigo_v1.Text.Trim(), Me.txtProducto_v1.Text.Trim(), Me.txtServicio_v1.Text.Trim())
            .DataBind()

            Dim chkbox As CheckBox
            Dim estado As Int32 = Nothing

            For i As Integer = 0 To .Rows.Count - 1
                estado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                chkbox = .Rows(i).Cells(3).FindControl("chk")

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
        Me.txtProducto_v1.Text = ""
        Me.txtServicio_v1.Text = ""
        Me.gvListaProductos_v1.DataSource = Nothing
        Me.gvListaProductos_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigo_v2.Text = ""
        Me.txtDescripcion_v2.Text = ""
        Me.ddlServicio_v2.SelectedIndex = 0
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
        Dim objNeg As New clbcProducto

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos())
            Utils.GetRespuesta(Me, objOutput.pCodError, "el producto", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcProducto

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos(), Session("idServicio_Old"))
            Utils.GetRespuesta(Me, objOutput.pCodError, "el producto", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal idProducto As Int32, ByVal idServicio As String, ByRef msgTecnico As String)
        Dim objNeg As New clbcProducto

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(idProducto, idServicio)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el producto", Utils.Trx.Eliminar)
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
        Me.txtCodigo_v2.Focus()
    End Sub

    Protected Sub btnLimpiar_v1_Click(sender As Object, e As EventArgs) Handles btnLimpiar_v1.Click
        Call Limpiar_v1()
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Protected Sub imgBtnModificar_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        Call VisibleUserFechaMod(True)

        Dim dato As clbeProducto = GetDatosGrilla(sender)
        With dato
            Me.txtCodigo_v2.Text = .pProductoID
            Me.txtDescripcion_v2.Text = .pProductoDescripcion
            Me.ddlServicio_v2.SelectedValue = .pServicioID
            Me.ddlEstado_v2.SelectedValue = .pEstado
            Me.lblResulUser.Text = .pUsuario
            Me.lblResulFechaMod.Text = .pFechaMod
        End With

        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Modificar"
        Me.hddOpcion.Value = Utils.Trx.Modificar
        Me.txtCodigo_v2.Focus()
    End Sub

    Protected Sub imgBtnEliminar_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        Me.mpeSeleccion.Enabled = True
        Me.mpeSeleccion.Show()

        Dim dato As clbeProducto = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = .pProductoID
            Me.lblProducto_popup.Text = .pProductoDescripcion
            Me.lblServicio_popup.Text = .pServicioDescripcion
            Me.HiddenFieldIndexGrilla.Value = .pEstado
            Me.HiddenFieldIdServicio.Value = .pServicioID
        End With
    End Sub

    Protected Sub btnSi_popup_Click(sender As Object, e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Codigo=" + Me.lblCodigo_popup.Text.Trim() + " | " + _
                        "Producto=" + Me.lblProducto_popup.Text.Trim() + " | " + _
                        "Servicio=" + Me.lblServicio_popup.Text.Trim() + " | " + _
                        "Estado=" + Me.HiddenFieldIndexGrilla.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Convert.ToInt32(Me.lblCodigo_popup.Text.Trim()), Me.HiddenFieldIdServicio.Value, vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaProductos_v1.SelectRow(-1)
    End Sub

    '***************************************

    Protected Sub ddlEstado_v2_DataBound(sender As Object, e As EventArgs) Handles ddlEstado_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddlServicio_v2_DataBound(sender As Object, e As EventArgs) Handles ddlServicio_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnGuardar_v2_Click(sender As Object, e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Codigo=" + Me.txtCodigo_v2.Text.Trim() + " | " + _
                            "Producto=" + Me.txtDescripcion_v2.Text.Trim() + " | " + _
                            "Servicio=" + Me.ddlServicio_v2.Text.Trim() + " | " + _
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
        Me.gvListaProductos_v1.SelectRow(-1)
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
        If (Me.gvListaProductos_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Try
            ' EXPORTA A UN ARCHIOVO EXCEL
            Dim nombreArch As String = "ReporteProductos_" & Format(Now, "yyyyMMdd")
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        Catch ex As Exception
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + "Error al tratar de exportar el archivo: Mensaje: " + ex.Message))
        End Try
    End Sub

End Class