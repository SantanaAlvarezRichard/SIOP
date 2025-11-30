Imports System
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Configuration
Imports System.Diagnostics.Contracts

Partial Class wfrmBloqueoFinanciamiento
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadParametros As String = String.Empty
    Private StrCadParametros_audt As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmBloqueoFinanciamiento))
    Private Ls_Clientes As List(Of clbeCliente) = Nothing
    Private Ls_Financiamiento As List(Of clbeFinanciamiento) = Nothing
    Private Ls_AjusteMasivo As List(Of clbeAjusteMasivo) = Nothing
    Private Ls_MontoAjuste As List(Of clbeMontoAjuste) = Nothing


    'Estado de financiamiento
    Dim codEstadoACTIVO As String = ConfigurationSettings.AppSettings("constcodEstadoACTIVO")
    Dim codEstadoDESACTIVO As String = ConfigurationSettings.AppSettings("constcodEstadoDESACTIVO")
    Dim codEstadoNOVIGENTE As String = "NO VIGENTE" 'ConfigurationSettings.AppSettings("constcodEstadoDESACTIVO")

    'Constantes de estado  de etapas
    Dim codEstadoOK As String = ConfigurationSettings.AppSettings("constcodEstadoOK")
    Dim codEstadoERROR As String = ConfigurationSettings.AppSettings("constcodEstadoERROR")
    Dim codEstadoEJECUTADO As String = ConfigurationSettings.AppSettings("constcodEstadoEJECUTADO")
    Dim codEstadoPENDIENTE As String = ConfigurationSettings.AppSettings("constcodEstadoPENDIENTE")

    'Constantes de etapas
    Dim codEtapaSINBLOQUEO As String = ConfigurationSettings.AppSettings("constcodEtapaSINBLOQUEO")
    Dim codEtapaBLOQUEO As String = ConfigurationSettings.AppSettings("constcodEtapaBLOQUEO")
    Dim codEtapaREGISTRO As String = ConfigurationSettings.AppSettings("constcodEtapaREGISTRO")
    Dim codEtapaENVIOCUOTA As String = ConfigurationSettings.AppSettings("constcodEtapaENVIOCUOTA")
    Dim codEtapaCIERRE As String = ConfigurationSettings.AppSettings("constcodEtapaCIERRE")


    'Variables de auditoria
    Dim AuditFinanGenNuevo As String = ConfigurationSettings.AppSettings("AuditFinanGenNuevo")
    Dim AuditFinanEnvioCuota As String = ConfigurationSettings.AppSettings("AuditFinanEnvioCuota")
    Dim AuditFinanDesbloqueo As String = ConfigurationSettings.AppSettings("AuditFinanDesbloqueo")


    'Dim EstadoCuentaTemporal As String
    Private MsgScript As String = String.Empty


    Private Property PropListaCliente() As Object
        Get
            Return Session("_$wfrmBloqueoFinanciamiento")
        End Get
        Set(ByVal value As Object)
            Session("_$wfrmBloqueoFinanciamiento") = value
        End Set
    End Property


    Private Property PropListaMontoAjuste() As Object
        Get
            Return Session("_$wListaMontoAjuste")
        End Get
        Set(ByVal value As Object)
            Session("_$wListaMontoAjuste") = value
        End Set
    End Property


    Private Property PropListaFinanciamiento() As Object
        Get
            Return Session("_$wListaFinanciamiento")
        End Get
        Set(ByVal value As Object)
            Session("_$wListaFinanciamiento") = value
        End Set
    End Property

    Enum EnumBotonera
        Inicio = 0
        NuevoFinan = 1
    End Enum
#End Region

