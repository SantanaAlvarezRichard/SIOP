Imports System
Imports System.IO

Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.Configuration
Imports log4net

Partial Class wfrmEstatusAfiliacion
    Inherits System.Web.UI.Page



    Private ListaSalida As New List(Of clbeSolicitud)
    Private webBase As WebBase = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(clbcSolicitud))






    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        'sm.RegisterPostBackControl(btnExportar)
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If
        If Not Page.IsPostBack Then
            Me.Inicio()
        End If
        'Call Me.Buscar()

    End Sub



    Private Sub Inicio()
        SIOPconfig.SiopListItem(Claro.SIOP.Common.Comunes.SiopConfig.TipoCuenta, ddlTipoCuenta)
        ddlEntidad.Items.Clear()
        ddlEntidad.Items.Add(New ListItem("Seleccione", "-Seleccione-"))
        ddlEntidad.Items.Add(New ListItem("TODOS", 0))
        ddlEntidad.DataBind()

        SIOPconfig.SiopListItem(Claro.SIOP.Common.Comunes.SiopConfig.estados, ddlEstado)

        Dim oAfiliacionDesafiliacion As New clbcSolicitud()
        ddlCiclo.DataSource = oAfiliacionDesafiliacion.ListarCiclo(CStr(Session("CadenaAleatoria")))
        ddlCiclo.DataTextField = "Descripcion1"
        ddlCiclo.DataValueField = "Codigo1"
        ddlCiclo.DataBind()
        ddlCiclo.Items.Insert(0, New ListItem("TODOS", "00"))

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Dim vTelefono, vMonto As String
        Dim rMsg As String = ""
        Dim ListaRegistros As New List(Of clbeEstatusAfiliacion)
        Dim objProceso As New clbcSolicitud
        Dim fechaDesde As String = ""
        Dim fechaHasta As String = ""

        fechaDesde = txtFecDesde.Text
        fechaHasta = txtFecHasta.Text
        Try

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - objProceso.CargaMasivaAfiliacionDesafiliacion()")))

            ListaRegistros = objProceso.ListarStatusCuenta(Convert.ToInt32(ddlEntidad.SelectedValue), fechaDesde, fechaHasta, ddlEstado.SelectedValue, ddlCiclo.SelectedValue, CStr(Session("CadenaAleatoria")))

        Catch ex As Exception

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - objProceso.CargaMasivaAfiliacionDesafiliacion()", "Error: ", ex)))
            Utils.mensaje(Me, "Ocurrió un error")
        End Try

        Session("ListaInsercion") = ListaRegistros
        dgLista.DataSource = ListaRegistros
        dgLista.DataBind()
        'up8.Update()

        If ListaRegistros.Count > 0 Then
            panelGrilla.Visible = True
            btnExportar.Visible = True
        Else
            btnExportar.Visible = False
            panelGrilla.Visible = False
            Utils.mensaje(Me, "No se encontraron valores")
        End If
        vTelefono = String.Empty
        vMonto = String.Empty
        WebBase = New WebBase
        webBase.registrarAuditoria("AuditTransStatusAfil", "Consulta Estatus de Afiliacion y Desafiliacion", vTelefono, vMonto)

    End Sub

    Protected Sub ddlTipoCuenta_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoCuenta.SelectedIndexChanged

        Dim oAfiliacionDesaficliacion As New clbcSolicitud()
        Dim objItemSel As New clbeObjetoGenerico("-Seleccione-", "Seleccione")
        Dim Lista As List(Of clbeObjetoGenerico) = oAfiliacionDesaficliacion.ListarEntidad(ddlTipoCuenta.SelectedValue, CStr(Session("CadenaAleatoria")))

        If ddlTipoCuenta.SelectedIndex = 0 Then
            Dim objItem As New clbeObjetoGenerico("0", "TODOS")
            Lista.Insert(0, objItem)
        End If
        Lista.Insert(0, objItemSel)
        ddlEntidad.DataSource = Lista
        ddlEntidad.DataTextField = "Descripcion1"
        ddlEntidad.DataValueField = "Codigo1"
        ddlEntidad.DataBind()

    End Sub


    Private Sub MostrarExcel()

        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("Content-Disposition", "attachment;filename=Estatus_Afiliacion.xls")
        Response.ContentType = "application/vnd.ms-excel"
        Response.Charset = ""
        Me.EnableViewState = False

        Dim oStringWriter As System.IO.StringWriter
        Dim oHTMLTextWriter As System.Web.UI.HtmlTextWriter
        oStringWriter = New System.IO.StringWriter
        oHTMLTextWriter = New System.Web.UI.HtmlTextWriter(oStringWriter)
        'Response.Charset = ""
        Response.ContentEncoding = System.Text.Encoding.Default
        Response.Write(GenerarReporte())

        Response.End()

    End Sub


    Private Function GenerarReporte() As String

        Dim sb As StringBuilder = New StringBuilder

        sb.Append("<table style='BORDER-RIGHT: #000000 thin solid; BORDER-TOP: #000000 thin solid; BORDER-LEFT: #000000 thin solid; BORDER-BOTTOM: #000000 thin solid' cellspacing='0' width=800 border=1>")
        sb.Append("<tr style='font-family: Arial, Helvetica, sans-serif;font-size: 14px; color: darkblue; font-weight: normal; vertical-align: middle;text-align: left;text-decoration:none'>")
        sb.Append("<td colspan=7 align=center style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>" & "ESTATUS AFILIACION" & "</td>")
        sb.Append("</tr>")
        sb.Append("<tr>")
        sb.Append("<td colspan=7 style='BORDER-TOP: #FFFFFF thin solid; BORDER-BOTTOM: #FFFFFF thin solid' border=1>&nbsp;</td>")
        sb.Append("</tr>")
        sb.Append("<TR>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nro.</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >ID Cliente</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Código</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Ciclo</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre de Cliente</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre de Contacto</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Apellido de Contacto</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Dirección</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Telf. Contacto1</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Telf. Contacto2</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo de Cliente</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Solicitud</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Entidad</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Moneda</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Tipo de Cuenta</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Número de Cuenta</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Nombre del Titular</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>DNI del Titular</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Vencimiento</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto Max. Debito</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Motivo de Rechazo</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha de Rechazo</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha de Aprobado</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Segmento</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Teléfono</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Factura</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Deuda</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Num. de Reclamo</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Monto Disputa</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Punto de Venta</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Consultor</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Ult. Usuario</TD>")
        sb.Append("<TD style='font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Origen</TD>")
        sb.Append("</TR>")


        Dim ListaInsercion As New List(Of clbeEstatusAfiliacion)
        ListaInsercion = TryCast(Session("ListaInsercion"), List(Of clbeEstatusAfiliacion))


        Dim i As Integer = 0
        Dim valor As String = ""


        For Each objSolicitud As clbeEstatusAfiliacion In ListaInsercion
            sb.Append("<tr>")
            sb.Append("<td align=center>" & (i + 1) & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.IDCLIENTE & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.CODIGO & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.CICLO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.NOMBRE_CLIENTE & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.NOMBRE_CONTACTO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.APELLIDO_CONTACTO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.DIRECCION & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.TELEFONO_CONTACTO1 & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.TELEFONO_CONTACTO2 & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.TIPO_CLIENTE & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.FECHA_SOLICITUD & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.ENTIDAD & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.MONEDA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.TIPO_CUENTA & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.NUMERO_CUENTA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.NOMBRE_TITULAR & "</td>")
            sb.Append("<td align=center style='mso-number-format: \@'>&nbsp;" & objSolicitud.DNI_TITULAR & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.FECHA_VENCIMIENTO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.MONTO_MAXIMO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.ESTADO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.MOTIVO_RECHAZO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.FECHA_RECHAZO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.FECHA_APROBADO & "</td>")

            sb.Append("<td align=center>&nbsp;" & objSolicitud.SEGMENTO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.TELEFONO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.FACTURA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.DEUDA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.CODIGO_CASO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.MONTO_DISPUTA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.PUNTO_VENTA & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.CONSULTOR & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.USUARIO & "</td>")
            sb.Append("<td align=center>&nbsp;" & objSolicitud.ORIGEN & "</td>")
            sb.Append("</tr>")



            i += 1
        Next




        sb.Append("</table>")

        Return sb.ToString

    End Function




    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExportar.Click
        MostrarExcel()
    End Sub

    Protected Sub dgLista_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgLista.PageIndexChanging

        dgLista.PageIndex = e.NewPageIndex

        Dim ListaInsercion As New List(Of clbeEstatusAfiliacion)
        ListaInsercion = TryCast(Session("ListaInsercion"), List(Of clbeEstatusAfiliacion))
        dgLista.DataSource = ListaInsercion

        dgLista.DataBind()
    End Sub

    Protected Sub dgLista_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dgLista.RowDataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender IsNot dgLista Then Return

        If e.Row.RowType <> DataControlRowType.Pager OrElse Session("ListaInsercion") Is Nothing Then Return

        Paginacion.Paginacion_Descripcion(sender, e.Row, Session("ListaInsercion"))
    End Sub

    Protected Sub dgLista_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles dgLista.RowCommand
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender IsNot Me.dgLista Then Return

        Paginacion.Paginacion_Botones(sender, e.CommandName)
        Me.btnBuscar_Click(sender, e)
    End Sub

    Protected Sub ddlEntidad_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlEntidad.SelectedIndexChanged
        If ddlEntidad.SelectedIndex = 0 Then
            ddlTipoCuenta.SelectedIndex = 0
            ddlTipoCuenta_SelectedIndexChanged(sender, e)
        End If
    End Sub
End Class
