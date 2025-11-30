Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Partial Class wfrmPagosLDI
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"
    Private StrCadParametros As String = String.Empty
    Private SeEjecuto As Boolean = False
    Private Ls_Pagos As List(Of clbeCliente) = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmPagosLDI))
    Private MsgScript As String = String.Empty
    Private _lblcodigo As System.Web.UI.WebControls.Label = Nothing
    Private _lblEstado As System.Web.UI.WebControls.Label = Nothing
    Private _lblnroReciboOld As System.Web.UI.WebControls.Label = Nothing
    Private _lblnroFacturaClaro As System.Web.UI.WebControls.Label = Nothing
    Private _lblidTransaccion As System.Web.UI.WebControls.Label = Nothing
    'AGAYOSO 06/07/2013 INI -- se agregan las variables nuevas para OAC
    Private _lblFechaPago As System.Web.UI.WebControls.Label = Nothing
    Private _lblnroFacturaExternaLdi As System.Web.UI.WebControls.Label = Nothing
    Private _lblnombreBanco As System.Web.UI.WebControls.Label = Nothing
    Private _monto As Decimal = Nothing
    'AGAYOSO 06/07/2013 FIN -- se agregan las variables nuevas para OAC
    Private Ejecutado As Boolean = False
    Private Fila As Int32 = 0
    Private Numeral As Int32 = 0
    Private P_Item As String = String.Empty
    Private FrmOrigen As Object = Nothing
    Private MyBoton As System.Web.UI.WebControls.ImageButton = Nothing
    Private MyLabel As System.Web.UI.WebControls.Label = Nothing
    'AGAYOSO 18/04/2013 INI -- Se agregan las clases nuevas para OAC
    Dim FechaInicioOAC As Date = Nothing
    Dim FechaPago As Date = Nothing
    'AGAYOSO 23/10/2013 -- SE CREA LA VARIABLE QUE ALMACENARA EL VALOR DEL FLAG DE OAC
    Private flagOAC As Integer = 0

    'AGAYOSO 18/04/2013 FIN -- Se agregan las clases nuevas para OAC
    Private Property par_Parametro1() As Object
        Get
            Return Session("_#par_Parametro1")
        End Get
        Set(ByVal value As Object)
            Session("_#par_Parametro1") = value
        End Set
    End Property
    Private Property par_Parametro2() As Object
        Get
            Return Session("_#par_Parametro2")
        End Get
        Set(ByVal value As Object)
            Session("_#par_Parametro2") = value
        End Set
    End Property
    Private Property par_Parametro3() As Object
        Get
            Return Session("_#par_Parametro3")
        End Get
        Set(ByVal value As Object)
            Session("_#par_Parametro3") = value
        End Set
    End Property
    Private Property par_PagosLdi() As Object
        Get
            Return Session("_#wfrmPagosLDI")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmPagosLDI") = value
        End Set
    End Property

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
    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvPagosLDI.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.VisualizarBoton()

    End Sub
    Protected Sub Evento_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs) Handles gvPagosLDI.RowDeleting

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        Try
            If hddValidacion.Value <> "OK" Then
                Return
            End If
            _lblEstado = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblEstado"), System.Web.UI.WebControls.Label)
            If _lblEstado Is Nothing Then
                Return
            End If

            If String.Compare(_lblEstado.Text, "Y") = 0 Then
                SIOP.Utils.mensaje(Me, "El pago ya esta eliminado")
                Return
            End If

            _lblcodigo = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblcodigo"), System.Web.UI.WebControls.Label)
            _lblnroFacturaClaro = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblnroFacturaClaro"), System.Web.UI.WebControls.Label)
            _lblidTransaccion = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblidTransaccion"), System.Web.UI.WebControls.Label)
            _lblnroReciboOld = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblnroReciboOld"), System.Web.UI.WebControls.Label)
            _lblFechaPago = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblfechaPago"), System.Web.UI.WebControls.Label) 'AGAYOSO 06/07/2013
            _lblnroFacturaExternaLdi = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblnroFacturaExternaLdi"), System.Web.UI.WebControls.Label) 'AGAYOSO 11/07/2013
            _lblnombreBanco = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("lblnombreBanco"), System.Web.UI.WebControls.Label) 'AGAYOSO 15/07/2013
            _monto = Me.gvPagosLDI.Rows(e.RowIndex).Cells(10).Text 'AGAYOSO 15/07/2013
            MyBoton = TryCast(Me.gvPagosLDI.Rows(e.RowIndex).FindControl("btnEliminar"), System.Web.UI.WebControls.ImageButton)

            If _lblcodigo Is Nothing OrElse String.IsNullOrEmpty(_lblcodigo.Text) Then
                SIOP.Utils.mensaje(Me, "No existe código del cliente")
                Return
            ElseIf _lblnroFacturaClaro Is Nothing OrElse String.IsNullOrEmpty(_lblnroFacturaClaro.Text) Then
                SIOP.Utils.mensaje(Me, "No existe Factura Claro Asociada")
                Return
            ElseIf _lblidTransaccion Is Nothing OrElse String.IsNullOrEmpty(_lblidTransaccion.Text) Then
                SIOP.Utils.mensaje(Me, "No existe Nro referencia")
                Return
            ElseIf _lblnroReciboOld Is Nothing OrElse String.IsNullOrEmpty(_lblnroReciboOld.Text) Then
                SIOP.Utils.mensaje(Me, "No existe ID pago")
                Return
                'AGAYOSO 06/07/2013 ini -- Se agregan las validaciones de los labels nuevos
            ElseIf _lblFechaPago Is Nothing OrElse String.IsNullOrEmpty(_lblFechaPago.Text) Then
                SIOP.Utils.mensaje(Me, "No existe fecha de pago")
                Return
            ElseIf _lblnroFacturaExternaLdi Is Nothing OrElse String.IsNullOrEmpty(_lblnroFacturaExternaLdi.Text) Then
                SIOP.Utils.mensaje(Me, "No existe Numero de factura LDI")
                Return
            ElseIf _lblnombreBanco Is Nothing OrElse String.IsNullOrEmpty(_lblnombreBanco.Text) Then
                SIOP.Utils.mensaje(Me, "No existe nombre de banco")
                Return
                'AGAYOSO 06/07/2013 fin -- Se agregan las validaciones de los labels nuevos
            End If

            Call Me.Eliminar()

            If SeEjecuto Then
                MyBoton.Visible = False
            End If

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("PagosLDI_Eliminar", ex.Message.ToString))
        End Try

    End Sub
    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If IsPostBack Then
            Call Me.RecargaPagina()
        Else
            Call Me.Inicializar()
        End If

    End Sub

