Imports System
Imports System.Web

Imports Claro.SIOP.Negocios
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Common
Imports System.Text
Imports System.Configuration
Imports log4net

Public Class wfrmMant_Alt_Solucion
    Inherits System.Web.UI.Page

    Private Shared ReadOnly objlog4net As ILog = LogManager.GetLogger(GetType(wfrmMant_Alt_Solucion))

    Dim IntCodigo As Integer = 0
    Dim StrMensaje As String = ""
    Dim IntRef As Integer = 0
    Dim StrScript As String = ""

    Dim lObjConsulta As New clbcReglasFin_Roaming
    Dim lObjReglasFin_Roaming As New clbeReglasFin_Roaming

    Dim lObjConsReglasFin_RoamingDet As New clbcReglasFin_RoamingDet
    Dim lObjConsReglasFin_DecisionDet As New clbcReglasFin_DecisionDet
    Private StrCadParametros As String = String.Empty
    Private StrCadParametros_audt As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmBloqueoFinanciamiento))
    Private MsgScript As String = String.Empty

    Private Ls_ReglasFin_Roaming As List(Of clbeReglasFin_Roaming) = Nothing
    Private Ls_ReglasFin_RoamingDet As List(Of clbeReglasFin_RoamingDet) = Nothing
    Private Ls_ReglasFin_DecisionDet As List(Of clbeReglasFin_DecisionDet) = Nothing

    Private Contador As Int32 = 0
    Dim modi As Integer
    Dim opt As Integer = 0
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'dramirez, no borrar el response de abajo por alguna razon cuando se retira el diseño se ve afectado
        'cualquier queja comunicarse con percy moises chavez
        Response.Write("<script></script>")
        'revisar 23/1/2013
        ' Response.Write("<script language='javascript'>validarUrl('" & ConfigurationManager.AppSettings("RutaSite") & "');</script>")

        If (Session("codUsuario") Is Nothing) Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>")
            Response.End()
            Exit Sub
        Else
            opt = Convert.ToInt32(Request.QueryString("pnl"))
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
            If opt > 0 Then
                Mostrar_Opcion(opt)
            End If
        End If

        Dim StrReglasFin_RoamingId As String = ""
        Dim StrEstado As String = ""
        Dim IntEstado As Integer = 0
        Dim IntReglasFin_RoamingId As Integer = 0
        Dim strAccion As String = ""

        If Not Page.IsPostBack Then
            Me.txtBandera.Text = "0"
            Me.LlenarDatos()
            Me.LlenarGrilla()
            Me.btnUpdate.Visible = True
            Me.lblRespuesta.Visible = False
        End If

        StrReglasFin_RoamingId = txtIdVer.Text
        StrEstado = txtEstado.Text

        'revisar 23/01/2013
        'Me.btnUpdate.Disabled = False

        Me.btnUpdate.Visible = True
        Me.btnGrabar.Visible = False
        Me.lblMensaje.Visible = False
        Me.txtIdVer.Text = Nothing
        objlog4net.Info("Exito: Visualizar detalle de ReglasFin_Roaming .")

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
            Case "ANADIR"
                Anadir()
            Case "ANADIRDEC"
                AnadirDec()
        End Select
        Me.hidAccion.Value = ""

        If opt = 2 Then
            Me.btnUpdate.Visible = False
            Me.btnGrabar.Visible = False
        End If

    End Sub
    Public Sub Mostrar_Opcion(ByVal opt As Byte)
        Select Case opt
            Case 1
                PnlBoton.Visible = False
                Panel2.Visible = True
                PnlSol.Visible = False
                ConsultarReglasn("A")

            Case 2

                ConsultarReglas_Roaming_Decn()
                PnlSol.Visible = True
                PnlBoton.Visible = True
                PnlRoaDet.Visible = False
                Panel1.Visible = False
                Panel2.Visible = False
        End Select

    End Sub
    Public Sub Mostrar_Panel(ByVal txt As String)
        StrScript = "<script>"
        StrScript &= "document.getElementById('MainContent_" + txt + "').style.display = 'block';"
        StrScript &= "</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "ClientScript", StrScript)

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
        Me.gvReglasFin_RoamingR.DataSource = Nothing
        Me.gvReglasFin_RoamingR.DataBind()
    End Sub

    Private Sub Limpiar()

        Me.txtMonto_Min_Finan.Text = 0
        Me.txtMes_Ini.Text = 0
        Me.txtMes_Fin.Text = 0
        Me.txtPeso.Text = 0

        Me.txtPos_Fin.Text = ""
        Me.txtPos_Ini.Text = ""
        Me.txtDescuento.Text = ""
        Me.txtMax_CuotasDec.Text = ""
        Me.txtMonto_Min_FinanDec.Text = ""

        If Session("_$FlagModificacion") = Nothing Then
            Me.txtIdReglasFin_Roaming.Text = ""
        End If

        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False
    End Sub
    Private Sub TraerDatos(ByVal numrow As Byte)
        Me.txtIdReglasFin_Roaming.Text = Me.gvReglasFin_RoamingR.Rows(numrow).Cells(0).Text()
        Me.txtServicios.Text = Me.gvReglasFin_RoamingR.Rows(numrow).Cells(1).Text()
        Me.txtMonto_Min_Finan.Text = Me.gvReglasFin_RoamingR.Rows(numrow).Cells(2).Text()
        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False
    End Sub
    Private Sub TraerDatosDet(ByVal numrow As Byte)
        Me.txtIdReglasFin_RoamingDet.Text = Me.gvReglasFin_RoamingDetR.Rows(numrow).Cells(0).Text()
        Me.txtMes_Ini.Text = Me.gvReglasFin_RoamingDetR.Rows(numrow).Cells(1).Text()
        Me.txtMes_Fin.Text = Me.gvReglasFin_RoamingDetR.Rows(numrow).Cells(2).Text()
        Me.txtPeso.Text = Me.gvReglasFin_RoamingDetR.Rows(numrow).Cells(3).Text()
        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False

    End Sub
    Private Sub TraerDatosDec(ByVal numrow As Byte)
        Me.txtIdReglasFin_DecisionDet.Text = Me.gvReglasFin_RoamingDecR.Rows(numrow).Cells(0).Text()
        Me.txtPos_Ini.Text = Me.gvReglasFin_RoamingDecR.Rows(numrow).Cells(1).Text()
        Me.txtPos_Fin.Text = Me.gvReglasFin_RoamingDecR.Rows(numrow).Cells(2).Text()
        Me.txtDescuento.Text = Me.gvReglasFin_RoamingDecR.Rows(numrow).Cells(3).Text()
        Me.txtMax_CuotasDec.Text = Me.gvReglasFin_RoamingDecR.Rows(numrow).Cells(4).Text()
        Me.txtMonto_Min_FinanDec.Text = Me.gvReglasFin_RoamingDecR.Rows(numrow).Cells(5).Text()
        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False

    End Sub
    Protected Sub Buscar()
        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False
        txtIndicePagina.Text = "0"
        Me.txtBandera.Text = "1"
        LlenarGrilla()
    End Sub
    Private Sub gvReglasFin_RoamingR_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvReglasFin_RoamingR.PageIndexChanging
        Me.lblRespuesta.Visible = False
        Me.lblMensaje.Visible = False
        Me.txtIndicePagina.Text = e.NewPageIndex.ToString
        Try
            Me.LlenarGrilla()

            gvReglasFin_RoamingR.PageIndex = e.NewPageIndex
            gvReglasFin_RoamingR.DataBind()

        Catch ex As Exception
            objlog4net.Error("Error (Excepcion): " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub gvReglasFin_RoamingR_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvReglasFin_RoamingR.RowCommand
        If e.CommandName = "Editar" Then

            'Nos devuelve el indice de la fila en el que se dio click
            Dim indice As Integer = e.CommandArgument

            'Obtenemos la fila seleccionada pasandole como parametro el indice de la fila seleccionada
            Dim gridRow As GridViewRow = gvReglasFin_RoamingR.Rows(indice) ' Asi otenemos la fila seleccionada


            'Obtenemos el nombre del cliente mediente el gridRow y reemplazamos la cadena &nbsp por si   'estuviera vacia
            'Dim cliente As String = gvReglasFin_RoamingR.ce.Cells(3).Text.Replace("&nbsp;", "")

            TraerDatos(indice)

            PnlSol.Visible = False
            Panel1.Visible = True
            PnlBoton.Visible = True
            PnlRoaDet.Visible = True
            Panel2.Visible = False


            'Mostrar_Focus("ddlServicios")
            btnUpdate.Visible = False
            btnGrabar.Visible = True
            Session("_$FlagModificacion") = "3"
            ConsultarReglas_Roaming_Detn(IIf(Trim(Me.txtIdReglasFin_Roaming.Text) = "", 0, Me.txtIdReglasFin_Roaming.Text))
            'ConsultarReglas_Roaming_Decn(IIf(Trim(Me.txtIdReglasFin_Roaming.Text) = "", 0, Me.txtIdReglasFin_Roaming.Text))
        End If

    End Sub

    Private Sub gvReglasFin_RoamingR_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvReglasFin_RoamingR.RowDeleting
        Dim StrIdProv As String = ""
        Dim IntIdProv As Integer = 0
        Me.lblRespuesta.Visible = False

        Try
            Dim webBase = New WebBase
            Dim numRow As Integer = e.RowIndex
            Dim stDatos As String = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(0).Text
            StrIdProv = stDatos
            If Not StrIdProv.Equals("") Then
                IntIdProv = Integer.Parse(StrIdProv)
            Else
                IntIdProv = 0
            End If

            lObjConsulta.EliminarReglasFin_Roaming(IntIdProv, IntCodigo, StrMensaje)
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
            ConsultarReglasn("A")
        End Try
    End Sub

    Private Sub gvReglasFin_RoamingR_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvReglasFin_RoamingR.RowEditing

        Dim StrIdProv As String = ""
        Dim IntIdProv As Integer = 0
        Me.lblRespuesta.Visible = False

        Try
            Dim webBase = New WebBase
            Dim numRow As Integer = Val(gvReglasFin_RoamingR.SelectedRow)
            Dim stDatos As String = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(0).Text

            Dim stSERVICIOS As String = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text
            Dim stTIPO_CLI As String = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text
            Dim stMONTO_MIN_FINAN As Integer = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text
            Dim stMAX_CUOTAS As Integer = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text
            Dim stCUOTA_MIN_INICIAL As Integer = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text
            Dim stCOSTO_FINAN As Integer = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text
            Dim stREGLA As String = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text
            Dim stUSUARIO As String = Me.gvReglasFin_RoamingR.Rows(numRow).Cells(1).Text

            StrIdProv = stDatos
            If Not StrIdProv.Equals("") Then
                IntIdProv = Integer.Parse(StrIdProv)
            Else
                IntIdProv = 0
            End If


            lObjConsulta.ActualizarReglasFin_Roaming(IntIdProv, stSERVICIOS, stTIPO_CLI, stMONTO_MIN_FINAN, stMAX_CUOTAS,
            stCUOTA_MIN_INICIAL, stCOSTO_FINAN, stREGLA, stUSUARIO, IntCodigo, StrMensaje)
            If IntCodigo = 0 Then
                objlog4net.Info("Exito Editar ReglasFin_Roaming : " & StrMensaje & " |IDReglasFin_Roaming :" & IntIdProv & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegEliminar", "EXITO AL EDITAR ReglasFin_Roaming : (IDReglasFin_Roaming :" & IntIdProv & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - EDITAR ReglasFin_Roaming : " & ex.ToString())
                End Try
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjExitoEditar")
            Else
                If IntCodigo = 1 Then
                    objlog4net.Error("Error Editar ReglasFin_Roaming : " & StrMensaje & " |IDIDRegla:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR ReglasFin_Roaming : (IDIDRegla:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR ReglasFin_Roaming : " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorProvEliminar")
                Else
                    objlog4net.Error("Error Eliminar ReglasFin_Roaming : " & StrMensaje & " |IDReglasFin_Roaming :" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR IDReglasFin_Roaming : (IDReglasFinanciamiento:" & IntIdProv & ")", "", "")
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
    Private Sub gvReglasFin_RoamingR_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvReglasFin_RoamingR.SelectedIndexChanged
        Me.Label1.Text = gvReglasFin_RoamingR.SelectedRow.RowIndex.ToString
    End Sub

    Private Sub gvReglasFin_RoamingR_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvReglasFin_RoamingR.SelectedIndexChanging

    End Sub

    Protected Sub Anadir()
        If Val(txtMes_Fin.Text) < Val(txtMes_Ini.Text) Then
            MsgBox("Valor de Rango no puede ser menor a valor inicial")
            Mostrar_Focus("txtMes_Ini")
        Else
            If Val(Me.txtIdReglasFin_RoamingDet.Text) = 0 Then

                Grabar_ReglasFin_Roaming_Det(1)

            Else
                Actualizar_ReglasFin_Roaming_Det()
            End If

        End If
    End Sub
    Protected Sub AnadirDec()
        If Val(txtPos_Fin.Text) < Val(txtPos_Ini.Text) Then
            MsgBox("Valor de Rango no puede ser menor a valor inicial")
            Mostrar_Focus("txtPos_Ini")
        Else
            If Val(Me.txtIdReglasFin_DecisionDet.Text) = 0 Then
                Grabar_ReglasFin_Decision_Det(1)
            Else
                Actualizar_ReglasFin_Decision_Det()
            End If
            'End If

        End If
    End Sub
    Protected Sub Guardar()
        'ByVal sender As Object, ByVal e As EventArgs) Handles btnGrabar.Click

        If Session("_$FlagModificacion") <> Nothing Then '' And hddValidacion.Value <> -1 Then
            '  hddValidacion.Value = 3
            modi = 3
        End If
        Select Case modi ' hddValidacion.Value
            Case -1 'nada

            Case 0 'Grabar
                Grabar_ReglasFin_Roaming()
            Case 3 'Actualizar
                Edita_ReglasFin_Roaming()
                'Grabar_ReglasFin_Roaming()
        End Select
    End Sub

    Private Sub Grabar_ReglasFin_Roaming()

        Dim clbeReglasFin_Roaming = New clbeReglasFin_Roaming
        Dim clbcReglasFin_Roaming = New clbcReglasFin_Roaming
        Dim StrCadParametros As String

        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0


        ' Cargamos los financimiento del cliente en la clase financiamiento
        clbeReglasFin_Roaming.Alternativa = Me.txtServicios.Text
        clbeReglasFin_Roaming.Prioridad = Me.txtMonto_Min_Finan.Text
        clbeReglasFin_Roaming.Estado = "A"
        clbeReglasFin_Roaming.Usuario = Session("LOGIN")
        StrCadParametros = String.Concat("ALTERNATIVA=", clbeReglasFin_Roaming.Alternativa, _
                                         ",PRIORIDAD=", clbeReglasFin_Roaming.Prioridad, _
                                         ",ESTADO=", clbeReglasFin_Roaming.Estado, _
                                         ",USUARIO_INGRESO =", clbeReglasFin_Roaming.Usuario)

        clbeReglasFin_Roaming.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Graba Financiamiento", StrCadParametros)
        log.Info(clbeReglasFin_Roaming.cadenaLog4Net)

        Entidad.ReglasFin_Roaming = clbcReglasFin_Roaming.registrarReglasFin_Roaming(clbeReglasFin_Roaming)
        Utils.WebRegistrarAuditoria("AuditFinanRegNuevo", String.Concat("Se genero nuevo financiamiento : ", StrCadParametros_audt))

        MsgScript = "Se grabó correctamente el registro"
        Utils.mensaje(Me, MsgScript)
        ConsultarReglasn("A")
        Me.Panel2.Visible = True
        Me.Panel1.Visible = False
        Mostrar_Opcion(1)

        Session("_$FlagModificacion") = Nothing
    End Sub

    Private Sub Grabar_ReglasFin_Roaming_Det(ByVal opt As Int32)
        Dim clbeReglasFin_RoamingDet = New clbeReglasFin_RoamingDet
        Dim clbcReglasFin_RoamingDet = New clbcReglasFin_RoamingDet
        Dim StrCadParametros As String
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0
        ' Cargamos los financimiento del cliente en la clase financiamiento
        clbeReglasFin_RoamingDet.Mes_ini = Me.txtMes_Ini.Text
        clbeReglasFin_RoamingDet.Mes_fin = Me.txtMes_Fin.Text
        clbeReglasFin_RoamingDet.Peso = Me.txtPeso.Text
        clbeReglasFin_RoamingDet.Estado = "A"
        clbeReglasFin_RoamingDet.Usuario = Session("LOGIN")
        clbeReglasFin_RoamingDet.IdReglasFin_Roaming = IIf(Trim(Me.txtIdReglasFin_Roaming.Text) = "", 0, Me.txtIdReglasFin_Roaming.Text)
        clbeReglasFin_RoamingDet.IdReglasFin_RoamingDet = IIf(Trim(Me.txtIdReglasFin_RoamingDet.Text) = "", 0, Me.txtIdReglasFin_RoamingDet.Text)
        Try
            StrCadParametros = String.Concat("MES_INI=", clbeReglasFin_RoamingDet.Mes_ini, _
                                            ",MES_FIN=", clbeReglasFin_RoamingDet.Mes_fin, _
                                            ",PESO=", clbeReglasFin_RoamingDet.Peso, _
                                            ",USUARIO_INGRESO =", clbeReglasFin_RoamingDet.Usuario, _
                                            ",ID_REGLASFIN_ROAMING=", clbeReglasFin_RoamingDet.IdReglasFin_Roaming, _
                                            ",ID_REGLASFIN_ROAMINGDET=", clbeReglasFin_RoamingDet.IdReglasFin_RoamingDet, _
                                            ",OPCION=", opt)
            clbeReglasFin_RoamingDet.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Graba Financiamiento", StrCadParametros)
            log.Info(clbeReglasFin_RoamingDet.cadenaLog4Net)

            clbcReglasFin_RoamingDet.registrarReglasFin_RoamingDet2(clbeReglasFin_RoamingDet.Mes_ini, clbeReglasFin_RoamingDet.Mes_fin, clbeReglasFin_RoamingDet.Peso, clbeReglasFin_RoamingDet.Usuario, clbeReglasFin_RoamingDet.IdReglasFin_Roaming, clbeReglasFin_RoamingDet.IdReglasFin_RoamingDet, opt, IntCodigo, StrMensaje, IntRef)
            ''''''''''''''
            Me.txtMes_Ini.Text = ""
            Me.txtMes_Fin.Text = ""
            Me.txtPeso.Text = ""
            ''''''''''''''''''''''''''''''''''''''''''''''''''
            If IntCodigo = 0 Then
                Utils.WebRegistrarAuditoria("AuditFinanRegNuevo", String.Concat("Se genero nuevo financiamiento : ", StrCadParametros_audt))

                MsgScript = "Se grabó correctamente el registro"
                Utils.mensaje(Me, MsgScript)
                Me.txtMes_Ini.Text = 0
                Me.txtMes_Fin.Text = 0
                Me.txtPeso.Text = 0
                ConsultarReglas_Roaming_Detn(Me.txtIdReglasFin_Roaming.Text)
                Me.PnlBoton.Visible = True
                Me.Panel2.Visible = False
            Else
                Utils.mensaje(Me, StrMensaje)
                Me.txtMes_Ini.Focus()
            End If

        Catch ex As Exception
            Me.lblMensaje.Visible = True
            Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorGuardar")
            StrMensaje = ex.Message.ToString()
            objlog4net.Error("Error (Excepcion): " & StrMensaje & ".")
        Finally
            Me.hidAccion.Value = ""
        End Try
    End Sub
    Private Sub Grabar_ReglasFin_Decision_Det(ByVal opt As Int32)
        Dim clbeReglasFin_DecisionDet = New clbeReglasFin_DecisionDet
        Dim clbcReglasFin_DecisionDet = New clbcReglasFin_DecisionDet
        Dim StrCadParametros As String
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0
        ' Cargamos los financimiento del cliente en la clase financiamiento
        clbeReglasFin_DecisionDet.Pos_ini = Me.txtPos_Ini.Text
        clbeReglasFin_DecisionDet.Pos_fin = Me.txtPos_Fin.Text
        clbeReglasFin_DecisionDet.Descuento = Me.txtDescuento.Text
        clbeReglasFin_DecisionDet.Max_cuotas = Me.txtMax_CuotasDec.Text
        clbeReglasFin_DecisionDet.Cuota_min_inicial = Me.txtMonto_Min_FinanDec.Text
        clbeReglasFin_DecisionDet.Estado = "A"
        clbeReglasFin_DecisionDet.Usuario = Session("LOGIN")
        clbeReglasFin_DecisionDet.IdReglasFin_Roaming = 72 'Me.txtIdReglasFin_Roaming.Text
        clbeReglasFin_DecisionDet.IdReglasFin_DecisionDet = Val(Me.txtIdReglasFin_DecisionDet.Text)
        Try
            StrCadParametros = String.Concat("POS_INI=", clbeReglasFin_DecisionDet.Pos_ini, _
                                            ",POS_FIN=", clbeReglasFin_DecisionDet.Pos_fin, _
                                            ",DESCUENTO=", clbeReglasFin_DecisionDet.Descuento, _
                                            ",MAX_CUOTAS=", clbeReglasFin_DecisionDet.Max_cuotas, _
                                            ",CUOTA_MIN_INICIAL=", clbeReglasFin_DecisionDet.Cuota_min_inicial, _
                                            ",USUARIO_INGRESO =", clbeReglasFin_DecisionDet.Usuario, _
                                            ",ID_REGLASFIN_ROAMING=", clbeReglasFin_DecisionDet.IdReglasFin_Roaming, _
                                            ",ID_REGLASFIN_DECISIONDET=", clbeReglasFin_DecisionDet.IdReglasFin_DecisionDet, _
                                            ",OPCION=", opt)
            clbeReglasFin_DecisionDet.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Graba Financiamiento", StrCadParametros)
            log.Info(clbeReglasFin_DecisionDet.cadenaLog4Net)
            IntRef = 0
            clbcReglasFin_DecisionDet.registrarReglasFin_DecisionDet2(clbeReglasFin_DecisionDet.Pos_ini, clbeReglasFin_DecisionDet.Pos_fin, clbeReglasFin_DecisionDet.Descuento, clbeReglasFin_DecisionDet.Max_cuotas, clbeReglasFin_DecisionDet.Cuota_min_inicial, clbeReglasFin_DecisionDet.Usuario, clbeReglasFin_DecisionDet.IdReglasFin_DecisionDet, opt, IntCodigo, StrMensaje, IntRef)
            If IntCodigo = 0 Then
                Utils.WebRegistrarAuditoria("AuditFinanRegNuevo", String.Concat("Se genero nuevo financiamiento : ", StrCadParametros_audt))

                MsgScript = "Se grabó correctamente el registro"
                Utils.mensaje(Me, MsgScript)
                Me.txtMes_Ini.Text = 0
                Me.txtMes_Fin.Text = 0
                Me.txtPeso.Text = 0
                ConsultarReglasn("A")
                ConsultarReglas_Roaming_Decn()
            Else
                Utils.mensaje(Me, StrMensaje)
                Me.txtMes_Ini.Focus()
            End If

        Catch ex As Exception
            Me.lblMensaje.Visible = True
            Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorGuardar")
            StrMensaje = ex.Message.ToString()
            objlog4net.Error("Error (Excepcion): " & StrMensaje & ".")
        Finally
            Me.hidAccion.Value = ""
        End Try
    End Sub
    Private Sub Actualizar_ReglasFin_Roaming_Det()
        Dim clbeReglasFin_RoamingDet = New clbeReglasFin_RoamingDet
        Dim clbcReglasFin_RoamingDet = New clbcReglasFin_RoamingDet
        Dim StrCadParametros As String
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0
        ' Cargamos los financimiento del cliente en la clase financiamiento
        clbeReglasFin_RoamingDet.Mes_ini = Me.txtMes_Ini.Text
        clbeReglasFin_RoamingDet.Mes_fin = Me.txtMes_Fin.Text
        clbeReglasFin_RoamingDet.Peso = Me.txtPeso.Text
        clbeReglasFin_RoamingDet.Estado = "A"
        clbeReglasFin_RoamingDet.IdReglasFin_Roaming = Me.txtIdReglasFin_Roaming.Text
        clbeReglasFin_RoamingDet.IdReglasFin_RoamingDet = Me.txtIdReglasFin_RoamingDet.Text
        clbeReglasFin_RoamingDet.Usuario = Session("LOGIN")

        StrCadParametros = String.Concat("MES_INI=", clbeReglasFin_RoamingDet.Mes_ini, _
                                         ",MES_FIN=", clbeReglasFin_RoamingDet.Mes_fin, _
                                         ",PESO=", clbeReglasFin_RoamingDet.Peso, _
                                        ",ESTADO=", clbeReglasFin_RoamingDet.Estado, _
                                        ",ID_REGLASFIN_ROAMING=", clbeReglasFin_RoamingDet.IdReglasFin_Roaming, _
                                        ",ID_REGLASFIN_ROAMINGDET=", clbeReglasFin_RoamingDet.IdReglasFin_RoamingDet, _
                                        ",USUARIO_MODI =", clbeReglasFin_RoamingDet.Usuario)
        clbeReglasFin_RoamingDet.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Graba Financiamiento", StrCadParametros)
        log.Info(clbeReglasFin_RoamingDet.cadenaLog4Net)
        Entidad.ReglasFin_RoamingDet = clbcReglasFin_RoamingDet.actualizaReglasFin_RoamingDet(clbeReglasFin_RoamingDet)
        Utils.WebRegistrarAuditoria("AuditFinanRegNuevo", String.Concat("Se genero nuevo financiamiento : ", StrCadParametros_audt))

        MsgScript = "Se actualizó correctamente el registro"
        Utils.mensaje(Me, MsgScript)

        Me.txtMes_Ini.Text = 0
        Me.txtMes_Fin.Text = 0
        Me.txtPeso.Text = 0
        Me.txtIdReglasFin_RoamingDet.Text = ""
        ConsultarReglasn("A")
        ConsultarReglas_Roaming_Detn(Me.txtIdReglasFin_Roaming.Text)
        Me.PnlBoton.Visible = True
        Me.Panel2.Visible = False

    End Sub
    Private Sub Actualizar_ReglasFin_Decision_Det()
        Dim clbeReglasFin_DecisionDet = New clbeReglasFin_DecisionDet
        Dim clbcReglasFin_DecisionDet = New clbcReglasFin_DecisionDet
        Dim StrCadParametros As String
        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0
        ' Cargamos los financimiento del cliente en la clase financiamiento
        clbeReglasFin_DecisionDet.Pos_ini = Me.txtPos_Ini.Text
        clbeReglasFin_DecisionDet.Pos_fin = Me.txtPos_Fin.Text
        clbeReglasFin_DecisionDet.Descuento = Me.txtDescuento.Text
        clbeReglasFin_DecisionDet.Max_cuotas = Me.txtMax_CuotasDec.Text
        clbeReglasFin_DecisionDet.Cuota_min_inicial = Me.txtMonto_Min_FinanDec.Text
        clbeReglasFin_DecisionDet.Estado = "A"
        clbeReglasFin_DecisionDet.IdReglasFin_Roaming = 72 'Me.txtIdReglasFin_Roaming.Text
        clbeReglasFin_DecisionDet.IdReglasFin_DecisionDet = Me.txtIdReglasFin_DecisionDet.Text
        clbeReglasFin_DecisionDet.Usuario = Session("LOGIN")

        StrCadParametros = String.Concat("POS_INI=", clbeReglasFin_DecisionDet.Pos_ini, _
                                         ",POS_FIN=", clbeReglasFin_DecisionDet.Pos_fin, _
                                         ",DESCUENTO=", clbeReglasFin_DecisionDet.Descuento, _
                                         ",MAX_CUOTAS=", clbeReglasFin_DecisionDet.Max_cuotas, _
                                        ",ESTADO=", clbeReglasFin_DecisionDet.Estado, _
                                        ",ID_REGLASFIN_ROAMING=", clbeReglasFin_DecisionDet.IdReglasFin_Roaming, _
                                        ",ID_REGLASFIN_DECISIONDET=", clbeReglasFin_DecisionDet.IdReglasFin_DecisionDet, _
                                        ",USUARIO_MODI =", clbeReglasFin_DecisionDet.Usuario)
        clbeReglasFin_DecisionDet.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Graba Financiamiento", StrCadParametros)
        log.Info(clbeReglasFin_DecisionDet.cadenaLog4Net)

        Entidad.ReglasFin_DecisionDet = clbcReglasFin_DecisionDet.actualizaReglasFin_DecisionDet(clbeReglasFin_DecisionDet)
        Utils.WebRegistrarAuditoria("AuditFinanRegNuevo", String.Concat("Se genero nuevo financiamiento : ", StrCadParametros_audt))

        MsgScript = "Se actualizó correctamente el registro"
        Utils.mensaje(Me, MsgScript)

        Me.txtMes_Ini.Text = 0
        Me.txtMes_Fin.Text = 0
        Me.txtPeso.Text = 0
        Me.txtIdReglasFin_DecisionDet.Text = ""
        ConsultarReglasn("A")
        ConsultarReglas_Roaming_Decn()

    End Sub
    Private Sub Edita_ReglasFin_Roaming()

        Dim clbeReglasFin_Roaming = New clbeReglasFin_Roaming
        Dim clbcReglasFin_Roaming = New clbcReglasFin_Roaming
        Dim StrCadParametros As String

        Dim Result As Integer = 0
        Dim valorCuota As Integer = 0

        ' Cargamos los financimiento del cliente en la clase financiamiento
        clbeReglasFin_Roaming.IdReglasFin_Roaming = Me.txtIdReglasFin_Roaming.Text
        clbeReglasFin_Roaming.Alternativa = Me.txtServicios.Text
        clbeReglasFin_Roaming.Prioridad = Me.txtMonto_Min_Finan.Text
        clbeReglasFin_Roaming.Estado = "A"
        clbeReglasFin_Roaming.Usuario = Session("LOGIN")

        StrCadParametros = String.Concat("IDREGLASFIN_ROAMING=", clbeReglasFin_Roaming.IdReglasFin_Roaming, _
                                         ",ALTERNATIVA=", clbeReglasFin_Roaming.Alternativa, _
                                         ",PRIORIDAD=", clbeReglasFin_Roaming.Prioridad, _
                                         ",ESTADO=", clbeReglasFin_Roaming.Estado, _
                                         ",USUARIO_MODI =", clbeReglasFin_Roaming.Usuario)

        clbeReglasFin_Roaming.cadenaLog4Net = Utils.RetornarCadenaLog4Net("Edita Reglas Financiamiento", StrCadParametros)
        log.Info(clbeReglasFin_Roaming.cadenaLog4Net)

        Entidad.ReglasFin_Roaming = clbcReglasFin_Roaming.actualizaReglasFin_Roaming(clbeReglasFin_Roaming)
        Utils.WebRegistrarAuditoria("AuditFinanRegNuevo", String.Concat("Se actualizaron datos de la regla : ", StrCadParametros_audt))

        MsgScript = "Se actualizo correctamente el registro"

        Utils.mensaje(Me, MsgScript)

        ConsultarReglasn("A")
        Me.Panel2.Visible = True
        Me.Panel1.Visible = False
        Session("_$FlagModificacion") = Nothing
    End Sub

    Protected Sub Actualizar()
        Dim IntIdReglasFin_Roaming As Integer = 0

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

        StrServicios = Me.txtServicios.Text.Trim
        StrUsuario = Session("codUsuario")
        DouMonto_Min_Finan = Val(Me.txtMonto_Min_Finan.Text)

        Try
            lObjConsulta.ActualizarReglasFin_Roaming(IntIdReglasFin_Roaming, StrServicios, StrTipo_Cli, DouMonto_Min_Finan, IntMax_Cuotas, IntCuota_Min_Inicial, IntCosto_Finan, StrRegla, StrUsuario, IntCodigo, StrMensaje)

            If IntCodigo = 0 Then
                objlog4net.Info("Exito Actualizar ReglasFin_Roaming : " & StrMensaje & " |" & "IDReglasFin_Roaming :" & IntIdReglasFin_Roaming & "|" & "NOMBRE:" & StrServicios _
                      & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegActualizar", "EXITO AL ACTUALIZAR ReglasFin_Roaming : (IDReglasFin_Roaming :" & IntIdReglasFin_Roaming _
                    & "|" & "NOMBRE:" & StrServicios & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - ACTUALIZAR ReglasFin_Roaming : " & ex.ToString())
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
                objlog4net.Error("Error Actualizar ReglasFin_Roaming : " & StrMensaje & " |" & "IDReglasFin_Roaming :" & IntIdReglasFin_Roaming & "|" & "NOMBRE:" & StrServicios _
                      & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegActualizar", "ERROR AL ACTUALIZAR ReglasFin_Roaming : (IDReglasFin_Roaming :" & IntIdReglasFin_Roaming _
                    & "|" & "NOMBRE:" & StrServicios & "|" & "PROID:" & StrProID & "|" & "ESTADO:" & IntEstado & "|" & "USUARIO:" & StrUsuario & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - ACTUALIZAR ReglasFin_Roaming : " & ex.ToString())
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
    Protected Sub Cancelar()
        Me.Limpiar()
        Me.txtIndicePagina.Text = "0"
        Me.txtBandera.Text = "0"
        Me.LlenarGrilla()
        If opt = 1 Then
            ConsultarReglasn("A")
            Me.Panel2.Visible = True
            Me.Panel1.Visible = False
        End If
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

    Private Sub Mostrar_Focus(ByVal txt As String)
        StrScript = "<script>"
        StrScript &= "document.getElementById('MainContent_" + txt + "').focus();"
        StrScript &= "</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "ClientScript", StrScript)
    End Sub
    Private Property p_LdiReglasFin_Roaming() As Object
        Get
            Return Session("_$LdiFactura")
        End Get
        Set(ByVal value As Object)
            Session("_$LdiFactura") = value
        End Set
    End Property

    Private Function ConsultarReglasn(ByVal sCodigoCliente As String) As Boolean
        Dim lResult As Boolean = False
        Entidad.ReglasFin_Roaming = New clbeReglasFin_Roaming
        Dim clbeReglasFin_Roaming As New clbeReglasFin_Roaming
        Negocio.ReglasFin_Roaming = New clbcReglasFin_Roaming
        Me.Ls_ReglasFin_Roaming = New List(Of clbeReglasFin_Roaming)
        clbeReglasFin_Roaming.Estado = sCodigoCliente
        Dim II As String = "I"
        StrCadParametros = String.Concat("Estado=", sCodigoCliente)
        clbeReglasFin_Roaming.cadenaLog4Net = Utils.RetornarCadenaLog4Net("ConsultaDatosReglasFin_Roaming ", StrCadParametros)
        log.Info(clbeReglasFin_Roaming.cadenaLog4Net)

        Me.Ls_ReglasFin_Roaming = Negocio.ReglasFin_Roaming.consultarReglas(clbeReglasFin_Roaming)
        gvReglasFin_RoamingR.DataSource = Ls_ReglasFin_Roaming
        gvReglasFin_RoamingR.DataBind()

        PropListaReglasFin_Roaming = Ls_ReglasFin_Roaming
        If Entidad.ReglasFin_Roaming.respuesta <> 0 Then
            Utils.mensaje(Me, Entidad.ReglasFin_Roaming.msgError)
        ElseIf Ls_ReglasFin_Roaming.Count = 0 Then

        Else
            lResult = True
        End If

        Return lResult
    End Function
    Private Function ConsultarReglas_Roaming_Detn(ByVal sIdReglasFin_Roaming As String) As Boolean
        Dim lResult As Boolean = False
        Entidad.ReglasFin_RoamingDet = New clbeReglasFin_RoamingDet
        Dim clbeReglasFin_RoamingDet As New clbeReglasFin_RoamingDet
        Negocio.ReglasFin_RoamingDet = New clbcReglasFin_RoamingDet

        Me.Ls_ReglasFin_RoamingDet = New List(Of clbeReglasFin_RoamingDet)

        clbeReglasFin_RoamingDet.IdReglasFin_Roaming = sIdReglasFin_Roaming

        StrCadParametros = String.Concat("IdReglasFin_Roaming=", sIdReglasFin_Roaming)
        clbeReglasFin_RoamingDet.cadenaLog4Net = Utils.RetornarCadenaLog4Net("ConsultaDatosReglasFin_RoamingDet ", StrCadParametros)
        log.Info(clbeReglasFin_RoamingDet.cadenaLog4Net)

        Me.Ls_ReglasFin_RoamingDet = Negocio.ReglasFin_RoamingDet.consultarReglas(clbeReglasFin_RoamingDet)
        gvReglasFin_RoamingDetR.DataSource = Ls_ReglasFin_RoamingDet
        gvReglasFin_RoamingDetR.DataBind()

        If Entidad.ReglasFin_RoamingDet.respuesta <> 0 Then
            Utils.mensaje(Me, Entidad.ReglasFin_RoamingDet.msgError)
        ElseIf Ls_ReglasFin_RoamingDet.Count = 0 Then

        Else
            lResult = True
        End If

        Return lResult

    End Function
    Private Function ConsultarReglas_Roaming_Decn() As Boolean
        Dim lResult As Boolean = False
        Entidad.ReglasFin_DecisionDet = New clbeReglasFin_DecisionDet
        Negocio.ReglasFin_DecisionDet = New clbcReglasFin_DecisionDet

        Me.Ls_ReglasFin_DecisionDet = New List(Of clbeReglasFin_DecisionDet)

        Me.Ls_ReglasFin_DecisionDet = Negocio.ReglasFin_DecisionDet.consultarReglasDec()
        gvReglasFin_RoamingDecR.DataSource = Ls_ReglasFin_DecisionDet
        gvReglasFin_RoamingDecR.DataBind()

        If Entidad.ReglasFin_DecisionDet.respuesta <> 0 Then
            Utils.mensaje(Me, Entidad.ReglasFin_DecisionDet.msgError)
        ElseIf Ls_ReglasFin_DecisionDet.Count = 0 Then

        Else
            lResult = True
        End If

        Return lResult

    End Function
    Private Property PropListaReglasFin_Roaming() As Object
        Get
            Return Session("_$wListaFinanciamiento")
        End Get
        Set(ByVal value As Object)
            Session("_$wListaFinanciamiento") = value
        End Set
    End Property
    Private Sub CargarConsultaLdiP()

        Me.Ls_ReglasFin_Roaming = New List(Of clbeReglasFin_Roaming)
        Ls_ReglasFin_Roaming = p_LdiPago

        Me.gvReglasFin_RoamingR.DataSource = Ls_ReglasFin_Roaming
        Me.gvReglasFin_RoamingR.DataBind()

    End Sub
    Private Sub ForEach(ByVal Rpt As clbeReglasFin_Roaming)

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

    Private Sub btnSalirR_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSalirR.ServerClick
        Response.Redirect("~/redirect.aspx?action=I")
    End Sub

    Private Sub gvReglasFin_RoamingDetR_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvReglasFin_RoamingDetR.PageIndexChanging
        gvReglasFin_RoamingDetR.PageIndex = e.NewPageIndex
        gvReglasFin_RoamingDetR.DataBind()
    End Sub

    Private Sub gvReglasFin_RoamingDetR_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvReglasFin_RoamingDetR.RowCommand
        If e.CommandName = "EditarDet" Then

            'Nos devuelve el indice de la fila en el que se dio click
            Dim indice As Integer = e.CommandArgument

            'Obtenemos la fila seleccionada pasandole como parametro el indice de la fila seleccionada
            Dim gridRow As GridViewRow = gvReglasFin_RoamingDetR.Rows(indice) ' Asi otenemos la fila seleccionada

            'Obtenemos el nombre del cliente mediente el gridRow y reemplazamos la cadena &nbsp por si   'estuviera vacia
            
            TraerDatosDet(indice)
            Mostrar_Focus("txtMes_Ini")
            btnUpdate.Visible = False
            btnGrabar.Visible = True
            Session("_$FlagModificacion") = "3"
            ConsultarReglas_Roaming_Detn(IIf(Trim(Me.txtIdReglasFin_Roaming.Text) = "", 0, Me.txtIdReglasFin_Roaming.Text))
            Panel2.Visible = False
        End If
    End Sub

    Private Sub gvReglasFin_RoamingDetR_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvReglasFin_RoamingDetR.RowDeleting
        Dim StrIdProv As String = ""
        Dim IntIdProv As Integer = 0
        Me.lblRespuesta.Visible = False
        Dim webBase = New WebBase

        Try
            'Obtenemos la fila seleccionada pasandole como parametro el indice de la fila seleccionada
            Dim numRow As Integer = e.RowIndex
            Dim stDatos As String = Me.gvReglasFin_RoamingDetR.Rows(numRow).Cells(0).Text
            StrIdProv = stDatos
            If Not StrIdProv.Equals("") Then
                IntIdProv = Integer.Parse(StrIdProv)
            Else
                IntIdProv = 0
            End If

            lObjConsReglasFin_RoamingDet.EliminarReglasFin_RoamingDet(IntIdProv, IntCodigo, StrMensaje)
            If IntCodigo = 0 Then
                objlog4net.Info("Exito Eliminar ReglasFin_Roaming Det: " & StrMensaje & " |IDReglasFin_Roaming Det:" & IntIdProv & ".")
                Try
                    webBase.registrarAuditoria("AuditFinanRegEliminar", "EXITO AL ELIMINAR ReglasFin_Roaming Det: (IDReglasFin_Roaming Det:" & IntIdProv & ")", "", "")
                Catch ex As Exception
                    objlog4net.Error("Error Auditoria - ELIMINAR ReglasFin_Roaming Det: " & ex.ToString())
                End Try
                Me.lblMensaje.Visible = True
                Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjExitoEliminar")
            Else
                If IntCodigo = 1 Then
                    objlog4net.Error("Error Eliminar ReglasFin_Roaming : " & StrMensaje & " |IDIDRegla:" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR ReglasFin_Roaming : (IDIDRegla:" & IntIdProv & ")", "", "")
                    Catch ex As Exception
                        objlog4net.Error("Error Auditoria - ELIMINAR ReglasFin_Roaming : " & ex.ToString())
                    End Try
                    Me.lblMensaje.Visible = True
                    Me.lblMensaje.Text = ConfigurationManager.AppSettings("strMsjErrorProvEliminar")
                Else
                    objlog4net.Error("Error Eliminar ReglasFin_Roaming : " & StrMensaje & " |IDReglasFin_Roaming :" & IntIdProv & ".")
                    Try
                        webBase.registrarAuditoria("AuditFinanRegEliminar", "ERROR AL ELIMINAR IDReglasFin_Roaming : (IDReglasFin_Roaming :" & IntIdProv & ")", "", "")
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
            
            ConsultarReglas_Roaming_Detn(Me.txtIdReglasFin_Roaming.Text)
            Me.Panel2.Visible = False
            Me.PnlBoton.Visible = True
        End Try
    End Sub

    Private Sub gvReglasFin_RoamingDetR_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvReglasFin_RoamingDetR.SelectedIndexChanged
        Me.lblregisdet.Text = gvReglasFin_RoamingDetR.SelectedRow.RowIndex.ToString

    End Sub

    Private Sub gvReglasFin_RoamingDecR_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvReglasFin_RoamingDecR.PageIndexChanging
        gvReglasFin_RoamingDecR.PageIndex = e.NewPageIndex
        gvReglasFin_RoamingDecR.DataBind()
    End Sub

    Private Sub gvReglasFin_RoamingDecR_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvReglasFin_RoamingDecR.RowCommand
        If e.CommandName = "EditarDec" Then

            'Nos devuelve el indice de la fila en el que se dio click
            Dim indice As Integer = e.CommandArgument

            'Obtenemos la fila seleccionada pasandole como parametro el indice de la fila seleccionada
            Dim gridRow As GridViewRow = gvReglasFin_RoamingDecR.Rows(indice) ' Asi otenemos la fila seleccionada

            'txtIdReglasFin_Roaming.Text

            'Obtenemos el nombre del cliente mediente el gridRow y reemplazamos la cadena &nbsp por si   'estuviera vacia

            TraerDatosDec(indice)
            Mostrar_Focus("txtPos_Ini")
            btnUpdate.Visible = False
            btnGrabar.Visible = False
            Session("_$FlagModificacion") = "3"
            ConsultarReglas_Roaming_Decn()
        End If
    End Sub

End Class