Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Diagnostics.Contracts

Partial Class wfrmConciliacionBancariaOLD

    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadParametros As String = String.Empty
    Private MsgScript As String = String.Empty
    Protected cal As System.Web.UI.WebControls.Calendar
    Private Ls_Ciclo As List(Of clbeCiclo) = Nothing
    Private Ls_Operador As List(Of clbeCuentaCorriente) = Nothing
    Private Ls_Clientes As List(Of clbeCliente) = Nothing
    Private llsItem As ListItem = Nothing
    Private Fila As Int32 = 0
    Private Numeral As Int32 = 0
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmConciliacionBancariaOLD))
    Private CadReporte As StringBuilder = Nothing
    Public Property CadenaLog() As String
        Get
            Return Session("CadenaAleatoria")
        End Get
        Set(ByVal value As String)
            Session("CadenaAleatoria") = value
        End Set
    End Property
    Private Property p_Reporte() As Object
        Get
            Return Session("_#wfrmConciliacionBancariaOLD")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmConciliacionBancariaOLD") = value
        End Set
    End Property
    Private Property p_Parametros() As Object
        Get
            Return Session("_#wfrmConcBancOLD")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmConcBancOLD") = value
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

        If IsPostBack Then
            Call Me.RecargaPagina()
            Me.sm.RegisterPostBackControl(Me.btnExportar)
        Else
            Call Me.Inicializar()
        End If

    End Sub

    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExportar.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender IsNot btnExportar Then Return

        Me.LLamarBotonExportar()

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvConciliacionBancariaOLD.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.DescriptionPager(Me.gvConciliacionBancariaOLD, p_Reporte)

    End Sub

    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.SourceData(Me.gvConciliacionBancariaOLD, p_Reporte)

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.Inicialize(Me.gvConciliacionBancariaOLD, p_Reporte)

    End Sub

#End Region

