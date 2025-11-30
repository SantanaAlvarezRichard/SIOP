Imports System.Web
Imports System.Web.Services
Imports System.Web.Script.Serialization
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class Financiamiento
    Implements System.Web.IHttpHandler, IReadOnlySessionState

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(Financiamiento))
    Dim jsonSerializer As New JavaScriptSerializer()
    Dim response$
    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        Try

            Dim Proceso% = Integer.Parse(context.Request.Form("proceso"))
            Select Case Proceso
                Case 1
                    Listar(context)
                    Exit Select
                Case 2
                    Buscar(context)
                    Exit Select
                Case 3
                    Anular(context)
                    Exit Select
            End Select

        Catch ex As Exception
            context.Response.Write(jsonSerializer.Serialize(ENMessage.GetMessage("E", ex.Message)))
        End Try

    End Sub

    Private Sub Listar(ByVal context As HttpContext)
        Dim pTipo = context.Request.Form.Get("pTipo")
        Dim pValor = context.Request.Form.Get("pValor")

        Dim oLista As New List(Of clbeFinanciamientoSIOP)
        Dim objFinanciamiento As New clbcFinanciamiento_SIOP
        Dim tipo$ = "C"
        If (Trim(pTipo) = String.Empty) Then
            tipo = "I"
            response = "Debe seleccionar un valor"
        ElseIf (Trim(pValor) = String.Empty) Then
            tipo = "I"
            response = "Debes digitar un valor"
        Else
            Dim PO_CODIGO_RESP% = 0
            Dim PO_MENS_RESP$ = String.Empty
            oLista = objFinanciamiento.FINANSS_LISTA_FINAN_SIOP(pTipo, _
                                                                pValor, _
                                                                PO_CODIGO_RESP, _
                                                                PO_MENS_RESP)
            If (oLista Is Nothing Or oLista.Count = 0) Then
                tipo = "I"
                response = ConfigurationManager.AppSettings("MSG_NODATA_ANULACION")
            Else
                response = jsonSerializer.Serialize(oLista)
            End If
        End If
        context.Response.Write(jsonSerializer.Serialize(ENMessage.GetMessage(tipo, response)))
    End Sub
    Private Sub Buscar(ByVal context As HttpContext)
        Dim pidFinanciamiento = context.Request.Form.Get("pidFinanciamiento")

        Dim oFinanciamiento As New clbeFinanciamientoSIOPDet
        Dim objFinanciamiento As New clbcFinanciamiento_SIOP
        Dim tipo$ = "C"
        If (Trim(pidFinanciamiento) = String.Empty) Then
            tipo = "I"
            response = "Debe digitar el idfinanciamiento"
        Else
            Dim PO_CODIGO_RESP% = 0
            Dim PO_MENS_RESP$ = String.Empty
            oFinanciamiento = objFinanciamiento.FINANSS_BUSCA_FINAN_SIOP(pidFinanciamiento, _
                                                                         PO_CODIGO_RESP, _
                                                                         PO_MENS_RESP)
            If (oFinanciamiento Is Nothing) Then
                tipo = "I"
                response = ConfigurationManager.AppSettings("MSG_NODATA_ANULACION")
            Else
                Dim FLG_CUOTACANCELADA As Boolean = False

                'Flag para ver si se validara la cuota en OAC
                Dim oValidaCuota As String = ConfigurationManager.AppSettings("VALIDAR_CUOTA_OAC")
                If (oValidaCuota = "1") Then
                    Proceso_CuotasSIOP(pidFinanciamiento, _
                                       oFinanciamiento.SIOPTV_CODI_CLI, _
                                       FLG_CUOTACANCELADA)
                End If

                If (FLG_CUOTACANCELADA = True) Then
                    tipo = "I"
                    response = ConfigurationManager.AppSettings("MSG_ACT_VIGENTE")
                Else
                    response = jsonSerializer.Serialize(oFinanciamiento)
                End If

            End If
        End If
        context.Response.Write(jsonSerializer.Serialize(ENMessage.GetMessage(tipo, response)))
    End Sub
    Private Sub Anular(ByVal context As HttpContext)
        'Input
        Dim PV_CUSTOMER_ID = context.Request.Form.Get("hdCustomerId")
        Dim PV_ID_FIN = context.Request.Form.Get("hdidFinanciamiento")
        Dim PI_ESTADO = ConfigurationManager.AppSettings("VALOR_ANULADO")
        Dim PI_COMENTARIO_ANUL = context.Request.Form.Get("txtComentarios")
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

                'Proy 32477 -Falla
                Dim oValor_Registrado As String = ConfigurationManager.AppSettings("FINAN_VALOR_REGISTRADO")
                Dim oValor_Pendiente As String = ConfigurationManager.AppSettings("FINAN_VALOR_PENDIENTE")
                Dim ESTADO_FIN As String = String.Empty
                Dim oFinanciamiento As New clbeFinanciamientoSIOPDet
                Dim PO_MES_RESP_BUSCA As String = String.Empty
                oFinanciamiento = objFinanciamiento.FINANSS_BUSCA_FINAN_SIOP(PV_ID_FIN, _
                                                                             PO_CODIGO_RESP, _
                                                                             PO_MES_RESP_BUSCA)

                If Not (oFinanciamiento Is Nothing) Then
                    ESTADO_FIN = oFinanciamiento.SIOPTV_ESTA_FIN
                End If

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
                        mensaje = "Se anuló correctamente" & " - " & PO_CANT_ANUL.ToString()
                    Else 'Exception al anular SIOP
                        mensaje = "Ocurrio un error al Anular, intente nuevamente"
                        log.Info("Ocurrio un error al Anular en SIOPDB")
                        log.Info(PO_CODIGO_RESP & " - " & PO_MENS_RESP)
                        tipo = "I"
                    End If

                ElseIf (XV_STATUS = "-1") Then
                    log.Info(PO_MENS_RESP)
                    mensaje = "Ocurrio un error al Anular, intente nuevamente"
                    tipo = "I"
                ElseIf (XV_STATUS = "2") Then
                    log.Info("El financiamiento no existe en OAC")
                    mensaje = "El financiamiento no existe en OAC"
                    tipo = "I"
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

        response = mensaje
        context.Response.Write(jsonSerializer.Serialize(ENMessage.GetMessage(tipo, response)))

    End Sub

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

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class