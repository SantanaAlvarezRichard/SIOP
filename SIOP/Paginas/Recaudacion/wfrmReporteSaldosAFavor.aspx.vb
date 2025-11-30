Imports System
Imports System.IO
Imports System.Data
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Common
Imports System.Configuration
Imports log4net
Imports System.Web.Services
Imports System.Web.Script.Services

Public Class wfrmReporteSaldosAFavor
    Inherits System.Web.UI.Page

#Region "--- VARIABLES ---"

    'Private Const ListaReporte As String = "ListaSaldosAFavor"
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmMantProductos))

    Public Property p_LsResultados() As Object
        Get
            Return Session("_#wfrmReporteSaldosAFavor")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmReporteSaldosAFavor") = value
        End Set
    End Property

#End Region


#Region "--- EVENTOS ---"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not (Page.IsPostBack) Then
            If Session("LOGIN") Is Nothing Then
                Response.Write("<script language='javascript'>window.close()</script>")
                Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
                Response.End()
            End If

            Call Inicializar()
        End If
    End Sub

    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnConsultar.Click

        If ValidaFechas() Then
            ListarTablaRegistrosBusqueda()
        End If
    End Sub


#End Region

#Region "Web Methods"

    ''' <summary>
    ''' WMGrabarConsulta
    ''' </summary>
    ''' <param name="tipoPago"></param>
    ''' <param name="pagoInicio"></param>
    ''' <param name="horIniEnv"></param>
    ''' <param name="pagoFin"></param>
    ''' <param name="horFinEnv"></param>
    ''' <param name="moneda"></param>
    ''' <param name="monedaDesc"></param>
    ''' <param name="origen"></param>
    ''' <param name="origenDesc"></param>
    ''' <param name="idnPago"></param>
    ''' <param name="entidades"></param>
    ''' <param name="entidadesDesc"></param>
    ''' <param name="estdoc"></param>
    ''' <param name="estdocDesc"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    <WebMethod(True)>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function WMGrabarConsulta(ByVal tipoPago As String, ByVal pagoInicio As String, ByVal horIniEnv As String, ByVal pagoFin As String, ByVal horFinEnv As String _
                                            , ByVal moneda As String, ByVal monedaDesc As String, ByVal origen As String, ByVal origenDesc As String,
                                            ByVal idnPago As String, ByVal entidades As String, ByVal entidadesDesc As String, ByVal estdoc As String, ByVal estdocDesc As String) As Dictionary(Of String, Object)

        
        Dim objSaldos As New clbcInOut()
        Dim rptSaldos As New clbeInOut()

        Dim rpta As New Dictionary(Of String, Object)
        Dim CodError As Integer = 0

        Dim cadena As New StringBuilder

        Try
            Dim beanSaldos As New clbeInOut

            If (tipoPago.Equals("1")) Then
                beanSaldos.RSFFecPagoIni = String.Concat(pagoInicio, " ", horIniEnv)
                beanSaldos.RSFFecPagoFin = String.Concat(pagoFin, " ", horFinEnv)
                beanSaldos.RSFFecRegPagoIni = ""
                beanSaldos.RSFFecRegPagoFin = ""
            ElseIf (tipoPago.Equals("2")) Then
                beanSaldos.RSFFecPagoIni = ""
                beanSaldos.RSFFecPagoFin = ""
                beanSaldos.RSFFecRegPagoIni = String.Concat(pagoInicio, " ", horIniEnv)
                beanSaldos.RSFFecRegPagoFin = String.Concat(pagoFin, " ", horFinEnv)
            End If


            beanSaldos.RSFUsuario = HttpContext.Current.Session("Login")
            beanSaldos.RSFEntidad = If(entidades.Length = 0, "-1", entidades)
            beanSaldos.RSFEntidadDesc = If(entidadesDesc.Length = 0, ":. Todos :.", entidadesDesc)
            beanSaldos.RSFMoneda = If(moneda.Length = 0, "-1", moneda)
            beanSaldos.RSFMonedaDesc = monedaDesc
            beanSaldos.RSFOrigen = If(origen.Length = 0, "-1", origen)
            beanSaldos.RSFOrigenDesc = origenDesc
            beanSaldos.RSFEstDoc = If(estdoc.Length = 0, "-1", estdoc)
            beanSaldos.RSFEstDocDesc = If(estdocDesc.Length = 0, ":. Todos :.", estdocDesc)
            beanSaldos.RSFIdnPago = If(idnPago.Length = 0, "", idnPago)
            beanSaldos.RSFEstado = 1

            cadena.Append("Usuario: " & beanSaldos.RSFUsuario)
            cadena.Append(" ,EntidadCod: " & beanSaldos.RSFEntidad)
            cadena.Append(" ,EntidadDes: " & beanSaldos.RSFEntidadDesc)
            cadena.Append(" ,MonedaCod: " & beanSaldos.RSFMoneda)
            cadena.Append(" ,MonedaDesc: " & beanSaldos.RSFMonedaDesc)
            cadena.Append(" ,OrigenCod: " & beanSaldos.RSFOrigen)
            cadena.Append(" ,OrigenDesc: " & beanSaldos.RSFOrigenDesc)
            cadena.Append(" ,ClienteId: " & beanSaldos.RSFIdnPago)
            cadena.Append(" ,Estado: " & beanSaldos.RSFEstado)

            cadena.Append(" ,EstDoc: " & beanSaldos.RSFEstDoc)
            cadena.Append(" ,EstDocDesc: " & beanSaldos.RSFEstDocDesc)

            cadena.Append(" ,PagoIni: " & beanSaldos.RSFFecPagoIni)
            cadena.Append(" ,PagoFin: " & beanSaldos.RSFFecPagoFin)
            cadena.Append(" ,RegPagoIni: " & beanSaldos.RSFFecRegPagoIni)
            cadena.Append(" ,RegPagoFin: " & beanSaldos.RSFFecRegPagoFin)

            rptSaldos = objSaldos.InsertarSaldosAFavor(beanSaldos)

            ''AUDITORIA
            Utils.WebRegistrarAuditoria("gConstkeyTransInsertSald", String.Concat("Se ingreso registro con los datos => ", cadena))
            WebBase.SaveAudit("ConsultaReporteSaldosAFavor", "Se ingreso registro para reporte de pagos") 'IDEA-141929 RU01

            Return rpta
        Catch ex As Exception
            Return rpta
            log.Error(String.Concat("[WMEliminarConsulta] - ", ex.ToString()))
        End Try
    End Function



    ''' <summary>
    ''' WMEliminarConsulta
    ''' </summary>
    ''' <param name="pIdConsulta"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    <WebMethod(True)>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Shared Function WMEliminarConsulta(ByVal pIdConsulta As Integer) As Dictionary(Of String, Object)
        Dim objSaldos As New clbcInOut()
        Dim objPedido As New Dictionary(Of String, Object)
        Dim rptSaldos As New clbeInOut()

        Dim rpta As New Dictionary(Of String, Object)
        Dim CodError As Integer = 0

        Try

            Dim flag_activo As String = "F"
            rptSaldos = objSaldos.EliminarSaldosAFavor(pIdConsulta, flag_activo)

            ''AUDITORIA
            Utils.WebRegistrarAuditoria("gConstkeyTransDeleteSald", String.Concat("Se elimino consulta : ", pIdConsulta))
            WebBase.SaveAudit("ConsultaReporteSaldosAFavor", String.Format("Se elimino consulta : {0}", pIdConsulta)) 'IDEA-141929 RU01

            Return rpta
        Catch ex As Exception
            log.Error(String.Concat("[WMEliminarConsulta] - ", ex.ToString()))
        End Try

    End Function


#End Region



#Region "--- LLENAR COMBOS ---"
    Private Sub ComboOrigenFacturador(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcInOut()
            Dim lista As List(Of clbeInOut) = objNeg.ListaOrigenFacturador()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "OrgFacId"
                    .DataTextField = "OrgFacNombre"
                    .DataBind()
                End With
            End If
            With _ddl
                .Items.Insert(0, New ListItem(":. Todos :.", "-1"))
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Origen de Facturaciòn.")
        End Try
    End Sub
    Private Sub ComboEstadoDocumento(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcInOut()
            Dim lista As List(Of clbeInOut) = objNeg.ListaEstadoDocumento

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "EstDocID"
                    .DataTextField = "EstDocNombre"
                    .DataBind()
                End With
            End If
            With _ddl
                .Items.Insert(0, New ListItem(":. Todos :.", "-1"))
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Estado de Documento.")
        End Try
    End Sub

    Private Sub ComboEntidades(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcInOut()
            Dim lista As List(Of clbeInOut) = objNeg.ListaEntidades()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "EntidadId"
                    .DataTextField = "EntidadNombre"
                    .DataBind()
                End With
            End If
            With _ddl
                .Items.Insert(0, New ListItem(":. Todos :.", "-1"))
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Entidades.")
        End Try
    End Sub

    Private Sub CheckComboEntidades(ByVal _mchk As MultiCheckComboVB)
        Try
            Dim objNeg As New clbcInOut()
            Dim lista As List(Of clbeInOut) = objNeg.ListaEntidades()

            _mchk.AddItems(lista)

        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Entidades.")
        End Try
    End Sub

    Private Sub ComboMonedas(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcInOut()
            Dim lista As List(Of clbeInOut) = objNeg.ListaMonedas()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "MonendaId"
                    .DataTextField = "MonendaNombre"
                    .DataBind()
                End With
            End If
            With _ddl
                .Items.Insert(0, New ListItem(":. Todos :.", "-1"))
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Monedas.")
        End Try
    End Sub

    Private Sub ComboEstados(ByVal _ddl As DropDownList)
        Try
            Dim objNeg As New clbcInOut()
            Dim lista As List(Of clbeInOut) = objNeg.ListaEstados()

            If lista.Count > 0 Then
                With _ddl
                    .DataSource = lista
                    .DataValueField = "Estado"
                    .DataTextField = "EstadoDesc"
                    .DataBind()
                End With
            End If
            With _ddl
                .Items.Insert(0, New ListItem(":. Todos :.", "-1"))
            End With
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar el combo Monedas.")
        End Try
    End Sub


#End Region

#Region "--- FUNCIONES ---"
    Public Function ValidaFechas()
        Dim mensaje As String = ""
        Dim flag As Boolean = True
        If Convert.ToDateTime(String.Concat(txtFecPagoFin.Text, " ", txtTimePagoFin.Text)) < Convert.ToDateTime(String.Concat(txtFecPagoInicio.Text, " ", txtTimePagoInicio.Text)) Then
            flag = False
            mensaje += "Fecha y Hora de Inicio no debe ser mayor que Fecha y Hora Fin \n"
        End If

        If Not flag Then
            Page.ClientScript.RegisterStartupScript(Page.GetType(), "Mensaje", "<script>alert('" + mensaje + "');</script>")
        End If
        Return flag
    End Function
    Public Sub ListarTablaRegistrosBusqueda()
        Try
            Dim objSaldos As New clbcInOut()
            Dim ListaSaldos As List(Of clbeInOut) = New List(Of clbeInOut)

            Dim tipoBusq As Integer = ddlTipoPago.SelectedItem.Value

            Dim fecIni As String = String.Concat(txtFecPagoInicio.Text, " ", txtTimePagoInicio.Text)
            Dim fecFin As String = String.Concat(txtFecPagoFin.Text, " ", txtTimePagoFin.Text)

            Dim entidad As String = If(If(MultiCheckComboVB1.Text.Length = 0, "-1", MultiCheckComboVB1.Text.Substring(0, 1)) = "|", "-1", MultiCheckComboVB1.Text)

            Dim idMoneda As String = ddlMoneda.SelectedValue
            Dim codOrigen As String = ddlOrigen.SelectedValue
            Dim idnPago As String = If(txtIdnPago.Text.Length = 0, String.Empty, txtIdnPago.Text)
            Dim estado As Integer = ddlEstado.SelectedValue
            Dim estdoc As String = ddlEstDoc.SelectedValue

            ListaSaldos = objSaldos.ReporteSaldosAFavor(ddlTipoPago.SelectedItem.Value, fecIni, fecFin, entidad, idMoneda, codOrigen, idnPago, estado, estdoc)

            WebBase.SaveAudit("ConsultaReporteSaldosAFavor", "Consultar solicitudes de reportes de pago") 'IDEA-141929 RU01

            If ListaSaldos.Count > 0 Then
                p_LsResultados = ListaSaldos
                dgLista.DataSource = ListaSaldos
                dgLista.DataBind()
                panelGrilla.Visible = True
                lblMensaje.Text = ""
                PagerGridErrores.Visible = True
            Else
                lblMensaje.Text = "No se encontrò registros en Tabla de Reporte saldos a Favor."
                dgLista.DataSource = Nothing
                dgLista.DataBind()
                panelGrilla.Visible = False
                PagerGridErrores.Visible = False

            End If
        Catch ex As Exception
            log.Error(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.ToString()))
            SIOP.Utils.mensaje(Me, "Error al cargar Tabla de Reporte saldos a Favor.")
        End Try
    End Sub


#End Region

#Region "--- PAGINACION ---"
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        ' Ejecuta la funcion Javascript cada vez que se interactua con la paginación
        Dim strJavaSccript As String
        strJavaSccript = "fn_StylePager();"

        Call Me.PagerGridErrores.SourceData(Me.dgLista, p_LsResultados)
        'ScriptManager.RegisterStartupScript(Me, Me.GetType, "idStylePager", strJavaSccript, True)

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.Inicialize(Me.dgLista, p_LsResultados)

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgLista.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.DescriptionPager(Me.dgLista, p_LsResultados)

    End Sub
#End Region

#Region "--- METODOS GENERALES ---"

    Private Sub Inicializar()
        Call ComboOrigenFacturador(Me.ddlOrigen)
        Call ComboMonedas(Me.ddlMoneda)
        Call ComboEstados(Me.ddlEstado)
        Call CheckComboEntidades(MultiCheckComboVB1)

        Call ComboOrigenFacturador(Me.ddlPOrigen)
        Call ComboMonedas(Me.ddlPMoneda)
        Call ComboEstadoDocumento(Me.ddlPEstDoc)
        Call ComboEstadoDocumento(Me.ddlEstDoc)
        Call CheckComboEntidades(MultiCheckComboVBP)

        Call ListarTablaRegistrosBusqueda()

        ''Pre Cargando Fechas
        Dim fechaAhora As DateTime
        fechaAhora = DateTime.Now
        'Formulario de Bùsqueda
        Me.txtFecPagoInicio.Text = fechaAhora.AddDays(-7).ToString("dd/MM/yyyy")
        Me.txtFecPagoFin.Text = fechaAhora.ToString("dd/MM/yyyy")

        'Formulario Registro Consulta
        Me.txtPFecPagoInicio.Text = fechaAhora.AddDays(-7).ToString("dd/MM/yyyy")
        Me.txtPFecPagoFin.Text = fechaAhora.ToString("dd/MM/yyyy")

    End Sub


#End Region
#Region "--- EVENTO DATAGRID ---"
    Private Sub dgLista_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles dgLista.RowDataBound
        If (e.Row.RowType <> DataControlRowType.DataRow) Then Return


        If e.Row.Cells(11).Text <> "Pendiente" Then
            Dim btnDescarga As ImageButton

            btnDescarga = e.Row.Cells(12).FindControl("imgBtnEliminar")
            e.Row.Cells(13).Controls.Remove(btnDescarga)

        End If
    End Sub
#End Region
End Class