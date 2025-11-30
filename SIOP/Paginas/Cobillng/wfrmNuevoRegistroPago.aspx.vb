Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Partial Class wfrmNuevoRegistroPago

    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadParametros As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmNuevoRegistroPago))
    Private MsgScript As String = String.Empty
    Private P_Item As String = String.Empty
    Private FrmOrigen As Object = Nothing
    Private lRazonSocial As List(Of clbeCliente) = Nothing
    Private arr_factura(1) As String
    Private arr_montos(1) As Double
    'AGAYOSO 18/04/2013 INI -- Se agregan variables para el ingreso por OAC
    Private ent As clbcEntidad = Nothing
    Private Ls_Entidad As List(Of clbeEntidad) = Nothing
    Private Ls_Cac As List(Of clbeEntidad) = Nothing
    Private Ls_MedioPago As List(Of clbeEntidad) = Nothing 'AGAYOSO 27/09/2013
    Dim pagoWS As clbeInOut = New clbeInOut
    Dim nepagoWS As clbcInOut = New clbcInOut
    Private Ls_CabezeraWS As List(Of clbeInOut) = Nothing
    Private Ls_Cabezera As List(Of clbeCliente) = Nothing
    Private codres As String = String.Empty
    Private desres As String = String.Empty
    'agayoso 07/10/2013
    Private flagOAC As Integer = 0

    'AGAYOSO 18/04/2013 FIN -- Se agregan variables para el ingreso por OAC
    Public ReadOnly Property par_Codigo() As String
        Get
            Return Me.lblCodigo.Text
        End Get
    End Property
    Public ReadOnly Property par_FecDesde() As String
        Get
            Return Me.lblFecDesde.Text
        End Get
    End Property
    Public ReadOnly Property par_FecHasta() As String
        Get
            Return Me.lblFecHasta.Text
        End Get
    End Property
    Public ReadOnly Property flagOAC_aspx() As String
        Get
            Return CStr(flagOAC)
        End Get
       
    End Property
#End Region

