Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net
Imports System.Text

Partial Class wfrmAnulacionPago
    Inherits System.Web.UI.Page
    Private CadReporte As StringBuilder = Nothing
    Private Ls_Entidad As List(Of clbeEntidad) = Nothing
    Private Ls_Servicio As List(Of clbeEntidad) = Nothing
    Private Ls_Cac As List(Of clbeEntidad) = Nothing
    Private Const ListaAnulaciones As String = "ListaAnulacion"
    Private webBase As WebBase = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmAnulacionPago))

#Region "--- LLENAR COMBOS ---"   ''''''''''' GB - 05-2014
    Private Sub ComboATM(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcInOut()
            Dim lista As List(Of clbeInOut) = objNeg.ListarAtmActivos()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "pIdATM"
                    .DataTextField = "pDescripATM"
                    .DataBind()
                End With
            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo ATM.")
        End Try
    End Sub
#End Region

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        prsProcesando.DisplayAfter = 0
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If
        If IsPostBack Then Return
        Call Me.MuestraFuente("o")
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.Inicializar()
        'Me.btnBuscar.Attributes.Add("onclick", "Busqueda()")
    End Sub

    Private Sub ListarEntidad()
        Try
            Entidad.Entidad = New clbeEntidad
            Ls_Entidad = New List(Of clbeEntidad)
            Ls_Entidad = Negocio.Entidad.consultarEntidadesActivas()
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", "Consultar Entidades")

            ddlEntidad.DataSource = Ls_Entidad
            ddlEntidad.DataTextField = "descripcion"
            ddlEntidad.DataValueField = "entidadid"
            ddlEntidad.DataBind()
            ddlEntidad.Items.Insert(0, New ListItem("Todas las entidad de recaudo.", 0))
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarEntidad", ex.Message.ToString))
        End Try
    End Sub

    Private Sub ListarCac()
        Try
            Negocio.Entidad = New clbcEntidad
            Entidad.Entidad = New clbeEntidad
            Ls_Cac = New List(Of clbeEntidad)
            Ls_Cac = Negocio.Entidad.consultarCacsActivas()
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", "Consultar Cacs")

            ddlCac.DataSource = Ls_Cac
            ddlCac.DataTextField = "descripcion"
            ddlCac.DataValueField = "entidadid"
            ddlCac.DataBind()
            ddlCac.Items.Insert(0, New ListItem("Todos los CAC's (centro de atención al cliente)", 0))
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarCac", ex.Message.ToString))
        End Try
    End Sub

    Private Sub ListarServicio()
        Try
            Entidad.Entidad = New clbeEntidad
            Ls_Servicio = New List(Of clbeEntidad)
            Ls_Servicio = Negocio.Entidad.consultarServiciosActivos()
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", "Consultar Servicios")

            ddlServicio.DataSource = Ls_Servicio
            ddlServicio.DataTextField = "descripcion"
            ddlServicio.DataValueField = "entidadid"
            ddlServicio.DataBind()
            ddlServicio.Items.Insert(0, New ListItem("...Seleccione un servicio", 0))
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarServicio", ex.Message.ToString))
        End Try
    End Sub

    Private Sub ListarProducto()
        Try
            ddlProducto.Items.Clear()
            ddlProducto.Items.Add(New ListItem("Mostrar Todos"))
            ddlProducto.Items.Add(New ListItem("Mostrar solo DAC's."))
            ddlProducto.Items.Add(New ListItem("Mostrar sin DAC's."))
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarProducto", ex.Message.ToString))
        End Try
    End Sub

    Private Sub ListarFuente()
        Try
            ddlFuente.Items.Clear()
            ddlFuente.Items.Add(New ListItem("Entidades Recaudadoras"))
            ddlFuente.Items.Add(New ListItem("CAC's - Centros de Ateción al Cliente"))
            ddlFuente.Items.Insert(0, New ListItem("...Seleccione un Canal de Recaudo", 0))
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarFuente", ex.Message.ToString))
        End Try
    End Sub

    Private Sub ListarFiltroEstado()
        Try
            ddlFiltroEstado.Items.Clear()
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar todos los estados."))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los pendientes."))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los procesados"))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los errores"))
            ddlFiltroEstado.Items.Add(New ListItem("Mostrar solo los deshabilitados"))
            ddlFiltroEstado.SelectedIndex = 1
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarFiltroEstado", ex.Message.ToString))
        End Try
    End Sub

    Private Sub Inicializar()
        Try
            Call Me.ListarFuente()
            Call Me.ListarEntidad()
            Call Me.ListarCac()
            Call Me.ListarServicio()
            Call Me.ListarFiltroEstado()
            btnBuscar.Enabled = False
            btnExportar.Enabled = False
            txtFecInicio.Text = CDate(Date.Today.AddDays(-2)).ToString("dd/MM/yyyy")
            txtFecFin.Text = CDate(Date.Today.AddDays(-1)).ToString("dd/MM/yyyy")
            PagerGridErrores.Visible = False

            Call ComboATM(Me.ddlATM)  ' GB - 05/2014
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(String.Concat("[", "-", "]", " vbc.AnulacionPagos - ", "Error : ", ex.Message.ToString))
        End Try
    End Sub

    Public Sub MuestraFuente(ByVal Fuente As String)
        Try
            If Fuente = "E" Then
                ddlEntidad.Visible = True
                ddlCac.Visible = False
                ddlVacio.Visible = False
                Call Me.ListarEntidad()
            ElseIf Fuente = "C" Then
                ddlEntidad.Visible = False
                ddlCac.Visible = True
                ddlVacio.Visible = False
                Call Me.ListarCac()
            Else
                ddlEntidad.Visible = False
                ddlCac.Visible = False
                ddlVacio.Visible = True
            End If
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.AnulacionPago - MuestraFuente -  Error : " + ex.Message.ToString))
        End Try
        
    End Sub

    Public Sub MuestraComboProducto()
        Try
            If ddlFuente.SelectedIndex = 1 And ddlServicio.SelectedIndex = 3 Then
                ddlProducto.Visible = True
                ddlProducto.Enabled = True
                ddlVacio1.Visible = False
                ddlProducto.SelectedIndex = 2
            Else
                ddlProducto.SelectedIndex = 0
                ddlProducto.Visible = False
                ddlProducto.Enabled = False
                ddlVacio1.Visible = True
            End If
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.AnulacionPago - MuestraComboProducto -  Error : " + ex.Message.ToString))
        End Try
        
    End Sub

    '-------- GB 05-2014
    Public Sub Buscar()
        Try
            Dim codTipo As Integer
            Dim codFuente As String
            Dim codEntidad As String
            Dim codCac As String
            Dim codServicio As Integer
            Dim codFiltro As Integer
            Dim codFiltroEstado As Integer
            Dim objAnulacion As New clbcInOut()
            Dim ListaAnulacion As List(Of clbeInOut) = New List(Of clbeInOut)
            Dim fecInicio As Date
            Dim fecFin As Date
            Dim idATM As String

            'lblMensaje.Text = Nothing
            'lblMensajeAnulacion.Text = Nothing

            If validaFecha(txtFecInicio.Text) = True And (validaFecha(txtFecFin.Text) = True Or txtFecFin.Text = "") = True Then
                codTipo = 0
                If ddlFuente.SelectedIndex = 1 Then
                    codFuente = "E"
                Else : codFuente = "C"
                End If
                codServicio = ddlServicio.SelectedItem.Value
                codEntidad = ddlEntidad.SelectedItem.Value
                codCac = ddlCac.SelectedItem.Value
                If codServicio = 3 Then
                    codFiltro = ddlProducto.SelectedIndex.ToString
                End If
                codFiltroEstado = ddlFiltroEstado.SelectedIndex.ToString + 1

                fecInicio = CDate(txtFecInicio.Text).ToString("dd/MM/yyyy")
                'fecInicio = txtFecInicio.Text
                If txtFecFin.Text = "" Then
                    fecFin = fecInicio
                Else
                    fecFin = CDate(txtFecFin.Text).ToString("dd/MM/yyyy")
                End If

                idATM = Me.ddlATM.SelectedValue.ToString()

                'If codFuente = "E" Then
                '    ListaAnulacion = objAnulacion.consultarInOut(codTipo, codFuente, codEntidad, codServicio, codFiltro, codFiltroEstado, fecini, fecfin, idATM)
                'ElseIf codFuente = "C" Then
                '    ListaAnulacion = objAnulacion.consultarInOut(codTipo, codFuente, codCac, codServicio, codFiltro, codFiltroEstado, fecini, fecfin, idATM)
                'End If
                If codFuente = "E" Then
                    ListaAnulacion = objAnulacion.consultarInOut(codTipo, codFuente, codEntidad, codServicio, codFiltro, codFiltroEstado, fecInicio, fecfin, idATM)
                ElseIf codFuente = "C" Then
                    ListaAnulacion = objAnulacion.consultarInOut(codTipo, codFuente, codCac, codServicio, codFiltro, codFiltroEstado, fecInicio, fecfin, idATM)
                End If
                If ListaAnulacion.Count > 0 Then
                    Session("ListaAnulacion") = ListaAnulacion
                    dgLista.DataSource = ListaAnulacion
                    dgLista.DataBind()
                    If ddlServicio.SelectedIndex = 5 Then
                        btnProcesar.Enabled = False
                        btnExportar.Enabled = False
                        btnCambioEstado.Enabled = False
                    Else
                        btnProcesar.Enabled = True
                        btnExportar.Enabled = True
                        btnCambioEstado.Enabled = True
                    End If

                    panelGrilla.Visible = True
                    
                Else
                    lblMensaje.Text = "No existen datos para mostrar con los criterios de busqueda ingresados."
                    dgLista.DataSource = Nothing
                    dgLista.DataBind()
                    btnProcesar.Enabled = False
                    btnExportar.Enabled = False
                    btnCambioEstado.Enabled = False
                    panelGrilla.Visible = False
                End If
            Else
                lblMensaje.Text = "La fecha ingresada no es una fecha valida."
                dgLista.DataSource = Nothing
                dgLista.DataBind()
                btnProcesar.Enabled = False
                btnExportar.Enabled = False
                btnCambioEstado.Enabled = False
                panelGrilla.Visible = False
            End If
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.AnulacionPago - Buscar -  Error : " + ex.Message.ToString))
        End Try
        
    End Sub

    Public Sub Anular()
        Try
            Dim vTelefono, vMonto As String
            Dim MyCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
            Dim objAnulacion As clbcInOut = New clbcInOut
            Dim listaAnulacion As clbeInOut = New clbeInOut
            Dim listaAnulacionLDI As clbeCliente = New clbeCliente
            Dim objAnulacionLDI As clbcEstadoCuenta = New clbcEstadoCuenta
            Dim cant As Integer = 0
            Dim err As Integer = 0
            Dim motivo As Integer
            Dim objAnulacionWS As clbcInOut = New clbcInOut

            lblMensaje.Text = Nothing
            lblMensajeAnulacion.Text = Nothing
            For Each Row As GridViewRow In Me.dgLista.Rows
                MyCheckBox = CType(Row.FindControl("ckbsec"), System.Web.UI.WebControls.CheckBox)
                If MyCheckBox.Checked = False Then
                    Continue For
                Else
                    Dim ddl As DropDownList = Row.FindControl("ddlMotivo")
                    Dim txt As TextBox = Row.FindControl("txtObservaciones")
                    listaAnulacion.IdCor = CLng(Row.Cells(1).Text)
                    listaAnulacion.IdDoc = CLng(Row.Cells(34).Text)
                    listaAnulacion.CodCli = CType(Row.Cells(3).Controls(1), LinkButton).Text
                    listaAnulacion.Usuanu = HttpContext.Current.Session("Login")
                    listaAnulacion.Motanu = ddl.SelectedValue.ToString
                    listaAnulacion.DesMotanu = ddl.SelectedItem.Text
                    listaAnulacion.Observaciones = txt.Text.ToString
                    listaAnulacion.bdDest = CInt(Row.Cells(17).Text)
                    listaAnulacion.Estado = CInt(Row.Cells(19).Text)
                    listaAnulacion.EstadoDesc = CStr(Row.Cells(20).Text)
                    listaAnulacion.Recibo = CStr(Row.Cells(11).Text)
                    listaAnulacion.NroOpe = CStr(Row.Cells(16).Text)
                    listaAnulacion.pCodAplicacion = CStr(Row.Cells(25).Text)
                    listaAnulacion.pExtorno = CStr(Row.Cells(26).Text)
                    listaAnulacion.pCodBanco = CStr(Row.Cells(27).Text)
                    listaAnulacion.pCodReenvia = CStr(Row.Cells(28).Text)
                    listaAnulacion.pCodMoneda = CStr(Row.Cells(29).Text)
                    listaAnulacion.pTipoIdentific = CStr(Row.Cells(30).Text)
                    listaAnulacion.pDatoIdentific = CStr(Row.Cells(31).Text)
                    listaAnulacion.pFechaHora = CStr(Row.Cells(32).Text)
                    listaAnulacion.pTrace = CStr(Row.Cells(33).Text)
                    listaAnulacion.pNroOperacion = CStr(Row.Cells(2).Text)
                    listaAnulacion.pImportePago = CStr(Row.Cells(35).Text)
                    listaAnulacion.pCodTipoServicio = CStr(Row.Cells(36).Text)
                    listaAnulacion.pCodBancoOrig = CStr(Row.Cells(37).Text)
                    listaAnulacion.pCodReenviaOrig = CStr(Row.Cells(38).Text)
                    listaAnulacion.pTraceOrig = CStr(Row.Cells(39).Text)
                    listaAnulacion.pFechaHoraOrig = CStr(Row.Cells(40).Text)
                    listaAnulacion.pNroOperCobOrig = CStr(Row.Cells(41).Text)
                    listaAnulacion.pNombreComercio = ""
                    listaAnulacion.pNroComercio = ""
                    listaAnulacion.pCodAgencia = ""
                    listaAnulacion.pCodCanal = ""
                    listaAnulacion.pCodCiudad = ""
                    listaAnulacion.pNroTerminal = ""
                    listaAnulacion.pPlaza = ""
                    listaAnulacion.pNroReferencia = ""

                    If listaAnulacion.Estado <> 1 Then
                        If listaAnulacion.bdDest = 3 Then
                            listaAnulacion = objAnulacion.AnularPagoSAP(listaAnulacion)
                        Else
                            listaAnulacion = objAnulacionWS.anularPagoWS(listaAnulacion)
                        End If
                        If listaAnulacion.resultado = 0 Then
                            motivo = 3
                        Else
                            motivo = 5
                        End If
                        Try
                            listaAnulacion = objAnulacion.ActualizaEstado(listaAnulacion, motivo)
                        Catch ex As Exception
                            log.Error(String.Concat("[", "-", "]", " vbc.AnulacionPagos - ", "Error : ", ex.Message.ToString))
                            err = err + 1
                        End Try
                        If listaAnulacion.resultado = 0 Then
                            cant = cant + 1
                        Else
                            err = err + 1
                        End If

                    End If

                End If
            Next
            Buscar()
            If err = 0 Then
                lblMensajeAnulacion.Text = "Se anularon correctamente  " & cant & "  documento(s)."
            ElseIf cant > 0 Then
                lblMensajeAnulacion.Text = "Se han detectado  " & err & "  error(es) al intentar anular los documentos./n Pero se llegaron a anular  " & cant & "  documento(s)."
            ElseIf cant = 0 Then
                lblMensajeAnulacion.Text = "No se pudo anular ningun documento. Verificar la información enviada."
            End If
            vTelefono = String.Empty
            vMonto = String.Empty
            webBase = New WebBase
            webBase.registrarAuditoria("gConstkeyRecaudacionAnularPagos", "Se realizo la Anulación de pago de " + Convert.ToString(cant) + " registros.", vTelefono, vMonto)
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.AnulacionPago - Anular -  Error : " + ex.Message.ToString))
        End Try
        
    End Sub

    Public Sub CambiarEstado()
        Try
            Dim vTelefono, vMonto As String
            Dim MyCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
            Dim objAnulacion As clbcInOut = New clbcInOut
            Dim listaAnulacion As clbeInOut = New clbeInOut
            Dim cant As Integer = 0
            Dim err As Integer = 0
            Dim motivo As Integer

            lblMensaje.Text = Nothing
            lblMensajeAnulacion.Text = Nothing
            For Each Row As GridViewRow In Me.dgLista.Rows
                MyCheckBox = CType(Row.FindControl("ckbsec"), System.Web.UI.WebControls.CheckBox)
                If MyCheckBox.Checked = False Then
                    Continue For
                Else
                    listaAnulacion.IdCor = CLng(Row.Cells(1).Text)
                    listaAnulacion.Estado = CInt(Row.Cells(19).Text)
                    'If listaAnulacion.Estado = -2 Then
                    '    lblMensaje.Text = "No se puede cambiar el estado del registro ya que se encuentra deshabilitado."
                    'Else
                    If listaAnulacion.Estado = -2 Then
                        motivo = 0
                    Else
                        motivo = 1
                    End If
                    Try
                        listaAnulacion = objAnulacion.ActualizaEstado(listaAnulacion, motivo)
                    Catch ex As Exception
                        log.Error(String.Concat("[", "-", "]", " vbc.AnulacionPagos - ", "Error : ", ex.Message.ToString))
                        err = err + 1
                    End Try
                    If listaAnulacion.resultado = 0 Then
                        cant = cant + 1
                    Else
                        err = err + 1
                    End If
                    'End If
                End If
            Next

            If cant > 0 Then
                lblMensajeAnulacion.Text = "Se cambiaron los estados correctamente de  " & cant & "  documentos."
            ElseIf err > 0 Then
                lblMensajeAnulacion.Text = "Se han detectado  " & err & "  errores al intentar cambiar los estados de los documentos./n pero se cambiaron de  " & cant & "  documentos."
            ElseIf cant = 0 Then
                lblMensajeAnulacion.Text = "No se pudo cambiar el estado de ningun documento. Verificar la información enviada."
            End If
            Buscar()
            vTelefono = String.Empty
            vMonto = String.Empty
            webBase = New WebBase
            webBase.registrarAuditoria("gConstkeyRecaudacionCambioEstadoAnulacion", "Se cambiaron los estados correctamente de " + Convert.ToString(cant) + " documentos.", vTelefono, vMonto)
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.AnulacionPago - CambiarEstado -  Error : " + ex.Message.ToString))
        End Try
        
    End Sub

    Public Sub ddlFuente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlFuente.SelectedIndexChanged
        Try
            If ddlFuente.SelectedIndex = 1 Then
                MuestraFuente("E")
                btnBuscar.Enabled = True
            ElseIf ddlFuente.SelectedIndex = 2 Then
                MuestraFuente("C")
                btnBuscar.Enabled = True
            Else
                MuestraFuente("o")
                btnBuscar.Enabled = False
            End If
            MuestraComboProducto()
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.AnulacionPago - ddlFuente_SelectedIndexChanged -  Error : " + ex.Message.ToString))
        End Try
        
    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        lblMensaje.Text = Nothing
        lblMensajeAnulacion.Text = Nothing
        Buscar()
    End Sub

    Protected Sub btnProcesar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnProcesar.Click
        Anular()
    End Sub

    Protected Sub dgLista_SelectedIndexChanged(sender As Object, e As GridViewRowEventArgs) Handles dgLista.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim objAnulacion As New clbcInOut()
            Dim ListaMotivos As List(Of clbeInOut) = New List(Of clbeInOut)
            Dim fteDest As Integer = Convert.ToInt16(e.Row.Cells(17).Text)
            Dim estado As Integer = Convert.ToInt16(e.Row.Cells(19).Text)
            Dim motanu As String = e.Row.Cells(42).Text
            Dim codmotanu As String = Nothing
            Dim x As String = Nothing
            Dim y As String = Nothing
            Dim chkb As CheckBox = e.Row.FindControl("ckbsec")
            ListaMotivos = objAnulacion.consultarMotivos(fteDest)
            If motanu = "&nbsp;" Then
                motanu = ""
            End If
            For Each rowItem As clbeInOut In ListaMotivos
                x = rowItem.Motanu
                y = rowItem.DesMotanu
                If motanu = y Then
                    codmotanu = x
                End If
            Next
            Dim DDL As DropDownList = e.Row.FindControl("ddlMotivo")
            DDL.DataSource = ListaMotivos
            DDL.DataTextField = "DesMotanu"
            DDL.DataValueField = "Motanu"
            DDL.DataBind()
            DDL.Items.Insert(0, New ListItem("...Seleccione un motivo", "00"))
            If fteDest = 3 Then
                e.Row.Cells(3).Enabled = False
                If motanu <> "" Then
                    DDL.SelectedValue = codmotanu
                Else
                    DDL.SelectedIndex = 1
                End If

            Else
                DDL.Items.Clear()
                DDL.Items.Insert(0, New ListItem("", "00"))
                DDL.Enabled = False
            End If

            If estado = 1 Then
                chkb.Enabled = False

            End If
        End If
    End Sub

    Private Function validaFecha(ByVal fecha As String)
        Dim band As Boolean
        Dim fechaValida As Date
        Try
            fechaValida = Convert.ToDateTime(fecha)
            band = True
        Catch ex As Exception
            band = False
        End Try
        Return band
    End Function


    Private Sub ddlServicio_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlServicio.SelectedIndexChanged
        ListarProducto()
        MuestraComboProducto()
    End Sub

    Protected Sub chkSelectAll_CheckedChange(ByVal sender As CheckBox, ByVal e As EventArgs)
        Dim chk As CheckBox
        For Each rowItem As GridViewRow In dgLista.Rows
            chk = rowItem.FindControl("ckbsec")
            chk.Checked = sender.Checked
        Next
    End Sub

    Private Sub btnCambioEstado_Click(sender As Object, e As System.EventArgs) Handles btnCambioEstado.Click
        CambiarEstado()
    End Sub

    Private Sub ExportarPagina()
        Dim vTelefono, vMonto As String
        vTelefono = String.Empty
        vMonto = String.Empty
        webBase = New WebBase
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarCadReporte())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ReporteAnulaciones-" & CStr(Now))
            webBase.registrarAuditoria("gConstkeyRecaudacionExportarAnulaciones", "Se realizó la exportacion de las anulaciones de pago.", vTelefono, vMonto)
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click
        ExportarPagina()
    End Sub

    Private Function GenerarCadReporte() As String
        Dim lResult As New StringBuilder
        Dim ListaErr As List(Of clbeInOut) = New List(Of clbeInOut)
        ListaErr = Session(ListaAnulaciones)
        With lResult
            .Append("<TABLE border='1px'>")
            .Append("<TR>")
            
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >NRO OPE.</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >CustomerID</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >CLIENTE</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >MONEDA</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >MONTO</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >FECHA</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >ENT./CAC</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >RECIBO</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >ESTADO</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >MENSAJE RETORNO</TD>" & vbCrLf)
            .Append("</TR>")

            For Each i As clbeInOut In ListaErr
                .Append("<TR>" & vbCrLf)
                .Append("<TD style='mso-number-format: \@' align=center>" & i.pNroOperacion & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.CodCli & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.NomCli & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.DescMoneda & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.MontoStr & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.FecPago & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.NomFuente & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.Recibo & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.EstadoDesc & "</TD>")
                .Append("<TD style='mso-number-format: \@' align=center>" & i.MsgError & "</TD>")
                
                .Append("</TR>" & vbCrLf)
            Next
            .Append("</TABLE>")
        End With
        Return lResult.ToString
    End Function

    Protected Sub lnkCustDetails_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim lb As LinkButton = TryCast(sender, LinkButton)
            Dim custID As String = lb.Text
            lblCustValue.Text = custID
            Dim objIngresoWS As clbcInOut = New clbcInOut
            Dim codcliente As String
            Dim fechadesde As String
            Dim tipoconsulta As String
            Dim tiposerv As String
            Dim ListaIngreso As List(Of clbeInOut) = New List(Of clbeInOut)
            Dim servicio As String
            Dim codres As String = String.Empty
            Dim desres As String = String.Empty

            If ddlServicio.SelectedIndex = 1 Then
                servicio = "FIJA"
            ElseIf ddlServicio.SelectedIndex = 2 Then
                servicio = "PAGINAS"
            ElseIf ddlServicio.SelectedIndex = 3 Then
                servicio = "MOVIL"
            Else
                servicio = ""
            End If

            codcliente = custID
            fechadesde = "" 'txtFecInicio.Text
            tipoconsulta = ""
            tiposerv = servicio
            ListaIngreso = objIngresoWS.consultaEstadoCuentaWS(codcliente, fechadesde, tipoconsulta, tiposerv, codres, desres)
            If ListaIngreso.Count > 0 Then
                lblNombreCliente.Text = ListaIngreso.Item(0).xNombreCliente
                lblSaldoActual.Text = String.Format("{0:0.00}", ListaIngreso.Item(0).xDeudaActual)
                dgDetalleEstadoCuenta.DataSource = ListaIngreso
                dgDetalleEstadoCuenta.DataBind()

            Else
                lblNombreCliente.Text = "No existen datos del cliente seleccionado."
                lblSaldoActual.Text = ""
                dgDetalleEstadoCuenta.DataSource = Nothing
                dgDetalleEstadoCuenta.DataBind()
            End If
            ModalPopupExtender1.Show()
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.AnulacionPago - lnkCustDetails_Click -  Error : " + ex.Message.ToString))
        End Try
    End Sub

    Private Sub dgDetalleEstadoCuenta_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgDetalleEstadoCuenta.PageIndexChanging
        dgDetalleEstadoCuenta.PageIndex = e.NewPageIndex
        Dim ListaEstadoCuenta As New List(Of clbeInOut)
        ListaEstadoCuenta = TryCast(Session("ListaEstadoCuenta"), List(Of clbeInOut))
        dgDetalleEstadoCuenta.DataSource = ListaEstadoCuenta
        dgDetalleEstadoCuenta.DataBind()
    End Sub



#Region "--- PAGINACION ---"
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.SourceData(Me.dgLista, Session(ListaAnulaciones))

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.Inicialize(Me.dgLista, Session(ListaAnulaciones))

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgLista.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.DescriptionPager(Me.dgLista, Session(ListaAnulaciones))

    End Sub
#End Region



    ' GB 05-2014
    Protected Sub ddlATM_DataBound(sender As Object, e As EventArgs) Handles ddlATM.DataBound
        sender.Items.Insert(0, "Todos los ATM")
        sender.Items(0).Value = ""
    End Sub

    Protected Sub ddlEntidad_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEntidad.SelectedIndexChanged
        Dim idATM As Int32 = 20
        Dim valueATM As Int32 = Convert.ToInt32(Me.ddlEntidad.SelectedValue)

        If (idATM = valueATM) Then
            Me.ddlATM.Visible = True
        Else
            Me.ddlATM.Visible = False
            Me.ddlATM.SelectedIndex = 0
        End If
    End Sub

    ''''''



End Class
