Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmConsolidadoPagos
    Inherits System.Web.UI.Page

    Private Shared ReadOnly Log As ILog = LogManager.GetLogger(GetType(wfrmConsolidadoPagos))

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Me.Inicio()
            Session("LOGIN") = "SCUYA"
        End If
    End Sub

    Private Sub Inicio()
        Me.txtFechaPago.Text = Date.Now.ToString("dd/MM/yyyy")
        Me.txtFechaP.Text = Date.Now.ToString("dd/MM/yyyy")

        Dim objLista As New clbcConsolidadoConciliacion
        Dim lclbeEntidad As List(Of clbeEntidad) = Nothing

        lclbeEntidad = objLista.BlEntidades("", "")

        Dim objItemSel As New clbeEntidad()
        objItemSel.pEntidadID = "-1"
        objItemSel.pEntidadDescripcion = "--Seleccione--"

        lclbeEntidad.Insert(0, objItemSel)
        dllEntidad.DataSource = lclbeEntidad
        dllEntidad.DataValueField = "pEntidadID"
        dllEntidad.DataTextField = "pEntidadDescripcion"
        dllEntidad.DataBind()

        Dim objInput As New clbeMoneda()
        Dim objLista2 As New clbcMoneda()
        Dim lclbeMoneda As List(Of clbeMoneda) = Nothing

        objInput.pMonedaID = ""
        objInput.pNombreLargo = ""
        objInput.pNombreCorto = ""
        objInput.pEstado = 1

        lclbeMoneda = objLista2.BusquedaMonedasActivos(objInput)

        Dim objMoneSel As New clbeMoneda()
        objMoneSel.pCodOAC = "-1"
        objMoneSel.pNombreLargo = "--Selecciones--"
        lclbeMoneda.Insert(0, objMoneSel)
        dllMoneda.DataSource = lclbeMoneda
        dllMoneda.DataValueField = "pCodOAC"
        dllMoneda.DataTextField = "pNombreLargo"
        dllMoneda.DataBind()

        Dim objtipopSel As New clbeTipoPago()
        Dim list As New List(Of clbeTipoPago)
        objtipopSel.pTipoPagoID = "-1"
        objtipopSel.pTipoPagoDescripcion = "--Seleccione--"
        list.Insert(0, objtipopSel)
        dllTipoPago.DataSource = list
        dllTipoPago.DataValueField = "pTipoPagoID"
        dllTipoPago.DataTextField = "pTipoPagoDescripcion"
        dllTipoPago.DataBind()

    End Sub


    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        Dim OSolicitud As New clbcConsolidadoConciliacion
        Dim LstSolicitud As New List(Of clbeSolicitudConsolidado)
        Dim RespuestaCod As String = String.Empty
        Dim RespuestaMsj As String = String.Empty

        LstSolicitud = OSolicitud.FN_ListaSolicitudes(Me.txtFechaPago.Text, RespuestaCod, RespuestaMsj)
        If RespuestaCod = "0" Then
            Me.GV_ConsultaSolicitudes.DataSource = LstSolicitud
            Me.GV_ConsultaSolicitudes.DataBind()
        Else
            Me.GV_ConsultaSolicitudes.DataSource = Nothing
            Me.GV_ConsultaSolicitudes.DataBind()
        End If
    End Sub

    Protected Sub BtnSolicitar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnSolicitar.Click
        Try
            Log.InfoFormat("Inicio proceso solicitud")

            Dim Usuario As String = String.Empty

            Usuario = Session("LOGIN").ToString()

            Dim OConsolidadoConciliacion As New clbcConsolidadoConciliacion
            Dim Mensaje As String = System.Configuration.ConfigurationManager.AppSettings("MSJ_ConfirmacionCorreo")
            OConsolidadoConciliacion.ProcesoConsolidadoPago(Me.txtFechaPago.Text, Usuario).Start()
            ScriptManager.RegisterClientScriptBlock(Me, GetType(Button), "MostrarBtn", "FN_FinalizarProceso('" + Mensaje + "')", True)
        Catch ex As Exception
            Log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
        End Try
    End Sub

    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnConsultar.Click

        Dim vFechaPago As String = txtFechaP.Text
        Dim vEntidad As Integer = dllEntidad.SelectedValue
        Dim vTipoPago As Integer = dllTipoPago.SelectedValue
        Dim vMoneda As String = dllMoneda.SelectedValue
        Dim Usuario As String = String.Empty

        Usuario = Session("LOGIN").ToString()

        Try
            Dim OConsolidadoConciliacion As New clbcConsolidadoConciliacion
            If System.Configuration.ConfigurationManager.AppSettings("FlagRepHojaTrabajo") = "1" Then
                Dim Mensaje As String = System.Configuration.ConfigurationManager.AppSettings("MSJ_ConfirmacionCorreo")
                OConsolidadoConciliacion.ProcesoConsolidadoPagoHT(vFechaPago, Usuario, vEntidad, vTipoPago, vMoneda).Start()
                ScriptManager.RegisterClientScriptBlock(Me, GetType(Button), "MostrarBtn", "alert('" + Mensaje + "')", True)
            Else
                ReporteHojaTrabajo(vFechaPago, vEntidad, vTipoPago, vMoneda)
            End If

        Catch ex As Exception
            Log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", "[Error en Método/Función/Evento: btnConsultar_Click] : " & ex.ToString()))
            SIOP.Utils.mensaje(Me, "Se ha presentado un error al exportar el Reporte de Hoja de Trabajo.")
        End Try
    End Sub
    Public Function getReplaceComa(ByVal str As String) As String
        Return str.Replace(",", "")
    End Function

    Private Sub ReporteHojaTrabajo(ByVal vFechaPago As String, ByVal vEntidad As String, ByVal vTipoPago As String, ByVal vMoneda As String)

        Dim objNegocio As New clbcConsolidadoConciliacion
        Dim ObjConsolidado As New ObjetoReporteHojaTrabjo

        ObjConsolidado = objNegocio.BReporteHojaTrabajo(vFechaPago, vEntidad, vTipoPago, vMoneda, "", "")

        Dim st As New StringBuilder
        Dim lReporte1 As New List(Of cpagt_ht_entidad_rec)
        Dim lReporte2 As New List(Of cpagt_ht_entidad_rec)
        Dim lReportep1 As New List(Of cpagt_ht_plataforma)
        Dim lReportep2 As New List(Of cpagt_ht_plataforma)

        lReporte1 = ObjConsolidado.cpagt_ht_entidad_rec1
        lReporte2 = ObjConsolidado.cpagt_ht_entidad_rec2
        lReportep1 = ObjConsolidado.cpagt_ht_plataforma1
        lReportep2 = ObjConsolidado.cpagt_ht_plataforma2


        Dim linea As String = String.Empty
        Dim delimitadorTitulo As String = ","
        Dim delimitadorCuerpo As String = ","
        Dim arrayTitle1() As String = {"Cod Entidad", "Entidad", "Tipo Pago", "Fecha Pago", "Dato Pago", "Codigo Cliente", "Moneda", "Monto", "Nro Operacion", "Codigo Sap", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Terminal", "Estado", "Código Transacción"}
        Dim arrayTitle2() As String = {"Cod Entidad", "Entidad", "Tipo Pago", "Origen", "Fecha Pago", "Dato Pago", "Codigo Cliente", "Nombre Cliente", "Num Operacion", "Num Recibo", "Moneda", "Monto", "Codigo SAP", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Estado", "Codigo Transaccion"}
        Dim nombreArch As String = "ReporteHojaTrabajo_FPago_" & dllEntidad.SelectedValue & "_" & dllTipoPago.SelectedValue() & "_" & dllMoneda.SelectedValue & "_" & Format(Now, "yyyyMMdd")

        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle1))
        If lReporte1 IsNot Nothing Then
        For Each i As cpagt_ht_entidad_rec In lReporte1
            linea = i.EREHI_ENTIDAD.ToString() & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_DES_ENTIDAD.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.EREHV_DESC_TIPO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHD_FEC_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_DATO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_CUSTOMER_ID.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_MONEDA.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHN_IMPORTE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_NUM_OPERACION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_COD_SAP.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_NUMOPER_TRANSAC.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_DNI.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_TRACE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_TELEFONO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_COD_RA.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_IDEN_SERVICIO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_TERMINAL.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.EREHV_DES_ESTADO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_COD_TRANSACCION.ToString())
            st.AppendLine(linea)
        Next
        End If



        st.AppendLine(String.Empty)
        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle1))
        If lReporte2 IsNot Nothing Then
        For Each i As cpagt_ht_entidad_rec In lReporte2
            linea = i.EREHI_ENTIDAD.ToString() & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_DES_ENTIDAD.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.EREHV_DESC_TIPO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHD_FEC_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_DATO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_CUSTOMER_ID.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_MONEDA.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHN_IMPORTE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_NUM_OPERACION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_COD_SAP.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_NUMOPER_TRANSAC.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_DNI.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_TRACE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_TELEFONO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_COD_RA.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_IDEN_SERVICIO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_TERMINAL.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.EREHV_DES_ESTADO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.EREHV_COD_TRANSACCION.ToString())
            st.AppendLine(linea)
        Next
        End If


        st.AppendLine(String.Empty)
        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle2))
        If lReportep1 IsNot Nothing Then
        For Each i As cpagt_ht_plataforma In lReportep1
            linea = i.PLAHI_ENTIDAD & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_DES_ENTIDAD.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.PLAHV_DESC_TIPO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_ORIGEN.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHD_FEC_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_DATO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_CUSTOMER_ID.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NOMBRE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_OPERACION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_RECIBO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_MONEDA.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHN_IMPORTE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_COD_SAP.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_TRANSACCION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_DNI.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_TRACE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_SERVICIO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_DRAM.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_SERVICIO.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.PLAHI_DEC_ESTADO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_COD_TRANSACCION.ToString())
            st.AppendLine(linea)
        Next
        End If


        st.AppendLine(String.Empty)
        st.AppendLine(String.Join(delimitadorTitulo, arrayTitle2))
        If lReportep2 IsNot Nothing Then
        For Each i As cpagt_ht_plataforma In lReportep2
            linea = i.PLAHI_ENTIDAD & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_DES_ENTIDAD.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.PLAHV_DESC_TIPO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_ORIGEN.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHD_FEC_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_DATO_PAGO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_CUSTOMER_ID.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NOMBRE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_OPERACION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_RECIBO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_MONEDA.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHN_IMPORTE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_COD_SAP.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_TRANSACCION.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_DNI.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_IDENTIFICADOR.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_TRACE.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_SERVICIO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_NUM_DRAM.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_SERVICIO.ToString()) & delimitadorCuerpo & _
                            getReplaceComa(i.PLAHI_DEC_ESTADO.ToString()) & delimitadorCuerpo & _
                        getReplaceComa(i.PLAHV_COD_TRANSACCION.ToString())
            st.AppendLine(linea)
        Next
        End If


        Response.Clear()
        Response.Charset = ""
        Response.ContentType = "text/csv"
        Response.ContentEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1")
        Response.AddHeader("content-disposition", "attachment; filename=" + nombreArch + ".csv")
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Output.Write(st.ToString())
        Response.Flush()
        Response.End()

    End Sub

    Protected Sub dllEntidad_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dllEntidad.SelectedIndexChanged

        Dim objLista As New clbcConsolidadoConciliacion
        Dim lclbeTipoPago As New List(Of clbeTipoPago)
        Dim vFechaPago As String = txtFechaP.Text
        Dim dEntidad As Double = dllEntidad.SelectedValue
        Try

            dllTipoPago.Items.Clear()
            lclbeTipoPago = objLista.BlTipoPagos(vFechaPago, dEntidad, "", "")


            Dim objtipopSel As New clbeTipoPago()
            objtipopSel.pTipoPagoID = "-1"
            objtipopSel.pTipoPagoDescripcion = "--Seleccione--"
            lclbeTipoPago.Insert(0, objtipopSel)
            dllTipoPago.DataSource = lclbeTipoPago
            dllTipoPago.DataValueField = "pTipoPagoID"
            dllTipoPago.DataTextField = "pTipoPagoDescripcion"
            dllTipoPago.DataBind()

        Catch ex As Exception

        End Try
    End Sub
End Class