#Region "--- Metodos ---"

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "wfrmBusquedaCliente"
                Session("_$FlagModificacion") = Nothing
                Call Me.Buscar_Cliente()
                Session("NumeroCuenta") = Nothing

            Case "wfrmMontoAjuste"
                Call Me.MontoAjuste()
            Case "wIniciarNuevoFinanciamiento"
                IniciarNuevoFinanciamiento()
            Case "wMuestraUltimoFinanciamiento"
                Me.hddValidacion.Value = 3 'actualiza
                ConsultarFinanciamientoInactivo(Me.txtCustomerID.Text, Me.txtCtaCliente.Text)
                CargaDetalleFinanciamiento(1)
                HabilitarControlesFinanciamiento(False)
                EstadosBotones(0)
                ImgTotCuotas.Visible = False
            Case "wHabilitaActualizaFinanciamiento"

                If Consulta_Existe_Monto() = True And txtEstadoEtapa.Text = codEstadoERROR Then
                    HabilitarControlesFinanciamiento(False)
                    EstadosBotones(2)
                Else
                    HabilitarControlesFinanciamiento(True)
                    EstadosBotones(3)
                End If

                ImgTotCuotas.Visible = True

            Case "wActualizarFinanciamiento"
                If Me.hddNumLinea.Value <> 0 And Me.hddEstCuenta.Value = codEstadoACTIVO Then
                    Actualiza_Financiamiento(codEstadoOK, codEtapaSINBLOQUEO) 'ESTADO, ETAPA
                Else

                    Me.Ls_Clientes = New List(Of clbeCliente)
                    Me.Ls_Clientes = Me.PropListaCliente
                    Negocio.Financiamiento = New clbcFinanciamiento
                    Dim clbeFinanciamiento As New clbeFinanciamiento
                    Me.Ls_Financiamiento = New List(Of clbeFinanciamiento)

                    clbeFinanciamiento.CLI_ID = Ls_Clientes.First.codigo
                    clbeFinanciamiento.CLI_CUE = Ls_Clientes.First.numeroCuenta

                    Me.Ls_Financiamiento = Negocio.Financiamiento.consultarDatosFinanciamientoActivo(clbeFinanciamiento)



                    If (txtEstadoCuenta.Text.ToUpper = ("Desactivo").ToUpper Or _
                        txtEstadoCuenta.Text.ToUpper = ("Activa sin líneas").ToUpper) And _
                        Me.Ls_Financiamiento(0).EST_ENV_CUO <> "1" Then
                        Actualiza_Financiamiento(Trim(txtEstadoEtapa.Text), Trim(codEtapaREGISTRO))
                    ElseIf (txtEstadoCuenta.Text.ToUpper = ("Desactivo").ToUpper Or _
                        txtEstadoCuenta.Text.ToUpper = ("Activa sin líneas").ToUpper) And _
                        Me.Ls_Financiamiento(0).EST_ENV_CUO = "1" Then
                        Actualiza_Financiamiento(Trim(codEstadoPENDIENTE), Trim(codEtapaCIERRE))
                    ElseIf (txtEstadoCuenta.Text.ToUpper = ("Activo").ToUpper) And _
                        Me.Ls_Financiamiento(0).EST_ENV_CUO <> "1" Then
                        Actualiza_Financiamiento(Trim(codEstadoOK), Trim(codEtapaSINBLOQUEO))
                    Else
                    Actualiza_Financiamiento(Trim(txtEstadoEtapa.Text), Trim(txtEtapa.Text))
                End If

                    'Negocio.Financiamiento = Nothing
                    'clbeFinanciamiento = Nothing
                    'Ls_Financiamiento = Nothing

                End If
                MsgScript = "Se actualizó el financiamiento"
                ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)

            Case "wActualizarFinanciamientoBloqueo"
                If ValidarDatosReBloqueo() = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                    Actualiza_Financiamiento(codEstadoOK, codEtapaBLOQUEO)
                Else
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaBloqueo", "MensajeValidaDatosBloqueo();", True)
                End If

            Case "wActualizarFinanciamientoAjuste"

                'If Me.hddNumLinea.Value > 0 And Me.txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then
                If Me.hddNumLinea.Value > 0 And Me.hddEstCuenta.Value.ToUpper = codEstadoACTIVO Then

                    If Session("ESTADOMEMORIA") = "A" Then
                        If ProcesoEnvioAjuste() = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                            Actualiza_Financiamiento(codEstadoOK, codEtapaBLOQUEO)
                            ModificaMontoAjuste()
                        Else
                            Actualiza_Financiamiento(Trim(txtEstadoEtapa.Text), Trim(txtEtapa.Text))
                            ModificaMontoAjuste()
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)

                        End If
                        Session("ESTADOMEMORIA") = "I"
                    Else

                        If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then
                            Actualiza_Financiamiento(codEstadoOK, codEtapaBLOQUEO)
                            Actualiza_Estados(codEstadoOK, codEtapaBLOQUEO, True, True)
                        Else
                            Actualiza_Financiamiento(codEstadoERROR, codEtapaBLOQUEO)
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                        End If

                    End If
                Else
                    If Session("ESTADOMEMORIA") = "A" Then
                        If ProcesoEnvioAjuste() = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                            Actualiza_Financiamiento(codEstadoOK, codEtapaREGISTRO)
                            ModificaMontoAjuste()
                        Else
                            Actualiza_Financiamiento(Trim(txtEstadoEtapa.Text), Trim(txtEtapa.Text))
                            ModificaMontoAjuste()
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)

                        End If
                        Session("ESTADOMEMORIA") = "I"
                    Else

                        If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then
                            Actualiza_Financiamiento(codEstadoOK, codEtapaREGISTRO)
                            Actualiza_Estados(codEstadoOK, codEtapaREGISTRO, False, True)
                        Else
                            'Actualiza_Financiamiento(Trim(txtEstadoEtapa.Text), Trim(txtEtapa.Text))
                            Actualiza_Financiamiento(codEstadoERROR, codEtapaREGISTRO)
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                        End If

                    End If
                End If


                'Proceso de grabacion para cuentas activas sin lineas
            Case "wRegistraFinanciamientoLineas"
                'If (hddTipProceso.Value = "" Or hddTipProceso.Value = 0) Then

                If Session("_$FlagModificacion") = Nothing Then
                    If IsNumeric(Session("_$FlagModificacion")) = False Then
                        If Session("_$FlagModificacion") = 0 Then
                            Grabar_Financiamiento_Nuevo(codEstadoOK, codEtapaREGISTRO, False, False)
                        End If
                    End If
                Else
                    If txtEtapa.Text = codEtapaCIERRE And txtEstadoEtapa.Text = codEstadoPENDIENTE And Me.hddNumLinea.Value = 0 Then
                        Actualiza_Financiamiento_Cierre(codEstadoOK, txtEtapa.Text) 'ESTADO , ETAPA
                    Else
                        Actualiza_Financiamiento(txtEstadoEtapa.Text, txtEtapa.Text) 'ESTADO , ETAPA
                    End If
                End If

                '  If (txtEstadoFinan.Text = "NUEVO") Or txtEstadoEtapa.Text = codEstadoERROR Then
                If Session("ESTADOMEMORIA") = "A" Then

                    If ProcesoEnvioAjuste() = True Then
                        '4to paso actualizar los estados
                        Actualiza_Estados(codEstadoOK, codEtapaREGISTRO, False, True)
                        Session("ESTADOMEMORIA") = "I"
                    Else

                        Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, False, False)
                        ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                    End If
                    '5 Graba  los montos de ajuste
                    GrabarMontoAjuste("N")
                Else
                    '************* Seccion de modifiacion*************************************
                    If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                        'Actualiza_Estados(codEstadoOK, codEtapaREGISTRO, False, False)
                        Actualiza_Estados(codEstadoOK, codEtapaREGISTRO, False, True)
                    Else
                        Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, False, False)
                        ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                    End If
                    '************* Seccion de modifiacion*************************************
                End If

                hddValidacion.Value = -1
                txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
                '   End If

            Case "wMuestraFinanciamientolectura"
                HabilitarControlesFinanciamiento(False)
                EstadosBotones(0)
                'ConsultarFinanciamiento(Me.txtCustomerID.Text, Me.txtCtaCliente.Text)
                'CargaDetalleFinanciamiento()

            Case "wFocoCero"
                txtTotalCuotas.Focus()

            Case "wFocoMonto"
                txtMontoFinanciado.Focus()

                If CDec(txtMontoFinanciado.Text) = 0 Then
                    txtValorCuota.Text = "0.00"
                Else
                    txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
                End If

            Case "wFocoCuotas"
                txtTotalCuotas.Focus()

            Case "wFocoDesbloqueo"
                txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
                txtNroCuotaDesbloqueo.Focus()

            Case "wFocoNrocuotas"
                'txtNroCuotaDesbloqueo.Focus()
            Case "wFocoCostoFinan"
                txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
                txtCostoFinanciamiento.Focus()

            Case "wFocoCaso"
                txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
                txtNroCasoClarify.Focus()

            Case "wRegistraFinanciamientoCierre"
                'Actualiza_Financiamiento(codEstadoOK, Trim(Me.txtEtapa.Text))
                Actualiza_Financiamiento_Cierre(codEstadoOK, Trim(Me.txtEtapa.Text))
                'Actualiza_Financiamiento_Cierre(codEstadoPENDIENTE, Trim(Me.txtEtapa.Text))

        End Select

    End Sub
    'Nuevo financiamiento
    Private Sub IniciarNuevoFinanciamiento()
        EstadosBotones(EnumBotonera.NuevoFinan)
        HabilitarControlesFinanciamiento(True)
        LimpiarControlesFinanciamiento()
        txtFechaRegistro.Text = Date.Now.Date
        txtEtapa.Text = codEtapaREGISTRO
        txtEstadoEtapa.Text = codEstadoPENDIENTE
        txtEstadoFinan.Text = "NUEVO"
        ImgTotCuotas.Visible = False
        Session("CuentaCliente") = Nothing

    End Sub

    Private Sub HabilitarControlesCliente(ByVal Rpt As Boolean)

        txtRuc.ReadOnly = Not Rpt
        txtRazonSocial.ReadOnly = Not Rpt
        txtTipoCliente.ReadOnly = Not Rpt
        txtSegmento.ReadOnly = Not Rpt
        txtLimiteCredito.ReadOnly = Not Rpt
        txtCiclo.ReadOnly = Not Rpt
        txtDireccion.ReadOnly = Not Rpt
        txtDistrito.ReadOnly = Not Rpt
        txtDepartamento.ReadOnly = Not Rpt
        txtEstadoCuenta.ReadOnly = Not Rpt
        txtCustomerID.ReadOnly = Not Rpt

    End Sub

    Private Sub HabilitarControlesFinanciamiento(ByVal Rpt As Boolean)

        txtMontoFinanciado.ReadOnly = Not Rpt
        txtTotalCuotas.ReadOnly = Not Rpt
        txtNroCuotaDesbloqueo.ReadOnly = Not Rpt
        'txtFechaOCC.ReadOnly = Not Rpt
        'pcalFechaOCC.Enabled = Rpt
        txtCostoFinanciamiento.ReadOnly = Not Rpt
        txtNroDocReferencia.ReadOnly = Not Rpt
        txtNroCasoClarify.ReadOnly = Not Rpt
        TxtObs.ReadOnly = Not Rpt
    End Sub

    Private Sub Inicializar()
        HabilitarControlesCliente(False)
        HabilitarControlesFinanciamiento(False)
        LimpiarControlesCliente()
        LimpiarControlesFinanciamiento()
        EstadosBotones(EnumBotonera.Inicio)
        txtCtaCliente.Attributes.Add("onkeydown", "PressEnter()")
        hddValidacion.Value = 1 'Modo consulta=1, Modo nuevo=2, Modo actulizacion=3
        hddTipProceso.Value = ""
        ImgTotCuotas.Visible = False
        hddTipProceso.Value = ""
        hddAjuste.Value = Nothing
        hddBloqueo.Value = Nothing

        txtCostoFinanciamiento.Text = ""
        Me.txtCtaCliente.Text = ""
        Me.txtCtaCliente.Focus()
        Me.txtCtaCliente.BackColor = Drawing.Color.Yellow
        ImgMonto.Visible = False

        Session("NumeroCuenta") = Nothing
        Session("EstadoEnvio") = Nothing
        Session("CuentaCliente") = Nothing

        Session("_$FlagModificacion") = Nothing
        Session("IdFinanciamiento") = Nothing
        Session("MontoAjuste") = Nothing
        Session("MatrizCuotas") = Nothing
        Session("EnvioUnoOk") = Nothing
        Session("FinanciamientoActivo") = Nothing
        Session("ESTADOMEMORIA") = "I"

    End Sub


    Private Sub Inicializar_Busqueda()
        'HabilitarControlesCliente(False)
        'HabilitarControlesFinanciamiento(False)
        LimpiarControlesCliente()
        LimpiarControlesFinanciamiento()
        'EstadosBotones(EnumBotonera.Inicio)
        'txtCtaCliente.Attributes.Add("onkeydown", "PressEnter()")
        hddValidacion.Value = 1 'Modo consulta=1, Modo nuevo=2, Modo actulizacion=3
        hddTipProceso.Value = ""
        ImgTotCuotas.Visible = False
        hddTipProceso.Value = ""
        hddAjuste.Value = Nothing
        hddBloqueo.Value = Nothing

        txtCostoFinanciamiento.Text = ""
        'Me.txtCtaCliente.Text = ""
        'Me.txtCtaCliente.Focus()
        'Me.txtCtaCliente.BackColor = Drawing.Color.Yellow
        'ImgMonto.Visible = False

        'Session("NumeroCuenta") = Nothing
        Session("EstadoEnvio") = Nothing
        Session("CuentaCliente") = Nothing

        Session("_$FlagModificacion") = Nothing
        Session("IdFinanciamiento") = Nothing
        Session("MontoAjuste") = Nothing
        Session("MatrizCuotas") = Nothing
        Session("EnvioUnoOk") = Nothing
        Session("FinanciamientoActivo") = Nothing
        Session("ESTADOMEMORIA") = "I"

    End Sub

    Private Sub LimpiarControlesCliente()

        txtRuc.Text = String.Empty
        'txtCtaCliente.Text = String.Empty
        txtRazonSocial.Text = String.Empty
        txtTipoCliente.Text = String.Empty
        txtSegmento.Text = String.Empty
        txtLimiteCredito.Text = String.Empty
        txtCiclo.Text = String.Empty
        txtDireccion.Text = String.Empty
        txtDistrito.Text = String.Empty
        txtDepartamento.Text = String.Empty
        txtEstadoCuenta.Text = String.Empty
        Me.hddEstCuenta.Value = String.Empty
        txtCustomerID.Text = String.Empty
        Me.txtCtaCliente.Focus()

    End Sub

    Private Sub LimpiarControlesFinanciamiento()

        txtMontoFinanciado.Text = "0.00"
        txtTotalCuotas.Text = 0
        txtValorCuota.Text = "0.00"
        txtNroCuotaDesbloqueo.Text = 0
        txtNroCuotaPagada.Text = 0
        txtFechaRegistro.Text = String.Empty
        txtFechaOCC.Text = String.Empty
        txtNroDocReferencia.Text = String.Empty
        txtNroCasoClarify.Text = String.Empty
        txtEtapa.Text = String.Empty
        txtEstadoEtapa.Text = String.Empty
        txtEstadoFinan.Text = String.Empty
        TxtObs.Text = String.Empty
        TextFechaAjuste.Text = String.Empty
        TextFechaBloque.Text = String.Empty
    End Sub

    Private Sub EstadosBotones(ByVal Rpt As Integer)

        If Rpt = EnumBotonera.Inicio Then
            btnEnvio.Enabled = False
            btnDesbloquear.Enabled = False
            btnGrabar.Enabled = False
            btnCancelar.Enabled = True
            'btnSalir.Enabled = True
        ElseIf Rpt = 1 Then
            btnEnvio.Enabled = False
            btnDesbloquear.Enabled = False
            btnGrabar.Enabled = True
            btnCancelar.Enabled = True
            'btnSalir.Enabled = True

        ElseIf Rpt = 2 Then
            btnEnvio.Enabled = False
            btnDesbloquear.Enabled = False
            btnGrabar.Enabled = True
            btnCancelar.Enabled = True

        ElseIf Rpt = 3 Then

            If (Me.txtEtapa.Text.ToUpper = codEtapaBLOQUEO And Me.txtEstadoEtapa.Text.ToUpper = codEstadoOK) Or (Me.txtEtapa.Text.ToUpper = codEtapaSINBLOQUEO And Me.txtEstadoEtapa.Text = codEstadoERROR) Then
                btnDesbloquear.Enabled = True
            Else
                btnDesbloquear.Enabled = False
            End If

            If Trim(Session("EnvioUnoOk")) = "-1" Then
                btnEnvio.Enabled = True
                Session("EnvioUnoOk") = Nothing
            Else
                If Trim(Session("EstadoEnvio")) <> "4" And Trim(Session("EstadoEnvio")) <> Nothing Then
                    btnEnvio.Enabled = False
                Else
                    If Trim(Session("EstadoEnvio")) = "1" Then
                        btnEnvio.Enabled = False
                    Else
                        'If hddAjuste.Value = 1 Then
                        If hddOcc.Value = "" Then
                            btnEnvio.Enabled = True
                        Else
                            btnEnvio.Enabled = False
                        End If

                    End If

                End If

                If txtEstadoFinan.Text = codEstadoNOVIGENTE Then
                    btnGrabar.Enabled = False
                Else
                    btnGrabar.Enabled = True
                End If

            End If

            End If

        'btnGrabar.Enabled = True
        'btnCancelar.Enabled = True

    End Sub

    Private Shared Function GenerateKey(ByVal clientId As String) As String
        Return clientId & "_JS" & DateTime.Now.Ticks.ToString()
    End Function

    Private Sub Buscar_Cliente()

        Me.Ls_Clientes = New List(Of clbeCliente)
        Me.Ls_Clientes = Me.PropListaCliente

        Me.Ls_Financiamiento = New List(Of clbeFinanciamiento)
        Me.Ls_Financiamiento = Me.PropListaFinanciamiento

        Dim sCuentaCliente As String
        Dim sCodigoCliente As Integer

        Inicializar_Busqueda()

        Try
            If ConsultarDatosCliente() Then

                sCuentaCliente = Ls_Clientes.First.numeroCuenta
                sCodigoCliente = Ls_Clientes.First.codigo

                If ConsultarFinanciamiento(sCodigoCliente, sCuentaCliente) = False Then
                    Session("FinanciamientoActivo") = 0 'Sin financiamiento activo
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "mensaje", " MSGcuentaSinFinanciamiento();", True)
                    With Ls_Clientes.First
                        Me.txtCtaCliente.Text = .numeroCuenta 'numero de cuenta dle cliente
                        Me.txtCustomerID.Text = .codigo 'codigo de cuenta del cliente
                        Me.txtRuc.Text = .dniTitular 'Dni
                        Me.txtTipoCliente.Text = .tipoCliente 'Tipo de cliente
                        Me.txtLimiteCredito.Text = .limiteCredito 'limite de credito del cliente
                        Me.txtSegmento.Text = .segmento 'Segmento
                        Me.txtCiclo.Text = .cicloFacturacion 'Ciclo de Facturación
                        Me.txtRazonSocial.Text = .razonSocial
                        Me.txtDireccion.Text = .direccion
                        Me.txtDistrito.Text = .distrito
                        Me.txtDepartamento.Text = .departamento

                        Me.txtEstadoCuenta.Text = .status
                        Me.hddEstCuenta.Value = .status

                        Me.hddNumLinea.Value = Consulta_Existe_Lineas()
                        'If (Me.hddNumLinea.Value = 0 And Me.txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO) Or Me.hddNumLinea.Value = -2 Then 'And Me.hddNumLinea.Value = 0 Then 'Numero de  lineas desactivas
                        If Me.hddNumLinea.Value = 0 And Me.txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then 'And Me.hddNumLinea.Value = 0 Then 'Numero de  lineas desactivas
                            Me.txtEstadoCuenta.Text = "Activa sin líneas" '
                            Me.hddEstCuenta.Value = codEstadoDESACTIVO
                        End If


                    End With

                    If Ls_Financiamiento.Count <> 0 Then
                        With Ls_Financiamiento.First
                            hddTipProceso.Value = .FIN_ID 'Codigo de financiamiento
                            Session("_$FlagModificacion") = .FIN_ID
                            Me.txtMontoFinanciado.Text = .MON_FIN_ACT 'Monto  financiado actualizado
                            Me.txtTotalCuotas.Text = .CUO_PRO_ACT 'Total de cuotas actual
                            Me.txtValorCuota.Text = .VAL_CUO_ACT 'Valor cuota actual
                            Me.txtNroCuotaDesbloqueo.Text = .CUO_DES_ACT 'Numero de cuotas desbloqueadas
                            hddCuota.Value = .CUO_DES_ACT

                            Me.txtNroCuotaPagada.Text = .CUO_CAN_ACT 'Numero de cuotas canceladas
                            Me.txtFechaRegistro.Text = .FEC_REG 'Denfinir


                            Me.hddBloqueo.Value = .Val_Blo 'fecha de bloqueo
                            Me.hddAjuste.Value = .Val_Aju 'fecha de envio de ajuste

                            Session("EstadoEnvio") = .EST_ENV_CUO

                            Me.TextFechaBloque.Text = Mid(.FEC_BLO, 1, 10) 'fecha de bloqueo
                            Me.TextFechaAjuste.Text = .FEC_ENV_AJU 'fecha de envio de ajuste


                            If Trim(CStr(Mid(.FEC_ENV_CUO_ACT, 1, 10))) = "01/01/1001" Then
                                Me.txtFechaOCC.Text = ""
                            Else
                                Me.txtFechaOCC.Text = Mid(.FEC_ENV_CUO_ACT, 1, 10) 'Fecha de envio de cuota actualizada
                            End If


                            hddOcc.Value = Mid(.FEC_ENV_CUO_ACT, 1, 10)

                            Me.txtCostoFinanciamiento.Text = .COS_FIN_ACT 'Costo de financiamiento inicial
                            hddCosto.Value = Trim(Me.txtCostoFinanciamiento.Text)

                            Me.txtNroDocReferencia.Text = .DOC_REF_ACT 'Numero de docuemnto referencia
                            HddDocRef.Value = .DOC_REF_ACT

                            Me.txtNroCasoClarify.Text = .NUM_CLARIFY ' Numero de caso CLARIFY
                            hddClarify.Value = .NUM_CLARIFY

                            Me.TxtObs.Text = .OBS 'Observaciones al financiamiento
                            Me.txtEtapa.Text = .ETA 'Etapa
                            Me.txtEstadoEtapa.Text = .EST_ETA 'Estado de etapa
                            Me.txtEstadoFinan.Text = .EST ' Estado de todo el financiamiento
                            Session("EstadoEnvioCuota") = .EST_ENV_CUO 'Estado de envio de cuota para valdiar botones de envio de cuotas

                        End With
                    End If
                    ImgMonto.Visible = True

                Else
                    Session("FinanciamientoActivo") = 1 'Con financiamiento activo
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "mensaje", " MSGcuentaConFinanciamiento();", True)

                    With Ls_Clientes.First
                        Me.txtCtaCliente.Text = .numeroCuenta 'numero de cuenta dle cliente
                        Me.txtCustomerID.Text = .codigo 'codigo de cuenta del cliente
                        Me.txtRuc.Text = .dniTitular 'Dni
                        Me.txtTipoCliente.Text = .tipoCliente 'Tipo de cliente
                        Me.txtLimiteCredito.Text = .limiteCredito 'limite de credito del cliente
                        Me.txtSegmento.Text = .segmento 'Segmento
                        Me.txtCiclo.Text = .cicloFacturacion 'Ciclo de Facturación
                        Me.txtRazonSocial.Text = .razonSocial
                        Me.txtDireccion.Text = .direccion
                        Me.txtDistrito.Text = .distrito
                        Me.txtDepartamento.Text = .departamento

                        Me.txtEstadoCuenta.Text = .status
                        Me.hddEstCuenta.Value = .status

                        Me.hddNumLinea.Value = Consulta_Existe_Lineas()
                        'If (Me.hddNumLinea.Value = 0 And Me.txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO) Or Me.hddNumLinea.Value = -2 Then 'And Me.hddNumLinea.Value = 0 Then 'Numero de  lineas desactivas
                        If Me.hddNumLinea.Value = 0 And Me.txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then 'And Me.hddNumLinea.Value = 0 Then 'Numero de  lineas desactivas
                            Me.txtEstadoCuenta.Text = "Activa sin líneas" 'codEstadoDESACTIVO
                            Me.hddEstCuenta.Value = codEstadoDESACTIVO
                        End If

                    End With

                    With Ls_Financiamiento.First

                        hddTipProceso.Value = .FIN_ID 'Codigo de financiamiento
                        Session("_$FlagModificacion") = .FIN_ID
                        Me.txtMontoFinanciado.Text = .MON_FIN_ACT 'Monto  financiado actualizado
                        Me.hddMontoFin.Value = .MON_FIN_ACT

                        Me.txtTotalCuotas.Text = .CUO_PRO_ACT 'Total de cuotas actual
                        Me.hddTotCuota.Value = .CUO_PRO_ACT

                        Me.txtValorCuota.Text = .VAL_CUO_ACT 'Valor cuota actual
                        Me.txtNroCuotaDesbloqueo.Text = .CUO_DES_ACT 'Numero de cuotas desbloqueadas
                        hddCuota.Value = .CUO_DES_ACT
                        Me.txtNroCuotaPagada.Text = .CUO_CAN_ACT 'Numero de cuotas canceladas
                        Me.txtFechaRegistro.Text = .FEC_REG 'Denfinir


                        If Trim(CStr(Mid(.FEC_ENV_CUO_ACT, 1, 10))) = "01/01/1001" Then
                            Me.txtFechaOCC.Text = ""
                            hddOcc.Value = ""
                        Else
                            Me.txtFechaOCC.Text = Mid(.FEC_ENV_CUO_ACT, 1, 10) 'Fecha de envio de cuota actualizada
                            hddOcc.Value = Mid(.FEC_ENV_CUO_ACT, 1, 10)
                        End If
                        'hddOcc.Value = .FEC_ENV_CUO_ACT
                        'hddOcc.Value = Mid(.FEC_ENV_CUO_ACT, 1, 10)

                        Me.hddBloqueo.Value = .Val_Blo 'fecha de bloqueo
                        Me.hddAjuste.Value = .Val_Aju 'fecha de envio de ajuste


                        Me.TextFechaBloque.Text = Mid(.FEC_BLO, 1, 10) 'fecha de bloqueo

                        If hddBloqueo.Value = "2" Then '2=ERROR
                            TextFechaBloque.ForeColor = Drawing.Color.Red
                        Else
                            TextFechaBloque.ForeColor = Drawing.Color.Black
                        End If


                        If .FEC_ENV_AJU = "01/01/1001" Then
                            'Me.TextFechaAjuste.Text = .FEC_ENV_AJU 'fecha de envio de ajuste
                            Me.TextFechaAjuste.Text = "" 'fecha de envio de ajuste
                        Else
                            Me.TextFechaAjuste.Text = .FEC_ENV_AJU
                        End If


                        If hddAjuste.Value = "2" Then 'ERROR=2
                            TextFechaAjuste.ForeColor = Drawing.Color.Red
                        Else
                            TextFechaAjuste.ForeColor = Drawing.Color.Black
                        End If

                        Session("EstadoEnvio") = .EST_ENV_CUO

                        Me.txtCostoFinanciamiento.Text = .COS_FIN_ACT 'Costo de financiamiento inicial
                        hddCosto.Value = Trim(Me.txtCostoFinanciamiento.Text)

                        Me.txtNroDocReferencia.Text = .DOC_REF_ACT 'Numero de docuemnto referencia
                        HddDocRef.Value = .DOC_REF_ACT

                        Me.txtNroCasoClarify.Text = .NUM_CLARIFY ' Numero de caso CLARIFY
                        hddClarify.Value = .NUM_CLARIFY

                        Me.TxtObs.Text = .OBS 'Observaciones al financiamiento
                        Me.txtEtapa.Text = .ETA 'Etapa
                        Me.txtEstadoEtapa.Text = .EST_ETA 'Estado de etapa
                        Me.txtEstadoFinan.Text = .EST ' Estado de todo el financiamiento
                        Session("EstadoEnvioCuota") = .EST_ENV_CUO 'Estado de envio de cuota para validar botones de envio de cuotas

                        'If Consulta_Existe_Monto() = True And txtEstadoEtapa.Text = codEstadoERROR Then
                        '    HabilitarControlesFinanciamiento(False)
                        'End If

                    End With
                End If
                ImgMonto.Visible = True
                ' si el resultado es cero entonces todas sus lineas son desactivas
                Me.hddNumLinea.Value = Consulta_Existe_Lineas()

            Else
                LimpiarControlesFinanciamiento()
                LimpiarControlesCliente()

                ConsultarFinanciamientoDesconectado(Me.txtCtaCliente.Text)
                CargaDetalleFinanciamiento(2)
                EstadosBotones(0)
            End If
            Me.txtCtaCliente.BackColor = Drawing.Color.White

        Catch ex As Exception

            If sCuentaCliente = Nothing Then
                MsgScript = "Número de cuenta no existe"
            Else
                MsgScript = "Error verifique los datos......!"
            End If

            SIOP.Utils.mensaje(Me, MsgScript)
        End Try

    End Sub

    Private Sub Grabar_Financiamiento_Nuevo(ByRef EstadoEtapa As String, ByRef Etapa As String, ByVal EstadoBloqueo As Boolean, ByVal EstadoAjuste As Boolean)
        Dim sTipoFinanciamiento As String
        Dim sTipoBloqueo As String = vbNull

        Entidad.Clientes = New clbeCliente
        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        ' Cargamos los datos del cliente
        Ls_Clientes = New List(Of clbeCliente)
        sTipoFinanciamiento = "I"

        ' Cargamos los financimiento del cliente en la clase financiamiento
        clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text 'cuenta del cliente cuscode
        clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
        clbeFinanciamiento.CLI_NOM = Me.txtRazonSocial.Text 'nombre del cliente
        clbeFinanciamiento.TIP_SER = 1 'movil '2 fijo _pendiente definir -tipo servicio

        If sTipoFinanciamiento = "I" Then 'NUEVO
            'bloque inicial
            clbeFinanciamiento.CIC_INI = Me.txtCiclo.Text '- Ciclo inicial

            'If txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then
            If Me.hddEstCuenta.Value.ToUpper = codEstadoACTIVO Then
                clbeFinanciamiento.EST_CUE_INI = 1 ' Activo= 1
            Else
                clbeFinanciamiento.EST_CUE_INI = 0 ' Desactivo=0
            End If

            clbeFinanciamiento.MON_FIN_INI = Convert.ToDecimal(txtMontoFinanciado.Text) 'traer de la tabla nueva
            clbeFinanciamiento.COS_FIN_INI = Convert.ToDecimal(Me.txtCostoFinanciamiento.Text) 'traer de la tabla nueva
            clbeFinanciamiento.CUO_PRO_INI = Me.txtTotalCuotas.Text 'traer de la tabla nueva
            clbeFinanciamiento.CUO_DES_INI = Me.txtNroCuotaDesbloqueo.Text 'traer de la tabla nueva

            txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
            clbeFinanciamiento.VAL_CUO_INI = Convert.ToDecimal(Me.txtValorCuota.Text) 'valor de la cuota inicial


            'bloque actualizado
            clbeFinanciamiento.CIC_ACT = Me.txtCiclo.Text   'ciclo actualizado

            'If txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then
            If Me.hddEstCuenta.Value.ToUpper = codEstadoACTIVO Then
                clbeFinanciamiento.EST_CUE_ACT = 1 ' Activo= 1
            Else
                clbeFinanciamiento.EST_CUE_ACT = 0 ' Desactivo=0
            End If

            If EstadoBloqueo = True Then
                clbeFinanciamiento.Estado_Blo = 1 'ok
                TextFechaBloque.ForeColor = Drawing.Color.Black
                Me.hddBloqueo.Value = 1 'bloqueo ok
            Else
                'If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or txtEstadoCuenta.Text.ToUpper = codEstadoDESACTIVO Or (Me.hddNumLinea.Value = 0 And txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO) Then
                If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or Me.hddEstCuenta.Value.ToUpper = codEstadoDESACTIVO Or (Me.hddNumLinea.Value = 0 And Me.hddEstCuenta.Value.ToUpper = codEstadoACTIVO) Then
                    clbeFinanciamiento.Estado_Blo = 3  'vacio para el caso que no se quiera haser bloqueo
                    TextFechaBloque.ForeColor = Drawing.Color.Black
                    Me.hddBloqueo.Value = "" 'bloqueo error
                Else
                    clbeFinanciamiento.Estado_Blo = 0  'error
                    TextFechaBloque.ForeColor = Drawing.Color.Red
                    Me.hddBloqueo.Value = 2 'bloqueo error
                End If
            End If


            If EstadoAjuste = True Then
                clbeFinanciamiento.Estado_Aju = 1 'ok
                TextFechaAjuste.ForeColor = Drawing.Color.Black
                Me.hddAjuste.Value = 1 'bloqueo ok
            Else
                clbeFinanciamiento.Estado_Aju = 0 'error
                TextFechaAjuste.ForeColor = Drawing.Color.Red
                Me.hddAjuste.Value = 2 'bloqueo error
            End If


            clbeFinanciamiento.MON_FIN_ACT = Convert.ToDecimal(Me.txtMontoFinanciado.Text) 'traer de la tabla nueva
            clbeFinanciamiento.COS_FIN_ACT = Convert.ToDecimal(Me.txtCostoFinanciamiento.Text) 'traer de la tabla nueva
            clbeFinanciamiento.CUO_PRO_ACT = Me.txtTotalCuotas.Text 'traer de la tabla nueva
            clbeFinanciamiento.CUO_DES_ACT = Me.txtNroCuotaDesbloqueo.Text 'traer de la tabla nueva
            clbeFinanciamiento.VAL_CUO_ACT = Convert.ToDecimal(Me.txtValorCuota.Text) 'valor de la cuota inicial
            clbeFinanciamiento.CUO_CAN_ACT = Me.txtNroCuotaPagada.Text

        End If

        If Me.txtFechaOCC.Text = "" Then
            clbeFinanciamiento.FEC_ENV_CUO_ACT = "01/01/1001"
        Else
            clbeFinanciamiento.FEC_ENV_CUO_ACT = Me.txtFechaOCC.Text

        End If

        If txtNroCuotaDesbloqueo.Text = 0 Then
            clbeFinanciamiento.TIP_DES = 3  ' Manual=2, Automatico=1, 3 ninguno,null
        Else
            clbeFinanciamiento.TIP_DES = 2  ' Manual=2, Automatico=1, 3 ninguno,null
        End If

        clbeFinanciamiento.DOC_REF_ACT = Me.txtNroDocReferencia.Text
        clbeFinanciamiento.NUM_CLARIFY = Me.txtNroCasoClarify.Text 'numero de caso clarify

        clbeFinanciamiento.OBS = Me.TxtObs.Text

        If Etapa = codEtapaREGISTRO Then
            clbeFinanciamiento.ETA = 1 'Registro
        ElseIf Etapa = codEtapaBLOQUEO Then
            clbeFinanciamiento.ETA = 2 'Bloqueo
        ElseIf Etapa = codEtapaSINBLOQUEO Then
            clbeFinanciamiento.ETA = 3 'Sin Bloqueo
        ElseIf Etapa = codEtapaENVIOCUOTA Then
            clbeFinanciamiento.ETA = 4 'Envio de cuota
        ElseIf Etapa = codEtapaCIERRE Then
            clbeFinanciamiento.ETA = 5 'Cierre
        End If


        If EstadoEtapa = codEstadoOK Then
            clbeFinanciamiento.EST_ETA = 1
        ElseIf EstadoEtapa = codEstadoERROR Then
            clbeFinanciamiento.EST_ETA = 2
        ElseIf EstadoEtapa = codEstadoEJECUTADO Then
            clbeFinanciamiento.EST_ETA = 3
        ElseIf EstadoEtapa = codEstadoPENDIENTE Then
            clbeFinanciamiento.EST_ETA = 4
        End If

        clbeFinanciamiento.EST_PRE = 1
        clbeFinanciamiento.EST = 1 'VIGENTE=1, NO VIGENTE=0

        StrCadParametros = String.Concat("Cuenta=", clbeFinanciamiento.CLI_CUE, "IDCliente=", clbeFinanciamiento.CLI_ID, _
                                         ",Nombres=", clbeFinanciamiento.CLI_NOM, _
                                         ",Tipo servicio=", clbeFinanciamiento.TIP_SER, _
                                         ",Ciclo incial=", clbeFinanciamiento.CIC_INI, _
                                         ",Usuario       =", clbeFinanciamiento.usuario, _
                                         ",Estado cuenta        =", clbeFinanciamiento.EST_CUE_INI, _
                                         ",Estado bloqueo    =", clbeFinanciamiento.Estado_Blo, _
                                         ",Estado ajuste=", clbeFinanciamiento.Estado_Aju, _
                                         ",Monto financiamiento=", clbeFinanciamiento.MON_FIN_ACT, _
                                         ",Costo financiamiento=", clbeFinanciamiento.COS_FIN_ACT, _
                                         ",Cuotas programadas=", clbeFinanciamiento.CUO_PRO_ACT, _
                                         ",Cuota desbloqueo=", clbeFinanciamiento.CUO_DES_ACT, _
                                         ",Valor cuota =", clbeFinanciamiento.VAL_CUO_ACT, _
                                         ",Cuota canceladas =", clbeFinanciamiento.CUO_CAN_ACT, _
                                         ",Fecha envio cuota =", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                         ",Tipo desbloqueo =", clbeFinanciamiento.TIP_DES, _
                                         ",Documento referencia =", clbeFinanciamiento.DOC_REF_ACT, _
                                         ",Numero clarify=", clbeFinanciamiento.NUM_CLARIFY, _
                                         ",Observacion=", clbeFinanciamiento.OBS, _
                                         ",Estado financiamiento=", clbeFinanciamiento.EST_ETA)

        StrCadParametros_audt = String.Concat("IDFinanciamento=", clbeFinanciamiento.FIN_ID, _
                                                ",IDCliente=", clbeFinanciamiento.CLI_ID, _
                                                ",MontoFinan=", clbeFinanciamiento.MON_FIN_ACT, _
                                                ",CuotasProg=", clbeFinanciamiento.CUO_PRO_ACT, _
                                                ",CuotaDesbl=", clbeFinanciamiento.CUO_DES_ACT, _
                                                ",FecEnvCuota=", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                                ",CostoFinan=", clbeFinanciamiento.COS_FIN_ACT, _
                                                ",DocRef=", clbeFinanciamiento.DOC_REF_ACT, _
                                                ",NroCaso=", clbeFinanciamiento.NUM_CLARIFY)

        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("Graba Financiamiento", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)
        Entidad.Financiamiento = clbcFinanciamiento.registrarNuevoFinanciamiento(clbeFinanciamiento)
        SIOP.Utils.WebRegistrarAuditoria("AuditFinanGenNuevo", String.Concat("Se genero nuevo financiamiento : ", StrCadParametros_audt))

        Me.txtEtapa.Text = Trim(Etapa.ToUpper)
        Me.txtEstadoEtapa.Text = Trim(EstadoEtapa.ToUpper)
        Me.txtEstadoFinan.Text = "VIGENTE"
        Session("_$FlagModificacion") = Entidad.Financiamiento.FIN_ID
        hddTipProceso.Value = Entidad.Financiamiento.FIN_ID


        If Entidad.Financiamiento.respuesta <> 1 Then
            If Entidad.Financiamiento.FIN_ID <> 0 Then
                Session("EnvioUnoOk") = -1
                MsgScript = "Se grabó correctamente el financiamiento"
                EstadosBotones(3)
            Else
                Me.hddAjuste.Value = 2 'bloqueo error
                Me.hddBloqueo.Value = 2 'bloqueo error

                MsgScript = Entidad.Clientes.msgError
                MsgScript = "Se grabó con errores el financiamiento"
            End If

            hddCuota.Value = txtNroCuotaDesbloqueo.Text
            'hddOcc.Value = txtFechaOCC.Text
            hddClarify.Value = txtNroCasoClarify.Text
            hddCosto.Value = txtCostoFinanciamiento.Text

            hddMontoFin.Value = txtMontoFinanciado.Text
            hddTotCuota.Value = txtTotalCuotas.Text

        Else
            MsgScript = "Error no se ha grabado la información"
        End If

        Me.TextFechaBloque.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_blo, 1, 10))
        Me.TextFechaAjuste.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_Aju, 1, 10))

        SIOP.Utils.mensaje(Me, MsgScript)

    End Sub

    Sub Actualiza_Financiamiento(ByRef EstadoEtapa As String, ByRef Etapa As String, Optional ByVal descripcion As String = "Se modifico financiamiento", Optional ByVal codtrans As String = "AuditFinanGenNuevo")
        Dim sTipoBloqueo As String = vbNull

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        Try

            ' Cargamos los datos del cliente que cambiaron
            clbeFinanciamiento.FIN_ID = Session("_$FlagModificacion") 'Me.hddCodFinanciamiento.Value
            clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text
            clbeFinanciamiento.CLI_NOM = Me.txtRazonSocial.Text
            clbeFinanciamiento.CIC_ACT = Me.txtCiclo.Text
            clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text

            If txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then
                'If hddEstCuenta.Value.ToUpper = codEstadoACTIVO Then
                clbeFinanciamiento.EST_CUE_ACT = 1 ' Activo= 1
            Else
                clbeFinanciamiento.EST_CUE_ACT = 0 ' Desactivo=0
            End If

            'Seeccion del financiamiento
            clbeFinanciamiento.MON_FIN_ACT = Convert.ToDecimal(Me.txtMontoFinanciado.Text) 'traer de la tabla nueva
            clbeFinanciamiento.COS_FIN_ACT = Convert.ToDecimal(Me.txtCostoFinanciamiento.Text) 'traer de la tabla nueva
            clbeFinanciamiento.CUO_PRO_ACT = Me.txtTotalCuotas.Text 'traer de la tabla nueva
            clbeFinanciamiento.CUO_DES_ACT = Me.txtNroCuotaDesbloqueo.Text 'traer de la tabla nueva

            txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
            clbeFinanciamiento.VAL_CUO_ACT = Convert.ToDecimal(Me.txtValorCuota.Text) 'valor de la cuota inicial
            clbeFinanciamiento.CUO_CAN_ACT = Me.txtNroCuotaPagada.Text

            ' tipos de desbloqueos 1= manual, 2=automatico, 3= ningunuo
            'If Etapa = codEtapaSINBLOQUEO Then
            clbeFinanciamiento.TIP_DES = 3 ' Ninguno
            ' Else
            'clbeFinanciamiento.TIP_DES = 2 ' Manual
            'End If

            If hddBloqueo.Value = "1" Then
                clbeFinanciamiento.Estado_Blo = 1
                Me.hddBloqueo.Value = 1 'bloqueo 
            Else
                'If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or (Me.hddNumLinea.Value = -2) Or (txtEstadoCuenta.Text.ToUpper = codEstadoDESACTIVO) Or (Me.hddNumLinea.Value = 0 And txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO) Then
                If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or (Me.hddNumLinea.Value = -2) Or (hddEstCuenta.Value.ToUpper = codEstadoDESACTIVO) Or (Me.hddNumLinea.Value = 0 And hddEstCuenta.Value.ToUpper = codEstadoACTIVO) Then

                    clbeFinanciamiento.Estado_Blo = 3  'vacio para el caso que no se quiera haser bloqueo
                    TextFechaBloque.ForeColor = Drawing.Color.Black
                    Me.hddBloqueo.Value = "" 'bloqueo error
                Else
                    If txtNroCuotaDesbloqueo.Text <> 0 And txtEtapa.Text = codEtapaSINBLOQUEO Then
                        clbeFinanciamiento.Estado_Blo = 1
                        Me.hddBloqueo.Value = 1 'bloqueo 
                    Else
                        If Etapa = codEtapaBLOQUEO And EstadoEtapa = codEstadoOK Then

                            clbeFinanciamiento.Estado_Blo = 1  'error
                            TextFechaBloque.ForeColor = Drawing.Color.Black
                            Me.hddBloqueo.Value = 1 'bloqueo error
                        Else
                            clbeFinanciamiento.Estado_Blo = 0  'error
                            TextFechaBloque.ForeColor = Drawing.Color.Red
                            Me.hddBloqueo.Value = 2 'bloqueo error
                        End If
                    End If

                End If

            End If

            'If clbeFinanciamiento.FEC_ENV_AJU = "01/01/1500" Then
            If hddAjuste.Value = "1" Then
                clbeFinanciamiento.Estado_Aju = 1
                Me.hddAjuste.Value = 1 'ajuste ok
            Else
                clbeFinanciamiento.Estado_Aju = 0
                Me.hddAjuste.Value = 2 'ajuste error
            End If


            If txtFechaOCC.Text = "" Then
                clbeFinanciamiento.FEC_ENV_CUO_ACT = "01/01/1001"
            Else
                clbeFinanciamiento.FEC_ENV_CUO_ACT = Me.txtFechaOCC.Text
            End If


            clbeFinanciamiento.DOC_REF_ACT = Me.txtNroDocReferencia.Text
            clbeFinanciamiento.NUM_CLARIFY = Me.txtNroCasoClarify.Text 'numero de caso clarify
            clbeFinanciamiento.OBS = Me.TxtObs.Text

            If Etapa = codEtapaREGISTRO Then
                clbeFinanciamiento.ETA = 1 'Registro
            ElseIf Etapa = codEtapaBLOQUEO Then
                clbeFinanciamiento.ETA = 2 'Bloqueo
            ElseIf Etapa = codEtapaSINBLOQUEO Then
                clbeFinanciamiento.ETA = 3 'Sin Bloqueo
            ElseIf Etapa = codEtapaENVIOCUOTA Then
                clbeFinanciamiento.ETA = 4 'Envio de cuota
            ElseIf Etapa = codEtapaCIERRE Then
                clbeFinanciamiento.ETA = 5 'Cierre
            End If

            If EstadoEtapa = codEstadoOK Then
                clbeFinanciamiento.EST_ETA = 1
            ElseIf EstadoEtapa = codEstadoERROR Then
                clbeFinanciamiento.EST_ETA = 2
            ElseIf EstadoEtapa = codEstadoEJECUTADO Then
                clbeFinanciamiento.EST_ETA = 3
            ElseIf EstadoEtapa = codEstadoPENDIENTE Then
                clbeFinanciamiento.EST_ETA = 4
            End If


            clbeFinanciamiento.EST_PRE = 1
            clbeFinanciamiento.EST = 1 'VIGENTE=1, NO VIGENTE=0



            StrCadParametros = String.Concat("IDFinanciamiento=", clbeFinanciamiento.FIN_ID, "Cuenta=", clbeFinanciamiento.CLI_CUE, "IDCliente=", clbeFinanciamiento.CLI_ID, _
                                        ",Nombres=", clbeFinanciamiento.CLI_NOM, _
                                        ",Tipo servicio=", clbeFinanciamiento.TIP_SER, _
                                        ",Ciclo incial=", clbeFinanciamiento.CIC_INI, _
                                        ",Usuario       =", clbeFinanciamiento.usuario, _
                                        ",Estado cuenta        =", clbeFinanciamiento.EST_CUE_INI, _
                                        ",Estado bloqueo    =", clbeFinanciamiento.Estado_Blo, _
                                        ",Estado ajuste=", clbeFinanciamiento.Estado_Aju, _
                                        ",Monto financiamiento=", clbeFinanciamiento.MON_FIN_ACT, _
                                        ",Costo financiamiento=", clbeFinanciamiento.COS_FIN_ACT, _
                                        ",Cuotas programadas=", clbeFinanciamiento.CUO_PRO_ACT, _
                                        ",Cuota desbloqueo=", clbeFinanciamiento.CUO_DES_ACT, _
                                        ",Valor cuota =", clbeFinanciamiento.VAL_CUO_ACT, _
                                        ",Cuota canceladas =", clbeFinanciamiento.CUO_CAN_ACT, _
                                        ",Fecha envio cuota =", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                        ",Tipo desbloqueo =", clbeFinanciamiento.TIP_DES, _
                                        ",Documento referencia =", clbeFinanciamiento.DOC_REF_ACT, _
                                        ",Numero clarify=", clbeFinanciamiento.NUM_CLARIFY, _
                                        ",Observacion=", clbeFinanciamiento.OBS, _
                                        ",Estado financiamiento=", clbeFinanciamiento.EST_ETA)

            StrCadParametros_audt = String.Concat("IDFinanciamento=", clbeFinanciamiento.FIN_ID, _
                                                    ",IDCliente=", clbeFinanciamiento.CLI_ID, _
                                                    ",MontoFinan=", clbeFinanciamiento.MON_FIN_ACT, _
                                                    ",CuotasProg=", clbeFinanciamiento.CUO_PRO_ACT, _
                                                    ",CuotaDesbl=", clbeFinanciamiento.CUO_DES_ACT, _
                                                    ",FecEnvCuota=", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                                    ",CostoFinan=", clbeFinanciamiento.COS_FIN_ACT, _
                                                    ",DocRef=", clbeFinanciamiento.DOC_REF_ACT, _
                                                    ",NroCaso=", clbeFinanciamiento.NUM_CLARIFY)

            clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("Actualiza Financiamiento", StrCadParametros)
            log.Info(clbeFinanciamiento.cadenaLog4Net)

            'Entidad.Financiamiento = clbcFinanciamiento.registrarNuevoFinanciamiento(clbeFinanciamiento)
            Entidad.Financiamiento = clbcFinanciamiento.actualizaFinanciamiento(clbeFinanciamiento)

            SIOP.Utils.WebRegistrarAuditoria(codtrans, String.Concat(descripcion & " : ", StrCadParametros_audt))

            If Entidad.Financiamiento.respuesta <> 0 Then
                MsgScript = Entidad.Clientes.msgError
                Me.hddBloqueo.Value = 2
                Me.hddAjuste.Value = 2
                ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
            Else
                Me.txtEtapa.Text = Trim(Etapa.ToUpper)
                Me.txtEstadoEtapa.Text = Trim(EstadoEtapa.ToUpper)
                Me.txtEstadoFinan.Text = "VIGENTE"

                If EstadoEtapa = codEstadoOK Then
                    Me.TextFechaAjuste.ForeColor = Drawing.Color.Black
                    Me.hddAjuste.Value = 1 'ajuste ok
                End If

            End If

            hddCuota.Value = txtNroCuotaDesbloqueo.Text


            If IsNumeric(Session("EstadoEnvio")) Then
                If Session("EstadoEnvio") = 4 Or Session("EstadoEnvio") = Nothing Then
                    hddOcc.Value = ""
                Else
                    hddOcc.Value = txtFechaOCC.Text
                End If
            Else
                hddOcc.Value = ""
            End If

            EstadosBotones(3)

            Me.TextFechaBloque.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_blo, 1, 10))
            Me.TextFechaAjuste.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_Aju, 1, 10))

            'If TextFechaAjuste.Text<>"" and


            hddClarify.Value = txtNroCasoClarify.Text
            hddCosto.Value = txtCostoFinanciamiento.Text

            hddMontoFin.Value = txtMontoFinanciado.Text
            hddTotCuota.Value = txtTotalCuotas.Text
            HddDocRef.Value = txtNroDocReferencia.Text

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ActualizaFinanciamiento", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)

        End Try

    End Sub

    Sub Actualiza_Financiamiento_Cierre(ByRef EstadoEtapa As String, ByRef Etapa As String)
        Dim sTipoBloqueo As String = vbNull

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        Try

            ' Cargamos los datos del cliente que cambiaron
            clbeFinanciamiento.FIN_ID = Session("_$FlagModificacion") 'Me.hddCodFinanciamiento.Value
            clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text
            clbeFinanciamiento.CLI_NOM = Me.txtRazonSocial.Text
            clbeFinanciamiento.CIC_ACT = Me.txtCiclo.Text

            'If txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then
            If hddEstCuenta.Value.ToUpper = codEstadoACTIVO Then
                clbeFinanciamiento.EST_CUE_ACT = 1 ' Activo= 1
            Else
                clbeFinanciamiento.EST_CUE_ACT = 0 ' Desactivo=0
            End If

            'Seeccion del financiamiento
            clbeFinanciamiento.MON_FIN_ACT = Convert.ToDecimal(Me.txtMontoFinanciado.Text) 'traer de la tabla nueva
            clbeFinanciamiento.COS_FIN_ACT = Convert.ToDecimal(Me.txtCostoFinanciamiento.Text) 'traer de la tabla nueva
            clbeFinanciamiento.CUO_PRO_ACT = Me.txtTotalCuotas.Text 'traer de la tabla nueva
            clbeFinanciamiento.CUO_DES_ACT = Me.txtNroCuotaDesbloqueo.Text 'traer de la tabla nueva

            txtValorCuota.Text = Format(CDec(txtMontoFinanciado.Text) / CDec(txtTotalCuotas.Text), "###.00")
            clbeFinanciamiento.VAL_CUO_ACT = Convert.ToDecimal(Me.txtValorCuota.Text) 'valor de la cuota inicial
            clbeFinanciamiento.CUO_CAN_ACT = Me.txtNroCuotaPagada.Text

            ' tipos de desbloqueos 1= manual, 2=automatico, 3= ningunuo
            If Etapa = codEtapaSINBLOQUEO Then
                clbeFinanciamiento.TIP_DES = 3 ' Ninguno
            Else
                clbeFinanciamiento.TIP_DES = 2 ' Manual
            End If

            If hddBloqueo.Value = "1" Then
                clbeFinanciamiento.Estado_Blo = 1
                Me.hddBloqueo.Value = 1 'bloqueo 
            Else
                'If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or (Me.hddNumLinea.Value = -2) Or (txtEstadoCuenta.Text.ToUpper = codEstadoDESACTIVO) Or (Me.hddNumLinea.Value = 0 And txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO) Then
                If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or (Me.hddNumLinea.Value = -2) Or (hddEstCuenta.Value.ToUpper = codEstadoDESACTIVO) Or (Me.hddNumLinea.Value = 0 And hddEstCuenta.Value.ToUpper = codEstadoACTIVO) Then

                    clbeFinanciamiento.Estado_Blo = 3  'vacio para el caso que no se quiera haser bloqueo
                    TextFechaBloque.ForeColor = Drawing.Color.Black
                    Me.hddBloqueo.Value = "" 'bloqueo error
                Else
                    If txtNroCuotaDesbloqueo.Text <> 0 And txtEtapa.Text = codEtapaSINBLOQUEO Then
                        clbeFinanciamiento.Estado_Blo = 1
                        Me.hddBloqueo.Value = 1 'bloqueo 
                    Else
                        If Etapa = codEtapaBLOQUEO And EstadoEtapa = codEstadoOK Then

                            clbeFinanciamiento.Estado_Blo = 1  'error
                            TextFechaBloque.ForeColor = Drawing.Color.Black
                            Me.hddBloqueo.Value = 1 'bloqueo error
                        Else
                            clbeFinanciamiento.Estado_Blo = 0  'error
                            TextFechaBloque.ForeColor = Drawing.Color.Red
                            Me.hddBloqueo.Value = 2 'bloqueo error
                        End If
                    End If

                End If

            End If

            'If clbeFinanciamiento.FEC_ENV_AJU = "01/01/1500" Then
            If hddAjuste.Value = "1" Then
                clbeFinanciamiento.Estado_Aju = 1
                Me.hddAjuste.Value = 1 'ajuste ok
            Else
                clbeFinanciamiento.Estado_Aju = 0
                Me.hddAjuste.Value = 2 'ajuste error
            End If


            If txtFechaOCC.Text = "" Then
                clbeFinanciamiento.FEC_ENV_CUO_ACT = "01/01/1001"
            Else
                clbeFinanciamiento.FEC_ENV_CUO_ACT = Me.txtFechaOCC.Text
            End If


            clbeFinanciamiento.DOC_REF_ACT = Me.txtNroDocReferencia.Text
            clbeFinanciamiento.NUM_CLARIFY = Me.txtNroCasoClarify.Text 'numero de caso clarify
            clbeFinanciamiento.OBS = Me.TxtObs.Text

            If Etapa = codEtapaREGISTRO Then
                clbeFinanciamiento.ETA = 1 'Registro
            ElseIf Etapa = codEtapaBLOQUEO Then
                clbeFinanciamiento.ETA = 2 'Bloqueo
            ElseIf Etapa = codEtapaSINBLOQUEO Then
                clbeFinanciamiento.ETA = 3 'Sin Bloqueo
            ElseIf Etapa = codEtapaENVIOCUOTA Then
                clbeFinanciamiento.ETA = 4 'Envio de cuota
            ElseIf Etapa = codEtapaCIERRE Then
                clbeFinanciamiento.ETA = 5 'Cierre
            End If

            If EstadoEtapa = codEstadoOK Then
                clbeFinanciamiento.EST_ETA = 1
            ElseIf EstadoEtapa = codEstadoERROR Then
                clbeFinanciamiento.EST_ETA = 2
            ElseIf EstadoEtapa = codEstadoEJECUTADO Then
                clbeFinanciamiento.EST_ETA = 3
            ElseIf EstadoEtapa = codEstadoPENDIENTE Then
                clbeFinanciamiento.EST_ETA = 4
            End If


            clbeFinanciamiento.EST_PRE = 1
            clbeFinanciamiento.EST = 0 'VIGENTE=1, NO VIGENTE=0

            StrCadParametros = String.Concat("IDFinanciamiento=", clbeFinanciamiento.FIN_ID, "Cuenta=", clbeFinanciamiento.CLI_CUE, "IDCliente=", clbeFinanciamiento.CLI_ID, _
                                        "Nombres=", clbeFinanciamiento.CLI_NOM, _
                                        "Tipo servicio=", clbeFinanciamiento.TIP_SER, _
                                        "Ciclo incial=", clbeFinanciamiento.CIC_INI, _
                                        "Usuario       =", clbeFinanciamiento.usuario, _
                                        "Estado cuenta  =", clbeFinanciamiento.EST_CUE_INI, _
                                        "Estado bloqueo    =", clbeFinanciamiento.Estado_Blo, _
                                        "Estado ajuste=", clbeFinanciamiento.Estado_Aju, _
                                        "Monto financiamiento=", clbeFinanciamiento.MON_FIN_ACT, _
                                        "Costo financiamiento=", clbeFinanciamiento.COS_FIN_ACT, _
                                        "Cuotas programadas=", clbeFinanciamiento.CUO_PRO_ACT, _
                                        "Cuota desbloqueo=", clbeFinanciamiento.CUO_DES_ACT, _
                                        "Valor cuota =", clbeFinanciamiento.VAL_CUO_ACT, _
                                        "Cuota canceladas =", clbeFinanciamiento.CUO_CAN_ACT, _
                                        "Fecha envio cuota =", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                        "Tipo desbloqueo =", clbeFinanciamiento.TIP_DES, _
                                        "Documento referencia =", clbeFinanciamiento.DOC_REF_ACT, _
                                        "Numero clarify=", clbeFinanciamiento.NUM_CLARIFY, _
                                        "Observacion=", clbeFinanciamiento.OBS, _
                                        "Estado financiamiento=", clbeFinanciamiento.EST_ETA)

            clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("Actualiza  cierre financiamiento", StrCadParametros)
            log.Info(clbeFinanciamiento.cadenaLog4Net)


            'Entidad.Financiamiento = clbcFinanciamiento.registrarNuevoFinanciamiento(clbeFinanciamiento)
            Entidad.Financiamiento = clbcFinanciamiento.actualizaFinanciamiento(clbeFinanciamiento)

            If Entidad.Financiamiento.respuesta <> 0 Then
                MsgScript = Entidad.Clientes.msgError
                Me.hddBloqueo.Value = 2
                Me.hddAjuste.Value = 2
                ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
            Else
                Me.txtEtapa.Text = Trim(Etapa.ToUpper)
                Me.txtEstadoEtapa.Text = Trim(EstadoEtapa.ToUpper)
                'Me.txtEstadoFinan.Text = codEstadoDESACTIVO
                Me.txtEstadoFinan.Text = codEstadoNOVIGENTE

            End If
            EstadosBotones(3)

            Me.TextFechaBloque.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_blo, 1, 10))
            Me.TextFechaAjuste.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_Aju, 1, 10))

            hddCuota.Value = txtNroCuotaDesbloqueo.Text
            hddOcc.Value = txtFechaOCC.Text
            hddClarify.Value = txtNroCasoClarify.Text
            hddCosto.Value = txtCostoFinanciamiento.Text

            hddMontoFin.Value = txtMontoFinanciado.Text
            hddTotCuota.Value = txtTotalCuotas.Text


        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ActualizaFinanciamiento", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)

        End Try

    End Sub

    Sub Actualiza_EnvioCuotas(ByRef EstadoEnvio As String)
        Dim sTipoBloqueo As String = vbNull

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        Try
            clbeFinanciamiento.FIN_ID = Session("_$FlagModificacion")
            clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text

            clbeFinanciamiento.TIP_PRO = 1 'Proceso actualizacion de cuotas
            If EstadoEnvio = codEstadoOK Then
                clbeFinanciamiento.EST_ENV_CUO = 1
            ElseIf EstadoEnvio = codEstadoERROR Then
                clbeFinanciamiento.EST_ENV_CUO = 2
            ElseIf EstadoEnvio = codEstadoEJECUTADO Then
                clbeFinanciamiento.EST_ENV_CUO = 3
            ElseIf EstadoEnvio = codEstadoPENDIENTE Then
                clbeFinanciamiento.EST_ENV_CUO = 4
            End If

            Entidad.Financiamiento = clbcFinanciamiento.actualizaEnvioCuotas(clbeFinanciamiento)

            'If Entidad.Financiamiento.respuesta <> 0 Then
            '    MsgScript = Entidad.Clientes.msgError

            'Else
            '    MsgScript = "Se realizó el envío de cuotas de financiamiento con éxito"
            'End If

            ' SIOP.Utils.mensaje(Me, MsgScript)

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ActualizaFinanciamiento", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)

        End Try

    End Sub

    Sub Actualiza_EnvioCuotasFecha(ByRef EstadoEnvio As String)
        Dim sTipoBloqueo As String = vbNull

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        Try
            clbeFinanciamiento.FIN_ID = Session("_$FlagModificacion")
            clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text
            clbeFinanciamiento.FEC_ENV_CUO_ACT = Me.txtFechaOCC.Text

            clbeFinanciamiento.TIP_PRO = 3 'Proceso actualizacion de cuotas-fecha
            If EstadoEnvio = codEstadoOK Then
                clbeFinanciamiento.EST_ENV_CUO = 1
            ElseIf EstadoEnvio = codEstadoERROR Then
                clbeFinanciamiento.EST_ENV_CUO = 2
            ElseIf EstadoEnvio = codEstadoEJECUTADO Then
                clbeFinanciamiento.EST_ENV_CUO = 3
            ElseIf EstadoEnvio = codEstadoPENDIENTE Then
                clbeFinanciamiento.EST_ENV_CUO = 4
            End If

            Entidad.Financiamiento = clbcFinanciamiento.actualizaEnvioCuotas(clbeFinanciamiento)

            'If Entidad.Financiamiento.respuesta <> 0 Then
            '    MsgScript = Entidad.Clientes.msgError

            'Else
            '    MsgScript = "Se realizó el envío de cuotas de financiamiento con éxito"
            'End If

            SIOP.Utils.mensaje(Me, MsgScript)

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ActualizaFinanciamiento", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)

        End Try

    End Sub

    Sub Actualiza_DatosDesbloqueo(ByRef Etapa As String, ByRef EstadoEtapa As String)
        Dim sTipoBloqueo As String = vbNull

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        Try
            clbeFinanciamiento.FIN_ID = Session("_$FlagModificacion")
            clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text
            clbeFinanciamiento.TIP_PRO = 2 'Proceso de desbloqueo


            If Etapa = codEtapaREGISTRO Then
                clbeFinanciamiento.ETA = 1 'Registro
            ElseIf Etapa = codEtapaBLOQUEO Then
                clbeFinanciamiento.ETA = 2 'Bloqueo
            ElseIf Etapa = codEtapaSINBLOQUEO Then
                clbeFinanciamiento.ETA = 3 'Sin Bloqueo
            ElseIf Etapa = codEtapaENVIOCUOTA Then
                clbeFinanciamiento.ETA = 4 'Envio de cuota
            ElseIf Etapa = codEtapaCIERRE Then
                clbeFinanciamiento.ETA = 5 'Cierre
            End If

            If EstadoEtapa = codEstadoOK Then
                clbeFinanciamiento.EST_ETA = 1
            ElseIf EstadoEtapa = codEstadoERROR Then
                clbeFinanciamiento.EST_ETA = 2
            ElseIf EstadoEtapa = codEstadoEJECUTADO Then
                clbeFinanciamiento.EST_ETA = 3
            ElseIf EstadoEtapa = codEstadoPENDIENTE Then
                clbeFinanciamiento.EST_ETA = 4
            End If


            Entidad.Financiamiento = clbcFinanciamiento.actualizaEnvioCuotas(clbeFinanciamiento)

            If Entidad.Financiamiento.respuesta <> 0 Then
                MsgScript = Entidad.Clientes.msgError
                MsgScript = "Error al realizar el desbloqueo"

            Else
                MsgScript = "Se realizó el desbloqueo de financiamiento con éxito"
            End If

            Me.txtEtapa.Text = Trim(Etapa.ToUpper)
            Me.txtEstadoEtapa.Text = Trim(EstadoEtapa.ToUpper)
            btnDesbloquear.Enabled = False
            SIOP.Utils.mensaje(Me, MsgScript)


        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ActualizaFinanciamiento", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)

        End Try

    End Sub

    Private Sub CargaDetalleFinanciamiento(ByRef intVer As Integer)
        Me.Ls_Financiamiento = New List(Of clbeFinanciamiento)
        Me.Ls_Financiamiento = Me.PropListaFinanciamiento

        If Ls_Financiamiento.Count <> 0 Then
            With Ls_Financiamiento.First
                hddTipProceso.Value = .FIN_ID 'Codigo de financiamiento
                Session("_$FlagModificacion") = .FIN_ID
                Me.txtMontoFinanciado.Text = .MON_FIN_ACT 'Monto  financiado actualizado
                Me.txtTotalCuotas.Text = .CUO_PRO_ACT 'Total de cuotas actual
                Me.txtValorCuota.Text = .VAL_CUO_ACT 'Valor cuota actual
                Me.txtNroCuotaDesbloqueo.Text = .CUO_DES_ACT 'Numero de cuotas desbloqueadas
                Me.txtNroCuotaPagada.Text = .CUO_CAN_ACT 'Numero de cuotas canceladas
                Me.txtFechaRegistro.Text = .FEC_REG 'Denfinir


                If intVer = 2 Then
                    txtCiclo.Text = .CIC_INI
                    txtRazonSocial.Text = .CLI_NOM
                    txtCustomerID.Text = .CLI_ID
                    If .EST_CUE_ACT = 1 Then
                        txtEstadoCuenta.Text = codEstadoACTIVO
                    Else
                        txtEstadoCuenta.Text = codEstadoDESACTIVO
                    End If
                End If

                Me.hddBloqueo.Value = .Val_Blo 'fecha de bloqueo
                Me.hddAjuste.Value = .Val_Aju 'fecha de envio de ajuste

                Me.TextFechaBloque.Text = Mid(.FEC_BLO, 1, 10) 'fecha de bloqueo

                If hddBloqueo.Value = "2" Then '2=ERROR
                    TextFechaBloque.ForeColor = Drawing.Color.Red
                Else
                    TextFechaBloque.ForeColor = Drawing.Color.Black
                End If


                If .FEC_ENV_AJU = "01/01/1001" Then
                    Me.TextFechaAjuste.Text = "" 'fecha de envio de ajuste
                Else
                    Me.TextFechaAjuste.Text = .FEC_ENV_AJU

                End If


                If hddAjuste.Value = "2" Then 'ERROR=2
                    TextFechaAjuste.ForeColor = Drawing.Color.Red
                Else 'OK=1
                    TextFechaAjuste.ForeColor = Drawing.Color.Black
                End If

                Session("EstadoEnvio") = .EST_ENV_CUO

                If Trim(CStr(Mid(.FEC_ENV_CUO_ACT, 1, 10))) = "01/01/1001" Then
                    Me.txtFechaOCC.Text = ""
                Else
                    Me.txtFechaOCC.Text = Mid(.FEC_ENV_CUO_ACT, 1, 10) 'Fecha de envio de cuota actualizada
                    'Me.TextFechaAjuste.Text = Format(.FEC_ENV_CUO_ACT, "dd/MM/yyyy")
                End If

                Me.txtCostoFinanciamiento.Text = .COS_FIN_ACT 'Costo de financiamiento inicial
                Me.txtNroDocReferencia.Text = .DOC_REF_ACT 'Numero de docuemnto referencia
                Me.txtNroCasoClarify.Text = .NUM_CLARIFY ' Numero de caso CLARIFY
                Me.TxtObs.Text = .OBS 'Observaciones al financiamiento
                Me.txtEtapa.Text = .ETA 'Etapa
                Me.txtEstadoEtapa.Text = .EST_ETA 'Estado de etapa
                Me.txtEstadoFinan.Text = .EST ' Estado de todo el financiamiento
                Session("EstadoEnvioCuota") = .EST_ENV_CUO 'Estado de envio de cuota para validar botones de envio de cuota
                Session("FinanciamientoActivo") = 1 'Con financiamiento
                ImgMonto.Visible = True
            End With
        End If
    End Sub

