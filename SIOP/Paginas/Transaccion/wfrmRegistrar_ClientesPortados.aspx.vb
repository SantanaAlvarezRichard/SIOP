Imports log4net
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.Configuration
Imports System.IO
Imports Claro.SIOP.Common

Public Class wfrmRegistrar_ClientesPortados
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmRegistrar_ClientesPortados))
    Private ListaRegistros As New List(Of clbeClientePortado)
    Private objPortabilidad As clbcPortabilidad = Nothing
    Private Ls_CLientesPort As List(Of clbeClientePortado) = Nothing
    Private ListaProcesos As New List(Of clbeProcesoPorta)
    Private CadReporte As StringBuilder = Nothing

    Public Property p_LsResultados() As Object
        Get
            Return Session("_#wfrmProcesosPorta")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmProcesosPorta") = value
        End Set
    End Property

    Public Property p_id_log() As Object
        Get
            Return Session("_#wfrmProcesosPortap_id_log")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmProcesosPortap_id_log") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

     If Session("LOGIN") Is Nothing Then
            ltrmensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
     Else
        If Not IsPostBack Then
            p_id_log = Nothing
            Dim identificador As String = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Funciones.CheckStr(Session("LOGIN"))
            p_id_log = identificador
        Else

            ' ScriptManager.RegisterClientScriptBlock(Me.Page, GetType(System.Web.UI.Page), "validarCombo", "VALIDAR_PORT()"), True)

            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType(), "validarCombo", "FN_VALIDAR_PORT()", True)

            Dim accion As String = hddAccion.Value
            Select Case accion
                Case "Buscar"
                    Me.ObtenerDatos()
                    Me.hddAccion.Value = ""
                    btnCargarArchivo.Enabled = True
                Case ""
                    Return
            End Select
        End If
    End If

    End Sub


    Protected Sub btnCargar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCargarArchivo.Click

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "btnCargar_Click", "Inicio"))
        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Tipo_Portabilidad", "cboPortabilidad.SelectedIndex"))

        If (cboPortabilidad.SelectedIndex = 0) Then
            Me.ObtenerDatos()
        Else
            Procesar(Nothing)
        End If

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "btnCargar_Click", "Fin"))

    End Sub

    Function cargarArchivo(ByVal stmArchivo As Stream) As List(Of clbeClientePortado)

        log.Info(String.Format("[{0}] - [{1}]", CStr(Session("CadenaAleatoria")), "Inicio conversion del archivo"))

        ListaRegistros = New List(Of clbeClientePortado)
        Dim sr As New StreamReader(stmArchivo, Encoding.Default)

        log.Info(String.Format("[{0}] - [{1}]", CStr(Session("CadenaAleatoria")), "Inicio Lectura"))


        Dim strLinea As String = ""
        Dim str_Origen_Doc As String = String.Empty

        While (sr.Peek() >= 0)
            strLinea = sr.ReadLine()
            If (strLinea.Trim <> "") Then
                Dim arr As String()
                arr = strLinea.Split(";")
                Dim item As New clbeClientePortado
                With item
                    .NroLinea = arr(0).ToCharArray
                End With
                ListaRegistros.Add(item)

            End If
        End While

        sr.Close()

        log.Info(String.Format("[{0}] - [{1}]", CStr(Session("CadenaAleatoria")), "Fin Lectura"))

        Return ListaRegistros
    End Function
    Public Sub ObtenerDatos()

        log.Info(String.Format("[{0}] - [{1}]", CStr(Session("CadenaAleatoria")), "Inicio - ObtenerDatos"))
        Dim ListaRegistros As List(Of clbeClientePortado) = New List(Of clbeClientePortado)
        Dim rutaArchivo As String = ""
        Dim extension As String = ""
        Dim estado As Integer = 0
        Dim codigorespuesta As Integer = 0 : Dim idestado As Integer = 0
        Dim mensajerespuesta As String = ""
        lblRpta.Text = ""
        Session("_#wfrmPortExitoso") = Nothing
        Session("_#wfrmPortError") = Nothing

        rutaArchivo = fldArchivo.Value.ToString
        extension = Right(UCase(rutaArchivo), 4)
        If extension = ".TXT" Then
            If IsNothing(fldArchivo.PostedFile) Then
                lblRpta.Text = "Debe seleccionar archivo para procesar."

                Exit Sub
            End If
            If fldArchivo.PostedFile.ContentLength = 0 Then
                lblRpta.Text = "El Archivo debe contener informacion."

                Exit Sub
            End If

            Try
                log.Info(String.Format("[{0}] - [{1}]", CStr(Session("CadenaAleatoria")), "Inicio - Mapeo del Archivo"))

                ListaRegistros = New List(Of clbeClientePortado)
                ListaRegistros = cargarArchivo(fldArchivo.PostedFile.InputStream)

                hidNombreArchivo.Value = rutaArchivo

                If ListaRegistros.Count = 0 Then
                    lblRpta.Text = "El Archivo debe contener informacion."

                Else
                    Session("ClientesPort") = ListaRegistros

                    log.Info(String.Format("[{0}] - [{1}]", CStr(Session("CadenaAleatoria")), "Mostrar Informacion"))

                 
                    Me.Procesar(ListaRegistros)

                End If

            Catch ex As Exception
                hidMsg.Value = "Error al grabar archivo. \t Mensaje : " + ex.Message + " trace : " + ex.StackTrace
                log.Error(String.Format("[{0}] - [{1}] -> [{2}] : [{3}]", CStr(Session("CadenaAleatoria")), "ObtenerDatos", "Error", ex.Message.ToString))
                lblRpta.Text = "El archivo tiene formato incorrecto."
                Session("ClientesPort") = Nothing
                Exit Sub
            End Try
        Else
            lblRpta.Text = "Debe seleccionar archivo con extension .TXT"
        End If

    End Sub

    Public Function ValidaFechas(ByVal FechaInicial, ByVal FechaFinal, ByRef Msj) As Boolean

        If FechaInicial.ToString.Length < 1 Then
            Msj = "Ingrese Fecha Inicial \n"
            Return False
        End If
        If FechaFinal.ToString.Length < 1 Then
            Msj = "Ingrese Fecha Final \n"
            Return False
        End If
        If Convert.ToDateTime(FechaInicial) > Convert.ToDateTime(FechaFinal) Then
            Msj = "Fecha  de Inicio no debe ser mayor que Fecha y Hora \n"
            Return False
        End If

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Dias Permitido", Funciones.CheckInt(ConfigurationManager.AppSettings("ConstDiasConsultaMax"))))
        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Rango Enviado", DateDiff(DateInterval.Day, FechaInicial, FechaFinal)))

        If DateDiff(DateInterval.Day, FechaInicial, FechaFinal) >= Funciones.CheckInt(ConfigurationManager.AppSettings("ConstDiasConsultaMax")) Then
            Msj = "El rango de fechas no debe exceder los " & ConfigurationManager.AppSettings("ConstDiasConsultaMax") & " días  \n"
            Return False
        End If

        Return True

    End Function

    Public Sub Procesar(ByVal ListaRegistros As List(Of clbeClientePortado))

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Procesar", "Inicio"))

        Try
            Dim oPortabilidad As New clbcPortabilidad()
            Dim oProceso As New clbeProcesoPorta()
            Dim oProcesaPort As New clbcPortabilidad()
            Dim position As Integer
            Dim tamano As Integer
            Dim codResutaldo As String
            Dim msgResultado As String
            Dim mensajeFront As String

            oProceso.tipoProceso = cboPortabilidad.Value
            oProceso.usuarioReg = IIf(Session("LOGIN") Is Nothing, ConfigurationManager.AppSettings("EsquemaSIOP"), Session("LOGIN"))

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Tipo Porta", oProceso.tipoProceso))

            If oProceso.tipoProceso = 1 Then 'PORT IN

                oProceso.nroRegistros = ListaRegistros.Count()
                position = hidNombreArchivo.Value.LastIndexOf("\")
                tamano = hidNombreArchivo.Value.Length
                oProceso.nombreArchivo = hidNombreArchivo.Value.Substring(position + 1, tamano - position - 1)

                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Nro Registros", oProceso.nroRegistros))
                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Nombre Archivo", oProceso.nombreArchivo))

                Dim nroRegistrosPermitidos As Integer = Funciones.CheckInt(ConfigurationManager.AppSettings("ConstRegistoMaxCarga"))

                If (ListaRegistros.Count() > nroRegistrosPermitidos) Then

                    mensajeFront = "Unicamente puede cargar " & nroRegistrosPermitidos & " lineas por Proceso"

                Else

                    oPortabilidad.RegistrarProcesoPorta(oProceso, codResutaldo, msgResultado)

                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "codResutaldo", codResutaldo))
                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "msgResultado", msgResultado))

                    mensajeFront = "El proceso PORT IN , codigo:" & oProceso.procesoId.ToString() & " se esta ejecutando."

                    oProcesaPort.ProcesarPortIN(oProceso.procesoId, ListaRegistros, p_id_log).Start()
                End If
            Else 'tipoProceso = 2 PORT OUT

                oProceso.fechaInicial = txtFechaInicial.Text.Trim
                oProceso.fechaFinal = txtFechaFinal.Text.Trim
                oProceso.nroRegistros = 0

                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Fecha Inicial", oProceso.fechaInicial))
                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Fecha Final", oProceso.fechaFinal))

                If ValidaFechas(oProceso.fechaInicial, oProceso.fechaFinal, mensajeFront) Then

                    oPortabilidad.RegistrarProcesoPorta(oProceso, codResutaldo, msgResultado)

                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "codResutaldo", codResutaldo))
                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "msgResultado", msgResultado))

                    mensajeFront = "El proceso PORT OUT , codigo:" & oProceso.procesoId & " se esta ejecutando."

                    oProcesaPort.ProcesarPortOUT(oProceso.procesoId, oProceso, p_id_log).Start()

                End If
            

            End If
            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "mensajeFront", mensajeFront))
            Utils.mensaje(Me, mensajeFront)

        Catch ex As Exception

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()))

            Utils.mensaje(Me, "Ocurrio un error en el proceso.")

        End Try

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Procesar", "Fin"))

    End Sub

    Protected Sub btnBuscarProceso_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscarProceso.Click

        Try

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "btnBuscarProceso_Click", "Inicio"))

            hddAccion.Value = ""
            Me.PagerGridResultados.Visible = True

            Dim oProcesos As New clbcPortabilidad

            ListaProcesos = New List(Of clbeProcesoPorta)

            Dim tipoPorta As Integer = Me.cboTipoPortaProceso.SelectedIndex
            Dim fechaDesde As DateTime?
            Dim FechaHasta As DateTime?
            Dim idProceso As Int32?
            Dim codError As String
            Dim Mensaje As String

            If (Len(Trim(Me.txtFechaDesde.Text)) > 0) Then
                fechaDesde = Convert.ToDateTime(Me.txtFechaDesde.Text)
            End If

            If (Len(Trim(Me.txtFechaHasta.Text)) > 0) Then
                FechaHasta = Convert.ToDateTime(Me.txtFechaHasta.Text)
            End If

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "idProceso", idProceso))
            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "tipoPorta", tipoPorta))
            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "fechaDesde", fechaDesde))
            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "FechaHasta", FechaHasta))

            ListaProcesos = oProcesos.ObtenerProcesoPorta(idProceso, tipoPorta, fechaDesde, FechaHasta, codError, Mensaje)

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "codError", codError))
            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Mensaje", Mensaje))

            If (codError = "0") Then

                p_LsResultados = ListaProcesos

                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "ListaProcesos.Count", ListaProcesos.Count))

                If ListaProcesos.Count > 0 Then
                    Me.btnExportar.Visible = True
                    Me.PagerGridResultados.Visible = True
                    Me.gvListaProcesosPorta.DataSource = ListaProcesos
                    Me.gvListaProcesosPorta.DataBind()
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin de la Consulta ObtenerProcesosOCCs. Se han encontrado resultados.")))


                Else
                    Me.PagerGridResultados.Visible = False
                    Me.gvListaProcesosPorta.DataSource = Nothing
                    Me.gvListaProcesosPorta.DataBind()
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin de la Consulta ObtenerProcesosOCCs. No se han encontrado resultados.")))


                End If
            End If

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "btnBuscarProceso_Click", "Fin"))

        Catch ex As Exception

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()))

            Utils.mensaje(Me, "Error al consultar los procesos.")

        End Try

    End Sub


    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridResultados.ChangePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGridResultados Then
            Call Me.PagerGridResultados.SourceData(Me.gvListaProcesosPorta, p_LsResultados)

        End If
    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridResultados.InicializePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGridResultados Then
            Call Me.PagerGridResultados.Inicialize(Me.gvListaProcesosPorta, p_LsResultados)

        End If
    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvListaProcesosPorta.DataBound
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is gvListaProcesosPorta Then
            Call Me.PagerGridResultados.DescriptionPager(Me.gvListaProcesosPorta, p_LsResultados)

        End If
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar.Click

        hddAccion.Value = ""
        Me.gvListaProcesosPorta.DataSource = Nothing
        Me.gvListaProcesosPorta.DataBind()
        Me.PagerGridResultados.Visible = False
        Me.cboTipoPortaProceso.SelectedIndex = 0
        Me.txtFechaDesde.Text = ""
        Me.txtFechaHasta.Text = ""
        Me.btnExportar.Visible = False

        ListaProcesos = Nothing
        p_LsResultados = Nothing
        Session("_#wfrmProcesosPorta") = Nothing

    End Sub

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "btnExportar_Click", "Inicio"))

        hddAccion.Value = ""

        If (Me.gvListaProcesosPorta.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Try
           
            Dim fecha As String
            fecha = Date.Now.ToString("ddMMyyyyhhmmss")
            Dim nombreArch As String = "Procesos_Portabilidad_" & fecha
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Exportar.Excel(Me, CadReporte.ToString, nombreArch)

        Catch ex As Exception

            Utils.mensaje(Me, "Error al intentar exportar.")
            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()))

        End Try

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "btnExportar_Click", "Fin"))

    End Sub

    Private Function GenerarExcel() As String

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "GenerarExcel", "Inicio"))

        Dim lResult As New StringBuilder
        Dim Lista As List(Of clbeProcesoPorta)
        Lista = p_LsResultados

        Try

            With lResult.Append("<TABLE>")
                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
                .Append("REPORTE DE LISTADO DE PROCESOS - GESTION DE CLIENTES PORTADOS")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")
                .Append("</TABLE>")

                .Append("<TABLE border='1px'>")

                .Append("<TR>")
                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Cod. Proceso</TD>")
                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Tipo Portabilidad</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre de Archivo</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Inicial</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Final</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total de Registros</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total Registros OK</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total Registros Errores</TD>")
                .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
                .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Observacion</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Registro</TD>")
                .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario</TD>")
                .Append("</TR>")

                With Lista
                    For c As Integer = 0 To .Count - 1
                        lResult.Append("<tr>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).procesoId & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).tipoProcesoDes & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).nombreArchivo & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).fechaInicial & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).fechaFinal & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).nroRegistros & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).nroRegistrosOK & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).nroRegistrosError & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).estadoDes & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).observacion & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).fechaReg & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).usuarioReg & "</td>")
                        lResult.Append("</tr>")
                    Next
                End With


                .Append("</TABLE>")
            End With

        Catch ex As Exception

            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()))
            Utils.mensaje(Me, "Error al Generar Excel.")

        End Try

        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "GenerarExcel", "Fin"))

        Return lResult.ToString
    End Function


    
End Class