#Region "--- Metodos ---"

    Private Sub BuscarRazonSocial()

        If String.IsNullOrEmpty(Me.txtCodCliente.Text) Then
            Me.txtRazonSocial.Text = String.Empty
            Me.lblIdCliente.Text = String.Empty
            Return
        End If
        ObtieneFlagOAC()
        If flagOAC = 0 Then 'agayoso 07/10/2013 si el flag da 0 se busca la razon social de la forma antigua
            Try

                Entidad.Clientes = New clbeCliente
                Negocio.EstadoCuenta = New clbcEstadoCuenta
                lRazonSocial = New List(Of clbeCliente)

                Entidad.Clientes.flag = "C"
                Entidad.Clientes.numeroCuenta = Me.txtCodCliente.Text
                StrCadParametros = String.Concat("flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta)
                Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_RazonSocial_1", StrCadParametros)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                lRazonSocial = Negocio.EstadoCuenta.consultarPostPagoCabezera(Entidad.Clientes)
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionConsultaCliente", String.Concat("Buscar Razon Social : ", StrCadParametros))

                Me.txtRazonSocial.Text = String.Empty
                Me.lblIdCliente.Text = String.Empty

                If lRazonSocial IsNot Nothing AndAlso lRazonSocial.Count > 0 Then
                    Me.lblIdCliente.Text = lRazonSocial.First.numeroCuenta
                Else
                    SIOP.Utils.mensaje(Me, "No existe el cliente")
                    Return
                End If

                Entidad.Clientes = New clbeCliente
                Negocio.Clientes = New clbcCliente

                Entidad.Clientes.codigo = Me.lblIdCliente.Text
                StrCadParametros = String.Concat("codigo = ", Entidad.Clientes.codigo)
                Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_RazonSocial_2", StrCadParametros)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                Entidad.Clientes = Negocio.Clientes.consultarClienteCobilling(Entidad.Clientes)
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionConsultaCliente", String.Concat("Buscar Razon Social : ", StrCadParametros))

                WebBase.SaveAudit("TrxIngresoPagos", String.Format("Buscar razon social => {0}", Entidad.Clientes.numeroCuenta)) 'IDEA-141929 RU01

                If Entidad.Clientes.respuesta = 0 Then
                    Me.txtRazonSocial.Text = Entidad.Clientes.nombres
                    Me.txtFacAsociada.Focus()
                Else
                    SIOP.Utils.mensaje(Me, Entidad.Clientes.msgError)
                    Return
                End If

            Catch ex As Exception
                log.Error(SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_RazonSocial", ex.Message.ToString))
                SIOP.Utils.mensaje(Me, ex.Message.ToString)
            End Try
        ElseIf flagOAC = 1 Then 'agayoso 07/10/2013 si el flag da 1 se busca la razon social con el WS
            Try
                Me.txtRazonSocial.Text = ""
                Me.Ls_Cabezera = New List(Of clbeCliente)
                Me.Ls_CabezeraWS = New List(Of clbeInOut)
                Entidad.Clientes = New clbeCliente
                Negocio.EstadoCuenta = New clbcEstadoCuenta
                Negocio.InOut = New clbcInOut
                Entidad.Clientes.flag = "C"
                Entidad.Clientes.numeroCuenta = Me.txtCodCliente.Text

                Me.Ls_Cabezera = Negocio.EstadoCuenta.consultarPostPagoCabezera(Entidad.Clientes)

                WebBase.SaveAudit("TrxIngresoPagos", String.Format("Buscar razon social => {0}", Entidad.Clientes.numeroCuenta)) 'IDEA-141929 RU01

                If Me.Ls_Cabezera.Count > 0 Then
                    Me.Ls_CabezeraWS = Negocio.InOut.consultaEstadoCuentaWS(Ls_Cabezera.Item(0).numeroCuenta, "", "", "MOVIL", codres, desres)
                    If Me.Ls_CabezeraWS.Count > 0 Then
                        txtRazonSocial.Text = Me.Ls_CabezeraWS.First.xNombreCliente
                        lblIdCliente.Text = Me.Ls_CabezeraWS.First.xCodCuenta
                    Else
                        SIOP.Utils.mensaje(Me, "Error: " + desres)
                        Return
                    End If
                Else
                    SIOP.Utils.mensaje(Me, "Cliente no existe.")
                    Return
                End If

            Catch ex As Exception
                log.Error(SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_RazonSocial", ex.Message.ToString))
                SIOP.Utils.mensaje(Me, ex.Message.ToString)
            End Try
        Else 'agayoso 07/10/2013 si el flag no devuelve ni 0 ni 1 devuelve error
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_RazonSocial", "Flag OAC no identificado."))
            SIOP.Utils.mensaje(Me, "Flag OAC no identificado.")
        End If


    End Sub

    Private Sub Inicializar()

        Call Me.MostrarPantalla() 'agayoso 01/10/2013
        Call Me.VerificarEnvioPagina()


    End Sub

    Private Sub VerificarEnvioPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If Not (Not String.IsNullOrEmpty(__EVENTTARGET) AndAlso _
                __EVENTTARGET = "ctl00$MainContent$btnAgregar") Then
            Return
        End If

        FrmOrigen = New Object
        FrmOrigen = Page.PreviousPage

        If FrmOrigen Is Nothing Then Return

        Me.lblCodigo.Text = FrmOrigen.par_Codigo
        Me.lblFecDesde.Text = FrmOrigen.par_FecDesde
        Me.lblFecHasta.Text = FrmOrigen.par_FecHasta

    End Sub

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "ctl00$MainContent$txtCodCliente"
                Call Me.BuscarRazonSocial()
            Case "ctl00$MainContent$btnGrabar"
                Call Me.LLamarBotonGrabar()
        End Select

    End Sub

    Private Sub LLamarBotonGrabar()

        If String.Compare(Me.hddValidacion.Value, "0") <> 0 Then Return

        Call Me.Grabar()

    End Sub

    Private Sub Grabar()
        ObtieneFlagOAC()
        If flagOAC = 0 Then 'agayoso 07/10/2013 si el flag da 0 se realizan ingresos de la forma antigua
            Try
                Entidad.Clientes = New clbeCliente
                Negocio.EstadoCuenta = New clbcEstadoCuenta

                If Not IsDate(txtFecDesde.Text) Then
                    SIOP.Utils.mensaje(Me, "La fecha de pago es incorrecta")
                    Return
                End If
                If CDate(txtFecDesde.Text) > Now Then
                    SIOP.Utils.mensaje(Me, "La fecha de pago no puede ser mayor al día de hoy")
                    Return
                End If

                'If txtCtaContable.Text.Trim = "" Then
                '    SIOP.Utils.mensaje(Me, "Ingrese la cuenta contable")
                '    Return
                'End If
                'If txtFacAsociada.Text.Trim = "" Then
                '    SIOP.Utils.mensaje(Me, "Ingrese la factura claro asociada")
                '    Return
                'End If

                Entidad.Clientes.codigo = Me.lblIdCliente.Text
                Entidad.Clientes.nroFacturaClaro = txtFacAsociada.Text
                Entidad.Clientes.cuentaContable = Me.txtCtaContable.Text
                If String.IsNullOrEmpty(Me.txtTransaccion.Text) Then
                    Entidad.Clientes.idTransaccion = NroTransaccion()
                Else
                    Entidad.Clientes.idTransaccion = Me.txtTransaccion.Text
                End If
                Entidad.Clientes.nombreBanco = Me.txtBanco.Text
                Entidad.Clientes.usuario = Session("LOGIN")
                Entidad.Clientes.fechaPago = Me.txtFecDesde.Text
                Entidad.Clientes.importePago = CDec(txtMonto.Text)
                StrCadParametros = String.Concat("codigo = ", Entidad.Clientes.codigo, _
                                                 ", factura = ", Entidad.Clientes.nroFacturaClaro, _
                                                 ", cuentacontable = ", Entidad.Clientes.cuentaContable, _
                                                 ", transaccion = ", Entidad.Clientes.idTransaccion, _
                                                 ", descripcionpago = ", Entidad.Clientes.nombreBanco, _
                                                 ", usuario = ", Entidad.Clientes.usuario, _
                                                 ", fechapago = ", Entidad.Clientes.fechaPago, _
                                                 ", importe = ", CStr(Entidad.Clientes.importePago))
                Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_Grabar", StrCadParametros)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                Entidad.Clientes = Negocio.EstadoCuenta.ingresoPagosLdi(Entidad.Clientes)
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionIngresoPago", String.Concat("Se registro el nuevo pago LDI Cliente : ", StrCadParametros))
                WebBase.SaveAudit("TrxIngresoPagos", String.Format("Se registro el nuevo pago LDI Cliente : {0}", StrCadParametros)) 'IDEA-141929 RU01

                If Entidad.Clientes.respuesta <> 0 Then
                    MsgScript = Entidad.Clientes.msgError
                Else
                    Call Me.Limpiar()
                    MsgScript = "Se grabo correctamente el Pago"
                End If

                SIOP.Utils.mensaje(Me, MsgScript)

            Catch ex As Exception
                log.Error(SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_Grabar", ex.Message.ToString))
                SIOP.Utils.mensaje(Me, ex.Message.ToString)
            End Try
        ElseIf flagOAC = 1 Then 'agayoso 07/10/2013 si el flag da 1 se realizan ingresos con el WS
            Try
                Entidad.Clientes = New clbeCliente
                Negocio.EstadoCuenta = New clbcEstadoCuenta

                If Not IsDate(txtFecDesde.Text) Then
                    SIOP.Utils.mensaje(Me, "La fecha de pago es incorrecta")
                    Return
                End If
                If CDate(txtFecDesde.Text) > Now Then
                    SIOP.Utils.mensaje(Me, "La fecha de pago no puede ser mayor al día de hoy")
                    Return
                End If
                'If txtTransaccion.Text.Trim = "" Then
                '    SIOP.Utils.mensaje(Me, "La factura LDI es obligatoria")
                '    Return
                'End If

                Entidad.Clientes.codigo = Me.lblIdCliente.Text
                Entidad.Clientes.nroFacturaClaro = txtFacAsociada.Text
                If String.IsNullOrEmpty(Me.txtTransaccion.Text) Then
                    Entidad.Clientes.idTransaccion = NroTransaccion()
                Else
                    Entidad.Clientes.idTransaccion = Me.txtTransaccion.Text
                End If
                Entidad.Clientes.nombreBanco = Me.txtBanco.Text
                Entidad.Clientes.usuario = Session("LOGIN")
                Entidad.Clientes.fechaPago = Me.txtFecDesde.Text
                Entidad.Clientes.importePago = CDec(txtMonto.Text)
                StrCadParametros = String.Concat("codigo = ", Entidad.Clientes.codigo, _
                                                 ", factura = ", Entidad.Clientes.nroFacturaClaro, _
                                                 ", cuentacontable = ", Entidad.Clientes.cuentaContable, _
                                                 ", transaccion = ", Entidad.Clientes.idTransaccion, _
                                                 ", descripcionpago = ", Entidad.Clientes.nombreBanco, _
                                                 ", usuario = ", Entidad.Clientes.usuario, _
                                                 ", fechapago = ", Entidad.Clientes.fechaPago, _
                                                 ", importe = ", CStr(Entidad.Clientes.importePago))
                Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_Grabar", StrCadParametros)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                pagoWS.pCodAplicacion = System.Configuration.ConfigurationManager.AppSettings("CodAplicacionCOBIL")
                pagoWS.pExtorno = System.Configuration.ConfigurationManager.AppSettings("ExtornoLDI")
                If ddlFuente.SelectedIndex = 1 Then
                    pagoWS.pCodBanco = ddlEntidad.SelectedValue
                    pagoWS.pCodReenvia = ddlEntidad.SelectedValue
                ElseIf ddlFuente.SelectedIndex = 2 Then
                    pagoWS.pCodBanco = ddlCac.SelectedValue
                    pagoWS.pCodReenvia = System.Configuration.ConfigurationManager.AppSettings("CodReenviaLDI")
                Else
                    pagoWS.pCodBanco = ""
                    pagoWS.pCodReenvia = ""
                End If
                pagoWS.pCodMoneda = System.Configuration.ConfigurationManager.AppSettings("CodMonedaLDI")
                pagoWS.pTipoIdentific = System.Configuration.ConfigurationManager.AppSettings("TipoIdentificLDI")
                pagoWS.pDatoIdentific = lblIdCliente.Text
                'pagoWS.pFechaHora = Convert.ToDateTime(txtFecDesde.Text)
                Dim fec As String
                fec = txtFecDesde.Text.Substring(6, 4) + "-" + txtFecDesde.Text.Substring(3, 2) + "-" + txtFecDesde.Text.Substring(0, 2)
                pagoWS.pFechaHora = fec + "T00:00:00.001-05:00"
                pagoWS.pNroOperacion = nepagoWS.consultarSequencial(3)
                pagoWS.pDatoDocumento = txtBanco.Text
                pagoWS.pMedioPago = ddlMedioPago.SelectedValue.ToString
                pagoWS.pPagoTotal = CDec(txtMonto.Text)
                pagoWS.pTipoServicio = System.Configuration.ConfigurationManager.AppSettings("TipoServicioLDI")
                pagoWS.pNroDocs = System.Configuration.ConfigurationManager.AppSettings("NroDocsLDI")
                pagoWS.pMontoPagado = CDec(txtMonto.Text)
                pagoWS.pNumeroDoc = txtTransaccion.Text
                pagoWS.pMontoPagado = CDec(txtMonto.Text)
                pagoWS.CodCli = lblIdCliente.Text
                pagoWS.NroDocumento = txtTransaccion.Text
                pagoWS.CodBan = ddlEntidad.SelectedValue
                pagoWS.pNroReferencia = txtFacAsociada.Text
                pagoWS.Observaciones = txtBanco.Text
                pagoWS.FecPago = txtFecDesde.Text
                pagoWS.Monto = txtMonto.Text
                pagoWS.Usuanu = Session("LOGIN")
                pagoWS.fecConc = Now()
                pagoWS.CtaBan = txtCodCliente.Text
                pagoWS.pFechaHoraOrig = txtFecDesde.Text
                pagoWS.CodTipoFuente = System.Configuration.ConfigurationManager.AppSettings("CodTipoFuenteI")
                pagoWS = nepagoWS.ingresoPagoWS(pagoWS)

                SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionIngresoPago", String.Concat("Se registro el nuevo pago LDI Cliente : ", StrCadParametros))
                WebBase.SaveAudit("TrxIngresoPagos", String.Format("Se registro el nuevo pago LDI Cliente : {0}", StrCadParametros)) 'IDEA-141929 RU01

                If pagoWS.resultado <> 0 Then
                    MsgScript = pagoWS.MsgError
                    SIOP.Utils.mensaje(Me, MsgScript)
                Else
                    pagoWS = nepagoWS.PagoLDI(pagoWS)
                    MsgScript = "Se grabo correctamente el Pago."
                    SIOP.Utils.mensaje(Me, MsgScript)
                    Call Me.Deshabilitar()
                End If


            Catch ex As Exception
                log.Error(SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_Grabar", ex.Message.ToString))
                SIOP.Utils.mensaje(Me, ex.Message.ToString)
            End Try

        Else 'agayoso 07/10/2013 si el flag no da ni 0 ni 1 devuelve error
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("NuevoRegistroPago_Grabar", "Flag OAC no identificado."))
            SIOP.Utils.mensaje(Me, "Flag OAC no identificado.")

        End If


    End Sub

    Private Sub Limpiar()
        Habilitar()
        ObtieneFlagOAC()
        txtCodCliente.Text = String.Empty
        txtRazonSocial.Text = String.Empty
        txtFacAsociada.Text = String.Empty
        txtCtaContable.Text = String.Empty
        txtTransaccion.Text = String.Empty
        txtBanco.Text = String.Empty
        txtFecDesde.Text = String.Empty
        txtMonto.Text = String.Empty
        'AGAYOSO 08/07/2013 INI -- Se Agregan campos nuevos
        If flagOAC = 1 Then
            If ddlEntidad.Items.Count > 0 Then
                ddlEntidad.SelectedIndex = 0
            End If
            If ddlFuente.Items.Count > 0 Then
                ddlFuente.SelectedIndex = 0
            End If
            If ddlCac.Items.Count > 0 Then
                ddlCac.SelectedIndex = 0
            End If
            If ddlMedioPago.Items.Count > 0 Then
                ddlMedioPago.SelectedIndex = 0
            End If

        End If

        MuestraFuente(0)
    End Sub

    'AGAYOSO 06/07/2013 INI -- Nuevos Metodos para OAC 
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
    Private Sub ListarEntidad()
        Try
            ent = New clbcEntidad
            Ls_Entidad = New List(Of clbeEntidad)
            Ls_Entidad = ent.consultarEntidadesActivasLDI
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", "Consultar Entidades")
            ddlEntidad.DataSource = Ls_Entidad
            ddlEntidad.DataTextField = "descripcion"
            ddlEntidad.DataValueField = "codigoOAC"
            ddlEntidad.DataBind()
            ddlEntidad.Items.Insert(0, New ListItem("...Seleccione una entidad de recaudo", 0))
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarEntidad", ex.Message.ToString))
        End Try

    End Sub
    Private Sub ListarCac()
        Try
            ent = New clbcEntidad
            Ls_Cac = New List(Of clbeEntidad)
            Ls_Cac = ent.consultarCacsActivasLDI
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", "Consultar Cacs")
            ddlCac.DataSource = Ls_Cac
            ddlCac.DataTextField = "descripcion"
            ddlCac.DataValueField = "codigoOAC"
            ddlCac.DataBind()
            ddlCac.Items.Insert(0, New ListItem("...Seleccione un Cac", 0))

        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarCac", ex.Message.ToString))
        End Try
    End Sub
    Private Sub ListarMedioPago() ' AGAYOSO 27/09/2013
        Try
            ent = New clbcEntidad
            Ls_MedioPago = New List(Of clbeEntidad)
            Ls_MedioPago = ent.consultarMedioPagoLDI
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", "Consultar Medio de pago")
            ddlMedioPago.DataSource = Ls_MedioPago
            ddlMedioPago.DataTextField = "descripcion"
            ddlMedioPago.DataValueField = "codigoOAC"
            ddlMedioPago.DataBind()
            ddlMedioPago.Items.Insert(0, New ListItem("...Seleccione un Medio de pago", 0))

        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ListarMedioPago", ex.Message.ToString))
        End Try
    End Sub
    Public Sub MuestraFuente(ByVal Fuente As Integer)
        If Fuente = 1 Then
            trEntidad.Visible = True
            trCac.Visible = False
            Call Me.ListarEntidad()
        ElseIf Fuente = 2 Then
            trEntidad.Visible = False
            trCac.Visible = True
            Call Me.ListarCac()
        Else
            trEntidad.Visible = False
            trCac.Visible = False
        End If
    End Sub

    '07/10/2013 agayoso 
    Public Sub ObtieneFlagOAC()
        Dim a As clbcInOut = New clbcInOut
        Dim b As clbeInOut = New clbeInOut
        Try
            b = a.obtenerFlagOAC()
            If b.resultado = 0 Then
                flagOAC = b.Estado
            Else
                flagOAC = b.resultado
            End If
        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ObtieneFlagOAC", ex.Message.ToString))
        End Try
    End Sub

    Public Sub MostrarPantalla()
        Call Me.ObtieneFlagOAC()
        If flagOAC = 0 Then
            lblFacturaLDI.Text = "Nro Referencia :"
            lblEjmFacturaLDI.Text = ""
            lblEjmFacAsociada.Text = ""
            trCtaCont.Visible = True
            trTipoFuente.Visible = False
            trMedioPago.Visible = False

        ElseIf flagOAC = 1 Then
            lblFacturaLDI.Text = "Factura LDI :"
            lblEjmFacturaLDI.Text = "Ejem : 8500035966"
            lblEjmFacAsociada.Text = "Ejem : T001-0115844771"
            trCtaCont.Visible = False
            trTipoFuente.Visible = True
            trMedioPago.Visible = True
            Call Me.ListarEntidad() 'AGAYOSO 08/07/2013
            Call Me.ListarMedioPago() 'AGAYOSO 27/09/2013
        End If
    End Sub
    'AGAYOSO 06/07/2013 FIN -- Nuevos Metodos para OAC 

    'agayoso 23/10/2013
    Private Sub Deshabilitar()
        txtCodCliente.ReadOnly = True
        txtRazonSocial.ReadOnly = True
        txtFacAsociada.ReadOnly = True
        txtCtaContable.ReadOnly = True
        txtTransaccion.ReadOnly = True
        txtBanco.ReadOnly = True
        txtFecDesde.ReadOnly = True
        txtMonto.ReadOnly = True
        btnGrabar.Enabled = False
        
    End Sub

    Private Sub Habilitar()
        txtCodCliente.ReadOnly = False
        txtRazonSocial.ReadOnly = False
        txtFacAsociada.ReadOnly = False
        txtCtaContable.ReadOnly = False
        txtTransaccion.ReadOnly = False
        txtBanco.ReadOnly = False
        txtFecDesde.ReadOnly = False
        txtMonto.ReadOnly = False
        btnGrabar.Enabled = True
    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function NroTransaccion() As String

        Dim lResult As String = String.Empty

        Dim _dia As String = String.Empty
        Dim _mes As String = String.Empty
        Dim _anho As String = String.Empty
        Dim _hora As String = String.Empty
        Dim _minuto As String = String.Empty
        Dim _secundo As String = String.Empty

        _dia = Now.Day.ToString()
        _mes = Now.Month.ToString()
        _anho = Now.Year.ToString()
        _hora = Now.Hour.ToString()
        _minuto = Now.Minute.ToString()
        _secundo = Now.Second.ToString()

        _dia = IIf(_dia.Length = 1, String.Concat("0", _dia), _dia)
        _mes = IIf(_mes.Length = 1, String.Concat("0", _mes), _mes)
        _hora = IIf(_hora.Length = 1, String.Concat("0", _hora), _hora)
        _minuto = IIf(_minuto.Length = 1, String.Concat("0", _minuto), _minuto)
        _secundo = IIf(_secundo.Length = 1, String.Concat("0", _secundo), _secundo)

        lResult = String.Concat(_dia, _mes, _anho, _hora, _minuto, _secundo)

        Return lResult

    End Function

#End Region

#Region "--- Eventos ---"

    Protected Sub Evento_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then Return

        SIOP.Utils.LimpiarSessionesLocales()

    End Sub

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If IsPostBack Then
            Call Me.RecargaPagina()
        Else
            Call Me.Inicializar()
            Call Me.ListarFuente() 'AGAYOSO 15/08/2013 listado de los tipos de fuentes.
        End If

    End Sub

    'AGAYOSO 15/07/2013 INI -- Nuevo metodo que muestra u oculta los combos
    Public Sub ddlFuente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlFuente.SelectedIndexChanged
        If ddlFuente.SelectedIndex = 1 Then
            MuestraFuente(1)
        ElseIf ddlFuente.SelectedIndex = 2 Then
            MuestraFuente(2)
        Else
            MuestraFuente(0)
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As System.EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub
    'AGAYOSO 15/07/2013 FIN -- Nuevo metodo que muestra u oculta los combos
#End Region


End Class