#End Region

#Region "--- Eventos ---"

    Protected Sub Evento_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Session("LOGIN") Is Nothing Then
            mensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
        Else
        If IsPostBack Then Return
        SIOP.Utils.LimpiarSessionesLocales()
        End If

        

    End Sub

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim _SSNumeroCuenta As String = Session("NumeroCuenta")

        If Session("LOGIN") Is Nothing Then
            mensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
        Else
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If IsPostBack Then
            Call Me.RecargaPagina()
        Else
            Call Me.Inicializar()
        End If
        End If

        

        

    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function ConsultarDatosCliente() As Boolean

        Dim lResult As Boolean = False
        Entidad.Clientes = New clbeCliente
        Me.Ls_Clientes = New List(Of clbeCliente)

        Negocio.Clientes = New clbcCliente

        Try
            Dim _SSNumeroCuenta As String = Session("NumeroCuenta")

            If _SSNumeroCuenta <> "" Then
                Entidad.Clientes.numeroCuenta = _SSNumeroCuenta
                StrCadParametros = "numeroCuenta = " & _SSNumeroCuenta
            Else
                Entidad.Clientes.numeroCuenta = Trim(txtCtaCliente.Text)
                StrCadParametros = "numeroCuenta = " & txtCtaCliente.Text
            End If

            Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente", StrCadParametros)
            log.Info(Entidad.Clientes.cadenaLog4Net)

            Me.Ls_Clientes = Negocio.Clientes.consultarDatosCliente(Entidad.Clientes)
            PropListaCliente = Ls_Clientes


            If Entidad.Clientes.respuesta <> 0 Then
                SIOP.Utils.mensaje(Me, "No se encontraron datos del cliente")
            ElseIf String.IsNullOrEmpty(Entidad.Clientes.numeroCuenta) Then
                SIOP.Utils.mensaje(Me, "No se encontraron datos del cliente")
            Else
                lResult = True
            End If
            Return lResult

        Catch ex As Exception
            Return lResult
            SIOP.Utils.mensaje(Me, "Error General:" & ex.Message)
        End Try

    End Function

    Private Function ConsultarFinanciamiento(ByVal sCodigoCliente As Integer, ByVal sCuentaCliente As String) As Boolean
        Dim lResult As Boolean = False
        Entidad.Financiamiento = New clbeFinanciamiento
        Negocio.Financiamiento = New clbcFinanciamiento

        Dim clbeFinanciamiento As New clbeFinanciamiento
        Me.Ls_Financiamiento = New List(Of clbeFinanciamiento)


        clbeFinanciamiento.CLI_ID = sCodigoCliente
        clbeFinanciamiento.CLI_CUE = sCuentaCliente

        Try

            StrCadParametros = String.Concat("CodigoCliente=", clbeFinanciamiento.CLI_ID, "CuentaCliente=", Entidad.Financiamiento.CLI_CUE)
            clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosFinanciamiento", StrCadParametros)
            log.Info(clbeFinanciamiento.cadenaLog4Net)

            Me.Ls_Financiamiento = Negocio.Financiamiento.consultarDatosFinanciamientoActivo(clbeFinanciamiento)
            PropListaFinanciamiento = Ls_Financiamiento

            If Entidad.Financiamiento.respuesta <> 0 Then
                SIOP.Utils.mensaje(Me, Entidad.Financiamiento.msgError)

            ElseIf String.IsNullOrEmpty(Entidad.Financiamiento.FIN_ID) Then
                'SIOP.Utils.mensaje(Me, "No se encontraron datos de financiamiento")

            ElseIf Ls_Financiamiento.Count = 0 Then
                'SIOP.Utils.mensaje(Me, "No se encontraron datos de financiamiento")
            Else
                lResult = True
            End If

            Return lResult

        Catch ex As Exception

            Return False
        End Try

    End Function

    Private Function ConsultarFinanciamientoInactivo(ByVal sCodigoCliente As Integer, ByVal sCuentaCliente As String) As Boolean
        Dim lResult As Boolean = False
        Entidad.Financiamiento = New clbeFinanciamiento
        Dim clbeFinanciamiento As New clbeFinanciamiento
        Negocio.Financiamiento = New clbcFinanciamiento

        Me.Ls_Financiamiento = New List(Of clbeFinanciamiento)

        clbeFinanciamiento.CLI_ID = sCodigoCliente
        clbeFinanciamiento.CLI_CUE = sCuentaCliente

        StrCadParametros = String.Concat("CodigoCliente=", clbeFinanciamiento.CLI_ID, "CuentaCliente=", Entidad.Financiamiento.CLI_CUE)
        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosFinanciamiento", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)

        Me.Ls_Financiamiento = Negocio.Financiamiento.consultarDatosFinanciamientoInactivo(clbeFinanciamiento)
        PropListaFinanciamiento = Ls_Financiamiento

        If Entidad.Financiamiento.respuesta <> 0 Then
            SIOP.Utils.mensaje(Me, Entidad.Financiamiento.msgError)

        ElseIf String.IsNullOrEmpty(Entidad.Financiamiento.FIN_ID) Then
            'SIOP.Utils.mensaje(Me, "No se encontraron datos de financiamiento")

        ElseIf Ls_Financiamiento.Count = 0 Then
            'SIOP.Utils.mensaje(Me, "No se encontraron datos de financiamiento")
        Else
            lResult = True
        End If

        Return lResult

    End Function

    Private Function ConsultarFinanciamientoDesconectado(ByVal sCuentaCliente As String) As Boolean
        Dim lResult As Boolean = False
        Entidad.Financiamiento = New clbeFinanciamiento
        Dim clbeFinanciamiento As New clbeFinanciamiento
        Negocio.Financiamiento = New clbcFinanciamiento

        Me.Ls_Financiamiento = New List(Of clbeFinanciamiento)
        clbeFinanciamiento.CLI_CUE = sCuentaCliente

        StrCadParametros = String.Concat("CuentaCliente=", Entidad.Financiamiento.CLI_CUE)
        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultarFinanciamientoDesconectado", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)

        Me.Ls_Financiamiento = Negocio.Financiamiento.consultarDatosFinanciamientoDesconectado(clbeFinanciamiento)

        PropListaFinanciamiento = Ls_Financiamiento

        If Entidad.Financiamiento.respuesta <> 0 Then
            SIOP.Utils.mensaje(Me, Entidad.Financiamiento.msgError)

        ElseIf String.IsNullOrEmpty(Entidad.Financiamiento.FIN_ID) Then
            'SIOP.Utils.mensaje(Me, "No se encontraron datos de financiamiento")

        ElseIf Ls_Financiamiento.Count = 0 Then
            'SIOP.Utils.mensaje(Me, "No se encontraron datos de financiamiento")
        Else
            lResult = True
        End If

        Return lResult

    End Function


    Private Function ValidarDatosFinanciamiento(ByRef AreaValida As Integer) As Boolean

        Dim lResult As Boolean = False
        Dim clbeFinanciamiento As New clbeFinanciamiento
        Negocio.Financiamiento = New clbcFinanciamiento
        Dim EstadoFinan As String = Nothing
        Dim EstadoCuenta As String = Nothing
        Dim Etapa As String = Nothing
        Dim EstadoEtapa As String = Nothing


        Me.Ls_Financiamiento = New List(Of clbeFinanciamiento)
        clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
        clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text
        clbeFinanciamiento.CLI_NOM = Me.txtRazonSocial.Text

        'If Me.txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO Then 'activo
        If Me.hddEstCuenta.Value.ToUpper = codEstadoACTIVO Then 'activo
            clbeFinanciamiento.EST_CUE_ACT = 1  'Estado de la cuenta del cliente actual
        Else
            clbeFinanciamiento.EST_CUE_ACT = 0 'Estado de la cuenta del cliente actual
        End If

        clbeFinanciamiento.CIC_ACT = Me.txtCiclo.Text 'Ciclo de facturación del cliente actual


        StrCadParametros = String.Concat("CodigoCliente=", clbeFinanciamiento.CLI_ID, "CuentaCliente=", Entidad.Financiamiento.CLI_CUE, "NombreCliente=", Entidad.Financiamiento.CLI_NOM, "EstadoCliente=", Entidad.Financiamiento.EST_CUE_ACT, "CicloCliente", Entidad.Financiamiento.CIC_ACT)
        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosFinanciamiento", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)

        Me.Ls_Financiamiento = Negocio.Financiamiento.consultarDatosFinanciamientoCompara(clbeFinanciamiento)
        PropListaFinanciamiento = Ls_Financiamiento


        If Ls_Financiamiento.Count <> 0 Then

            If AreaValida = 1 Then 'Valida Datos del cliente cabecera

                With Ls_Financiamiento.First
                    HiddenCuenta.Value = .CLI_CUE
                    If Me.txtCtaCliente.Text <> .CLI_CUE Then  'numero de cuenta dle cliente
                        lResult = True
                    End If

                    HiddenNombre.Value = .CLI_NOM.ToUpper
                    If Me.txtRazonSocial.Text.ToUpper <> .CLI_NOM.ToUpper Then 'Tipo de cliente
                        lResult = True
                    End If

                    HiddenCiclo.Value = .CIC_ACT
                    If Me.txtCiclo.Text <> .CIC_ACT Then 'Ciclo de Facturación
                        lResult = True
                    End If


                    If .EST_CUE_ACT = 1 Then
                        EstadoCuenta = codEstadoACTIVO
                    Else
                        EstadoCuenta = codEstadoDESACTIVO
                    End If

                    'Me.hddEstCuenta.Value = EstadoCuenta
                    ''If Me.txtEstadoCuenta.Text.ToUpper <> EstadoCuenta Then 'estado de la cuenta actual activo 0 desactivo
                    'If Me.hddEstCuenta.Value.ToUpper <> EstadoCuenta Then 'estado de la cuenta actual activo 0 desactivo
                    '    lResult = True
                    'End If


                    'Me.hddEstCuenta.Value = EstadoCuenta
                    'If Me.txtEstadoCuenta.Text.ToUpper <> EstadoCuenta Then 'estado de la cuenta actual activo 0 desactivo
                    If Me.hddEstCuenta.Value.ToUpper <> EstadoCuenta Then 'estado de la cuenta actual activo 0 desactivo
                        lResult = True
                        Me.hddEstCuenta.Value = EstadoCuenta
                    End If

                    Me.hddNumLinea.Value = Consulta_Existe_Lineas()
                    'If (Me.hddNumLinea.Value = 0 And Me.txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO) Or Me.hddNumLinea.Value = -2 Then 'And Me.hddNumLinea.Value = 0 Then 'Numero de  lineas desactivas
                    If (Me.hddNumLinea.Value = 0 And Me.hddEstCuenta.Value.ToUpper = codEstadoACTIVO) Or Me.hddNumLinea.Value = -2 Then 'And Me.hddNumLinea.Value = 0 Then 'Numero de  lineas desactivas
                        EstadoCuenta = codEstadoDESACTIVO
                    Else
                        EstadoCuenta = codEstadoACTIVO
                    End If

                End With

            Else 'Valida Datos del financiamiento detalle

                With Ls_Financiamiento.First
                    If Convert.ToDecimal(Me.txtMontoFinanciado.Text) <> .MON_FIN_ACT Then
                        lResult = True
                    End If

                    If Me.txtTotalCuotas.Text <> .CUO_PRO_ACT Then
                        lResult = True
                    End If


                    If Me.txtNroCuotaDesbloqueo.Text <> .CUO_DES_ACT Then
                        lResult = True
                    End If


                    If IsDBNull(.FEC_ENV_CUO_ACT) = True Then
                        If Me.txtFechaOCC.Text <> .FEC_ENV_CUO_ACT Then
                            lResult = True
                        End If
                    End If

                    If Me.txtCostoFinanciamiento.Text <> .COS_FIN_ACT Then
                        lResult = True
                    End If

                    If Me.txtNroDocReferencia.Text <> .DOC_REF_ACT Then
                        lResult = True
                    End If

                    If Me.txtNroCasoClarify.Text <> .NUM_CLARIFY Then
                        lResult = True
                    End If

                    If .ETA = 1 Then
                        Etapa = codEtapaREGISTRO
                    ElseIf .ETA = 2 Then
                        Etapa = codEtapaBLOQUEO
                    ElseIf .ETA = 3 Then
                        Etapa = codEtapaSINBLOQUEO
                    ElseIf .ETA = 4 Then
                        Etapa = codEtapaENVIOCUOTA
                    ElseIf .ETA = 5 Then
                        Etapa = codEtapaCIERRE
                    End If

                    If Me.txtEtapa.Text.ToUpper <> Etapa Then
                        lResult = True
                    End If

                    If .EST_ETA = 1 Then
                        EstadoEtapa = codEstadoOK
                    ElseIf .EST_ETA = 2 Then
                        EstadoEtapa = codEstadoERROR
                    ElseIf .EST_ETA = 3 Then
                        EstadoEtapa = codEstadoEJECUTADO
                    ElseIf .EST_ETA = 4 Then
                        EstadoEtapa = codEstadoPENDIENTE
                    End If

                    If Me.txtEstadoEtapa.Text.ToUpper <> EstadoEtapa Then
                        lResult = True
                    End If

                    If .EST = 1 Then
                        EstadoFinan = "VIGENTE" ' "ACTIVO"
                    ElseIf .EST = 0 Then
                        EstadoFinan = "NO VIGENTE" '"INACTIVO"
                    End If

                    If Me.txtEstadoFinan.Text.ToUpper <> EstadoFinan Then 'estado de la cuenta actual activo 0 desactivo
                        lResult = True
                    End If
                End With
            End If

        End If

        If lResult = True Then
            Me.hddComparaDatos.Value = "1" 'Diferentes
        Else
            Me.hddComparaDatos.Value = "0" 'Iguales
        End If

        Return lResult

    End Function

    Private Function ValidarDatosAjuste(ByRef strMontoAjuste As String, ByRef strNumDocumento As String) As Boolean

        Dim lResult As Boolean = False
        Dim clbeAjusteMasivo = New clbeAjusteMasivo
        Dim clbcAjusteMasivo = New clbcAjusteMasivo

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento

        Dim Fecharegistro As Date
        Dim FechaRefe As Date

        Dim strvalorComa As Integer
        Dim strvalorpunto As Integer

        clbeAjusteMasivo.CodCli = Me.txtCustomerID.Text
        
        Fecharegistro = Me.txtFechaRegistro.Text
        FechaRefe = Me.txtFechaRegistro.Text


        clbeAjusteMasivo.FecRegis = Format(Fecharegistro, "yyyyMMdd")
        clbeAjusteMasivo.FecRefer = Format(Fecharegistro, "yyyyMMdd")

        'clbeAjusteMasivo.FecRegis2 = Format(Fecharegistro, "dd/MM/yyyy")
        'clbeAjusteMasivo.FecRefer2 = Format(FechaRefe, "dd/MM/yyyy")


        clbeAjusteMasivo.Comentar = "Prog. Financ. Deuda CI + " + Me.txtTotalCuotas.Text + " Cuotas"

        '*****************************************************************
        'Obtiene el numero de cuenta contable configurada en la base de datos
        clbeFinanciamiento = clbcFinanciamiento.Obtener_Par_NroCuenta(clbeFinanciamiento)
        If clbeFinanciamiento.respuesta = 0 And clbeFinanciamiento.NUM_CTA <> 0 Then
            clbeAjusteMasivo.CtaCtble = Trim(clbeFinanciamiento.NUM_CTA) '"1090107991"
        Else
            clbeAjusteMasivo.CtaCtble = -1
            lResult = False
            HiddenCodError.Value = ""
            HiddenMsgError.Value = "No existe número de cuenta contable verificar...!"
            GoTo salir
        End If
        '*****************************************************************
        clbeAjusteMasivo.NroRef = "Financiamiento de Deuda"

        strvalorComa = strNumDocumento.IndexOf(",")
        strvalorpunto = strNumDocumento.IndexOf(".")

        If strvalorComa <> -1 Then '-1 no existe valor
            clbeAjusteMasivo.NumDoc = 0
            GoTo seguir
        End If


        If strvalorpunto <> -1 Then
            clbeAjusteMasivo.NumDoc = 0
            GoTo seguir
        End If

        If IsNumeric(Trim(strNumDocumento)) = True Then
            clbeAjusteMasivo.NumDoc = Trim(strNumDocumento)
        Else
            clbeAjusteMasivo.NumDoc = 0
        End If

