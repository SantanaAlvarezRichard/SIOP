Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net
Imports System.Text

Partial Class wfrmIngresoPago
    Inherits System.Web.UI.Page
    Private CadReporte As StringBuilder = Nothing
    Private Ls_Entidad As List(Of clbeEntidad) = Nothing
    Private Ls_Servicio As List(Of clbeEntidad) = Nothing
    Private Ls_Cac As List(Of clbeEntidad) = Nothing
    Private Const ListaIngresos As String = "ListaIngreso"
    Private webBase As WebBase = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmIngresoPago))
    Private codres As String = String.Empty
    Private desres As String = String.Empty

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
    End Sub

    Private Sub ListarEntidad()
        Try
            Entidad.Entidad = New clbeEntidad
            Negocio.Entidad = New clbcEntidad

            Ls_Entidad = New List(Of clbeEntidad)
            Ls_Entidad = Negocio.Entidad.consultarEntidadesActivas()
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionIngresoPago", "Consultar Entidades")

            ddlEntidad.DataSource = Ls_Entidad
            ddlEntidad.DataTextField = "descripcion"
            ddlEntidad.DataValueField = "entidadid"
            ddlEntidad.DataBind()
            ddlEntidad.Items.Insert(0, New ListItem("Todas las entidades de recaudo.", 0))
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
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionIngresoPago", "Consultar Cacs")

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
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionIngresoPago", "Consultar Servicios")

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
            btnCambioEstado.Enabled = False
            txtFecInicio.Text = CDate(Date.Today.AddDays(-2)).ToString("dd/MM/yyyy")
            txtFecFin.Text = CDate(Date.Today.AddDays(-1)).ToString("dd/MM/yyyy")
            PagerGridErrores.Visible = False

            Call ComboATM(Me.ddlATM)  ' GB - 05/2014
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(String.Concat("[", "-", "]", " vbc.IngresoPagos - ", "Error : ", ex.Message.ToString))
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
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.IngresoPagos - MuestraFuente -  Error : " + ex.Message.ToString))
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
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.IngresoPagos - MuestraComboProducto -  Error : " + ex.Message.ToString))
        End Try
        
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

    '-------- GB 05-2014
    Public Sub Buscar()
        Try
            Dim codTipo As Integer = 0
            Dim codFuente As String
            Dim codEntidad As String
            Dim codCac As String
            Dim codServicio As Integer = 0
            Dim codFiltro As Integer = 0
            Dim codFiltroEstado As Integer = 0
            Dim objIngreso As New clbcInOut()
            Dim ListaIngreso As List(Of clbeInOut) = New List(Of clbeInOut)
            Dim fecInicio As Date
            Dim fecFin As Date
            Dim idATM As String

            'lblMensaje.Text = Nothing
            'lblMensajeIngreso.Text = Nothing
            If validaFecha(txtFecInicio.Text) = True And (validaFecha(txtFecFin.Text) = True Or txtFecFin.Text = "") Then
                codTipo = 1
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
                If txtFecFin.Text = "" Then
                    fecFin = fecInicio
                Else
                    fecFin = CDate(txtFecFin.Text).ToString("dd/MM/yyyy")
                End If

                idATM = Me.ddlATM.SelectedValue.ToString()


                If codFuente = "E" Then
                    ListaIngreso = objIngreso.consultarInOut(codTipo, codFuente, codEntidad, codServicio, codFiltro, codFiltroEstado, fecInicio, fecFin, idATM)
                ElseIf codFuente = "C" Then
                    ListaIngreso = objIngreso.consultarInOut(codTipo, codFuente, codCac, codServicio, codFiltro, codFiltroEstado, fecInicio, fecFin, idATM)
                End If
                If ListaIngreso.Count > 0 Then
                    Session("ListaIngreso") = ListaIngreso
                    dgLista.DataSource = ListaIngreso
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
                    dgLista.DataSource = Nothing
                    dgLista.DataBind()
                    btnProcesar.Enabled = False
                    btnExportar.Enabled = False
                    btnCambioEstado.Enabled = False
                    panelGrilla.Visible = False
                    lblMensaje.Text = "No existen datos para mostrar con los criterios de busqueda ingresados."
                End If
            Else
                lblMensaje.Text = "La fecha ingresada no es una fecha valida."
                dgLista.DataSource = Nothing
                dgLista.DataBind()
                btnProcesar.Enabled = False
                btnCambioEstado.Enabled = False
                btnExportar.Enabled = False
                panelGrilla.Visible = False
            End If

        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.IngresoPagos - Buscar -  Error : " + ex.Message.ToString))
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
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.IngresoPagos - ddlFuente_SelectedIndexChanged -  Error : " + ex.Message.ToString))
        End Try
        
    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        prsProcesando.DisplayAfter = 0
        lblMensaje.Text = Nothing
        lblMensajeIngreso.Text = Nothing

        Buscar()
        
    End Sub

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

    Public Sub Ingresar()
        Try
            Dim vTelefono, vMonto As String
            Dim MyCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
            Dim objIngreso As clbcInOut = New clbcInOut
            Dim listaIngreso As clbeInOut = New clbeInOut
            Dim listaIngresoLDI As clbeCliente = New clbeCliente
            Dim objIngresoLDI As clbcEstadoCuenta = New clbcEstadoCuenta
            Dim objIngresoWS As clbcInOut = New clbcInOut

            lblMensaje.Text = Nothing
            lblMensajeIngreso.Text = Nothing

            Dim cant As Integer = 0
            Dim err As Integer = 0
            Dim motivo As Integer

            For Each Row As GridViewRow In Me.dgLista.Rows
                MyCheckBox = CType(Row.FindControl("ckbsec"), System.Web.UI.WebControls.CheckBox)
                If MyCheckBox.Checked = False Then
                    Continue For
                Else
                    listaIngreso.IdCor = CLng(Row.Cells(1).Text)
                    listaIngreso.IdDoc = CLng(Row.Cells(41).Text)

                    If (CType(Row.Cells(3).Controls(1), LinkButton).Text = "&nbsp;") Then listaIngreso.CodCli = Nothing Else listaIngreso.CodCli = CType(Row.Cells(3).Controls(1), LinkButton).Text

                    listaIngreso.Monto = CDbl(Row.Cells(6).Text)
                    listaIngreso.CodMoneda = CInt(Row.Cells(15).Text)

                    If (HttpContext.Current.Session("Login") = "&nbsp;") Then listaIngreso.Usuanu = Nothing Else listaIngreso.Usuanu = HttpContext.Current.Session("Login")

                    listaIngreso.bdDest = CInt(Row.Cells(14).Text)

                    If (Row.Cells(7).Text = "&nbsp;") Then listaIngreso.FecPago = Nothing Else listaIngreso.FecPago = Row.Cells(7).Text

                    listaIngreso.CodFuente = Row.Cells(8).Text

                    If (Trim(Row.Cells(30).Text.ToString) = "&nbsp;") Then listaIngreso.CodAgencia = Nothing Else listaIngreso.CodAgencia = Trim(Row.Cells(30).Text.ToString)
                    If (Row.Cells(11).Text = "&nbsp;") Then listaIngreso.Recibo = Nothing Else listaIngreso.Recibo = Row.Cells(11).Text
                    If (Row.Cells(17).Text = "&nbsp;") Then listaIngreso.SerSut = Nothing Else listaIngreso.SerSut = Row.Cells(17).Text
                    If (Row.Cells(18).Text = "&nbsp;") Then listaIngreso.NumSut = Nothing Else listaIngreso.NumSut = Row.Cells(18).Text
                    If (Row.Cells(19).Text = "&nbsp;") Then listaIngreso.NroOpe = Nothing Else listaIngreso.NroOpe = Row.Cells(19).Text
                    If (Row.Cells(20).Text = "&nbsp;") Then listaIngreso.TipCan = Nothing Else listaIngreso.TipCan = Row.Cells(20).Text
                    If (Row.Cells(27).Text = "&nbsp;") Then listaIngreso.CodBan = Nothing Else listaIngreso.CodBan = Row.Cells(27).Text
                    If (Row.Cells(16).Text = "&nbsp;") Then listaIngreso.CodSrv = Nothing Else listaIngreso.CodSrv = Row.Cells(16).Text

                    listaIngreso.Estado = Row.Cells(25).Text


                    If (Row.Cells(26).Text = "&nbsp;") Then listaIngreso.EstadoDesc = Nothing Else listaIngreso.EstadoDesc = Row.Cells(26).Text
                    If (Row.Cells(32).Text = "&nbsp;") Then listaIngreso.pCodAplicacion = Nothing Else listaIngreso.pCodAplicacion = Row.Cells(32).Text
                    If (Row.Cells(33).Text = "&nbsp;") Then listaIngreso.pExtorno = Nothing Else listaIngreso.pExtorno = Row.Cells(33).Text
                    If (Row.Cells(34).Text = "&nbsp;") Then listaIngreso.pCodBanco = Nothing Else listaIngreso.pCodBanco = Row.Cells(34).Text
                    If (Row.Cells(35).Text = "&nbsp;") Then listaIngreso.pCodReenvia = Nothing Else listaIngreso.pCodReenvia = Row.Cells(35).Text
                    If (Row.Cells(36).Text = "&nbsp;") Then listaIngreso.pCodMoneda = Nothing Else listaIngreso.pCodMoneda = Row.Cells(36).Text
                    If (Row.Cells(37).Text = "&nbsp;") Then listaIngreso.pTipoIdentific = Nothing Else listaIngreso.pTipoIdentific = Row.Cells(37).Text
                    If (Row.Cells(38).Text = "&nbsp;") Then listaIngreso.pDatoIdentific = Nothing Else listaIngreso.pDatoIdentific = Row.Cells(38).Text
                    If (Row.Cells(39).Text = "&nbsp;") Then listaIngreso.pFechaHora = Nothing Else listaIngreso.pFechaHora = Row.Cells(39).Text
                    If (Row.Cells(40).Text = "&nbsp;") Then listaIngreso.pTrace = Nothing Else listaIngreso.pTrace = Row.Cells(40).Text
                    If (Row.Cells(2).Text = "&nbsp;") Then listaIngreso.pNroOperacion = Nothing Else listaIngreso.pNroOperacion = Row.Cells(2).Text
                    If (Row.Cells(42).Text = "&nbsp;") Then listaIngreso.pMedioPago = Nothing Else listaIngreso.pMedioPago = Row.Cells(42).Text
                    If (Row.Cells(43).Text = "&nbsp;") Then listaIngreso.pNroReferencia = Nothing Else listaIngreso.pNroReferencia = Row.Cells(43).Text

                    listaIngreso.pPagoEfectivo = Row.Cells(44).Text
                    listaIngreso.pPagoTotal = Row.Cells(45).Text

                    If (Row.Cells(46).Text = "&nbsp;") Then listaIngreso.pEstadoDeudor = Nothing Else listaIngreso.pEstadoDeudor = Row.Cells(46).Text
                    If (Row.Cells(47).Text = "&nbsp;") Then listaIngreso.pTipoServicio = Nothing Else listaIngreso.pTipoServicio = Row.Cells(47).Text

                    listaIngreso.pNroDocs = Row.Cells(48).Text
                    listaIngreso.pMontoPagado = Row.Cells(49).Text

                    '----------------------
                    If (Row.Cells(50).Text = "&nbsp;") Then
                        listaIngreso.pNroDocs = 0
                        listaIngreso.pNumeroDoc = Nothing
                    Else
                    listaIngreso.pNumeroDoc = Row.Cells(50).Text
                    End If

                    If (Row.Cells(51).Text = "&nbsp;") Then listaIngreso.pMontoOrigDeuda = Nothing Else listaIngreso.pMontoOrigDeuda = Row.Cells(51).Text

                    If listaIngreso.pMontoOrigDeuda = "&nbsp;" Then
                        listaIngreso.pMontoOrigDeuda = ""
                    End If
                    If listaIngreso.pNroReferencia = "&nbsp;" Then
                        listaIngreso.pNroReferencia = ""
                    End If

                    If listaIngreso.Estado <> -2 Then
                        If listaIngreso.bdDest = 3 Then ' DAC
                            listaIngreso = objIngreso.IngresarPagoSAP(listaIngreso)
                        Else
                            listaIngreso = objIngresoWS.ingresoPagoWS(listaIngreso)
                        End If

                        If listaIngreso.resultado = 0 Then
                            motivo = 2
                        Else
                            motivo = 4
                        End If
                        Try
                            listaIngreso = objIngreso.ActualizaEstado(listaIngreso, motivo)
                        Catch ex As Exception
                            log.Error(String.Concat("[", "-", "]", " vbc.IngresoPagos - ", "Error : ", ex.Message.ToString))
                            err = err + 1
                        End Try
                        If listaIngreso.resultado = 0 Then
                            cant = cant + 1
                        Else
                            err = err + 1
                        End If
                    End If


                End If
            Next

            Buscar()
            If err = 0 Then
                lblMensajeIngreso.Text = "Se ingresó correctamente  " & cant & "  documento(s)."
            ElseIf cant > 0 Then
                lblMensajeIngreso.Text = "Se ha detectado  " & err & "  error(es) al intentar ingresar los documentos./n Pero se llego a ingresar  " & cant & "  documento(s)."
            ElseIf cant = 0 Then
                lblMensajeIngreso.Text = "No se pudo ingresar ningun documento. Verificar la información enviada."
            End If

            vTelefono = String.Empty
            vMonto = String.Empty
            webBase = New WebBase
            webBase.registrarAuditoria("gConstkeyRecaudacionIngresarPagos", "Se realizo el Ingreso de pago de " + Convert.ToString(cant) + " registros.", vTelefono, vMonto)

        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.IngresoPagos - Ingresar -  Error : " + ex.Message.ToString))
        End Try
    End Sub

    Private Sub btnProcesar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcesar.Click
        Ingresar()
    End Sub

    Public Sub CambiarEstado()
        Dim vTelefono, vMonto As String
        Dim MyCheckBox As System.Web.UI.WebControls.CheckBox = Nothing
        Dim objIngreso As clbcInOut = New clbcInOut
        Dim listaIngreso As clbeInOut = New clbeInOut
        Dim cant As Integer = 0
        Dim err As Integer = 0
        Dim motivo As Integer

        lblMensaje.Text = Nothing
        lblMensajeIngreso.Text = Nothing

        For Each Row As GridViewRow In Me.dgLista.Rows
            MyCheckBox = CType(Row.FindControl("ckbsec"), System.Web.UI.WebControls.CheckBox)
            If MyCheckBox.Checked = False Then
                Continue For
            Else
                listaIngreso.IdCor = CLng(Row.Cells(1).Text)
                listaIngreso.Estado = CInt(Row.Cells(25).Text)

                'If listaIngreso.Estado = -2 Then
                '    lblMensaje.Text = "No se puede cambiar el estado del registro ya que se encuentra deshabilitado."
                'Else
                If listaIngreso.Estado = -2 Then
                    motivo = 0
                Else
                    motivo = 1
                End If

                Try
                    listaIngreso = objIngreso.ActualizaEstado(listaIngreso, motivo)
                Catch ex As Exception
                    log.Error(String.Concat("[", "-", "]", " vbc.AnulacionPagos - ", "Error : ", ex.Message.ToString))
                    err = err + 1
                End Try
                If listaIngreso.resultado = 0 Then
                    cant = cant + 1
                Else
                    err = err + 1
                End If
                'End If
            End If
        Next

        If cant > 0 Then
            lblMensajeIngreso.Text = "Se cambiaron los estados correctamente de  " & cant & "  documento(s)."
        ElseIf err > 0 Then
            lblMensajeIngreso.Text = "Se han detectado  " & err & "  error(es) al intentar cambiar los estados de los documentos./n Pero se cambiaron de  " & cant & "  documento(s)."
        ElseIf cant = 0 Then
            lblMensajeIngreso.Text = "No se pudo cambiar el estado de ningun documento. Verificar la información enviada."
        End If
        Buscar()

        vTelefono = String.Empty
        vMonto = String.Empty
        webBase = New WebBase
        webBase.registrarAuditoria("gConstkeyRecaudacionCambioEstadoIngreso", "Se cambiaron los estados correctamente de " + Convert.ToString(cant) + " documentos.", vTelefono, vMonto)



    End Sub

    Private Sub btnCambioEstado_Click(sender As Object, e As System.EventArgs) Handles btnCambioEstado.Click
        CambiarEstado()
    End Sub

    Private Function BuscarMensaje(ByVal codErr As Integer) As String
        Dim strMensaje As String = ""
        Select Case codErr
            Case 2
                strMensaje = "No se encontraron documentos pendientes de pago"
            Case 3
                strMensaje = "Documento / Recibo a pagar no válido"
            Case 5
                strMensaje = "En este momento no podemos procesar su operación. Por favor comuníquese con Service Desk"
            Case 6
                strMensaje = "La anulación no se pudo realizar. Por favor comuníquese con Service Desk"
            Case 7
                strMensaje = "Número telefónico o factura no existe."
            Case 8
                strMensaje = "Verifique los datos ingresados. Por favor vuelva a intentar."
        End Select
        Return strMensaje
    End Function

    Private Sub ExportarPagina()
        Dim vTelefono, vMonto As String
        vTelefono = String.Empty
        vMonto = String.Empty
        webBase = New WebBase
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarCadReporte())
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ReporteIngresos-" & CStr(Now))
            
            webBase.registrarAuditoria("gConstkeyRecaudacionExportarIngresos", "Se realizó la exportacion de los ingresos de pago.", vTelefono, vMonto)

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
        ListaErr = Session(ListaIngresos)
        With lResult
            .Append("<TABLE border='1px'>")
            .Append("<TR>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >NRO OPE.</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >COD. CLIENTE</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >NOMBRE CLIENTE</TD>")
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
                lblNombreCliente.Text = "No Existen datos del cliente seleccionado."
                lblSaldoActual.Text = ""
                dgDetalleEstadoCuenta.DataSource = Nothing
                dgDetalleEstadoCuenta.DataBind()
            End If
            ModalPopupExtender1.Show()
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net(" vbc.IngresoPagos - lnkCustDetails_Click -  Error : " + ex.Message.ToString))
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

        Call Me.PagerGridErrores.SourceData(Me.dgLista, Session(ListaIngresos))

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.Inicialize(Me.dgLista, Session(ListaIngresos))

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgLista.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.DescriptionPager(Me.dgLista, Session(ListaIngresos))

    End Sub
#End Region



    Private Sub dgLista_SelectedIndexChanged(sender As Object, e As GridViewRowEventArgs) Handles dgLista.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim objIngreso As New clbcInOut()
            Dim estado As Integer = Convert.ToInt16(e.Row.Cells(25).Text)
            Dim chkb As CheckBox = e.Row.FindControl("ckbsec")
            Dim fteDest As Integer = Convert.ToInt16(e.Row.Cells(14).Text)
            If estado = 1 Then
                chkb.Enabled = False
            End If
            If fteDest = 3 Then
                e.Row.Cells(3).Enabled = False
            End If
        End If
    End Sub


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
