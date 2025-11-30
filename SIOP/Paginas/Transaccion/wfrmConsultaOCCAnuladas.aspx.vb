Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmConsultaOCCAnuladas
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private Ls_Occs As List(Of clbeOCC) = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmConsultaOCCAnuladas))
    Private l_Parametros As List(Of clbeOCC) = Nothing
    Private CadReporte As StringBuilder = Nothing
    Private PagOrigen As Object = Nothing

    Public Property p_ListOCC() As Object
        Get
            Return Session("_#wfrmConsultaOCCAnuladas")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmConsultaOCCAnuladas") = value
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
        Else
            Dim accion As String = hfAccion.Value
            hfAccion.Value = "A"
            Select Case accion
                Case "E"
                    Exportar()
            End Select
        End If

        sm.RegisterPostBackControl(PagerGrid3)

        RecargaPagina()
    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvOccs.DataBound
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is gvOccs Then
            Call Me.PagerGrid3.DescriptionPager(Me.gvOccs, p_ListOCC)
        End If
    End Sub

    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid3.ChangePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGrid3 Then
            Call Me.PagerGrid3.SourceData(Me.gvOccs, p_ListOCC)
        End If
    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid3.InicializePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGrid3 Then
            Call Me.PagerGrid3.Inicialize(Me.gvOccs, p_ListOCC)
        End If
    End Sub

#End Region

#Region "--- Metodos ---"

    Sub Inicializar()
        lblCuenta.Text = Session("_#wfrmAnulacionMasivaOCCCodCuenta").ToString
        lblCliente.Text = Session("_#wfrmAnulacionMasivaOCCCliente").ToString
        trPie.Visible = False
        hfAccion.Value = "A"
    End Sub

    Private Sub RecargaPagina()
        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")
        If String.IsNullOrEmpty(__EVENTTARGET) Then
            WebBase.SaveAudit("gConstkeyConsultaOCCs", "Consulta de OCCs por Nro Cuenta anuladas") 'IDEA-141929 RU01
            Call Me.BuscarOCCs(lblCuenta.Text)
            Return
        End If
    End Sub

    Private Sub Exportar()
        l_Parametros = New List(Of clbeOCC)
        l_Parametros = p_ListOCC

        If p_ListOCC Is Nothing Then
            noAjax.alert(Me, "Session caducada")
        Else
            Call Me.GenerarExcel()
        End If
    End Sub

    Private Sub GenerarExcel()
        Try
            CadReporte = New StringBuilder
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Generar Excel ")))
            CadReporte.Append(GenerarReporte())
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Generación Excel")))
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyExportarOCCAnuladas", "Se exporto la Conciliacion")
            Claro.SIOP.Common.Exportar.Excel(Me, CadReporte.ToString, "OCCAnuladas")
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("OCCAnuladas_Exportar", ex.Message.ToString))
        End Try
    End Sub

    Private Sub BuscarOCCs(ByVal cuenta As String)
        Try
            Entidad.Occs = New clbeOCC()
            Negocio.OCC = New clbcOCC()
            Ls_Occs = New List(Of clbeOCC)
            Entidad.Occs.CadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaOCCsAnuladasxCliente")
            Entidad.Occs.Cuenta = cuenta
            Entidad.Occs.Estado = 1  'Anulaciones realizadas con èxito
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Consulta OCC Anuladas - Nro Cuenta :", Entidad.Occs.Cuenta)))
            Ls_Occs = Negocio.OCC.consultarOCCAnuladas(Entidad.Occs)
            SIOP.Utils.WebRegistrarAuditoria("gConstkeyConsultaOCCsAnuladas", String.Concat("Consulta de OCCs Anuladas. Nro Cuenta : ", Entidad.Occs.Cuenta))
            If verificargrilla() = False Then
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Consulta OCC Anuladas - Resultado Vacio - Nro Cuenta :", Entidad.Occs.Cuenta)))
                gvOccs.DataSource = Nothing
                divpager.Visible = False
                txtTotalOccs.Text = ""
                trMensaje.Visible = True
                trPie.Visible = False
                btnExportar.Visible = False
                Exit Sub
            End If
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Consulta OCC Anuladas - Nro Cuenta :", Entidad.Occs.Cuenta)))
            lblMensaje.Text = ""
            trMensaje.Visible = False
            trPie.Visible = True
            divpager.Visible = True
            trCliente.Visible = True
            btnExportar.Visible = True
            p_ListOCC = Ls_Occs
            Call Me.CargarOCCs()
        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("ConsultarOCCs_Anuladas_SIOP", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString)
        End Try
    End Sub

    Private Sub CargarOCCs()
        Ls_Occs = New List(Of clbeOCC)
        Ls_Occs = Session("_#wfrmConsultaOCCAnuladas")
        If Ls_Occs.Count > 0 Then
            lblCliente.Text = Ls_Occs.Item(0).Razon_social
            lblCuenta.Text = Ls_Occs.Item(0).Cuenta
        End If
        txtTotalOccs.Text = Ls_Occs.Count
        Me.gvOccs.DataSource = Ls_Occs
        Me.gvOccs.DataBind()
    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function GenerarReporte() As String
        Dim sb As StringBuilder = New StringBuilder

        sb.Append("Còdigo Cuenta:" & vbTab & lblCuenta.Text & vbCrLf)
        sb.Append("Cliente:" & vbTab & lblCliente.Text & vbCrLf)
        sb.Append("Item" & vbTab & _
                  "Nro. OCC" & vbTab & _
                  "Nombre OCC" & vbTab & _
                  "Fact. Seleccionada" & vbTab & _
                  "Periodo" & vbTab & _
                  "Importe" & vbTab & _
                  "Comentario" & vbTab & _
                  "Fecha Ingreso" & vbTab & _
                  "Cuenta Contable" & vbTab & _
                  "Fecha Validez" & vbTab & _
                  "Motivo Anulaciòn" & vbTab & _
                  "Usuario" & vbTab & _
                  "Fecha Proceso" & vbTab & _
                  "Aplicativo" & vbCrLf)

        Dim Ls_Anuladas As New List(Of clbeOCC)
        Ls_Anuladas = p_ListOCC

        Dim i As Integer = 0
        Dim valor As String = ""

        For Each objAnulada As clbeOCC In Ls_Anuladas
            sb.Append((i + 1) & vbTab & _
                        objAnulada.Nro_occ & vbTab & _
                        objAnulada.Nombre_occ & vbTab & _
                        objAnulada.Fac_seleccion & vbTab & _
                        objAnulada.Periodo & vbTab & _
                        String.Format(objAnulada.Importe, "9999999999.99") & vbTab & _
                        objAnulada.Comentario & vbTab & _
                        objAnulada.Fecha_ingreso & vbTab & _
                        objAnulada.Cta_contable & vbTab & _
                        objAnulada.Fecha_validez & vbTab & _
                        objAnulada.Motivo_anulacion & vbTab & _
                        objAnulada.Usuario & vbTab & _
                        objAnulada.Fecha_proceso & vbTab & _
                        objAnulada.Aplicativo & vbCrLf)
            i += 1
        Next

        Return sb.ToString

    End Function

    Private Function verificargrilla() As Boolean
        verificargrilla = True
        If Ls_Occs Is Nothing OrElse Ls_Occs.Count = 0 Then
            lblMensaje.Text = "No existen Occs Anuladas por SIOP..."
            verificargrilla = False
        End If
    End Function

#End Region

End Class