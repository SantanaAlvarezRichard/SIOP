Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Net

Public Class wfrmMantCuentasSap
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantCuentasSap))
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

    Private Sub ComboMedioPago_mant(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcMedioPago()
            Dim lista As List(Of clbeMedioPago) = GetListaMedioPago()
            lista = (From item In lista Where item.pEstado.Equals(1) Order By item.pDescripcion Ascending Select item).ToList()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pMedioPagoID"
                    .DataTextField = "pDescripcion"
                    .DataBind()
                End With
            Else
                _ddl.Items.Clear()
                _ddl.Items.Insert(0, "--Seleccione--")
                _ddl.Items(0).Value = ""
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo medio pago.")
        End Try
    End Sub

    Private Sub Combo(ByVal _codParametro As Integer, ByVal _dataValueField As String, ByVal _dataTextField As String, ByVal _ddl As DropDownList)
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

    Private Sub ComboOrigen(ByVal _ddl As DropDownList, ByVal _opcion As Int32)
        Try
            Dim objNeg As New clbcCuentaSap()
            Dim lista As List(Of clbeEntidad) = GetListaBusquedaOrigen(_opcion)

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pEntidadID"
                    .DataTextField = "pEntidadDescripcion"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Origen - Entidad / DAC / CAC.")
        End Try
    End Sub


#End Region

#Region "--- FUNCIONES ---"

    Private Function GetListaBusquedaOrigen(ByVal opcion As Integer) As List(Of clbeEntidad)
        Dim objInput As New clbeEntidad()
        Dim objLista As New clbcCuentaSap()
        Dim lista As List(Of clbeEntidad) = Nothing

        Try
            objInput.codigoOAC = opcion
            lista = objLista.LLenarComboOrigen(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar las entidades de origen.")
        End Try

        Return lista
    End Function

    Private Function GetLista(ByVal _idCtaSap As String, ByVal _idTipoOrigen As String, ByVal _idMedioPago As String) As List(Of clbeCuentaSap)
        Dim objInput As New clbeCuentaSap()
        Dim objLista As New clbcCuentaSap()
        Dim lista As List(Of clbeCuentaSap) = Nothing

        objInput.pCuentaSapID = _idCtaSap
        objInput.pTipoOrigen = IIf(_idTipoOrigen = "--Todos--", String.Empty, _idTipoOrigen)
        objInput.pCodMedioPago = _idMedioPago

        Try
            lista = objLista.BusquedaCuentasSap(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar las cuentas sap.")
        End Try
        Return lista
    End Function

    Private Function GetListaMedioPago() As List(Of clbeMedioPago)
        Dim objInput As New clbeMedioPago()
        Dim objLista As New clbcMedioPago()
        Dim lista As List(Of clbeMedioPago) = Nothing

        objInput.pCodMedPago = Nothing
        objInput.pDescripcion = Nothing

        Try
            lista = objLista.BusquedaMedioPago(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar medios de pago.")
        End Try

        Return lista
    End Function

    Private Function GetDatos() As clbeCuentaSap
        Dim d As New clbeCuentaSap

        d.pCuentaSapID = CInt(Me.hddCodigo.Value)
        d.pTipoOrigen = Me.ddlTipoOrigen_v2.SelectedItem.ToString()
        d.pCodOrigen = Me.ddlOrigen_v2.SelectedValue.ToString()
        d.pCodMedioPago = Me.ddlMedioPago_v2.SelectedValue.ToString()
        d.pNroCuenta = Me.txtNroCuenta_v2.Text
        d.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()
        d.pUsuario = HttpContext.Current.Session("Login")
        Return d
    End Function

    Private Function GetDatosGrilla(ByVal sender As Object) As clbeCuentaSap
        Dim datosGrilla As New clbeCuentaSap

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaCtaSap_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaCtaSap_v1
                datosGrilla.pCuentaSapID = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pCodTipoOrigen = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pTipoOrigen = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pCodOrigen = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pDescOrigen = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pCodMedioPago = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pMedioPago = .DataKeys(fila).Values(6).ToString()
                datosGrilla.pNroCuenta = .DataKeys(fila).Values(7).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(8).ToString()
                datosGrilla.pUsuario = .DataKeys(fila).Values(11).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(10).ToString()
            End With
        Catch ex As Exception
            Utils.mensaje(Me, "Error al obtener datos de la grilla.")
        End Try

        Return datosGrilla
    End Function

    Private Function ValidarGuardar() As Boolean

        If (Me.ddlTipoOrigen_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione tipo origen.")
            Me.ddlTipoOrigen_v2.Focus()
            Return False
        End If

        If (Me.ddlOrigen_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione origen.")
            Me.ddlOrigen_v2.Focus()
            Return False
        End If

        If (Me.ddlMedioPago_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione medio de pago.")
            Me.ddlMedioPago_v2.Focus()
            Return False
        End If

        If (Me.txtNroCuenta_v2.Text.Length = 0) Then
            Utils.mensaje(Me, "Ingrese número de cuenta.")
            Me.txtNroCuenta_v2.Focus()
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
        Dim lista As List(Of clbeCuentaSap) = GetLista(Me.txtCodigo_v1.Text, Me.ddlTipoOrigen_v1.SelectedItem.ToString(), Me.ddlMedioPago_v1.SelectedValue.ToString())
        lista = (From p In lista Where p.pDescOrigen <> "" Select p).ToList()
        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE CUENTAS SAP")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo Origen</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Origen</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Medio de Pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro. Cuenta</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Creación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Creación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaCtaSap_v1
                For Each i As clbeCuentaSap In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pTipoOrigen.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescOrigen.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pMedioPago.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNroCuenta.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pUsuario.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pFechaCre.ToString & "</td>")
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
        Me.txtCodigo_v1.Focus()

        Call ComboMedioPago_mant(Me.ddlMedioPago_v1)
        Call ComboMedioPago_mant(Me.ddlMedioPago_v2)
        Call Combo(ConfigurationManager.AppSettings("codParametro_TipoOrigen"), "COD_PARAMETRO_DET", "DES_PARAMETRO_DET", Me.ddlTipoOrigen_v1)         ' 134 = Tipos de Origen
        Call Combo(ConfigurationManager.AppSettings("codParametro_TipoOrigen"), "COD_PARAMETRO_DET", "DES_PARAMETRO_DET", Me.ddlTipoOrigen_v2)         ' 134 = Tipos de Origen

        Me.ddlOrigen_v2.Items.Insert(0, "--Seleccione--")
        Me.ddlOrigen_v2.Items(0).Value = ""

        Call ComboEstado(Me.ddlEstado_v2)

        Call VisibleUserFechaMod(False)

    End Sub

    Private Sub LLenarOrigen(ByVal ddlTipoOrigen As DropDownList, ByVal ddlOrigen As DropDownList)
        Dim valueOrigen As String = Nothing

        If (ddlTipoOrigen.SelectedIndex > 0) Then
            valueOrigen = ddlTipoOrigen.SelectedValue
        Else
            valueOrigen = "-1"
        End If
        Call ComboOrigen(Me.ddlOrigen_v2, valueOrigen)
    End Sub

    Private Sub LLenarGrilla()
        With Me.gvListaCtaSap_v1
            Dim listCuentaSap As List(Of clbeCuentaSap)
            listCuentaSap = (From p In GetLista(Me.txtCodigo_v1.Text, Me.ddlTipoOrigen_v1.SelectedItem.ToString(), Me.ddlMedioPago_v1.SelectedValue.ToString())
                                       Where p.pDescOrigen <> ""
                                       Select p).ToList()
            '.DataSource = GetLista(Me.txtCodigo_v1.Text, Me.ddlTipoOrigen_v1.SelectedItem.ToString(), Me.ddlMedioPago_v1.SelectedValue.ToString())
            .DataSource = listCuentaSap
            .DataBind()

            Dim chkbox As CheckBox
            Dim iEstado As Int32 = Nothing

            For i As Integer = 0 To .Rows.Count - 1
                iEstado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())

                chkbox = .Rows(i).Cells(8).FindControl("chk")

                If (iEstado = 0) Then
                    chkbox.Checked = False
                Else
                    chkbox.Checked = True
                End If
            Next
        End With
    End Sub

    Private Sub Limpiar_v1()
        Me.txtCodigo_v1.Text = ""
        Me.ddlTipoOrigen_v1.SelectedIndex = 0
        Me.ddlMedioPago_v1.SelectedIndex = 0
        Me.gvListaCtaSap_v1.DataSource = Nothing
        Me.gvListaCtaSap_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.hddCodigo.Value = ""
        Me.ddlTipoOrigen_v2.SelectedIndex = 0
        Me.ddlOrigen_v2.SelectedIndex = 0
        Me.ddlMedioPago_v2.SelectedIndex = 0
        Me.txtNroCuenta_v2.Text = ""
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
        Dim objNeg As New clbcCuentaSap

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la cuenta sap", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcCuentaSap

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la cuenta sap", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal idCuentaSap As Int32, ByRef msgTecnico As String)
        Dim objNeg As New clbcCuentaSap

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(idCuentaSap)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la cuenta sap", Utils.Trx.Eliminar)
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

#Region "--- EVENTOS DE LA PAGINA ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not (Page.IsPostBack) Then
            Call Inicializar()
        End If
    End Sub

#End Region

#Region "--- EVENTOS ---"

    Private Sub ddlTipoOrigen_v2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoOrigen_v2.SelectedIndexChanged
        Call LLenarOrigen(sender, Me.ddlOrigen_v2)
    End Sub

    Private Sub btnSi_popup_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Codigo=" + Me.lblCodigo_popup.Text.Trim() + " | " + _
                "Tipo Origen=" + Me.lblTipoOrigen_popup.Text.Trim + " | " + _
                "ID Origen=" + Me.hddCodOrigen.Value.ToString() + " | " + _
                "ID MedioPago=" + Me.HddCodMedio.Value.ToString() + " | " + _
                "Nro Cuenta=" + Me.lblNroCuenta_popup.Text.Trim() + " | " + _
                "Estado=" + Me.hddEstado.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Convert.ToInt32(Me.lblCodigo_popup.Text.Trim()), vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaCtaSap_v1.SelectRow(-1)
    End Sub

    Private Sub btnGuardar_v2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Codigo=" + Me.hddCodigo.Value + " | " + _
                            "Tipo Pago=" + Me.ddlTipoOrigen_v2.SelectedItem.ToString() + " | " + _
                            "ID Origen=" + Me.ddlOrigen_v2.SelectedValue.ToString() + " | " + _
                            "ID MedioPago=" + Me.ddlMedioPago_v2.SelectedValue.ToString() + " | " + _
                            "Nro Cuenta=" + Me.txtNroCuenta_v2.Text + " | " + _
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
        Me.gvListaCtaSap_v1.SelectRow(-1)
        Me.ddlTipoOrigen_v1.SelectedIndex = -1
        Me.idTabla.Style.Add("display", "block")
        Me.gvListaCtaSap_v1.SetPageIndex(0)
        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub btnBuscar_v1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar_v1.Click
        Me.gvListaCtaSap_v1.PageIndex = 0
        Call LLenarGrilla()
        Me.idTabla.Style.Add("display", "block")
    End Sub

    Private Sub btnNuevo_v1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNuevo_v1.Click
        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Agregar"
        Call VisibleUserFechaMod(False)
        Me.hddOpcion.Value = Utils.Trx.Nuevo
        Call Limpiar_v2()
        Me.hddCodigo.Value = "0"
        Me.ddlEstado_v2.SelectedIndex = 1
        Me.ddlTipoOrigen_v2.Focus()
    End Sub

    Private Sub btnLimpiar_v1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar_v1.Click
        Call Limpiar_v1()
        Me.gvListaCtaSap_v1.PageIndex = 0
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Private Sub btnCancelar_v2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancelar_v2.Click
        Me.MultiView1.ActiveViewIndex = 0
        Me.hddOpcion.Value = ""
        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExportar_v1.Click
        If (Me.gvListaCtaSap_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Dim nombreArch As String = "RptCuentasSAP_" & Format(Now, "yyyyMMdd")
        CadReporte = New StringBuilder
        CadReporte.Append(GenerarExcel())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
    End Sub

    Private Sub ddl_v1_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMedioPago_v1.DataBound, ddlTipoOrigen_v1.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = ""
    End Sub

    Private Sub ddl_v2_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMedioPago_v2.DataBound, ddlOrigen_v2.DataBound, ddlEstado_v2.DataBound, ddlTipoOrigen_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub imgBtnModificar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        lblResulUser.Text = ""
        lblResulFechaMod.Text = ""

        Dim dato As clbeCuentaSap = GetDatosGrilla(sender)
        With dato
            Me.hddCodigo.Value = .pCuentaSapID
            Me.ddlTipoOrigen_v2.SelectedValue = .pCodTipoOrigen
            ComboOrigen(Me.ddlOrigen_v2, .pCodTipoOrigen)
            Me.ddlOrigen_v2.SelectedValue = .pCodOrigen
            Me.ddlMedioPago_v2.SelectedValue = .pCodMedioPago
            Me.txtNroCuenta_v2.Text = .pNroCuenta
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
        Me.ddlTipoOrigen_v2.Focus()
    End Sub

    Protected Sub imgBtnEliminar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Me.mpeSeleccion.Enabled = True
        Me.mpeSeleccion.Show()

        Dim dato As clbeCuentaSap = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = .pCuentaSapID
            Me.lblTipoOrigen_popup.Text = .pTipoOrigen
            Me.lblOrigen_popup.Text = .pDescOrigen
            Me.lblMedioPago_popup.Text = .pMedioPago
            Me.lblNroCuenta_popup.Text = .pNroCuenta
            Me.hddEstado.Value = .pEstado
            Me.hddCodOrigen.Value = .pCodOrigen
            Me.HddCodMedio.Value = .pCodMedioPago
        End With
    End Sub

#End Region

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaCtaSap_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaCtaSap_v1.PageCount) Then
                Me.gvListaCtaSap_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaCtaSap_v1.PageIndex = iNumPag - 0
            End If

            Call LLenarGrilla()
        End If
    End Sub

    Private Sub gvListaCacs_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaCtaSap_v1.PageIndexChanging
        Try
            Me.gvListaCtaSap_v1.PageIndex = e.NewPageIndex
            Call LLenarGrilla()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub gvListaCacs_v1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaCtaSap_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaCtaSap_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvListaCtaSap_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvListaCtaSap_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaCtaSap_v1.PageIndex + 1
        End If
    End Sub

#End Region

End Class