Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Public Class wfrmArchivosCargadosxDia
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"

    Private StrCadenaLog4Net As String = String.Empty
    Private StrMensaje As String = String.Empty
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmImportaPagoPPV))
    Private Ls_Pagos As List(Of clbeCliente) = Nothing
    Private StrCadLog4Net As String = String.Empty
    Private Ls_Fechas As List(Of clbeFecha) = Nothing
    Private Ls_Entidades As List(Of clbeFecha) = Nothing

    Public Property P_ListadoBoqueo() As Object
        Get
            Return Session("ListaCalendarBloqueos")
        End Get
        Set(ByVal value As Object)
            Session("ListaCalendarBloqueos") = value
        End Set
    End Property

    Public Property P_ListadoEntidad() As Object
        Get
            Return Session("ListaEntidad")
        End Get
        Set(ByVal value As Object)
            Session("ListaEntidad") = value
        End Set
    End Property
#End Region

#Region "--- Eventos ---"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            Call Me.Inicializar()
        End If
    End Sub

    Private Sub evento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMeses.SelectedIndexChanged, ddlAnio.SelectedIndexChanged
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Dim _mes As String = ddlMeses.SelectedValue
        Dim _anho As String = ddlAnio.SelectedValue

        If Not IsNumeric(_mes) Then
            Return
        End If
        If Not IsNumeric(_anho) Then
            Return
        End If

        ConsultarBloqueadosCalendario()

        CalendarArchivos.VisibleDate = New DateTime(_anho, _mes, 1)
    End Sub

    Protected Sub Evento_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvEntidad.DataBound

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If sender Is gvEntidad Then
            'Call Me.PagerGrid.DescriptionPager(Me.gvEntidad, P_ListadoEntidad)
        End If

    End Sub

    'Protected Sub Evento_ChangePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.ChangePager

    '    If sender Is Nothing OrElse e Is Nothing Then
    '        Return
    '    End If

    'If sender Is PagerGrid Then
    '    Call Me.PagerGrid.SourceData(Me.gvEntidad, P_ListadoEntidad)
    'End If

    'End Sub

    'Protected Sub Evento_InicializePager(ByVal sender As Object, ByVal e As System.EventArgs) Handles PagerGrid.InicializePager

    '    If sender Is Nothing OrElse e Is Nothing Then
    '        Return
    '    End If

    'If sender Is PagerGrid Then
    '    Call Me.PagerGrid.Inicialize(Me.gvEntidad, P_ListadoEntidad)
    'End If

    'End Sub

    Protected Sub CalendarArchivos_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CalendarArchivos.SelectionChanged
        Dim dia As String
        Dim mes As String
        Dim anio As String

        dia = CalendarArchivos.SelectedDate.Day.ToString
        If dia.Length = 1 Then
            dia = "0" + dia
        End If
        mes = CalendarArchivos.SelectedDate.Month.ToString
        'PGF=> 28/02/2013 - Agregar el cero adelante para los meses de un digito
        If mes.Length = 1 Then
            mes = "0" + mes
        End If

        anio = CalendarArchivos.SelectedDate.Year.ToString

        Dim fecha As String = dia + "/" + mes + "/" + anio
        cargarGrillaEntidad(fecha)
    End Sub

    Private Sub CalendarArchivos_DayRender(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DayRenderEventArgs) Handles CalendarArchivos.DayRender
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If e.Day.IsOtherMonth Then
            e.Cell.Controls.Clear()
        Else
            Dim aDate As Date = e.Day.Date

            REM ---- Codigo 201020111  -------
            '----------- Stylo para dias sin archivos cargados de BD
            Dim dayBlue As New Style()
            dayBlue.ForeColor = System.Drawing.Color.Green
            dayBlue.Font.Bold = True

            '----------- Stylo para dias con archivos cargados de BD
            Dim dayRed As New Style()
            dayRed.ForeColor = System.Drawing.Color.Red
            dayRed.Font.Bold = True

            '----------- Pinta los dias Bloqueados que jala de BD
            Ls_Fechas = New List(Of clbeFecha)
            Ls_Fechas = P_ListadoBoqueo

            If Ls_Fechas.Count > 0 Then
                For Each fecha As clbeFecha In Ls_Fechas

                    'Dim fec As String = Convert.ToDateTime(e.Day.Date.Date).ToString("yyyyMMdd")
                    Dim fec As String = Convert.ToDateTime(e.Day.Date.Date).ToString("dd/MM/yyyy")
                    If fec.Equals(fecha.FechaId.Substring(0, 10)) Then
                        e.Cell.ApplyStyle(dayBlue)
                        'Else
                        '    e.Cell.ApplyStyle(dayRed)
                    End If
                Next fecha
            End If

        End If
    End Sub

#End Region

