Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios

Imports log4net

Public Class ctrlFinanciamiento_OAC
    Inherits System.Web.UI.UserControl

    Private Lista_Clientes_OAC As List(Of clbeOAC_Financiamiento) = Nothing
    Dim StrCadParametros As String
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmBuscarCliente_OAC))

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("LOGIN") Is Nothing And Session("LOGIN_SIAC") Is Nothing Then
            mensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
        Else
            If Not Page.IsPostBack Then
                cargar_datos()
                Session("lista_financiamiento_oac") = Nothing
                'Session("financiamiento_oac") = Nothing
            End If
        End If
    End Sub

    'Proy-40018 Inicio
    Private Function ConsultarFinancWS(ByVal strTipo As String, ByVal strValor As String, ByVal strOption As String) As String
        Dim strResult As String = String.Empty
        Dim strResponseCode As String = String.Empty
        Dim strResponseMsg As String = String.Empty
        Dim strTipoConsulta As String = Claro.SIOP.Common.Comunes.TipoConsultaCliente.CustomerId

        Dim oConsultaLineaCuenta As New clbcConsultaLineaCuenta
        oConsultaLineaCuenta.ConsultaCuenta(strTipoConsulta, strValor, strResponseCode, strResponseMsg)
        strResult = strResponseCode

        If strResponseCode <> "0" Then
            If strOption = "P" Then
                Me.MyAlert(strResponseMsg)
            Else
                mensaje.Text = "<script language='javascript'>alert('" + strResponseMsg + "')</script>"
            End If
        End If
        Return strResult
    End Function

    'Proy-40018 Fin

    Private Sub cargar_datos()

        Dim strCodeConsultaFinan As String = String.Empty 'Proy-40018
        Try

        btnGrabar.Enabled = False
        btnImprimir.Enabled = False
        btnAnulacion.Enabled = False 'PROY-32477

        IC01.Enabled = False
        IC02.Enabled = False
        IC03.Enabled = False
            pcalFecEmi.Enabled = False 

            'PROY-32477 - MSG
            Validar_Perfil_Anulacion()

        If Not Session("financiamiento_oac") Is Nothing Then
            Dim Entidad_Financiamiento As clbeOAC_Financiamiento
            Entidad_Financiamiento = Session("financiamiento_oac")

                'Proy-40018 Inicio
                'strCodeConsultaFinan = ConsultarFinancWS("2", Entidad_Financiamiento.id_cliente, "")
                'If strCodeConsultaFinan <> "0" Then
                '    Session("financiamiento_oac") = Nothing
                '    limpiar_cabecera()
                '    limpiar_detalle()
                '    Return
                'End If
                'Proy-40018 Fin

            'Session("financiamiento_temp") = Session("financiamiento_oac")
            txtcodigo_cliente.Text = Entidad_Financiamiento.codigo_cliente_unico
            txtidcliente.Text = Entidad_Financiamiento.id_cliente
            txtDepartamento.Text = Entidad_Financiamiento.departamento
            txtDistrito.Text = Entidad_Financiamiento.distrito
            txtRazonSocial.Text = Entidad_Financiamiento.razonsocial_cliente
            txtDireccion.Text = Entidad_Financiamiento.direccion_cliente
            txtTipoDocumento.Text = Entidad_Financiamiento.tipo_documento
            txtTipoProducto.Text = Entidad_Financiamiento.tipo_producto
            txtNroDocumento.Text = Entidad_Financiamiento.numero_documento
            txtOrigen.Text = Entidad_Financiamiento.origen
            txtCiclo.Text = Entidad_Financiamiento.ciclo
            txtLimiteCredito.Text = Entidad_Financiamiento.limite_credito
            txtEstado_cli.Text = Entidad_Financiamiento.estado_cuenta

                'PROY-32477 FALLA
                Dim oResultado As Boolean
                Dim objFinanciamiento As New clbcFinanciamiento_SIOP
                Dim PI_CUSTOMERID$ = Entidad_Financiamiento.id_cliente
                Dim PO_CANT_ANUL% = 0
                Dim PO_CODIGO_RESP% = 0
                Dim PO_MENS_RESP$ = String.Empty
                oResultado = objFinanciamiento.FINANSS_BUSCA_CUSTOMER_FIN(PI_CUSTOMERID, _
                                                                          PO_CANT_ANUL, _
                                                                          PO_CODIGO_RESP, _
                                                                          PO_MENS_RESP)

                If (oResultado) Then
                    txtNroAnulacion.Text = PO_CANT_ANUL
                End If

            If Not Entidad_Financiamiento.documentos Is Nothing Then
                If Entidad_Financiamiento.documentos.Count > 0 Then
                    Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC
                    Dim respuesta As Integer
                    Dim mensaje As String = ""
                    Dim Parametro As DataTable

                    Parametro = clbcFinanciamiento_OAC.consultar_Parametros_OAC(respuesta, mensaje)

                    'cambiar el campo para que busque la descripcion
                    For Each registro As DataRow In Parametro.Rows
                        Select Case registro(1)
                            Case "OAC - APLICA CONDONACION DEUDA FINANCIAMIENTO GENERAL"
                                txthidcondonacion_general.Text = registro(2).ToString.ToUpper
                            Case "OAC - APLICA CONDONACION DEUDA FINANCIAMIENTO ROAMING"
                                txthidcondonacion_roaming.Text = registro(2).ToString.ToUpper
                            Case "OAC - COSTO FINANCIAMIENTO"
                                txthidcosto_financiamiento.Text = registro(2)
                        End Select
                    Next

                    IC01.Enabled = True


                    'Comentado de acuerdo a requerimiento 22/07/2013 - RS - JPL
                    'If Entidad_Financiamiento.costo_financiamiento > 0 Then
                    'txtCostoFinanciamiento.Text = Entidad_Financiamiento.costo_financiamiento
                    'Else
                    'txtCostoFinanciamiento.Text = txthidcosto_financiamiento.Text
                    'End If

                    'txtCuotaInicial.Enabled = True
                    txtCuotaInicial.ReadOnly = False
                    If Entidad_Financiamiento.monto_inicial > 0 Then
                        txtCuotaInicial.Text = Entidad_Financiamiento.monto_inicial
                    End If

                    If Entidad_Financiamiento.estado_cuenta.ToUpper = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.OAC_ESTADO_CLIENTE) Then
                        'txtNroCuotaDesbloqueo.Enabled = True
                        txtNroCuotaDesbloqueo.ReadOnly = False
                        'If Entidad_Financiamiento.cuota_desbloqueo > 0 Then
                        txtNroCuotaDesbloqueo.Text = Entidad_Financiamiento.cuota_desbloqueo
                        'End If
                    Else
                        'txtNroCuotaDesbloqueo.Enabled = False
                        txtNroCuotaDesbloqueo.ReadOnly = True
                        txtNroCuotaDesbloqueo.Text = "-1"
                    End If

                    'txtTotalCuotas.Enabled = True
                    txtTotalCuotas.ReadOnly = False
                    If Entidad_Financiamiento.total_cuotas > 0 Then
                        txtTotalCuotas.Text = Entidad_Financiamiento.total_cuotas
                    End If

                    If Entidad_Financiamiento.regla = "G" Then
                        ltrregla.Text = "General"
                    Else
                        If Entidad_Financiamiento.regla = "E" Then
                            ltrregla.Text = "Excepción"
                        Else
                            ltrregla.Text = ""
                        End If
                    End If


                    'txtcomentario.Enabled = True
                    txtcomentario.ReadOnly = False
                    If Not Entidad_Financiamiento.comentario_financiamiento Is Nothing Then
                        If Not Entidad_Financiamiento.comentario_financiamiento.Replace(" ", "") = "" Then
                            txtcomentario.Text = Entidad_Financiamiento.comentario_financiamiento
                        End If
                    End If

                    chkflagroaming.Enabled = True
                    If Not Entidad_Financiamiento.flag_roaming = 0 Then
                        chkflagroaming.Checked = True
                    End If

                    If chkflagroaming.Checked = False Then 'regla general
                        If txthidcondonacion_general.Text = "SI" Then
                            chkflagcondonacion.Enabled = True
                            If Not Entidad_Financiamiento.flag_condonacion = 0 Then
                                chkflagcondonacion.Checked = True
                                'txtmontocondonado.Enabled = True
                                txtmontocondonado.ReadOnly = False
                                If Entidad_Financiamiento.monto_condonacion > 0 Then
                                    txtmontocondonado.Text = Entidad_Financiamiento.monto_condonacion
                                End If
                            End If
                        End If
                    Else 'regla roaming
                        If txthidcondonacion_roaming.Text = "SI" Then
                            chkflagcondonacion.Enabled = True
                            If Not Entidad_Financiamiento.flag_condonacion = 0 Then
                                chkflagcondonacion.Checked = True
                                'txtmontocondonado.Enabled = True
                                txtmontocondonado.ReadOnly = False
                                If Entidad_Financiamiento.monto_condonacion > 0 Then
                                    txtmontocondonado.Text = Entidad_Financiamiento.monto_condonacion
                                End If
                            End If
                        End If
                    End If

                    If Entidad_Financiamiento.cuota_reversion > 0 Then
                        txtnrocuotareversion.Text = Entidad_Financiamiento.cuota_reversion
                    End If

                    If Entidad_Financiamiento.cuotas_pagadas > 0 Then
                        txtNroCuotaPagada.Text = Entidad_Financiamiento.cuotas_pagadas
                    End If

                    'txtPuntoAtencion.Enabled = True
                    txtPuntoAtencion.ReadOnly = False
                    If Not Entidad_Financiamiento.punto_atencion Is Nothing Then
                        If Not Entidad_Financiamiento.punto_atencion.Replace(" ", "") = "" Then
                            txtPuntoAtencion.Text = Entidad_Financiamiento.punto_atencion
                        End If
                    End If

                    If Entidad_Financiamiento.usuario_registro Is Nothing Then
                        If Session("LOGIN_SIAC") = "" Then
                            txtCodEmpleado.Text = Session("LOGIN")
                        Else
                            txtCodEmpleado.Text = Session("LOGIN_SIAC")
                        End If
                    Else
                        If Entidad_Financiamiento.usuario_registro.Replace(" ", "") = "" Then
                            If Session("LOGIN_SIAC") = "" Then
                                txtCodEmpleado.Text = Session("LOGIN")
                            Else
                                txtCodEmpleado.Text = Session("LOGIN_SIAC")
                            End If
                        Else
                            txtCodEmpleado.Text = Entidad_Financiamiento.usuario_registro
                        End If
                    End If

                    txtMontoDeuda.Text = Entidad_Financiamiento.monto_deuda

                    If Entidad_Financiamiento.fecha_registro.Year = 1 Then
                        txtFechaRegistro.Text = Now.ToString("dd/MM/yyyy")
                    Else
                        txtFechaRegistro.Text = Entidad_Financiamiento.fecha_registro.ToString("dd/MM/yyyy")
                    End If

                    If Entidad_Financiamiento.fecha_emision.Year = 1 Then
                        txtFechaEmision.Text = Now.ToString("dd/MM/yyyy")
                    Else
                        txtFechaEmision.Text = Entidad_Financiamiento.fecha_emision.ToString("dd/MM/yyyy")
                    End If

                    If Not Entidad_Financiamiento.estado_financiamiento Is Nothing Then
                        If Not Entidad_Financiamiento.estado_financiamiento.Replace(" ", "") = "" Then
                            txtestado_finan.Text = Entidad_Financiamiento.estado_financiamiento
                        End If
                    End If

                    If Entidad_Financiamiento.monto_financiamiento > 0 Then
                        txtMontoFinanciado.Text = Entidad_Financiamiento.monto_financiamiento
                    Else
                        txtMontoFinanciado.Text = Entidad_Financiamiento.monto_deuda
                    End If

                    If IsNumeric(txtMontoDeuda.Text) = True And IsNumeric(txtmontocondonado.Text) And IsNumeric(txtCuotaInicial.Text) Then
                        txtMontoFinanciado.Text = (Convert.ToDecimal(txtMontoDeuda.Text) - (Convert.ToDecimal(txtmontocondonado.Text) + Convert.ToDecimal(txtCuotaInicial.Text)))
                    End If

                    If Entidad_Financiamiento.valor_cuotas > 0 Then
                        txtValorCuota.Text = Entidad_Financiamiento.valor_cuotas
                    Else
                        txtValorCuota.Text = "0"
                    End If

                    If IsNumeric(txtMontoFinanciado.Text) = True And IsNumeric(txtTotalCuotas.Text) = True Then
                        If Decimal.Parse(txtTotalCuotas.Text.ToString) = 0 Then
                            txtValorCuota.Text = "0"
                        Else
                            txtValorCuota.Text = (Convert.ToDecimal(txtMontoFinanciado.Text) / Convert.ToInt32(txtTotalCuotas.Text)).ToString("F2")
                        End If
                    End If

                    If txtMontoDeuda.Text <= 0 Then
                        lblporcentaje.Text = ""
                    Else
                        lblporcentaje.Text = ((txtCuotaInicial.Text / txtMontoDeuda.Text) * 100).ToString("F2") & " %"
                    End If

                    btnGrabar.Enabled = True
                    pcalFecEmi.Enabled = True


                    ltrcodfinanciamiento.Text = Entidad_Financiamiento.financiamiento_id

                    If (txtestado_finan.Text <> "REGISTRADO" And txtestado_finan.Text <> "PENDIENTE PAGO INICIAL" And txtestado_finan.Text <> "") Or Entidad_Financiamiento.flag_estado = 1 Then
                        bloquear_detalle()
                    End If

                        log.Info(" financiamiento_id : " & Entidad_Financiamiento.financiamiento_id)
                        log.Info(" id_cliente : " & Entidad_Financiamiento.id_cliente)

                        If (Entidad_Financiamiento.financiamiento_id > 0) Then
                        Proceso_Anulacion(Entidad_Financiamiento.financiamiento_id, _
                                          Entidad_Financiamiento.id_cliente)
                        End If

                        'Falla Proy-32477
                        Dim oValor_Registrado As String = ConfigurationManager.AppSettings("FINAN_VALOR_REGISTRADO")
                        Dim oValor_Pendiente As String = ConfigurationManager.AppSettings("FINAN_VALOR_PENDIENTE")
                        Dim oValor_Vigente As String = ConfigurationManager.AppSettings("FINAN_VALOR_VIGENTE")
                        Dim oValor_Anulado As String = ConfigurationManager.AppSettings("VALOR_ANULADO")

                        log.Info("KEY FINAN_VALOR_REGISTRADO : " & oValor_Registrado)
                        log.Info("KEY FINAN_VALOR_PENDIENTE : " & oValor_Pendiente)
                        log.Info("KEY FINAN_VALOR_VIGENTE : " & oValor_Vigente)
                        log.Info("KEY FINAN_VALOR_ANULADO : " & oValor_Anulado)
                        'FALLA 32477
                        If (txtestado_finan.Text <> oValor_Vigente And _
                            txtestado_finan.Text <> oValor_Pendiente And _
                            txtestado_finan.Text <> oValor_Registrado And _
                            txtestado_finan.Text <> oValor_Anulado) Then
                        Proceso_Ciclo()
                        End If
                      
                        If (txtestado_finan.Text = oValor_Vigente Or _
                            txtestado_finan.Text = oValor_Registrado Or _
                            txtestado_finan.Text = oValor_Pendiente) Then
                            'pnlAnulacion.Visible = False
                            btnAnulacion.Enabled = True
                        Else
                            btnAnulacion.Enabled = False
                        End If

                Else
                    limpiar_detalle()
                End If
            Else
                limpiar_detalle()
            End If

            IC01.Enabled = True

        Else
            Session("financiamiento_oac") = Nothing
            limpiar_cabecera()
            limpiar_detalle()
        End If

        Catch ex As Exception
            log.Info("ctrlFinanciamiento_OAC.ascx - error en cargar_datos => " & ex.Message)
            MyAlert("Error inesperado al cargar los datos")
        End Try

    End Sub
    'PROY-32477 - MSG
    Private Sub Validar_Perfil_Anulacion()
        Dim oSeguridad As New clbcSeguridadNegocios
        Dim OpcionesPaginaUsuario, Metricas As New DataTable
        OpcionesPaginaUsuario = oSeguridad.ListaOpcionesPaginaUsuario(Convert.ToInt32(Session("CodUsuario")), Convert.ToInt32(ConfigurationManager.AppSettings("CodAplicacion")))
        Dim botonAnulacion As Boolean
        Dim opcionPagina As String = ConfigurationManager.AppSettings("OPC_PAG_ANULACION")
        For Each registro As DataRow In OpcionesPaginaUsuario.Rows
            Select Case registro(0) 'campo clave de la opcion (abreviatura)
                Case opcionPagina
                    botonAnulacion = True
            End Select
        Next
        If (botonAnulacion) Then
            'btnAnulacion.Enabled = True
            pnlAnulacion.Visible = True
        Else
            pnlAnulacion.Visible = False
        End If
    End Sub
    'PROY-32477 - MSG
    Private Sub Proceso_Ciclo()
        pcalFecEmi.Enabled = True
        Dim anio As String = Now.Year.ToString()
        Dim mes As Integer = Now.Month
        Dim dia As Integer = Now.Day
        Dim ciclo As Integer = Claro.SIOP.Common.Funciones.CheckInt(txtCiclo.Text)
        Dim fechaEmision As String = String.Empty
        Dim len% = 2
        If (dia >= ciclo) Then
            mes = Now.AddMonths(1).Month
            If (mes = 1) Then
                anio = Now.AddYears(1).Year.ToString()
            End If
        End If
        fechaEmision = getReplicate("0", len - ciclo.ToString().Length) & ciclo.ToString() & _
                       "/" & getReplicate("0", len - mes.ToString().Length) & mes.ToString() & _
                       "/" & anio
        txtFechaEmision.Text = fechaEmision
    End Sub
    'PROY-32477 - MSG
    Private Function getReplicate(ByVal cadena As String, ByVal nVeces As Integer) As String
        Dim valor$ = String.Empty
        For i = 1 To nVeces
            valor = valor + cadena
        Next
        Return valor
    End Function
    'PROY-32477 - MSG
    Private Sub Proceso_CuotasSIOP(ByVal PI_FINAN_ID As String, _
                                   ByVal PV_CUSTOMER_ID As String, _
                                   ByRef FLG_CUOTACANCELADA As Boolean)
        log.Info("Iniciando Proceso de Cuotas SIOP")
        log.Info("---------------------------------------------------------")

        'obj
        Dim objFinanciamiento As New clbcFinanciamiento_SIOP
        Dim oLista As New List(Of clbeFinanCuota)
        'Rpta
        Dim XV_STATUS$ = String.Empty
        Dim PO_CODIGO_RESP% = 0
        Dim PO_MENS_RESP$ = String.Empty
        Dim XV_ESTADO_FIN$ = String.Empty
        Dim verificaEstadoOAC As Boolean = False
        Dim actualizoEstadoSIOP As Boolean = False
        Dim contador%
        oLista = objFinanciamiento.FINANSS_LISTA_CUOTAS(PI_FINAN_ID, _
                                                        PO_CODIGO_RESP, _
                                                        PO_MENS_RESP)
        log.Info("Total Cuotas : " & oLista.Count.ToString())

        'Cambio Estado Siop
        Dim oTotalCuotas As Integer = oLista.Count
        Dim oTotalCuotasCanceladas As Integer = 0
        Dim oEstadoCuotaOAC As String = ConfigurationManager.AppSettings("FINAN_OAC_CANCELADO")
        Dim oMsgVigente As String = ConfigurationManager.AppSettings("MSG_ACT_VIGENTE")

        For Each item As clbeFinanCuota In oLista
            verificaEstadoOAC = objFinanciamiento.FINANSS_VERIFICA_ESTADO_CUOTA(PV_CUSTOMER_ID, _
                                                                                item.SIOPTV_NRO_DOC, _
                                                                                XV_ESTADO_FIN, _
                                                                                XV_STATUS, _
                                                                                PO_MENS_RESP)
            'Si se verifico el estado en OAC correctamente
            If (verificaEstadoOAC And XV_STATUS.Trim() = "0") Then

                If XV_ESTADO_FIN <> String.Empty Then

                    'Cambio Estado Siop
                    If (XV_ESTADO_FIN.Trim().ToUpper() = oEstadoCuotaOAC.Trim().ToUpper()) Then
                        oTotalCuotasCanceladas = oTotalCuotasCanceladas + 1
                    End If

                    If (item.SIOPTV_ESTADO.Trim().ToUpper() <> XV_ESTADO_FIN.Trim().ToUpper()) Then

                        actualizoEstadoSIOP = objFinanciamiento.FINANSU_ACTUALIZA_CUOTAS_FIN(PI_FINAN_ID, _
                                                                                             item.SIOPTN_KEY, _
                                                                                             XV_ESTADO_FIN.Trim().ToUpper(), _
                                                                                             PO_CODIGO_RESP, _
                                                                                             PO_MENS_RESP)
                        If (actualizoEstadoSIOP And PO_CODIGO_RESP = 0) Then
                            contador += 1
                        End If

                    End If
                End If

            End If

        Next

        log.Info("Total Cuotas Canceladas : " & oTotalCuotasCanceladas.ToString())
        If (oTotalCuotas > 0 And oTotalCuotas = oTotalCuotasCanceladas) Then
            FLG_CUOTACANCELADA = True
        End If

        log.Info("Total Cuotas Actualizadas : " & contador.ToString())

        log.Info("Finalizando Proceso de Cuotas SIOP")
        log.Info("---------------------------------------------------------")

    End Sub
    'PROY-32477 - MSG
    Private Sub Proceso_Anulacion(ByVal PI_FINAN_ID As String, _
                                  ByVal PV_CUSTOMER_ID As String)
        Dim oFinanciamiento As New clbeFinanciamientoSIOPDet
        Dim objFinanciamiento As New clbcFinanciamiento_SIOP
        Dim PO_CODIGO_RESP% = 0
        Dim PO_MENS_RESP$ = String.Empty
        oFinanciamiento = objFinanciamiento.FINANSS_BUSCA_FINAN_SIOP(PI_FINAN_ID, _
                                                                     PO_CODIGO_RESP, _
                                                                     PO_MENS_RESP)


        If Not (oFinanciamiento Is Nothing) Then
            txtAnulaComentario.Text = oFinanciamiento.SIOPTV_COMENTARIO_ANUL
            txtNroAnulacion.Text = oFinanciamiento.CANT_ANULACIONES
            Dim VALOR_ANULADO$ = ConfigurationManager.AppSettings("VALOR_ANULADO")
            If (oFinanciamiento.SIOPTV_ESTA_FIN = VALOR_ANULADO) Then
                btnAnulacion.Enabled = False
            End If

            'Flag para ver si se validara la cuota en OAC
            Dim oValidaCuota As String = ConfigurationManager.AppSettings("VALIDAR_CUOTA_OAC")

            Dim FLG_CUOTACANCELADA As Boolean = False

            If (oValidaCuota = "1") Then
                Proceso_CuotasSIOP(PI_FINAN_ID, _
                                   PV_CUSTOMER_ID, _
                                   FLG_CUOTACANCELADA)
            End If

            If (FLG_CUOTACANCELADA = True) Then
                Dim msgNoVigente As String = ConfigurationManager.AppSettings("MSG_ACT_VIGENTE")
                Dim rutaRef As String = "/Paginas/Financiamiento/" + System.IO.Path.GetFileName(Request.PhysicalPath)
                Session("financiamiento_oac") = Nothing
                btnAnulacion.Enabled = False
                txtestado_finan.Text = ConfigurationManager.AppSettings("FINAN_SIOP_NOVIGENTE")
                ScriptManager.RegisterStartupScript(upnlBotonera, upnlBotonera.GetType(), "key", "ShowMessage('" & msgNoVigente & "','" & rutaRef & "')", True)
            End If

        End If
    End Sub

    Private Sub limpiar_cabecera()
        txtcodigo_cliente.Text = ""
        txtTipoDocumento.Text = ""
        txtNroDocumento.Text = ""
        txtidcliente.Text = ""
        txtTipoProducto.Text = ""
        txtOrigen.Text = ""
        txtRazonSocial.Text = ""
        txtCiclo.Text = ""
        txtDireccion.Text = ""
        txtLimiteCredito.Text = ""
        txtDepartamento.Text = ""
        txtDistrito.Text = ""
        txtEstado_cli.Text = ""
    End Sub

    Private Sub bloquear_detalle()
        'txtMontoDeuda.Enabled = False
        'txtFechaRegistro.Enabled = False
        'txtCostoFinanciamiento.Enabled = False
        'txtCuotaInicial.Enabled = False
        'txtNroCuotaDesbloqueo.Enabled = False
        'txtFechaBloqueo.Enabled = False
        'txtmontocondonado.Enabled = False

        txtMontoDeuda.ReadOnly = True
        txtFechaRegistro.ReadOnly = True
        txtCostoFinanciamiento.ReadOnly = True
        txtCuotaInicial.ReadOnly = True
        txtNroCuotaDesbloqueo.ReadOnly = True
        txtFechaBloqueo.ReadOnly = True
        txtmontocondonado.ReadOnly = True

        chkflagcondonacion.Enabled = False

        'txtnrocuotareversion.Enabled = False
        'txtMontoFinanciado.Enabled = False
        'txtTotalCuotas.Enabled = False
        'txtValorCuota.Enabled = False
        'txtNroCuotaPagada.Enabled = False

        txtnrocuotareversion.ReadOnly = True
        txtMontoFinanciado.ReadOnly = True
        txtTotalCuotas.ReadOnly = True
        txtValorCuota.ReadOnly = True
        txtNroCuotaPagada.ReadOnly = True

        txtFechaEmision.ReadOnly = True

        chkflagroaming.Enabled = False

        'txtestado_finan.Enabled = False
        'txtCodEmpleado.Enabled = False
        'txtPuntoAtencion.Enabled = False
        'txtcomentario.Enabled = False

        txtestado_finan.ReadOnly = True
        txtCodEmpleado.ReadOnly = True
        txtPuntoAtencion.ReadOnly = True
        txtcomentario.ReadOnly = True

        btnGrabar.Enabled = False

        IC02.Enabled = True
        IC03.Enabled = True

        pcalFecEmi.Enabled = False 
    End Sub

    Private Sub limpiar_detalle()
        txtMontoDeuda.Text = ""
        'txtMontoDeuda.Enabled = False
        txtMontoDeuda.ReadOnly = True
        IC01.Enabled = False
        txtFechaRegistro.Text = ""
        'txtFechaRegistro.Enabled = False
        txtFechaRegistro.ReadOnly = True
        txtCostoFinanciamiento.Text = "0.00"
        'txtCostoFinanciamiento.Enabled = False
        txtCostoFinanciamiento.ReadOnly = True
        txtCuotaInicial.Text = "0.00"
        'txtCuotaInicial.Enabled = False
        txtCuotaInicial.ReadOnly = True
        txtNroCuotaDesbloqueo.Text = "0"
        'txtNroCuotaDesbloqueo.Enabled = False
        txtNroCuotaDesbloqueo.ReadOnly = True
        txtFechaBloqueo.Text = ""
        'txtFechaBloqueo.Enabled = False
        txtFechaBloqueo.ReadOnly = True
        txtFechaRegistro.Text = ""

        txtFechaEmision.Text = ""
        txtFechaEmision.ReadOnly = True

        txtmontocondonado.Text = "0.00"
        'txtmontocondonado.Enabled = False
        txtmontocondonado.ReadOnly = True
        chkflagcondonacion.Checked = False
        chkflagcondonacion.Enabled = False
        txtnrocuotareversion.Text = "0"
        'txtnrocuotareversion.Enabled = False
        txtnrocuotareversion.ReadOnly = True
        txtMontoFinanciado.Text = ""
        'txtMontoFinanciado.Enabled = False
        txtMontoFinanciado.ReadOnly = True
        IC02.Enabled = False
        txtTotalCuotas.Text = ""
        'txtTotalCuotas.Enabled = False
        txtTotalCuotas.ReadOnly = True
        txtValorCuota.Text = "0.00"
        'txtValorCuota.Enabled = False
        txtValorCuota.ReadOnly = True
        txtNroCuotaPagada.Text = "0"
        'txtNroCuotaPagada.Enabled = False
        txtNroCuotaPagada.ReadOnly = True
        IC03.Enabled = False
        chkflagroaming.Checked = False
        chkflagroaming.Enabled = False
        txtestado_finan.Text = ""
        'txtestado_finan.Enabled = False
        txtestado_finan.ReadOnly = True
        txtCodEmpleado.Text = ""
        'txtCodEmpleado.Enabled = False
        txtCodEmpleado.ReadOnly = True
        txtPuntoAtencion.Text = ""
        'txtPuntoAtencion.Enabled = False
        txtPuntoAtencion.ReadOnly = True
        txtcomentario.Text = ""
        'txtcomentario.Enabled = False
        txtcomentario.ReadOnly = True
    End Sub

    Protected Sub chkflagroaming_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkflagroaming.CheckedChanged
        If chkflagroaming.Checked = False Then 'regla general
            If txthidcondonacion_general.Text = "SI" Then
                chkflagcondonacion.Enabled = True
            Else
                chkflagcondonacion.Enabled = False
                chkflagcondonacion.Checked = False
                'txtmontocondonado.Enabled = False
                txtmontocondonado.ReadOnly = True
                txtmontocondonado.Text = "0.00"
            End If
        Else 'regla roaming
            If txthidcondonacion_roaming.Text = "SI" Then
                chkflagcondonacion.Enabled = True
            Else
                chkflagcondonacion.Enabled = False
                chkflagcondonacion.Checked = False
                'txtmontocondonado.Enabled = False
                txtmontocondonado.ReadOnly = True
                txtmontocondonado.Text = "0.00"
            End If
        End If
    End Sub

    Protected Sub chkflagcondonacion_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkflagcondonacion.CheckedChanged
        If chkflagcondonacion.Checked Then
            'txtmontocondonado.Enabled = True
            txtmontocondonado.ReadOnly = False
        Else
            'txtmontocondonado.Enabled = False
            txtmontocondonado.ReadOnly = True
            txtmontocondonado.Text = "0.00"
            'txtnrocuotareversion.Enabled = False
            txtnrocuotareversion.ReadOnly = True
            txtnrocuotareversion.Text = "0"
        End If
    End Sub

    Protected Sub btnCancelar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar.Click
        Session("financiamiento_oac") = Nothing
        Response.Redirect("~/Paginas/Financiamiento/" & System.IO.Path.GetFileName(Request.PhysicalPath))
    End Sub

    Protected Sub btnGrabar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGrabar.Click

        Try

        Dim log As ILog = LogManager.GetLogger(GetType(wfrmBloqueoFinanciamiento))

            If (txtestado_finan.Text <> "VIGENTE") Then 'PROY-32477 - MSG
                Dim oFechaActual As Date = DateTime.Now
                Dim oFechaEmision As Date = Convert.ToDateTime(txtFechaEmision.Text)
                Dim diferencia As Integer = DateDiff(DateInterval.Day, oFechaActual, oFechaEmision)
                If (diferencia < 0) Then
                    MyAlert("Se debe seleccionar una fecha posterior")
                    txtFechaEmision.Focus()
                    Return
                End If
            End If


        Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC
        Dim Entidad_Cliente As clbeOAC_Financiamiento
        Dim Lista_Documentos As New List(Of clbeOAC_Documento)

        Dim StrCadParametrosFinan, StrCadParametrosFinanDocu As New StringBuilder

        Dim respuesta, cod_financiamiento As Integer
        Dim mensaje As String
        Dim alerta As New StringBuilder

        Dim mensaje_validar As String = ""

        Entidad_Cliente = Session("financiamiento_oac")
        'Entidad_Cliente = Session("financiamiento_temp")
            Entidad_Cliente.fecha_emision = txtFechaEmision.Text 'PROY-32477 MSG

        If validar(Entidad_Cliente, mensaje_validar) = True Then

            If txtestado_finan.Text.Replace(" ", "") = "" Then
                Entidad_Cliente.estado_financiamiento = "REGISTRADO"
            End If

            StrCadParametrosFinan.Append("financiamiento_id=" & Entidad_Cliente.financiamiento_id)
            StrCadParametrosFinan.Append(",ciclo=" & Entidad_Cliente.ciclo)
            StrCadParametrosFinan.Append(",codigo_cliente_unico=" & Entidad_Cliente.codigo_cliente_unico)
            StrCadParametrosFinan.Append(",comentario_financiamiento=" & Entidad_Cliente.comentario_financiamiento)
            StrCadParametrosFinan.Append(",costo_financiamiento=" & Entidad_Cliente.costo_financiamiento)
            StrCadParametrosFinan.Append(",cuota_desbloqueo=" & Entidad_Cliente.cuota_desbloqueo)
            StrCadParametrosFinan.Append(",cuota_reversion=" & Entidad_Cliente.cuota_reversion)
            StrCadParametrosFinan.Append(",cuotas_pagadas=" & Entidad_Cliente.cuotas_pagadas)
            StrCadParametrosFinan.Append(",departamento=" & Entidad_Cliente.departamento)
            StrCadParametrosFinan.Append(",direccion_cliente=" & Entidad_Cliente.direccion_cliente)
            StrCadParametrosFinan.Append(",distrito=" & Entidad_Cliente.distrito)
            StrCadParametrosFinan.Append(",estado_cuenta=" & Entidad_Cliente.estado_cuenta)
            StrCadParametrosFinan.Append(",estado_financiamiento=" & Entidad_Cliente.estado_financiamiento)
            StrCadParametrosFinan.Append(",fecha_bloqueo=" & Entidad_Cliente.fecha_bloqueo)
            StrCadParametrosFinan.Append(",fecha_modificacion=" & Entidad_Cliente.fecha_modificacion)
            StrCadParametrosFinan.Append(",fecha_registro=" & Entidad_Cliente.fecha_registro)
            StrCadParametrosFinan.Append(",fecha_emision=" & Entidad_Cliente.fecha_emision)
            StrCadParametrosFinan.Append(",flag_condonacion=" & Entidad_Cliente.flag_condonacion)
            StrCadParametrosFinan.Append(",flag_roaming=" & Entidad_Cliente.flag_roaming)
            StrCadParametrosFinan.Append(",id_cliente=" & Entidad_Cliente.id_cliente)
            StrCadParametrosFinan.Append(",limite_credito=" & Entidad_Cliente.limite_credito)
            StrCadParametrosFinan.Append(",monto_condonacion=" & Entidad_Cliente.monto_condonacion)
            StrCadParametrosFinan.Append(",monto_deuda=" & Entidad_Cliente.monto_deuda)
            StrCadParametrosFinan.Append(",monto_financiamiento=" & Entidad_Cliente.monto_financiamiento)
            StrCadParametrosFinan.Append(",monto_inicial=" & Entidad_Cliente.monto_inicial)
            StrCadParametrosFinan.Append(",numero_documento=" & Entidad_Cliente.numero_documento)
            StrCadParametrosFinan.Append(",origen=" & Entidad_Cliente.origen)
            StrCadParametrosFinan.Append(",punto_atencion=" & Entidad_Cliente.punto_atencion)
            StrCadParametrosFinan.Append(",razonsocial_cliente=" & Entidad_Cliente.razonsocial_cliente)
            StrCadParametrosFinan.Append(",tipo_documento=" & Entidad_Cliente.tipo_documento)
            StrCadParametrosFinan.Append(",tipo_producto=" & Entidad_Cliente.tipo_producto)
            StrCadParametrosFinan.Append(",total_cuotas=" & Entidad_Cliente.total_cuotas)
            StrCadParametrosFinan.Append(",valor_cuotas=" & Entidad_Cliente.valor_cuotas)
            StrCadParametrosFinan.Append(",regla=" & Entidad_Cliente.regla)

            If txtestado_finan.Text = "" Then
                If Entidad_Cliente.regla Is Nothing Then
                    Entidad_Cliente.regla = "G"
                    ltrregla.Text = "General"
                End If

                clbcFinanciamiento_OAC.registrar_Financiamiento_OAC(Entidad_Cliente, cod_financiamiento, respuesta, mensaje)
                If respuesta <> 1 Then
                    MyAlert("Se dio un error al registrar el financiamiento.\n")
                Else
                    Entidad_Cliente.financiamiento_id = cod_financiamiento
                    Session("financiamiento_oac") = Entidad_Cliente
                    'Session("financiamiento_temp") = Entidad_Cliente

                    log.Info("RegistrarFinanciamiento => " & StrCadParametrosFinan.ToString)
                    Utils.WebRegistrarAuditoria("gConstkeyFinanRegistrar", String.Concat("Se genero nuevo financiamiento : ", cod_financiamiento))
                End If
            Else
                If txtestado_finan.Text = "REGISTRADO" Or txtestado_finan.Text = "PENDIENTE PAGO INICIAL" Then
                    clbcFinanciamiento_OAC.modificar_Financiamiento_OAC(Entidad_Cliente, respuesta, mensaje)
                    If respuesta <> 1 Then
                        MyAlert("Se dio un error al modificar el financiamiento.\n")
                    Else
                        clbcFinanciamiento_OAC.eliminar_Documento_OAC(Entidad_Cliente.financiamiento_id, respuesta, mensaje)

                        log.Info("ModificarFinanciamiento => " & StrCadParametrosFinan.ToString)
                        Utils.WebRegistrarAuditoria("gConstkeyFinanModificar", String.Concat("Se modifico financiamiento : ", Entidad_Cliente.financiamiento_id))
                        log.Info("EliminarDocumentoFinanciamiento => financiamiento_id=" & Entidad_Cliente.financiamiento_id)
                        Utils.WebRegistrarAuditoria("gConstkeyFinanDocuEliminar", String.Concat("Se Eliminaron los documentos del financiamiento : ", Entidad_Cliente.financiamiento_id))
                    End If
                End If
            End If

            If respuesta = 1 Then
                For Each documento As clbeOAC_Documento In Entidad_Cliente.documentos
                    respuesta = 0
                    mensaje = ""
                    documento.financiamiento_id = Entidad_Cliente.financiamiento_id

                    StrCadParametrosFinanDocu.Append("documento_id=" & documento.documento_id)
                    StrCadParametrosFinanDocu.Append(",financiamiento_id=" & documento.financiamiento_id)
                    StrCadParametrosFinanDocu.Append(",familia=" & documento.familia)
                    StrCadParametrosFinanDocu.Append(",fecha_emision=" & documento.fecha_emision)
                    StrCadParametrosFinanDocu.Append(",fecha_vencimiento=" & documento.fecha_vencimiento)
                    StrCadParametrosFinanDocu.Append(",moneda=" & documento.moneda)
                    StrCadParametrosFinanDocu.Append(",monto_disputa=" & documento.monto_disputa)
                    StrCadParametrosFinanDocu.Append(",monto_documento=" & documento.monto_documento)
                    StrCadParametrosFinanDocu.Append(",monto_final=" & documento.monto_final)
                    StrCadParametrosFinanDocu.Append(",numero_documento=" & documento.numero_documento)
                    StrCadParametrosFinanDocu.Append(",saldo_pendiente=" & documento.saldo_pendiente)
                    StrCadParametrosFinanDocu.Append(",tipo_documento=" & documento.tipo_documento)
                    StrCadParametrosFinanDocu.Append(",tipo_producto=" & documento.tipo_producto)

                    clbcFinanciamiento_OAC.registrar_Documento_OAC(documento, respuesta, mensaje)

                    If respuesta <> 1 Then
                        alerta.Append(documento.numero_documento & ".\n")
                    Else
                        log.Info("RegistrarFinanciamientoDocumento => " & StrCadParametrosFinanDocu.ToString)

                        Utils.WebRegistrarAuditoria("gConstkeyFinanDocuRegistrar", String.Concat("Se agrego el documento: ", documento.numero_documento, " al financiamiento : ", Entidad_Cliente.financiamiento_id))
                        Lista_Documentos.Add(documento)
                    End If
                Next

                If alerta.Length > 0 Then
                    MyAlert("No se pudo registrar los siguientes documentos.\n" & alerta.ToString & "\nEl financiamiento no se registro correctamente" & mensaje_validar)
                Else
                    txtestado_finan.Text = Entidad_Cliente.estado_financiamiento
                    ltrcodfinanciamiento.Text = Entidad_Cliente.financiamiento_id

                    MyAlert("Financiamiento registrado correctamente" & mensaje_validar)
                End If
            End If

        End If

        Catch ex As Exception
            log.Info("ctrlFinanciamiento_OAC.ascx - error en btnGrabar_Click => " & ex.Message)
            MyAlert("Error inesperado al grabar el registro")
        End Try

    End Sub

    Private Function validar(ByRef Entidad_Cliente As clbeOAC_Financiamiento, ByRef mensaje_validar As String) As Boolean

        Try

        Dim cadena As New StringBuilder
        Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC
        Dim oSeguridad As New clbcSeguridadNegocios

        Dim flag_exclusion_regla As Integer
        Dim regla As String

        Dim FechaEmision As DateTime

        Dim OpcionesPaginaUsuario, Metricas As New DataTable

        If Session("OPCION_SIAC") = "" Then
            OpcionesPaginaUsuario = oSeguridad.ListaOpcionesPaginaUsuario(Convert.ToInt32(Session("CodUsuario")), Convert.ToInt32(ConfigurationManager.AppSettings("CodAplicacion")))

            For Each registro As DataRow In OpcionesPaginaUsuario.Rows
                Select Case registro(0) 'campo clave de la opcion (abreviatura)
                    Case SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.OAC_EXCLUSION_REGLAS)
                        flag_exclusion_regla = 1
                End Select
            Next
        Else
            If Session("OPCION_SIAC") = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.OAC_EXCLUSION_REGLAS) Then
                flag_exclusion_regla = 1
            End If
        End If


        If IsNumeric(txtMontoDeuda.Text) = True And IsNumeric(txtmontocondonado.Text) And IsNumeric(txtCuotaInicial.Text) Then
            txtMontoFinanciado.Text = (Convert.ToDecimal(txtMontoDeuda.Text) - (Convert.ToDecimal(txtmontocondonado.Text) + Convert.ToDecimal(txtCuotaInicial.Text)))
        End If

        If IsNumeric(txtMontoFinanciado.Text) = True And IsNumeric(txtTotalCuotas.Text) = True Then
            If Convert.ToInt32(txtTotalCuotas.Text) = 0 Then
                txtValorCuota.Text = "0"
            Else
                txtValorCuota.Text = (Convert.ToDecimal(txtMontoFinanciado.Text) / Convert.ToInt32(txtTotalCuotas.Text)).ToString("F2")
            End If
        End If

        If txtMontoDeuda.Text <= 0 Then
            lblporcentaje.Text = ""
        Else
            lblporcentaje.Text = ((txtCuotaInicial.Text / txtMontoDeuda.Text) * 100).ToString("F2") & " %"
        End If



        If Trim(txtMontoDeuda.Text.Replace(" ", "")) <> "" Then
            If IsNumeric(txtMontoDeuda.Text) Then
                If Convert.ToDecimal(txtMontoDeuda.Text) <= 0 Then
                    cadena.Append(" - La deuda no puede ser menor o igual a cero.\n")
                Else
                                Entidad_Cliente.monto_deuda = Convert.ToDecimal(txtMontoDeuda.Text)
                            End If
            Else
                cadena.Append(" - La deuda tiene que ser un numero.\n")
            End If
        Else
            cadena.Append(" - La deuda tiene que ser un monto mayor a cero.\n")
        End If
        'Comentado de acuerdo a requerimiento de Roberto Sanchez correo 22/07/2013 JPL
        Entidad_Cliente.costo_financiamiento = 0

        If Entidad_Cliente.estado_cuenta.ToUpper = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.OAC_ESTADO_CLIENTE) Then
            If Trim(txtNroCuotaDesbloqueo.Text.Replace(" ", "")) <> "" Then
                If IsNumeric(txtNroCuotaDesbloqueo.Text) Then
                    If Convert.ToInt32(txtNroCuotaDesbloqueo.Text).ToString = txtNroCuotaDesbloqueo.Text Then
                        If Convert.ToInt32(txtNroCuotaDesbloqueo.Text) < -1 Then
                            cadena.Append(" - La cuota de desbloqueo tiene que ser mayor que -1.\n")
                        Else
                            Entidad_Cliente.cuota_desbloqueo = Convert.ToInt32(txtNroCuotaDesbloqueo.Text)
                        End If
                    Else
                        cadena.Append(" - La cuota de desbloqueo tiene que ser un numero entero.\n")
                    End If
                Else
                    cadena.Append(" - La cuota de desbloqueo tiene que ser un numero.\n")
                End If
            Else
                cadena.Append(" - La cuota de desbloqueo tiene que ser un numero entero mayor que -1.\n")
            End If
        End If

        If Trim(txtValorCuota.Text.Replace(" ", "")) <> "" Then
            If IsNumeric(txtValorCuota.Text) Then

                If Convert.ToDecimal(txtValorCuota.Text) <= 0 Then
                    cadena.Append(" - El valor de la cuota no puede ser menor o igual a cero.\n")
                Else
                    Entidad_Cliente.valor_cuotas = Convert.ToDecimal(txtValorCuota.Text)
                End If
            Else
                cadena.Append(" - El valor de la cuota tiene que ser un numero.\n")
            End If
        Else
            cadena.Append(" - El valor de la cuota tiene que ser un monto mayor a cero.\n")
        End If

        If Trim(txtTotalCuotas.Text.Replace(" ", "")) <> "" Then
            If IsNumeric(txtTotalCuotas.Text) Then
                If Convert.ToInt32(Convert.ToDouble(txtTotalCuotas.Text)).ToString = txtTotalCuotas.Text Then
                    If Convert.ToInt32(txtTotalCuotas.Text) < 0 Then
                        cadena.Append(" - El total de cuotas tiene que ser mayor a 0.\n")
                    Else
                            Entidad_Cliente.total_cuotas = Convert.ToInt32(txtTotalCuotas.Text)
                        End If
                Else
                    cadena.Append(" - El total de cuotas tiene que ser un numero entero.\n")
                End If
            Else
                cadena.Append(" - El total de cuotas tiene que ser un numero.\n")
            End If
        Else
            cadena.Append(" - El total de cuotas tiene que ser un numero entero mayor o igual a 0.\n")
        End If

        If Trim(txtCuotaInicial.Text.Replace(" ", "")) <> "" Then
            If IsNumeric(txtCuotaInicial.Text) Then
                If Convert.ToDecimal(txtCuotaInicial.Text) < 0 Then
                    cadena.Append(" - La cuota incial no puede ser menor a cero.\n")
                Else
                        Entidad_Cliente.monto_inicial = Convert.ToDecimal(txtCuotaInicial.Text)
                    End If
            Else
                cadena.Append(" - La cuota inicial tiene que ser un numero.\n")
            End If
        Else
            cadena.Append(" - La cuota inicial tiene que ser un monto mayor a cero.\n")
        End If

                    txtnrocuotareversion.Text = "0"
                    txtnrocuotareversion.ReadOnly = True

        If Trim(txtnrocuotareversion.Text.Replace(" ", "")) <> "" Then
            If IsNumeric(txtnrocuotareversion.Text) Then
                If Convert.ToInt32(txtnrocuotareversion.Text).ToString = txtnrocuotareversion.Text Then
                    If Convert.ToInt32(txtnrocuotareversion.Text) < 0 Then
                        cadena.Append(" - La cuota de reversion tiene que ser mayor a 0.\n")
                    Else
                        Entidad_Cliente.cuota_reversion = Convert.ToInt32(txtnrocuotareversion.Text)
                    End If
                Else
                    cadena.Append(" - La cuota de reversion tiene que ser un numero entero.\n")
                End If
            Else
                cadena.Append(" - La cuota de reversion tiene que ser un numero.\n")
            End If
        Else
            cadena.Append(" - La cuota de reversion tiene que ser un numero entero mayor o igual a 0.\n")
        End If

            If Trim(txtMontoFinanciado.Text.Replace(" ", "")) <> "" Then
                If IsNumeric(txtMontoFinanciado.Text) Then
                    If Convert.ToDecimal(txtMontoFinanciado.Text) <= 0 Then
                        cadena.Append(" - El monto a financiar no puede ser menor o igual a cero.\n")
                    Else
                                    Entidad_Cliente.monto_financiamiento = Convert.ToDecimal(txtMontoFinanciado.Text)
                                End If
                Else
                    cadena.Append(" - El monto a financiar tiene que ser un numero.\n")
                End If
            Else
                cadena.Append(" - El monto a financiar tiene que ser un monto mayor a cero.\n")
            End If

        If DateTime.TryParseExact(Trim(txtFechaEmision.Text), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, FechaEmision) = True Then
            Entidad_Cliente.fecha_emision = FechaEmision
        Else
            cadena.Append(" - La fecha de emisión es incorrecta.\n")
        End If

        If Trim(txtCodEmpleado.Text.Replace(" ", "")) = "" Then
            cadena.Append(" - El codigo de empleado no puede estar vacio.\n")
        Else
            Entidad_Cliente.usuario_registro = txtCodEmpleado.Text

            If Session("LOGIN_SIAC") = "" Then
                Entidad_Cliente.usuario_modificacion = Session("LOGIN")
            Else
                Entidad_Cliente.usuario_modificacion = Session("LOGIN_SIAC")
            End If

        End If

        If Trim(txtPuntoAtencion.Text.Replace(" ", "")) = "" Then
            cadena.Append(" - El punto de atencion no puede estar vacio.\n")
        Else
            Entidad_Cliente.punto_atencion = txtPuntoAtencion.Text
        End If

        If txtcomentario.Text.Length > 400 Then
            cadena.Append(" - El comentario no puede ser mayor a 400 caracteres, actualmente hay " & txtcomentario.Text.Length & " caracteres.\n")
        Else
        Entidad_Cliente.comentario_financiamiento = txtcomentario.Text
        End If

        If IsNumeric(txtNroCuotaDesbloqueo.Text) And IsNumeric(txtnrocuotareversion.Text) And IsNumeric(txtTotalCuotas.Text) Then
            If Convert.ToInt32(txtNroCuotaDesbloqueo.Text) > Convert.ToInt32(txtTotalCuotas.Text) Or Convert.ToInt32(txtnrocuotareversion.Text) > Convert.ToInt32(txtTotalCuotas.Text) Then
                cadena.Append(" - El total de cuotas tiene que ser mayor a la cuota de desbloqueo.\n")
            End If
        End If

        If Entidad_Cliente.documentos Is Nothing Then
            cadena.Append(" - No tiene documentos registrados en su financiamiento.\n")
        Else
            If Not Entidad_Cliente.documentos.Count > 0 Then
                cadena.Append(" - No tiene documentos registrados en su financiamiento.\n")
            End If
        End If


        If cadena.Length > 0 Then
            MyAlert("Verificar los siguientes puntos:\n" & cadena.ToString)
            Return False
        Else

            If flag_exclusion_regla <> 1 Then

                Dim var_tipo_producto, var_tipo_origen, pmensaje As String
                Dim flag_encontrado As Integer

                If Entidad_Cliente.documentos(0).tipo_producto = "M" Then
                    var_tipo_producto = "Masivo"
                Else
                    var_tipo_producto = "Corporativo"
                End If

                If Entidad_Cliente.origen = "SGA" Then
                    var_tipo_origen = "Fijo"
                Else
                    var_tipo_origen = "Movil"
                End If

                regla = ""

                clbcFinanciamiento_OAC.consultarReglasFinanciamiento_NoRoaming(var_tipo_origen + " " + var_tipo_producto, Convert.ToDecimal(txtMontoDeuda.Text), txtTotalCuotas.Text, ((txtCuotaInicial.Text / txtMontoDeuda.Text) * 100).ToString("F2"), regla, pmensaje, flag_encontrado)
                If flag_encontrado = 1 Then
                    Entidad_Cliente.regla = regla

                    If regla = "G" Then
                        ltrregla.Text = "General"
                    Else
                        If regla = "E" Then
                            ltrregla.Text = "Excepción"
                        Else
                            ltrregla.Text = ""
                        End If
                    End If
                    mensaje_validar = pmensaje
                    Return True
                Else
                    MyAlert(pmensaje)
                    Return False
                End If
            Else
            Return True
        End If

        End If

        Catch ex As Exception
            log.Info("ctrlFinanciamiento_OAC.ascx - error en validar => " & ex.Message)
            MyAlert("Error inesperado al validar los campos")
            Return False
        End Try

    End Function

    Private Sub MyAlert(ByVal pStrMensaje As String)
        Dim cadena As String
        cadena = "alert('" & pStrMensaje & "')"

        ScriptManager.RegisterStartupScript(upnlBotonera, upnlBotonera.GetType(), "alerta", cadena, True)

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        buscar()
        'ScriptManager.RegisterStartupScript(upnlCliente, upnlCliente.GetType(), "buscarCliente", "buscarCliente()", True)
    End Sub

    Private Sub btnImprimir_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnImprimir.Click

    End Sub

    Private Sub buscar()
        Session("ListaClientes") = Nothing
        Dim Entidad_Cliente = New clbeOAC_Financiamiento
        Dim Financiamiento_OAC = New clbcFinanciamiento_OAC
        Lista_Clientes_OAC = New List(Of clbeOAC_Financiamiento)
        Dim Lista_Documento As New List(Of clbeOAC_Documento)
        Dim Lista_Financiamiento As New List(Of clbeOAC_Financiamiento)
        Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC
        Dim id_cliente_seleccionado, tipo_producto_seleccionado, nro_documento_seleccionado, origen_seleccionado As String
        Dim codigo_respuesta, cant_registrados_sga, cant_vigentes_sga, cant_registrados_bscs, cant_vigentes_bscs, cant_vigentes_per_masivo_sga, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_bscs, cant_vigentes_per_corporativo_bscs As Integer

        Dim strCodeConsultaFinan As String = String.Empty 'Proy-40018

        Try
            If txtcodigo_cliente.Text = "" = True And txtidcliente.Text = "" Then
                ScriptManager.RegisterStartupScript(upnlCliente, upnlCliente.GetType(), "buscarCliente", "buscarCliente()", True)
                Exit Sub
            End If

            Entidad_Cliente.campo_busqueda = txtcodigo_cliente.Text + "|" + txtidcliente.Text
            StrCadParametros = String.Concat("Valor Busqueda = ", Entidad_Cliente.campo_busqueda)

            Entidad_Cliente.log4net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente => ", StrCadParametros)

            log.Info(Entidad_Cliente.log4net)
            Lista_Clientes_OAC = Financiamiento_OAC.consultarDatosCliente_OAC(Entidad_Cliente, 3) 'Busqueda por DNI y/o id Cliente 

            If Entidad_Cliente.respuesta = 0 Then
                If Lista_Clientes_OAC.Count > 0 Then
                    Dim mensaje_respuesta As String

                    If Lista_Clientes_OAC.Count = 1 Then
                        'Proy-40018 Inicio
                        'strCodeConsultaFinan = ConsultarFinancWS("2", Me.txtidcliente.Text, "P")
                        'If strCodeConsultaFinan <> "0" Then
                        '    Session("financiamiento_oac") = Nothing
                        '    limpiar_cabecera()
                        '    limpiar_detalle()
                        '    Return
                        'End If
                        ''Proy-40018 Fin

                        Lista_Financiamiento = Financiamiento_OAC.consultar_Financiamiento_OAC(Lista_Clientes_OAC(0).numero_documento, codigo_respuesta, mensaje_respuesta)

                        id_cliente_seleccionado = Lista_Clientes_OAC(0).id_cliente
                        tipo_producto_seleccionado = Lista_Clientes_OAC(0).tipo_producto
                        origen_seleccionado = Lista_Clientes_OAC(0).origen
                        nro_documento_seleccionado = txtcodigo_cliente.Text
                        clbcFinanciamiento_OAC.VALIDAR_CANT_FINAN(nro_documento_seleccionado, codigo_respuesta, mensaje_respuesta, cant_registrados_sga, cant_vigentes_sga, cant_registrados_bscs, cant_vigentes_bscs, cant_vigentes_per_masivo_sga, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_bscs, cant_vigentes_per_corporativo_bscs)

                        If Not Lista_Financiamiento Is Nothing Then
                            If Lista_Financiamiento.Count > 0 Then
                                If Lista_Financiamiento(0).estado_financiamiento <> "VIGENTE" And Lista_Financiamiento(0).estado_financiamiento <> "REGISTRADO" And Lista_Financiamiento(0).estado_financiamiento <> "PENDIENTE PAGO INICIAL" Then
                                    verificar(origen_seleccionado, cant_registrados_sga, tipo_producto_seleccionado, cant_vigentes_sga, cant_vigentes_bscs, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_sga, cant_registrados_bscs, cant_vigentes_per_corporativo_bscs, cant_vigentes_per_masivo_bscs)
                                Else
                                    Lista_Documento = clbcFinanciamiento_OAC.consultar_Documento_OAC(Lista_Financiamiento(0).financiamiento_id, codigo_respuesta, mensaje_respuesta)
                                    Lista_Financiamiento(0).documentos = Lista_Documento
                                    Session("financiamiento_oac") = Lista_Financiamiento(0)
                                    'mensaje.Text = "<script language='javascript'>aceptar();</script>"
                                    cargar_datos()
                                    Exit Sub
                                End If
                            Else
                                verificar(origen_seleccionado, cant_registrados_sga, tipo_producto_seleccionado, cant_vigentes_sga, cant_vigentes_bscs, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_sga, cant_registrados_bscs, cant_vigentes_per_corporativo_bscs, cant_vigentes_per_masivo_bscs)
                            End If
                        Else
                            verificar(origen_seleccionado, cant_registrados_sga, tipo_producto_seleccionado, cant_vigentes_sga, cant_vigentes_bscs, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_sga, cant_registrados_bscs, cant_vigentes_per_corporativo_bscs, cant_vigentes_per_masivo_bscs)
                        End If
                    Else
                        Session("ListaClientes") = Lista_Clientes_OAC
                        ScriptManager.RegisterStartupScript(upnlCliente, upnlCliente.GetType(), "buscarCliente", "buscarCliente()", True)
                        'CargarGrilla(Lista_Clientes_OAC, Lista_Financiamiento)
                    End If
                Else
                    'SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                    MyAlert("No se encuentra la cuenta buscada.")
                End If
            Else
                MyAlert("No se encuentra la cuenta buscada.")
                'SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
            End If
        Catch ex As Exception
            log.Info("Error en la busqueda de la cuenta => " & ex.Message)
            MyAlert("Error en la búsqueda de la cuenta")
            'SIOP.Utils.mensaje("Error en la busqueda de la cuenta")
        Finally
            Financiamiento_OAC = Nothing
        End Try
    End Sub

    Private Sub verificar(ByVal origen_seleccionado As String, ByVal cant_registrados_sga As Integer, ByVal tipo_producto_seleccionado As String, ByVal cant_vigentes_sga As Integer, ByVal cant_vigentes_bscs As Integer, ByVal cant_vigentes_per_corporativo_sga As Integer, ByVal cant_vigentes_per_masivo_sga As Integer, ByVal cant_registrados_bscs As Integer, ByVal cant_vigentes_per_corporativo_bscs As Integer, ByVal cant_vigentes_per_masivo_bscs As Integer)

        Session("financiamiento_oac") = Lista_Clientes_OAC(0)
        cargar_datos()

        'If origen_seleccionado = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.OAC_ORIGEN_SGA) Then
        '    If cant_registrados_sga > 0 Then
        '        'SIOP.Utils.mensaje(Me, "Ya existe un financiamiento en estado REGISTRADO para este cliente y origen.")
        '        MyAlert("Ya existe un financiamiento en estado REGISTRADO para este cliente y origen.")
        '    Else
        '        If tipo_producto_seleccionado = "CORPORATIVO" Then
        '            If cant_vigentes_sga < cant_vigentes_per_corporativo_sga Then
        '                Session("financiamiento_oac") = Lista_Clientes_OAC(0)
        '                cargar_datos()
        '                'mensaje.Text = "<script language='javascript'>aceptar();</script>"
        '                Exit Sub
        '            Else
        '                'SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos corporativos del SGA.")
        '                MyAlert("Se alcanzo el limite de registros vigentes para los productos corporativos del SGA.")
        '            End If
        '        Else
        '            If cant_vigentes_sga < cant_vigentes_per_masivo_sga Then
        '                Session("financiamiento_oac") = Lista_Clientes_OAC(0)
        '                cargar_datos()
        '                'mensaje.Text = "<script language='javascript'>aceptar();</script>"
        '                Exit Sub
        '            Else
        '                'SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos masivos del SGA.")
        '                MyAlert("Se alcanzo el limite de registros vigentes para los productos masivos del SGA.")
        '            End If
        '        End If
        '    End If
        'Else
        '    If cant_registrados_bscs > 0 Then
        '        'SIOP.Utils.mensaje(Me, "Ya existe un financiamiento en estado REGISTRADO para este cliente y origen.")
        '        MyAlert("Ya existe un financiamiento en estado REGISTRADO para este cliente y origen.")
        '    Else

        '        If tipo_producto_seleccionado = "CORPORATIVO" Then
        '            If cant_vigentes_bscs < cant_vigentes_per_corporativo_bscs Then
        '                Session("financiamiento_oac") = Lista_Clientes_OAC(0)
        '                cargar_datos()
        '                'mensaje.Text = "<script language='javascript'>aceptar();</script>"
        '                Exit Sub
        '            Else
        '                'SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos corporativos del BSCS.")
        '                MyAlert("Se alcanzo el limite de registros vigentes para los productos corporativos del BSCS.")
        '            End If
        '        Else
        '            If cant_vigentes_bscs < cant_vigentes_per_masivo_bscs Then
        '                Session("financiamiento_oac") = Lista_Clientes_OAC(0)
        '                cargar_datos()
        '                'mensaje.Text = "<script language='javascript'>aceptar();</script>"
        '                Exit Sub
        '            Else
        '                'SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos masivos del BSCS.")
        '                MyAlert("Se alcanzo el limite de registros vigentes para los productos masivos del BSCS.")
        '            End If
        '        End If
        '    End If
        'End If

    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender

    End Sub

    Protected Sub btnAnulacion_Click(sender As Object, e As EventArgs) Handles btnAnulacion.Click

        Try
            Dim Entidad_Cliente As clbeOAC_Financiamiento
            Entidad_Cliente = Session("financiamiento_oac")

            'Input
            Dim PV_CUSTOMER_ID = Entidad_Cliente.id_cliente
            Dim PV_ID_FIN = Entidad_Cliente.financiamiento_id
            Dim ESTADO_FIN = Entidad_Cliente.estado_financiamiento.ToUpper()

            Dim PI_ESTADO = ConfigurationManager.AppSettings("VALOR_ANULADO")
            Dim PI_COMENTARIO_ANUL = txtAnulaComentario.Text
            Dim PI_USUA_ANUL = String.Empty
            Dim PI_TIPO_ANUL = "SIOP"

            If Not HttpContext.Current.Session("LOGIN_SIAC") Is Nothing Then
                PI_USUA_ANUL = HttpContext.Current.Session("LOGIN_SIAC")
            Else
                If Not HttpContext.Current.Session("LOGIN") Is Nothing Then
                    PI_USUA_ANUL = HttpContext.Current.Session("LOGIN")
                End If
            End If
            'Obj
            Dim objFinanciamiento As New clbcFinanciamiento_SIOP
            'RPTA
            Dim XV_STATUS$ = String.Empty
            Dim PO_CODIGO_RESP% = 0
            Dim PO_MENS_RESP$ = String.Empty
            Dim PO_CANT_ANUL% = 0

            Dim anulaOAC As Boolean = False
            Dim anulaSIOP As Boolean = False
            Dim existeFinanOAC As Boolean = False

            Dim mensaje$ = String.Empty
            Dim tipo$ = "C"

            log.Info("Iniciando Proceso de Anulacion")
            log.Info("---------------------------------------------------------")

            'Obteniendo los Ajustes de SIOPDB para enviar a OAC - Falla 32477
            Dim obtieneAjuste As Boolean = False
            Dim PO_AJUSTES As String = String.Empty

            obtieneAjuste = objFinanciamiento.FINANSS_LISTA_AJUSTES_FIN(PV_ID_FIN, _
                                                                        PO_AJUSTES, _
                                                                        PO_CODIGO_RESP, _
                                                                        PO_MENS_RESP)

            If (obtieneAjuste = True And PO_CODIGO_RESP = "0") Then

            'Proceso anulacion OAC
            anulaOAC = objFinanciamiento.FINANSU_ANULA_FINAN_OAC(PV_CUSTOMER_ID, _
                                                                 PV_ID_FIN, _
                                                                     PO_AJUSTES, _
                                                                 XV_STATUS, _
                                                                 PO_MENS_RESP)
            'Validando si existe el Financiamiento en OAC
            If (XV_STATUS = "0") Then
                PI_TIPO_ANUL = "SIOP-OAC"
                existeFinanOAC = True
            End If

            'Validando si se anulo en OAC o no existe el Financiamiento en OAC
            If ((anulaOAC And XV_STATUS = "0" And existeFinanOAC) Or _
                    (existeFinanOAC = False And (XV_STATUS = "2" Or XV_STATUS = "-1" Or XV_STATUS = "3"))) Then

                    Dim oValor_Registrado As String = ConfigurationManager.AppSettings("FINAN_VALOR_REGISTRADO")
                    Dim oValor_Pendiente As String = ConfigurationManager.AppSettings("FINAN_VALOR_PENDIENTE")

                    If ((existeFinanOAC And XV_STATUS = "0") Or _
                        (XV_STATUS = 2 And ESTADO_FIN = oValor_Registrado Or ESTADO_FIN = oValor_Pendiente)) Then

                If (existeFinanOAC And XV_STATUS = "0") Then
                    log.Info("Se realizo la anulacion en OAC")
                        Else
                            log.Info("El estado de financiamiento de SIOP es " & ESTADO_FIN & " y no existe en OAC")
                        End If

                'Proceso anulacion SIOP
                anulaSIOP = objFinanciamiento.FINANSU_ANULA_FINAN_SIOP(PV_ID_FIN, _
                                                                       PV_CUSTOMER_ID, _
                                                                       PI_ESTADO, _
                                                                       PI_COMENTARIO_ANUL, _
                                                                       PI_USUA_ANUL, _
                                                                       PI_TIPO_ANUL, _
                                                                       PO_CANT_ANUL, _
                                                                       PO_CODIGO_RESP, _
                                                                       PO_MENS_RESP)
                If (anulaSIOP And PO_CODIGO_RESP = 0) Then
                    log.Info("Se realizo la anulacion en SIOPDB")
                        mensaje = "Se anuló correctamente"
                    txtNroAnulacion.Text = PO_CANT_ANUL.ToString()
                    btnAnulacion.Enabled = False
                            btnGrabar.Enabled = False
                Else 'Exception al anular SIOP
                        mensaje = "Ocurrio un error al Anular, intente nuevamente"
                    log.Info("Ocurrio un error al Anular en SIOPDB")
                    log.Info(PO_CODIGO_RESP & " - " & PO_MENS_RESP)
                    tipo = "I"
                End If

                ElseIf (XV_STATUS = "-1") Then
                    log.Info(PO_MENS_RESP)
                    mensaje = "Ocurrio un error al Anular, intente nuevamente"
                ElseIf (XV_STATUS = "2") Then
                    log.Info("El financiamiento no existe en OAC")
                    mensaje = "El financiamiento no existe en OAC"
                    ElseIf (XV_STATUS = "3") Then
                        log.Info(PO_MENS_RESP)
                        mensaje = PO_MENS_RESP
                        tipo = "I"
                End If

            Else 'Exception al anular OAC
                mensaje = "Ocurrio un error al Anular, intente nuevamente"
                log.Info("Ocurrio un error al Anular en OAC")
                log.Info(PO_CODIGO_RESP & " - " & PO_MENS_RESP)
                tipo = "I"
            End If


            Else
                mensaje = "Ocurrio un error al Anular, intente nuevamente"
                log.Info("Ocurrio un error al Obtener los Ajustes de SIOPDB")
                log.Info(PO_CODIGO_RESP & " - " & PO_MENS_RESP)
                tipo = "I"
            End If

    
            log.Info("Termino del Proceso Anulacion")
            log.Info("---------------------------------------------------------")


            MyAlert(mensaje)

        Catch ex As Exception
            log.Info("ctrlFinanciamiento_OAC.ascx - error al anular => " & ex.Message)
            MyAlert("Error al anular")
        End Try

    End Sub

End Class