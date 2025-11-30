Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Imports System
Imports System.Web
Imports System.Web.SessionState
Imports System.Diagnostics.Contracts


Public Class Paginas_Financiamiento_wfrmBusquedaCliente
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(Paginas_Financiamiento_wfrmBusquedaCliente))
    Private Ls_Cliente As List(Of clbeCliente) = Nothing
    Private Ls_Clientex As List(Of clbeCliente) = Nothing
    Private Ls_Financiamiento As List(Of clbeFinanciamiento) = Nothing
    Dim StrCadParametros As String

#Region "Atributos"
    Private CodClienteID As String = String.Empty
#End Region

    Private Enum TipoFiltro
        Telefono = 0
        Cuenta = 1
        Nombres = 2
        RazonSocial = 3
        Dni = 4
        Idcliente = 5
    End Enum

    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("LOGIN") Is Nothing Then
            mensaje.Text = "<script language='javascript'>opener.location.href='" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'; window.close();</script>"
            Exit Sub
        Else
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

       
        If Not Page.IsPostBack Then
            '    Call Me.Consultar()
        Else
            Dim accion As String = hidAccion.Value
            hidAccion.Value = ""
            Select Case accion
                Case "A"
                    aceptar()
                Case "C"
                    Cerrar()
            End Select
        End If
        End If
       
        

    End Sub

    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select Case __EVENTTARGET
            Case "btnBuscar"
                Call Me.Buscar()
            Case "ddlTipo"
                Call Me.Filtrar()
        End Select

    End Sub

    Private Sub Buscar()
        Select Case ddlTipo.SelectedValue
            Case TipoFiltro.Telefono
                Buscar_Telefono(1, 0)
            Case TipoFiltro.Cuenta
                Buscar_Cuenta()
            Case TipoFiltro.Nombres
                Buscar_NombreCliente()
            Case TipoFiltro.RazonSocial
                Buscar_RazonSocial()
            Case TipoFiltro.Dni
                Buscar_DniCliente()
            Case TipoFiltro.Idcliente
                Buscar_IDCliente()
        End Select
    End Sub

    Private Sub CargarGrilla(ByVal Rpt As Object)

        gvClientes.DataSource = Rpt
        gvClientes.DataBind()

    End Sub

    Private Sub Filtrar()

        Select Case ddlTipo.SelectedValue
            Case TipoFiltro.Telefono
                txtBuscar.Width = 100
            Case TipoFiltro.Cuenta
                txtBuscar.Width = 200
            Case TipoFiltro.Nombres
                txtBuscar.Width = 300
            Case TipoFiltro.RazonSocial
                txtBuscar.Width = 300
            Case TipoFiltro.Dni
                txtBuscar.Width = 150
            Case TipoFiltro.Idcliente
                txtBuscar.Width = 150
        End Select

    End Sub

    Private Sub Buscar_NombreCliente()

        Entidad.Clientes = New clbeCliente
        Negocio.Clientes = New clbcCliente
        Ls_Cliente = New List(Of clbeCliente)

        Try

        
        Entidad.Clientes.flag = "1" '1=  Busqueda por Nombre de cliente
        Entidad.Clientes.nombres = Me.txtBuscar.Text
        Entidad.Clientes.apellidos = ""
        Entidad.Clientes.razonSocial = ""

        StrCadParametros = String.Concat("flag = ", Entidad.Clientes.flag, "Nombres=", Entidad.Clientes.nombres, "Apellidos=", Entidad.Clientes.apellidos, "razonSocial=", Entidad.Clientes.razonSocial)
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente", StrCadParametros)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Cliente = Negocio.Clientes.consultarNomxCliente(Entidad.Clientes)

        If Ls_Cliente.Count > 0 Then

            If Entidad.Clientes.respuesta <> 0 Then
                SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
            End If
        Else
            SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
        End If
            CargarGrilla(Ls_Cliente)

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
        End Try

    End Sub

    Private Sub Buscar_RazonSocial()

        Entidad.Clientes = New clbeCliente
        Negocio.Clientes = New clbcCliente
        Ls_Cliente = New List(Of clbeCliente)

        Entidad.Clientes.flag = "2" '2=  Busqueda por la Razon Social
        Entidad.Clientes.nombres = ""
        Entidad.Clientes.apellidos = ""
        Entidad.Clientes.razonSocial = Me.txtBuscar.Text

        Try

        StrCadParametros = String.Concat("flag = ", Entidad.Clientes.flag, "Nombres=", Entidad.Clientes.nombres, "Apellidos=", Entidad.Clientes.apellidos, "razonSocial=", Entidad.Clientes.razonSocial)
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente", StrCadParametros)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Cliente = Negocio.Clientes.consultarNomxCliente(Entidad.Clientes)

        If Ls_Cliente.Count > 0 Then

            If Entidad.Clientes.respuesta <> 0 Then
                SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
            End If
        Else
            SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
        End If
            CargarGrilla(Ls_Cliente)

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
        End Try

    End Sub

    Private Sub Buscar_DniCliente()

        Entidad.Clientes = New clbeCliente
        Negocio.Clientes = New clbcCliente
        Ls_Cliente = New List(Of clbeCliente)

        Entidad.Clientes.dniTitular = txtBuscar.Text
        StrCadParametros = String.Concat("Dni = ", Entidad.Clientes.dniTitular)
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente", StrCadParametros)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Cliente = Negocio.Clientes.consultardocIdentidadxCliente(Entidad.Clientes)

        If Ls_Cliente.Count > 0 Then

            If Entidad.Clientes.respuesta <> 0 Then
                SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
            End If
        Else
            SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
        End If
        CargarGrilla(Ls_Cliente)

    End Sub

    Private Sub Buscar_Telefono(ByRef Flag As Integer, ByRef CuentaCliente As String)
        Entidad.Clientes = New clbeCliente
        Negocio.Clientes = New clbcCliente
        Ls_Cliente = New List(Of clbeCliente)

        Try

        If Flag = 1 Then

                If txtBuscar.Text = "" Or Not IsNumeric(txtBuscar.Text) = True Then
                    SIOP.Utils.mensaje(Me, "Ingrese un número de Teléfono valido")
                    Exit Sub
                End If

            Entidad.Clientes.telefono = txtBuscar.Text
            StrCadParametros = String.Concat("Telefono = ", Entidad.Clientes.telefono)
        Else
            Entidad.Clientes.numeroCuenta = CuentaCliente
            StrCadParametros = String.Concat("CuentaCliente = ", Entidad.Clientes.numeroCuenta)
        End If

        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente", StrCadParametros)

        log.Info(Entidad.Clientes.cadenaLog4Net)
        Ls_Cliente = Negocio.Clientes.consultarDatosCliente(Entidad.Clientes)


        If Flag = 1 Then

                'If Ls_Cliente IsNot Nothing OrElse Ls_Cliente.Count > 0 Then
                If Entidad.Clientes.respuesta = 0 Then

                    If Ls_Cliente.Count > 0 Then
                        CargarGrilla(Ls_Cliente)
                    Else
                        CargarGrilla(Ls_Cliente)
                        SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                        Exit Sub
                    End If

                Else
                    If Entidad.Clientes.respuesta <> 0 Then
                        SIOP.Utils.mensaje(Me, Entidad.Clientes.mensaje)
                        CargarGrilla(Ls_Cliente)
                    Else
                        'IOP.Utils.mensaje(Me, "No se encuentra el teléfono buscado")
                        SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                        CargarGrilla(Ls_Cliente)
                    End If

                End If
            Else

                If Entidad.Clientes.respuesta = 0 Then

                    If Ls_Cliente.Count > 0 Then
                        CargarGrilla(Ls_Cliente)
                    Else
                        CargarGrilla(Ls_Cliente)
                        SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                        Exit Sub
                    End If

                Else
                    If Entidad.Clientes.respuesta <> 0 Then
                        SIOP.Utils.mensaje(Me, Entidad.Clientes.mensaje)
                        CargarGrilla(Ls_Cliente)
                    Else
                        'IOP.Utils.mensaje(Me, "No se encuentra el teléfono buscado")
                        SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                        CargarGrilla(Ls_Cliente)
                    End If

                End If

                End If

        Catch ex As Exception
            gvClientes.DataSource = Nothing
            gvClientes.DataBind()

            If Flag = 1 Then
                'SIOP.Utils.mensaje(Me, "Error en la busqueda de teléfono")
                SIOP.Utils.mensaje(Me, "Error en la busqueda de la cuenta")
            Else
                'SIOP.Utils.mensaje(Me, "Error en la busqueda de cliente")
                SIOP.Utils.mensaje(Me, "Error en la busqueda de la cuenta")
            End If
        End Try

    End Sub

    Private Sub Buscar_IDCliente()
        Entidad.Clientes = New clbeCliente
        Negocio.Clientes = New clbcCliente
        Ls_Cliente = New List(Of clbeCliente)

        Entidad.Financiamiento = New clbeFinanciamiento
        Negocio.Financiamiento = New clbcFinanciamiento
        Ls_Financiamiento = New List(Of clbeFinanciamiento)

        Try

        
        If IsNumeric(Me.txtBuscar.Text) = True Then
            Entidad.Financiamiento.CLI_ID = Me.txtBuscar.Text
        Else
            SIOP.Utils.mensaje(Me, "Ingrese un valor numérico")
            Exit Sub
        End If

        StrCadParametros = String.Concat("CodigoCliente = ", Entidad.Financiamiento.CLI_ID)
        Entidad.Financiamiento.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente", StrCadParametros)

        log.Info(Entidad.Financiamiento.cadenaLog4Net)
        Entidad.Financiamiento = Negocio.Financiamiento.consultarCuentaCliente(Entidad.Financiamiento)


        If Entidad.Financiamiento.CLI_CUE = "-1" Then
            SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
            Exit Sub
        End If

        If Entidad.Financiamiento.CLI_CUE = "" Then
            CargarGrilla(Ls_Cliente)
        Else
            If Entidad.Financiamiento.respuesta = 0 Then
                    Buscar_Telefono(2, Entidad.Financiamiento.CLI_CUE)
                    'Buscar_Telefono(2, Me.txtBuscar.Text)
                Else
                    SIOP.Utils.mensaje(Me, "Error al consultar la cuenta")
                    Exit Sub
            End If
            End If

        Catch ex As Exception
            SIOP.Utils.mensaje(Me, "Error al consultar la cuenta")
            Exit Sub
        End Try

    End Sub

    Private Sub Buscar_Cuenta()
        Entidad.Clientes = New clbeCliente
        Negocio.Clientes = New clbcCliente
        Ls_Cliente = New List(Of clbeCliente)
        Ls_Clientex = New List(Of clbeCliente)

        Entidad.Clientes.numeroCuenta = Trim(Me.txtBuscar.Text)

        StrCadParametros = String.Concat("CuentaCliente = ", Entidad.Clientes.codigoCuenta)
        Entidad.Clientes.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaDatosCliente", StrCadParametros)

        log.Info(Entidad.Clientes.cadenaLog4Net)

        Ls_Cliente = Negocio.Clientes.consultarDatosCliente(Entidad.Clientes)

        If IsNothing(Ls_Cliente) Then
            Ls_Cliente = Ls_Clientex
        End If

        If Entidad.Clientes.respuesta = 1 Then
            CargarGrilla(Ls_Cliente)
            SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
        Else
            If Entidad.Clientes.respuesta <> 0 Then
                CargarGrilla(Ls_Cliente)
                SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
            Else
                CargarGrilla(Ls_Cliente)
            End If

        End If
    End Sub