#Region "--- Metodos ---"

    Sub PagosxDia()
        Entidad.Clientes = New clbeCliente
        Negocio.EstadoCuenta = New clbcEstadoCuenta
        Ls_Pagos = New List(Of clbeCliente)

        Dim c_consulta As New Consultas
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("wfrmArchivosCargadosxDia", "ArchivosCargadosxDia")
        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Pagos = Negocio.EstadoCuenta.ExistenPagosCargados(Entidad.Clientes)

        If Ls_Pagos Is Nothing OrElse Ls_Pagos.Count = 0 Then
            noAjax.alert(Me, "Ocurrio un error al verificar si existen los pagos")
            Exit Sub
        End If

    End Sub

    Private Sub ListarAnio()

        ddlAnio.Items.Clear()

        Dim m_Item As ListItem

        m_Item = New ListItem
        m_Item.Value = Now.Year - 11
        m_Item.Text = Now.Year - 11

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 10
        m_Item.Text = Now.Year - 10

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 9
        m_Item.Text = Now.Year - 9

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 8
        m_Item.Text = Now.Year - 8

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 7
        m_Item.Text = Now.Year - 7

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 6
        m_Item.Text = Now.Year - 6

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 5
        m_Item.Text = Now.Year - 5

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 4
        m_Item.Text = Now.Year - 4

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 3
        m_Item.Text = Now.Year - 3

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 2
        m_Item.Text = Now.Year - 2

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year - 1
        m_Item.Text = Now.Year - 1

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year
        m_Item.Text = Now.Year

        ddlAnio.Items.Add(m_Item)

        m_Item = New ListItem
        m_Item.Value = Now.Year + 1
        m_Item.Text = Now.Year + 1

        ddlAnio.Items.Add(m_Item)

    End Sub

    Sub Inicializar()
        ListarAnio()

        'PGF=> 05/03/2013 - Se debe de cargar los combos con la fecha actual
        Dim cmes As String
        Dim canio As String

        cmes = DateTime.Today.Month.ToString().PadLeft(2, Convert.ToChar("0"))
        canio = DateTime.Today.Year.ToString()

        ddlMeses.SelectedValue = cmes
        ddlAnio.SelectedValue = canio
        ConsultarBloqueadosCalendario()
        'nhuaringa Cambio
        'divpager.Visible = False
    End Sub

    Private Sub ConsultarBloqueadosCalendario()

        Entidad.Fecha = New clbeFecha
        Negocio.Fecha = New clbcFecha

        Entidad.Fecha.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("wfrmArchivosCArgadosxDia", "")
        log.Info(Entidad.Fecha.cadenaLog4Net)
        Entidad.Fecha.YYYYMM = ddlAnio.SelectedItem.Text.ToString + ddlMeses.SelectedValue.ToString
        Ls_Fechas = Negocio.Fecha.ListadofechaArchivosxDia(Entidad.Fecha)
        If Entidad.Fecha.Respuesta <> 0 Then
            noAjax.alert(Me, "No se listaron correctamente las fechas con archivos")
        End If

        P_ListadoBoqueo = Ls_Fechas

    End Sub

    Sub CambiarMesCalendario()
        
        Dim _mes As String = ddlMeses.SelectedValue
        Dim _anio As String = ddlAnio.SelectedValue

        If Not IsNumeric(_mes) Then
            Return
        End If
        If Not IsNumeric(_anio) Then
            Return
        End If
        'CalendarArchivos.VisibleDate = New DateTime(_anio, _mes, 1)
        CalendarArchivos.VisibleDate = Convert.ToDateTime("20110501")
    End Sub

    Private Sub ListarEntidadxFecha(ByVal fechareal As String)

        Entidad.Fecha = New clbeFecha
        Negocio.Fecha = New clbcFecha

        Entidad.Fecha.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("wfrmArchivosCargadosxDia", "ListarEntidadxFecha")
        Entidad.Fecha.FechaId = fechareal
        log.Info(Entidad.Fecha.cadenaLog4Net)
        Ls_Entidades = Negocio.Fecha.ListarEntidadxFecha(Entidad.Fecha)
        SIOP.Utils.WebRegistrarAuditoria("gConstkeyListarArchivosxFecha", String.Concat("Consultar EntidadesxFechas : ", Entidad.Fecha.FechaId, " :: ", StrCadLog4Net))

        If Entidad.Fecha.Respuesta <> 0 Then
            noAjax.alert(Me, "No se listaron correctamente las entidades en la fecha elegida")
        End If
        'nhuaringa Cambio
        'If Ls_Entidades.Count > 0 Then
        '    divpager.Visible = True
        'Else
        '    divpager.Visible = False
        'End If

        P_ListadoEntidad = Ls_Entidades

    End Sub

    Sub cargarGrillaEntidad(ByVal fechareal As String)

        ListarEntidadxFecha(fechareal)

        gvEntidad.DataSource = P_ListadoEntidad
        gvEntidad.DataBind()

    End Sub

#End Region

End Class