seguir:

        Dim NewMonto As String
        NewMonto = strMontoAjuste '.Replace(".", ",")
        clbeAjusteMasivo.Cantidad = NewMonto
        clbeAjusteMasivo.Usuario = ConfigurationManager.AppSettings("usrAjusteBSCS") '"USRBATCH"

        StrCadParametros = String.Concat("CodigoCliente=", clbeAjusteMasivo.CodCli, "FechaRegistro=", clbeAjusteMasivo.FecRegis, _
                                         ",FechaReferencia=", clbeAjusteMasivo.FecRefer, _
                                         ",Comentario    =", clbeAjusteMasivo.Comentar, _
                                         ",CuentaContable=", clbeAjusteMasivo.CtaCtble, _
                                         ",Usuario       =", clbeAjusteMasivo.Usuario, _
                                         ",NroRef        =", clbeAjusteMasivo.NroRef, _
                                         ",NroFactura    =", clbeAjusteMasivo.NumDoc, _
                                         ",MontoFinanciamiento=", clbeAjusteMasivo.Cantidad)

        StrCadParametros_audt = String.Concat("IDFinanciamento=", Session("_$FlagModificacion"), _
                                                ",IDCliente=", clbeAjusteMasivo.CodCli, _
                                                ",MontoFinan=", clbeAjusteMasivo.Cantidad, _
                                                ",FecRef=", clbeAjusteMasivo.FecRefer, _
                                                ",NroRef=", clbeAjusteMasivo.NroRef)

        clbeAjusteMasivo.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("InsertaAjusteMasivo", StrCadParametros)
        log.Info(clbeAjusteMasivo.cadenaLog4Net)

        clbeAjusteMasivo = clbcAjusteMasivo.insert_ajuste(clbeAjusteMasivo)
        'clbeAjusteMasivo = clbcAjusteMasivo.insert_ajuste_msg(clbeAjusteMasivo)
        'clbeAjusteMasivo = clbcAjusteMasivo.insert_ajuste_msg_fin(clbeAjusteMasivo)

        SIOP.Utils.WebRegistrarAuditoria("AuditFinanGenNuevo", String.Concat("Se genero ajuste por financiamiento : ", StrCadParametros_audt))

        If clbeAjusteMasivo.respuesta < 0 Then

            lResult = False
            Me.hddAjuste.Value = 2 'Ajuste error
            HiddenCodError.Value = clbeAjusteMasivo.respuesta 'codigo de mensaje
            HiddenMsgError.Value = clbeAjusteMasivo.MsgError 'texto mensaje
        Else
            lResult = True
            Me.hddAjuste.Value = 1 'Ajuste ok
            HiddenCodError.Value = ""
            HiddenMsgError.Value = ""
        End If

