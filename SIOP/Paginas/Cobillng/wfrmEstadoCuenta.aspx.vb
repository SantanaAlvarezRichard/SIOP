Imports System
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports log4net

Partial Class wfrmEstadoCuenta

    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmEstadoCuenta))
    Private MsgScript As String = String.Empty
    Private Fila As Int32 = 0
    Private Numeral As Int32 = 0

    Private Ls_Cabezera As List(Of clbeCliente) = Nothing
    Private Ls_Detalle As List(Of clbeCliente) = Nothing
    Private Contador As Int32 = 0
    Private Seccion_Parm As List(Of String) = Nothing
    Private nSaldo As Decimal = Decimal.Zero
    Private FrmOrigen As Object = Nothing
    Private CadReporte As StringBuilder = Nothing

    'AGAYOSO 27/08/2013
    Private flagOAC As Integer = 0
    Private Ls_CabezeraWS As List(Of clbeInOut) = Nothing
    Private Ls_Factura As List(Of clbeCuentaCorriente) = Nothing
    Private Ls_Pago As List(Of clbeCuentaCorriente) = Nothing
    Private TotalFacturas As Decimal = Decimal.Zero
    Private TotalPagos As Decimal = Decimal.Zero
    Private Structure TipoDoc
        Const Factura As String = "FACTURA"
        Const Pago As String = "PAGO"
    End Structure
    Private act As String = ""
    Private desp As String = ""
    Private susp As String = ""
    Private codres As String = String.Empty
    Private desres As String = String.Empty

    Private Structure TipoBusqueda
        Const Telefono As String = "T"
        Const Cuenta As String = "C"
        'agayoso 27/08/2013
        Const CusId As String = "I"
    End Structure
    Public ReadOnly Property par_CodCliente() As String
        Get
            Return Me.lblCodCliente.Text
        End Get
    End Property
    Public ReadOnly Property par_RazSocial() As String
        Get
            Return Me.lblRazSocial.Text
        End Get
    End Property
    Public ReadOnly Property par_tipo() As String
        Get
            Return Me.ddlTipoBusqueda.SelectedValue
        End Get
    End Property
    Public ReadOnly Property par_telefono() As String
        Get
            Return Me.txtNroTelefono.Text
        End Get
    End Property
    Public ReadOnly Property par_IdCliente() As String
        Get
            Return Me.lblIdCliente.Text
        End Get
    End Property
    Private Property PropListaEstadoCuenta() As Object
        Get
            Return Session("_$wfrmEstadoCuentaxDetalle")
        End Get
        Set(ByVal value As Object)
            Session("_$wfrmEstadoCuentaxDetalle") = value
        End Set
    End Property
    Private Property PropSortitem() As String
        Get
            Return ViewState("SortEstadoCuenta_item")
        End Get
        Set(ByVal value As String)
            ViewState("SortEstadoCuenta_item") = value
        End Set
    End Property
    Private Property PropSortTipoDoc() As String
        Get
            Return ViewState("SortEstadoCuenta_tipoDoc")
        End Get
        Set(ByVal value As String)
            ViewState("SortEstadoCuenta_tipoDoc") = value
        End Set
    End Property
    Private Property PropSortfechaRegistro() As String
        Get
            Return ViewState("SortEstadoCuenta_fechaRegistro")
        End Get
        Set(ByVal value As String)
            ViewState("SortEstadoCuenta_fechaRegistro") = value
        End Set
    End Property
    Private Property PropSortfechaEmision() As String
        Get
            Return ViewState("SortEstadoCuenta_fechaEmision")
        End Get
        Set(ByVal value As String)
            ViewState("SortEstadoCuenta_fechaEmision") = value
        End Set
    End Property

    'agayoso 27/08/2013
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

