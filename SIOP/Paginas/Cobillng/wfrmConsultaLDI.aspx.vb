Imports System
Imports System.Web
Imports System.Web.SessionState
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.Diagnostics.Contracts
Imports Claro.SIOP.Common
Imports log4net

Partial Class wfrmConsultaLDI

    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmConsultaLDI))
    Private Ls_Factura As List(Of clbeCuentaCorriente) = Nothing
    Private Ls_Pago As List(Of clbeCuentaCorriente) = Nothing
    Private Contador As Int32 = 0
    Private Structure TipoDoc
        Const Factura As String = "FACTURA"
        Const Pago As String = "PAGO"
    End Structure
    Private Seccion_Parm As List(Of String) = Nothing
    Private MsgScript As String = String.Empty
    Private TotalFacturas As Decimal = Decimal.Zero
    Private TotalPagos As Decimal = Decimal.Zero
    Private PagOrigen As Object = Nothing
    Private CadReporte As StringBuilder = Nothing
    Public ReadOnly Property par_Tipo() As String
        Get
            Return Me.lblTipo.Text
        End Get
    End Property
    Public ReadOnly Property par_Telefono() As String
        Get
            Return Me.lblNroTelefono.Text
        End Get
    End Property
    Private Property p_LdiFactura() As Object
        Get
            Return Session("_$LdiFactura")
        End Get
        Set(ByVal value As Object)
            Session("_$LdiFactura") = value
        End Set
    End Property
    Private Property p_LdiPago() As Object
        Get
            Return Session("_$LdiPago")
        End Get
        Set(ByVal value As Object)
            Session("_$LdiPago") = value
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

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            Call Me.Inicializar()
        End If

        Me.sm.RegisterPostBackControl(Me.btnExportarFactura)
        Me.sm.RegisterPostBackControl(Me.btnExportarPago)

    End Sub

    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExportarFactura.Click, btnExportarPago.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnExportarFactura Then
            Call Me.Exportar(TipoDoc.Factura)
        ElseIf sender Is btnExportarPago Then
            Call Me.Exportar(TipoDoc.Pago)
        End If

    End Sub

#End Region

