Imports log4net
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.IO
Imports Claro.SIOP.Entidades.CreacionOCCs
Imports Claro.SIOP.Common

Public Class wfrmCreacionOCCs
    Inherits System.Web.UI.Page
    Private Const ListaEntidades As String = "ListaEntidades"
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmCreacionOCCs))
    Private ListaRegistros As New List(Of clbeOCC)
    Private ListaProcesos As New List(Of clbeCreacionOCCCab)
    Private CadReporte As StringBuilder = Nothing

    Public Property p_LsResultados() As Object
        Get
            Return Session("_#wfrmProcesoOCC")
        End Get
        Set(ByVal value As Object)
            Session("_#wfrmProcesoOCC") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If IsPostBack Then
            combos()
            '---------------------------------
            Dim accion As String = hddAccion.Value
            Select Case accion
                Case "Buscar"
                    Me.ObtenerDatos()
                    Me.hddAccion.Value = ""
                    btnBuscar.Enabled = True
                Case ""
                    Return
            End Select

        Else
            CargarTipoOCCs()

        End If
    End Sub

    Sub combos()

        Me.ddltipoOCC.Enabled = True

        Me.ddltipoOCC.Visible = True
    End Sub
    Protected Sub CargarTipoOCCs()

        Dim objNegParm As New clbcParametro
        Dim objListEnt As List(Of clbeParametroDet)
        Dim objEnt As New clbeParametro

        objEnt.DES_PARAMETRO_DET = ConfigurationManager.AppSettings("combo_OCC")


        objListEnt = objNegParm.listaParametrosOCC(objEnt, CStr(Session("CadenaAleatoria")))

        ddltipoOCC.DataSource = objListEnt
        ddltipoOCC.DataValueField = "VALOR"
        ddltipoOCC.DataTextField = "DES_PARAMETRO_DET"
        ddltipoOCC.DataBind()
        ddltipoOCC.SelectedIndex = 0

        ddlBTipoOCC.DataSource = objListEnt
        ddlBTipoOCC.DataValueField = "VALOR"
        ddlBTipoOCC.DataTextField = "DES_PARAMETRO_DET"
        ddlBTipoOCC.DataBind()
        ddlBTipoOCC.Items.Insert(0, New ListItem(" -- Todos -- ", 0))

    End Sub


    Public Sub ObtenerDatos()

        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ObtenerDatos()")))
        Dim ListaRegistros As List(Of clbeOCC) = New List(Of clbeOCC)
        hidMsg.Value = ""
        Dim rutaArchivo As String = ""
        Dim extension As String = ""

        Dim estado As Integer = 0
        Dim codigorespuesta As Integer = 0 : Dim idestado As Integer = 0
        Dim mensajerespuesta As String = ""
        Dim mensajerespuestaCabecera As String = ""
        Dim mensajerespuestaDetalle As String = ""
        rutaArchivo = fldArchivo.Value.ToString
        extension = Right(UCase(rutaArchivo), 4)

        WebBase.SaveAudit("ConsultaCreacionOCCs", "Registrar OCCs en SIOP") 'IDEA-141929 RU01

        If extension = ".TXT" Then
            If IsNothing(fldArchivo.PostedFile) Then
                Utils.mensaje(Me, "Debe seleccionar archivo para procesar.")
                Exit Sub
            End If
            If fldArchivo.PostedFile.ContentLength = 0 Then
                Utils.mensaje(Me, "El Archivo debe contener informacion.")
                Exit Sub
            End If

            Try
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Se inicia la validacion previa del Archivo : ", fldArchivo.Name))) '.Name
                ListaRegistros = New List(Of clbeOCC)
                ListaRegistros = cargarArchivo(fldArchivo.PostedFile.InputStream)
                If IsNothing(ListaRegistros) Then
                    Utils.mensaje(Me, hidMsg.Value)
                    Exit Sub
                End If
                hidNombreArchivo.Value = rutaArchivo
                Dim cantRegMax As Integer = Convert.ToInt32(ConfigurationManager.AppSettings("cantRegMaxOCC"))

                If ListaRegistros.Count = 0 Then
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - El archivo : ", fldArchivo.Name, " no contiene información."))) '.Name
                    Utils.mensaje(Me, "El Archivo debe contener informacion.")
                ElseIf ListaRegistros.Count > cantRegMax Then
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - El archivo : ", fldArchivo.Name, " excede el máximo de registros que se procesan en Linea."))) '.Name
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - El archivo tiene ", ListaRegistros.Count.ToString, " registros.")))
                    Utils.mensaje(Me, "La cantidad máxima a procesar es de: " & cantRegMax & " y su archivo contiene: " & ListaRegistros.Count.ToString)
                    Session(ListaEntidades) = Nothing
                Else

                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - La validación finalizo de manera correcta.")))
                    Session(ListaEntidades) = ListaRegistros

                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del Registro de Cabecera de OCC en SIOP")))
                    Dim oclbcCreacionOCC As New clbcCreacionOCC
                    Dim oCabecera As New clbeCreacionOCCCab
                    Dim nomTemp As String
                    Dim position As Integer
                    Dim tamano As Integer
                    position = fldArchivo.PostedFile.FileName.LastIndexOf("\")
                    tamano = fldArchivo.PostedFile.FileName.Length
                    nomTemp = fldArchivo.PostedFile.FileName.Substring(position + 1, tamano - position - 1)
                    oCabecera.usuario = Session("Login")
                    oCabecera.nro_registros = ListaRegistros.Count
                    oCabecera.nombre_archivo = nomTemp
                    oCabecera.tipoproceso = ConfigurationManager.AppSettings("tipoprocesoOCC")
                    oCabecera.estado = ConfigurationManager.AppSettings("estadoRegistroCabOCC")
                    oCabecera.tipo_occ = ddltipoOCC.SelectedValue
                    oclbcCreacionOCC.InsertaCabecera(oCabecera, mensajerespuestaCabecera)
                    Dim idProceso = oCabecera.idproceso
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del Registro de Cabecera de OCC en SIOP")))
                    If mensajerespuestaCabecera = "0" Then
                        Dim mensajeProceso As String
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - El Control se registro de Cabecera de manera correcta.")))

                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del Registro de Detalle de OCC en SIOP")))
                        oclbcCreacionOCC.InsertaDetalle(ListaRegistros, idProceso, mensajerespuestaDetalle)
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin del Registro de Detalle de OCC en SIOP")))
                        '============================PROCESAR OCCS===================================================================
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio del Registro de OCC")))
                        'oclbcCreacionOCC.InsertarOCCs(idProceso, mensajerespuestaDetalle)
                        oclbcCreacionOCC.InsertarOCCs(idProceso, mensajerespuestaDetalle).Start()
                        mensajeProceso = "En estos momentos se esta procesando el archivo, IdProceso:" + Convert.ToString(idProceso) + ""

                        Utils.mensaje(Me, mensajeProceso, 1)
                    Else
                        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Ocurrio un error en el registro de la Cabecera de OCC")))
                        Utils.mensaje(Me, "Ocurrio un error al intentar iniciar el proceso. Revisar el log de errores")
                        Exit Sub
                    End If
                End If
            Catch ex As Exception
                hidMsg.Value = "Error al grabar archivo. \t Mensaje : " + ex.Message + " trace : " + ex.StackTrace
                log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Ocurrió un error: " + ex.Message + "  :" + ex.StackTrace)))
                Utils.mensaje(Me, "El archivo tiene formato incorrecto.")
                Me.lblRpta.Text = ""
                Session(ListaEntidades) = Nothing
                Exit Sub
            End Try
        Else
            Utils.mensaje(Me, "Debe seleccionar archivo con extension .TXT")
        End If


    End Sub

    Function cargarArchivo(ByVal stmArchivo As Stream) As List(Of clbeOCC)
        Try
            Dim iPosChar As Integer
            Dim iNumReg As Integer
            Dim sRegRech As String
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio conversion del archivo")))
            ListaRegistros = New List(Of clbeOCC)
            Dim sr As New StreamReader(stmArchivo, Encoding.Default)
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio Lectura")))
            Dim strLinea As String = ""

            While (sr.Peek() >= 0)
                strLinea = sr.ReadLine()
                If (strLinea.Trim <> "") Then
                    Dim arr As String()
                    arr = strLinea.Split("|")
                    Dim numero As String
                    numero = UBound(arr)
                    Dim item As New clbeOCC
                    
                    With item
                        Dim iErrLong As Integer
                        Dim sDesErrLong As String
                        'Dim MsgError As String

                        .trama = strLinea
                        .Usuario = Session("Login")
                        sRegRech = strLinea
                        iNumReg = iNumReg + 1

                        iPosChar = InStr(1, strLinea, ";")
                        .Cuenta = Trim(Mid(strLinea, 1, iPosChar - 1))
                        strLinea = Mid(strLinea, iPosChar + 1)

                        'iPosChar = InStr(1, strLinea, ";")
                        '.Cod_Registro = Trim(Mid(strLinea, 1, iPosChar - 1))
                        'strLinea = Mid(strLinea, iPosChar + 1)

                        iPosChar = InStr(1, strLinea, ";")
                        .Fecha_proceso = Trim(Mid(strLinea, 1, iPosChar - 1))
                        strLinea = Mid(strLinea, iPosChar + 1)

                        iPosChar = InStr(1, strLinea, ";")
                        .Periodo = Trim(Mid(strLinea, 1, iPosChar - 1))
                        strLinea = Mid(strLinea, iPosChar + 1)

                        iPosChar = InStr(1, strLinea, ";")
                        .Importe = Trim(Mid(strLinea, 1, iPosChar - 1))
                        strLinea = Mid(strLinea, iPosChar + 1)

                        iPosChar = InStr(1, strLinea, ";")
                        .Comentario = Trim(Mid(strLinea, 1, iPosChar - 1))
                        strLinea = Mid(strLinea, iPosChar + 1)

                        iErrLong = 0
                        sDesErrLong = String.Empty

                        If Len(Trim(.Cuenta)) > 24 Or Len(Trim(.Cuenta)) = 0 Then
                            iErrLong = 1
                            sDesErrLong = "Error en longitud del campo Cuenta"                        
                        ElseIf Len(Trim(.Fecha_proceso)) > 8 Or Len(Trim(.Fecha_proceso)) = 0 Then
                            iErrLong = 3
                            sDesErrLong = "Error en longitud del campo Fecha de Vigencia"
                        ElseIf Len(Trim(.Periodo)) > 3 Or Len(Trim(.Periodo)) = 0 Then
                            iErrLong = 4
                            sDesErrLong = "Error en longitud del campo Numero de Cuotas"
                        ElseIf Len(Trim(.Importe)) > 15 Or Len(Trim(.Importe)) = 0 Then
                            iErrLong = 5
                            sDesErrLong = "Error en longitud del campo Monto"
                        ElseIf Len(Trim(.Comentario)) > 100 Or Len(Trim(.Comentario)) = 0 Then
                            iErrLong = 6
                            sDesErrLong = "Error en longitud del campo Observacion"
                        End If
                        If iErrLong = 0 Then
                        ListaRegistros.Add(item)
                        Else
                            hidMsg.Value = "Error al validar archivo : " + sDesErrLong + ", trama:" + Trim(.trama)
                            Return Nothing
                        End If
                    End With
                End If
            End While
            sr.Close()
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Lectura")))
            Return ListaRegistros

        Catch ex As Exception
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.Message.ToString(), "")))
            Utils.mensaje(Me, "Error al cargar el archivo.")

        End Try
        Return ListaRegistros

    End Function

    Protected Sub btnBuscarProceso_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscarProceso.Click

        Try
            hddAccion.Value = ""
            Me.PagerGridResultados.Visible = True
            Dim oProcesos As New clbcCreacionOCC()
            ListaProcesos = New List(Of clbeCreacionOCCCab)

            ' CType(Nothing, DateTime?)

            Dim tipoOCC As String = Me.ddlBTipoOCC.SelectedValue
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
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Inicio ObtenerProcesosOCCs")))

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Filtros - idProceso  :", Convert.ToString(idProceso))))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Filtros - tipoOCC  :", Convert.ToString(tipoOCC))))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Filtros - fechaDesde  :", Convert.ToString(fechaDesde))))
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Filtros - idProceso  :", Convert.ToString(FechaHasta))))
            ListaProcesos = oProcesos.ObtenerProcesosOCCs(idProceso, tipoOCC, fechaDesde, FechaHasta, codError, Mensaje)

            WebBase.SaveAudit("ConsultaCreacionOCCs", "Consultar procesos de creacion de OCCs") 'IDEA-141929 RU01

            If (codError = "0") Then

                p_LsResultados = ListaProcesos

                If ListaProcesos.Count > 0 Then
                    Me.btnExportar.Visible = True
                    Me.PagerGridResultados.Visible = True
                    Me.gvListaProcesosOCCs.DataSource = ListaProcesos
                    Me.gvListaProcesosOCCs.DataBind()
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin de la Consulta ObtenerProcesosOCCs. Se han encontrado resultados.")))
                    combos()

                Else
                    Me.PagerGridResultados.Visible = False
                    Me.gvListaProcesosOCCs.DataSource = Nothing
                    Me.gvListaProcesosOCCs.DataBind()
                    log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin de la Consulta ObtenerProcesosOCCs. No se han encontrado resultados.")))
                    combos()

                End If
            End If
        Catch ex As Exception

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.Message.ToString(), "")))
            Utils.mensaje(Me, "Error al cargar el archivo.")

        End Try
      
    End Sub


    Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridResultados.ChangePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGridResultados Then
            Call Me.PagerGridResultados.SourceData(Me.gvListaProcesosOCCs, p_LsResultados)
            combos()

        End If
    End Sub

    Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGridResultados.InicializePager
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is PagerGridResultados Then
            Call Me.PagerGridResultados.Inicialize(Me.gvListaProcesosOCCs, p_LsResultados)
            combos()

        End If
    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvListaProcesosOCCs.DataBound
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
        If sender Is gvListaProcesosOCCs Then
            Call Me.PagerGridResultados.DescriptionPager(Me.gvListaProcesosOCCs, p_LsResultados)
            combos()

        End If
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLimpiar.Click
        hddAccion.Value = ""
        Me.gvListaProcesosOCCs.DataSource = Nothing
        Me.gvListaProcesosOCCs.DataBind()
        Me.PagerGridResultados.Visible = False
        Me.ddlBTipoOCC.SelectedIndex = 0
        Me.txtFechaDesde.Text = ""
        Me.txtFechaHasta.Text = ""
        Me.btnExportar.Visible = False
        combos()
        ListaProcesos = Nothing
        p_LsResultados = Nothing
        Session("_#wfrmProcesoOCC") = Nothing
    End Sub

    Protected Sub btnExportar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportar.Click


        hddAccion.Value = ""
        If (Me.gvListaProcesosOCCs.Rows.Count <= 0) Then
            Utils.mensaje(Me, "No existe información para exportar.")
            Exit Sub
        End If

        Try
            ' EXPORTA A UN ARCHIVO EXCEL
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Se inicia la exportaciòn a excel de la lista de procesos de Ajustes."))
            Dim fecha As String
            fecha = Date.Now.ToString("ddMMyyyyhhmmss")
            Dim nombreArch As String = "Procesos_OCCs_" & fecha
            CadReporte = New StringBuilder
            CadReporte.Append(GenerarExcel())
            Exportar.Excel(Me, CadReporte.ToString, nombreArch)
            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - Fin Generación Excel")))
        Catch ex As Exception
            log.Info(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- " + " Error al tratar de exportar el archivo de Procesos. Mensaje: " + ex.Message))
        End Try
    End Sub

    Private Function GenerarExcel() As String


        Dim lResult As New StringBuilder
        Dim Lista As List(Of clbeCreacionOCCCab)
        Lista = p_LsResultados

        Try


            With lResult.Append("<TABLE>")
                .Append("<TR>")
                .Append("<TD>")
                .Append("</TD>")
                .Append("</TR>")

                .Append("<TR>")
                .Append("<TD colspan='6' style='width: 410px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 20px;font-weight: normal;color:#00086E;vertical-align: middle;text-align: left;text-decoration:none' >")
                .Append("REPORTE DE LISTADO DE PROCESOS DE CREACION DE OCCs")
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
                .Append("<TD style='width: 120px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none'>Tipo OCC</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Nombre de Archivo</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total de Registros</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total Registros OK</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Total Registros Errores</TD>")
                .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Estado</TD>")
                .Append("<TD style='width: 60px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Fecha Registro</TD>")
                .Append("<TD style='width: 130px;font-family: Verdana,Arial, Helvetica, sans-serif;font-size: 10px;font-weight: normal;color: #E8F8FF;vertical-align: middle;text-align: center;background-color: #00086E;text-decoration:none' >Usuario</TD>")
                .Append("</TR>")

                With Lista
                    For c As Integer = 0 To .Count - 1
                        lResult.Append("<tr>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).idproceso & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).tipo_occ & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).nombre_archivo & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).nro_registros & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).registrosOk & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).registrosError & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).estado & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).fechaProceso & "</td>")
                        lResult.Append("<td style='mso-number-format: \@' align=center>" & .Item(c).Usuario & "</td>")
                        lResult.Append("</tr>")
                    Next
                End With


                .Append("</TABLE>")
            End With

        Catch ex As Exception

            log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] - ", ex.Message.ToString(), "")))
            Utils.mensaje(Me, "Error al cargar el archivo.")

        End Try

        Return lResult.ToString
    End Function

End Class