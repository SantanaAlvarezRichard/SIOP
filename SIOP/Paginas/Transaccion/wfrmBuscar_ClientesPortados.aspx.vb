Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports Log4net

Public Class wfrmBuscar_ClientesPortados
    Inherits System.Web.UI.Page

    Private Ls_CLientesPort As List(Of clbeClientePortado) = Nothing
    Private objPortabilidad As clbcPortabilidad = Nothing
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmBuscar_ClientesPortados))
    Private CadReporte As StringBuilder = Nothing


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            ltrmensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
        Else
            If Not IsPostBack() Then

                CargarTipoDocumentos()
                lblTipoPort.Text = Request.QueryString("TipoPort")

            End If
        End If
     

    End Sub

    Protected Sub CargarTipoDocumentos()
        Dim strResponseCode As String = String.Empty
        Dim strResponseMsg As String = String.Empty
        log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio CargarTipoDocumentos()"))
        Dim strKeyParametro As String
        Try

            strKeyParametro = ConfigurationManager.AppSettings("valParametro_Porta")

            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio CargarTipoDocumentos() - strKeyParametro : " & strKeyParametro))

            Dim Ls_Parametros As New List(Of clbeParametroDet)

            objPortabilidad = New clbcPortabilidad()

            Ls_Parametros = objPortabilidad.GetParametros(strKeyParametro, strResponseCode, strResponseMsg)
            If Ls_Parametros.Count > 0 Then
                ddlTipoDocIden.DataSource = Ls_Parametros.Where(Function(x) x.COM_PARAMETRO_DET = "ID_GWP").ToList()
                ddlTipoDocIden.DataTextField = "DES_PARAMETRO_DET"
                ddlTipoDocIden.DataValueField = "VALOR"
                ddlTipoDocIden.DataBind()
            Else
                SIOP.Utils.mensaje(Me, "Ocurrio un error al Obtener los Datos")
                Return
            End If


        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("wfrmBuscar_ClientesPortados_btnBuscar_Click", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try
    End Sub


    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click

        log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnBuscar_Click() Buscar Cliente Portado - Usuario" & Session("LOGIN")))
        Dim strLinea, strTipoDoc, strNumDoc, strTipoPort As String
        Try
            strLinea = txtNroLinea.Text
            strTipoDoc = ddlTipoDocIden.SelectedValue
            strNumDoc = txtNroDocumento.Text

            If strLinea.Trim().Length + strNumDoc.Trim().Length = 0 Then
                SIOP.Utils.mensaje(Me, "Ingrese Linea o Número de Documento")
                Return
            End If

            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnBuscar_Click() Buscar Cliente Portado - strLinea : " & strLinea))
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnBuscar_Click() Buscar Cliente Portado - strTipoDoc :" & strTipoDoc))
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio btnBuscar_Click() Buscar Cliente Portado - strNumDoc :" & strNumDoc))

            CargarClientes(strLinea.Trim(), strTipoDoc, strNumDoc.Trim())

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("wfrmBuscar_ClientesPortados_btnBuscar_Click", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try
    End Sub
    Private Sub CargarClientes(ByVal strLinea As String, ByVal strTipoDoc As String, ByVal strNumDoc As String)
        Try
            Dim strMensaje As String = String.Empty
            Dim strResponseCode As String = String.Empty
            Dim strResponseMsg As String = String.Empty
            Dim strTipoPort As String = String.Empty
            
            Ls_CLientesPort = New List(Of clbeClientePortado)

            objPortabilidad = New clbcPortabilidad()

            strTipoPort = Request.QueryString("TipoPort")

            Ls_CLientesPort = objPortabilidad.GetDatosClientePortOut(strTipoDoc, strNumDoc, strLinea, strResponseCode, strResponseMsg)

            If (strTipoPort = "PortIN") Then

                Ls_CLientesPort = Ls_CLientesPort.Where(Function(x) x.TipoPort = "PORTIN").ToList

                ValidarEstadoLinea(Ls_CLientesPort)

            ElseIf (strTipoPort = "PortOUT") Then

                Ls_CLientesPort = Ls_CLientesPort.Where(Function(x) x.TipoPort = "PORTOUT").ToList

                ValidarEstadoLinea(Ls_CLientesPort)

                ObtenerDeudaOAC(Ls_CLientesPort)

            End If

            Session("_#wfrmClientesPortados") = Ls_CLientesPort

            If Not Ls_CLientesPort Is Nothing Then
                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio CargarClientes() wfrmBuscar_ClientesPortados - Ls_CLientesPort.Count" & Ls_CLientesPort.Count))
                CargarGrilla(strTipoPort)
            Else
                Throw New Exception("Error al Obtener los Datos")
            End If


        Catch Ex As Exception

            log.Error(SIOP.Utils.RetornarCadenaLog4Net("wfrmBuscar_ClientesPortados_CargarClientes", Ex.Message.ToString))
            SIOP.Utils.mensaje(Me, Ex.Message.ToString())

        End Try

    End Sub

    Private Sub ObtenerDeudaOAC(ByRef ListaRegistros As List(Of clbeClientePortado))

        objPortabilidad = New clbcPortabilidad()
        Dim ClienteOAC As New clbeClientePortado()

        Dim strResponseCode As String = String.Empty
        Dim strResponseMsg As String = String.Empty

        Try
            For Each item As clbeClientePortado In ListaRegistros.Where(Function(x) x.FlagEstadoError = "1").ToList()

                ClienteOAC = objPortabilidad.GetDeudaPortOut(item.NroLinea, "N", Convert.ToInt32(ConfigurationManager.AppSettings("gConstkeyPortOacMontoMinimo")), Convert.ToInt32(ConfigurationManager.AppSettings("gConstkeyPortOacAntiguedadDias")), strResponseCode, strResponseMsg)

                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ObtenerDeudaOAC() wfrmBuscar_ClientesPortados - strResponseCode :" & strResponseCode))
                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ObtenerDeudaOAC() wfrmBuscar_ClientesPortados - strResponseMsg :" & strResponseMsg))

                If (strResponseCode = "0") Then

                    item.Recibo = ClienteOAC.Recibo
                    item.Deuda = Convert.ToDecimal(ClienteOAC.Deuda).ToString("###0.00")
                    item.FlagDisputa = ClienteOAC.FlagDisputa
                    item.DeudaDisputa = Convert.ToDecimal(ClienteOAC.DeudaDisputa).ToString("###0.00")
                    item.FechaEmision = ClienteOAC.FechaEmision
                    item.FechaVcto = ClienteOAC.FechaVcto
                    item.FlagEstadoError = "1"

                Else
                    item.FlagEstadoError = "0"
                    item.DescEstadoError = "Cliente No Tiene Deuda"

                End If

            Next
        Catch ex As Exception

            log.Error(SIOP.Utils.RetornarCadenaLog4Net("wfrmBuscar_ClientesPortados_ObtenerDeudaOAC", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())

        End Try


    End Sub



    Private Sub ValidarEstadoLinea(ByRef ListaRegistros As List(Of clbeClientePortado))

        objPortabilidad = New clbcPortabilidad()
        Dim ClienteBSCS As New clbeClientePortado()

        Dim strResponseCode As String = String.Empty
        Dim strResponseMsg As String = String.Empty

        For Each item As clbeClientePortado In ListaRegistros
            Try

                ClienteBSCS = objPortabilidad.retrieveSubscriptions("51" + item.NroLinea, Session("LOGIN"), ConfigurationManager.AppSettings("User_bssAgreementManagement"), ConfigurationManager.AppSettings("Clave_bssAgreementManagement"), strResponseCode, strResponseMsg)

                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidarEstadoLinea() wfrmBuscar_ClientesPortados - strResponseCode :" & strResponseCode))
                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidarEstadoLinea() wfrmBuscar_ClientesPortados - strResponseMsg :" & strResponseMsg))

                If (strResponseCode = "0") Then

                    If (ClienteBSCS.Estado = "A") Then

                        item.FlagEstadoError = "1"
                        item.DescEstadoError = "ACTIVO"
                        item.FechaDesacLinea = ClienteBSCS.FechaDesacLinea
                        item.CustomerId = ClienteBSCS.CustomerId

                    Else
                        item.FlagEstadoError = "0"
                        item.DescEstadoError = "INACTIVO"

                    End If


                ElseIf (strResponseCode = "-99") Then
                    item.FlagEstadoError = "0"
                    item.DescEstadoError = "Error WS"
                Else
                    item.FlagEstadoError = "0"
                    item.DescEstadoError = strResponseMsg
                End If


            Catch ex As Exception
                item.FlagEstadoError = "0"
                item.DescEstadoError = ex.Message.ToString()
                log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ValidarEstadoLinea() wfrmBuscar_ClientesPortados - MsgError :" & ex.Message.ToString()))
            End Try
        Next

    End Sub

    Private Sub CargarGrilla(ByVal strTipoPort As String)

        Try
            Ls_CLientesPort = New List(Of clbeClientePortado)
            Ls_CLientesPort = Session("_#wfrmClientesPortados")


            If (strTipoPort = "PortIN") Then

                Me.dgClientesPort.Columns(3).Visible = False
                Me.dgClientesPort.Columns(5).Visible = False

            ElseIf (strTipoPort = "PortOUT") Then

            End If

            dgClientesPort.DataSource = Ls_CLientesPort
            dgClientesPort.DataBind()

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("wfrmBuscar_ClientesPortados_CargarGrilla", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try

    End Sub

    Protected Sub btnAceptar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAceptar.Click

        Try

            Dim Check As CheckBox
            Dim strTipoPort As String
            Dim Ls_CLientesSelec As New List(Of clbeClientePortado)
            Ls_CLientesPort = New List(Of clbeClientePortado)
            Ls_CLientesPort = Session("_#wfrmClientesPortados")
            strTipoPort = Request.QueryString("TipoPort")

            For Each Row As GridViewRow In Me.dgClientesPort.Rows
                Check = CType(Row.Cells(7).Controls(1), CheckBox)

                If (Check.Checked) Then
                    Ls_CLientesSelec.Add((Ls_CLientesPort.FirstOrDefault(Function(s) s.NroDocumentoIden = IIf(Row.Cells(2).Text = "&nbsp;", "", Row.Cells(2).Text) And s.NroLinea = IIf(Row.Cells(4).Text = "&nbsp;", "", Row.Cells(4).Text))))

                End If
            Next


            Session("_#wfrmClientesPortSel") = Ls_CLientesSelec

            ScriptManager.RegisterStartupScript(Me.upBuscarClientes, GetType(System.Web.UI.Page), "jsIndividual", "window.opener.f_CargarInforSelec(); window.close(); ", True)
  

        Catch ex As Exception
            log.Error(SIOP.Utils.RetornarCadenaLog4Net("wfrmBuscar_ClientesPortados_btnAceptar_Click", ex.Message.ToString))
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
        End Try
      

    End Sub

   

End Class