Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Net

Public Class wfrmMantArchivoEstructura
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantArchivoEstructura))
    Private CadReporte As StringBuilder = Nothing
    Private ip As String = Dns.GetHostEntry(My.Computer.Name).AddressList.FirstOrDefault(Function(i) i.AddressFamily = Sockets.AddressFamily.InterNetwork).ToString()
    Private hostname As String = Dns.GetHostName()

#End Region


#Region "--- LLENAR COMBOS ---"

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

#End Region


#Region "--- FUNCIONES ---"

    Private Function GetListaCabArchivo()
        Dim objInput As New clbeArchPlantilla()
        Dim objLista As New clbcArchPlantilla()
        Dim lista As List(Of clbeArchPlantilla) = Nothing

        objInput.pCabArchivoID = Nothing
        objInput.pNombreArchivo = Nothing
        objInput.pFlgTipoEstructura = Nothing

        Try
            lista = objLista.BusquedaCabArchivo(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Cab Archivos.")
        End Try

        Return lista
    End Function

    Private Function GetLista(ByVal _idArchivo As String, ByVal _idEntidad As Int32, ByVal _idArchEstructura As String, ByVal _nombCampo As String, ByVal _tipoDato As String) As List(Of clbeArchEstructura)
        Dim objInput As New clbeArchEstructura()
        Dim objLista As New clbcArchEstructura()
        Dim lista As List(Of clbeArchEstructura) = Nothing

        objInput.pCabArchivoID = _idArchivo
        objInput.pIdEntidad = _idEntidad
        objInput.pArchEstructuraID = _idArchEstructura
        objInput.pNombreCampo = _nombCampo
        objInput.pTipoDato = _tipoDato

        Try
            lista = objLista.BusquedaCabArchivo(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Archivos Estructura.")
        End Try

        Return lista
    End Function

    Private Function GetCod() As String
        Dim objOut As New clbcArchEstructura()
        Return objOut.ObtenerCodigo().ToString()
    End Function

    Private Function GetDatos() As clbeArchEstructura
        Dim d As New clbeArchEstructura

        d.pCabArchivoID = Me.txtCodigoArchivo_v2.Text.Trim()
        d.pArchEstructuraID = Me.txtCodigoEstructura_v2.Text.Trim()
        d.pIdEntidad = Me.hddIdEntidad.Value
        d.pNombreCampo = Me.txtCampoArchivo_v2.Text.ToUpper()
        d.pPosicionIni = IIf(Me.txtPosIni_v2.Text.Trim() = "", 0, Me.txtPosIni_v2.Text.Trim())
        d.pLongitud = IIf(Me.txtLongitud_v2.Text.Trim() = "", 0, Me.txtLongitud_v2.Text.Trim())
        d.pNumeroColumna = IIf(Me.txtNumColumna_v2.Text.Trim() = "", 0, Me.txtNumColumna_v2.Text.Trim())
        d.pTipoDato = Me.ddlTipoDato_v2.SelectedValue.ToString()
        d.pCodCampoEntidad = IIf(Me.ddlCampoEntidades_v2.SelectedIndex = 0, "", Me.ddlCampoEntidades_v2.SelectedValue)
        d.pEstado = Me.ddlEstado_v2.SelectedValue.ToString()
        d.pUsuario = HttpContext.Current.Session("Login")

        Return d
    End Function

    Public Function GetIndexRow(ByVal sender As Object, ByVal gv As GridView) As Integer
        Dim img As ImageButton = CType(sender, ImageButton)
        Dim tableCell As TableCell = CType(img.Parent, TableCell)
        Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
        gv.SelectedIndex = row.RowIndex
        Dim fila As Integer = row.RowIndex
        Return fila
    End Function

    Private Function GetDatosGrilla(ByVal sender As Object) As clbeArchEstructura
        Dim datosGrilla As New clbeArchEstructura

        Try
            Dim fila As Int32 = GetIndexRow(sender, Me.gvListaEstructuraArchivo_v1)

            With Me.gvListaEstructuraArchivo_v1
                datosGrilla.pArchEstructuraID = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pNombreCampo = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pPosicionIni = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pPosicionFin = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pLongitud = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pNumeroColumna = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pTipoDato = .DataKeys(fila).Values(6).ToString()

                datosGrilla.pCodCampoEntidad = .DataKeys(fila).Values(7).ToString()
                datosGrilla.pCampoEntidad = .DataKeys(fila).Values(8).ToString()

                datosGrilla.pUsuario = .DataKeys(fila).Values(9).ToString()
                datosGrilla.pFechaCre = .DataKeys(fila).Values(10).ToString()
                datosGrilla.pUsuarioMod = .DataKeys(fila).Values(11).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(12).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(13).ToString()

            End With
        Catch ex As Exception
            Utils.mensaje(Me, "Error al obtener datos de la grilla.")
        End Try

        Return datosGrilla
    End Function

    Private Function ValidarGuardar() As Boolean

        If (Me.txtCampoArchivo_v2.Text.Trim() = "") Then
            Utils.mensaje(Me, "Ingrese Nombre de Campo.")
            Me.txtCampoArchivo_v2.Focus()
            Return False
        End If

        If (Me.txtPosIni_v2.Text.Trim() = "") And hddTipoArchivo.Value <> ConfigurationManager.AppSettings("cteFlagTipoArchivo") Then
            Utils.mensaje(Me, "Ingrese Posición Inicial.")
            Me.txtPosIni_v2.Focus()
            Return False
        End If

        If (Me.txtLongitud_v2.Text.Trim() = "") And hddTipoArchivo.Value <> ConfigurationManager.AppSettings("cteFlagTipoArchivo") Then
            Utils.mensaje(Me, "Ingrese Longitud.")
            Me.txtLongitud_v2.Focus()
            Return False
        End If

        If (Me.txtNumColumna_v2.Text.Trim() = "") And hddTipoArchivo.Value.ToString().Equals(ConfigurationManager.AppSettings("cteFlagTipoArchivo")) Then
            Utils.mensaje(Me, "Ingrese Núm. Columna.")
            Me.txtNumColumna_v2.Focus()
            Return False
        End If

        If (Me.ddlTipoDato_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Tipo de Dato.")
            Me.ddlTipoDato_v2.Focus()
            Return False
        End If

        If (Me.ddlCampoEntidades_v2.SelectedIndex = 0) Then
            Utils.mensaje(Me, "Seleccione Campo Entidades.")
            Me.ddlCampoEntidades_v2.Focus()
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
        Dim index As Int32 = Me.gvListaArchivos_v1.SelectedIndex
        Dim idArchivo As String = Me.hddIdArchvo.Value
        Dim idEntidad As String = Me.hddIdEntidad.Value

        Dim lista As List(Of clbeArchEstructura) = GetLista(idArchivo, idEntidad, Me.txtCodigoEstructuraArch_v1.Text, Me.txtNombreCampo_v1.Text, Me.ddlTipoDato_v1.SelectedValue)
        lista = GetLista(idArchivo, idEntidad, Me.txtCodigoEstructuraArch_v1.Text, Me.txtNombreCampo_v1.Text, Me.ddlTipoDato_v1.SelectedValue)
        For Each item In lista
            If item.pPosicionIni = 0 Then
                item.pStrPosicionIni = "-"
            Else
                item.pStrPosicionIni = item.pPosicionIni.ToString()
            End If

            If item.pPosicionFin = 0 Then
                item.pStrPosicionFin = "-"
            Else
                item.pStrPosicionFin = item.pPosicionFin.ToString()
            End If

            If item.pNumeroColumna = 0 Then
                item.pStrNumeroColumna = "-"
            Else
                item.pStrNumeroColumna = item.pNumeroColumna.ToString()
            End If

            If item.pLongitud = 0 Then
                item.pStrLongitud = "-"
            Else
                item.pStrLongitud = item.pLongitud.ToString()
            End If
        Next

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE ESTRUCTURA DE ARCHIVO")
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
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre de Campo</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Pos. Ini.</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Pos. Fin</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Longitud</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro. Columna</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo Dato</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Campo Entidad</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Creación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Creación</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Modificación</TD>")
            .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Modificación</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
            .Append("</TR>")

            With Me.gvListaEstructuraArchivo_v1
                For Each i As clbeArchEstructura In lista
                    lResult.Append("<tr>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pArchEstructuraID.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pNombreCampo.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pStrPosicionIni.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pStrPosicionFin.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pStrLongitud.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pStrNumeroColumna.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=center>" & i.pTipoDato.ToString & "</td>")
                    lResult.Append("<td style='mso-number-format: \@' align=left>" & i.pCampoEntidad.ToString & "</td>")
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
        Call LLenarGrillaCabArchivos()
        Me.txtCodigoArchivo_v1.Focus()
        Call Combo(ConfigurationManager.AppSettings("codParametro_TipoDato"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoDato_v1)         ' 72 = Tipo de Dato
        Call Combo(ConfigurationManager.AppSettings("codParametro_TipoDato"), "VALOR", "DES_PARAMETRO_DET", Me.ddlTipoDato_v2)         ' 72 = Tipo de Dato
        Call Combo(ConfigurationManager.AppSettings("codParametro_CampoEntidades"), "VALOR", "DES_PARAMETRO_DET", Me.ddlCampoEntidades_v2)         ' 142 = Campo Entidades
        Call ComboEstado(Me.ddlEstado_v2)
        Call VisibleUserFechaMod(False)
    End Sub

    Private Sub LLenarGrillaCabArchivos()
        With Me.gvListaArchivos_v1
            .DataSource = GetListaCabArchivo()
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

    Private Sub LLenarGrilla()
        Dim index As Int32 = Me.gvListaArchivos_v1.SelectedIndex
        Dim idArchivo As String = Me.hddIdArchvo.Value
        Dim idEntidad As String = Me.hddIdEntidad.Value
        Dim lista As New List(Of clbeArchEstructura)

        With Me.gvListaEstructuraArchivo_v1
            lista = GetLista(idArchivo, idEntidad, Me.txtCodigoEstructuraArch_v1.Text, Me.txtNombreCampo_v1.Text, Me.ddlTipoDato_v1.SelectedValue)

            For Each item In lista
                If item.pPosicionIni = 0 Then
                    item.pStrPosicionIni = "-"
                Else
                    item.pStrPosicionIni = item.pPosicionIni.ToString()
                End If

                If item.pPosicionFin = 0 Then
                    item.pStrPosicionFin = "-"
                Else
                    item.pStrPosicionFin = item.pPosicionFin.ToString()
                End If

                If item.pNumeroColumna = 0 Then
                    item.pStrNumeroColumna = "-"
                Else
                    item.pStrNumeroColumna = item.pNumeroColumna.ToString()
                End If

                If item.pLongitud = 0 Then
                    item.pStrLongitud = "-"
                Else
                    item.pStrLongitud = item.pLongitud.ToString()
                End If
            Next

            .DataSource = lista
            .DataBind()

            Dim chkbox As CheckBox

            Dim estado As Int32 = Nothing
            Dim posInicial As Int32
            Dim posFinal As Int32
            Dim longitud As Int32

            For i As Integer = 0 To .Rows.Count - 1
                estado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                chkbox = .Rows(i).Cells(5).FindControl("chk")
                posInicial = Convert.ToInt32(.DataKeys(i).Values("pPosicionIni").ToString())
                posFinal = Convert.ToInt32(.DataKeys(i).Values("pPosicionFin").ToString())
                longitud = Convert.ToInt32(.DataKeys(i).Values("pLongitud").ToString())

                If (estado = 0) Then
                    chkbox.Checked = False
                Else
                    chkbox.Checked = True
                End If
            Next
        End With
    End Sub

    Private Sub Limpiar_v1()
        Me.txtCodigoEstructuraArch_v1.Text = ""
        Me.txtNombreCampo_v1.Text = ""
        Me.ddlTipoDato_v1.SelectedIndex = 0
        Me.gvListaEstructuraArchivo_v1.DataSource = Nothing
        Me.gvListaEstructuraArchivo_v1.DataBind()
    End Sub

    Private Sub Limpiar_v2()
        Me.txtCodigoArchivo_v2.Text = ""
        Me.txtCodigoEstructura_v2.Text = ""
        Me.ddlCampoEntidades_v2.SelectedIndex = 0
        Me.txtPosIni_v2.Text = ""
        Me.txtLongitud_v2.Text = ""
        Me.txtNumColumna_v2.Text = ""
        Me.ddlTipoDato_v2.SelectedIndex = 0
        Me.txtCampoArchivo_v2.Text = ""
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
        Dim objNeg As New clbcArchEstructura

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Agregar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Archivo Estructura", Utils.Trx.Nuevo)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Modificar(ByRef msgTecnico As String)
        Dim objNeg As New clbcArchEstructura

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Modificar(GetDatos(), ip, hostname)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Archivo Estructura", Utils.Trx.Modificar)
            msgTecnico = objOutput.pMsgTecnico
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub Eliminar(ByVal objInput As clbeArchEstructura, ByRef msgTecnico As String)
        Dim objNeg As New clbcArchEstructura

        Try
            Dim objOutput As clbeAuditReportConcil = objNeg.Eliminar(objInput)
            Utils.GetRespuesta(Me, objOutput.pCodError, "el Archivo Estructura", Utils.Trx.Eliminar)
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

    Private Sub RedirectFuncionCondicion(ByVal sender As Object, ByVal opcionAsociado As String)
        Dim fila As Int32 = Nothing
        Dim IdArchivo As Int32 = Nothing
        Dim IdEstructura As Int32 = Nothing

        Try
            fila = GetIndexRow(sender, Me.gvListaEstructuraArchivo_v1)
            IdArchivo = Me.hddIdArchvo.Value.ToString()
            IdEstructura = Me.gvListaEstructuraArchivo_v1.DataKeys(fila).Values(0).ToString()
        Catch ex As Exception
            Utils.mensaje(Me, "Error al obtener datos - Funcion/Condicion.")
        End Try

        Response.Redirect("~/Paginas/Recaudacion/wfrmMantFuncionCondicion.aspx?codArchivo=" + IdArchivo.ToString() + "&codEstructura=" + IdEstructura.ToString() + "&opcion=" + opcionAsociado)
    End Sub

    Private Sub VisibleTipoArchivo(ByVal tipoArchivo As String)
        Dim opcion As String = Nothing
        Dim cteTipoColumna As String = ConfigurationManager.AppSettings("cteFlagTipoArchivo")
        Dim vHabilitado As Boolean = True

        If tipoArchivo = cteTipoColumna Then
            Me.txtPosIni_v2.Enabled = Not vHabilitado
            Me.txtLongitud_v2.Enabled = Not vHabilitado
            Me.txtNumColumna_v2.Enabled = vHabilitado
            Me.RequiredFieldValidator2.Enabled = Not vHabilitado
            Me.RequiredFieldValidator3.Enabled = Not vHabilitado
            Me.RequiredFieldValidator4.Enabled = vHabilitado
        Else
            Me.txtPosIni_v2.Enabled = vHabilitado
            Me.txtLongitud_v2.Enabled = vHabilitado
            Me.txtNumColumna_v2.Enabled = Not vHabilitado
            Me.RequiredFieldValidator2.Enabled = vHabilitado
            Me.RequiredFieldValidator3.Enabled = vHabilitado
            Me.RequiredFieldValidator4.Enabled = Not vHabilitado
        End If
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
        Dim iFilaSeleccionada As Integer = 0
        Integer.TryParse(hddFilaSeleccionada.Value, iFilaSeleccionada)

        If (iFilaSeleccionada > 0) Then
            Me.gvListaEstructuraArchivo_v1.PageIndex = 0
            Call LLenarGrilla()
            Me.idTabla.Style.Add("display", "block")
        Else
            SIOP.Utils.mensaje(Me, "Seleccione Archivo de Conciliación.")
            Me.gvListaArchivos_v1.Focus()
        End If

        ScriptManager.RegisterClientScriptBlock(btnBuscar_v1, GetType(Button), "MovimientoScroll", "CargarPosicionScroll()", True)
    End Sub

    Protected Sub btnNuevo_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNuevo_v1.Click
        Dim iFilaSeleccionada As Integer = 0
        Integer.TryParse(hddFilaSeleccionada.Value, iFilaSeleccionada)

        If (iFilaSeleccionada > 0) Then
            Me.MultiView1.ActiveViewIndex = 1
            Me.btnGuardar_v2.Text = "Agregar"
            Call VisibleUserFechaMod(False)
            Me.hddOpcion.Value = Utils.Trx.Nuevo

            Call Limpiar_v2()
            Me.txtCodigoArchivo_v2.Text = Me.hddIdArchvo.Value.ToString()
            Me.txtCodigoEstructura_v2.Text = GetCod()
            Me.ddlEstado_v2.SelectedIndex = 1

            Dim pTipoArchivo As String = CStr(hddTipoArchivo.Value)
            Call VisibleTipoArchivo(pTipoArchivo)
        Else
            SIOP.Utils.mensaje(Me, "Seleccione Archivo de Conciliación.")
            Me.gvListaArchivos_v1.Focus()
        End If

    End Sub

    Protected Sub btnLimpiar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar_v1.Click
        Call Limpiar_v1()
        txtCodigoArchivo_v1.Text = ""
        Me.gvListaEstructuraArchivo_v1.PageIndex = 0
        Me.idTabla.Style.Add("display", "none")
    End Sub

    Protected Sub imgBtnFuncion_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Call RedirectFuncionCondicion(sender, ConfigurationManager.AppSettings("OpcionFuncion").ToString())
    End Sub

    Protected Sub imgBtnCondicion_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Call RedirectFuncionCondicion(sender, ConfigurationManager.AppSettings("OpcionCondicion").ToString())
    End Sub

    Protected Sub imgBtnModificar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        lblResulUser.Text = ""
        lblResulFechaMod.Text = ""

        Dim dato As clbeArchEstructura = GetDatosGrilla(sender)
        With dato
            Me.txtCodigoArchivo_v2.Text = Me.hddIdArchvo.Value.ToString()
            Me.txtCodigoEstructura_v2.Text = .pArchEstructuraID

            Me.txtCampoArchivo_v2.Text = .pNombreCampo
            Me.ddlCampoEntidades_v2.SelectedValue = .pCodCampoEntidad

            Me.txtPosIni_v2.Text = .pPosicionIni
            Me.txtLongitud_v2.Text = .pLongitud
            Me.txtNumColumna_v2.Text = .pNumeroColumna
            Me.ddlTipoDato_v2.SelectedValue = .pTipoDato

            Me.ddlEstado_v2.SelectedValue = .pEstado
            Me.lblResulUser.Text = .pUsuarioMod
            Me.lblResulFechaMod.Text = .pFechaMod
        End With

        If lblResulUser.Text <> "" And lblResulFechaMod.Text <> "" Then
            Call VisibleUserFechaMod(True)
        End If

        Dim pTipoArchivo As String = CStr(hddTipoArchivo.Value)
        Call VisibleTipoArchivo(pTipoArchivo)

        Me.MultiView1.ActiveViewIndex = 1
        Me.btnGuardar_v2.Text = "Modificar"
        Me.hddOpcion.Value = Utils.Trx.Modificar
    End Sub

    Protected Sub imgBtnEliminar_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Me.mpeSeleccion.Enabled = True
        Me.mpeSeleccion.Show()

        Dim dato As clbeArchEstructura = GetDatosGrilla(sender)
        With dato
            Me.lblCodigoArchivo_popup.Text = Me.hddIdArchvo.Value.ToString()
            Me.lblCodigoEstructura_popup.Text = dato.pArchEstructuraID
            Me.lblNombreCampo_popup.Text = dato.pNombreCampo
            Me.lblTipoDato_popup.Text = dato.pTipoDato
            Me.lblCampoEntidad_popup.Text = dato.pCampoEntidad
            Me.hddEstado.Value = dato.pEstado
        End With
    End Sub

    Protected Sub btnSi_popup_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSi_popup.Click
        vp_descripReg = "Código Archivo=" + Me.lblCodigoArchivo_popup.Text.Trim() + " | " + _
                        "Entidad=" + Me.hddIdEntidad.Value.ToString() + " | " + _
                        "Código Estructura=" + Me.lblCodigoEstructura_popup.Text.Trim() + " | " + _
                        "Nombre Campo=" + Me.lblNombreCampo_popup.Text.Trim() + " | " + _
                        "Estado=" + Me.hddEstado.Value.ToString()
        vp_accion = ConfigurationManager.AppSettings("accionElimino").ToString()
        vp_btn = sender.ClientID.ToString.Substring(sender.ClientID.ToString().IndexOf("_") + 1)

        Dim dato As New clbeArchEstructura
        dato.pCabArchivoID = Me.hddIdArchvo.Value.ToString()
        dato.pIdEntidad = Me.hddIdEntidad.Value.ToString()
        dato.pArchEstructuraID = Me.lblCodigoEstructura_popup.Text.Trim()
        Call Eliminar(dato, vp_msgTecnico)

        Call InsertAudit(vp_accion, vp_btn, vp_descripReg, vp_msgTecnico)
        Call LLenarGrilla()
        Me.gvListaEstructuraArchivo_v1.SelectRow(-1)

        ScriptManager.RegisterClientScriptBlock(btnBuscar_v1, GetType(Button), "MovimientoScroll", "CargarPosicionScroll()", True)
    End Sub

    '***************************************

    Protected Sub ddlTipoDato_v1_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlTipoDato_v1.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddls_v2_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlEstado_v2.DataBound, ddlTipoDato_v2.DataBound
        sender.Items.Insert(0, "--Seleccione--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddlCampoEntidades_v2_DataBound(ByVal sender As Object, ByVal e As EventArgs) Handles ddlCampoEntidades_v2.DataBound
        sender.Items.Insert(0, "--Ninguno--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnGuardar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGuardar_v2.Click
        If (ValidarGuardar()) Then
            vp_descripReg = "Código Archivo=" + Me.txtCodigoArchivo_v2.Text.Trim() + " | " + _
                            "Entidad=" + Me.hddIdEntidad.Value.ToString() + " | " + _
                            "Código Estructura=" + Me.txtCodigoEstructura_v2.Text.Trim() + " | " + _
                            "Nombre Campo=" + Me.ddlCampoEntidades_v2.SelectedItem.ToString() + " | " + _
                            "Pos. Inicial=" + Me.txtPosIni_v2.Text.Trim() + " | " + _
                            "Longitud=" + Me.txtLongitud_v2.Text.Trim() + " | " + _
                            "Num. Columna=" + Me.txtNumColumna_v2.Text.Trim() + " | " + _
                            "Tipo Dato=" + Me.ddlTipoDato_v2.SelectedValue.ToString() + " | " + _
                            "Campo Entidades=" + Me.txtCampoArchivo_v2.Text.Trim() + " | " + _
                            "Estado=" + Me.ddlEstado_v2.SelectedValue.ToString()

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
            Me.gvListaEstructuraArchivo_v1.SelectRow(-1)
            Me.idTabla.Style.Add("display", "block")
            Call VisibleUserFechaMod(False)

            ScriptManager.RegisterClientScriptBlock(btnGuardar_v2, GetType(Button), "MovimientoScroll", "CargarPosicionScroll()", True)
        End If
    End Sub

    Protected Sub btnCancelar_v2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar_v2.Click
        Me.MultiView1.ActiveViewIndex = 0
        Me.hddOpcion.Value = ""

        Call VisibleUserFechaMod(False)

        ScriptManager.RegisterClientScriptBlock(btnCancelar_v2, GetType(Button), "MovimientoScroll", "CargarPosicionScroll()", True)
    End Sub

#End Region

    Protected Sub btnExportar_v1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar_v1.Click
        If (Me.gvListaEstructuraArchivo_v1.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Dim nombreArch As String = "RptEstructuraArchivo_" & Format(Now, "yyyyMMdd")
        CadReporte = New StringBuilder
        CadReporte.Append(GenerarExcel())
        Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
    End Sub

#Region "--- PAGINAR GRILLA - TAB_CONSULTA ---"

    Protected Sub GoPage_consulta(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim oIraPag As DropDownList = DirectCast(sender, DropDownList)
        Dim iNumPag As Integer = 0

        If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaEstructuraArchivo_v1.PageCount) Then

            If (Integer.TryParse(oIraPag.Text.Trim(), iNumPag) AndAlso iNumPag > 0 AndAlso iNumPag <= Me.gvListaEstructuraArchivo_v1.PageCount) Then
                Me.gvListaEstructuraArchivo_v1.PageIndex = iNumPag - 1
            Else
                Me.gvListaEstructuraArchivo_v1.PageIndex = iNumPag - 0
            End If

            Call LLenarGrilla()
        End If
    End Sub

    Private Sub gvListaEstructuraArchivo_v1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvListaEstructuraArchivo_v1.PageIndexChanging
        Try
            Me.gvListaEstructuraArchivo_v1.PageIndex = e.NewPageIndex
            Call LLenarGrilla()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub gvListaEstructuraArchivo_v1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvListaEstructuraArchivo_v1.RowDataBound
        If (e.Row.RowType = DataControlRowType.Pager AndAlso Not Me.gvListaEstructuraArchivo_v1.DataSource Is Nothing) Then

            Dim _totalPaginas As Label = e.Row.FindControl("lblTotalNumerosPaginas_consulta")
            _totalPaginas.Text = Me.gvListaEstructuraArchivo_v1.PageCount.ToString()

            Dim list As DropDownList = e.Row.FindControl("paginasDropDownList_consulta")

            For i As Integer = 1 To CInt(Me.gvListaEstructuraArchivo_v1.PageCount)
                list.Items.Add(i.ToString())
            Next

            list.SelectedValue = Me.gvListaEstructuraArchivo_v1.PageIndex + 1
        End If
    End Sub

#End Region
End Class