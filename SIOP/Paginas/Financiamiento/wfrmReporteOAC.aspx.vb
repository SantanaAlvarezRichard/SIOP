Imports System
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System.Configuration

Public Class wfrmReporteOAC
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadParametros As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmReporteFinanciamiento))
    Private Ls_Financiamiento As List(Of clbeFinanciamiento) = Nothing
    Private Ls_Parametro As List(Of clbeParametro) = Nothing
    Private Ls_Parametros As List(Of String) = Nothing
    Private gRow As GridViewRow = Nothing
    Private Fila As Int32 = 0
    Private Numeral As Int32 = 0
    Private MsgScript As String = String.Empty
    Private CadReporte As StringBuilder = Nothing
    Private Property p_Reporte() As Object
        Get
            Return Session("_#wfrmReporteFinaciamiento")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmReporteFinaciamiento") = value
        End Set
    End Property

    Private Property p_ReporteExcel() As Object
        Get
            Return Session("_#wfrmReporteFinaciamiento")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmReporteFinaciamiento") = value
        End Set
    End Property
    Private Property PropOrden() As String
        Get
            Return ViewState("Sort_201111181249")
        End Get
        Set(ByVal value As String)
            ViewState("Sort_201111181249") = value
        End Set
    End Property
    Private Property p_Parametros() As Object
        Get
            Return Session("_#Parametros")
        End Get
        Set(ByVal value As Object)
            Session("_#Parametros") = value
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

    End Sub
    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If IsPostBack Then
            Call Me.RecargaPagina()
            sm.RegisterPostBackControl(btnExportar)
        Else
            Call Me.Inicializar()

        End If

    End Sub
    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExportar.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender IsNot btnExportar Then Return

        Call Me.LLamarBotonExportar()

    End Sub
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.SourceData(Me.gvFinanciamiento, p_Reporte)

    End Sub
    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvFinanciamiento.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.DescriptionPager(Me.gvFinanciamiento, p_Reporte)

    End Sub
    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGrid.Inicialize(Me.gvFinanciamiento, p_Reporte)

    End Sub
    Protected Sub Evento_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvFinanciamiento.Sorting

        'If sender Is Nothing OrElse e Is Nothing Then
        'Return
        'End If

        'Try
        'If PropOrden = "Asc" Then
        'PropOrden = "Desc"
        'Else
        'PropOrden = "Asc"
        'End If
        'Call Me.OrdenarGridView(e.SortExpression, PropOrden)
        'Catch ex As Exception
        'log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReportePagoOtroOperador_Sorting", ex.Message.ToString))
        'SIOP.Utils.mensaje(Me, ex.Message.ToString)
        'End Try

    End Sub


#End Region

