Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net
Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Common
Imports System.Configuration
Public Class wfrmImportaPagoPPV
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadenaLog4Net As String = String.Empty
    Private StrMensaje As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmImportaPagoPPV))
    Private MsgScript As String = String.Empty
    Private Ls_EntidadRec As List(Of clbeCliente) = Nothing

    Private Ls_Pagos As List(Of clbeCliente) = Nothing
    'Private Ls_Consumo As List(Of clbeTopeConsumo) = Nothing
    Private CadReporte As StringBuilder = Nothing
    Private Accion As String
    Private l_Parametros As List(Of clbeCliente) = Nothing
    Private Property p_Reporte() As Object
        Get
            Return Session("consultaRedBloqueo")
        End Get
        Set(ByVal value As Object)
            Session("consultaRedBloqueo") = value
        End Set
    End Property
    Private Property p_Parametros() As Object
        Get
            Return Session("ParametrosRedBloqueo")
        End Get
        Set(ByVal value As Object)
            Session("ParametrosRedBloqueo") = value
        End Set
    End Property

#End Region

#Region "--- Eventos ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'sm.RegisterPostBackControl(btnImportar)
        sm.RegisterPostBackControl(btnExportar)
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            Inicializar()
        End If

        RecargaPagina()
    End Sub

    Protected Sub Evento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlEntRecaudadora.SelectedIndexChanged
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is ddlEntRecaudadora Then
            PanelTipoAccion(ddlEntRecaudadora.SelectedValue.ToString)
        End If

    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender

        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)

    End Sub

    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click ', btnImportar.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is btnImportar Then

            importarPagos()
        ElseIf sender Is btnExportar Then

            ExportarDatos()
        End If

    End Sub
#End Region

#Region "--- Metodos ---"

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "ctl00$MainContent$btnImportar"
                Call Me.importarPagos()
            Case "ctl00$MainContent$btnExportar"
                Call Me.ExportarDatos()
        End Select

    End Sub

    Sub PanelTipoAccion(ByVal entidad As String)
        If entidad = "0" Or txtFecDesde.Text = "" Then
            FormularioInvisible()
        Else
            btnExportar.Enabled = True
        End If

    End Sub

    Sub Inicializar()
        FormularioInvisible()

        Ls_EntidadRec = New List(Of clbeCliente)

        Try

            Ls_EntidadRec = fc_ListarEntidadRec()

            If Not (Ls_EntidadRec Is Nothing) Then
                CargarDropDownList(ddlEntRecaudadora, Ls_EntidadRec)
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

    Sub FormularioInvisible()
        With Me
            '.btnImportar.Enabled = False
            .btnExportar.Enabled = False
        End With
    End Sub

    Sub importarPagos()
        If validaroFormulario() = True Then
            Dim fecha As String = txtFecDesde.Text.Trim
            Dim Entidad As String = ddlEntRecaudadora.SelectedItem.Text.ToString
            Dim Ventidad As String = ddlEntRecaudadora.SelectedValue.ToString
            Accion = "I"
            If ExistenPagosCargados(fecha, Ventidad) = False Then
                If cargarPagos(fecha, Ventidad) = True Then
                    Ajax.alert(Me, "La importacion se realizo exitosamente!")
                Else
                    Ajax.alert(Me, "Hubo un error al realizar la importacion de datos")
                End If
            End If
        End If
        
    End Sub

    Private Sub ExportarDatos()
        If validaroFormulario() = True Then
            Accion = "C"
            p_Reporte = fc_PagoPPV_INSSEL()
            If p_Reporte Is Nothing Then
                noAjax.alert(Me, "No hay datos con los parametros indicados.")
            Else
                LLamarBotonExportar()
            End If
        End If
    End Sub

    Private Sub LLamarBotonExportar()

        l_Parametros = New List(Of clbeCliente)
        l_Parametros = p_Reporte

        If p_Reporte Is Nothing Then
            noAjax.alert(Me, "Session caducada")
        Else
            Call Me.GenerarExcel()
        End If

    End Sub

    Private Sub GenerarExcel()
        Try
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarReporte())
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyExportarPagoPPV", "Se exporto el pago PPV")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "ImportarPagoPPV")
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ImportarPagoPPV_Exportar", ex.Message.ToString))
            'noAjax.alert(Me, ex.Message.ToString)
        End Try
    End Sub

#End Region