Salir:
        Return lResult
    End Function


    Private Function ValidarDatosAjusteDesactivo(ByRef strMontoAjuste As String, ByRef intNumDocumento As Integer, ByRef IntItem As Integer, FechaPago As Date) As Boolean

        Dim lResult As Boolean = False
        Dim clbeAjusteMasivo = New clbeAjusteMasivo
        Dim clbcAjusteMasivo = New clbcAjusteMasivo

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim fechaRegistro As Date

        clbeAjusteMasivo.CodCli = Me.txtCustomerID.Text

        fechaRegistro = Me.txtFechaRegistro.Text

        clbeAjusteMasivo.FecRegis = Format(fechaRegistro, "yyyyMMdd")
        clbeAjusteMasivo.FecRefer = Format(FechaPago, "yyyyMMdd")

        'clbeAjusteMasivo.FecRegis = Me.txtFechaRegistro.Text
        'clbeAjusteMasivo.FecRefer = Me.txtFechaRegistro.Text

        Select Case IntItem
            Case 0
                clbeAjusteMasivo.Comentar = " Costo de Financiamiento"
            Case 1, 3
                clbeAjusteMasivo.Comentar = IntItem & "ra" & "  Cuota de Financiamiento "
            Case 2
                clbeAjusteMasivo.Comentar = IntItem & "da" & "  Cuota de Financiamiento "
            Case 4, 5, 6
                clbeAjusteMasivo.Comentar = IntItem & "ta" & "  Cuota de Financiamiento "
            Case 7
                clbeAjusteMasivo.Comentar = IntItem & "ma" & "  Cuota de Financiamiento "
            Case 10
                clbeAjusteMasivo.Comentar = IntItem & "ma" & "  Cuota de Financiamiento "
            Case 8, 9, 11, 12
                clbeAjusteMasivo.Comentar = IntItem & "va" & "  Cuota de Financiamiento "
            Case Else
                clbeAjusteMasivo.Comentar = IntItem & "va" & "  Cuota de Financiamiento "
        End Select

        '*****************************************************************
        'Obtiene el numero de cuenta contable configurada en la base de datos
        clbeFinanciamiento = clbcFinanciamiento.Obtener_Par_NroCuenta(clbeFinanciamiento)
        If clbeFinanciamiento.respuesta = 0 And clbeFinanciamiento.NUM_CTA <> 0 Then
            clbeAjusteMasivo.CtaCtble = Trim(clbeFinanciamiento.NUM_CTA) '"1090107991"
        Else
            clbeAjusteMasivo.CtaCtble = -1
            lResult = False
            HiddenCodError.Value = ""
            HiddenMsgError.Value = "No existe número de cuenta contable verificar...!"
            GoTo salir
        End If
        '*****************************************************************

        clbeAjusteMasivo.NroRef = "Financiamiento de Deuda"
        clbeAjusteMasivo.NumDoc = 0
        Dim NewMonto As String

        NewMonto = strMontoAjuste '.Replace(".", ",")
        clbeAjusteMasivo.Cantidad = "-" & NewMonto

        clbeAjusteMasivo.Usuario = ConfigurationManager.AppSettings("usrAjusteBSCS") '"USRBATCH"

        StrCadParametros = String.Concat("CodigoCliente=", clbeAjusteMasivo.CodCli, "FechaRegistro=", clbeAjusteMasivo.FecRegis, _
                                         ",FechaReferencia=", clbeAjusteMasivo.FecRefer, _
                                         ",Comentario    =", clbeAjusteMasivo.Comentar, _
                                         ",CuentaContable=", clbeAjusteMasivo.CtaCtble, _
                                         ",Usuario       =", clbeAjusteMasivo.Usuario, _
                                         ",NroRef        =", clbeAjusteMasivo.NroRef, _
                                         ",NroFactura    =", clbeAjusteMasivo.NumDoc, _
                                         ",MontoFinanciamiento=", clbeAjusteMasivo.Cantidad)

        StrCadParametros_audt = String.Concat("IDFinanciamento=", Session("_$FlagModificacion"), _
                                                ",IDCliente=", clbeAjusteMasivo.CodCli, _
                                                ",MontoFinan=", clbeAjusteMasivo.Cantidad, _
                                                ",FecRef=", clbeAjusteMasivo.FecRefer, _
                                                ",DocRef=", clbeAjusteMasivo.NroRef)

        clbeAjusteMasivo.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("InsertaAjusteMasivo", StrCadParametros)
        log.Info(clbeAjusteMasivo.cadenaLog4Net)

        clbeAjusteMasivo = clbcAjusteMasivo.insert_ajuste(clbeAjusteMasivo)
        'clbeAjusteMasivo = clbcAjusteMasivo.insert_ajuste_msg(clbeAjusteMasivo)
        SIOP.Utils.WebRegistrarAuditoria("AuditFinanEnvioCuota", String.Concat("Se genero ajuste por financiamiento : ", StrCadParametros_audt))


        If clbeAjusteMasivo.respuesta < 0 Then


            lResult = False
            HiddenCodError.Value = clbeAjusteMasivo.respuesta 'codigo de mensaje
            HiddenMsgError.Value = clbeAjusteMasivo.MsgError 'texto mensaje
        Else
            lResult = True
            HiddenCodError.Value = ""
            HiddenMsgError.Value = ""
        End If