#Region "--- Funciones ---"

    Private Function Where_Detalle(ByVal Rpt As clbeCliente) As Boolean

        Dim lResult As Boolean = Boolean.FalseString
        If Rpt Is Nothing Then
            Return lResult
        End If

        If String.Compare(Rpt.tipoDoc, "Factura") = 0 Then lResult = Boolean.TrueString

        Return lResult

    End Function

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder

        With lResult
            .Append("<TABLE>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD colspan='10' style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
            .Append("Estado de Cuenta")
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Código :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left' >")
            .Append(lblCodCliente.Text)
            .Append("</TD>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("IdCliente :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblIdCliente.Text)
            .Append("</TD>")
            .Append("<TD style='font-weight: bold'>")
            .Append("Credit Score :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' align='left'>")
            .Append(lblCredScore.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Tipo de Cliente :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblTipoCliente.Text)
            .Append("</TD>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Activación :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblActivacion.Text)
            .Append("</TD>")
            .Append("<TD style='font-weight: bold'>")
            .Append("Saldo Final :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' align='left'>")
            .Append(lblSalFin.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Razón Social :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblRazSocial.Text)
            .Append("</TD>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Estado :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblEstado.Text)
            .Append("</TD>")
            .Append("<TD style='font-weight: bold'>")
            .Append("Act. :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' align='left'>")
            .Append(lblAct.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Provincia :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblProvincia.Text)
            .Append("</TD>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Tipo de Pago :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblTipoPago.Text)
            .Append("</TD>")
            .Append("<TD style='font-weight: bold'>")
            .Append("Susp :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' align='left'>")
            .Append(lblSusp.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Ciclo :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblCiclo.Text)
            .Append("</TD>")
            .Append("<TD colspan='2' style='font-weight: bold'>")
            .Append("Linea de Credito :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' colspan='2' align='left'>")
            .Append(lblLimCred.Text)
            .Append("</TD>")
            .Append("<TD style='font-weight: bold'>")
            .Append("Desp :")
            .Append("</TD>")
            .Append("<TD style='mso-number-format: \@' align='left'>")
            .Append(lblDes.Text)
            .Append("</TD>")
            .Append("</TR>")
            .Append("<TR>")
            .Append("<TD>")
            .Append("</TD>")
            .Append("</TR>")
            .Append("</TABLE>")
            .Append("<TABLE border='1px'>")
            .Append("<TR>")
            .Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro.</TD>")
            .Append("<TD style='width: 100px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Detalle</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Documento</TD>")
            .Append("<TD style='width: 250px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Descripción de Pago</TD>")
            .Append("<TD style='width: 110px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fec. Registro</TD>")
            .Append("<TD style='width: 110px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fec. Emisión</TD>")
            .Append("<TD style='width: 110px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fec. Venc</TD>")
            .Append("<TD style='width: 90px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cargos</TD>")
            .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Abonos</TD>")
            .Append("<TD style='width: 90px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Saldos</TD>")
            .Append("</TR>")

            For Each Rpt As clbeCliente In Ls_Detalle
                lResult.Append("<tr>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.item & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.tipoDoc & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.numeroDoc & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=left>" & Rpt.descripcionPago & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaRegistro & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaEmision & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaVencimiento & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.importePendiente & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.abono & "</td>")
                lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.saldo & "</td>")
                lResult.Append("</tr>")
            Next

            .Append("</TABLE>")

        End With

        Return lResult.ToString

    End Function

    Private Function OrdenarLista(ByVal Expresion As String, ByVal Orden As String) As List(Of clbeCliente)

        Dim lResult As List(Of clbeCliente) = Nothing
        Dim lSort As System.Collections.Generic.IEnumerable(Of clbeCliente)

        If String.IsNullOrEmpty(Expresion) OrElse String.IsNullOrEmpty(Orden) Then
            Return lResult
        End If

        lResult = New List(Of clbeCliente)
        lSort = Nothing

        If Expresion = "item" Then
            If Orden = "Asc" Then
                lSort = From Tabla In Ls_Detalle Order By Tabla.item Ascending
            Else
                lSort = From Tabla In Ls_Detalle Order By Tabla.item Descending
            End If
        End If
        If Expresion = "tipoDoc" Then
            If Orden = "Asc" Then
                lSort = From Tabla In Ls_Detalle Order By Tabla.tipoDoc Ascending
            Else
                lSort = From Tabla In Ls_Detalle Order By Tabla.tipoDoc Descending
            End If
        End If
        If Expresion = "fechaRegistro" Then
            If Orden = "Asc" Then
                lSort = From Tabla In Ls_Detalle Order By CDate(Tabla.fechaRegistro) Ascending
            Else
                lSort = From Tabla In Ls_Detalle Order By CDate(Tabla.fechaRegistro) Descending
            End If
        End If
        If Expresion = "fechaEmision" Then
            If Orden = "Asc" Then
                lSort = From Tabla In Ls_Detalle Order By CDate(Tabla.fechaEmision) Ascending
            Else
                lSort = From Tabla In Ls_Detalle Order By CDate(Tabla.fechaEmision) Descending
            End If
        End If

        lResult = lSort.ToList

        Return lResult

    End Function

    'agayoso 27/08/2013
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
        lResult.Append(lblCodCliente.Text)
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
        lResult.Append(lblCodCliente.Text)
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

#End Region

#Region "--- Metodos ---"

    Private Sub ExportarPagina()

        If String.Compare(lblCodCliente.Text, String.Empty) = 0 Then
            Return
        End If

        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarCadReporte())
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasExportarEECC", "Exportar Estado de Cuenta LDI")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "EstadoCuenta")
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(Utils.RetornarCadenaLog4Net("EstadoCuenta_Exportar", ex.Message.ToString))
        End Try

    End Sub

    Private Sub Limpiar()

        With Me
            .lblIdCliente.Text = String.Empty
            .lblCodCliente.Text = String.Empty
            .lblTipoCliente.Text = String.Empty
            .lblRazSocial.Text = String.Empty
            .lblProvincia.Text = String.Empty
            .lblCiclo.Text = String.Empty
            .lblActivacion.Text = String.Empty
            .lblEstado.Text = String.Empty
            .lblTipoPago.Text = String.Empty
            .lblLimCred.Text = String.Empty
            .lblCredScore.Text = String.Empty
            .lblSalFin.Text = String.Empty
            .lblAct.Text = String.Empty
            .lblSusp.Text = String.Empty
            .lblDes.Text = String.Empty
            .pnlCabezera.Visible = False
            .pnlDetalle.Visible = False
            .Ls_Detalle = New List(Of clbeCliente)
            PropListaEstadoCuenta = Nothing
            'agayoso
            .gvEstadoCuenta.DataSource = Ls_Detalle
            .gvEstadoCuenta.DataBind()
        End With

    End Sub

    Private Sub Inicializar()

        Me.txtNroTelefono.Attributes.Add("onkeydown", "EnterTextBox()")
        Me.pnlCabezera.Visible = Boolean.FalseString
        Me.pnlDetalle.Visible = Boolean.FalseString
        Call Me.CambiarBusqueda()
        Call Me.VerificarDatosPorRetorno()
        Call Me.MostrarPantalla()
    End Sub

    Private Sub BuscarEstadoCuenta(ByVal Tipo As Short)
        Limpiar()
        ObtieneFlagOAC()
        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Negocio.InOut = New clbcInOut
        If flagOAC = 0 Then
            If Tipo = 1 Then

                Entidad.Clientes.flag = IIf(ddlTipoBusqueda.SelectedIndex = 0, TipoBusqueda.Telefono, TipoBusqueda.Cuenta)
                Entidad.Clientes.numeroCuenta = txtNroTelefono.Text
                Entidad.Clientes.cadenaLog4Net = Utils.RetornarCadenaLog4Net("EstadoCuenta_Cabezera", String.Concat("flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

                Me.Ls_Cabezera = New List(Of clbeCliente)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                Me.Ls_Cabezera = Negocio.EstadoCuenta.consultarPostPagoCabezera(Entidad.Clientes)
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarEECC", String.Concat("Buscar Estado de Cuenta LDI Cabezera : flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

                Session("_$wfrmEstadoCuentaxCabezera") = Me.Ls_Cabezera

            End If

            If Tipo = 2 Then

                Entidad.Clientes.flag = IIf(ddlTipoBusqueda.SelectedIndex = 0, TipoBusqueda.Telefono, TipoBusqueda.Cuenta)
                Entidad.Clientes.numeroCuenta = txtNroTelefono.Text
                Entidad.Clientes.cadenaLog4Net = Utils.RetornarCadenaLog4Net("EstadoCuenta_Detalle", String.Concat("flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

                Me.Ls_Detalle = New List(Of clbeCliente)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                Me.Ls_Detalle = Negocio.EstadoCuenta.consultarPostPagoDetalle(Entidad.Clientes)
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarEECC", String.Concat("Buscar Estado de Cuenta LDI Detalle : flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

                PropListaEstadoCuenta = Me.Ls_Detalle

            End If

        ElseIf flagOAC = 1 Then
            If Tipo = 1 Then

                'AGAYOSO 27/08/2013
                'Entidad.Clientes.flag = IIf(ddlTipoBusqueda.SelectedIndex = 0, TipoBusqueda.Telefono, TipoBusqueda.Cuenta)
                If (ddlTipoBusqueda.SelectedIndex = 0) Then
                    Entidad.Clientes.flag = TipoBusqueda.Telefono
                ElseIf (ddlTipoBusqueda.SelectedIndex = 1) Then
                    Entidad.Clientes.flag = TipoBusqueda.CusId
                ElseIf (ddlTipoBusqueda.SelectedIndex = 2) Then
                    Entidad.Clientes.flag = TipoBusqueda.Cuenta
                Else
                    Entidad.Clientes.flag = TipoBusqueda.Cuenta
                End If

                Entidad.Clientes.numeroCuenta = txtNroTelefono.Text
                Entidad.Clientes.cadenaLog4Net = Utils.RetornarCadenaLog4Net("EstadoCuenta_Cabezera", String.Concat("flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))
                'AGAYOSO 27/08/2013
                Me.Ls_Cabezera = New List(Of clbeCliente)
                Me.Ls_CabezeraWS = New List(Of clbeInOut)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                'AGAYOSO 27/08/2013
                If (Entidad.Clientes.flag = "T" Or Entidad.Clientes.flag = "C") Then
                    Me.Ls_Cabezera = Negocio.EstadoCuenta.consultarPostPagoCabezera(Entidad.Clientes)
                    If Me.Ls_Cabezera.Count > 0 Then
                        Me.Ls_CabezeraWS = Negocio.InOut.consultaEstadoCuentaWS(Ls_Cabezera.Item(0).numeroCuenta, "", "", "MOVIL", codres, desres)
                    Else
                        'AGAYOSO 02/10/2013
                        Session("_$wfrmEstadoCuentaxCabezera") = Nothing
                        Session("_$wfrmEstadoCuentaxCabezeraWS") = Nothing
                        Limpiar()
                        SIOP.Utils.mensaje(Me, "Cliente no existe.")
                        Return
                    End If

                Else
                    Me.Ls_CabezeraWS = Negocio.InOut.consultaEstadoCuentaWS(Entidad.Clientes.numeroCuenta, "", "", "MOVIL", codres, desres)
                    Me.Ls_Cabezera = Negocio.EstadoCuenta.consultarPostPagoCabezera(Entidad.Clientes)
                End If


                Try
                    If Me.Ls_CabezeraWS.Count > 0 Then
                        Call Me.BuscarConsultaLdiF(Me.Ls_CabezeraWS.First.xCodCuenta)
                        Call Me.BuscarConsultaLdiP(Me.Ls_CabezeraWS.First.xCodCuenta)
                        pnlDetalle.Visible = True
                    Else
                        'AGAYOSO 02/10/2013
                        Session("_$wfrmEstadoCuentaxCabezera") = Nothing
                        Session("_$wfrmEstadoCuentaxCabezeraWS") = Nothing
                        Limpiar()
                        SIOP.Utils.mensaje(Me, "Error: " + desres)
                        Return
                    End If

                Catch ex As Exception
                    SIOP.Utils.mensaje(Me, ex.Message.ToString)
                    log.Error(SIOP.Utils.RetornarCadenaLog4Net("BuscarConsultaLdiF", ex.Message.ToString))
                End Try

                SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarEECC", String.Concat("Buscar Estado de Cuenta LDI Cabezera : flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

                Session("_$wfrmEstadoCuentaxCabezera") = Me.Ls_Cabezera
                'AGAYOSO 27/08/2013
                Session("_$wfrmEstadoCuentaxCabezeraWS") = Me.Ls_CabezeraWS
            End If

            If Tipo = 2 Then

                Entidad.Clientes.flag = IIf(ddlTipoBusqueda.SelectedIndex = 0, TipoBusqueda.Telefono, TipoBusqueda.Cuenta)
                Entidad.Clientes.numeroCuenta = txtNroTelefono.Text
                Entidad.Clientes.cadenaLog4Net = Utils.RetornarCadenaLog4Net("EstadoCuenta_Detalle", String.Concat("flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

                Me.Ls_Detalle = New List(Of clbeCliente)

                log.Info(Entidad.Clientes.cadenaLog4Net)
                Me.Ls_Detalle = Negocio.EstadoCuenta.consultarPostPagoDetalle(Entidad.Clientes)
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarEECC", String.Concat("Buscar Estado de Cuenta LDI Detalle : flag = ", Entidad.Clientes.flag, ", numeroCuenta = ", Entidad.Clientes.numeroCuenta))

                PropListaEstadoCuenta = Me.Ls_Detalle

            End If

        Else

        End If
        

    End Sub

    Private Sub CargarEstadoCuenta()
        'AGAYOSO 27/08/2013
        ObtieneFlagOAC()
        If flagOAC = 0 Then

            Me.Ls_Cabezera = New List(Of clbeCliente)
            Me.Ls_Cabezera = Session("_$wfrmEstadoCuentaxCabezera")

            ' ----------------------------------------------

            If Ls_Cabezera Is Nothing OrElse Ls_Cabezera.Count = 0 Then
                SIOP.Utils.mensaje(Me, "¡ No se encontraron Datos ... !")
                Return
            Else
                Me.pnlCabezera.Visible = Boolean.TrueString
            End If

            With Ls_Cabezera.First
                Me.lblIdCliente.Text = .numeroCuenta
                Me.lblCodCliente.Text = .codigo
                Me.lblTipoCliente.Text = .tipoCliente
                Me.lblRazSocial.Text = .nombres
                Me.lblProvincia.Text = .provincia
                Me.lblCiclo.Text = .cicloFacturacion
                Me.lblActivacion.Text = .fechaActivacion
                Me.lblEstado.Text = .estado
                Me.lblTipoPago.Text = .tipoPago
                Me.lblLimCred.Text = .limiteCredito
                Me.lblCredScore.Text = .creditScore
                Me.lblSalFin.Text = .balance * -1
                Me.lblAct.Text = .act
                Me.lblSusp.Text = .susp
                Me.lblDes.Text = .desp
            End With

            Me.Ls_Detalle = New List(Of clbeCliente)
            Me.Ls_Detalle = Me.PropListaEstadoCuenta

            Me.Contador = 0
            Me.nSaldo = Decimal.Zero
            Call Me.Ls_Detalle.ForEach(AddressOf ForEach_Detalle)
            Me.lblSalFin.Text = Ls_Detalle.Sum(Function(Rpt As clbeCliente) Rpt.importePago)

            If Ls_Detalle Is Nothing OrElse Ls_Detalle.Count = 0 Then
                Me.lblMsgErrorDetalle.Visible = Boolean.TrueString
                Me.pnlDetalle.Visible = Boolean.FalseString
            Else
                Me.lblMsgErrorDetalle.Visible = Boolean.FalseString
                Me.pnlDetalle.Visible = Boolean.TrueString
            End If

            Call Me.Ls_Detalle.ForEach(AddressOf ForEach_Abono)
            Me.PropListaEstadoCuenta = Me.Ls_Detalle

            Call Me.CargarPaginacion()

        ElseIf flagOAC = 1 Then
            Me.Ls_Cabezera = New List(Of clbeCliente)
            Me.Ls_CabezeraWS = New List(Of clbeInOut)
            Me.Ls_Cabezera = Session("_$wfrmEstadoCuentaxCabezera")
            Me.Ls_CabezeraWS = Session("_$wfrmEstadoCuentaxCabezeraWS")

            If Ls_CabezeraWS Is Nothing OrElse Ls_CabezeraWS.Count = 0 Then
                Limpiar()
                SIOP.Utils.mensaje(Me, "¡ No se encontraron Datos ... !")
                Return
            Else
                Me.pnlCabezera.Visible = True
            End If

            If Ls_Cabezera Is Nothing OrElse Ls_Cabezera.Count = 0 Then
                act = ""
                desp = ""
                susp = ""
            Else
                act = Ls_Cabezera.First.act
                desp = Ls_Cabezera.First.susp
                susp = Ls_Cabezera.First.desp
            End If
            With Ls_CabezeraWS.First
                Me.lblIdCliente.Text = .xCodCuenta
                Me.lblCodCliente.Text = .xCodCuentaAlterna
                Me.lblTipoCliente.Text = .xTipoCliente
                Me.lblRazSocial.Text = .xNombreCliente
                Me.lblProvincia.Text = .xDescUbigeo
                Me.lblCiclo.Text = .xCicloFacturacion
                Me.lblActivacion.Text = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(.xFechaActivacion))
                Me.lblEstado.Text = .xEstadoCuenta
                Me.lblTipoPago.Text = .xTipoPago
                Me.lblLimCred.Text = .xLimiteCredito
                Me.lblCredScore.Text = .xCreditScore
                Me.lblSalFin.Text = .xDeudaActual '* -1
                Me.lblAct.Text = act
                Me.lblSusp.Text = susp
                Me.lblDes.Text = desp
            End With
        Else
            SIOP.Utils.mensaje(Me, "Error al cargar el flag de OAC.")
            log.Error(Utils.RetornarCadenaLog4Net("EstadoCuenta_Buscar", "Error al cargar el flag de OAC."))
        End If
        
        

    End Sub

    Private Sub CargarPaginacion()

        Me.gvEstadoCuenta.DataSource = Me.PropListaEstadoCuenta
        Me.gvEstadoCuenta.DataBind()

    End Sub

    Private Sub ForEach_Abono(ByVal Rpt As clbeCliente)

        If Rpt Is Nothing Then
            Return
        End If

        If Rpt.abono < 0 Then
            Rpt.abono = Rpt.abono * -1
        End If

    End Sub

    Private Sub ForEach_Detalle(ByVal Rpt As clbeCliente)

        If Rpt Is Nothing Then
            Return
        End If

        Contador += 1
        Rpt.item = Contador
        nSaldo += Rpt.importePago

        If Rpt.importePago < 0 Then
            Rpt.importePendiente = 0
            Rpt.abono = Rpt.importePago
        Else
            Rpt.importePendiente = Rpt.importePago
            Rpt.abono = 0
        End If

        Rpt.saldo = nSaldo

    End Sub

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "Limpiar"
                Call Me.Limpiar()
            Case "ctl00$MainContent$btnBuscar"
                Call Me.LLamarBotonBuscar()
            Case "ctl00$MainContent$ddlTipoBusqueda"
                Call Me.CambiarBusqueda()
        End Select

    End Sub

    Private Sub CambiarBusqueda()

        If ddlTipoBusqueda.SelectedIndex = 0 Then
            Me.maskPhone.TargetControlID = Me.txtNroTelefono.ID
            Me.txtNroTelefono.Width = "90"
        Else
            Me.maskPhone.TargetControlID = Me.txtInvisible.ID
            Me.txtNroTelefono.Width = "160"
        End If

        Me.txtNroTelefono.Text = String.Empty

    End Sub

    Private Sub Buscar()

        If String.IsNullOrEmpty(Me.txtNroTelefono.Text) Then Return
        ObtieneFlagOAC()
        Try
            Call Me.Limpiar()
            Call Me.BuscarEstadoCuenta(1)
            If flagOAC = 0 Then
                Call Me.BuscarEstadoCuenta(2)
            End If
            Call Me.CargarEstadoCuenta()

            WebBase.SaveAudit("TrxEstadoCuenta", "Buscar Estado de Cuenta LDI Detalle") 'IDEA-141929 RU01
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(Utils.RetornarCadenaLog4Net("EstadoCuenta_Buscar", ex.Message.ToString))
        End Try

    End Sub

    Private Sub VerificarDatosPorRetorno()


        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If Not (Not String.IsNullOrEmpty(__EVENTTARGET) AndAlso _
                __EVENTTARGET = "ctl00$MainContent$btnRegresar1" OrElse _
                __EVENTTARGET = "ctl00$MainContent$btnRegresar2") Then
            Return
        End If

        FrmOrigen = New Object
        FrmOrigen = Page.PreviousPage

        If FrmOrigen Is Nothing Then Return

        If FrmOrigen.par_Tipo = "1" Then
            Me.ddlTipoBusqueda.SelectedValue = "1"
            Me.maskPhone.TargetControlID = Me.txtNroTelefono.ID
            Me.txtNroTelefono.Width = "90"
        End If
        If FrmOrigen.par_Tipo = "2" Then
            Me.ddlTipoBusqueda.SelectedValue = "2"
            Me.maskPhone.TargetControlID = Me.txtInvisible.ID
            Me.txtNroTelefono.Width = "160"
        End If

        Me.txtNroTelefono.Text = FrmOrigen.par_Telefono

        Call Me.Buscar()

    End Sub

    Private Sub LLamarBotonBuscar()

        If String.Compare(Me.hddValidacion.Value, "0") <> 0 Then Return

        Call Me.Buscar()

    End Sub

    Private Sub LLamarBotonExportar()

        Me.Ls_Cabezera = New List(Of clbeCliente)
        Me.Ls_Detalle = New List(Of clbeCliente)

        Me.Ls_Cabezera = Session("_$wfrmEstadoCuentaxCabezera")
        Me.Ls_Detalle = PropListaEstadoCuenta

        If Ls_Cabezera Is Nothing OrElse Ls_Cabezera.Count = 0 OrElse Ls_Detalle Is Nothing OrElse Ls_Detalle.Count = 0 Then
            SIOP.Utils.mensaje(Me, "Sessión caducada")
            Return
        End If

        Call Me.ExportarPagina()

    End Sub

    Private Sub OrdenarGridView(ByVal Expresion As String, ByVal Orden As String)

        Ls_Detalle = New List(Of clbeCliente)
        Ls_Detalle = PropListaEstadoCuenta
        Ls_Detalle = OrdenarLista(Expresion, Orden)
        PropListaEstadoCuenta = Ls_Detalle

        Call Me.CargarPaginacion()

    End Sub

    'agayoso 27/08/2013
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
            Me.lblMsgErrorFactura.Visible = True
            Me.btnExportarFactura.Visible = False
            Me.pnlFactura.Visible = False
        Else
            Contador = 0
            Call OrdenarPrevio("F", Ls_Factura)
            Ls_Factura.ForEach(AddressOf ForEach)
            TotalFacturas = Ls_Factura.Sum(Function(rpt As clbeCuentaCorriente) rpt.importePendiente)
            Me.lblTotalFactura.Text = String.Format("{0:0.00}", TotalFacturas)
            Me.pnlFactura.Visible = True
            Me.btnExportarFactura.Visible = True
            Me.lblMsgErrorFactura.Visible = False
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
            Me.lblMsgErrorPago.Visible = True
            Me.btnExportarPago.Visible = False
            Me.pnlPago.Visible = False
        Else
            Contador = 0
            Call OrdenarPrevio("P", Ls_Pago)
            Ls_Pago.ForEach(AddressOf ForEach)
            TotalPagos = Ls_Pago.Sum(Function(rpt As clbeCuentaCorriente) rpt.importePendiente)
            Me.lblTotalPago.Text = String.Format("{0:0.00}", TotalPagos)
            Me.pnlPago.Visible = True
            Me.btnExportarPago.Visible = True
            Me.lblMsgErrorPago.Visible = False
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

    'agayoso 27/08/2013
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
            trPanelBSCS.Visible = True
            trPanelLDI.Visible = False
            btnExportar.Visible = True
            btnEstadoCuentaLDI.Visible = True
            ddlTipoBusqueda.Items.RemoveAt(1)

        ElseIf flagOAC = 1 Then
            trPanelBSCS.Visible = False
            trPanelLDI.Visible = True
            btnExportar.Visible = False
            btnEstadoCuentaLDI.Visible = False
        End If
    End Sub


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
        ObtieneFlagOAC()
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If IsPostBack Then
            Call Me.RecargaPagina()
        Else
            Call Me.Inicializar()
        End If

        'agayoso 25/09/2013
        If flagOAC = 0 Then
            Me.sm.RegisterPostBackControl(Me.btnExportar)
        ElseIf flagOAC = 1 Then
            Me.sm.RegisterPostBackControl(Me.btnExportarFactura)
            Me.sm.RegisterPostBackControl(Me.btnExportarPago)
        Else
            log.Error(Utils.RetornarCadenaLog4Net("EventoLoad - EstadoCuenta", "Error al obtener flag de OAC"))
        End If

    End Sub

    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.SourceData(Me.gvEstadoCuenta, PropListaEstadoCuenta)

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.Inicialize(Me.gvEstadoCuenta, PropListaEstadoCuenta)

    End Sub

    'agayoso 25/09/2013
    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExportarFactura.Click, btnExportarPago.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        'agayoso 27/08/2013
        'If sender IsNot btnExportar Then
        '    Call Me.LLamarBotonExportar()
        If sender Is btnExportarFactura Then
            Call Me.Exportar(TipoDoc.Factura)
        ElseIf sender Is btnExportarPago Then
            Call Me.Exportar(TipoDoc.Pago)
        End If

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvEstadoCuenta.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.DescriptionPager(Me.gvEstadoCuenta, PropListaEstadoCuenta)

    End Sub

    Protected Sub Evento_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvEstadoCuenta.Sorting

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If e.SortExpression = "item" Then
            If PropSortitem = "Asc" Then
                PropSortitem = "Desc"
            Else
                PropSortitem = "Asc"
            End If
            Call Me.OrdenarGridView(e.SortExpression, PropSortitem)
        End If
        If e.SortExpression = "tipoDoc" Then
            If PropSortTipoDoc = "Asc" Then
                PropSortTipoDoc = "Desc"
            Else
                PropSortTipoDoc = "Asc"
            End If
            Call Me.OrdenarGridView(e.SortExpression, PropSortTipoDoc)
        End If
        If e.SortExpression = "fechaRegistro" Then
            If PropSortfechaRegistro = "Asc" Then
                PropSortfechaRegistro = "Desc"
            Else
                PropSortfechaRegistro = "Asc"
            End If
            Call Me.OrdenarGridView(e.SortExpression, PropSortfechaRegistro)
        End If
        If e.SortExpression = "fechaEmision" Then
            If PropSortfechaEmision = "Asc" Then
                PropSortfechaEmision = "Desc"
            Else
                PropSortfechaEmision = "Asc"
            End If
            Call Me.OrdenarGridView(e.SortExpression, PropSortfechaEmision)
        End If



    End Sub


    

#End Region

End Class
