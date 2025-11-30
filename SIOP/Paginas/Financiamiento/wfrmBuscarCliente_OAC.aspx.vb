Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmBuscarCliente_OAC
    Inherits System.Web.UI.Page

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmBuscarCliente_OAC))
    Private Lista_Clientes_OAC As List(Of clbeOAC_Financiamiento) = Nothing
    Dim StrCadParametros As String

    Private Sub wfrmBuscarCliente_OAC_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If Not Page.IsPostBack Then
        'btnAceptar.Enabled = False
        'Session("lista_financiamiento_oac") = Nothing
        'End If
        If Not Page.IsPostBack Then
            If Session("ListaClientes") Is Nothing Then
                btnAceptar.Enabled = False
                Session("lista_financiamiento_oac") = Nothing
                busqueda.Visible = True
            Else
                busqueda.Visible = False
                CargarInformacionClientes()
            End If
        End If
    End Sub

    Private Sub CargarInformacionClientes()
        Dim Financiamiento_OAC = New clbcFinanciamiento_OAC
        Lista_Clientes_OAC = New List(Of clbeOAC_Financiamiento)
        Dim Lista_Financiamiento As New List(Of clbeOAC_Financiamiento)
        Dim mensaje_respuesta As String
        Dim codigo_respuesta As Integer
        Lista_Clientes_OAC = Session("ListaClientes")
        txtBuscar.Text = Lista_Clientes_OAC(0).numero_documento
        Lista_Financiamiento = Financiamiento_OAC.consultar_Financiamiento_OAC(Lista_Clientes_OAC(0).numero_documento, codigo_respuesta, mensaje_respuesta)

        CargarGrilla(Lista_Clientes_OAC, Lista_Financiamiento)

        btnAceptar.Enabled = True
    End Sub

    Private Sub buscar()

        Dim Entidad_Cliente = New clbeOAC_Financiamiento
        Dim Financiamiento_OAC = New clbcFinanciamiento_OAC
        Lista_Clientes_OAC = New List(Of clbeOAC_Financiamiento)
        Dim tipo_documento As Int32
        Dim valor As String
        Dim Lista_Financiamiento As New List(Of clbeOAC_Financiamiento)

        Try

            If txtBuscar.Text.Trim = "" Then
                SIOP.Utils.mensaje(Me, "Ingrese un valor para la busqueda")
                Exit Sub
            End If

            Entidad_Cliente.campo_busqueda = txtBuscar.Text.Trim
            StrCadParametros = String.Concat("Valor Busqueda = ", Entidad_Cliente.campo_busqueda)

            Entidad_Cliente.log4net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente => ", StrCadParametros)

            log.Info(Entidad_Cliente.log4net)

            
            'Lista_Clientes_OAC = Financiamiento_OAC.consultarDatosCliente_OAC(Entidad_Cliente, tipo_documento)
            Lista_Clientes_OAC = Financiamiento_OAC.consultarDatosCliente_OAC(Entidad_Cliente, Convert.ToInt32(ddlTipo.SelectedValue))

            If Entidad_Cliente.respuesta = 0 Then
                If Lista_Clientes_OAC.Count > 0 Then

                    Dim mensaje_respuesta As String
                    Dim codigo_respuesta As Integer

                    Lista_Financiamiento = Financiamiento_OAC.consultar_Financiamiento_OAC(Lista_Clientes_OAC(0).numero_documento, codigo_respuesta, mensaje_respuesta)

                    CargarGrilla(Lista_Clientes_OAC, Lista_Financiamiento)

                    btnAceptar.Enabled = True
                Else
                    CargarGrilla(Lista_Clientes_OAC, Nothing)
                    SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                    btnAceptar.Enabled = False
                End If
            Else
                SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                CargarGrilla(Lista_Clientes_OAC, Nothing)
                btnAceptar.Enabled = False
            End If

        Catch ex As Exception
            gvClientes.DataSource = Nothing
            gvClientes.DataBind()

            log.Info("wfrmBuscarCliente_OAC.aspx - Error en buscar => " & ex.Message)
            SIOP.Utils.mensaje(Me, "Error inesperado en la busqueda de la cuenta")
        Finally
            Financiamiento_OAC = Nothing
        End Try
    End Sub

    Private Sub CargarGrilla(ByVal Lista_OAC As List(Of clbeOAC_Financiamiento), ByVal Lista_SIOP As List(Of clbeOAC_Financiamiento))

        Try

        'Dim Lista_Final = New List(Of clbeOAC_Financiamiento)
        Dim cont_vigentes, cont_registrados As Integer

        For Each Elemento_OAC As clbeOAC_Financiamiento In Lista_OAC

            For Each Elemento_SIOP As clbeOAC_Financiamiento In Lista_SIOP

                'If Elemento_OAC.id_cliente = Elemento_SIOP.id_cliente And Elemento_OAC.tipo_producto = Elemento_SIOP.tipo_producto Then
                If Elemento_OAC.id_cliente = Elemento_SIOP.id_cliente Then

                    Elemento_OAC.financiamiento_id = Elemento_SIOP.financiamiento_id
                    Elemento_OAC.monto_deuda = Elemento_SIOP.monto_deuda
                    Elemento_OAC.fecha_registro = Elemento_SIOP.fecha_registro
                    Elemento_OAC.costo_financiamiento = Elemento_SIOP.costo_financiamiento
                    Elemento_OAC.monto_inicial = Elemento_SIOP.monto_inicial
                    Elemento_OAC.cuota_desbloqueo = Elemento_SIOP.cuota_desbloqueo
                    Elemento_OAC.fecha_bloqueo = Elemento_SIOP.fecha_bloqueo
                    Elemento_OAC.monto_condonacion = Elemento_SIOP.monto_condonacion
                    Elemento_OAC.flag_condonacion = Elemento_SIOP.flag_condonacion
                    Elemento_OAC.cuota_reversion = Elemento_SIOP.cuota_reversion
                    Elemento_OAC.monto_financiamiento = Elemento_SIOP.monto_financiamiento
                    Elemento_OAC.total_cuotas = Elemento_SIOP.total_cuotas
                    Elemento_OAC.valor_cuotas = Elemento_SIOP.valor_cuotas
                    Elemento_OAC.cuotas_pagadas = Elemento_SIOP.cuotas_pagadas
                    Elemento_OAC.flag_roaming = Elemento_SIOP.flag_roaming
                    Elemento_OAC.estado_financiamiento = Elemento_SIOP.estado_financiamiento
                    Elemento_OAC.flag_estado = Elemento_SIOP.flag_estado
                    Elemento_OAC.usuario_registro = Elemento_SIOP.usuario_registro
                    Elemento_OAC.usuario_modificacion = Elemento_SIOP.usuario_modificacion
                    Elemento_OAC.punto_atencion = Elemento_SIOP.punto_atencion
                    Elemento_OAC.comentario_financiamiento = Elemento_SIOP.comentario_financiamiento
                    Elemento_OAC.regla = Elemento_SIOP.regla

                    Select Case Elemento_OAC.estado_financiamiento
                        Case "REGISTRADO"
                            cont_registrados += 1
                        Case "PENDIENTE PAGO INICIAL"
                            cont_registrados += 1
                        Case "VIGENTE"
                            cont_vigentes += 1
                    End Select

                        Elemento_OAC.fecha_emision = Elemento_SIOP.fecha_emision

                End If
            Next
        Next

        cant_registrados.Value = cont_registrados
        cant_vigentes.Value = cont_vigentes

        Session("lista_financiamiento_oac") = Lista_OAC

        gvClientes.DataSource = Lista_OAC
        gvClientes.DataBind()

        Catch ex As Exception
            log.Info("wfrmBuscarCliente_OAC.aspx - Error en CargarGrilla => " & ex.Message)
            SIOP.Utils.mensaje(Me, "Error inesperado al cargar los resultados")
        End Try

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        buscar()
    End Sub

    Protected Sub btnAceptar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAceptar.Click
        Try
        Dim id_cliente_seleccionado, tipo_producto_seleccionado, nro_documento_seleccionado, origen_seleccionado As String
        Dim flag As Int16 = 0
        Dim mensaje_respuesta As String
        Dim codigo_respuesta, cant_registrados_sga, cant_vigentes_sga, cant_registrados_bscs, cant_vigentes_bscs, cant_vigentes_per_masivo_sga, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_bscs, cant_vigentes_per_corporativo_bscs As Integer
        'Dim Lista_Financiamiento As New List(Of clbeOAC_Financiamiento)
        Dim Lista_Documento As New List(Of clbeOAC_Documento)
        Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC

        If Request.Form("rdbselect") Is Nothing Then
            SIOP.Utils.mensaje(Me, "Por favor seleccione una opcion.")
            Exit Sub
        End If

        id_cliente_seleccionado = Request.Form("rdbselect").Split("||")(0)
        tipo_producto_seleccionado = Request.Form("rdbselect").Split("||")(2)
        origen_seleccionado = Request.Form("rdbselect").Split("||")(4)
        nro_documento_seleccionado = Request.Form("rdbselect").Split("||")(6)

        Lista_Clientes_OAC = Session("lista_financiamiento_oac")

        For Each Elemento_OAC As clbeOAC_Financiamiento In Lista_Clientes_OAC
            'If Elemento_OAC.id_cliente = id_cliente_seleccionado And Elemento_OAC.origen = origen_seleccionado And Elemento_OAC.tipo_producto = tipo_producto_seleccionado Then
            If Elemento_OAC.id_cliente = id_cliente_seleccionado Then

                'clbcFinanciamiento_OAC.VALIDAR_CANT_FINAN(nro_documento_seleccionado, codigo_respuesta, mensaje_respuesta, cant_registrados_sga, cant_vigentes_sga, cant_registrados_bscs, cant_vigentes_bscs, cant_vigentes_per_masivo_sga, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_bscs, cant_vigentes_per_corporativo_bscs)

                If Elemento_OAC.estado_financiamiento <> "VIGENTE" And Elemento_OAC.estado_financiamiento <> "REGISTRADO" And Elemento_OAC.estado_financiamiento <> "PENDIENTE PAGO INICIAL" Then
                                    Session("financiamiento_oac") = Elemento_OAC
                                    mensaje.Text = "<script language='javascript'>aceptar();</script>"
                                    Exit Sub

                    'If origen_seleccionado = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.OAC_ORIGEN_SGA) Then
                    '    If cant_registrados_sga > 0 Then
                    '        SIOP.Utils.mensaje(Me, "Ya existe un financiamiento en estado REGISTRADO para este cliente y origen.")
                    '    Else
                    '        If tipo_producto_seleccionado = "CORPORATIVO" Then
                    '            If cant_vigentes_sga < cant_vigentes_per_corporativo_sga Then
                    '                Session("financiamiento_oac") = Elemento_OAC
                    '                mensaje.Text = "<script language='javascript'>aceptar();</script>"
                    '                Exit Sub
                    '            Else
                    '                SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos corporativos del SGA.")
                    '            End If
                    '        Else
                    '            If cant_vigentes_sga < cant_vigentes_per_masivo_sga Then
                    '                Session("financiamiento_oac") = Elemento_OAC
                    '                mensaje.Text = "<script language='javascript'>aceptar();</script>"
                    '                Exit Sub
                    '            Else
                    '                SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos masivos del SGA.")
                    '            End If
                    '        End If
                    '    End If
                    'Else
                    '    If cant_registrados_bscs > 0 Then
                    '        SIOP.Utils.mensaje(Me, "Ya existe un financiamiento en estado REGISTRADO para este cliente y origen.")
                    '    Else

                    '        If tipo_producto_seleccionado = "CORPORATIVO" Then
                    '            If cant_vigentes_bscs < cant_vigentes_per_corporativo_bscs Then
                    '                Session("financiamiento_oac") = Elemento_OAC
                    '                mensaje.Text = "<script language='javascript'>aceptar();</script>"
                    '                Exit Sub
                    '            Else
                    '                SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos corporativos del BSCS.")
                    '            End If
                    '        Else
                    '            If cant_vigentes_bscs < cant_vigentes_per_masivo_bscs Then
                    '                Session("financiamiento_oac") = Elemento_OAC
                    '                mensaje.Text = "<script language='javascript'>aceptar();</script>"
                    '                Exit Sub
                    '            Else
                    '                SIOP.Utils.mensaje(Me, "Se alcanzo el limite de registros vigentes para los productos masivos del BSCS.")
                    '            End If
                    '        End If
                    '    End If
                    'End If
                    
                Else
                    Lista_Documento = clbcFinanciamiento_OAC.consultar_Documento_OAC(Elemento_OAC.financiamiento_id, codigo_respuesta, mensaje_respuesta)
                    Elemento_OAC.documentos = Lista_Documento
                    Session("financiamiento_oac") = Elemento_OAC
                    mensaje.Text = "<script language='javascript'>aceptar();</script>"
                    Exit Sub
                End If
            End If
        Next
        Catch ex As Exception
            log.Info("wfrmBuscarCliente_OAC.aspx - Error en btnAceptar_Click => " & ex.Message)
            SIOP.Utils.mensaje(Me, "Error inesperado al cargar el cliente seleccionado")
        End Try
    End Sub

    Protected Sub ddlTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlTipo.SelectedIndexChanged
        If ddlTipo.SelectedValue.ToString.Equals("1") Then
            txtBuscar.MaxLength = 20
        Else
            txtBuscar.MaxLength = 60
        End If

    End Sub
End Class