Salir:
        Return lResult
    End Function

    Private Function ValidarDatosBloqueo() As Boolean

        Dim lResult As Boolean = False
        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento

        clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
        clbeFinanciamiento.TICKLER = "BLOQ_FIN"
        clbeFinanciamiento.usuario = Session("LOGIN")

        StrCadParametros = String.Concat("IDFinanciamento=", clbeFinanciamiento.FIN_ID, ",IDCliente=", clbeFinanciamiento.CLI_ID, ",Tickler=", clbeFinanciamiento.TICKLER, ",Usr=", clbeFinanciamiento.usuario)

        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaEstadoBloqueo", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)

        clbeFinanciamiento = clbcFinanciamiento.consultarEstadoBloqueo(clbeFinanciamiento)

        SIOP.Utils.WebRegistrarAuditoria("AuditFinanGenNuevo", String.Concat("Se genero bloqueo por financiamiento : ", StrCadParametros))


        If clbeFinanciamiento.respuesta = 1 Then 'ok=1, Error=-1
            lResult = True
        Else
            lResult = False

            If clbeFinanciamiento.respuesta = -1 Then
                HiddenCodError.Value = clbeFinanciamiento.respuesta 'codigo de mensaje
                HiddenMsgError.Value = "Bloqueo incompleto" 'texto mensaje
            ElseIf clbeFinanciamiento.respuesta = 0 Then
                HiddenCodError.Value = clbeFinanciamiento.respuesta 'codigo de mensaje
                HiddenMsgError.Value = "Información invalida" 'texto mensaje
            End If

        End If

        Return lResult

    End Function


    Private Function ValidarDatosReBloqueo() As Boolean 'Intento de bloque de cuentas incompletas

        Dim lResult As Boolean = False
        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento

        clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
        clbeFinanciamiento.usuario = Session("LOGIN")

        StrCadParametros = String.Concat("CodigoCuenta=", clbeFinanciamiento.CLI_ID, "Usuario=", clbeFinanciamiento.usuario)

        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("consultarCuentasIncompletasBloqueo", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)

        clbeFinanciamiento = clbcFinanciamiento.consultarCuentasIncompletasBloqueo(clbeFinanciamiento)

        If clbeFinanciamiento.respuesta = 1 Then 'ok=1, Incompleto=-1
            lResult = True
        Else
            lResult = False

            If clbeFinanciamiento.respuesta = -1 Then
                HiddenCodError.Value = clbeFinanciamiento.respuesta 'codigo de mensaje
                HiddenMsgError.Value = "Bloqueo incompleto" 'texto mensaje
            ElseIf clbeFinanciamiento.respuesta = 0 Then
                HiddenCodError.Value = clbeFinanciamiento.respuesta 'codigo de mensaje
                HiddenMsgError.Value = "Error en el proceso de Bloqueo" 'texto mensaje
            End If

        End If
        Return lResult
    End Function


    Private Function ValidarDatosDesBloqueo() As Boolean

        Dim lResult As Boolean = False
        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento

        clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
        clbeFinanciamiento.TICKLER = "BLOQ_FIN"
        clbeFinanciamiento.usuario = Session("LOGIN")

        StrCadParametros = String.Concat("IDFinanciamento=", clbeFinanciamiento.FIN_ID, ",IDCliente=", clbeFinanciamiento.CLI_ID, ",Tickler=", clbeFinanciamiento.TICKLER, ",Usr=", clbeFinanciamiento.usuario)

        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaEstadoDesBloqueo", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)

        clbeFinanciamiento = clbcFinanciamiento.consultarEstadoDesBloqueo(clbeFinanciamiento)

        SIOP.Utils.WebRegistrarAuditoria("AuditFinanDesbloqueo", String.Concat("Se realizo el desbloqueo de financiamiento : ", StrCadParametros))


        If clbeFinanciamiento.respuesta = 1 Then
            lResult = True
        Else
            lResult = False
        End If

        Return lResult

    End Function

    Private Function ValidarEnvioCuotasOCC() As Boolean

        Dim lResult As Boolean = False
        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim fecha As Date
        Dim Monto As String
        Dim NewMonto As String
        fecha = Convert.ToDateTime((Me.txtFechaOCC.Text))

        If Convert.ToDecimal(Me.txtCostoFinanciamiento.Text) >= 0 Or Me.txtCostoFinanciamiento.Text = "0.00" Then
            '*****************************************************************
            clbeFinanciamiento.TIP_PRO = 1 'Codigo de financiamiento 84
            clbeFinanciamiento = clbcFinanciamiento.Obtiene_Par_Tipo_OCC(clbeFinanciamiento)

            If clbeFinanciamiento.respuesta = 0 And clbeFinanciamiento.COD_OCC <> 0 Then
                clbeFinanciamiento.COD_OCC = RTrim(clbeFinanciamiento.COD_OCC)
                clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
                clbeFinanciamiento.FEC_ENV_CUO_ACT2 = Format(fecha, "yyyyMMdd")
                'clbeFinanciamiento.OPC_ESTADO = 4 ' numero mayor que 2 que indica sera recursivo
                clbeFinanciamiento.OPC_ESTADO = Me.txtTotalCuotas.Text ' numero mayor que 2 que indica sera recursivo
                clbeFinanciamiento.CUO_CAN_ACT = Me.txtTotalCuotas.Text

                'Monto = Me.txtMontoFinanciado.Text
                Monto = Me.txtValorCuota.Text
                NewMonto = Monto '.Replace(".", ",")
                clbeFinanciamiento.MON_FIN_INI2 = NewMonto


                clbeFinanciamiento.OBS = "(Solicitud N°" + Me.txtNroCasoClarify.Text + ")"

                StrCadParametros = String.Concat("CodigoCliente=", clbeFinanciamiento.CLI_ID, _
                                                 ",FechaCuota   =", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                                 ",NumeroCuotas =", clbeFinanciamiento.CUO_CAN_ACT, _
                                                 ",MontoInicial =", clbeFinanciamiento.MON_FIN_INI2, _
                                                 ",CodOcc       =", clbeFinanciamiento.COD_OCC, _
                                                 ",Comentario   =", clbeFinanciamiento.OBS)

                StrCadParametros_audt = String.Concat("IDFinanciamento=", clbeFinanciamiento.FIN_ID, _
                                                 ",IDCliente=", clbeFinanciamiento.CLI_ID, _
                                                 ",FecCuota=", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                                 ",NroCuotas=", clbeFinanciamiento.CUO_CAN_ACT, _
                                                 ",MontoIni=", clbeFinanciamiento.MON_FIN_INI2)

                clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaEnviosOCC", StrCadParametros)
                log.Info(clbeFinanciamiento.cadenaLog4Net)
                clbeFinanciamiento = clbcFinanciamiento.consultarEstadoOCC(clbeFinanciamiento)

                SIOP.Utils.WebRegistrarAuditoria("AuditFinanEnvioCuota", String.Concat("Se realizo el envio de cuotas : ", StrCadParametros_audt))

                If clbeFinanciamiento.respuesta = 0 Then
                    lResult = True
                Else
                    'MsgScript = "Error al intentar realizar el Bloqueo por Financiamiento de las línea  \nCuenta:" + Me.txtCustomerID.Text + ",\nCódigo Error: " + clbeFinanciamiento.Codmsg + ",\nMensaje Error: " + clbeFinanciamiento.msgError

                    Select Case clbeFinanciamiento.respuesta
                        Case -1 ' Cliente No Existe.
                            MsgScript = "Error cliente no existe.  \nCuenta:" + Me.txtCustomerID.Text

                        Case -2 'OCC no existe para la fecha de registro.'; 
                            MsgScript = "Error OCC no existe para la fecha de registro.  \nCuenta:" + Me.txtCustomerID.Text

                        Case -3 'No se pudo insertar la OCC en la tabla fees.
                            MsgScript = "Error No se pudo insertar la OCC en la tabla fees.  \nCuenta:" + Me.txtCustomerID.Text

                        Case -4
                            MsgScript = "Error al envíar las cuotas de financiamiento  Verificar...  \nCuenta:" + Me.txtCustomerID.Text

                        Case -9
                            MsgScript = "Error al envíar las cuotas de financiamiento Verificar...  \nCuenta:" + Me.txtCustomerID.Text

                        Case Else

                            MsgScript = "Error al envíar las cuotas de financiamiento-Aplicación  \nCuenta:" + Me.txtCustomerID.Text
                    End Select

                    ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                    lResult = False
                    GoTo salir
                End If

            Else
                clbeFinanciamiento.COD_OCC = -1
                lResult = False
                MsgScript = "Error al envíar las cuotas de financiamiento  \nCuenta:" + Me.txtCustomerID.Text + " Verificar codigo de financiamiento"
                ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)

                GoTo salir
            End If
            '*****************************************************************
        End If
salir:
        Return lResult

    End Function

    Private Function ValidarEnvioCostoFinan() As Boolean

        Dim lResult As Boolean = False
        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim fecha As Date
        Dim Monto As String
        Dim NewMonto As String
        fecha = Convert.ToDateTime((Me.txtFechaOCC.Text))


        clbeFinanciamiento.TIP_PRO = 2 'Costo de financiamiento 1143
        clbeFinanciamiento = clbcFinanciamiento.Obtiene_Par_Tipo_OCC(clbeFinanciamiento)

        If clbeFinanciamiento.respuesta = 0 And clbeFinanciamiento.COD_OCC <> 0 Then
            clbeFinanciamiento.COD_OCC = RTrim(clbeFinanciamiento.COD_OCC)
        Else
            clbeFinanciamiento.COD_OCC = -1
            lResult = False
            MsgScript = "Error al intentar realizar el Bloqueo por Financiamiento \n de las líneas de la Cuenta:" + Me.txtCustomerID.Text + ", Código Error: " + clbeFinanciamiento.Codmsg + ", Mensaje Error: " + clbeFinanciamiento.msgError
            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
            GoTo salir
        End If
        '*****************************************************************

        clbeFinanciamiento.COD_OCC = RTrim(clbeFinanciamiento.COD_OCC)
        clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
        clbeFinanciamiento.FEC_ENV_CUO_ACT2 = Format(fecha, "yyyyMMdd")
        clbeFinanciamiento.OPC_ESTADO = 0 ' numero entre (0,1) indica que o es recursivo
        clbeFinanciamiento.CUO_CAN_ACT = Me.txtTotalCuotas.Text

        Monto = Me.txtCostoFinanciamiento.Text
        NewMonto = Monto '.Replace(".", ",")
        clbeFinanciamiento.MON_FIN_INI2 = NewMonto

        clbeFinanciamiento.OBS = "(Solicitud N°" + Me.txtNroCasoClarify.Text + ")"

        StrCadParametros = String.Concat("CodigoCliente=", clbeFinanciamiento.CLI_ID, _
                                         "FechaCuota   =", clbeFinanciamiento.FEC_ENV_CUO_ACT, _
                                         "NumeroCuotas =", clbeFinanciamiento.CUO_CAN_ACT, _
                                         "MontoInicial =", clbeFinanciamiento.MON_FIN_INI2, _
                                         "CodOcc       =", clbeFinanciamiento.COD_OCC, _
                                         "Comentario   =", clbeFinanciamiento.OBS)

        clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("GeneraCostoPorFinanciamiento", StrCadParametros)
        log.Info(clbeFinanciamiento.cadenaLog4Net)
        clbeFinanciamiento = clbcFinanciamiento.consultarEstadoOCC(clbeFinanciamiento)

        If clbeFinanciamiento.respuesta = 0 Then
            lResult = True
        Else

            Select Case clbeFinanciamiento.respuesta
                Case -1 ' Cliente No Existe.
                    MsgScript = "Error cliente no existe.  \nCuenta:" + Me.txtCustomerID.Text

                Case -2 'OCC no existe para la fecha de registro.'; 
                    MsgScript = "Error OCC no existe para la fecha de registro.  \nCuenta:" + Me.txtCustomerID.Text

                Case -3 'No se pudo insertar la OCC en la tabla fees.
                    MsgScript = "Error No se pudo insertar la OCC en la tabla fees.  \nCuenta:" + Me.txtCustomerID.Text

                Case -4
                    MsgScript = "Error al envíar las cuotas de financiamiento  Verificar...  \nCuenta:" + Me.txtCustomerID.Text

                Case -9
                    MsgScript = "Error al envíar las cuotas de financiamiento Verificar...  \nCuenta:" + Me.txtCustomerID.Text

                Case Else

                    MsgScript = "Error al envíar las cuotas de financiamiento-Aplicación  \nCuenta:" + Me.txtCustomerID.Text
            End Select

            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)

            lResult = False
        End If

salir:
        Return lResult

    End Function


    Private Function Obtiene_CuotasPagadas(ByRef FechaCuota As DateTime, ByRef CuentaCliente As String) As Integer

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim TotPagadas As Integer = 0

        Try
            clbeFinanciamiento.CLI_ID = CInt(CuentaCliente)
            clbeFinanciamiento.FEC_REG = Me.txtFechaRegistro.Text


            StrCadParametros = String.Concat("CodigoCuenta=", clbeFinanciamiento.CLI_ID, "FechaRegistro=", clbeFinanciamiento.FEC_REG)
            clbeFinanciamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaNumeroCuotasPagadas", StrCadParametros)
            log.Info(clbeFinanciamiento.cadenaLog4Net)

            Entidad.Financiamiento = clbcFinanciamiento.Obtiene_CuotasPagadas(clbeFinanciamiento)
            If Entidad.Financiamiento.respuesta = 1 And Entidad.Financiamiento.msgError <> codEstadoOK Then
                MsgScript = Entidad.Clientes.msgError
                SIOP.Utils.mensaje(Me, MsgScript)
                Return 0
            Else
                Return Entidad.Financiamiento.CUO_CAN_ACT
            End If

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsultaNumeroCuotasPagadas", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            Return 0
        End Try

    End Function

