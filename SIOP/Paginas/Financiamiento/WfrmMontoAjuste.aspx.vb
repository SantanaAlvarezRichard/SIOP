Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports log4net

Imports System
Imports System.Web
Imports System.Web.SessionState
Imports System.Diagnostics.Contracts

Public Class WfrmMontoAjuste
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(Paginas_Financiamiento_wfrmBusquedaCliente))
    Private Ls_MontoAjuste As List(Of clbeMontoAjuste) = Nothing
    Dim StrCadParametros As String
    Public MatrizCopia(240, 12) As String '50=filas, 12=columnas
    Public numTotCopia As Decimal


    Private Property PropListaMontoAjuste() As Object
        Get
            Return Session("_$wListaMontoAjuste")
        End Get
        Set(ByVal value As Object)
            Session("_$wListaMontoAjuste") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        Dim strCuentaCliente As String = Session("CuentaCliente")
        Dim intIdFinanciamiento As Int32 = Session("IdFinanciamiento")
        TxtCuenta.Value = Trim(Session("_Cuenta"))
        TxtNombre.Value = Trim(Session("_Nombre"))

        If intIdFinanciamiento <> 0 Then
            hidModifica.Value = 1 'Proceso de modificación
        Else
            hidModifica.Value = 0 'Proceso de Nuevo
        End If

        Dim accion As String = hidAccion.Value

        Select Case accion
            Case ""
                If intIdFinanciamiento <> 0 Then
                    'Trae datos desde siop para su Modificación
                    BusquedaMonteAjuste(intIdFinanciamiento)
                Else
                    'Nuevo trae datos de BSCS
                    ConsultaMontoAjuste(strCuentaCliente)
                End If

                If Session("ESTADOMEMORIA") = "A" Then
                    Call DescarDatosMatriz()
                End If
                CopiaMatrizOriginal()
            Case "A"
                If ValidarMontoAjuste() = True Then
                    CalcularMontoFinal()
                    Cerrar()
                Else
                    CalcularMontoAjuste()
                    Exit Sub
                    Me.gvMontoAjuste.Focus()
                End If


            Case "C"
                Call Me.RecargaPagina()

            Case "S"
                'CopiaMatrizOriginal()
                If Session("ESTADOMEMORIA") = "A" Then
                    Session("MontoAjuste") = Session("MontoAjusteOriginal")
                    Session("MatrizCuotas") = Session("MatrizCuotasOriginal")
                Else
                    Session("MontoAjuste") = "0.00"
                End If
                Cerrar()
        End Select

    End Sub


    Private Sub RecargaPagina()

        Dim __EVENTTARGET As String = My.Request.Params("__EVENTTARGET")

        If String.IsNullOrEmpty(__EVENTTARGET) Then
            Return
        End If

        Select __EVENTTARGET
            Case "wCalculoMontoAjuste"
                If hidModifica.Value = 1 Then
                    hidModEstado.Value = 1 'Se modifico
                Else
                    hidModEstado.Value = 0 'nose modifica
                End If

                'If ValidarMontoAjuste(Me.hidValor.Value) = True Then
                If ValidarMontoAjuste() = True Then
                    Call CalcularMontoAjuste()
                Else

                    Exit Sub
                    Me.gvMontoAjuste.Focus()
                End If

            Case "wfrmMontoAjuste"
                'Session("_$FlagModificacion") = Nothing
        End Select

    End Sub


#Region "Metodos"

    Private Sub ConsultaMontoAjuste(ByRef strCuentaCliente As String) 'Consulta monto de ajuste en BSCS
        Try
            Dim clbeMontoAjuste = New clbeMontoAjuste
            Dim clbcMontoAjuste = New clbcMontoAjuste

            Ls_MontoAjuste = New List(Of clbeMontoAjuste)
            Ls_MontoAjuste = Me.PropListaMontoAjuste

            clbeMontoAjuste.AJUSC_CUENTA = strCuentaCliente

            StrCadParametros = String.Concat("Cuenta = ", clbeMontoAjuste.AJUSC_CUENTA)
            clbeMontoAjuste.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("ConsultaMontoAjuste", StrCadParametros)

            log.Info(clbeMontoAjuste.cadenaLog4Net)
            Ls_MontoAjuste = clbcMontoAjuste.consultarMontoAjuste(clbeMontoAjuste)

            If Ls_MontoAjuste.Count > 0 Then
                Me.btnAceptar.Disabled = True
                If clbeMontoAjuste.respuesta <> 0 Then
                    SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                    'Else
                    '    CargarGrilla(Ls_Cliente)
                End If
            Else
                Me.btnAceptar.Disabled = True
                SIOP.Utils.mensaje(Me, "No se encuentra los Montos de ajuste")
            End If
            CargarGrilla(Ls_MontoAjuste)
        Catch ex As Exception
            CargarGrilla(Nothing)
            SIOP.Utils.mensaje(Me, "No se encuentra los Montos de ajuste")
        End Try
    End Sub

    Private Sub CargarGrilla(ByVal Rpt As Object)
        gvMontoAjuste.DataSource = Rpt
        gvMontoAjuste.DataBind()
    End Sub

