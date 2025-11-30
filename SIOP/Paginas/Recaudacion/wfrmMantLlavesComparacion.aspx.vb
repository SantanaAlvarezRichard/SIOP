Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Net

Public Class wfrmMantLlavesComparacion
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantLlavesComparacion))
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

    Private Sub ComboEntidadServicio_Busqueda(ByVal _ddl As DropDownList, ByVal _opcion As Int32, ByVal _idEntidad As Int32)
        Try
            Dim objNeg As New clbcRelacionEntidadRec()
            Dim lista As List(Of clbeRelacionEntidadRec) = GetListaBusqueda(_opcion, _idEntidad)
            lista = (From item In lista Where item.pDescripEntidad <> "" Select item).ToList()
            With _ddl
                .DataSource = lista
                .DataValueField = "pIdEntidad"
                .DataTextField = "pDescripEntidad"
                .DataBind()
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Entidad.")
        End Try
    End Sub

    Private Sub ComboEntidad_mant(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcEntidadRec()
            Dim lista As List(Of clbeEntidadRec) = GetListaEntidad()
            lista = (From item In lista Where item.pEstado = 1 And item.pDescripEntRec <> "" Order By item.pDescripEntRec Ascending Select item).ToList()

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

    Private Sub ComboServicio_mant(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcTipoPago()
            Dim lista As List(Of clbeTipoPago) = GetListaServicios()
            lista = (From item In lista Where item.pEstado = 1 Order By item.pTipoPagoDescripcion Ascending Select item).ToList()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pTipoPagoID"
                    .DataTextField = "pTipoPagoDescripcion"
                    .DataBind()
                End With
            Else
                _ddl.Items.Clear()
                _ddl.Items.Insert(0, "--Seleccione--")
                _ddl.Items(0).Value = ""
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Servicio.")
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

#End Region


#Region "--- FUNCIONES ---"

    Private Function GetListaBusqueda(ByVal opcion As Integer, ByVal idEntidad As Integer) As List(Of clbeRelacionEntidadRec)
        Dim objInput As New clbeRelacionEntidadRec()
        Dim objLista As New clbcRelacionEntidadRec()
        Dim lista As List(Of clbeRelacionEntidadRec) = Nothing

        Try
            objInput.pOpcion = opcion
            objInput.pIdEntidad = idEntidad
            lista = objLista.LLenarComboEntidadRec(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar las llaves de comparación.")
        End Try

        Return lista
    End Function

    Private Function GetLista(ByVal _idRelacionEntServ As String, ByVal _idEntidad As String, ByVal _idServicio As String) As List(Of clbeRelacionEntidadRec)
        Dim objInput As New clbeRelacionEntidadRec()
        Dim objLista As New clbcRelacionEntidadRec()
        Dim lista As List(Of clbeRelacionEntidadRec) = Nothing

        objInput.pRelacionEntidadRecID = _idRelacionEntServ
        objInput.pIdEntidad = _idEntidad
        objInput.pIdServicio = _idServicio

        Try
            lista = objLista.BusquedaRelacionEntidadRec(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar las llaves de comparación.")
        End Try

        Return lista
    End Function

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
            SIOP.Utils.mensaje(Me, "Error al listar entidades.")
        End Try

        Return lista
    End Function

    Private Function GetListaServicios() As List(Of clbeTipoPago)
        Dim objInput As New clbeTipoPago()
        Dim objLista As New clbcTipoPago()
        Dim lista As List(Of clbeTipoPago) = Nothing

        objInput.pTipoPagoID = Nothing
        objInput.pTipoPagoDescripcion = Nothing

        Try
            lista = objLista.BusquedaTipoPagoActivos(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar servicios.")
        End Try

        Return lista
    End Function

    Private Function GetCod() As String
        Dim objOut As New clbcRelacionEntidadRec()
        Return objOut.ObtenerCodigo().ToString()
    End Function

    Private Function GetDatos() As clbeRelacionEntidadRec
        Dim d As New clbeRelacionEntidadRec

        d.pRelacionEntidadRecID = Me.txtCodigo_v2.Text.Trim()
        d.pIdEntidad = Me.ddlEntidad_v2.SelectedValue
        d.pIdServicio = Me.ddlServicio_v2.SelectedValue
        d.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()
        d.pNivelID = Me.ddlNivel_v2.SelectedValue.ToString()
        d.pCampoID = Me.ddlCampo_v2.SelectedValue.ToString()
        d.pAgrupador = IIf(Me.chkAgrupado_v2.Checked, 1, 0)
        d.pUsuario = HttpContext.Current.Session("Login")

        Return d
    End Function

    Private Function GetDatosGrilla(ByVal sender As Object) As clbeRelacionEntidadRec
        Dim datosGrilla As New clbeRelacionEntidadRec

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaRelacionEntServ_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaRelacionEntServ_v1
                datosGrilla.pRelacionEntidadRecID = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pIdEntidad = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pDescripEntidad = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pIdServicio = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pDescripServicio = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pUsuario = .DataKeys(fila).Values(13).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(7).ToString()
                datosGrilla.pNivelID = .DataKeys(fila).Values(8).ToString()
                datosGrilla.pNivel = .DataKeys(fila).Values(9).ToString()
                datosGrilla.pCampoID = .DataKeys(fila).Values(10).ToString()
                datosGrilla.pCampo = .DataKeys(fila).Values(11).ToString()
                datosGrilla.pAgrupador = .DataKeys(fila).Values(12).ToString()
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

        If (Me.ddlServicio_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Servicio.")
            Me.ddlEstado_v2.Focus()
            Return False
        End If

        If (Me.ddlNivel_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione nivel.")
            Me.ddlNivel_v2.Focus()
            Return False
        End If

        If (Me.ddlCampo_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione campo.")
            Me.ddlCampo_v2.Focus()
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
        Dim lista As List(Of clbeRelacionEntidadRec) = GetLista(Me.txtCodigo_v1.Text, Me.ddlEntidad_v1.SelectedValue, Me.ddlServicio_v1.SelectedValue)

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE LLAVES DE COMPARACIÓN")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo pago</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nivel</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Campo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Agrupado</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Creación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Creación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaRelacionEntServ_v1
                For Each i As clbeRelacionEntidadRec In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripEntidad.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripServicio.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNivel.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCampo.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & IIf(i.pAgrupador.ToString() = "1", "Si", "NO") & "</td>")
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
        Call ComboEntidadServicio_Busqueda(Me.ddlEntidad_v1, 1, 0)

        If ddlEntidad_v1.Items.Count = 0 Then
            Me.ddlEntidad_v1.Items.Insert(0, "--Todos--")
            Me.ddlEntidad_v1.Items(0).Value = ""
        End If

        Me.ddlServicio_v1.Items.Insert(0, "--Todos--")
        Me.ddlServicio_v1.Items(0).Value = ""

        Call ComboEntidad_mant(Me.ddlEntidad_v2)
        Call ComboServicio_mant(Me.ddlServicio_v2)
        Call Combo(ConfigurationManager.AppSettings("codParametro_Nivel"), "COD_PARAMETRO_DET", "DES_PARAMETRO_DET", Me.ddlCampo_v2)         ' 133 = Nivel de comparacion
        Call Combo(ConfigurationManager.AppSettings("codParametro_Campo"), "COD_PARAMETRO_DET", "DES_PARAMETRO_DET", Me.ddlNivel_v2)         ' 132 = Campos a comparar
        Call ComboEstado(Me.ddlEstado_v2)

        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub LLenarServicio(ByVal ddlEntidad As DropDownList, ByVal ddlServicio As DropDownList)
        Dim valueEntidad As String = Nothing

        If ddlEntidad.SelectedIndex > 0 Then
            valueEntidad = ddlEntidad.SelectedValue
        Else
            valueEntidad = "0"
        End If

        Call ComboEntidadServicio_Busqueda(Me.ddlServicio_v1, 2, valueEntidad)
    End Sub

    Private Sub LLenarGrilla()
        With Me.gvListaRelacionEntServ_v1
            .DataSource = GetLista(Me.txtCodigo_v1.Text, Me.ddlEntidad_v1.SelectedValue, Me.ddlServicio_v1.SelectedValue)
            .DataBind()

            Dim chkbox As CheckBox
            Dim chkAgrupado As CheckBox
            Dim iEstado As Int32 = Nothing
            Dim iAgrupado As Int32 = Nothing

            For i As Integer = 0 To .Rows.Count - 1
                iEstado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                iAgrupado = Convert.ToInt32(.DataKeys(i).Values("pAgrupador").ToString())

                chkAgrupado = .Rows(i).Cells(5).FindControl("chkAgrupado")
                chkbox = .Rows(i).Cells(8).FindControl("chk")

                If (iEstado = 0) Then
                    chkbox.Checked = False
                Else
                    chkbox.Checked = True
                End If

                If (iAgrupado = 0) Then
                    chkAgrupado.Checked = False
                Else
                    chkAgrupado.Checked = True
                End If
            Next
        End With
    End Sub

    Private Sub Limpiar_v1()
        Me.txtCodigo_v1.Text = ""
        Me.ddlEntidad_v1.SelectedIndex = 0
        Call ComboEntidadServicio_Busqueda(Me.ddlServicio_v1, 2, "0")
        Me.gvListaRelacionEntServ_v1.DataSource = Nothing
        Me.gvListaRelacionEntServ_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigo_v2.Text = ""
        Me.ddlEntidad_v2.SelectedIndex = 0
        Me.ddlServicio_v2.SelectedIndex = 0
        Me.ddlNivel_v2.SelectedIndex = 0
        Me.ddlCampo_v2.SelectedIndex = 0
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
        Dim objNeg As New clbcRelacionEntidadRec

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la llave de comparación", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcRelacionEntidadRec

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la llave de comparación", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal idRelacionEntServ As Int32, ByRef msgTecnico As String)
        Dim objNeg As New clbcRelacionEntidadRec

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(idRelacionEntServ)
            Utils.GetRespuesta(Me, objOutput.pCodError, "la llave de comparación", Utils.Trx.Eliminar)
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

    Protected Sub ddl_v1_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEntidad_v1.DataBound, ddlServicio_v1.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddl_v2_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEntidad_v2.DataBound, ddlServicio_v2.DataBound, ddlEstado_v2.DataBound, ddlNivel_v2.DataBound, ddlCampo_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddlEntidad_v1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEntidad_v1.SelectedIndexChanged
        Call LLenarServicio(sender, Me.ddlServicio_v1)
    End Sub

    Protected Sub btnBuscar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar_v1.Click
        Me.gvListaRelacionEntServ_v1.PageIndex = 0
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
        Me.gvListaRelacionEntServ_v1.PageIndex = 0
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Protected Sub imgBtnModificar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        lblResulUser.Text = ""
        lblResulFechaMod.Text = ""

        Dim dato As clbeRelacionEntidadRec = GetDatosGrilla(sender)
        With dato
            Me.txtCodigo_v2.Text = .pRelacionEntidadRecID
            Me.ddlEntidad_v2.SelectedValue = .pIdEntidad
            Me.ddlServicio_v2.SelectedValue = .pIdServicio
            Me.ddlEstado_v2.SelectedValue = .pEstado
            Me.ddlNivel_v2.SelectedValue = .pNivelID
            Me.ddlCampo_v2.SelectedValue = .pCampoID
            Me.chkAgrupado_v2.Checked = IIf(.pAgrupador = 1, True, False)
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

        Dim dato As clbeRelacionEntidadRec = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = .pRelacionEntidadRecID
            Me.lblEntidad_popup.Text = .pDescripEntidad
            Me.lblServicio_popup.Text = .pDescripServicio
            Me.lblNivel_popup.Text = .pNivel
            Me.lblCampo_popup.Text = .pCampo
            Me.HiddenFieldIndexGrilla.Value = .pEstado
            Me.HiddenFieldIdEntidad.Value = .pIdEntidad
            Me.HiddenFieldIdServicio.Value = .pIdServicio
            Me.HiddenFieldIdNivel.Value = .pNivelID
            Me.HiddenFieldIdCampo.Value = .pCampoID
            Me.HiddenFieldAgrupado.Value = .pAgrupador
        End With
    End Sub

    Protected Sub btnSi_popup_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Codigo=" + Me.lblCodigo_popup.Text.Trim() + " | " + _
                        "ID Entidad=" + Me.HiddenFieldIdEntidad.Value.ToString() + " | " + _
                        "ID Servicio=" + Me.HiddenFieldIdServicio.Value.ToString() + " | " + _
                        "ID Nivel=" + Me.HiddenFieldIdNivel.Value.ToString() + " | " + _
                        "ID Campo=" + Me.HiddenFieldIdCampo.Value.ToString() + " | " + _
                        "Agrupado=" + Me.HiddenFieldAgrupado.Value.ToString() + " | " + _
                        "Estado=" + Me.HiddenFieldIndexGrilla.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Convert.ToInt32(Me.lblCodigo_popup.Text.Trim()), vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaRelacionEntServ_v1.SelectRow(-1)
    End Sub

    '*************************************** 

    Protected Sub btnGuardar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Codigo=" + Me.txtCodigo_v2.Text.Trim() + " | " + _
                            "ID Entidad=" + Me.ddlEntidad_v2.SelectedValue + " | " + _
                            "ID Servicio=" + Me.ddlServicio_v2.SelectedValue + " | " + _
                            "ID Nivel=" + Me.ddlNivel_v2.SelectedValue + " | " + _
                            "ID Campo=" + Me.ddlCampo_v2.SelectedValue + " | " + _
                            "Agrupado=" + Me.chkAgrupado_v2.Checked.ToString() + " | " + _
                            "Estado=" + Me.ddlEstado_v2.SelectedValue.ToString()

            If (Me.hddOpcion.Value = Utils.Trx.Nuevo) Then
                Call Agregar(vp_msgTecnico)
                Call Limpiar_v1()
                Me.gvListaRelacionEntServ_v1.SetPageIndex(0)
                vp_accion = ConfigurationManager.AppSettings("accionInserto").ToString()

                'Dim oIdentidad As String = Me.ddlEntidad_v2.SelectedValue
                'If oIdentidad <> "" Then
                '    Me.ddlEntidad_v1.SelectedValue = Integer.Parse(oIdentidad)
                'End If

            ElseIf (Me.hddOpcion.Value = Utils.Trx.Modificar) Then
                Dim idEntidad As String = Me.ddlEntidad_v1.SelectedValue.ToString()
                If idEntidad <> "" Then
                    Me.ddlEntidad_v1.SelectedValue = Integer.Parse(idEntidad)
                End If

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
        'Me.gvListaRelacionEntServ_v1.SelectRow(-1)
        Call ComboEntidadServicio_Busqueda(Me.ddlEntidad_v1, 1, 0)
        'Me.ddlEntidad_v1.SelectedIndex = -1
        'Me.ddlServicio_v1.SelectedIndex = -1
        'Me.gvListaRelacionEntServ_v1.SetPageIndex(0)
        Me.idTabla.Style.Add("display", "block")
        Call VisibleUserFechaMod(False)

        If (Me.hddOpcion.Value = Utils.Trx.Nuevo) Then
            Call Inicializar()
        End If

    End Sub

    Protected Sub btnCancelar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar_v2.Click
        Me.MultiView1.ActiveViewIndex = 0
        Me.hddOpcion.Value = ""
        Call VisibleUserFechaMod(False)
    End Sub

#End Region

    Protected Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar_v1.Click
        If (Me.gvListaRelacionEntServ_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        ' EXPORTA A UN ARCHIOVO EXCEL
        Dim nombreArch As String = "RptLlavesDeComparacion_" & Format(Now, "yyyyMMdd")
        CadReporte = New StringBuilder
        CadReporte.Append(GenerarExcel())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
    End Sub

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaRelacionEntServ_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaRelacionEntServ_v1.PageCount) Then
                Me.gvListaRelacionEntServ_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaRelacionEntServ_v1.PageIndex = iNumPag - 0
            End If

            Call LLenarGrilla()
        End If
    End Sub

    Private Sub gvListaEntRec_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaRelacionEntServ_v1.PageIndexChanging
        Try
            Me.gvListaRelacionEntServ_v1.PageIndex = e.NewPageIndex
            Call LLenarGrilla()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub gvListaEntRec_v1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaRelacionEntServ_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaRelacionEntServ_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvListaRelacionEntServ_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvListaRelacionEntServ_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaRelacionEntServ_v1.PageIndex + 1
        End If
    End Sub

#End Region
End Class