#Region "Metodos"
    Sub aceptar()
        Dim salida As String = ""
        Dim TotItem As Integer = 0
        Dim ItemSelecc As Integer = 0

        For Each Row As GridViewRow In gvClientes.Rows
            Dim RnbSeleccion As RadioButton = CType(Row.FindControl("rdnSelec"), RadioButton)
            If RnbSeleccion.Checked = True Then
                ItemSelecc = 1
                Exit For
            End If
        Next

        If ItemSelecc = 0 Then
            SIOP.Utils.mensaje(Me, "No ha selecciona cuenta")
            GoTo Terminar
        End If

        For Each Row As GridViewRow In gvClientes.Rows
            Dim RnbSeleccion As RadioButton = CType(Row.FindControl("rdnSelec"), RadioButton)
            Dim lblNumeroCuenta As Label = CType(Row.FindControl("numeroCuenta"), Label)

            If RnbSeleccion.Checked = True Then
                Session("NumeroCuenta") = lblNumeroCuenta.Text
                TotItem = TotItem + 1
            End If

            If TotItem > 1 Then
                SIOP.Utils.mensaje(Me, "Sólo puede realizar una selección")
                GoTo salir
            End If
        Next
        hidAccion.Value = "OK_CLOSE"
        Cerrar()
        GoTo Terminar