#End Region


    Protected Sub btnGrabar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGrabar.Click


        If Session("_$FlagModificacion") <> Nothing And hddValidacion.Value <> -1 Then
            hddValidacion.Value = 3
        End If

        Select Case hddValidacion.Value
            Case -1 'nada
            Case 0 'Grabar

                If Me.txtNroCuotaDesbloqueo.Text > 0 Then 'Si el numero de cuotas es igual a 0 pasa a estado SIN BLOQUEO

                    'If txtEstadoCuenta.Text.ToUpper = codEstadoDESACTIVO Then
                    If hddEstCuenta.Value.ToUpper = codEstadoDESACTIVO Then


                        Grabar_Financiamiento_Nuevo(codEstadoOK, codEtapaREGISTRO, False, False)
                        If Session("ESTADOMEMORIA") = "A" Then

                            If ProcesoEnvioAjuste() = True Then
                                '4to paso actualizar los estados
                                Actualiza_Estados(codEstadoOK, codEtapaREGISTRO, False, True)
                            Else
                                Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, True, False)
                                ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                            End If

                            '5 Graba  los montos de ajuste
                            GrabarMontoAjuste("N")
                            Session("ESTADOMEMORIA") = "I" 'memo
                        Else

                            '************* Seccion de modifiacion*************************************
                            If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                                Actualiza_Estados(codEstadoOK, codEtapaREGISTRO, False, False)
                            Else
                                Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, False, False)
                                ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                            End If
                            '************* Seccion de modifiacion*************************************
                        End If

                    Else

                        ' caso para  todas las lineas desactivas
                        Grabar_Financiamiento_Nuevo(codEstadoOK, codEtapaREGISTRO, False, False)

                        'Dim estadoBloqueo As Boolean = True
                        'Dim estadoajuste As Boolean = True

                        '2 do Proceso de bloqueo
                        If ValidarDatosBloqueo() = True Then 'Valida Datos de bloqueo ok
                            ' estadoBloqueo = True

                            If Session("ESTADOMEMORIA") = "A" Then

                                'Caso para varios montos usando la ayuda de montos de ajustes
                                '3 ro proceso de ajuste y envio (guarda en memoriar los envio ok y con error)
                                If ProcesoEnvioAjuste() = True Then
                                    ' estadoBloqueo = True
                                    '4to paso actualizar los estados
                                    Actualiza_Estados(codEstadoOK, codEtapaBLOQUEO, True, True)
                                Else
                                    Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, True, False)
                                    ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                                End If

                                '5 Graba  los montos de ajuste
                                GrabarMontoAjuste("M")
                                Session("ESTADOMEMORIA") = "I" 'memoria Inactiva(nO SE Preguntara por la matriz si no de forma individual)
                            Else
                                'Caso para un solo monto
                                If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                                    Actualiza_Estados(codEstadoOK, codEtapaBLOQUEO, True, True)
                                Else
                                    Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, True, False)
                                    ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                                End If
                            End If
                        Else

                            Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, False, False)
                            If Session("ESTADOMEMORIA") = "A" Then
                                GrabarMontoAjuste("M")
                                Session("ESTADOMEMORIA") = "I" 'memoria Inactiva se guardo los datos
                            End If
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaBloqueo", "MensajeValidaDatosBloqueo();", True)

                        End If

                    End If

                Else
                    '1 er paso graba tabla financiamiento
                    Grabar_Financiamiento_Nuevo(codEstadoERROR, codEtapaREGISTRO, False, False)

                    If Session("ESTADOMEMORIA") = "A" Then
                        If ProcesoEnvioAjuste() = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                            Actualiza_Estados(codEstadoOK, codEtapaSINBLOQUEO, False, True) 'ESTADO, ETAPA
                        Else
                            Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, False, False)
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                        End If
                        GrabarMontoAjuste("M")
                    Else

                        If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                            Actualiza_Estados(codEstadoOK, codEtapaSINBLOQUEO, False, True)

                        Else
                            Actualiza_Estados(codEstadoERROR, codEtapaREGISTRO, False, False)
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                        End If

                    End If
                    Session("ESTADOMEMORIA") = "I" 'memoria Inactiva se guardo los datos
                End If


            Case 3 'Actualizar

                If txtEstadoFinan.Text <> codEstadoNOVIGENTE Then
                    If ValidarDatosFinanciamiento(1) = True Then 'Valida si existe datos diferentes del cliente cabecera
                        ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValida", " ValidaGrabacionDiferentes();", True)
                    Else
                        'If (Me.hddNumLinea.Value = 0 And Me.hddEstCuenta.Value.ToUpper = codEstadoACTIVO) Or Me.hddNumLinea.Value = -2 Then
                        If (Me.hddNumLinea.Value = 0) Or Me.hddNumLinea.Value = -2 Then

                            ' caso para lineas desactivas
                            If hddAjuste.Value = "1" Or hddAjuste.Value = "1" Then
                                If Me.txtEstadoEtapa.Text = codEstadoOK Then
                                    Actualiza_Financiamiento(codEstadoOK, Trim(Me.txtEtapa.Text))
                                    MsgScript = "Se actualizó el financiamiento"
                                    SIOP.Utils.mensaje(Me, MsgScript)
                                Else
                                    If Me.txtEstadoEtapa.Text = codEstadoPENDIENTE And Me.txtEtapa.Text = codEtapaCIERRE Then
                                        'Actualiza_Financiamiento(codEstadoEJECUTADO, Trim(Me.txtEtapa.Text))
                                        Actualiza_Financiamiento(codEstadoPENDIENTE, codEtapaCIERRE)
                                        ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeCierreFinanciamiento", "MensajeValidaCierreFinanciamiento();", True)
                                    End If
                                End If

                            Else
                                ScriptManager.RegisterStartupScript(Me, [GetType](), "alertaAjuste", "mensajeValidaReintentoAjuste();", True)
                            End If

                            'End If

                        Else
                            If Me.txtNroCuotaDesbloqueo.Text > 0 Then 'Si el numero de cuotas e sigual a 0 pasa a estado SIN BLOQUEO

                                If Trim(Me.hddBloqueo.Value) <> "1" Or Trim(Me.hddAjuste.Value) <> "1" Then

                                    'If Me.txtEstadoCuenta.Text.ToUpper = codEstadoDESACTIVO Then
                                    If Me.hddEstCuenta.Value.ToUpper = codEstadoDESACTIVO Then

                                        If hddAjuste.Value = "" Or hddAjuste.Value = "2" Then
                                            ScriptManager.RegisterStartupScript(Me, [GetType](), "alertaAjuste", "mensajeValidaReintentoAjuste();", True)
                                        End If

                                    Else
                                        If hddBloqueo.Value = "" Or hddBloqueo.Value = "2" Then
                                            ScriptManager.RegisterStartupScript(Me, [GetType](), "alertaBloqueo", "mensajeValidaReintentoBloqueo();", True)
                                        Else
                                            If hddAjuste.Value = "" Or hddAjuste.Value = "2" Then
                                                ScriptManager.RegisterStartupScript(Me, [GetType](), "alertaAjuste", "mensajeValidaReintentoAjuste();", True)
                                            End If
                                        End If
                                    End If

                                Else
                                    If ValidarDatosFinanciamiento(1) = True Then 'Valida si existe datos diferentes del cliente cabecera
                                        ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValida", " ValidaGrabacionDiferentes();", True)
                                    Else
                                        Actualiza_Financiamiento(codEstadoOK, codEtapaBLOQUEO) 'ESTADO , ETAPA
                                        'Actualiza_EnvioCuotas(codEstadoOK)
                                        'caso para actullizar fecha de envio
                                        If Session("EstadoEnvio") = 1 Then
                                            Actualiza_EnvioCuotasFecha(codEstadoOK)
                                        End If

                                        MsgScript = "Se actualizó el financiamiento"
                                        SIOP.Utils.mensaje(Me, MsgScript)

                                    End If

                                End If
                            Else

                                If hddBloqueo.Value = "1" Or hddAjuste.Value = "1" Then
                                    If Me.txtEstadoEtapa.Text = codEstadoOK Then
                                        Actualiza_Financiamiento(codEstadoOK, Trim(Me.txtEtapa.Text))
                                        MsgScript = "Se actualizó el financiamiento"
                                        SIOP.Utils.mensaje(Me, MsgScript)

                                    End If

                                    If Me.txtEstadoEtapa.Text = codEstadoERROR Then
                                        Actualiza_Financiamiento(codEstadoERROR, Trim(Me.txtEtapa.Text))
                                        MsgScript = "Se actualizó el financiamiento"
                                        SIOP.Utils.mensaje(Me, MsgScript)

                                    End If

                                    If Me.txtEstadoEtapa.Text = codEstadoEJECUTADO Then
                                        Actualiza_Financiamiento(codEstadoEJECUTADO, Trim(Me.txtEtapa.Text))
                                        MsgScript = "Se actualizó el financiamiento"
                                        SIOP.Utils.mensaje(Me, MsgScript)

                                    End If

                                    'Proceso de cierre para finalizar el proceso
                                    If Me.txtEstadoEtapa.Text = codEstadoPENDIENTE And Me.txtEtapa.Text = codEtapaCIERRE Then
                                        'Actualiza_Financiamiento(codEstadoEJECUTADO, Trim(Me.txtEtapa.Text))
                                        ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeCierreFinanciamiento", "MensajeValidaCierreFinanciamiento();", True)
                                    End If

                                Else

                                    If hddBloqueo.Value = "1" And txtEtapa.Text = codEtapaBLOQUEO Then
                                        'Caso que quiera regresar de bloqueo a sin bloqueo
                                        If Session("ESTADOMEMORIA") = "A" Then
                                            If ProcesoEnvioAjuste() = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                                                Actualiza_Financiamiento(codEstadoOK, codEtapaSINBLOQUEO) 'ESTADO, ETAPA
                                            Else
                                                Actualiza_Financiamiento(codEstadoERROR, codEtapaBLOQUEO)
                                                'ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                                            End If
                                            ModificaMontoAjuste()
                                            Session("ESTADOMEMORIA") = "I"

                                        Else

                                            If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then
                                                Actualiza_Financiamiento(codEstadoOK, codEtapaSINBLOQUEO) 'ESTADO, ETAPA

                                            Else
                                                Actualiza_Financiamiento(codEstadoERROR, codEtapaBLOQUEO)
                                                'ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                                            End If

                                        End If
                                    Else

                                        If Session("ESTADOMEMORIA") = "A" Then

                                            If ProcesoEnvioAjuste() = True Then 'Valida e inserta en nuevo financiamiento con BSCS
                                                Actualiza_Financiamiento(codEstadoOK, codEtapaSINBLOQUEO) 'ESTADO, ETAPA

                                            Else
                                                Actualiza_Financiamiento(codEstadoERROR, codEtapaREGISTRO)
                                                ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                                            End If

                                            ModificaMontoAjuste()
                                            Session("ESTADOMEMORIA") = "I"

                                        Else
                                            If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = True Then
                                                Actualiza_Financiamiento(codEstadoOK, codEtapaSINBLOQUEO) 'ESTADO, ETAPA

                                            Else
                                                Actualiza_Financiamiento(codEstadoERROR, codEtapaREGISTRO)
                                                ScriptManager.RegisterStartupScript(Me, [GetType](), "mensajeValidaAjuste", "MensajeValidacionAjuste();", True)
                                            End If

                                        End If
                                    End If
                                End If

                            End If
                        End If
                    End If
                End If

        End Select

    End Sub

    Protected Sub btnEnvio_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnEnvio.Click
        Dim v_Costo As Decimal = 0

        If Me.txtCostoFinanciamiento.Text = "" Then
            MsgScript = "Ingrese costo de financiamiento"
            SIOP.Utils.mensaje(Me, MsgScript)
            Exit Sub
        End If


        'If txtEstadoCuenta.Text <> codEstadoDESACTIVO Then
        If hddEstCuenta.Value.ToUpper <> codEstadoDESACTIVO Then
            If hddAjuste.Value <> "1" And txtEstadoEtapa.Text <> codEstadoOK Then
                MsgScript = "No se puede realizar el envio de cuotas, primero realice el ajuste"
                SIOP.Utils.mensaje(Me, MsgScript)
                Exit Sub
            End If
        End If


        If txtEstadoEtapa.Text = codEstadoERROR Then
            MsgScript = "No se puede realizar el envio de cuotas, primero realice el ajuste"
            SIOP.Utils.mensaje(Me, MsgScript)
            Exit Sub
        End If


        If ValidarDatosFinanciamiento(2) = False Then ' valida los cambiso en el detalle de financiamiento / si no hay cambios
            If Me.txtFechaOCC.Text = "" Then
                Me.txtFechaOCC.Text = Date.Now.Date
            End If

            If (Me.txtFechaOCC.Text <> Date.Now.Date) Then
                MsgScript = "La Fecha de Envío de las Cuotas no puede ser \ndistinta a la fecha actual"
                ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                Exit Sub
            Else

                'If txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO And Me.hddNumLinea.Value > 0 Then
                If hddEstCuenta.Value.ToUpper = codEstadoACTIVO And Me.hddNumLinea.Value > 0 Then
                If ValidarEnvioCostoFinan() = False Then
                    MsgScript = "Error al generar el costo por financiamiento verificar..!"
                    ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                    Exit Sub
                    Else
                    If ValidarEnvioCuotasOCC() = True Then 'Envio de cuotas para cuentas activas
                        Actualiza_EnvioCuotas(codEstadoOK)
                        MsgScript = "Se realizó el envío de cuotas de financiamiento con éxito"
                        ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                        Session("EstadoEnvio") = 1
                        btnEnvio.Enabled = False
                    Else
                        Actualiza_EnvioCuotas(codEstadoERROR)
                    End If
                    End If
                Else

                    If Consulta_Existe_Monto() = True Then

                        If ProcesoEnvioAjusteDesactivo() = True Then 'Ajustes para cuentas Desactivas
                            Session("EstadoEnvio") = 1
                            Actualiza_Financiamiento(codEstadoPENDIENTE, codEtapaCIERRE, "Se envio cuotas de financiamiento", "AuditFinanEnvioCuota")
                            Actualiza_EnvioCuotas(codEstadoOK)
                            ModificaMontoAjuste()
                            MsgScript = "Se realizó el envío de cuotas de financiamiento con éxito"
                            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                            'Session("EstadoEnvio") = 1
                            btnEnvio.Enabled = False
                        Else
                            Actualiza_Financiamiento(codEstadoERROR, codEtapaCIERRE, "Se envio cuotas de financiamiento", "AuditFinanEnvioCuota")
                            ModificaMontoAjuste()
                            MsgScript = "Error al enviar el ajuste \n\nCuenta:" + txtCtaCliente.Text + "\nCodigo:" + HiddenCodError.Value + "\nMensaje:" + HiddenMsgError.Value
                            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                        End If

                    Else 'Ajuste para un unico monto

                        If ProcesoEnvioAjusteDesactivo() = True Then
                            Session("EstadoEnvio") = 1
                            Actualiza_Financiamiento(codEstadoPENDIENTE, codEtapaCIERRE, "Se envio cuotas de financiamiento", "AuditFinanEnvioCuota") 'ESTADO, ETAPA
                            'Modifico jxx
                            Actualiza_EnvioCuotas(codEstadoOK)
                            MsgScript = "Se realizó el envío de cuotas de financiamiento con éxito"
                            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                            'Session("EstadoEnvio") = 1
                            btnEnvio.Enabled = False
                        Else
                            Actualiza_Financiamiento(codEstadoERROR, codEtapaCIERRE, "Se envio cuotas de financiamiento", "AuditFinanEnvioCuota")
                            'Modifico jxx
                            Actualiza_EnvioCuotas(codEstadoERROR)
                            MsgScript = "Error al enviar el ajuste \n\nCuenta:" + txtCtaCliente.Text + "\nCodigo:" + HiddenCodError.Value + "\nMensaje:" + HiddenMsgError.Value
                            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
                        End If

                    End If

                End If
            End If

        Else
            MsgScript = "Debe grabar la información actualizada \n antes de ejecutar el Envío de Cuotas"
            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)
        End If

    End Sub

    Protected Sub btnDesbloquear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDesbloquear.Click
        Dim TotalCuotasPagadas As Integer = 0
        TotalCuotasPagadas = Obtiene_CuotasPagadas(Me.txtFechaRegistro.Text, Me.txtCustomerID.Text)
        Me.txtNroCuotaPagada.Text = TotalCuotasPagadas

        If ValidarDatosFinanciamiento(2) = False Then 'valida los cambios en el detalle de financiamiento / si no hay cambios
            'consulta a base de datos BSCS Total de cuotas pagadas
            If Me.txtNroCuotaPagada.Text >= Me.txtNroCuotaDesbloqueo.Text Then
                If ValidarDatosDesBloqueo() = True Then
                    Actualiza_DatosDesbloqueo(codEtapaSINBLOQUEO, codEstadoEJECUTADO)
                    Me.btnDesbloquear.Enabled = False
                    Me.upnlBotonera.UpdateMode = UpdatePanelUpdateMode.Always
                Else
                    Actualiza_DatosDesbloqueo(codEtapaSINBLOQUEO, codEstadoERROR)
                End If
            Else ' si hay cambios detalle de financiamiento
                MsgScript = "ATENCIÓN: El Nro. de Cuota de Desbloqueo es superior al Nro. de Cuotas Pagadas. Actualice el valor del  Nro. de Cuota de Desbloqueo para poder ejecutar la transacción de Desbloqueo"
                SIOP.Utils.mensaje(Me, MsgScript)
            End If
        Else
            MsgScript = "Debe grabar la información actualizada antes de ejecutar el Desbloqueo"
            SIOP.Utils.mensaje(Me, MsgScript)
        End If

    End Sub

    Protected Sub ImageButton1_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImgTotCuotas.Click
        Dim TotalCuotasPagadas As Integer = 0
        TotalCuotasPagadas = Obtiene_CuotasPagadas(Me.txtFechaRegistro.Text, Me.txtCustomerID.Text)
        Me.txtNroCuotaPagada.Text = TotalCuotasPagadas
    End Sub

    Protected Sub ImgMonto_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ImgMonto.Click

        If Session("_$FlagModificacion") = Nothing Then 'Proceso nuevo
            Session("MontoAjuste") = Nothing
            Session("MatrizCuotas") = Nothing
            Session("CuentaCliente") = txtCustomerID.Text ' Me.txtCtaCliente.Text

        Else  'Proceso para modificar
            Session("IdFinanciamiento") = hddTipProceso.Value
        End If

        Session("_Cuenta") = Me.txtCtaCliente.Text
        Session("_Nombre") = Me.txtRazonSocial.Text

        ScriptManager.RegisterStartupScript(Me, [GetType](), "MontoAjuste", "MostrarAjuste();", True)
    End Sub

    Private Sub MontoAjuste()

        Dim MatrizMontoAjuste(240, 12) As String
        ReDim MatrizMontoAjuste(240, 12)

        If Session("ESTADOMEMORIA") = "A" Then
            txtMontoFinanciado.Text = Session("MontoAjuste")
            MatrizMontoAjuste = Session("MatrizCuotas")
            Session("MatrizMemoria") = MatrizMontoAjuste
            ScriptManager.RegisterStartupScript(Me, [GetType](), "MontoAjuste", "Press(event);", True)
        End If

    End Sub

    Function ProcesoEnvioAjuste() As Boolean

        Dim MatrizDatosAjuste(240, 12) As String
        ReDim MatrizDatosAjuste(240, 12)

        Dim Estado As Boolean = False
        Dim EstadoError As Boolean = True

        MatrizDatosAjuste = Session("MatrizCuotas")


        If MatrizDatosAjuste.Length > 0 Then
            For i = 0 To 12

                If CDec(MatrizDatosAjuste(i, 0)) = Nothing Then 'valida si hay data ne la matriz si no sale
                    Exit For
                End If

                If MatrizDatosAjuste(i, 9) <> codEstadoOK Then
                    If CDec(MatrizDatosAjuste(i, 7)) > 0 Then

                        If ValidarDatosAjuste(MatrizDatosAjuste(i, 7), MatrizDatosAjuste(i, 0)) = False Then
                            MatrizDatosAjuste(i, 9) = "2" 'ERROR
                            EstadoError = False
                        Else
                            MatrizDatosAjuste(i, 9) = "1" 'OK
                            Estado = True
                        End If
                    End If
                End If
            Next

        Else
            ' Caso que la matriz Este vacia solo se envia un valor Monto y Doc. referencia
            If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = False Then
                Estado = False
            Else
                Estado = True
            End If
        End If

        Session("MatrizCuotasModificada") = MatrizDatosAjuste
        If EstadoError = False Then
            Return EstadoError
        Else
            Return Estado
        End If

    End Function

    Function ProcesoEnvioAjusteDesactivo() As Boolean
        

        Dim Estado As Boolean = False
        Dim EstadoError As Boolean = True
        Dim Item As Integer = 0
        Dim FechaPago As Date
        Dim Fechatem As Date
        Dim CostoFinan, ConstIgv As Double
        Dim costo_final As String

        Fechatem = Date.Now
        FechaPago = Date.Now
        FechaPago = DateAdd(DateInterval.Day, 30, Fechatem)
        Fechatem = FechaPago


        If txtCostoFinanciamiento.Text <> "" Then
            If Convert.ToDouble(txtCostoFinanciamiento.Text) > 0 Then
                CostoFinan = Convert.ToDouble(txtCostoFinanciamiento.Text)
                ConstIgv = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings.Item("constkeyIGV").ToString())
                costo_final = Convert.ToString(CostoFinan * ConstIgv)
                ValidarDatosAjusteDesactivo(costo_final, 0, 0, FechaPago)
            End If
        End If

        For i = 1 To Val(txtTotalCuotas.Text)

            If ValidarDatosAjusteDesactivo(txtValorCuota.Text, 0, i, FechaPago) = False Then
                EstadoError = False
            Else
                FechaPago = DateAdd(DateInterval.Day, 30, Fechatem)
                Fechatem = FechaPago
                Estado = True
            End If
        Next

        If EstadoError = False Then
            Return EstadoError
        Else
            Return Estado
        End If

    End Function


    Function ProcesoModificaEnvioAjuste() As Boolean

        Dim MatrizDatosAjuste(240, 12) As String
        ReDim MatrizDatosAjuste(240, 12)

        Dim Estado As Boolean = False
        Dim EstadoError As Boolean = True

        MatrizDatosAjuste = Session("MatrizCuotas")

        If MatrizDatosAjuste.Length > 0 Then
            For i = 0 To 12

                If CDec(MatrizDatosAjuste(i, 0)) = Nothing Then
                    Exit For
                End If

                If CDec(MatrizDatosAjuste(i, 9)) <> codEstadoOK Then
                    If CDec(MatrizDatosAjuste(i, 7)) > 0 Then

                        If ValidarDatosAjuste(MatrizDatosAjuste(i, 7), MatrizDatosAjuste(i, 0)) = False Then
                            MatrizDatosAjuste(i, 9) = "2" 'ERROR
                            EstadoError = False
                        Else
                            MatrizDatosAjuste(i, 9) = "1" 'OK
                            Estado = True
                        End If
                    End If
                End If
            Next
            Session("MatrizCuotasModificada") = MatrizDatosAjuste
        Else
            ' Caso que la matriz Este vacia solo se envia un valor Monto y Doc. referencia
            If ValidarDatosAjuste(txtMontoFinanciado.Text, txtNroDocReferencia.Text) = False Then
                Estado = False
            Else
                Estado = True
            End If
        End If

        If EstadoError = False Then
            Return EstadoError
        Else
            Return Estado
        End If

    End Function

    Sub GrabarMontoAjuste(ByRef Tipo As String)


        Dim MatrizDatosAjuste(240, 12) As String
        ReDim MatrizDatosAjuste(240, 12)

        If Tipo = "N" Then 'Matriz de ajuste nuevo sin modificar
            MatrizDatosAjuste = Session("MatrizCuotas")
        Else
            'Matriz de ajuste Modificado
            MatrizDatosAjuste = Session("MatrizCuotasModificada")
        End If

        Dim clbeMontoAjuste = New clbeMontoAjuste
        Dim clbcMontoAjuste = New clbcMontoAjuste
        Dim TotPagadas As Integer = 0

        Try

            If MatrizDatosAjuste.Length > 0 Then
                For i = 0 To 12 'filas

                    If CDec(MatrizDatosAjuste(i, 0)) = Nothing Then
                        Exit For
                    End If


                    clbeMontoAjuste.AJUSN_ID_FINAN = Session("_$FlagModificacion")
                    clbeMontoAjuste.AJUSN_ID_FINAN = hddTipProceso.Value

                    clbeMontoAjuste.AJUSN_NUM_OHXACT = MatrizDatosAjuste(i, 0)
                    clbeMontoAjuste.AJUSV_NUM_FACTURA = MatrizDatosAjuste(i, 1)

                    clbeMontoAjuste.AJUSD_FEC_EMISION = Format(CDate(MatrizDatosAjuste(i, 2)), "dd/MM/yyyy")
                    clbeMontoAjuste.AJUSD_FEC_VENCIM = Format(CDate(MatrizDatosAjuste(i, 3)), "dd/MM/yyyy")

                    clbeMontoAjuste.AJUSN_MON_FACTURA = MatrizDatosAjuste(i, 4)
                    clbeMontoAjuste.AJUSN_SALDO_PEND = MatrizDatosAjuste(i, 5)

                    clbeMontoAjuste.AJUSN_MON_RECLAMO = MatrizDatosAjuste(i, 6)
                    clbeMontoAjuste.AJUSN_MON_AJUSTE = MatrizDatosAjuste(i, 7)

                    Select Case MatrizDatosAjuste(i, 9)
                        Case codEstadoPENDIENTE
                            clbeMontoAjuste.AJUSV_ESTADO = 4
                        Case codEstadoOK
                            clbeMontoAjuste.AJUSV_ESTADO = 1
                        Case codEstadoERROR
                            clbeMontoAjuste.AJUSV_ESTADO = 2
                        Case Else
                            clbeMontoAjuste.AJUSV_ESTADO = MatrizDatosAjuste(i, 9)
                    End Select

                    StrCadParametros = String.Concat("AJUSN_ID_FINAN=", clbeMontoAjuste.AJUSN_ID_FINAN, "AJUSN_NUM_OHXACT=", clbeMontoAjuste.AJUSN_NUM_OHXACT, _
                                                     "AJUSD_FEC_EMISION=", clbeMontoAjuste.AJUSD_FEC_EMISION, "AJUSD_FEC_VENCIM=", clbeMontoAjuste.AJUSD_FEC_VENCIM,
                                                      "AJUSV_NUM_FACTURA=", clbeMontoAjuste.AJUSV_NUM_FACTURA, "AJUSN_MON_FACTURA=", clbeMontoAjuste.AJUSN_MON_FACTURA, _
                                                       "AJUSN_SALDO_PEND=", clbeMontoAjuste.AJUSN_SALDO_PEND, "AJUSN_MON_RECLAMO=", clbeMontoAjuste.AJUSN_MON_RECLAMO, _
                                                       "AJUSN_MON_AJUSTE=", clbeMontoAjuste.AJUSN_MON_AJUSTE, "AJUSV_ESTADO=", clbeMontoAjuste.AJUSV_ESTADO)

                    clbeMontoAjuste.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("RegistraMontoAjuste", StrCadParametros)
                    log.Info(clbeMontoAjuste.cadenaLog4Net)

                    clbeMontoAjuste = clbcMontoAjuste.RegistraMontoAjuste(clbeMontoAjuste)
                    If clbeMontoAjuste.respuesta = 1 Then
                        MsgScript = Entidad.Clientes.msgError
                        SIOP.Utils.mensaje(Me, MsgScript)
                        'Return 0
                    Else
                        'Return Entidad.Financiamiento.CUO_CAN_ACT
                    End If
                Next
            End If

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("RegistraMontoAjuste", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try

    End Sub

    Sub ModificaMontoAjuste()

        Dim MatrizDatosAjuste(240, 12) As String
        ReDim MatrizDatosAjuste(240, 12)

        MatrizDatosAjuste = Session("MatrizCuotasModificada")

        Dim clbeMontoAjuste = New clbeMontoAjuste
        Dim clbcMontoAjuste = New clbcMontoAjuste
        Dim TotPagadas As Integer = 0

        Try

            If MatrizDatosAjuste.Length > 0 Then
                For i = 0 To 12 'filas
                    If CDec(MatrizDatosAjuste(i, 0)) = Nothing Then
                        Exit For
                    End If

                    If MatrizDatosAjuste(i, 11) = "M" Then 'M= solo modifica los ajustes con algun cambio
                        clbeMontoAjuste.AJUSN_ID_FINAN = Session("_$FlagModificacion")
                        clbeMontoAjuste.AJUSN_NUM_OHXACT = MatrizDatosAjuste(i, 0)
                        clbeMontoAjuste.AJUSN_MON_AJUSTE = MatrizDatosAjuste(i, 7)
                        clbeMontoAjuste.AJUSV_ESTADO = MatrizDatosAjuste(i, 9)

                        StrCadParametros = String.Concat("AJUSN_ID_FINAN=", clbeMontoAjuste.AJUSN_ID_FINAN, "AJUSN_NUM_OHXACT=", clbeMontoAjuste.AJUSN_NUM_OHXACT, _
                                                         "AJUSD_FEC_EMISION=", clbeMontoAjuste.AJUSD_FEC_EMISION, "AJUSD_FEC_VENCIM=", clbeMontoAjuste.AJUSD_FEC_VENCIM,
                                                          "AJUSV_NUM_FACTURA=", clbeMontoAjuste.AJUSV_NUM_FACTURA, "AJUSN_MON_FACTURA=", clbeMontoAjuste.AJUSN_MON_FACTURA, _
                                                           "AJUSN_SALDO_PEND=", clbeMontoAjuste.AJUSN_SALDO_PEND, "AJUSN_MON_RECLAMO=", clbeMontoAjuste.AJUSN_MON_RECLAMO, _
                                                           "AJUSN_MON_AJUSTE=", clbeMontoAjuste.AJUSN_MON_AJUSTE, "AJUSV_ESTADO=", clbeMontoAjuste.AJUSV_ESTADO)

                        clbeMontoAjuste.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ModificaMontoAjuste", StrCadParametros)
                        log.Info(clbeMontoAjuste.cadenaLog4Net)

                        clbeMontoAjuste = clbcMontoAjuste.ModificaMontoAjuste(clbeMontoAjuste)


                        If clbeMontoAjuste.respuesta = 1 Then
                            MsgScript = Entidad.Clientes.msgError
                            SIOP.Utils.mensaje(Me, MsgScript)
                            'Return 0
                        Else
                            'Return Entidad.Financiamiento.CUO_CAN_ACT
                        End If
                    End If
                Next
            End If

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ModificaMontoAjuste", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try

    End Sub

    Private Sub Actualiza_Estados(ByRef EstadoEtapa As String, ByRef Etapa As String, ByVal EstadoBloqueo As Boolean, ByVal EstadoAjuste As Boolean)

        Entidad.Clientes = New clbeCliente
        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento

        hddTipProceso.Value = Entidad.Financiamiento.FIN_ID

        clbeFinanciamiento.FIN_ID = Session("_$FlagModificacion")
        '  clbeFinanciamiento.FIN_ID = hddTipProceso.Value
        clbeFinanciamiento.CLI_CUE = Me.txtCtaCliente.Text


        'Parametro
        If EstadoEtapa = codEstadoOK Then
            clbeFinanciamiento.EST_ETA = 1
        ElseIf EstadoEtapa = codEstadoERROR Then
            clbeFinanciamiento.EST_ETA = 2
        ElseIf EstadoEtapa = codEstadoEJECUTADO Then
            clbeFinanciamiento.EST_ETA = 3
        ElseIf EstadoEtapa = codEstadoPENDIENTE Then
            clbeFinanciamiento.EST_ETA = 4
        End If
        Me.txtEstadoEtapa.Text = Trim(EstadoEtapa.ToUpper)


        'Etapa
        If Etapa = codEtapaREGISTRO Then
            clbeFinanciamiento.ETA = 1 'Registro
        ElseIf Etapa = codEtapaBLOQUEO Then
            clbeFinanciamiento.ETA = 2 'Bloqueo
        ElseIf Etapa = codEtapaSINBLOQUEO Then
            clbeFinanciamiento.ETA = 3 'Sin Bloqueo
        ElseIf Etapa = codEtapaENVIOCUOTA Then
            clbeFinanciamiento.ETA = 4 'Envio de cuota
        ElseIf Etapa = codEtapaCIERRE Then
            clbeFinanciamiento.ETA = 5 'Cierre
        End If
        Me.txtEtapa.Text = Trim(Etapa.ToUpper)


        'Parametro estado de bloqueo
        If EstadoBloqueo = True Then
            clbeFinanciamiento.Estado_Blo = 1 'ok
            TextFechaBloque.ForeColor = Drawing.Color.Black
            Me.hddBloqueo.Value = 1 'bloqueo ok
        Else

            'If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or txtEstadoCuenta.Text.ToUpper = codEstadoDESACTIVO Or (Me.hddNumLinea.Value = 0 And txtEstadoCuenta.Text.ToUpper = codEstadoACTIVO) Then
            If (TextFechaBloque.Text = "" And txtNroCuotaDesbloqueo.Text = 0) Or hddEstCuenta.Value.ToUpper = codEstadoDESACTIVO Or (Me.hddNumLinea.Value = 0 And hddEstCuenta.Value.ToUpper = codEstadoACTIVO) Then

                clbeFinanciamiento.Estado_Blo = 3  'vacio para el caso que no se quiera haser bloqueo
                TextFechaBloque.ForeColor = Drawing.Color.Black
                Me.hddBloqueo.Value = "" 'bloqueo error
            Else
                clbeFinanciamiento.Estado_Blo = 0  'error
                TextFechaBloque.ForeColor = Drawing.Color.Red
                Me.hddBloqueo.Value = 2 'bloqueo error
            End If
        End If


        'parametro Estado de juste
        If EstadoAjuste = True Then
            clbeFinanciamiento.Estado_Aju = 1 'ok
            TextFechaAjuste.ForeColor = Drawing.Color.Black
            Me.hddAjuste.Value = 1 'bloqueo ok
        Else
            If EstadoBloqueo = False Then
                clbeFinanciamiento.Estado_Aju = 3  'vacio para el caso que no se quiera haser bloqueo
                'TextFechaAjuste.ForeColor = Drawing.Color.Black
                TextFechaAjuste.Text = ""
                Me.hddAjuste.Value = "" 'bloqueo error
            Else
                clbeFinanciamiento.Estado_Aju = 0 'error
                TextFechaAjuste.ForeColor = Drawing.Color.Red
                Me.hddAjuste.Value = 2 'bloqueo error
            End If

        End If

        Entidad.Financiamiento = clbcFinanciamiento.ActualizaEstadoFinanciamiento(clbeFinanciamiento)


        Me.txtEtapa.Text = Trim(Etapa.ToUpper)
        Me.txtEstadoEtapa.Text = Trim(EstadoEtapa.ToUpper)
        Me.txtEstadoFinan.Text = "VIGENTE"


        If Entidad.Financiamiento.respuesta <> 1 Then

            If hddTipProceso.Value <> 0 Or hddTipProceso.Value <> "" Then
                Session("EnvioUnoOk") = -1
                MsgScript = "Se grabó correctamente el financiamiento"
                EstadosBotones(3)
            Else
                Me.hddAjuste.Value = 2 'bloqueo error
                Me.hddBloqueo.Value = 2 'bloqueo error

                MsgScript = Entidad.Clientes.msgError
                MsgScript = "Se grabó con errores el financiamiento"
            End If

            hddCuota.Value = txtNroCuotaDesbloqueo.Text
            hddOcc.Value = txtFechaOCC.Text
            hddClarify.Value = txtNroCasoClarify.Text
            hddCosto.Value = txtCostoFinanciamiento.Text

        Else
            MsgScript = "Error no se ha grabado la información"
        End If

        Me.TextFechaBloque.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_blo, 1, 10))
        Me.TextFechaAjuste.Text = Trim(Mid(Entidad.Financiamiento.Resul_Fecha_Aju, 1, 10))

        SIOP.Utils.mensaje(Me, MsgScript)
        upnlFinanciamiento.UpdateMode = UpdatePanelUpdateMode.Always


    End Sub

    Function Consulta_Existe_Monto() As Boolean
        Dim clbeMontoAjuste = New clbeMontoAjuste
        Dim clbcMontoAjuste = New clbcMontoAjuste

        Entidad.MontoAjuste = New clbeMontoAjuste
        Dim contador As Integer = 0


        Ls_MontoAjuste = New List(Of clbeMontoAjuste)
        Try
            clbeMontoAjuste.AJUSN_ID_FINAN = Session("_$FlagModificacion")
            Ls_MontoAjuste = clbcMontoAjuste.BusquedaMontoAjuste(clbeMontoAjuste)

            If Ls_MontoAjuste.Count > 0 Then

                Dim MatrizConsulta(240, 12) As String '50=filas, 12=columnas
                ReDim MatrizConsulta(240, 12)

                For I = 0 To Ls_MontoAjuste.Count - 1

                    MatrizConsulta(I, 0) = Trim(Ls_MontoAjuste.Item(I).AJUSN_NUM_OHXACT)
                    MatrizConsulta(I, 1) = Trim(Ls_MontoAjuste.Item(I).AJUSD_FEC_EMISION)
                    MatrizConsulta(I, 2) = Trim(Ls_MontoAjuste.Item(I).AJUSD_FEC_VENCIM)
                    MatrizConsulta(I, 3) = Trim(Ls_MontoAjuste.Item(I).AJUSN_SALDO_PEND)
                    MatrizConsulta(I, 4) = Trim(Ls_MontoAjuste.Item(I).AJUSV_NUM_FACTURA)
                    MatrizConsulta(I, 5) = Trim(Ls_MontoAjuste.Item(I).AJUSN_MON_FACTURA)
                    MatrizConsulta(I, 6) = Trim(Ls_MontoAjuste.Item(I).AJUSN_SALDO_PEND)
                    MatrizConsulta(I, 7) = Trim(Ls_MontoAjuste.Item(I).AJUSN_MON_AJUSTE)
                    MatrizConsulta(I, 8) = Trim(Ls_MontoAjuste.Item(I).AJUSN_ID_FINAN)

                    If Trim(Ls_MontoAjuste.Item(I).AJUSV_ESTADO) = "4" Or Trim(Ls_MontoAjuste.Item(I).AJUSV_ESTADO) = "" Then
                        MatrizConsulta(I, 9) = codEstadoPENDIENTE
                    End If

                    If Trim(Ls_MontoAjuste.Item(I).AJUSV_ESTADO) = "1" Then
                        MatrizConsulta(I, 9) = codEstadoOK
                    End If

                    If Trim(Ls_MontoAjuste.Item(I).AJUSV_ESTADO) = "2" Then
                        MatrizConsulta(I, 9) = codEstadoERROR
                    End If

                    MatrizConsulta(I, 10) = Trim(Ls_MontoAjuste.Item(I).AJUSN_MON_RECLAMO)
                    MatrizConsulta(I, 11) = "M"
                Next

                Consulta_Existe_Monto = True
                Session("MatrizCuotas") = MatrizConsulta

            Else
                Consulta_Existe_Monto = False
            End If


        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ActualizaFinanciamiento", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            Consulta_Existe_Monto = False
        End Try
    End Function

    Function Consulta_Existe_Lineas() As Integer

        Dim clbeFinanciamiento = New clbeFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento

        Try
            clbeFinanciamiento.CLI_ID = Me.txtCustomerID.Text
            clbeFinanciamiento = clbcFinanciamiento.Consulta_Existe_Lineas(clbeFinanciamiento)


            If clbeFinanciamiento.respuesta = 0 Then 'And clbeFinanciamiento.OPC_ESTADO = "d" Then
                Consulta_Existe_Lineas = 0
                Session("NroLineasDesactivas") = 0
            Else
                Consulta_Existe_Lineas = clbeFinanciamiento.respuesta 'No existe lineas Desactivas
                Session("NroLineasDesactivas") = clbeFinanciamiento.respuesta
            End If


        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsutlaLineas", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            Consulta_Existe_Lineas = -1
        End Try
    End Function



    'Private Sub BusquedaMonteAjuste(ByRef intIdFinanciamiento As Int32) 'Para modificacionde clientes de siop

    '    Try
    '        Dim clbeMontoAjuste = New clbeMontoAjuste
    '        Dim clbcMontoAjuste = New clbcMontoAjuste

    '        Ls_MontoAjuste = New List(Of clbeMontoAjuste)
    '        Ls_MontoAjuste = Me.PropListaMontoAjuste

    '        clbeMontoAjuste.AJUSN_ID_FINAN = intIdFinanciamiento


    '        StrCadParametros = String.Concat("AJUSN_ID_FINAN = ", clbeMontoAjuste.AJUSN_ID_FINAN)
    '        clbeMontoAjuste.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("BusquedaMonteAjuste", StrCadParametros)

    '        log.Info(clbeMontoAjuste.cadenaLog4Net)
    '        'Ls_MontoAjuste = clbcMontoAjuste.consultarMontoAjuste(clbeMontoAjuste)
    '        Ls_MontoAjuste = clbcMontoAjuste.BusquedaMontoAjuste(clbeMontoAjuste)

    '        If Ls_MontoAjuste.Count > 0 Then
    '            Me.btnAceptar.Disabled = True
    '            If clbeMontoAjuste.respuesta <> 0 Then
    '                SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
    '            End If
    '        Else
    '            Me.btnAceptar.Disabled = True
    '            SIOP.Utils.mensaje(Me, "No se encuentra los Montos de ajuste")
    '        End If

    '        CargarGrilla(Ls_MontoAjuste)
    '    Catch ex As Exception
    '        CargarGrilla(Nothing)
    '        SIOP.Utils.mensaje(Me, "No se encuentra los Montos de ajuste")
    '    End Try

    'End Sub
   
    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        'Inicializar_Busqueda()
    End Sub
End Class





