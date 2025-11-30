Imports System
Imports System.Web
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmReprocesoCajas
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    Private vp_accion As String = Nothing
    Private vp_btn As String = Nothing
    Private vp_descripReg As String = Nothing
    Private vp_obs As String = Nothing
    Private vp_msgTecnico As String = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmReprocesoCajas))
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

    Private Sub ComboCodProceso(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcReprocConcilCajas()
            Dim lista As List(Of clbeReprocConcilCajas) = GetListaCodProcesos()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pIdProceso"
                    .DataTextField = "pIdProceso"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Cacs.")
        End Try
    End Sub

    Private Sub ComboCacs(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcCac()
            Dim lista As List(Of clbeCac) = GetListaCacs()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pIdCac"
                    .DataTextField = "pDescripcionCac"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Cacs.")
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

    Private Function GetListaCodProcesos() As List(Of clbeReprocConcilCajas)
        Dim lista As List(Of clbeReprocConcilCajas) = Nothing

        Try
            Dim objInput As New clbeReprocConcilCajas
            objInput.pEstadoProcDet = 1

            Dim objProc As New clbcReprocConcilCajas()
            lista = objProc.ListaDatosCab(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar GetListaCodProcesos.")
        End Try

        Return lista
    End Function

    Private Function GetListaCacs() As List(Of clbeCac)
        Dim lista As List(Of clbeCac) = Nothing

        Try
            Dim objInput As New clbeCac
            objInput.pIdCac = Nothing
            objInput.pDescripcionCac = Nothing
            objInput.pOfVenta = Nothing
            Dim objProc As New clbcCac()
            lista = objProc.BusquedaCacs(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar GrillaCacs.")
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

    Public Function GetCountSelectCheckGrilla(_gv As GridView, _idChkGrilla As String) As Int32
        Dim count As Int32 = 0
        Dim chkbox As CheckBox = Nothing

        With _gv
            For i As Integer = 0 To .Rows.Count - 1
                chkbox = .Rows(i).Cells(0).FindControl(_idChkGrilla)
                If (chkbox.Checked = True) Then
                    count += 1
                End If
            Next
        End With

        Return count
    End Function

    Private Function ValidarBuscar() As Boolean
        If (Me.txtFechaInicio_t1.Text.Trim.Length <= 0) Then
            Utils.mensaje(Me, "Ingrese fecha de inicio.")
            Return False
        End If

        If (Me.txtFechaFin_t1.Text.Trim.Length <= 0) Then
            Utils.mensaje(Me, "Ingrese fecha final.")
            Return False
        End If

        If (GetCountSelectCheckGrilla(Me.gvListaCacs_t1, "chkCacsSeleccionar_t1") = 0) Then
            Utils.mensaje(Me, "Seleccione Cac(s).")
            Return False
        End If

        If (GetCountSelectCheckGrilla(Me.gvListaServicios_t1, "chkServSeleccionar_t1") = 0) Then
            Utils.mensaje(Me, "Seleccione servicio(s).")
            Return False
        End If

        Return True
    End Function

    Private Function ExisteCacSrv() As Boolean
        For c As Integer = 0 To Me.gvListaCacs_t1.Rows.Count - 1
            Dim chkBoxRowsCac = CType(Me.gvListaCacs_t1.Rows(c).Cells(0).FindControl("chkCacsSeleccionar_t1"), CheckBox)

            If (chkBoxRowsCac.Checked) Then
                Dim idCac As String = Me.gvListaCacs_t1.DataKeys(c).Values("pIdCac").ToString()

                For s As Integer = 0 To Me.gvListaServicios_t1.Rows.Count - 1
                    Dim chkBoxRowsServicio = CType(Me.gvListaServicios_t1.Rows(s).Cells(0).FindControl("chkServSeleccionar_t1"), CheckBox)

                    If (chkBoxRowsServicio.Checked) Then
                        Dim idServicio As String = Me.gvListaServicios_t1.DataKeys(s).Values("pServicioID").ToString()

                        Dim objProc As New clbcReprocConcilCajas
                        Dim objInput As New clbeReprocConcilCajas
                        objInput.pIdCacs = idCac
                        objInput.pIdServicio = idServicio
                        objInput.pFechaInicio = Me.txtFechaInicio_t1.Text.Trim()
                        objInput.pFechaFin = Me.txtFechaFin_t1.Text.Trim()

                        Try
                            Dim objOutput As clbeReprocConcilCajas = objProc.Existe_CacSrv(objInput)

                            If (objOutput.pCodError > 0) Then
                                Dim descripCac As String = Me.gvListaCacs_t1.DataKeys(c).Values("pDescripcionCac").ToString()
                                Dim descripServicio As String = Me.gvListaServicios_t1.DataKeys(s).Values("pServicioDescripcion").ToString()

                                Call MostrarMensaje("Advertencia", "Ya existe proc. pendiente " + "Cac: " + descripCac + " | " + "Servicio: " + descripServicio)
                                Return False
                            End If
                        Catch ex As Exception
                            Utils.mensaje(Me, "Error: No se pudo realizar la verificación de Cac y Servicio.")
                        End Try
                    End If
                Next

            End If
        Next

        Return True
    End Function


    Private Function GetDatosCab() As clbeReprocConcilCajas
        Dim d As New clbeReprocConcilCajas

        d.pFechaInicio = Me.txtFechaInicio_t1.Text.Trim()
        d.pFechaFin = Me.txtFechaFin_t1.Text.Trim()
        d.pEstadoProcCab = Utils.EstadoProceso.Pendiente
        d.pEstado = Utils.EstadoRegistro.Activar
        d.pUsuario = HttpContext.Current.Session("Login")

        Return d
    End Function

    Private Function GetListaDatosReprocCajas_t2() As List(Of clbeReprocConcilCajas)
        Dim objInput As New clbeReprocConcilCajas()
        Dim objLista As New clbcReprocConcilCajas()
        Dim lista As List(Of clbeReprocConcilCajas) = Nothing

        objInput.pIdProceso = Me.ddlCodProceso_t2.SelectedValue
        objInput.pIdCacs = Me.ddlCacs_t2.SelectedValue
        objInput.pIdServicio = Me.ddlServicio_t2.SelectedValue
        objInput.pEstadoProcDet = Utils.EstadoProceso.Pendiente
        objInput.pEstadoReg = Utils.EstadoRegistro.Activar
        objInput.pFechaInicio = Me.txtFechaInicio_t2.Text.Trim()
        objInput.pFechaFin = Me.txtFechaFin_t2.Text.Trim()

        Try
            lista = objLista.BusquedaDatosReprocCajas(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Datos de reproceso de cajas.")
        End Try

        Return lista
    End Function

    Private Function GetListaDatosReprocCajas_t3() As List(Of clbeReprocConcilCajas)
        Dim objInput As New clbeReprocConcilCajas()
        Dim objLista As New clbcReprocConcilCajas()
        Dim lista As List(Of clbeReprocConcilCajas) = Nothing

        objInput.pIdProceso = Me.txtCodProceso_t3.Text.Trim()
        objInput.pIdCacs = Me.ddlCacs_t3.SelectedValue
        objInput.pIdServicio = Me.ddlServicio_t3.SelectedValue

        Dim estadoProc As Int32
        If (Me.ddlEstadoProc_t3.SelectedIndex > 0) Then
            estadoProc = Convert.ToInt32(Me.ddlEstadoProc_t3.SelectedValue)
        Else
            estadoProc = 0
        End If

        objInput.pEstadoProcDet = estadoProc
        objInput.pEstadoReg = Utils.EstadoRegistro.Activar
        objInput.pFechaInicio = Me.txtFechaInicio_t3.Text.Trim()
        objInput.pFechaFin = Me.txtFechaFin_t3.Text.Trim()

        Try
            lista = objLista.BusquedaDatosReprocCajas(objInput)
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al listar Datos de reproceso de cajas.")
        End Try

        Return lista
    End Function

    Private Function GetDatosGrilla(sender As Object) As clbeReprocConcilCajas
        Dim datosGrilla As New clbeReprocConcilCajas

        Try
            Dim img As ImageButton = CType(sender, ImageButton)
            Dim tableCell As TableCell = CType(img.Parent, TableCell)
            Dim row As GridViewRow = CType(tableCell.Parent, GridViewRow)
            Me.gvListaDatosCargados_t2.SelectedIndex = row.RowIndex
            Dim fila As Integer = row.RowIndex
            '''''''''''''''''''''''''''''''''''''''''''''''''

            With Me.gvListaDatosCargados_t2
                datosGrilla.pIdProceso = .DataKeys(fila).Values(0).ToString()
                datosGrilla.pIdDet = .DataKeys(fila).Values(1).ToString()
                datosGrilla.pIdCacs = .DataKeys(fila).Values(2).ToString()
                datosGrilla.pDescripCacs = .DataKeys(fila).Values(3).ToString()
                datosGrilla.pIdServicio = .DataKeys(fila).Values(4).ToString()
                datosGrilla.pDescripServicio = .DataKeys(fila).Values(5).ToString()
                datosGrilla.pFechaInicio = .DataKeys(fila).Values(6).ToString()
                datosGrilla.pFechaFin = .DataKeys(fila).Values(7).ToString()
                datosGrilla.pEstadoProcDet = .DataKeys(fila).Values(8).ToString()
                datosGrilla.pDescripEstadoProc = .DataKeys(fila).Values(9).ToString()
                datosGrilla.pUsuario = .DataKeys(fila).Values(10).ToString()
                datosGrilla.pFechaMod = .DataKeys(fila).Values(11).ToString()
                datosGrilla.pEstado = .DataKeys(fila).Values(12).ToString()
            End With
        Catch ex As Exception
            Utils.mensaje(Me, "Error al obtener datos de la grilla.")
        End Try

        Return datosGrilla
    End Function

    'Private Function GenerarExcel() As String
    '    Dim lResult As New StringBuilder

    '    With lResult.Append("<TABLE>")
    '        .Append("<TR>")
    '        .Append("<TD>")
    '        .Append("</TD>")
    '        .Append("</TR>")

    '        .Append("<TR>")
    '        .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
    '        .Append("REPORTE DE REPROCESO DE CONCILIACIÓN DE CAJAS : " + Convert.ToString(Session("codProceso")))
    '        .Append("</TD>")
    '        .Append("</TR>")

    '        .Append("<TR>")
    '        .Append("<TD>")
    '        .Append("</TD>")
    '        .Append("</TR>")

    '        If Me.txtCodProceso_t3.Text.Trim().Length > 0 Then
    '            .Append("<TR>")
    '            .Append("<TD style='font-weight: bold; color:#00086E'>")
    '            .Append("Nro. Proceso :")
    '            .Append("</TD>")
    '            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
    '            .Append(Me.txtCodProceso_t3.Text.Trim)
    '            .Append("</TD>")
    '            .Append("</TR>")
    '        End If

    '        If Me.ddlCacs_t3.SelectedIndex > 0 Then
    '            .Append("<TR>")
    '            .Append("<TD style='font-weight: bold; color:#00086E'>")
    '            .Append("Cac :")
    '            .Append("</TD>")
    '            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
    '            .Append(Me.ddlCacs_t3.SelectedItem.ToString())
    '            .Append("</TD>")
    '            .Append("</TR>")
    '        End If

    '        If Me.ddlServicio_t3.SelectedIndex > 0 Then
    '            .Append("<TR>")
    '            .Append("<TD style='font-weight: bold; color:#00086E'>")
    '            .Append("Servicio :")
    '            .Append("</TD>")
    '            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
    '            .Append(Me.ddlServicio_t3.SelectedItem.ToString())
    '            .Append("</TD>")
    '            .Append("</TR>")
    '        End If

    '        If Not (Me.txtFechaInicio_t3.Text = "" OrElse Me.txtFechaFin_t3.Text = "") Then
    '            .Append("<TR>")
    '            .Append("<TD style='font-weight: bold; color:#00086E'>")
    '            .Append("Fecha Inicio :")
    '            .Append("</TD>")
    '            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
    '            .Append(Me.txtFechaInicio_t3.Text.Trim())
    '            .Append("</TD>")
    '            .Append("</TR>")

    '            .Append("<TR>")
    '            .Append("<TD style='font-weight: bold; color:#00086E'>")
    '            .Append("Fecha Fin :")
    '            .Append("</TD>")
    '            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
    '            .Append(Me.txtFechaFin_t3.Text.Trim())
    '            .Append("</TD>")
    '            .Append("</TR>")
    '        End If

    '        If Me.ddlEstadoProc_t3.SelectedIndex > 0 Then
    '            .Append("<TR>")
    '            .Append("<TD style='font-weight: bold; color:#00086E'>")
    '            .Append("Estado Proceso :")
    '            .Append("</TD>")
    '            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
    '            .Append(Me.ddlEstadoProc_t3.SelectedItem.ToString())
    '            .Append("</TD>")
    '            .Append("</TR>")
    '        End If

    '        .Append("<TR>")
    '        .Append("<TD>")
    '        .Append("</TD>")
    '        .Append("</TR>")
    '        .Append("</TABLE>")

    '        .Append("<TABLE border='1px'>")
    '        .Append("<TR>")
    '        .Append("<TD style='width: 20px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro. Proceso</TD>")
    '        .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cacs</TD>")
    '        .Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Servicio</TD>")
    '        .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Inicio</TD>")
    '        .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Fin</TD>")
    '        .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado Proceso</TD>")
    '        .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Mod.</TD>")
    '        .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Mod.</TD>")
    '        .Append("</TR>")

    '        With Me.gvListaDatosCargados_t3
    '            For c As Integer = 0 To .Rows.Count - 1
    '                lResult.Append("<tr>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pIdProceso").ToString() & "</td>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pDescripCacs").ToString() & "</td>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pDescripServicio").ToString() & "</td>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pFechaInicio").ToString() & "</td>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pFechaFin").ToString() & "</td>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pDescripEstadoProc").ToString() & "</td>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pUsuario").ToString() & "</td>")
    '                lResult.Append("<td style='mso-number-format: \@' align=center>" & .DataKeys(c).Values("pFechaMod").ToString() & "</td>")
    '                lResult.Append("</tr>")
    '            Next
    '        End With

    '        .Append("</TABLE>")
    '    End With

    '    Return lResult.ToString
    'End Function

    Private Function GenerarExcel() As String
        Dim lResult As New StringBuilder
        Dim listado As List(Of clbeReprocConcilCajas) = GetListaDatosReprocCajas_t3()

        With lResult.Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("REPORTE DE REPROCESO DE CONCILIACIÓN DE CAJAS : " + Convert.ToString(Session("codProceso")))
            .Append("</TD>")
            .Append("</TR>")

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")

            If Me.txtCodProceso_t3.Text.Trim().Length > 0 Then
                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Nro. Proceso :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
                .Append(Me.txtCodProceso_t3.Text.Trim)
                .Append("</TD>")
                .Append("</TR>")
            End If

            If Me.ddlCacs_t3.SelectedIndex > 0 Then
                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Cac :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.ddlCacs_t3.SelectedItem.ToString())
                .Append("</TD>")
                .Append("</TR>")
            End If

            If Me.ddlServicio_t3.SelectedIndex > 0 Then
                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Servicio :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.ddlServicio_t3.SelectedItem.ToString())
                .Append("</TD>")
                .Append("</TR>")
            End If

            If Not (Me.txtFechaInicio_t3.Text = "" OrElse Me.txtFechaFin_t3.Text = "") Then
                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Fecha Inicio :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.txtFechaInicio_t3.Text.Trim())
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Fecha Fin :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.txtFechaFin_t3.Text.Trim())
                .Append("</TD>")
                .Append("</TR>")
            End If

            If Me.ddlEstadoProc_t3.SelectedIndex > 0 Then
                .Append("<TR>")
                .Append("<TD style='font-weight: bold; color:#00086E'>")
                .Append("Estado Proceso :")
                .Append("</TD>")
                .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
                .Append(Me.ddlEstadoProc_t3.SelectedItem.ToString())
                .Append("</TD>")
                .Append("</TR>")
            End If

            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("</TABLE>")

            .Append("<TABLE border='1px'>")
            .Append("<TR>")
            .Append("<TD style='width: 20px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro. Proceso</TD>")
            .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cacs</TD>")
            .Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Servicio</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Inicio</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Fin</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado Proceso</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario Mod.</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Mod.</TD>")
            .Append("</TR>")


            For c As Integer = 0 To listado.Count - 1
                lResult.Append("<tr>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pIdProceso.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pDescripCacs.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pDescripServicio.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pFechaInicio.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pFechaFin.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pDescripEstadoProc.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pUsuario.ToString() & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & listado.Item(c).pFechaMod.ToString() & "</td>")
                lResult.Append("</tr>")
            Next


            .Append("</TABLE>")
        End With

        Return lResult.ToString
    End Function

#End Region


#Region "--- METODOS GENERALES ---"

    Private Sub Inicializar()
        Call GetFechaActual()
        Call LLenarGrillaCacs()
        Call LLenarGrillaServicios()

        Call Combo(ConfigurationManager.AppSettings("codParametro_EstadoProceso"), "VALOR", "DES_PARAMETRO_DET", Me.ddlEstadoProc_t3)  ' 78 = Estados del proceso
        Call ComboCodProceso(Me.ddlCodProceso_t2)
        Call ComboCacs(Me.ddlCacs_t2)
        Call ComboServicio(Me.ddlServicio_t2)

        'Call ComboCodProceso(Me.txtCodProceso_t3)
        Call ComboCacs(Me.ddlCacs_t3)
        Call ComboServicio(Me.ddlServicio_t3)

        Call ComboCacs(Me.ddlCac_popupModificar)
        Call ComboServicio(Me.ddlServicio_popupModificar)
    End Sub

    Private Sub GetFechaActual()
        Me.txtFechaInicio_t1.Text = Format(Date.Now, "dd/MM/yyyy")
        Me.txtFechaFin_t1.Text = Format(Date.Now, "dd/MM/yyyy")

        Me.txtFechaInicio_t2.Text = Format(Date.Now, "dd/MM/yyyy")
        Me.txtFechaFin_t2.Text = Format(Date.Now, "dd/MM/yyyy")

        Me.txtFechaInicio_t3.Text = Format(Date.Now, "dd/MM/yyyy")
        Me.txtFechaFin_t3.Text = Format(Date.Now, "dd/MM/yyyy")
    End Sub

    Private Sub LLenarGrillaCacs()
        Me.gvListaCacs_t1.DataSource = GetListaCacs()
        Me.gvListaCacs_t1.DataBind()
    End Sub

    Private Sub LLenarGrillaServicios()
        Me.gvListaServicios_t1.DataSource = GetListaServicios()
        Me.gvListaServicios_t1.DataBind()
    End Sub

    Public Sub SeleccionarTodosGrilla(_gv As GridView, _idChkCabecera As String, _idChkRegistro As String)
        Dim chkHeader As CheckBox = CType(_gv.HeaderRow.FindControl(_idChkCabecera), CheckBox)

        For Each row As GridViewRow In _gv.Rows
            Dim chkBoxRows = CType(row.FindControl(_idChkRegistro), CheckBox)

            If (chkHeader.Checked) Then
                chkBoxRows.Checked = True
            Else
                chkBoxRows.Checked = False
            End If
        Next
    End Sub

    Public Sub LimpiarGrilla(_gv As GridView, _idChkCabecera As String, _idChkRegistro As String)
        Dim chkHeader As CheckBox = CType(_gv.HeaderRow.FindControl(_idChkCabecera), CheckBox)
        For Each row As GridViewRow In _gv.Rows
            Dim chkBoxRows = CType(row.FindControl(_idChkRegistro), CheckBox)
            chkBoxRows.Checked = False
        Next
        chkHeader.Checked = False
    End Sub

    Public Sub Limpiar_t1()
        Call GetFechaActual()
        Call LimpiarGrilla(Me.gvListaCacs_t1, "chkCacsTodos_t1", "chkCacsSeleccionar_t1")
        Call LimpiarGrilla(Me.gvListaServicios_t1, "chkServTodos_t1", "chkServSeleccionar_t1")
    End Sub

    Private Sub Limpiar_t2()
        Call GetFechaActual()
        Me.ddlCodProceso_t2.SelectedIndex = 0
        Me.ddlCacs_t2.SelectedIndex = 0
        Me.ddlServicio_t2.SelectedIndex = 0
        Me.gvListaDatosCargados_t2.DataSource = Nothing
        Me.gvListaDatosCargados_t2.DataBind()
    End Sub

    Private Sub Limpiar_t3()
        Call GetFechaActual()
        Me.txtCodProceso_t3.Text = ""
        Me.ddlCacs_t3.SelectedIndex = 0
        Me.ddlServicio_t3.SelectedIndex = 0
        Me.ddlEstadoProc_t3.SelectedIndex = 0
        Me.gvListaDatosCargados_t3.DataSource = Nothing
        Me.gvListaDatosCargados_t3.DataBind()
        Me.btnExportarExcel_t3.Visible = False
        Me.PagerGridErrores.Visible = False
    End Sub

    Private Sub AgregarDatosCab(ByRef msgTecnico As String)
        Dim objProc As New clbcReprocConcilCajas

        Try
            Dim objOutput As clbeReprocConcilCajas = objProc.Agregar_DatosCab(GetDatosCab())

            If (objOutput.pCodError = 0) Then
                'SIOP.Utils.mensaje(Me, "Se cargó correctamente los datos.")
                'Call MostrarMensaje("Información", "Se cargó correctamente los datos.")
            End If

            msgTecnico = objOutput.pMsgError
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub AgregarDatosDet()
        Dim objProc As New clbcReprocConcilCajas
        Dim cont As Int32 = 0

        Try
            For c As Integer = 0 To Me.gvListaCacs_t1.Rows.Count - 1
                Dim chkBoxRowsCac = CType(Me.gvListaCacs_t1.Rows(c).Cells(0).FindControl("chkCacsSeleccionar_t1"), CheckBox)

                If (chkBoxRowsCac.Checked) Then
                    Dim idCac As String = Me.gvListaCacs_t1.DataKeys(c).Values(0).ToString()

                    For s As Integer = 0 To Me.gvListaServicios_t1.Rows.Count - 1
                        Dim chkBoxRowsServicio = CType(Me.gvListaServicios_t1.Rows(s).Cells(0).FindControl("chkServSeleccionar_t1"), CheckBox)

                        If (chkBoxRowsServicio.Checked) Then
                            Dim idServicio As String = Me.gvListaServicios_t1.DataKeys(s).Values(0).ToString()

                            Dim objInput As New clbeReprocConcilCajas
                            objInput.pIdCacs = idCac
                            objInput.pIdServicio = idServicio
                            objInput.pEstadoProcDet = Utils.EstadoProceso.Pendiente
                            objInput.pEstado = Utils.EstadoRegistro.Activar
                            objInput.pUsuario = HttpContext.Current.Session("Login")

                            Dim objOutput As clbeReprocConcilCajas = objProc.Agregar_DatosDet(objInput)

                            If (objOutput.pCodError <> 0) Then
                                cont += 1
                            End If
                        End If
                    Next

                End If
            Next

            If (cont > 0) Then
                Call MostrarMensaje("Error", "Hubo error al cargar algún registro.")
            Else
                Call MostrarMensaje("Información", "Se cargó correctamente los datos.")
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            'msgTecnico = ex.ToString()
            SIOP.Utils.mensaje(Me, ex.Message())
        End Try
    End Sub

    Private Sub ModificarDatosDet()
        Dim objProc As New clbcReprocConcilCajas
        Dim objInput As New clbeReprocConcilCajas

        objInput.pIdProceso = Me.hddIdProceso.Value
        objInput.pIdDet = Me.hddIdDet.Value
        objInput.pIdCacs = Me.ddlCac_popupModificar.SelectedValue
        objInput.pIdServicio = Me.ddlServicio_popupModificar.SelectedValue
        objInput.pEstadoProcDet = Me.hddIdEstadoProcDet.Value
        objInput.pEstado = Me.hddEstado.Value
        objInput.pUsuario = HttpContext.Current.Session("Login")

        Try
            Dim objOutput As clbeReprocConcilCajas = objProc.Modificar_DatosDet(objInput)

            If (objOutput.pCodError = 0) Then
                Call MostrarMensaje("Información", "Se ha realizado la modificación.")
            Else
                Call MostrarMensaje("Advertencia", "No se puede modificar. Ya existe registro.")
            End If
        Catch ex As Exception
            Utils.mensaje(Me, "Error: No se pudo realizar la modificación.")
        End Try
    End Sub

    Private Sub EliminarDatosDet()
        Dim objProc As New clbcReprocConcilCajas
        Dim objInput As New clbeReprocConcilCajas

        objInput.pIdProceso = Me.hddIdProceso.Value
        objInput.pIdDet = Me.hddIdDet.Value
        objInput.pEstadoProcDet = Utils.EstadoProceso.Pendiente 'Me.hddIdEstadoProcDet.Value
        objInput.pEstado = Utils.EstadoRegistro.Borrar  ' Me.hddEstado.Value
        objInput.pUsuario = HttpContext.Current.Session("Login")

        Try
            Dim objOutput As clbeReprocConcilCajas = objProc.Eliminar_DatosDet(objInput)

            'If (objOutput.pCodError = 0) Then
            '    Call MostrarMensaje("Información", "Se ha realizado la eliminación.")
            'End If
        Catch ex As Exception
            Utils.mensaje(Me, "Error: No se pudo realizar la eliminación.")
        End Try
    End Sub

    Private Sub MostrarMensaje(_titulo As String, _msg As String)
        Me.lblTitulo_popupRespuesta.Text = _titulo
        Me.lblMensaje_popupRespuesta.Text = _msg
        Me.mpeMensaje.Enabled = True
        Me.mpeMensaje.Show()
    End Sub

    Private Sub OcultarMensaje()
        Me.lblMensaje_popupRespuesta.Text = ""
        Me.mpeMensaje.Enabled = False
        Me.mpeMensaje.Hide()
    End Sub

    Private Sub LLenarGrilla(_gv As GridView, _lista As List(Of clbeReprocConcilCajas))
        With _gv
            .DataSource = _lista
            .DataBind()

            Dim chkbox As CheckBox
            Dim estado As Int32 = Nothing

            For i As Integer = 0 To .Rows.Count - 1
                estado = Convert.ToInt32(.DataKeys(i).Values("pEstado").ToString())
                chkbox = .Rows(i).Cells(13).FindControl("chk")

                If (estado = 0) Then
                    chkbox.Checked = False
                Else
                    chkbox.Checked = True
                End If
            Next

            If (_lista.Count > 0) Then
                Me.btnExportarExcel_t3.Visible = True
            Else
                Me.btnExportarExcel_t3.Visible = False
                Me.PagerGridErrores.Visible = False
            End If

            Session("lista_t3") = _lista
        End With
    End Sub

#End Region


#Region "--- PAGINACION_T2 ---"
    Protected Sub Evento_ChangePager_t2(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores_t2.ChangePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        Call Me.PagerGridErrores_t2.SourceData(Me.gvListaDatosCargados_t2, GetListaDatosReprocCajas_t2())
    End Sub

    Protected Sub Evento_InicializePager_t2(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores_t2.InicializePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        Call Me.PagerGridErrores_t2.Inicialize(Me.gvListaDatosCargados_t2, GetListaDatosReprocCajas_t2())
    End Sub

    Protected Sub Evento_DataBound_t2(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvListaDatosCargados_t2.DataBound
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        Call Me.PagerGridErrores_t2.DescriptionPager(Me.gvListaDatosCargados_t2, GetListaDatosReprocCajas_t2())
    End Sub
#End Region


#Region "--- PAGINACION_T3 ---"
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.ChangePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        Call Me.PagerGridErrores.SourceData(Me.gvListaDatosCargados_t3, GetListaDatosReprocCajas_t3())
    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.InicializePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        Call Me.PagerGridErrores.Inicialize(Me.gvListaDatosCargados_t3, GetListaDatosReprocCajas_t3())
    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvListaDatosCargados_t3.DataBound
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        Call Me.PagerGridErrores.DescriptionPager(Me.gvListaDatosCargados_t3, GetListaDatosReprocCajas_t3())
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

    Protected Sub chkCacsTodos_t1_CheckedChanged(sender As Object, e As EventArgs)
        SeleccionarTodosGrilla(Me.gvListaCacs_t1, "chkCacsTodos_t1", "chkCacsSeleccionar_t1")
    End Sub

    Protected Sub chkServTodos_t1_CheckedChanged(sender As Object, e As EventArgs)
        SeleccionarTodosGrilla(Me.gvListaServicios_t1, "chkServTodos_t1", "chkServSeleccionar_t1")
    End Sub

    Protected Sub btnLimpiarFechas_t1_Click(sender As Object, e As EventArgs) Handles btnLimpiarFechas_t1.Click
        Call Limpiar_t1()
    End Sub

    Protected Sub btnCargarDatos_t1_Click(sender As Object, e As EventArgs) Handles btnCargarDatos_t1.Click
        If (ValidarBuscar()) Then
            If (ExisteCacSrv()) Then
                Call AgregarDatosCab(vp_msgTecnico)
                Call AgregarDatosDet()
                Call Limpiar_t1()

                WebBase.SaveAudit("CargarReprocesoCajas", "Cargar datos de conciliación de cajas") 'IDEA-141929 RU01
            End If
        End If
    End Sub

    Protected Sub btnOk_popup_Click(sender As Object, e As EventArgs) Handles btnOk_popup.Click
        Call OcultarMensaje()
    End Sub

    '//--

    Protected Sub ddl_t2_DataBound(sender As Object, e As EventArgs) Handles ddlCodProceso_t2.DataBound, ddlServicio_t2.DataBound, ddlCacs_t2.DataBound, ddlServicio_t3.DataBound, ddlCacs_t3.DataBound, ddlEstadoProc_t3.DataBound
        sender.Items.Insert(0, "--Todos--")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub btnBuscar_t2_Click(sender As Object, e As EventArgs) Handles btnBuscar_t2.Click
        Call LLenarGrilla(gvListaDatosCargados_t2, GetListaDatosReprocCajas_t2())

        WebBase.SaveAudit("CargarReprocesoCajas", "Buscar datos de conciliación") 'IDEA-141929 RU01
    End Sub

    Protected Sub imgBtnModificar_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        Me.mpeModificar.Enabled = True
        Me.mpeModificar.Show()

        Dim dato As clbeReprocConcilCajas = GetDatosGrilla(sender)

        With dato
            Me.lblTitulo_popupModificar.Text = "Modificar - Proceso Nro. " + .pIdProceso
            Me.ddlCac_popupModificar.SelectedValue = .pIdCacs
            Me.ddlServicio_popupModificar.SelectedValue = .pIdServicio

            Me.hddIdProceso.Value = .pIdProceso
            Me.hddIdDet.Value = .pIdDet
            Me.hddIdCac.Value = .pIdCacs
            Me.hddIdServicio.Value = .pIdServicio
            Me.hddIdEstadoProcDet.Value = .pEstadoProcDet
            Me.hddEstado.Value = .pEstado
        End With
    End Sub

    Protected Sub imgBtnEliminar_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs)
        Me.mpeSeleccion.Enabled = True
        Me.mpeSeleccion.Show()

        Dim dato As clbeReprocConcilCajas = GetDatosGrilla(sender)
        With dato
            Me.lblIdProceso_popupEliminar.Text = .pIdProceso
            Me.lblIdDet_popupEliminar.Text = .pIdServicio
            Me.lblCac_popupEliminar.Text = .pDescripCacs
            Me.lblServicio_popupEliminar.Text = .pDescripServicio

            Me.hddIdProceso.Value = .pIdProceso
            Me.hddIdDet.Value = .pIdDet
            Me.hddIdCac.Value = .pIdCacs
            Me.hddIdServicio.Value = .pIdServicio
            Me.hddIdEstadoProcDet.Value = .pEstadoProcDet
            Me.hddEstado.Value = .pEstado
        End With
    End Sub

    Protected Sub btnModificar_popupModificar_Click(sender As Object, e As EventArgs) Handles btnModificar_popupModificar.Click
        Call ModificarDatosDet()
        Call LLenarGrilla(gvListaDatosCargados_t2, GetListaDatosReprocCajas_t2())
        Me.gvListaDatosCargados_t2.SelectedIndex = -1

        WebBase.SaveAudit("CargarReprocesoCajas", "Modificar registro detalle de conciliación") 'IDEA-141929 RU01

        Me.mpeModificar.Enabled = False
        Me.mpeModificar.Hide()
    End Sub

    Protected Sub btnCancelar_popupModificar_Click(sender As Object, e As EventArgs) Handles btnCancelar_popupModificar.Click
        Me.mpeModificar.Enabled = False
        Me.mpeModificar.Hide()
    End Sub

    Protected Sub btnSi_popup_Click(sender As Object, e As EventArgs) Handles btnSi_popup.Click
        Call EliminarDatosDet()
        Call LLenarGrilla(gvListaDatosCargados_t2, GetListaDatosReprocCajas_t2())
        Me.gvListaDatosCargados_t2.SelectedIndex = -1

        WebBase.SaveAudit("CargarReprocesoCajas", "Eliminar registro detalle de conciliación") 'IDEA-141929 RU01

        Me.mpeSeleccion.Enabled = False
        Me.mpeSeleccion.Hide()
    End Sub

    Protected Sub btnLimpiar_t2_Click(sender As Object, e As EventArgs) Handles btnLimpiar_t2.Click
        Limpiar_t2()
    End Sub

    '//--

    Protected Sub btnBuscar_t3_Click(sender As Object, e As EventArgs) Handles btnBuscar_t3.Click
        Call LLenarGrilla(gvListaDatosCargados_t3, GetListaDatosReprocCajas_t3())

        WebBase.SaveAudit("CargarReprocesoCajas", "Consultar estado de los datos procesados") 'IDEA-141929 RU01
    End Sub

    Protected Sub btnLimpiar_t3_Click(sender As Object, e As EventArgs) Handles btnLimpiar_t3.Click
        Call Limpiar_t3()
    End Sub

    Protected Sub btnExportarExcel_t3_Click(sender As Object, e As EventArgs) Handles btnExportarExcel_t3.Click
        Try
            ' EXPORTA A UN ARCHIOVO EXCEL
            Dim nombreArch As String = "ReporteReprocesoCajas_" + Now.ToLongDateString
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, nombreArch)
        Catch ex As Exception
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + "Error al tratar de exportar el archivo: Mensaje: " + ex.Message))
        End Try
    End Sub

#End Region
    

End Class