#Region "--- Funciones ---"

    Function validaroFormulario() As Boolean

        validaroFormulario = True

        If txtFecDesde.Text = String.Empty Then
            noAjax.alert(Me, "Debe ingresar la fecha de pago")
            validaroFormulario = False
            Exit Function
        End If

        If ddlEntRecaudadora.SelectedValue = 0 Then
            noAjax.alert(Me, "Debe seleccionar una entidad de la lista")
            validaroFormulario = False
            Exit Function
        End If

    End Function

    Private Function GenerarReporte() As String

        Dim sb As StringBuilder = New StringBuilder

        sb.Append("<table style='BORDER-RIGHT: #000000 thin solid; BORDER-TOP: #000000 thin solid; BORDER-LEFT: #000000 thin solid; BORDER-BOTTOM: #000000 thin solid' cellspacing='0' width=800 border=1>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 14px; color: darkblue; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=21 align=center style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "PAGOS RECARGAS VIRTUALES" & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 12px; color: Black; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=21 align=left style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "Entidad" & " : " & ddlEntRecaudadora.SelectedItem.Text.ToString & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 12px; color: Black; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=21 align=left style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "Fecha Pago" & " : " & txtFecDesde.Text & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr>")
        sb.Append("<td colspan=21 style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>&nbsp;</td>")
        sb.Append("</tr>")
        sb.Append("<TR>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Item</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Adquiriente</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Vendedor</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Comercio</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cod. Transaccion</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Status</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Reversal</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Cod. Respuesta</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fec. Transacc.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Hor. Transacc.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Teléfono</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Canal</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro. Doc. Telco.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro. Ref.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro. Doc. Autoriz.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nro. Doc. Anul.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Trace</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tiempo Sis.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Motivo rec.</TD>")
        sb.Append("</TR>")


        Dim Ls_Pagos As New List(Of clbeCliente)
        Ls_Pagos = p_Reporte

        Dim i As Integer = 0
        Dim valor As String = ""


        For Each objSolicitud As clbeCliente In Ls_Pagos
            sb.Append("<tr>")
            sb.Append("<td align=center>" & (i + 1) & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.ADQUIRIENTE & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.VENDEDOR & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.COMERCIO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.CODIGOTRANSACCION & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.STATUSPPV & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.REVERSAL & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.CODIGORESPUESTA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.FECHATRANSACCION & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.HORATRANSACCION & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.MONEDAPPV & "</td>") 'nhuaringa
            sb.Append("<td align=center>&nbsp;" & objSolicitud.MONTO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.telefono & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.CANAL & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.NUMDOC_TELCO & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.NUMEROREFERENCIA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.NUMDOCAUTORIZADO & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.NUMDOCAUTANULADO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.TRACE & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.TIEMPOSISTEMA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.DESCMOTIVOREC & "</td>")
            sb.Append("</tr>")

            i += 1
        Next

        sb.Append("</table>")
        Return sb.ToString



    End Function

    Function cargarPagos(ByVal fecha As String, ByVal entidad As String) As Boolean
        cargarPagos = True
        If fc_PagoPPV_INSSEL.Item(0).rpta = "OK" Then

            cargarPagos = True
        Else
            cargarPagos = False
        End If

    End Function

    Private Function ExistenPagosCargados(ByVal fecha As String, ByVal codEntidad As String) As Boolean
        ExistenPagosCargados = True
        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Ls_Pagos = New List(Of clbeCliente)

        Dim c_consulta As New Consultas

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ImportarPAgoPPV", "VErificarExistenPagos")

        log.Info(Entidad.Clientes.cadenaLog4Net)

        Entidad.Clientes.fechaPago = fecha
        Entidad.Clientes.nroReferencia = codEntidad
        Ls_Pagos = Negocio.EstadoCuenta.ExistenPagosCargados(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("AccionesMasivas", String.Concat("BuscarSegmentos : ", ""))

        WebBase.SaveAudit("TrxImportarPagosPPV", String.Format("Buscar Segementos")) 'IDEA-141929 RU01

        If Ls_Pagos Is Nothing OrElse Ls_Pagos.Count = 0 Then
            ExistenPagosCargados = True
            Ajax.alert(Me, "Ocurrio un error al verificar si existen los pagos")
            Exit Function

        End If

        If Ls_Pagos.Item(0).rpta = "OK" Then
            Ajax.alert(Me, "Ya existen pagos registrados en la fecha y entidad indicados")
            ExistenPagosCargados = True
        ElseIf Ls_Pagos.Item(0).rpta = "NO OK" Then
            ExistenPagosCargados = False
        ElseIf Ls_Pagos.Item(0).rpta = "NO DATA" Then
            Ajax.alert(Me, "No existe data para realizar la importacion")
            ExistenPagosCargados = True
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

    Private Function fc_PagoPPV_INSSEL() As List(Of clbeCliente)

        fc_PagoPPV_INSSEL = New List(Of clbeCliente)
        Negocio.Operador = New clbcOperador
        Entidad.Clientes = New clbeCliente

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ImportarPagosPPV")
        Entidad.Clientes.FecPago = txtFecDesde.Text
        Entidad.Clientes.Banco = ddlEntRecaudadora.SelectedValue
        Entidad.Clientes.Accion = Accion
        log.Info(Entidad.Clientes.cadenaLog4Net)
        fc_PagoPPV_INSSEL = Negocio.Operador.PagoxFechaEntidad(Entidad.Clientes)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyImportarPagoPPV", "Se importaron los pagos en al PPV  en la fecha :" + Entidad.Clientes.FecPago + " y el Banco : " + Entidad.Clientes.Banco)

        WebBase.SaveAudit("TrxImportarPagosPPV", "Se importaron los pagos en al PPV") 'IDEA-141929 RU01

        If fc_PagoPPV_INSSEL.Count = 0 Then
            Return Nothing
        Else
            Return fc_PagoPPV_INSSEL
        End If


    End Function

#End Region

End Class