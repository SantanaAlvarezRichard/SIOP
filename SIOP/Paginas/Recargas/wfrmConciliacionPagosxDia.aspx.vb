Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Common
Imports System.Configuration

Public Class wfrmConciliacionPagosxDia
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadenaLog4Net As String = String.Empty
    Private StrMensaje As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmImportaPagoPPV))
    Private Ls_EntidadRec As List(Of clbeCliente) = Nothing
    Private Ls_Conciliacion As List(Of clbeCliente) = Nothing
    Private l_Parametros As List(Of clbeCliente) = Nothing
    Private gRow As GridViewRow = Nothing
    Private CadReporte As StringBuilder = Nothing

    Public Property p_ListCompara() As Object
        Get
            Return Session("_#wfrmConciliacionPagosxDia")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmConciliacionPagosxDia") = value
        End Set
    End Property

#End Region

#Region "--- Eventos ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        
        If Not IsPostBack Then
            Inicializar()
        End If

        'sm.RegisterPostBackControl(btnAccProcesar)
        sm.RegisterPostBackControl(PagerGrid3)
        sm.RegisterPostBackControl(btnExportar)

        'sm.RegisterPostBackControl(btnExportarPorcentaje)

        RecargaPagina()
    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender

        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)

    End Sub

    Protected Sub ddlBusqueda_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlBusqueda.SelectedIndexChanged
        Busquedapor(ddlBusqueda.SelectedValue)
    End Sub

    Protected Sub evento_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click 'btnAccProcesar.Click,
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnAccProcesar Then
            procesar()
        ElseIf sender Is btnExportar Then
            LLamarBotonExportar()
        End If

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvConciliacion.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is gvConciliacion Then
            Call Me.PagerGrid3.DescriptionPager(Me.gvConciliacion, p_ListCompara)
        End If

    End Sub

    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid3.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is PagerGrid3 Then
            Call Me.PagerGrid3.SourceData(Me.gvConciliacion, p_ListCompara)
        End If

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid3.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is PagerGrid3 Then
            Call Me.PagerGrid3.Inicialize(Me.gvConciliacion, p_ListCompara)
        End If

    End Sub
#End Region