#Region "--- Metodos ---"

    Private Sub Limpiar()
        p_Reporte = Nothing
        Ls_Clientes = New List(Of clbeCliente)
        gvConciliacionBancariaOLD.DataSource = Ls_Clientes
        gvConciliacionBancariaOLD.DataBind()
        Me.ddlOperadorLDI.SelectedValue = "00"
        Me.txtCtaCorriente.Text = String.Empty
        Me.ddlciclo.SelectedValue = "00"
        Me.txtCodCliente.Text = String.Empty
        Me.txtFecDesde.Text = String.Empty
        Me.txtFecHasta.Text = String.Empty
    End Sub

    Private Sub Buscar()

        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Ls_Clientes = New List(Of clbeCliente)
        p_Reporte = Nothing

        Entidad.Clientes.OperadorLdi = Me.ddlOperadorLDI.SelectedValue
        Entidad.Clientes.cuentaContable = Me.txtCtaCorriente.Text
        Entidad.Clientes.cicloFacturacion = Me.ddlciclo.SelectedValue
        Entidad.Clientes.codigo = Me.txtCodCliente.Text
        Entidad.Clientes.estado = Me.ddlExtorno.Text
        If String.IsNullOrEmpty(Me.txtCodCliente.Text) Then
            Entidad.Clientes.id = String.Empty
        Else
            Dim c_consulta As New Consultas
            Entidad.Clientes.id = c_consulta.GetCustomerxCustCode("2", Trim(Me.txtCodCliente.Text))
        End If
        Entidad.Clientes.fechaInicio = Me.txtFecDesde.Text
        Entidad.Clientes.fechaFinal = Me.txtFecHasta.Text
        StrCadParametros = String.Concat("OperadorLDI = ", Entidad.Clientes.OperadorLdi, _
                            ",CuentaContable = ", Entidad.Clientes.cuentaContable, _
                            ",Ciclo = ", Entidad.Clientes.cicloFacturacion, _
                            ",idCliente = ", Entidad.Clientes.id, _
                            ",fecha inicio = ", Entidad.Clientes.fechaInicio, _
                            ",fecha final = ", Entidad.Clientes.fechaFinal)
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ReportePagos_Buscar", StrCadParametros)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Clientes = Negocio.EstadoCuenta.consultarConciliacionBancariaOld(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarReportePagos", String.Concat("Consultar Reporte de Pagos LDI Clientes : ", StrCadParametros))

        WebBase.SaveAudit("TrxReportePagos", String.Format("Consultar Reporte de Pagos LDI Clientes")) 'IDEA-141929 RU01

        If Entidad.Clientes.respuesta <> 0 Then
            Ls_Clientes = Nothing
            SIOP.Utils.mensaje(Me, Entidad.Clientes.msgError)
        ElseIf Ls_Clientes Is Nothing OrElse Ls_Clientes.Count = 0 Then
            Ls_Clientes = Nothing
            SIOP.Utils.mensaje(Me, "¡ No se encontraron Datos ... !")
        Else
            Entidad.Clientes.OperadorLdi = Me.ddlOperadorLDI.SelectedItem.Text
            Entidad.Clientes.cicloFacturacion = Me.ddlciclo.SelectedItem.Text
            Entidad.Clientes.fechaInicio = Me.txtFecDesde.Text
            Entidad.Clientes.fechaFinal = Me.txtFecHasta.Text
            Fila = 0
            Ls_Clientes = Ls_Clientes.Where(AddressOf Where).ToList
            Ls_Clientes = OrdenarPagos(Ls_Clientes).ToList
            Ls_Clientes.ForEach(AddressOf ForEach)

            Session("_#wfrmConcBancOLD") = Entidad.Clientes
        End If

        p_Reporte = Ls_Clientes

        Call Me.CargarConciliacionBancaria()

    End Sub

    Private Sub ForEach(ByVal Rpt As clbeCliente)
        If Rpt Is Nothing Then
            Return
        End If
        Fila += 1
        Rpt.item = Fila
    End Sub

    Private Sub CargarConciliacionBancaria()

        Ls_Clientes = New List(Of clbeCliente)
        Ls_Clientes = p_Reporte

        gvConciliacionBancariaOLD.DataSource = Ls_Clientes
        gvConciliacionBancariaOLD.DataBind()

    End Sub

    Private Sub ListarCiclo()

        Negocio.Ciclo = New clbcCiclo
        Entidad.Clientes = New clbeCliente
        Ls_Ciclo = New List(Of clbeCiclo)

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ReportePagos_ListarCiclo")

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Ciclo = Negocio.Ciclo.consultarCiclosCobilingConTodos(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarCiclos", "Consultar ciclo")

        Me.ddlciclo.DataSource = Ls_Ciclo
        Me.ddlciclo.DataBind()

    End Sub

    Private Sub ListarOperador()

        Ls_Operador = New List(Of clbeCuentaCorriente)
        Entidad.Clientes = New clbeCliente
        Negocio.Operador = New clbcOperador

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ReportePagos_ListarOperador")

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Operador = Negocio.Operador.consultarOperadorCobil(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasBuscarOperadores", "Consultar Operador")

        Me.ddlOperadorLDI.DataSource = Ls_Operador
        Me.ddlOperadorLDI.DataBind()

    End Sub

    Private Sub Inicializar()

        Try
            Call Me.ListarCiclo()
            Call Me.ListarOperador()
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(String.Concat("[", CadenaLog, "]", " vbc.ReportePagos - ", "Error : ", ex.Message.ToString))
        End Try


    End Sub

    Private Sub GenerarExcel()

        Try
            CadReporte = New StringBuilder

            CadReporte.Append(GenerarCadReporte())
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultasExportarReportePagos", "Exportar Reporte de Pagos LDI Clientes")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ConciliacionBancariaOLD")
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePago_Exportar", ex.Message.ToString))
        End Try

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

    Private Sub LLamarBotonBuscar()

        If String.Compare(Me.hddValidacion.Value, "1") <> 0 Then Return

        Try
            Call Me.Buscar()
        Catch ex As Exception
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePago_Buscar", ex.Message.ToString))
        End Try

    End Sub

    Private Sub LLamarBotonExportar()

        If String.Compare(Me.hddValidacion.Value, "2") <> 0 Then Return

        Entidad.Clientes = New clbeCliente
        Entidad.Clientes = Session("_#wfrmConcBancOLD")

        Ls_Clientes = New List(Of clbeCliente)
        Ls_Clientes = Session("_#wfrmConciliacionBancariaOLD")

        If Entidad.Clientes Is Nothing OrElse Ls_Clientes Is Nothing Then
            SIOP.Utils.mensaje(Me, "Session caducada")
            Return
        End If

        Call Me.GenerarExcel()

    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder

        lResult.Append("<TABLE>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='13' style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
        lResult.Append("Reporte de pagos")
        lResult.Append("</TD>")
        lResult.Append("</TR>")

        lResult.Append("<TR>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='2'>")
        lResult.Append("Operador LDI :")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='11' style='font-weight: bold'>")
        lResult.Append(Entidad.Clientes.OperadorLdi)
        lResult.Append("</TD>")
        lResult.Append("</TR>")


        lResult.Append("<TR>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='2'>")
        lResult.Append("Cuenta contable :")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='11' style='font-weight: bold'>")
        lResult.Append(Entidad.Clientes.cuentaContable)
        lResult.Append("</TD>")
        lResult.Append("</TR>")


        lResult.Append("<TR>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='2'>")
        lResult.Append("Ciclo de facturación :")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='11' style='font-weight: bold'>")
        lResult.Append(Entidad.Clientes.cicloFacturacion)
        lResult.Append("</TD>")
        lResult.Append("</TR>")


        lResult.Append("<TR>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='2'>")
        lResult.Append("Código :")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='11' style='font-weight: bold'>")
        lResult.Append(Entidad.Clientes.codigo)
        lResult.Append("</TD>")
        lResult.Append("</TR>")

        lResult.Append("<TR>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='2'>")
        lResult.Append("Fecha de registro de pago :")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='11' style='font-weight: bold'>")
        lResult.Append(String.Concat(Entidad.Clientes.fechaInicio, " - ", Entidad.Clientes.fechaFinal))
        lResult.Append("</TD>")
        lResult.Append("</TR>")

        lResult.Append("<TR>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='2'>")
        lResult.Append("Extorno :")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='11' style='font-weight: bold'>")
        lResult.Append(Entidad.Clientes.estado)
        lResult.Append("</TD>")
        lResult.Append("</TR>")

        lResult.Append("</TABLE>")
        REM ----------------------
        lResult.Append("<TABLE border='1px'>")
        lResult.Append("<TR>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro.</TD>")
        lResult.Append("<TD style='width: 100px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Código Cliente</TD>")
        lResult.Append("<TD style='width: 100px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>IdCliente</TD>")
        lResult.Append("<TD style='width: 250px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nombre Cliente</TD>")
        lResult.Append("<TD style='width: 180px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Registro Pago</TD>")
        lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Pago</TD>")
        lResult.Append("<TD style='width: 180px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cuenta Contable</TD>")
        lResult.Append("<TD style='width: 150px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe Pago</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Id Pago</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro Referencia</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro Factura LDI</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Operador LDI</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Descripción de Pago</TD>")
        lResult.Append("<TD style='width: 110px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Ciclo</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo Pago</TD>")
        lResult.Append("</TR>")

        For Each Rpt As clbeCliente In Ls_Clientes
            lResult.Append("<tr>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.item & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.codigoCuenta & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.codigo & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nombres & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaRegistro & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.fechaPago & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.cuentaContable & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.importePago & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nroReciboOld & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.idTransaccion & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nroFacturaExternaLdi & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nombreOperadorLdi & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.nombreBanco & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.cicloFacturacion & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.status & "</td>")
            lResult.Append("</tr>")
        Next

        lResult.Append("</TABLE>")

        Return lResult.ToString

    End Function

    Private Function Where(ByVal Rpt As clbeCliente) As Boolean

        Dim lResult As Boolean = True
        If Rpt Is Nothing Then
            Return lResult
        End If
        'If ddlExtorno.SelectedValue = "Si" Then
        '    If String.Compare(Rpt.estado, "ANNULLED") = 0 Then
        '        Rpt.tipoPago = "Extorno"
        '    End If
        '    lResult = Boolean.TrueString
        'Else
        '    If String.Compare(Rpt.estado, "ANNULLED") <> 0 Then
        '        lResult = Boolean.TrueString
        '    End If
        'End If

        If ddlExtorno.SelectedValue = "No" Then
            If String.Compare(Rpt.estado, "Y") = 0 Then
                lResult = False
            End If
        End If

        Return lResult

    End Function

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