#Region "--- Metodos ---"

    Private Sub Inicializar()

        Try
            PagOrigen = New Object
            PagOrigen = Page.PreviousPage
            If PagOrigen Is Nothing Then Return
            lblCodcliente.Text = PagOrigen.par_CodCliente
            lblRazSocial.Text = PagOrigen.par_RazSocial
            lblTipo.Text = PagOrigen.par_tipo
            lblNroTelefono.Text = PagOrigen.par_telefono
            lblIdCliente.Text = PagOrigen.par_IdCliente
            Call Me.BuscarConsultaLdiF(lblIdCliente.Text)
            Call Me.BuscarConsultaLdiP(lblIdCliente.Text)

            WebBase.SaveAudit("gConstkeyConsultasBuscarEECCLDI", String.Format("Consultar Estado de Cuenta LDI Facturas")) 'IDEA-141929 RU01
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsultaLDI_Inicializar", ex.Message.ToString))
        End Try

    End Sub

    Private Sub BuscarConsultaLdiF(ByVal NumeroCuenta As String)

        If String.IsNullOrEmpty(NumeroCuenta) Then
            Return
        End If

        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta

        Entidad.Clientes.flag = "1"
        Entidad.Clientes.numeroCuenta = NumeroCuenta
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("BuscarConsultaLdiF", _
                                                           "flag = " & Entidad.Clientes.flag & _
                                                           ", numeroCuenta = " & NumeroCuenta)

        Me.Ls_Factura = New List(Of clbeCuentaCorriente)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Me.Ls_Factura = Negocio.EstadoCuenta.consultarEstadoCuentaLdi(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarEECCLDI", String.Concat("Consultar Estado de Cuenta LDI Facturas : flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

        If Ls_Factura Is Nothing OrElse Ls_Factura.Count = 0 Then
            Me.lblMsgErrorFactura.Visible = Boolean.TrueString
        Else
            Contador = 0
            Call OrdenarPrevio("F", Ls_Factura)
            Ls_Factura.ForEach(AddressOf ForEach)
            TotalFacturas = Ls_Factura.Sum(Function(rpt As clbeCuentaCorriente) rpt.importePendiente)
            Me.lblTotalFactura.Text = String.Format("{0:0.00}", TotalFacturas)
            Me.pnlFactura.Visible = Boolean.TrueString
        End If

        p_LdiFactura = Ls_Factura

        Call Me.CargarConsultaLdiF()

    End Sub

    Private Sub BuscarConsultaLdiP(ByVal NumeroCuenta As String)

        If String.IsNullOrEmpty(NumeroCuenta) Then
            Return
        End If

        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta

        Entidad.Clientes.flag = "2"
        Entidad.Clientes.numeroCuenta = NumeroCuenta
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("BuscarConsultaLdiF", _
                                                   "flag = " & Entidad.Clientes.flag & _
                                                   ", numeroCuenta = " & NumeroCuenta)

        Me.Ls_Pago = New List(Of clbeCuentaCorriente)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Me.Ls_Pago = Negocio.EstadoCuenta.consultarEstadoCuentaLdi(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarEECCLDI", String.Concat("Consultar Estado de Cuenta LDI Pagos : flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

        If Ls_Pago Is Nothing OrElse Ls_Pago.Count = 0 Then
            Me.lblMsgErrorPago.Visible = Boolean.TrueString
        Else
            Contador = 0
            Call OrdenarPrevio("P", Ls_Pago)
            Ls_Pago.ForEach(AddressOf ForEach)
            TotalPagos = Ls_Pago.Sum(Function(rpt As clbeCuentaCorriente) rpt.importePendiente)
            Me.lblTotalPago.Text = String.Format("{0:0.00}", TotalPagos)
            Me.pnlPago.Visible = Boolean.TrueString
        End If

        p_LdiPago = Ls_Pago

        Call Me.CargarConsultaLdiP()

    End Sub

    Private Sub CargarConsultaLdiF()

        Me.Ls_Factura = New List(Of clbeCuentaCorriente)
        Ls_Factura = p_LdiFactura

        Me.gvFacturas.DataSource = Ls_Factura
        Me.gvFacturas.DataBind()

    End Sub

    Private Sub CargarConsultaLdiP()

        Me.Ls_Pago = New List(Of clbeCuentaCorriente)
        Ls_Pago = p_LdiPago

        Me.gvPagos.DataSource = Ls_Pago
        Me.gvPagos.DataBind()

    End Sub

    Private Sub ForEach(ByVal Rpt As clbeCuentaCorriente)

        If Rpt Is Nothing Then
            Return
        End If

        If Rpt.importePendiente < 0 Then
            Rpt.importePendiente *= -1
        End If

        Contador += 1
        Rpt.item = Contador

    End Sub

    Private Sub Exportar(ByVal Flag As String)

        If String.Compare(Me.hddValidacion.Value, "0") <> 0 Then Return

        If Not ValidarReporte(Flag) Then
            SIOP.Utils.mensaje(Me, "No existen " & IIf(Flag = TipoDoc.Factura, "facturas", "pagos") & " para exportar")
            Return
        End If

        Try
            CadReporte = New StringBuilder

            Select Case Flag
                Case TipoDoc.Factura
                    CadReporte.Append(Me.CadReporteFactura())
                Case TipoDoc.Pago
                    CadReporte.Append(Me.CadReportePagos())
            End Select

            SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasExportarEECCLDI", "Exportar Estado de Cuenta Facturas y Pagos LDI")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, String.Concat("EstadoCuenta", IIf(Flag = TipoDoc.Factura, "Factura", "Pago")))

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsultaLDI_Exportar", ex.Message.ToString))
        End Try

    End Sub

    Private Sub OrdenarPrevio(ByVal Tipo As String, ByRef Rpt As List(Of clbeCuentaCorriente))

        If String.IsNullOrEmpty(Tipo) Then
            Return
        End If

        Dim lSort As System.Collections.Generic.IEnumerable(Of clbeCuentaCorriente)

        If String.Compare(Tipo, "F") = 0 Then
            lSort = From Tabla In Rpt Order By CDate(Tabla.fechaEmision) Ascending
        Else
            lSort = From Tabla In Rpt Order By CDate(Tabla.fechaPago) Ascending
        End If

        Rpt = lSort.ToList


    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function ValidarReporte(ByVal Flag As String) As Boolean

        Dim lResult As Boolean = Boolean.FalseString
        If String.IsNullOrEmpty(Flag) Then
            Return lResult
        End If

        Select Case Flag
            Case TipoDoc.Factura
                Me.Ls_Factura = New List(Of clbeCuentaCorriente)
                Ls_Factura = p_LdiFactura
                If Ls_Factura Is Nothing Then
                    Call Me.BuscarConsultaLdiF(lblIdCliente.Text)
                End If
                If Ls_Factura Is Nothing OrElse Ls_Factura.Count = 0 Then
                    Return lResult
                End If
            Case TipoDoc.Pago
                Me.Ls_Pago = New List(Of clbeCuentaCorriente)
                Ls_Pago = p_LdiPago
                If Ls_Pago Is Nothing Then
                    Call Me.BuscarConsultaLdiP(lblIdCliente.Text)
                End If
                If Ls_Pago Is Nothing OrElse Ls_Pago.Count = 0 Then
                    Return lResult
                End If
        End Select

        lResult = Boolean.TrueString

        Return lResult

    End Function

    Private Function CadReporteFactura() As String

        Dim lResult As New StringBuilder

        lResult.Append("<TABLE>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='11' style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
        lResult.Append("Estado de Cuenta LDI - Facturas")
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='2'>")
        lResult.Append("Código :")
        lResult.Append("</TD>")
        lResult.Append("<TD colspan='9' style='font-weight: bold'>")
        lResult.Append(lblCodcliente.Text)
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='2'>")
        lResult.Append("Nombre / Razón Social :")
        lResult.Append("</TD>")
        lResult.Append("<TD colspan='9' style='font-weight: bold'>")
        lResult.Append(lblRazSocial.Text)
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("<TR>")
        lResult.Append("<TD>")
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("</TABLE>")

        lResult.Append("<TABLE border='1px'>")
        REM ----------------------
        lResult.Append("<TR>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro.</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Detalle</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Factura Claro Asociada</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Factura LDI</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Operador Larga Distancia</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Registro</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Emisión</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Vencimiento</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto Facturado</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto no Exigible</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe Pendiente</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Transferido para cobranza</TD>")
        lResult.Append("</TR>")

        For Each Rpt As clbeCuentaCorriente In Ls_Factura
            lResult.Append("<tr>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.item & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.detalle & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nroFacturaClaro & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nroFacturaExternaLdi & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.OperadorLdi & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaRegistro & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaEmision & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaVencimiento & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.montoFacturado & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.montoNoExigible & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.importePendiente & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.transferido & "</td>")
            lResult.Append("</tr>")
        Next

        lResult.Append("</TABLE>")

        Return lResult.ToString

    End Function

    Private Function CadReportePagos() As String

        Dim lResult As New StringBuilder

        lResult.Append("<TABLE>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='12' style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
        lResult.Append("Estado de Cuenta LDI - Pagos")
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='2'>")
        lResult.Append("Código :")
        lResult.Append("</TD>")
        lResult.Append("<TD colspan='9' style='font-weight: bold'>")
        lResult.Append(lblCodcliente.Text)
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='2'>")
        lResult.Append("Nombre / Razón Social :")
        lResult.Append("</TD>")
        lResult.Append("<TD colspan='9' style='font-weight: bold'>")
        lResult.Append(lblRazSocial.Text)
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("<TR>")
        lResult.Append("<TD>")
        lResult.Append("</TD>")
        lResult.Append("</TR>")
        lResult.Append("</TABLE>")

        lResult.Append("<TABLE border='1px'>")
        REM ----------------------
        lResult.Append("<TR>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro.</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Detalle</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Factura Claro Asociada</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Factura LDI</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro Referencia de Pago</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Operador Larga Distancia</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Registro</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Descripción de pago</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe Pago</TD>")
        lResult.Append("</TR>")

        For Each Rpt As clbeCuentaCorriente In Ls_Pago
            lResult.Append("<tr>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.item & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.detalle & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nroFacturaClaro & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nroFacturaExternaLdi & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nroReciboOld & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.OperadorLdi & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaRegistro & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaPago & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nombreBanco & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.importePendiente & "</td>")
            lResult.Append("</tr>")
        Next

        lResult.Append("</TABLE>")

        Return lResult.ToString

    End Function

#End Region

End Class