#Region "--- Metodos  ---"

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "ctl00$MainContent$btnAccProcesar"
                Call Me.procesar()
        End Select

    End Sub

    Sub procesar()
        Dim tipobusqueda As String = 1 '  Busqueda por rango de fechas ddlBusqueda.SelectedValue.ToString
        If validarFormulario() = True Then
            If tipobusqueda = 1 Then
                Call Me.BuscarConciliacion(txtFecDesde.Text, txtFecHasta.Text, ddlEntidad.SelectedValue.ToString, tipobusqueda)
            ElseIf tipobusqueda = 2 Then
                Call Me.BuscarConciliacion(txtFecCarga.Text, txtFecCarga.Text, ddlEntidad.SelectedValue.ToString, tipobusqueda)
            End If
        End If

    End Sub

    Sub limpiar()
        txtFecCarga.Text = String.Empty
        txtFecDesde.Text = String.Empty
        txtFecHasta.Text = String.Empty
        ddlEntidad.SelectedValue = 0

    End Sub

    Sub Busquedapor(ByVal tipo As Integer)

        If tipo = 1 Then
            TRinvisible()
            limpiar()
            trFechas.Visible = True

        ElseIf tipo = 2 Then
            TRinvisible()
            limpiar()
            trFecCArga.Visible = True

        End If

    End Sub

    Sub TRinvisible()
        trFechas.Visible = False
        trFecCArga.Visible = False
    End Sub

    Sub Inicializar()
        TRinvisible()
        trFechas.Visible = True
        trGrilla.Visible = True
        divpager.Visible = False  'nhuaringa cambio
        btnExportar.Enabled = False
        cargarEntidad()
    End Sub

    Sub cargarEntidad()
        Ls_EntidadRec = New List(Of clbeCliente)

        Try

            Ls_EntidadRec = fc_ListarEntidadRec()

            If Not (Ls_EntidadRec Is Nothing) Then
                CargarDropDownList(ddlEntidad, Ls_EntidadRec)
            End If

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("EscaleraCobranza_Inicializar", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Private Sub CargarDropDownList(ByRef _DropDownList As System.Web.UI.WebControls.DropDownList, ByVal _Datos As Object)

        _DropDownList.DataSource = _Datos
        _DropDownList.DataBind()

    End Sub

    Private Sub BuscarConciliacion(ByVal fecini As String, ByVal fecfin As String, ByVal ent As String, ByVal tipobusqueda As String)

        Try
            Call Me.ConsultarConciliacion(fecini, fecfin, ent, tipobusqueda)
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConciliaconPagosxDia_Procesar", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try

    End Sub

    Private Sub ConsultarConciliacion(ByVal fecini As String, ByVal fecfin As String, ByVal ent As String, ByVal tipobusqueda As String)

        Entidad.Clientes = New clbeCliente
        Negocio.Operador = New clbcOperador
        Ls_Conciliacion = New List(Of clbeCliente)

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConcultaConciliacionPagosxDia")
        Entidad.Clientes.fecinicio = fecini
        Entidad.Clientes.fecfinal = fecfin
        Entidad.Clientes.Banco = ent
        Entidad.Clientes.TipoAccion = tipobusqueda


        'log.Info(Entidad.PagoLDI.cadenaLog4Net)
        Ls_Conciliacion = Negocio.Operador.ConsultaComparacion(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultaConciliacion", String.Concat("Conciliacion por fec. inicio : ", fecini, ", fec. Fin : ", fecfin, " y Entidad : ", ent))

        If verificargrilla() = False Then
            gvConciliacion.DataSource = Nothing
            trGrilla.Visible = False
            btnExportar.Enabled = False
            divpager.Visible = False  'nhuaringa cambio
            Exit Sub
        Else
            trGrilla.Visible = True
            btnExportar.Enabled = True
            divpager.Visible = True  'nhuaringa cambio
        End If

        p_ListCompara = Ls_Conciliacion

        Call Me.CargarConciliacion()


    End Sub

    Private Sub CargarConciliacion()

        Ls_Conciliacion = New List(Of clbeCliente)
        Ls_Conciliacion = Session("_#wfrmConciliacionPagosxDia")

        Me.gvConciliacion.DataSource = Ls_Conciliacion
        Me.gvConciliacion.DataBind()

    End Sub

    Private Sub LLamarBotonExportar()

        l_Parametros = New List(Of clbeCliente)
        l_Parametros = p_ListCompara

        If p_ListCompara Is Nothing Then
            noAjax.alert(Me, "Session caducada")
        Else
            Call Me.GenerarExcel()
        End If

    End Sub

    Private Sub GenerarExcel()
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarReporte())
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyExportarConciliacion", "Se exporto la Conciliacion")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ConciliacionPagosxDia")
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConciliacionPagosxDia_Exportar", ex.Message.ToString))
        End Try
    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function GenerarReporte() As String
        'nhuaringa cambio
        Dim sb As StringBuilder = New StringBuilder

        'sb.Append("<table style='BORDER-RIGHT: #000000 thin solid; BORDER-TOP: #000000 thin solid; BORDER-LEFT: #000000 thin solid; BORDER-BOTTOM: #000000 thin solid' cellspacing='0' width=800 border=1>")
        'sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 14px; color: darkblue; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        'sb.Append("<td colspan=8 align=center style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "CONCILIACION DE PAGOS POR DIA" & "</td>")
        'sb.Append("</tr>")
        'sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 12px; color: Black; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        'sb.Append("<td colspan=8 align=left style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "Fec. Pago Inicio" & " : " & txtFecDesde.Text.ToString & "</td>")
        'sb.Append("</tr>")
        'sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 12px; color: Black; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        'sb.Append("<td colspan=8 align=left style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "Fec. Pago Final" & " : " & txtFecHasta.Text.ToString & "</td>")
        'sb.Append("</tr>")
        'sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 12px; color: Black; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        'sb.Append("<td colspan=8 align=left style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "Entidad" & " : " & ddlEntidad.SelectedItem.Text.ToString & "</td>")
        'sb.Append("</tr>")
        'sb.Append("<tr>")
        'sb.Append("<td colspan=8 style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>&nbsp;</td>")
        'sb.Append("</tr>")
        'sb.Append("<TR>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Item</TD>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Telefono</TD>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Importe</TD>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Fec. Pago</TD>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Estado</TD>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nro. doc. Autoriza.</TD>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Trace</TD>")
        'sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Canal</TD>") 'PGF=>22/02/2013 - Nuevo campo para el reporte
        'sb.Append("</TR>")

        'Dim Ls_Conciliacion As New List(Of clbeCliente)
        'Ls_Conciliacion = p_ListCompara

        'Dim i As Integer = 0
        'Dim valor As String = ""

        'For Each objSolicitud As clbeCliente In Ls_Conciliacion
        '    sb.Append("<tr>")
        '    sb.Append("<td align=center>" & (i + 1) & "</td>")
        '    sb.Append("<td align=center>&nbsp;" & objSolicitud.telefono & "</td>")
        '    sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.MONTOTOTALPPV & "</td>")
        '    sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.FECHATRANSACCION & "</td>")
        '    sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.estado & "</td>")
        '    sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.NUMDOCAUTORIZADO & "</td>")
        '    sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.TRACE & "</td>")
        '    sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.CANAL & "</td>") 'PGF=>22/02/2013 - Nuevo campo para el reporte
        '    sb.Append("</tr>")

        '    i += 1
        'Next

        'sb.Append("</table>")

        'PGF=>11/04/2013 - Cambiar la forma en que se genera el archivo de Excel
        sb.Append("Entidad:" & vbTab & ddlEntidad.SelectedItem.Text.ToString & vbCrLf)
        sb.Append("Fec. Pago Inicio:" & vbTab & txtFecDesde.Text.ToString & vbCrLf)
        sb.Append("Fec. Pago Final:" & vbTab & txtFecHasta.Text.ToString & vbCrLf)
        sb.Append("Item" & vbTab & _
                  "Telefono" & vbTab & _
                  "Importe" & vbTab & _
                  "Fec. Pago" & vbTab & _
                  "Estado" & vbTab & _
                  "Nro. doc. Autoriza." & vbTab & _
                  "Trace" & vbTab & _
                  "Canal" & vbTab & _
                  "Producto" & vbCrLf)

        Dim Ls_Conciliacion As New List(Of clbeCliente)
        Ls_Conciliacion = p_ListCompara

        Dim i As Integer = 0
        Dim valor As String = ""

        For Each objSolicitud As clbeCliente In Ls_Conciliacion
            sb.Append((i + 1) & vbTab & _
                        objSolicitud.telefono & vbTab & _
                        objSolicitud.MONTOTOTALPPV & vbTab & _
                        objSolicitud.FECHATRANSACCION & vbTab & _
                        objSolicitud.estado & vbTab & _
                        objSolicitud.NUMDOCAUTORIZADO & vbTab & _
                        objSolicitud.TRACE & vbTab & _
                        objSolicitud.CANAL & vbTab & _
                        objSolicitud.PRODUCTO & vbCrLf)
            i += 1
        Next

        Return sb.ToString

    End Function

    Private Function verificargrilla() As Boolean
        verificargrilla = True
        If Ls_Conciliacion Is Nothing OrElse Ls_Conciliacion.Count = 0 Then
            noAjax.alert(Me, "No se encontraron datos..!")
            verificargrilla = False

        End If
    End Function

    Function validarFormulario() As Boolean
        validarFormulario = True
        If ddlBusqueda.SelectedValue = 1 Then

            If txtFecDesde.Text = String.Empty Or txtFecHasta.Text = String.Empty Then
                noAjax.alert(Me, "Debe ingresar ambas fechas")
                validarFormulario = False
                Exit Function
            End If

            If txtFecDesde.Text > txtFecHasta.Text Then
                noAjax.alert(Me, "La fecha inicial debe ser menor o igual a la fecha final")
                validarFormulario = False
                Exit Function
            End If



        ElseIf ddlBusqueda.SelectedValue = 2 Then

            If txtFecCarga.Text = String.Empty Then
                noAjax.alert(Me, "Debe ingresar la fecha de carga de archivo")
                validarFormulario = False
                Exit Function
            End If

        End If

        If ddlEntidad.SelectedValue.ToString = "0" Then
            noAjax.alert(Me, "Debe elegir una entidad")
            validarFormulario = False
            Exit Function
        End If

    End Function

    Private Function fc_ListarEntidadRec() As List(Of clbeCliente)

        fc_ListarEntidadRec = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultasCobranzas_TipoConsulta")

        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_ListarEntidadRec = Negocio.Operador.consultarEntidadRec(Entidad.Clientes)

        Return fc_ListarEntidadRec

    End Function

#End Region



End Class