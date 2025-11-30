Imports System
Imports System.Web
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Common
Imports System.Text
Imports System.Configuration
Imports log4net

Public Class SIOP_BIP_ReglasFinanciamiento
    Inherits System.Web.UI.Page

    Private Shared ReadOnly objlog4net As ILog = LogManager.GetLogger(GetType(SIOP_BIP_ReglasFinanciamiento))

    Dim IntCodigo As Integer = 0
    Dim StrMensaje As String = ""
    Dim StrScript As String = ""

    Dim lObjConsulta As New clbcReglasFinanciamiento
    Dim lObjConsultaParam As New clbcParametro
    Dim lObjReglasFinanciamiento As New clbeReglasFinanciamiento

    Private StrCadParametros As String = String.Empty
    Private StrCadParametros_audt As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmBloqueoFinanciamiento))
    Private MsgScript As String = String.Empty

    Private Ls_ReglasFinanciamiento As List(Of clbeReglasFinanciamiento) = Nothing
    Private Ls_ParamFinanciamiento As List(Of clbeParamFinanciamiento) = Nothing

    Private Contador As Int32 = 0
    Dim opt As Integer = 0
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'dramirez, no borrar el response de abajo por alguna razon cuando se retira el diseño se ve afectado
        'cualquier queja comunicarse con percy moises chavez
        
        Response.Write("<script language='javascript'></script>")

        If (Session("codUsuario") Is Nothing) Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>")
            Response.End()

            Exit Sub
        Else

            opt = Convert.ToInt32(Request.QueryString("pnl"))
            Me.txtopt.Text = opt
            If opt > 0 Then
                Mostrar_Opcion(opt)
            End If
        End If

        If Session("codUsuario") = "" Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>")
            Response.End()
        Else
            opt = Convert.ToInt32(Request.QueryString("pnl"))
            Me.txtopt.text = opt
            If opt > 0 Then
                Mostrar_Opcion(opt)
            End If
        End If

        Dim StrReglasFinanciamientoId As String = ""
        Dim StrEstado As String = ""
        Dim IntEstado As Integer = 0
        Dim IntReglasFinanciamientoId As Integer = 0
        Dim strAccion As String = ""

        If Not Page.IsPostBack Then
            Me.txtBandera.Text = "0"
            Me.btnUpdate.Visible = True
            Me.lblRespuesta.Visible = False
        End If

        If Not Page.IsPostBack Then
            opt = Convert.ToInt32(Request.QueryString("pnl"))
            If opt = 1 Then
                hiFormulario.Value = 1 'Formulario de Reglas de Negocio
                Me.ConsultarReglasn("A")
            Else
                hiFormulario.Value = 2 'Formulario de Paràmetros de Financiamiento
                Me.ConsultarParametro("A")
            End If
        End If
        StrReglasFinanciamientoId = txtIdVer.Text
        StrEstado = txtEstado.Text


        Me.btnUpdate.Visible = True
        Me.btnGrabar.Visible = False
        Me.lblMensaje.Visible = False
        Me.txtIdVer.Text = Nothing
        objlog4net.Info("Exito: Visualizar detalle de ReglasFinanciamiento.")


        strAccion = hidAccion.Value
        Select Case strAccion
            Case "GUARDAR"
                Guardar()
            Case "ACTUALIZAR"
                Actualizar()
            Case "BUSCAR"
                Buscar()
            Case "CANCELAR"
                Cancelar()
            Case "EDITAR"
                Editar(2)
                'PROY-40018 
            Case "NUEVO"
                Nuevo()
        End Select
        Me.hidAccion.Value = ""
    End Sub
    Public Sub Mostrar_Opcion(ByVal opt As Byte)
        Select Case opt
            Case 2
                Me.pnlBoton.Visible = False
                Me.PnlListaParam.Visible = True
                Me.PnlBotonBajo.Visible = True
                Me.PnlParam.Visible = False
                Panel2.Visible = False
                Panel1.Visible = False
                ConsultarParametro("A")
            Case 1
                Me.pnlBoton.Visible = False
                Me.PnlListaParam.Visible = False
                Me.PnlParam.Visible = False
                Panel2.Visible = True
                Me.PnlBotonBajo.Visible = True
                Panel1.Visible = False
                ConsultarReglasn("A")
        End Select

    End Sub
    Public Sub Mostrar_Panel(ByVal txt As String)
        StrScript = "<script>"
        StrScript &= "document.getElementById('" + txt + "').style.display = 'block';"
        StrScript &= "</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "ClientScript", StrScript)

    End Sub
    Public Sub LlenarEstado()
        Me.ddlServicios.Items.Clear()
        Me.ddlServicios.Items.Add(New ListItem(ConfigurationManager.AppSettings("strActivo_BIP"), ConfigurationManager.AppSettings("intActivo_BIP")))
        Me.ddlServicios.Items.Add(New ListItem(ConfigurationManager.AppSettings("strInactivo_BIP"), ConfigurationManager.AppSettings("intInactivo_BIP")))
    End Sub
    Public Sub LlenarDatos()
        If (Me.txtIndicePagina.Text.Trim.Length = 0) Then
            Me.txtIndicePagina.Text = Convert.ToInt32(0).ToString
        End If
    End Sub
    Public Sub LlenarGrilla()
        If (Me.txtIndicePagina.Text.Equals("")) Then
            Me.txtIndicePagina.Text = "0"
        End If
    End Sub
    Private Sub LimpiarGridView()
        Me.lbl01.Visible = False
        Me.lbl04.Visible = False
        Me.lblTR.Visible = False
        Me.lblNR.Visible = False
        Me.gvReglasFinanciamiento.DataSource = Nothing
        Me.gvReglasFinanciamiento.DataBind()
    End Sub
    Private Sub Limpiar()
        Me.txtMonto_Min_Finan.Text = 0
        Me.txtMonto_Max_Finan.Text = 0 ''PROY-40018
        Me.ddlEstado_Fin.SelectedIndex = 0 ''PROY-40018
        Me.txtCosto_Finan.Text = 0
        Me.txtCuota_Min_Inicial.Text = 0
        Me.ddlMax_Cuotas.SelectedIndex = 0
        Me.ddlTipo_Cli.SelectedIndex = 0
        Me.ddlRegla.SelectedIndex = 0
        If Session("_$FlagModificacion") = Nothing Then
            Me.txtIdReglasFinanciamiento.Text = ""
        End If
        Me.txtProID.Text = ""
        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False

    End Sub
    Private Sub TraerDatos(ByVal numrow As Byte)
        ''PROY-40018 se modificaron el orden de las celdas donde se obtienen los datos debido a columnas nuevas agregadas
        Me.txtIdReglasFinanciamiento.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(0).Text()
        Me.ddlServicios.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(1).Text()
        Me.ddlEstado_Fin.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(2).Text() ''PROY-40018
        Me.txtMonto_Min_Finan.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(3).Text()
        Me.txtMonto_Max_Finan.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(4).Text() ''PROY-40018
        Me.txtCuota_Min_Inicial.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(5).Text()
        Me.ddlMax_Cuotas.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(6).Text()
        Me.ddlRegla.Text = Me.gvReglasFinanciamiento.Rows(numrow).Cells(7).Text()

        Dim estado As String
        estado = Me.gvReglasFinanciamiento.Rows(numrow).Cells(8).Text()
        If estado = "A" Then
            chkReglas.Checked = True
        Else
            chkReglas.Checked = False
        End If

        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False
    End Sub
    Private Sub TraerDatosParam(ByVal numrow As Byte)
        Me.txtidparamfinanciamiento.Text = Me.gvParamFinanciamiento.Rows(numrow).Cells(0).Text()
        Me.ddlPlazo_Pago.Text = Mid(Me.gvParamFinanciamiento.Rows(numrow).Cells(1).Text(), 7, 100)
        Me.txtCosto_Finan.Text = Me.gvParamFinanciamiento.Rows(numrow).Cells(2).Text()
        Dim estado As String
        estado = Me.gvParamFinanciamiento.Rows(numrow).Cells(3).Text
        If estado = "A" Then
            chkEstado.Checked = True
        Else
            chkEstado.Checked = False
        End If

        If txtidparamfinanciamiento.Text.Equals("103") Then
            lblTipoValor.Text = "Dias"
        Else
            If txtidparamfinanciamiento.Text.Equals("106") Or txtidparamfinanciamiento.Text.Equals("111") Then
                lblTipoValor.Text = "Soles"
            Else
                If txtidparamfinanciamiento.Text.Equals("112") Then
                    lblTipoValor.Text = "Horas"
                Else
                    lblTipoValor.Text = ""
                End If
            End If
        End If

    End Sub
    Protected Sub Buscar()
        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False
        txtIndicePagina.Text = "0"
        Me.txtBandera.Text = "1"
        LlenarGrilla()
    End Sub
    Private Sub gvReglasFinanciamiento_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvReglasFinanciamiento.PageIndexChanging
        gvReglasFinanciamiento.PageIndex = e.NewPageIndex
        gvReglasFinanciamiento.DataBind()
    End Sub
    Private Sub gvReglasFinanciamiento_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvReglasFinanciamiento.RowCommand
        If e.CommandName = "Editar" Then

            'Nos devuelve el indice de la fila en el que se dio click
            Dim indice As Integer = e.CommandArgument

            'Obtenemos la fila seleccionada pasandole como parametro el indice de la fila seleccionada
            Dim gridRow As GridViewRow = gvReglasFinanciamiento.Rows(indice) ' Asi otenemos la fila seleccionada

            TraerDatos(indice)

            Panel1.Visible = True
            Panel2.Visible = False
            pnlBoton.Visible = True
            PnlListaParam.Visible = False
            PnlBotonBajo.Visible = False
            PnlParam.Visible = False

            'Mostrar_Focus("ddlServicios")
            btnUpdate.Visible = False
            btnGrabar.Visible = True
            Session("_$FlagModificacion") = "3"
        End If

        If e.CommandName = "Delete" Then
            ''PROY-40018
            Dim StrIdProv As String = ""
            Dim IntIdProv As Integer = 0
            Me.lblRespuesta.Visible = False
            Try
                Dim webBase = New WebBase

                Dim numrow As Integer = e.CommandArgument
                Dim stDatos As String = Me.gvReglasFinanciamiento.Rows(numrow).Cells(0).Text
                StrIdProv = stDatos
                If Not StrIdProv.Equals("") Then
                    IntIdProv = Integer.Parse(StrIdProv)
                Else
                    IntIdProv = 0
                End If

                lObjConsulta.EliminarReglasFinanciamiento(IntIdProv, IntCodigo, StrMensaje)
                If IntCodigo = 0 Then
                    objlog4net.Info("Exito Eliminar ReglasFinanciamiento: " & StrMensaje & " |IDReglasFinanciamiento:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "EXITO AL ELIMINAR ReglasFinanciamiento: (IDReglasFinanciamiento:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR ReglasFinanciamiento: " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjExitoEliminar")
                Else
                    If IntCodigo = 1 Then
                        objlog4net.Error("Error Eliminar ReglasFinanciamiento: " & StrMensaje & " |IDIDRegla:" & IntIdProv & ".")
                        Try
                            webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR ReglasFinanciamiento: (IDIDRegla:" & IntIdProv & ")", "", "")
                        Catch ex As Exception
                            objlog4net.Error("Error Auditoria - ELIMINAR ReglasFinanciamiento: " & ex.ToString())
                        End Try
                        Me.lblMensaje.Visible = True
                        Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorProvEliminar")
                    Else
                        objlog4net.Error("Error Eliminar ReglasFinanciamiento: " & StrMensaje & " |IDReglasFinanciamiento:" & IntIdProv & ".")
                        Try
                            webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR IDReglasFinanciamiento: (IDReglasFinanciamiento:" & IntIdProv & ")", "", "")
                        Catch ex As Exception
                            objlog4net.Error("Error Auditoria - ELIMINAR IDRegla: " & ex.ToString())
                        End Try
                        Me.lblMensaje.Visible = True
                        Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
                    End If
                End If
            Catch ex As Exception
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
                StrMensaje = ex.Message.ToString
                objlog4net.Error("Error (Excepcion): " & StrMensaje)
            Finally


                    opt = Convert.ToInt32(Request.QueryString("pnl"))
                    If opt = 1 Then
                        ConsultarReglasn("A")
                    Else
                        ConsultarParametro("A")
                    End If


            End Try

        End If
    End Sub
    Protected Sub DeleteReg_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim linkDelete As ImageButton = CType(sender, ImageButton)
        Dim rowIndex As Integer = Int32.Parse(linkDelete.CommandArgument)
    End Sub
    Private Sub gvReglasFinanciamiento_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvReglasFinanciamiento.RowDataBound
        Dim gvr As GridViewRow = e.Row
        If (e.Row.RowType = DataControlRowType.DataRow) Then
            Dim imgbtnEliminar As ImageButton = CType(gvr.Cells(10).Controls.Item(0), System.Web.UI.WebControls.ImageButton)

            imgbtnEliminar.CommandArgument = gvr.RowIndex.ToString
            imgbtnEliminar.OnClientClick = "if (!confirm('Está seguro de eliminar la Regla de Financiamiento seleccionada?')) { return false; }"
        End If
    End Sub
    Private Sub gvReglasFinanciamiento_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvReglasFinanciamiento.RowEditing

        Dim StrIdProv As String = ""
        Dim IntIdProv As Integer = 0
        Me.lblRespuesta.Visible = False

        Try
            Dim webBase = New WebBase
            Dim numRow As Integer = Val(gvReglasFinanciamiento.SelectedRow)
            Dim stDatos As String = Me.gvReglasFinanciamiento.Rows(numRow).Cells(0).Text

            Dim stSERVICIOS As String = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text
            Dim stTIPO_CLI As String = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text
            Dim stMONTO_MIN_FINAN As Integer = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text
            Dim stMAX_CUOTAS As Integer = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text
            Dim stCUOTA_MIN_INICIAL As Integer = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text
            Dim stCOSTO_FINAN As Integer = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text
            Dim stREGLA As String = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text
            Dim stUSUARIO As String = Me.gvReglasFinanciamiento.Rows(numRow).Cells(1).Text

            StrIdProv = stDatos
            If Not StrIdProv.Equals("") Then
                IntIdProv = Integer.Parse(StrIdProv)
            Else
                IntIdProv = 0
            End If

            lObjConsulta.ActualizarReglasFinanciamiento(IntIdProv, stSERVICIOS, stTIPO_CLI, stMONTO_MIN_FINAN, stMAX_CUOTAS,
            stCUOTA_MIN_INICIAL, stCOSTO_FINAN, stREGLA, stUSUARIO, IntCodigo, StrMensaje)
            If IntCodigo = 0 Then
                objlog4net.Info("Exito Editar ReglasFinanciamiento: " & StrMensaje & " |IDReglasFinanciamiento:" & IntIdProv & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegEliminar", "EXITO AL EDITAR ReglasFinanciamiento: (IDReglasFinanciamiento:" & IntIdProv & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - EDITAR ReglasFinanciamiento: " & ex.ToString())
                End Try
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjExitoEditar")
            Else
                If IntCodigo = 1 Then
                    objlog4net.Error("Error Editar ReglasFinanciamiento: " & StrMensaje & " |IDIDRegla:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR ReglasFinanciamiento: (IDIDRegla:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR ReglasFinanciamiento: " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorProvEliminar")
                Else
                    objlog4net.Error("Error Eliminar ReglasFinanciamiento: " & StrMensaje & " |IDReglasFinanciamiento:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR IDReglasFinanciamiento: (IDReglasFinanciamiento:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR IDRegla: " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
                End If
            End If
        Catch ex As Exception
            Me.lblMensaje.Visible = True
            Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
            StrMensaje = ex.Message.ToString
            objlog4net.Error("Error (Excepcion): " & StrMensaje)
        Finally
            ConsultarReglasn("A")
        End Try
    End Sub
    Protected Sub Guardar()
        Dim modi As Integer

        If Session("_$FlagModificacion") <> Nothing Then '' And hddValidacion.Value <> -1 Then
            modi = 3
        End If

        Select Case modi ' hddValidacion.Value
            Case -1 'nada

            Case 0 'Grabar
                If hiFormulario.Value = 2 Then
                    'Si se actualiza informaciòn de Reglas de Parámetro
                    Grabar_ParametroFinanciamiento()
                    
                    ' Si es formulario para actualizar informaciòn de Reglas de Financiamiento
                    
                End If

            Case 3 'Actualizar
                If hiFormulario.Value = 2 Then
                    'Si se actualiza informaciòn de Reglas de Parámetro
                    Grabar_ParametroFinanciamiento()
                Else
                    Edita_ReglasFinanciamiento()
                End If

        End Select
    End Sub
    Private Sub Grabar_ParametroFinanciamiento()
        Dim clbeParametroFinanciamiento = New clbeParamFinanciamiento
        Dim clbcParametroFinanciamiento = New clbcParametro
        Dim StrCadParametros As String
        clbeParametroFinanciamiento.Val_parametro = txtCosto_Finan.Text
        clbeParametroFinanciamiento.Des_parametro = ddlPlazo_Pago.Text
        clbeParametroFinanciamiento.IdParamFinanciamiento = txtidparamfinanciamiento.Text
        If chkEstado.Checked Then
            clbeParametroFinanciamiento.Estado = "1"
        Else
            clbeParametroFinanciamiento.Estado = "0"
        End If
        clbeParametroFinanciamiento.UsuModificacion = Session("LOGIN")

        StrCadParametros = String.Concat("PARAMETRO_FINAN=", clbeParametroFinanciamiento.Des_parametro, _
                                         ",VALOR_PARAMETRO=", clbeParametroFinanciamiento.Val_parametro, _
                                         ",USUARIO_MODIFICACION=", clbeParametroFinanciamiento.UsuModificacion
                                         )
        clbeParametroFinanciamiento.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Graba Parametro Financiamiento", StrCadParametros)
        log.Info(clbeParametroFinanciamiento.cadenaLog4Net)

        Entidad.ParamFinanciamiento = clbcParametroFinanciamiento.actualizaParamFinanciamiento(clbeParametroFinanciamiento)

        Utils.WebRegistrarAuditoria("AuditFinanRegNuevo", String.Concat("Se actualizado parámetro Financiamiento : ", StrCadParametros_audt))

        MsgScript = "Se grabó correctamente el registro"

        Utils.mensaje(Me, MsgScript)

        ocultarpaneles(2, 1)
        Session("_$FlagModificacion") = Nothing
    End Sub
    Private Sub Edita_ReglasFinanciamiento()

        Dim clbeReglasFinanciamiento = New clbeReglasFinanciamiento
        Dim clbcReglasFinanciamiento = New clbcReglasFinanciamiento
        Dim clbeParamFinanciamiento = New clbeParamFinanciamiento
        Dim clbcParametro = New clbcParametro
        Dim StrCadParametros As String
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        clbeReglasFinanciamiento.IdReglasFinanciamiento = Val(Me.txtIdReglasFinanciamiento.Text)

        clbeReglasFinanciamiento.Servicios = Me.ddlServicios.SelectedValue
        clbeReglasFinanciamiento.Tipo_cli = Me.ddlTipo_Cli.SelectedValue
        clbeReglasFinanciamiento.Max_cuotas = Me.ddlMax_Cuotas.SelectedValue
        clbeReglasFinanciamiento.Cuota_min_inicial = Val(Me.txtCuota_Min_Inicial.Text)
        clbeReglasFinanciamiento.Monto_min_finan = Val(Me.txtMonto_Min_Finan.Text)
        clbeReglasFinanciamiento.Regla = Me.ddlRegla.SelectedValue
        clbeReglasFinanciamiento.Usuario = Session("LOGIN")
        ''PROY-40018 inicio
        clbeReglasFinanciamiento.Estado_servicios_deseado = Me.ddlEstado_Fin.SelectedValue
        clbeReglasFinanciamiento.Monto_max_finan = Val(Me.txtMonto_Max_Finan.Text)
        ''PROY-40018 fin
        If chkReglas.Checked Then
            clbeReglasFinanciamiento.Estado = "A"
        Else
            clbeReglasFinanciamiento.Estado = "I"
        End If


        ''PROY-40018 se agregaron 2 campos monto_max_finan
        StrCadParametros = String.Concat("IDREGLASFINANCIAMIENTO=", clbeReglasFinanciamiento.IdReglasFinanciamiento, _
                                    ",SERVICIOS=", clbeReglasFinanciamiento.Servicios, _
                                    ",TIPO_CLI=", clbeReglasFinanciamiento.Tipo_cli, _
                                    ",MONTO_MIN_FINAN=", clbeReglasFinanciamiento.Monto_min_finan, _
                                    ",MONTO_MAX_FINAN=", clbeReglasFinanciamiento.Monto_max_finan, _
                                    ",MAX_CUOTAS=", clbeReglasFinanciamiento.Max_cuotas, _
                                    ",CUOTA_MIN_INICIAL=", clbeReglasFinanciamiento.Cuota_min_inicial, _
                                    ",REGLA =", clbeReglasFinanciamiento.Regla, _
                                    ",ESTADO_FIN =", clbeReglasFinanciamiento.Estado_servicios_deseado, _
                                    ",USUARIO_MODI =", clbeReglasFinanciamiento.Usuario, _
                                    ",ESTADO =", clbeReglasFinanciamiento.Estado)

        clbeReglasFinanciamiento.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Edita Reglas Financiamiento", StrCadParametros)
        log.Info(clbeReglasFinanciamiento.cadenaLog4Net)

        Entidad.ReglasFinanciamiento = clbcReglasFinanciamiento.actualizaReglasFinanciamiento(clbeReglasFinanciamiento)
        ''''''''''''''''''guarda parametros plazo pago cuota inicial, finan general, finan roaming
        If opt = 2 Then
            clbeParamFinanciamiento.IdParamFinanciamiento = Me.txtidparamfinanciamiento.Text
            clbeParamFinanciamiento.Des_parametro = "OAC - " + Me.ddlPlazo_Pago.Text
            clbeParamFinanciamiento.Val_parametro = Me.txtCosto_Finan.Text
            clbeParamFinanciamiento.Estado = 1
            Entidad.ParamFinanciamiento = clbcParametro.actualizaParamFinanciamiento(clbeParamFinanciamiento)
        End If
        If Val(Me.txtIdReglasFinanciamiento.Text) = 0 Then
            MsgScript = "Se creó correctamente el registro"

        Else
            MsgScript = "Se actualizo correctamente el registro"

        End If
        Utils.WebRegistrarAuditoria("AuditFinanRegActualizar", String.Concat("Se actualizaron datos de la regla : ", StrCadParametros_audt))

        Utils.mensaje(Me, MsgScript)

        ocultarpaneles(opt, 1)
        Session("_$FlagModificacion") = Nothing


    End Sub
    Public Sub ocultarpaneles(ByVal opc1 As Byte, ByVal opc2 As Byte)
        Select Case opc1
            Case 1
                Me.Panel2.Visible = True
                Me.PnlBotonBajo.Visible = True
                Me.PnlListaParam.Visible = False
                Me.Panel1.Visible = False
                Me.PnlParam.Visible = False
                Me.pnlBoton.Visible = False
                If opc2 = 1 Then
                    ConsultarReglasn("A")
                End If
            Case 2
                Me.PnlListaParam.Visible = True
                Me.PnlBotonBajo.Visible = True
                Me.Panel2.Visible = False
                Me.Panel1.Visible = False
                Me.PnlParam.Visible = False
                Me.pnlBoton.Visible = False
                If opc2 = 1 Then
                    ConsultarParametro("A")
                End If
        End Select

    End Sub
    Protected Sub Actualizar()
        Dim IntIdReglasFinanciamiento As Integer = 0
        Dim webBase = New WebBase
        Dim StrServicios As String = ""
        Dim StrProID As String = ""
        Dim IntEstado As Integer = 0
        Dim StrUsuario As String = ""
        Dim StrTipo_Cli As String = ""
        Dim DouMonto_Min_Finan As Double = 0.0
        Dim IntMax_Cuotas As Integer = 0
        Dim IntCuota_Min_Inicial As Integer = 0
        Dim IntCosto_Finan As Integer = 0
        Dim StrRegla As String = ""

        StrServicios = Me.ddlServicios.SelectedValue.Trim
        StrProID = Me.txtProID.Text.Trim
        StrUsuario = Session("codUsuario")
        StrTipo_Cli = Me.ddlTipo_Cli.SelectedValue
        DouMonto_Min_Finan = Val(Me.txtMonto_Min_Finan.Text)
        IntMax_Cuotas = Me.ddlMax_Cuotas.SelectedValue
        IntCuota_Min_Inicial = Val(Me.txtCuota_Min_Inicial.Text)
        StrRegla = Me.ddlRegla.SelectedValue

        Try
            lObjConsulta.ActualizarReglasFinanciamiento(IntIdReglasFinanciamiento, StrServicios, StrTipo_Cli, DouMonto_Min_Finan, IntMax_Cuotas, IntCuota_Min_Inicial, IntCosto_Finan, StrRegla, StrUsuario, IntCodigo, StrMensaje)

            If IntCodigo = 0 Then
                objlog4net.Info("Exito Actualizar ReglasFinanciamiento: " & StrMensaje & " |" & "IDReglasFinanciamiento:" & IntIdReglasFinanciamiento & "|" & "NOMBRE:" & StrServicios _
                      & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegActualizar", "EXITO AL ACTUALIZAR ReglasFinanciamiento: (IDReglasFinanciamiento:" & IntIdReglasFinanciamiento _
                    & "|" & "NOMBRE:" & StrServicios & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - ACTUALIZAR ReglasFinanciamiento: " & ex.ToString())
                End Try
                Me.btnGrabar.Disabled = False
                Limpiar()
                Me.txtColumnaOrdenamiento.Text = ConfigurationManager.AppSettings("strOrdenamientoFecAct")
                Me.txtCriterioOrdenamiento.Text = ConstantesFS.CriterioOrdenamientoDESC
                Me.txtIndicePagina.Text = "0"
                LlenarGrilla()
                Me.txtColumnaOrdenamiento.Text = ""
                Me.txtCriterioOrdenamiento.Text = ""
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjExitoActualizar")
            Else
                objlog4net.Error("Error Actualizar ReglasFinanciamiento: " & StrMensaje & " |" & "IDReglasFinanciamiento:" & IntIdReglasFinanciamiento & "|" & "NOMBRE:" & StrServicios _
                      & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegActualizar", "ERROR AL ACTUALIZAR ReglasFinanciamiento: (IDReglasFinanciamiento:" & IntIdReglasFinanciamiento _
                    & "|" & "NOMBRE:" & StrServicios & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - ACTUALIZAR ReglasFinanciamiento: " & ex.ToString())
                End Try
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorActualizar")
            End If
        Catch ex As Exception
            Me.lblMensaje.Visible = True
            Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorActualizar")
            StrMensaje = ex.Message.ToString()
            objlog4net.Error("Error (Excepcion): " & StrMensaje)
        Finally
            Me.hidAccion.Value = ""
        End Try
    End Sub
    Sub Actualiza_ReglasFinanciamiento(ByRef EstadoEtapa As String, ByRef Etapa As String, Optional ByVal descripcion As String = "Se modifico financiamiento", Optional ByVal codtrans As String = "AuditFinanRegNuevo")
        Dim sTipoBloqueo As String = vbNull

        Dim clbeReglasFinanciamiento = New clbeReglasFinanciamiento
        Dim clbcFinanciamiento = New clbcFinanciamiento
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0
        Try
            ' Cargamos los datos del cliente que cambiaron       

            clbeReglasFinanciamiento.Servicios = Me.ddlServicios.SelectedValue
            clbeReglasFinanciamiento.Tipo_cli = Me.ddlTipo_Cli.SelectedValue
            clbeReglasFinanciamiento.Monto_min_finan = Convert.ToDecimal(Me.txtMonto_Min_Finan.Text)
            clbeReglasFinanciamiento.Max_cuotas = Me.ddlMax_Cuotas.SelectedValue
            clbeReglasFinanciamiento.Cuota_min_inicial = Format(Me.txtCuota_Min_Inicial.Text, "###.00")
            clbeReglasFinanciamiento.Costo_finan = Format(Me.txtCosto_Finan.Text, "###.00")
            clbeReglasFinanciamiento.Regla = Me.ddlRegla.SelectedValue
            clbeReglasFinanciamiento.Usuario = Session("LOGIN")

            StrCadParametros = String.Concat("SERVICIOS=", clbeReglasFinanciamiento.Servicios, _
                                                 ",TIPO_CLI=", clbeReglasFinanciamiento.Tipo_cli, _
                                                 ",MONTO_MIN_FINAN=", clbeReglasFinanciamiento.Monto_min_finan, _
                                                 ",MAX_CUOTAS=", clbeReglasFinanciamiento.Max_cuotas, _
                                                 ",CUOTA_MIN_INICIAL=", clbeReglasFinanciamiento.Cuota_min_inicial, _
                                                 ",COSTO_FINAN=", clbeReglasFinanciamiento.Costo_finan, _
                                                 ",REGLA =", clbeReglasFinanciamiento.Regla, _
                                                 ",USUARIO_MODI =", clbeReglasFinanciamiento.Usuario)

            Utils.WebRegistrarAuditoria(codtrans, String.Concat(descripcion & " : ", StrCadParametros_audt))

            MsgScript = Entidad.Clientes.msgError

            ScriptManager.RegisterStartupScript(Me, GetType(System.Web.UI.Page), "alerta", String.Format("alert('{0}');", MsgScript), True)

        Catch ex As Exception
            log.Error(Utils.RetornarCadenaLog4Net("ActualizaFinanciamiento", ex.Message.ToString))
            Utils.mensaje(Me, ex.Message.ToString)

        End Try

    End Sub
    Protected Sub Cancelar()
        Me.Limpiar()
        Me.txtIndicePagina.Text = "0"
        Me.txtBandera.Text = "0"
        Me.LlenarGrilla()
        ddlServicios.Enabled = False
        Select Case opt
            Case 1
                Me.Panel2.Visible = True
                Me.PnlBotonBajo.Visible = True
                Me.PnlListaParam.Visible = False
                Me.Panel1.Visible = False
                Me.PnlParam.Visible = False
                Me.pnlBoton.Visible = False
                ConsultarReglasn("A")
            Case 2
                Me.PnlListaParam.Visible = True
                Me.PnlBotonBajo.Visible = True
                Me.Panel2.Visible = False
                Me.Panel1.Visible = False
                Me.PnlParam.Visible = False
                Me.pnlBoton.Visible = False
                ConsultarParametro("A")
        End Select
        Session("_$FlagModificacion") = Nothing
    End Sub
    Protected Sub Salir()
        Me.Limpiar()
        Me.txtIndicePagina.Text = "0"
        Me.txtBandera.Text = "0"
        Me.LlenarGrilla()
        ConsultarReglasn("A")
        Dim sb As New System.Text.StringBuilder

        sb.Append("<script language=javascript>")
        sb.Append("var w = window.self;" + Chr(13))
        sb.Append("w.opener = window.self;" + Chr(13))
        sb.Append("w.close();" + Chr(13))
        sb.Append("</script>")

    End Sub
    Protected Sub Editar(ByVal numrow As Byte)
        Me.Limpiar()

        Select Case opt
            Case 1
                Me.Panel2.Visible = True
                Me.PnlBotonBajo.Visible = True
                Me.PnlListaParam.Visible = False
                Me.Panel1.Visible = False
                Me.PnlParam.Visible = False
                Me.pnlBoton.Visible = False
                'Mostrar_Focus("ddlServicios")
            Case 2
                Me.PnlListaParam.Visible = True
                Me.PnlBotonBajo.Visible = True
                Me.Panel2.Visible = False
                Me.Panel1.Visible = False
                Me.PnlParam.Visible = False
                Me.pnlBoton.Visible = False
                ConsultarParametro("A")
        End Select

        btnGrabar.Visible = True
        btnUpdate.Visible = False
    End Sub
	'PROY-40018
    Protected Sub Nuevo()
        Me.Limpiar()

        Panel1.Visible = True
        Panel2.Visible = False
        pnlBoton.Visible = True
        PnlListaParam.Visible = False
        PnlBotonBajo.Visible = False
        PnlParam.Visible = False
        ddlServicios.Enabled = True

        btnUpdate.Visible = False
        btnGrabar.Visible = True
        Session("_$FlagModificacion") = "3"
    End Sub
    Private Sub Mostrar_Focus(ByVal txt As String)
        StrScript = "<script>"
        StrScript &= "document.getElementById('MainContent_" + txt + "').focus();"
        StrScript &= "</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "ClientScript", StrScript)
    End Sub
    Private Property p_LdiReglasFinanciamiento() As Object
        Get
            Return Session("_$LdiFactura")
        End Get
        Set(ByVal value As Object)
            Session("_$LdiFactura") = value
        End Set
    End Property
    Private Sub ListarReglas()
        Entidad.ReglasFinanciamiento = New clbeReglasFinanciamiento
        Negocio.ReglasFinanciamiento = New clbcReglasFinanciamiento

        Me.Ls_ReglasFinanciamiento = New List(Of clbeReglasFinanciamiento)
        '31/01
        Me.Ls_ReglasFinanciamiento = Nothing
        '31/01

        If Ls_ReglasFinanciamiento Is Nothing OrElse Ls_ReglasFinanciamiento.Count = 0 Then
            '30/01 Me.lblMsgErrorPago.Visible = Boolean.TrueString
        Else
            '30/01 Contador = 0
            '30/01 Call OrdenarPrevio("P", Ls_ReglasFinanciamiento)
            Ls_ReglasFinanciamiento.ForEach(AddressOf ForEach)
            'TotalPagos = Ls_Pago.Sum(Function(rpt As clbeCuentaCorriente) rpt.importePendiente)
            ' Me.lblTotalPago.Text = String.Format("{0:0.00}", TotalPagos)
            ' Me.pnlPago.Visible = Boolean.TrueString
        End If

        p_LdiPago = Ls_ReglasFinanciamiento

        Call Me.CargarConsultaLdiP()

    End Sub
    Private Function ConsultarParametro(ByVal sCodigoCliente As String) As Boolean
        Dim lResult As Boolean = False
        Entidad.ParamFinanciamiento = New clbeParamFinanciamiento

        Dim clbeParamFinanciamiento As New clbeParamFinanciamiento
        Negocio.Parametro = New clbcParametro

        Me.Ls_ParamFinanciamiento = New List(Of clbeParamFinanciamiento)
        clbeParamFinanciamiento.Estado = sCodigoCliente
        Dim II As String = "I"

        StrCadParametros = String.Concat("Estado=", sCodigoCliente)
        clbeParamFinanciamiento.cadenaLog4Net = Utils.RetornarCadenaLog4Net("ConsultaDatosParamFinanciamiento", StrCadParametros)
        log.Info(clbeParamFinanciamiento.cadenaLog4Net)

        Me.Ls_ParamFinanciamiento = Negocio.Parametro.consultarParam(clbeParamFinanciamiento)
        gvParamFinanciamiento.DataSource = Ls_ParamFinanciamiento
        gvParamFinanciamiento.DataBind()

        PropListaParamFinanciamiento = Ls_ParamFinanciamiento

        If Entidad.ParamFinanciamiento.respuesta <> 0 Then
            Utils.mensaje(Me, Entidad.ParamFinanciamiento.msgError)
        ElseIf Ls_ParamFinanciamiento.Count = 0 Then

        Else
            lResult = True
        End If

        Return lResult

    End Function
    Private Function ConsultarReglasn(ByVal sCodigoCliente As String) As Boolean
        Dim lResult As Boolean = False
        Entidad.ReglasFinanciamiento = New clbeReglasFinanciamiento
        Dim clbeReglasFinanciamiento As New clbeReglasFinanciamiento
        Negocio.ReglasFinanciamiento = New clbcReglasFinanciamiento

        Me.Ls_ReglasFinanciamiento = New List(Of clbeReglasFinanciamiento)

        clbeReglasFinanciamiento.Estado = sCodigoCliente
        Dim II As String = "I"

        StrCadParametros = String.Concat("Estado=", sCodigoCliente)
        clbeReglasFinanciamiento.cadenaLog4Net = Utils.RetornarCadenaLog4Net("ConsultaDatosReglasFinanciamiento", StrCadParametros)
        log.Info(clbeReglasFinanciamiento.cadenaLog4Net)

        Me.Ls_ReglasFinanciamiento = Negocio.ReglasFinanciamiento.consultarReglas(clbeReglasFinanciamiento)
        gvReglasFinanciamiento.DataSource = Ls_ReglasFinanciamiento
        gvReglasFinanciamiento.DataBind()

        If Entidad.ReglasFinanciamiento.respuesta <> 0 Then
            Utils.mensaje(Me, Entidad.ReglasFinanciamiento.msgError)
        ElseIf Ls_ReglasFinanciamiento.Count = 0 Then

        Else
            lResult = True
        End If

        Return lResult

    End Function
    Private Property PropListaReglasFinanciamiento() As Object
        Get
            Return Session("_$wListaFinanciamiento")
        End Get
        Set(ByVal value As Object)
            Session("_$wListaFinanciamiento") = value
        End Set
    End Property
    Private Property PropListaParamFinanciamiento() As Object
        Get
            Return Session("_$wListaFinanciamiento")
        End Get
        Set(ByVal value As Object)
            Session("_$wListaFinanciamiento") = value
        End Set
    End Property
    Private Sub CargarConsultaLdiP()

        Me.Ls_ReglasFinanciamiento = New List(Of clbeReglasFinanciamiento)
        Ls_ReglasFinanciamiento = p_LdiPago

        Me.gvReglasFinanciamiento.DataSource = Ls_ReglasFinanciamiento
        Me.gvReglasFinanciamiento.DataBind()

    End Sub
    Private Sub ForEach(ByVal Rpt As clbeReglasFinanciamiento)

        If Rpt Is Nothing Then
            Return
        End If

        If Rpt.importePendiente < 0 Then
            Rpt.importePendiente *= -1
        End If

        Contador += 1
        Rpt.item = Contador

    End Sub
    Private Property p_LdiPago() As Object
        Get
            Return Session("_$LdiPago")
        End Get
        Set(ByVal value As Object)
            Session("_$LdiPago") = value
        End Set
    End Property
    Private Sub btnSalir_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalir.ServerClick
        Response.Redirect("~/redirect.aspx?action=I")

    End Sub
    Private Sub gvParamFinanciamiento_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvParamFinanciamiento.PageIndexChanging
        gvParamFinanciamiento.PageIndex = e.NewPageIndex
        gvParamFinanciamiento.DataBind()
    End Sub
    Private Sub gvParamFinanciamiento_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvParamFinanciamiento.RowCommand
        If e.CommandName = "Editar" Then
            'Nos devuelve el indice de la fila en el que se dio click
            Dim indice As Integer = e.CommandArgument
            'Obtenemos la fila seleccionada pasandole como parametro el indice de la fila seleccionada
            Dim gridRow As GridViewRow = gvParamFinanciamiento.Rows(indice) ' Asi otenemos la fila seleccionada
            TraerDatosParam(indice)
            PnlParam.Visible = True
            pnlBoton.Visible = True
            PnlBotonBajo.Visible = False
            PnlListaParam.Visible = False
            Panel1.Visible = False
            Panel2.Visible = False

            btnUpdate.Visible = False
            btnGrabar.Visible = True
            Session("_$FlagModificacion") = "3"
        End If
        If e.CommandName = "Delete" Then
            Dim webBase = New WebBase
            Dim StrIdProv As String = ""
            Dim IntIdProv As Integer = 0
            Me.lblRespuesta.Visible = False

            Try
                Dim numRow As Integer = e.CommandArgument
                Dim stDatos As String = Me.gvParamFinanciamiento.Rows(numRow).Cells(0).Text
                StrIdProv = stDatos
                If Not StrIdProv.Equals("") Then
                    IntIdProv = Integer.Parse(StrIdProv)
                Else
                    IntIdProv = 0
                End If

                lObjConsultaParam.EliminarParametro(IntIdProv, IntCodigo, StrMensaje)
                If IntCodigo = 0 Then
                    objlog4net.Info("Exito Eliminar Parametro: " & StrMensaje & " |IDParametro:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "EXITO AL ELIMINAR Parametro: (IDParametro:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR Parametro: " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjExitoEliminar")
                Else
                    If IntCodigo = 1 Then
                        objlog4net.Error("Error Eliminar Parametro: " & StrMensaje & " |IDIDRegla:" & IntIdProv & ".")
                        Try
                            webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR Parametro: (IDIDRegla:" & IntIdProv & ")", "", "")
                        Catch ex As Exception
                            objlog4net.Error("Error Auditoria - ELIMINAR Parametro: " & ex.ToString())
                        End Try
                        Me.lblMensaje.Visible = True
                        Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorProvEliminar")
                    Else
                        objlog4net.Error("Error Eliminar Parametro: " & StrMensaje & " |IDParametro:" & IntIdProv & ".")
                        Try
                            webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR IDParametro: (IDParametro:" & IntIdProv & ")", "", "")
                        Catch ex As Exception
                            objlog4net.Error("Error Auditoria - ELIMINAR IDRegla: " & ex.ToString())
                        End Try
                        Me.lblMensaje.Visible = True
                        Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
                    End If
                End If
            Catch ex As Exception
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
                StrMensaje = ex.Message.ToString
                objlog4net.Error("Error (Excepcion): " & StrMensaje)
            Finally
                ConsultarParametro("A")
            End Try
        End If
    End Sub
    Private Sub gvParamFinanciamiento_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvParamFinanciamiento.RowDeleting
        Dim StrIdProv As String = ""
        Dim IntIdProv As Integer = 0
        Me.lblRespuesta.Visible = False

        Try
            Dim webBase = New WebBase
            Dim numRow As Integer = e.RowIndex
            Dim stDatos As String = Me.gvParamFinanciamiento.Rows(numRow).Cells(0).Text
            StrIdProv = stDatos
            If Not StrIdProv.Equals("") Then
                IntIdProv = Integer.Parse(StrIdProv)
            Else
                IntIdProv = 0
            End If

            lObjConsultaParam.EliminarParametro(IntIdProv, IntCodigo, StrMensaje)
            If IntCodigo = 0 Then
                objlog4net.Info("Exito Eliminar Parametro: " & StrMensaje & " |IDParametro:" & IntIdProv & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegEliminar", "EXITO AL ELIMINAR Parametro: (IDParametro:" & IntIdProv & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - ELIMINAR Parametro: " & ex.ToString())
                End Try
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjExitoEliminar")
            Else
                If IntCodigo = 1 Then
                    objlog4net.Error("Error Eliminar Parametro: " & StrMensaje & " |IDIDRegla:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR Parametro: (IDIDRegla:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR Parametro: " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorProvEliminar")
                Else
                    objlog4net.Error("Error Eliminar Parametro: " & StrMensaje & " |IDParametro:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR IDParametro: (IDParametro:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR IDRegla: " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
                End If
            End If
        Catch ex As Exception
            Me.lblMensaje.Visible = True
            Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorEliminar")
            StrMensaje = ex.Message.ToString
            objlog4net.Error("Error (Excepcion): " & StrMensaje)
        Finally
            ConsultarParametro("A")
        End Try
    End Sub

End Class
