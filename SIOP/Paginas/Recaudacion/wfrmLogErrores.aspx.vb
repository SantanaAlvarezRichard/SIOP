Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Entidades

Public Class wfrmLogErrores
    Inherits System.Web.UI.Page
    Private Const ListaLog As String = "ListaLog"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            llenarComboParametroDeT(7, ddlTipoLog)
            llenarComboParametroDeT(8, ddlEtapaProc)
            llenarComboParametroDeT(10, ddlFuenteError)
            llenaComboServ()
        End If
    End Sub

    Private Sub listarLogProceso()
        Dim objNeg As New clbcLogProceso
        Dim objListEnt As List(Of clbeLogProceso)
        Dim objEnt As New clbeLogProceso
        Dim cantReg As Integer

        lblMensaje.Text = ""
        lblMensaje.ForeColor = Drawing.Color.Navy

        If txtCodProceso.Text.Trim.Length = 0 Then
            objEnt.ID_PROCESO = 0
        Else
            objEnt.ID_PROCESO = txtCodProceso.Text
        End If
         
        objEnt.DESC_LOG = txtDescLog.Text

        If ddlTipoLog.SelectedValue > 0 Then
            objEnt.TIPO_LOG = ddlTipoLog.SelectedValue
        End If

        If ddlEtapaProc.SelectedValue > 0 Then
            objEnt.ETAPA = ddlEtapaProc.SelectedValue
        End If

        If ddlServicio.SelectedValue > 0 Then
            objEnt.SERVICIO = ddlServicio.SelectedValue
        End If

        If ddlFuenteError.SelectedValue > 0 Then
            objEnt.FUENTE_ERROR = ddlFuenteError.SelectedValue
        End If

        If txtFecDesde.Text.Trim.Length > 0 And txtFecHasta.Text.Trim.Length > 0 Then
            Dim dDesde As Date = New Date(txtFecDesde.Text.Substring(6, 4), txtFecDesde.Text.Substring(3, 2), txtFecDesde.Text.Substring(0, 2))
            Dim dHasta As Date = New Date(txtFecHasta.Text.Substring(6, 4), txtFecHasta.Text.Substring(3, 2), txtFecHasta.Text.Substring(0, 2))

            If dDesde > dHasta Then
                lblMensaje.Text = "La fecha HASTA debe ser Mayor o Igual a la fecha DESDE."
                lblMensaje.ForeColor = Drawing.Color.Red
                dgListaLog.DataSource = Nothing
                dgListaLog.DataBind()
                Return
            End If

        End If

        objEnt.FECHA_REG_INI = txtFecDesde.Text
        objEnt.FECHA_REG_FIN = txtFecHasta.Text

        objListEnt = objNeg.consultaLogProceso(objEnt, cantReg, CStr(Session("CadenaAleatoria")))
        Session("ListaLog") = objListEnt
        dgListaLog.DataSource = objListEnt
        dgListaLog.DataBind()

        lblMensaje.Text = "Cantidad de registros encontrados: " & cantReg

    End Sub

    Private Sub llenarComboParametroDeT(ByVal pCodParametro As Int32, ByVal pObjeto As DropDownList)
        Dim objNegParm As New clbcParametro
        Dim objListEnt As List(Of clbeParametroDet)
        Dim objEnt As New clbeParametro

        objEnt.COD_PARAMETRO = pCodParametro

        objListEnt = objNegParm.listaParametros(objEnt, CStr(Session("CadenaAleatoria")))

        pObjeto.DataSource = objListEnt
        pObjeto.DataValueField = "COD_PARAMETRO"
        pObjeto.DataTextField = "DES_PARAMETRO_DET"
        pObjeto.DataBind()
        pObjeto.Items.Insert(0, New ListItem(" -- Todos -- ", 0))
    End Sub

    Private Sub llenaComboServ()
        Dim objNegEnt As New clbcEntidad
        Dim objListEnt As List(Of clbeEntidad)

        objListEnt = objNegEnt.consultarServiciosActivos()

        ddlServicio.DataSource = objListEnt
        ddlServicio.DataValueField = "entidadID"
        ddlServicio.DataTextField = "descripcion"
        ddlServicio.DataBind()
        ddlServicio.Items.Insert(0, New ListItem(" -- Todos -- ", 0))

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        listarLogProceso()

        WebBase.SaveAudit("ConsultaLogErrores", "Consultar datos de LOG de errores") 'IDEA-141929 RU01
    End Sub

    Private Sub limpiar()
        lblMensaje.Text = ""
        lblMensaje.ForeColor = Drawing.Color.Navy
        txtCodProceso.Text = ""
        txtDescLog.Text = ""
        ddlTipoLog.SelectedValue = 0
        ddlEtapaProc.SelectedValue = 0
        ddlServicio.SelectedValue = 0
        ddlFuenteError.SelectedValue = 0
        txtFecDesde.Text = ""
        txtFecHasta.Text = ""
        dgListaLog.DataSource = Nothing
        dgListaLog.DataBind()
    End Sub

    Private Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        limpiar()
    End Sub

#Region "--- PAGINACION ---"
    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.ChangePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.SourceData(Me.dgListaLog, Session(ListaLog))

    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridErrores.InicializePager

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.Inicialize(Me.dgListaLog, Session(ListaLog))

    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgListaLog.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.PagerGridErrores.DescriptionPager(Me.dgListaLog, Session(ListaLog))

    End Sub
#End Region
End Class