salir:
        Session("NumeroCuenta") = Nothing
        For Each Row As GridViewRow In gvClientes.Rows
            Dim RnbSeleccion As RadioButton = CType(Row.FindControl("rdnSelec"), RadioButton)
            If RnbSeleccion.Checked = True Then
                RnbSeleccion.Checked = False
            End If
        Next
Terminar:

    End Sub

    Private Sub Cerrar()
        Cache.Remove("form1")

        upnlCliente.Dispose()
        Panel1.Dispose()
        upnlBotonera.Dispose()
        prsProcesando.Dispose()
        sm.Dispose()



        Dim ls_Script As New System.Text.StringBuilder(100)
        ls_Script.Append("<script language='javascript'>")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("window.opener.__doPostBack('wfrmBusquedaCliente','')")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("window.close();")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("</script>")
        Response.Write(ls_Script.ToString)
        Response.End()
    End Sub

#End Region

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click
        If txtBuscar.Text = "" Then
            SIOP.Utils.mensaje(Me, "Ingrese valor a buscar")
        Else
            Call Me.Buscar()
        End If

    End Sub


    Private Sub gvClientes_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvClientes.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim lblOpcion As Label = CType(e.Row.FindControl("Status"), Label)
            Dim rdnSelec As RadioButton = CType(e.Row.FindControl("rdnSelec"), RadioButton)

            rdnSelec.Attributes.Add("onclick", "return Seleccion(event);")

            If lblOpcion.Text = "d" Then
                lblOpcion.Text = "Desactivo"
            End If

            If lblOpcion.Text = "a" Then
                lblOpcion.Text = "Activo"
            End If





        End If

    End Sub

    Protected Sub ddlTipo_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlTipo.SelectedIndexChanged
        Filtrar()
    End Sub

    Private Sub Page_PreLoad(sender As Object, e As System.EventArgs) Handles Me.PreLoad

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then Return
        SIOP.Utils.LimpiarSessionesLocales()

    End Sub

    'Protected Sub rdnSelec_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
    '    For i = 1 To gvClientes.Rows.Count


    '    Next

    'End Sub
End Class