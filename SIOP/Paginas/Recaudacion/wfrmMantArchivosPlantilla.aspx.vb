Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Net

Public Class wfrmMantArchivosPlantilla
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantArchivosPlantilla))
    Private CadReporte As StringBuilder = Nothing
    Private ip As String = Dns.GetHostEntry(My.Computer.Name).AddressList.FirstOrDefault(Function(i) i.AddressFamily = Sockets.AddressFamily.InterNetwork).ToString()
    Private hostname As String = Dns.GetHostName()

#End Region


#Region "--- LLENAR COMBOS ---"

    Private Property txtFormatoFecha_v2 As Object

    Private Property txtFlagFechaCab_v2 As Object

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
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Entidad.")
        End Try
    End Sub

    Private Sub ComboMonedas(ByVal _ddl As DropDownList)
        Dim objInput As New clbeMoneda()
        Dim objLista As New clbcMoneda()
        Dim lista As List(Of clbeMoneda) = Nothing

        Try
            objInput.pEstado = 1

            lista = objLista.BusquedaMonedasActivos(objInput)

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pMonedaID"
                    .DataTextField = "pNombreLargo"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al listar las monedas.")
        End Try
    End Sub

#End Region


#Region "--- FUNCIONES ---"

    Private Function GetLista(ByVal _id As String, ByVal _nomnbArchivo As String, ByVal _tipoArchivo As String) As List(Of clbeArchPlantilla)
        Dim objInput As New clbeArchPlantilla()
        Dim objLista As New clbcArchPlantilla()
        Dim lista As List(Of clbeArchPlantilla) = Nothing

        objInput.pCabArchivoID = _id
        objInput.pNombreArchivo = _nomnbArchivo
        objInput.pFlgTipoEstructura = _tipoArchivo

        Try
            lista = objLista.BusquedaCabArchivo(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Cab Archivos.")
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
            SIOP.Utils.mensaje(Me, "Error al listar Entidades Recaudadoras.")
        End Try

        Return lista
    End Function

    Private Function GetCod() As String
        Dim objOut As New clbcArchPlantilla()
        Return objOut.ObtenerCodigo().ToString()
    End Function

    Private Function GetOpcionHora() As Int32
        Dim objOut As New clbcArchPlantilla()
        Return objOut.OpcionHora(Me.ddlFormatoFechaReg_v2.SelectedValue)
    End Function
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
                _ddl.Items.Insert(0, "--Todos--")
                _ddl.Items(0).Value = ""
            End If

            _ddl.Items.Insert(0, "--Todos--")
            _ddl.Items(0).Value = ""

        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Servicio.")
        End Try
    End Sub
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

    Private Function GetDatos() As clbeArchPlantilla
        Dim d As New clbeArchPlantilla

        d.pCabArchivoID = Me.txtCodigo_v2.Text.Trim()
        d.pIdEntidad = Me.ddlEntidad_v2.SelectedValue.ToString()
        d.pNombreArchivo = Me.txtNombreArchivo_v2.Text.Trim.ToUpper()
        d.pRuta = Me.txtRutaLinux_v2.Text.Trim()
        d.pRutaWindows = Me.txtRutaWindows_v2.Text.Trim()
        d.pFlgTipoEstructura = Me.ddlTipoArchivo_v2.SelectedValue.ToString()
        d.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()
        d.pUsuario = HttpContext.Current.Session("Login")

        d.pFormatoFec = Me.ddlFormatoFecha_v2.SelectedValue.ToString()
        d.pFormatoFecReg = Me.ddlFormatoFechaReg_v2.SelectedValue.ToString()

        Dim flagHora As String = "0"
        If (Me.chkFlagHora.Checked) Then
            flagHora = "1"
        End If
        d.pFlagHora = flagHora

        d.pFlagFechaCab = Me.ddlUbicacionFechaPago_v2.SelectedValue.ToString()
        d.pCtaCorr = Me.txtCtaCorriente_v2.Text.Trim()

        d.pFlgidt = Me.ddlFlagIDT_det.SelectedValue.ToString()
        d.pFlgDet = Me.ddlFlagDetalle_det.SelectedValue.ToString()
        d.pLDet = Me.txtDetalledet_det.Text

        d.pTipMon = Me.ddlTipoMon_v2.SelectedValue.ToString()

        d.pTipoPago = ddlTipPago_v2.SelectedValue

        Return d
    End Function

    Private Function GetDatosGrilla(ByVal sender As Object) As clbeArchPlantilla
        Dim datosGrilla As New clbeArchPlantilla

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaCabArchivo_v1.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''
            With Me.gvListaCabArchivo_v1
                datosGrilla.pCabArchivoID = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pIdEntidad = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pDescripEntidad = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pNombreArchivo = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pRuta = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pRutaWindows = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pFlgTipoEstructura = .DataKeys(fila).Values(6).ToString()
                datosGrilla.pUsuario = .DataKeys(fila).Values(15).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(8).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(9).ToString()

                datosGrilla.pFormatoFec = .DataKeys(fila).Values(10).ToString()
                datosGrilla.pFormatoFecReg = .DataKeys(fila).Values(11).ToString()
                datosGrilla.pFlagHora = .DataKeys(fila).Values(12).ToString()
                datosGrilla.pFlagFechaCab = .DataKeys(fila).Values(13).ToString()
                datosGrilla.pCtaCorr = .DataKeys(fila).Values(14).ToString()

                datosGrilla.pFlgidt = .DataKeys(fila).Values(17).ToString()
                datosGrilla.pFlgDet = .DataKeys(fila).Values(18).ToString()
                datosGrilla.pLDet = .DataKeys(fila).Values(19).ToString()

                datosGrilla.pTipMon = .DataKeys(fila).Values(20).ToString()

                datosGrilla.pTipoPago = .DataKeys(fila).Values(21).ToString()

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

        If (Me.txtNombreArchivo_v2.Text.Length = 0) Then
            Utils.mensaje(Me, "Ingrese Nombre Archivo.")
            Me.txtNombreArchivo_v2.Focus()
            Return False
        End If

    

        If (Me.ddlEstado_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Estado.")
            Me.ddlEstado_v2.Focus()
            Return False
        End If

        If (Me.chkFlagHora.Checked = True AndAlso GetOpcionHora() = 0) Then ' con hora
            Utils.mensaje(Me, "Seleccione Formato Fecha Reg. con Hora")
            Me.ddlFormatoFechaReg_v2.Focus()
            Return False

        ElseIf (Me.chkFlagHora.Checked = False AndAlso GetOpcionHora() = 1) Then ' sin hora
            Utils.mensaje(Me, "Seleccione Formato Fecha Reg. sin Hora")
            Me.ddlFormatoFechaReg_v2.Focus()
            Return False
        End If

        If (Me.ddlFlagIDT_det.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Flag de cabezario de archivo.")
            Me.ddlEstado_v2.Focus()
            Return False
        End If

        If (Me.ddlFlagDetalle_det.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione flag de detalle.")
            Me.ddlEstado_v2.Focus()
            Return False
        End If

        If ddlFlagDetalle_det.SelectedValue = "1" Then
            If Me.txtDetalledet_det.Text.Trim() = String.Empty Then
                Utils.mensaje(Me, "Ingrese descripción detalle")
                Me.ddlEstado_v2.Focus()
                Return False
            End If
        End If

        Return True
    End Function

    Private Function GenerarExcel() As String
        Dim lResult As New StringBuilder
        Dim lista As List(Of clbeArchPlantilla) = GetLista(Me.txtCodigo_v1.Text, Me.txtNombreArchivo_v1.Text, Me.ddlTipoArchivo_v1.SelectedValue.ToString)

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE ARCHIVOS")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre de Archivo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Ruta</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Ruta Windows</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Creación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Creación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaCabArchivo_v1
                For Each i As clbeArchPlantilla In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pDescripEntidad.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNombreArchivo.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pRuta.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pRutaWindows.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pFlgTipoEstructura.ToString & "</td>")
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
        Call ComboEstado(Me.ddlEstado_v2)
        Call VisibleUserFechaMod(False)

        Call ComboEntidad(Me.ddlEntidad_v2)

        Call Combo(ConfigurationManager.AppSettings("codParametro_FormatoFechas"), "VALOR", "DES_PARAMETRO_DET", Me.ddlFormatoFecha_v2)    ' 86 = Formato Fechas
        Call Combo(ConfigurationManager.AppSettings("codParametro_FormatoFechas"), "VALOR", "DES_PARAMETRO_DET", Me.ddlFormatoFechaReg_v2)    ' 86 = Formato Fechas
        Call Combo(ConfigurationManager.AppSettings("codParametro_UbicacionFechaPago"), "VALOR", "DES_PARAMETRO_DET", Me.ddlUbicacionFechaPago_v2)    ' 87 = ubicacion fecha pago

        Call Combo(ConfigurationManager.AppSettings("codParametro_TipoArchivo"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoArchivo_v1)    ' 90 = tipo de archivo
        Call Combo(ConfigurationManager.AppSettings("codParametro_TipoArchivo"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoArchivo_v2)    ' 90 = tipo de archivo

        'agregado
        Call Combo(ConfigurationManager.AppSettings("codParametro_FlagCabezarioArchivo"), "VALOR", "DES_PARAMETRO_DET", Me.ddlFlagIDT_det)    ' 159 = tipo de archivo
        Call Combo(ConfigurationManager.AppSettings("codParametro_FlagDetalleArchivo"), "VALOR", "DES_PARAMETRO_DET", Me.ddlFlagDetalle_det)    ' 160 = tipo de archivo

        Call ComboMonedas(Me.ddlTipoMon_v2)
        Call ComboServicio_mant(Me.ddlTipPago_v2)

    End Sub

    Private Sub LLenarGrilla()
        With Me.gvListaCabArchivo_v1
            .DataSource = GetLista(Me.txtCodigo_v1.Text, Me.txtNombreArchivo_v1.Text, Me.ddlTipoArchivo_v1.SelectedValue.ToString)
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
        Me.txtCodigo_v1.Text = ""
        Me.txtNombreArchivo_v1.Text = ""
        Me.ddlTipoArchivo_v1.SelectedIndex = 0
        Me.gvListaCabArchivo_v1.DataSource = Nothing
        Me.gvListaCabArchivo_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigo_v2.Text = ""
        Me.ddlEntidad_v2.SelectedIndex = 0
        Me.txtNombreArchivo_v2.Text = ""
        Me.txtRutaLinux_v2.Enabled = False
        Me.txtRutaWindows_v2.Enabled = False
        Me.txtCtaCorriente_v2.Text = ""
        Me.ddlTipoArchivo_v2.SelectedIndex = 0
        Me.ddlEstado_v2.SelectedIndex = 0
        Me.ddlFormatoFecha_v2.SelectedIndex = 0
        Me.ddlFormatoFechaReg_v2.SelectedIndex = 0
        Me.chkFlagHora.Checked = False
        Me.chkRutaLinux.Checked = False
        Me.chkRutaWindows.Checked = False
        Me.chkCtaCorriente.Checked = False
        Me.ddlUbicacionFechaPago_v2.SelectedIndex = 0
        Me.ddlFlagIDT_det.SelectedIndex = 0
        Me.ddlFlagDetalle_det.SelectedIndex = 0
        Me.txtDetalledet_det.Text = String.Empty
        Me.txtDetalledet_det.Enabled = False
        Me.ddlTipoMon_v2.SelectedIndex = 0
        Me.ddlTipPago_v2.SelectedIndex = 0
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
        Dim objNeg As New clbcArchPlantilla

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Archivo", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcArchPlantilla

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Archivo", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal id As Int32, ByRef msgTecnico As String)
        Dim objNeg As New clbcArchPlantilla

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(id)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Archivo", Utils.Trx.Eliminar)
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
        Me.gvListaCabArchivo_v1.PageIndex = 0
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

        Me.txtRutaLinux_v2.Text = ConfigurationManager.AppSettings("rutaLinux")
        Me.txtRutaWindows_v2.Text = ConfigurationManager.AppSettings("rutaWindows")
        Me.ddlEstado_v2.SelectedIndex = 1
    End Sub

    Protected Sub btnLimpiar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar_v1.Click
        Call Limpiar_v1()
        Me.gvListaCabArchivo_v1.PageIndex = 0
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Protected Sub imgBtnModificar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        lblResulUser.Text = ""
        lblResulFechaMod.Text = ""

        Dim dato As clbeArchPlantilla = GetDatosGrilla(sender)
        With dato
            Me.txtCodigo_v2.Text = .pCabArchivoID
            Me.ddlEntidad_v2.SelectedValue = .pIdEntidad
            Me.txtNombreArchivo_v2.Text = .pNombreArchivo
            Me.txtRutaLinux_v2.Text = .pRuta
            Me.txtRutaWindows_v2.Text = .pRutaWindows
            Me.ddlTipoArchivo_v2.SelectedValue = .pFlgTipoEstructura
            Me.ddlEstado_v2.SelectedValue = .pEstado
            Me.lblResulUser.Text = .pUsuario
            Me.lblResulFechaMod.Text = .pFechaMod

            Me.ddlFlagIDT_det.SelectedValue = .pFlgidt
            Me.ddlFlagDetalle_det.SelectedValue = .pFlgDet
            Me.txtDetalledet_det.Text = .pLDet

            Me.ddlFormatoFecha_v2.SelectedValue = .pFormatoFec
            Me.ddlFormatoFechaReg_v2.SelectedValue = .pFormatoFecReg

            Dim flagHora As String = .pFlagHora
            If (flagHora = "0") Then
                Me.chkFlagHora.Checked = False
            Else
                Me.chkFlagHora.Checked = True
            End If

            If .pFlgDet <> "1" Then
                Me.txtDetalledet_det.Enabled = False
            Else
                Me.txtDetalledet_det.Enabled = True
            End If

            Me.ddlUbicacionFechaPago_v2.SelectedValue = .pFlagFechaCab
            Me.ddlTipoMon_v2.SelectedValue = .pTipMon

            Me.txtCtaCorriente_v2.Text = .pCtaCorr


            If (.pTipoPago <> "") Then
                Me.ddlTipPago_v2.SelectedValue = .pTipoPago
            Else
                Me.ddlTipPago_v2.SelectedIndex = 0
            End If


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

        Dim dato As clbeArchPlantilla = GetDatosGrilla(sender)
        With dato
            Me.lblCodigo_popup.Text = .pCabArchivoID
            Me.lblEntidad_popup.Text = .pDescripEntidad
            Me.lblNombArchivo_popup.Text = .pNombreArchivo
            Me.lblRutaLinux_popup.Text = .pRuta
            Me.lblRutaWindows_popup.Text = .pRutaWindows
            Me.lblTipoArchivo_popup.Text = .pFlgTipoEstructura
            Me.hddEstado.Value = .pEstado
        End With
    End Sub

    Protected Sub btnSi_popup_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Código=" + Me.lblCodigo_popup.Text + " | " + _
                        "Entidad=" + Me.lblEntidad_popup.Text + " | " + _
                        "Nombre Archivo=" + Me.lblNombArchivo_popup.Text + " | " + _
                        "Ruta Linux=" + Me.lblRutaLinux_popup.Text + " | " + _
                        "Ruta Windows=" + Me.lblRutaWindows_popup.Text + " | " + _
                        "Tipo Arch=" + Me.lblTipoArchivo_popup.Text + " | " + _
                        "Estado=" + Me.hddEstado.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Call Eliminar(Convert.ToInt32(Me.lblCodigo_popup.Text.Trim()), vp_msgTecnico)
        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaCabArchivo_v1.SelectRow(-1)
    End Sub

    '***************************************

    Protected Sub ddl_v1_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlTipoArchivo_v1.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddl_v2_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEstado_v2.DataBound, ddlEntidad_v2.DataBound, ddlFormatoFecha_v2.DataBound, ddlFormatoFechaReg_v2.DataBound, ddlUbicacionFechaPago_v2.DataBound, ddlTipoArchivo_v2.DataBound, ddlFlagIDT_det.DataBound, ddlFlagDetalle_det.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnGuardar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Código=" + Me.txtCodigo_v2.Text + " | " + _
                            "Entidad=" + Me.ddlEntidad_v2.SelectedValue + " | " + _
                            "Nombre Archivo=" + Me.txtNombreArchivo_v2.Text + " | " + _
                            "Ruta Linux=" + Me.txtRutaLinux_v2.Text + " | " + _
                            "Ruta Windows=" + Me.txtRutaWindows_v2.Text + " | " + _
                            "Tipo Arch=" + Me.ddlTipoArchivo_v2.SelectedValue + " | " + _
                            "Estado=" + Me.ddlEstado_v2.SelectedValue

            If (Me.hddOpcion.Value = Utils.Trx.Nuevo) Then
                Call Agregar(vp_msgTecnico)
                Call Limpiar_v1()
                vp_accion = ConfigurationManager.AppSettings("accionInserto").ToString()

            ElseIf (Me.hddOpcion.Value = Utils.Trx.Modificar) Then
                Call Modificar(vp_msgTecnico)
                vp_accion = ConfigurationManager.AppSettings("accionModifico").ToString()

            End If

            vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            Call Limpiar_v2()
            Me.MultiView1.ActiveViewIndex = 0
            Call LLenarGrilla()
            Me.gvListaCabArchivo_v1.SelectRow(-1)
            Me.idTabla.Style.Add("display", "block")
            Me.gvListaCabArchivo_v1.SetPageIndex(0)
            Call VisibleUserFechaMod(False)
        End If
    End Sub

    Protected Sub btnCancelar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar_v2.Click
        Me.MultiView1.ActiveViewIndex = 0
        Me.hddOpcion.Value = ""
        Call VisibleUserFechaMod(False)
    End Sub

    Protected Sub chkRutaLinux_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkRutaLinux.CheckedChanged
        If (sender.checked) Then
            Me.txtRutaLinux_v2.Enabled = True
        Else
            Me.txtRutaLinux_v2.Enabled = False
        End If
    End Sub

    Protected Sub chkRutaWindows_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkRutaWindows.CheckedChanged
        If (sender.checked) Then
            Me.txtRutaWindows_v2.Enabled = True
        Else
            Me.txtRutaWindows_v2.Enabled = False
        End If
    End Sub

    Protected Sub chkCtaCorriente_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkCtaCorriente.CheckedChanged
        If (sender.checked) Then
            Me.txtCtaCorriente_v2.Enabled = True
        Else
            Me.txtCtaCorriente_v2.Enabled = False
        End If
    End Sub

    Private Sub ddlTipoMon_v2_DataBound(sender As Object, e As System.EventArgs) Handles ddlTipoMon_v2.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = "0"
    End Sub

#End Region

    Protected Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar_v1.Click
        If (Me.gvListaCabArchivo_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Dim nombreArch As String = "RptArchivos_" & Format(Now, "yyyyMMdd")
        CadReporte = New StringBuilder
        CadReporte.Append(GenerarExcel())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
    End Sub

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaCabArchivo_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaCabArchivo_v1.PageCount) Then
                Me.gvListaCabArchivo_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaCabArchivo_v1.PageIndex = iNumPag - 0
            End If

            Call LLenarGrilla()
        End If
    End Sub

    Private Sub gvListaEntRec_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaCabArchivo_v1.PageIndexChanging
        Try
            Me.gvListaCabArchivo_v1.PageIndex = e.NewPageIndex
            Call LLenarGrilla()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub gvListaEntRec_v1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaCabArchivo_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaCabArchivo_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvListaCabArchivo_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvListaCabArchivo_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaCabArchivo_v1.PageIndex + 1
        End If
    End Sub

#End Region

    
End Class