#End Region

#Region "--- Metodos ---"

    Private Sub VisualizarBoton()

        For Each Row As GridViewRow In Me.gvPagosLDI.Rows

            MyBoton = CType(Row.FindControl("btnEliminar"), System.Web.UI.WebControls.ImageButton)
            MyLabel = CType(Row.FindControl("lblEstado"), System.Web.UI.WebControls.Label)

            If MyBoton Is Nothing OrElse MyLabel Is Nothing Then
                Continue For
            End If

            If String.Compare(MyLabel.Text, "Y") = 0 Then
                MyBoton.Visible = False
            Else
                MyBoton.Visible = True
            End If

        Next

    End Sub

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "ctl00$MainContent$btnBuscar"
                Call Me.LLamarBotonBuscar()
            Case "ctl00$MainContent$btnLimpiar"
                Call Me.Limpiar()
        End Select

    End Sub

    Private Sub Buscar()
        Dim Clientes As New clbeCliente
        Dim EstadoCuenta As New clbcEstadoCuenta
        Ls_Pagos = New List(Of clbeCliente)

        Dim c_consulta As New Consultas

        Clientes.codigo = c_consulta.GetCustomerxCustCode("2", Trim(par_Parametro1))
        Clientes.fechaInicio = par_Parametro2
        Clientes.fechaFinal = par_Parametro3
        StrCadParametros = String.Concat("codigo = ", Clientes.codigo, ", fechainicio = ", Clientes.fechaInicio, ", fechafinal = ", Clientes.fechaFinal)
        Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("PagosLDI_Buscar", StrCadParametros)

        log.Info(Clientes.cadenaLog4Net)
        Ls_Pagos = EstadoCuenta.consultarPagosOld(Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionBuscarPagoAnulacion", String.Concat("Buscar Pagos LDI Cliente : ", StrCadParametros))
        WebBase.SaveAudit("TrxAnulacionPagos", String.Format("Buscar Pagos LDI Cliente : {0}", StrCadParametros)) 'IDEA-141929 RU01

        If Not SeEjecuto Then
            If Clientes.respuesta <> 0 Then
                SIOP.Utils.mensaje(Me, Clientes.msgError)
            ElseIf Ls_Pagos Is Nothing OrElse Ls_Pagos.Count = 0 Then
                SIOP.Utils.mensaje(Me, "¡ No se encontraron Datos ... !")
            End If
        End If

        If Ls_Pagos Is Nothing OrElse Ls_Pagos.Count = 0 Then
            Me.pnlCabezera.Visible = Boolean.FalseString
        Else
            Ls_Pagos = OrdenarPagos(Ls_Pagos)
            Me.pnlCabezera.Visible = Boolean.TrueString
            Me.lblRazSocial.Text = Ls_Pagos.First.nombres
            Me.lblCiclo.Text = Ls_Pagos.First.cicloFacturacion
        End If

        par_PagosLdi = Ls_Pagos
        Call Me.CargarPagosLDI()

    End Sub

    Private Sub CargarPagosLDI()

        Ls_Pagos = New List(Of clbeCliente)
        Ls_Pagos = par_PagosLdi

        Me.gvPagosLDI.DataSource = Ls_Pagos
        Me.gvPagosLDI.DataBind()

    End Sub

    Private Sub Limpiar()

        Me.txtCodigo.Text = String.Empty
        Me.txtFecDesde.Text = String.Empty
        Me.txtFecHasta.Text = String.Empty
        Me.lblRazSocial.Text = String.Empty
        Me.lblCiclo.Text = String.Empty
        Me.pnlCabezera.Visible = Boolean.FalseString
        par_PagosLdi = Nothing
        gvPagosLDI.DataSource = par_PagosLdi
        gvPagosLDI.DataBind()

    End Sub

    Private Sub Eliminar()

        Dim Clientes As New clbeCliente
        Dim EstadoCuenta As New clbcEstadoCuenta
        Dim pagoWS As clbeInOut = New clbeInOut
        Dim nepagoWS As clbcInOut = New clbcInOut

        'AGAYOSO 23/10/2013 -- SE AGREGA EL LLAMADO AL NUEVO METODO PARA OBTENER FLAGOAC
        ObtieneFlagOAC()

        Clientes.codigo = _lblcodigo.Text
        Clientes.nroFacturaClaro = _lblnroFacturaClaro.Text
        Clientes.idTransaccion = _lblidTransaccion.Text
        Clientes.nroReciboOld = _lblnroReciboOld.Text
        'AGAYOSO 06/07/2013 INI -- Se llenan las variables nuevas
        Clientes.FecPago = _lblFechaPago.Text
        Clientes.nombreBanco = _lblnombreBanco.Text
        'AGAYOSO 06/07/2013 FIN -- Se llenan las variables nuevas
        Clientes.usuario = Session("LOGIN")
        StrCadParametros = String.Concat("codigo = ", Clientes.codigo, ", nroFacturaClaro = ", Clientes.nroFacturaClaro, ", idTransaccion = ", Clientes.idTransaccion, ", nroReciboOld = ", Clientes.nroReciboOld, ", usuario = ", Clientes.usuario)
        Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("PagosLDI_Eliminar", StrCadParametros)

        log.Info(Clientes.cadenaLog4Net)
        'AGAYOSO 06/07/2013 INI --Se llenan los parametros que se van a enviar a OAC y a SIOP
        FechaPago = CDate(Clientes.FecPago)
        FechaInicioOAC = CDate(System.Configuration.ConfigurationManager.AppSettings("FechaInicioOAC"))
        'AGAYOSO 23/10/2013 -- SE AGREGA LA CONDICION DE FLAGOAC
        If (flagOAC = 1 And FechaPago > FechaInicioOAC) Then
            pagoWS.pCodAplicacion = System.Configuration.ConfigurationManager.AppSettings("CodAplicacionCOBIL")
            pagoWS.pExtorno = System.Configuration.ConfigurationManager.AppSettings("ExtornoLDI")
            Dim fec As String
            fec = Now().ToString.Substring(6, 4) + "-" + Now().ToString.Substring(3, 2) + "-" + Now().ToString.Substring(0, 2)
            pagoWS.pFechaHora = fec + "T00:00:00.001-05:00"
            pagoWS.pNroOperacion = nepagoWS.consultarSequencial(4)
            pagoWS.pFechaHoraOrig = Convert.ToDateTime(Clientes.FecPago)
            Dim iposicion As Integer
            iposicion = Clientes.idTransaccion.IndexOf("/")
            If iposicion >= 0 Then
                pagoWS.pNroOperCobOrig = Clientes.idTransaccion.Substring(0, iposicion)
            Else
                pagoWS.pNroOperCobOrig = Clientes.idTransaccion
            End If

            pagoWS.Usuanu = Session("LOGIN")
            pagoWS.fecConc = Now()
            pagoWS.CodCli = _lblcodigo.Text
            pagoWS.CtaBan = txtCodigo.Text
            pagoWS.NroDocumento = _lblnroFacturaExternaLdi.Text
            pagoWS.pNroReferencia = _lblnroFacturaClaro.Text
            pagoWS.Observaciones = _lblnombreBanco.Text
            pagoWS.Monto = _monto
            pagoWS.CodTipoFuente = System.Configuration.ConfigurationManager.AppSettings("CodTipoFuenteA")
            pagoWS = nepagoWS.anularPagoWS(pagoWS)
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", String.Concat("Se anulo el Pago LDI Cliente : ", StrCadParametros))

            WebBase.SaveAudit("TrxAnulacionPagos", String.Format("Se anulo el Pago LDI Cliente : {0}", StrCadParametros)) 'IDEA-141929 RU01

            If pagoWS.resultado = 0 Then
                SeEjecuto = Boolean.TrueString
                pagoWS = nepagoWS.PagoLDI(pagoWS)
                MsgScript = "Se anuló el pago correctamente"
            Else
                SeEjecuto = Boolean.FalseString
                MsgScript = pagoWS.MsgError
            End If
        Else
            Clientes = EstadoCuenta.anulacionPagosLdi(Clientes)
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionAnulacionPago", String.Concat("Se elimino el Pago LDI Cliente : ", StrCadParametros))

            WebBase.SaveAudit("TrxAnulacionPagos", String.Format("Se anulo el Pago LDI Cliente : {0}", StrCadParametros)) 'IDEA-141929 RU01

            If Clientes.respuesta = 0 Then
                SeEjecuto = Boolean.TrueString
                MsgScript = "Se anuló el pago correctamente"
            Else
                SeEjecuto = Boolean.FalseString
                MsgScript = Clientes.msgError
            End If
        End If

        SIOP.Utils.mensaje(Me, MsgScript)

    End Sub

    Private Sub Inicializar()

        Call Me.VerificarDatosPorRetorno()

    End Sub

    Private Sub VerificarDatosPorRetorno()


        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If Not (Not String.IsNullOrEmpty(__EVENTTARGET) AndAlso _
                __EVENTTARGET = "ctl00$MainContent$btnRegresar") Then
            Return
        End If

        FrmOrigen = New Object
        FrmOrigen = Page.PreviousPage

        If FrmOrigen Is Nothing Then Return

        Me.txtCodigo.Text = FrmOrigen.par_Codigo
        Me.txtFecDesde.Text = FrmOrigen.par_FecDesde
        Me.txtFecHasta.Text = FrmOrigen.par_FecHasta

        If String.IsNullOrEmpty(Me.txtCodigo.Text) OrElse _
           String.IsNullOrEmpty(Me.txtFecDesde.Text) OrElse _
           String.IsNullOrEmpty(Me.txtFecHasta.Text) Then
            Return
        End If

        Call Me.Buscar()

    End Sub

    Private Sub LLamarBotonBuscar()

        If String.Compare(Me.hddValidacion.Value, "0") <> 0 Then Return

        Try
            par_Parametro1 = txtCodigo.Text
            par_Parametro2 = txtFecDesde.Text
            par_Parametro3 = txtFecHasta.Text
            Call Me.Buscar()
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("PagosLDI_Buscar", ex.Message.ToString))
        End Try

    End Sub

    'AGAYOSO 23/10/2013 -- SE CREA EL NUEVO METODO PARA OBTENER EL FLAG DE OAC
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

#End Region

#Region "--- Funciones ---"

    Private Function OrdenarPagos(ByVal Lista As List(Of clbeCliente)) As List(Of clbeCliente)
        Try
            Dim lResult As List(Of clbeCliente) = Nothing
            Dim lSort As System.Collections.Generic.IEnumerable(Of clbeCliente)

            lResult = New List(Of clbeCliente)
            lSort = From Tabla In Lista Order By CInt(Tabla.nroReciboOld) Ascending

            lResult = lSort.ToList

            Return lResult
        Catch ex As Exception
            Return Lista
        End Try
    End Function

#End Region

End Class