#Region "--- Funciones ---"
    Private Function OrdenarLista(ByVal Expresion As String, ByVal Orden As String) As List(Of clbeFinanciamiento)

        Dim lResult As List(Of clbeFinanciamiento) = Nothing
        Dim lSort As System.Collections.Generic.IEnumerable(Of clbeFinanciamiento)

        If String.IsNullOrEmpty(Expresion) OrElse String.IsNullOrEmpty(Orden) Then
            Return lResult
        End If

        lResult = New List(Of clbeFinanciamiento)
        lSort = Nothing

        If Expresion = "FIN_ID" Then
            If Orden = "Asc" Then
                lSort = From Tabla In Ls_Financiamiento Order By CInt(Tabla.FIN_ID) Ascending
            Else
                lSort = From Tabla In Ls_Financiamiento Order By CInt(Tabla.FIN_ID) Descending
            End If
        End If
        If Expresion = "CLI_ID" Then
            If Orden = "Asc" Then
                lSort = From Tabla In Ls_Financiamiento Order By Tabla.CLI_ID Ascending
            Else
                lSort = From Tabla In Ls_Financiamiento Order By Tabla.CLI_ID Descending
            End If
        End If
        If Expresion = "CLI_NOM" Then
            If Orden = "Asc" Then
                lSort = From Tabla In Ls_Financiamiento Order By Tabla.CLI_NOM Ascending
            Else
                lSort = From Tabla In Ls_Financiamiento Order By Tabla.CLI_NOM Descending
            End If
        End If

        lResult = lSort.ToList

        Return lResult

    End Function

    Private Function GenerarCadReporte() As String

        Dim lResult As New StringBuilder

        lResult.Append("<TABLE>")
        lResult.Append("<TR>")
        lResult.Append("<TD colspan='18' style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 22px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
        lResult.Append("REPORTE DE CLIENTES CON FINANCIAMIENTO OAC")
        lResult.Append("</TD>")
        lResult.Append("</TR>")

        lResult.Append("<TR>")
        lResult.Append("<TD colspan='18'>")
        lResult.Append("</TD>")
        lResult.Append("</TR>")


        lResult.Append("<TR>")
        lResult.Append("<TD style='font-weight: bold' colspan='3'>")
        lResult.Append("Estado : ")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='15'>")
        lResult.Append(Me.ddlEstado.SelectedItem)
        lResult.Append("</TD>")
        lResult.Append("</TR>")


        lResult.Append("<TR>")
        lResult.Append("<TD style='font-weight: bold' colspan='3'>")
        lResult.Append("Rango de fechas : ")
        lResult.Append("</TD>")
        lResult.Append("<TD style='mso-number-format: \@' colspan='15'>")
        lResult.Append(Me.txtFecDesde.Text + " - " + Me.txtFecHasta.Text)
        lResult.Append("</TD>")
        lResult.Append("</TR>")

        lResult.Append("</TABLE>")

        lResult.Append("<TABLE border='1px'>")
        REM ----------------------
        lResult.Append("<TR>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nro</TD>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Id Financiamiento</TD>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cod.Cliente Unico</TD>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cuenta</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cliente</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Ciclo</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Estado Cuenta</TD>")


        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Monto Financiado S/</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cuotas Programadas</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cuotas Desbloqueo</TD>")
        lResult.Append("<TD style='width: 40px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Valor Cuota S/</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cuotas Canceladas </TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Tipo Documento/TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Producto</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Tipo Regla</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Estado Financiamiento</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Usuario Registro</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha Registro</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha Emision</TD>")

        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Usuario que anulo</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fecha de anulacion</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Anulacion</TD>")
        lResult.Append("<TD style='width: 200px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cantidad</TD>")


        lResult.Append("</TR>")

        Dim i As Integer = 1
        For Each Rpt As clbeFinanciamiento In Ls_Financiamiento

            Rpt.ITEM = i
            lResult.Append("<tr>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.ITEM & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.FIN_ID & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.NUM_CLARIFY & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CLI_CUE & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CLI_NOM & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CIC_ACT & "</td>")

            If Rpt.EST_CUE_ACT = 1 Then
                lResult.Append("<td style='mso-number-format: \@' align=center>" & "ACTIVO" & "</td>")
            End If

            If Rpt.EST_CUE_ACT = 0 Then
                lResult.Append("<td style='mso-number-format: \@' align=center>" & "DESACTIVO" & "</td>")
            End If


            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.MON_FIN_INI & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CUO_PRO_INI & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CUO_DES_ACT & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.VAL_CUO_ACT & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CUO_CAN_ACT & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.DOC_REF_ACT & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.TIP_DES & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.TIP_SER & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.EST & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.usuario & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.FEC_REG & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Format(Rpt.FEC_ULT_MOD, "dd/MM/yyyy") & "</td>")

            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.SIOPTV_USUA_ANUL & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.SIOPTV_FECHA_ANUL & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.SIOPTV_TIPO_ANUL & "</td>")
            lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.SIOPTTN_CANTIDAD_ANUL & "</td>")

            lResult.Append("</tr>")
            i += 1
        Next

        lResult.Append("</TABLE>")

        Return lResult.ToString

    End Function

    Private Function GenerarCadReporteCSV() As String

        Dim lResult As New StringBuilder

        lResult.Append("Nro,")
        lResult.Append("Id Financiamiento,")
        lResult.Append("Id Cliente,")
        lResult.Append("Cuenta Cliente,")
        lResult.Append("Nombre Cliente,")
        lResult.Append("Ciclo,")
        lResult.Append("Estado Cuenta,")
        lResult.Append("Fecha Emision,")
        lResult.Append("Monto Financiado S/,")
        lResult.Append("Cuotas Programadas,")
        lResult.Append("Cuotas Desbloqueo,")
        lResult.Append("Valor Cuota S/,")
        lResult.Append("Cuotas Canceladas,")
        lResult.Append("Tipo Documento,")
        lResult.Append("Producto,")
        lResult.Append("Estado Financiamiento,")

        'PROY-32477 MSG
        lResult.Append("Usuario que anulo,")
        lResult.Append("Fecha de anulacion,")
        lResult.Append("Anulacion,")
        lResult.Append("Cantidad,")

        lResult.AppendLine()

        Dim i As Integer = 1
        For Each Rpt As clbeFinanciamiento In Ls_Financiamiento

            Rpt.ITEM = i
            'lResult.Append("<tr>")
            lResult.Append(Rpt.ITEM & ",")
            lResult.Append(Rpt.FIN_ID & ",")
            lResult.Append(Rpt.NUM_CLARIFY & ",")

            lResult.Append("'" & Rpt.CLI_CUE & ",")
            'lResult.Append("<td style='mso-number-format: \@' align=center>" & Rpt.CLI_CUE & "</td>,")

            'lResult.Append(Rpt.CLI_NOM & ",")
            lResult.Append(Replace(Rpt.CLI_NOM, ",", " ") & ",")
            lResult.Append(Rpt.CIC_ACT & ",")

            If Rpt.EST_CUE_ACT = 1 Then
                lResult.Append("ACTIVO" & ",")
            End If

            If Rpt.EST_CUE_ACT = 0 Then
                lResult.Append("DESACTIVO" & ",")
            End If

            lResult.Append(Format(Rpt.FEC_ULT_MOD, "dd/MM/yyyy") & ",")
            lResult.Append(Rpt.MON_FIN_INI & ",")
            lResult.Append(Rpt.CUO_PRO_INI & ",")
            lResult.Append(Rpt.CUO_DES_ACT & ",")
            lResult.Append(Rpt.VAL_CUO_ACT & ",")
            lResult.Append(Rpt.CUO_CAN_ACT & ",")
            lResult.Append(Rpt.DOC_REF_ACT & ",")
            lResult.Append(Rpt.TIP_DES & ",")
            lResult.Append(Rpt.EST & ",")

            'PROY-32477 MSG
            lResult.Append(Rpt.SIOPTV_USUA_ANUL & ",")
            lResult.Append(Rpt.SIOPTV_FECHA_ANUL & ",")
            lResult.Append(Rpt.SIOPTV_TIPO_ANUL & ",")
            lResult.Append(Rpt.SIOPTTN_CANTIDAD_ANUL & ",")

            'lResult.Append("</tr>")
            lResult.AppendLine()
            i += 1
        Next
        Return lResult.ToString

    End Function