#End Region

    Private Sub gvMontoAjuste_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMontoAjuste.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim txtAjuste As TextBox = CType(e.Row.FindControl("TxtAjuste"), TextBox)
            Dim lblAjuste2 As Label = CType(e.Row.FindControl("lblAjuste2"), Label)
            Dim AjusteOriginal As Label = CType(e.Row.FindControl("AjusteOriginal"), Label)

            txtAjuste.Attributes.Add("onKeyUp", "return calculo(event);")

            Dim lblStatus As Label = CType(e.Row.FindControl("Status"), Label)


            If lblStatus.Text = "1" Then
                btnAceptar.Disabled = True
            Else
                btnAceptar.Disabled = False
            End If

            Dim lblPendiente As Label = CType(e.Row.FindControl("lblPendiente"), Label)
            Dim lblDisputa As Label = CType(e.Row.FindControl("lblDisputa"), Label)

            If Session("IdFinanciamiento") <> 0 Then
                'Muestra los ajuste grabados y para modificar desde siop
                txtAjuste.Text = txtAjuste.Text
                lblAjuste2.Text = txtAjuste.Text
                AjusteOriginal.Text = AjusteOriginal.Text
            Else
                'Muestra informacion desde BSCS  
                txtAjuste.Text = CDec(lblPendiente.Text) - CDec(lblDisputa.Text)
                lblAjuste2.Text = CDec(lblPendiente.Text) - CDec(lblDisputa.Text)
                AjusteOriginal.Text = CDec(lblPendiente.Text) - CDec(lblDisputa.Text)

            End If



            If lblStatus.Text = "4" Or lblStatus.Text = "" Then
                lblStatus.Text = "PENDIENTE"
                txtAjuste.Enabled = True
            End If

            If lblStatus.Text = "1" Then
                lblStatus.Text = "OK"
                txtAjuste.Enabled = False
            End If


            If lblStatus.Text = "2" Then
                lblStatus.Text = "ERROR"
                txtAjuste.Enabled = True
            End If


            If txtAjuste.Text = "" Then
                txtAjuste.Text = 0
            End If

            If LblTotal.Value = "" Then
                LblTotal.Value = 0
            End If

            LblTotal.Value = CDec(LblTotal.Value) + CDec(txtAjuste.Text)

        End If
    End Sub


    Private Sub Cerrar()
        Limpiar()
        Dim ls_Script As New System.Text.StringBuilder(100)
        ls_Script.Append("<script language='javascript'>")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("window.opener.__doPostBack('wfrmMontoAjuste','')")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("window.close();")
        ls_Script.Append(Environment.NewLine)
        ls_Script.Append("</script>")
        Response.Write(ls_Script.ToString)
        Response.End()
    End Sub


    Private Sub CalcularMontoAjuste()
        Dim _txtAjuste As TextBox
        Dim numTot As Decimal
        Dim contador As Integer = 0
        For Each Row As GridViewRow In Me.gvMontoAjuste.Rows
            _txtAjuste = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("TxtAjuste"), System.Web.UI.WebControls.TextBox)
            numTot = numTot + CDec(_txtAjuste.Text)
            contador = contador + 1
        Next
        Session("ESTADOMEMORIA") = "A" 'memoria activa por que se esta modificando un monto
        LblTotal.Value = numTot
    End Sub

    Function ValidarMontoAjuste() As Boolean
        Dim _txtAjuste As TextBox
        Dim AjusteOriginal As Label
        Dim contador As Integer = 0
        Dim Resultado As Boolean

        Resultado = True

        For Each Row As GridViewRow In Me.gvMontoAjuste.Rows
            _txtAjuste = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("TxtAjuste"), System.Web.UI.WebControls.TextBox)
            AjusteOriginal = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("AjusteOriginal"), System.Web.UI.WebControls.Label)



            If Not IsNumeric(_txtAjuste.Text) = True Or _txtAjuste.Text = "" Or IsDBNull(_txtAjuste.Text) = True Then
                SIOP.Utils.mensaje(Me, "Ingrese valores Numéricos")
                _txtAjuste.Text = "0.00"

                Resultado = False
            End If

            If CDec(Trim(_txtAjuste.Text)) > CDec(Trim(AjusteOriginal.Text)) Then
                SIOP.Utils.mensaje(Me, "Monto de ajuste no puede ser mayor al monto actual")
                _txtAjuste.Text = AjusteOriginal.Text
                _txtAjuste.Focus()
                Resultado = False
            End If
            contador = contador + 1
        Next
        Return Resultado

    End Function

    Private Sub BusquedaMonteAjuste(ByRef intIdFinanciamiento As Int32) 'Para modificacionde clientes de siop

        Try
            Dim clbeMontoAjuste = New clbeMontoAjuste
            Dim clbcMontoAjuste = New clbcMontoAjuste

            Ls_MontoAjuste = New List(Of clbeMontoAjuste)
            Ls_MontoAjuste = Me.PropListaMontoAjuste

            clbeMontoAjuste.AJUSN_ID_FINAN = intIdFinanciamiento


            StrCadParametros = String.Concat("AJUSN_ID_FINAN = ", clbeMontoAjuste.AJUSN_ID_FINAN)
            clbeMontoAjuste.cadenaLog4Net = SIOP.Utils.RetornarCadenaLog4Net("BusquedaMonteAjuste", StrCadParametros)

            log.Info(clbeMontoAjuste.cadenaLog4Net)
            'Ls_MontoAjuste = clbcMontoAjuste.consultarMontoAjuste(clbeMontoAjuste)
            Ls_MontoAjuste = clbcMontoAjuste.BusquedaMontoAjuste(clbeMontoAjuste)

            If Ls_MontoAjuste.Count > 0 Then
                Me.btnAceptar.Disabled = True
                If clbeMontoAjuste.respuesta <> 0 Then
                    SIOP.Utils.mensaje(Me, "No se encuentra la cuenta buscada")
                End If
            Else
                Me.btnAceptar.Disabled = True
                SIOP.Utils.mensaje(Me, "No se encuentra los Montos de ajuste")
            End If

            CargarGrilla(Ls_MontoAjuste)
        Catch ex As Exception
            CargarGrilla(Nothing)
            SIOP.Utils.mensaje(Me, "No se encuentra los Montos de ajuste")
        End Try

    End Sub

    Private Sub CalcularMontoFinal()
        Dim _txtAjuste As TextBox
        Dim _lblAjuste2 As Label
        Dim _lblPendiente As Label
        Dim _lblReclamo As Label
        Dim _lblStatus As Label

        Dim numTot As Decimal
        Dim contador As Integer = 0
        Dim valor As String = ""

        Dim Matriz(240, 12) As String
        ReDim Matriz(240, 12)

        For Each Row As GridViewRow In Me.gvMontoAjuste.Rows
            _txtAjuste = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("TxtAjuste"), System.Web.UI.WebControls.TextBox)
            _lblAjuste2 = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("lblAjuste2"), System.Web.UI.WebControls.Label)

            _lblPendiente = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("lblPendiente"), System.Web.UI.WebControls.Label)
            _lblReclamo = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("lblDisputa"), System.Web.UI.WebControls.Label)
            _lblStatus = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("Status"), System.Web.UI.WebControls.Label)
            numTot = numTot + CDec(_txtAjuste.Text)
            contador = contador + 1

            For i = 0 To 11

                Select Case i
                    Case 5
                        Matriz(contador - 1, i) = Trim(_lblPendiente.Text)
                    Case 6
                        Matriz(contador - 1, i) = Trim(_lblReclamo.Text)
                    Case 7
                        Matriz(contador - 1, i) = CDec(_txtAjuste.Text) ' CDec(_lblPendiente.Text) - CDec(_lblReclamo.Text)
                    Case 9
                        Matriz(contador - 1, i) = Trim(_lblStatus.Text)
                    Case 10
                        Matriz(contador - 1, i) = CDec(_lblAjuste2.Text)
                    Case 11

                        If Session("IdFinanciamiento") <> 0 Then
                            If _txtAjuste.Text <> _lblAjuste2.Text Then
                                Matriz(contador - 1, i) = "M"
                            Else
                                Matriz(contador - 1, i) = ""
                            End If
                        Else
                            Matriz(contador - 1, i) = ""
                        End If

                    Case Else
                        Matriz(contador - 1, i) = Trim(Me.gvMontoAjuste.Rows(contador - 1).Cells(i).Text)
                End Select
                valor = Matriz(contador - 1, i)
            Next

        Next

        Session("ESTADOMEMORIA") = "A" 'memoria activa por que se esta modificando un monto
        Session("MontoAjuste") = Format(numTot, "###.00")
        Session("MatrizCuotas") = Matriz
        'LblTotalv.Text = numTot
        LblTotal.Value = Format(numTot, "###.00")

    End Sub

    Private Sub CopiaMatrizOriginal()
        Dim _txtAjuste As TextBox
        Dim _lblAjuste2 As Label
        Dim _lblPendiente As Label
        Dim _lblReclamo As Label
        Dim _lblStatus As Label

        Dim numTot As Decimal
        Dim contador As Integer = 0
        Dim valor As String = ""

        ReDim MatrizCopia(240, 12)

        For Each Row As GridViewRow In Me.gvMontoAjuste.Rows
            _txtAjuste = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("TxtAjuste"), System.Web.UI.WebControls.TextBox)
            _lblAjuste2 = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("lblAjuste2"), System.Web.UI.WebControls.Label)

            _lblPendiente = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("lblPendiente"), System.Web.UI.WebControls.Label)
            _lblReclamo = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("lblDisputa"), System.Web.UI.WebControls.Label)
            _lblStatus = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("Status"), System.Web.UI.WebControls.Label)
            numTot = numTot + CDec(_txtAjuste.Text)
            contador = contador + 1

            For i = 0 To 11
                'For i = 0 To 49

                Select Case i
                    Case 5
                        MatrizCopia(contador - 1, i) = Trim(_lblPendiente.Text)
                    Case 6
                        MatrizCopia(contador - 1, i) = Trim(_lblReclamo.Text)
                    Case 7
                        MatrizCopia(contador - 1, i) = CDec(_txtAjuste.Text) ' CDec(_lblPendiente.Text) - CDec(_lblReclamo.Text)
                    Case 9
                        MatrizCopia(contador - 1, i) = Trim(_lblStatus.Text)
                    Case 10
                        MatrizCopia(contador - 1, i) = CDec(_lblAjuste2.Text)
                    Case 11

                        'If Session("IdFinanciamiento") <> 0 Then
                        If _txtAjuste.Text <> _lblAjuste2.Text Then
                            MatrizCopia(contador - 1, i) = "M"
                        Else
                            MatrizCopia(contador - 1, i) = ""
                        End If
                        'Else
                        'Matriz(contador - 1, i) = ""
                        'End If

                    Case Else
                        MatrizCopia(contador - 1, i) = Trim(Me.gvMontoAjuste.Rows(contador - 1).Cells(i).Text)
                End Select
                valor = MatrizCopia(contador - 1, i)
            Next

        Next
        numTotCopia = numTot
        Session("MontoAjusteOriginal") = numTot
        Session("MatrizCuotasOriginal") = MatrizCopia

    End Sub

    Private Sub DescarDatosMatriz()
        Dim _txtAjuste As TextBox
        Dim numTot As Decimal
        Dim contador As Integer = 0

        Dim Matriz(240, 12) As String '50=filas, 12=columnas
        ReDim Matriz(240, 12)

        Matriz = Session("MatrizMemoria")

        For Each Row As GridViewRow In Me.gvMontoAjuste.Rows
            _txtAjuste = TryCast(Me.gvMontoAjuste.Rows(contador).FindControl("TxtAjuste"), System.Web.UI.WebControls.TextBox)
            _txtAjuste.Text = Format(CDec(Matriz(contador, 7)), "###.00")
            numTot = numTot + CDec(_txtAjuste.Text)
            'Me.gvMontoAjuste.Rows(contador).Cells(7).Text = Matriz(contador, 7)
            contador = contador + 1
        Next

        LblTotal.Value = Format(numTot, "###.00")

    End Sub

    Private Sub Limpiar()
        Session("CuentaCliente") = Nothing
        Session("_Cuenta") = Nothing
        Session("_Nombre") = Nothing
        hidModifica.Value = Nothing
        hidAccion.Value = Nothing
        hidModEstado = Nothing
    End Sub

    Private Sub WfrmMontoAjuste_PreLoad(sender As Object, e As System.EventArgs) Handles Me.PreLoad
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then Return
        'SIOP.Utils.LimpiarSessionesLocales()
    End Sub
End Class