#End Region

#Region "--- Metodos ---"

    Private Sub OrdenarGridView(ByVal Expresion As String, ByVal Orden As String)
        Ls_Financiamiento = New List(Of clbeFinanciamiento)
        Ls_Financiamiento = p_Reporte
        Ls_Financiamiento = OrdenarLista(Expresion, Orden)
        p_Reporte = Ls_Financiamiento
        Call Me.CargarGrillaFinaciamiento()
    End Sub

    Private Sub LLamarBotonExportar()
        If String.Compare(Me.hddValidacion.Value, "EXPORTAR") <> 0 Then Return
        Ls_Financiamiento = New List(Of clbeFinanciamiento)
        Ls_Financiamiento = p_ReporteExcel

        Call Me.GenerarExcel()

    End Sub

    Private Sub GenerarExcel()

        Try
            CadReporte = New StringBuilder

            If Checkbox1.Checked = True Then 'Exporta a excel
                CadReporte.Append(GenerarCadReporte())
                SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsulPagosNoClientesExportar", "Exportar reporte de pagos de financiamiento OAC")
                Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "Reporte")
            Else
                CadReporte.Append(GenerarCadReporteCSV()) 'Exporta a CSV
                Claro.SIOP.Common.Exportar.ExportaArchivo(Me.Page, "Reporte", "application/vnd.csv", "csv", "ISO-8859-1", CadReporte.ToString)
            End If


        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReporteFinanciamientoOAC_Exportar", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try

    End Sub
    Private Sub Limpiar()
        Me.txtFecHasta.Text = String.Empty
        Me.txtFecDesde.Text = String.Empty
        ddlEstado.SelectedIndex = 0
        Checkbox1.Checked = True
        Checkbox2.Checked = False
        p_Reporte = Nothing
        p_Parametros = Nothing
        txtCtaCliente.Text = String.Empty
        Me.gvFinanciamiento.DataSource = p_Reporte
        Me.gvFinanciamiento.DataBind()

    End Sub
    Private Sub Buscar()
        If hddValidacion.Value <> "BUSCAR" Then Return
        Try
            Call Me.BuscarFinanciamiento()
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ReporteFinanciamientoOAC_Buscar", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try

    End Sub

    Private Sub BuscarFinanciamiento()

        Entidad.Financiamiento = New clbeFinanciamiento
        Negocio.FinanciamientoOAC = New clbcFinanciamiento_OAC
        Ls_Financiamiento = New List(Of clbeFinanciamiento)

        If txtCtaCliente.Text = "" Then
            Entidad.Financiamiento.CLI_CUE = "0"
        Else
            Me.txtCtaCliente.Text = Replace(Me.txtCtaCliente.Text, "'", "")
            Entidad.Financiamiento.CLI_CUE = Trim(Me.txtCtaCliente.Text)

        End If

        Entidad.Financiamiento.FECHA_INI = Me.txtFecDesde.Text
        Entidad.Financiamiento.FECHA_FIN = Me.txtFecHasta.Text
        Entidad.Financiamiento.EST = ddlEstado.SelectedValue.ToString
        StrCadParametros = String.Concat(" Estado = ", Entidad.Financiamiento.EST, _
                                         ", Cuenta = ", Entidad.Financiamiento.CLI_CUE, _
                                         ", FechaInicial = ", Entidad.Financiamiento.FECHA_INI, _
                                         ", FechaFinal = ", Entidad.Financiamiento.FECHA_FIN)
        Entidad.Financiamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ReporteFinanciamientoOAC_Buscar", StrCadParametros)

        log.Info(Entidad.Financiamiento.cadenaLog4Net)
        Ls_Financiamiento = Negocio.FinanciamientoOAC.consultarReporteFinanciamiento(Entidad.Financiamiento)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsulFinanciamiento", String.Concat("Se consulto el reporte de financiamiento de clientes : ", StrCadParametros))


        p_ReporteExcel = Ls_Financiamiento

        If Ls_Financiamiento Is Nothing OrElse Ls_Financiamiento.Count = 0 Then
            SIOP.Utils.mensaje(Me, "¡ No se encontraron Datos ... !")

            Me.gvFinanciamiento.DataSource = Nothing
            Me.gvFinanciamiento.DataBind()
        Else
            Call Me.CargarGrillaFinaciamiento()
        End If
    End Sub
    Private Sub CargarGrillaFinaciamiento()

        Ls_Financiamiento = New List(Of clbeFinanciamiento)
        Ls_Financiamiento = p_Reporte

        If Ls_Financiamiento.Count > 0 Then
            Me.gvFinanciamiento.DataSource = Ls_Financiamiento
        Else
            Me.gvFinanciamiento.DataSource = Nothing
        End If
        Me.gvFinanciamiento.DataBind()

    End Sub
    Private Sub Inicializar()

    End Sub

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "ctl00$MainContent$btnBuscar"
                Call Me.Buscar()
            Case "ctl00$MainContent$btnLimpiar"
                Call Me.Limpiar()

        End Select

    End Sub

#End Region



    Private Sub gvFinanciamiento_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFinanciamiento.RowDataBound

        'If e.Row.RowType = DataControlRowType.DataRow Then
        'Dim lblEstado As Label = CType(e.Row.FindControl("EST_CUE_ACT"), Label)

        'If lblEstado.Text = "0" Then
        'lblEstado.Text = "Desactivo"
        'End If

        'If lblEstado.Text = "1" Then
        'lblEstado.Text = "Activo"
        'End If

        'End If

    End Sub

    Private Sub Campo()
        Ls_Parametro = New List(Of clbeParametro)
        Dim clbeParametro = New clbeParametro
        Dim clbcParametro = New clbcParametro
        Dim EstadoColumna As Boolean = False

        clbeParametro.COD_PARAMETRO_DET = 9 ' Lista todos los Campos a mostrar
        StrCadParametros = String.Concat(" COD_PARAMETRO_DET = ", clbeParametro.COD_PARAMETRO_DET)

        clbeParametro.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ReporteFinanciamiento_ListarParametros", StrCadParametros)
        log.Info(clbeParametro.cadenaLog4Net)
        Ls_Parametro = clbcParametro.consultarParametros(clbeParametro)

        If clbeParametro.respuesta <> 0 Then
            SIOP.Utils.mensaje(Me, clbeParametro.msgError)
            Ls_Parametro = Nothing
        Else

            For contador = 1 To Me.gvFinanciamiento.Columns.Count - 1
                Dim NombreColumna As String = Me.gvFinanciamiento.Columns(contador).AccessibleHeaderText
                For i = 0 To Ls_Parametro.Count - 1S
                    If Ls_Parametro.Item(i).DES_PARAMETRO_DET = NombreColumna Then
                        If Ls_Parametro.Item(i).VALOR = "S" Then
                            EstadoColumna = True
                            Exit For
                        End If
                    End If
                Next
                If EstadoColumna = True Then
                    Me.gvFinanciamiento.Columns.Item(contador).Visible = True
                Else
                    Me.gvFinanciamiento.Columns.Item(contador).Visible = False
                End If
                EstadoColumna = False

            Next
        End If
    End Sub
End Class