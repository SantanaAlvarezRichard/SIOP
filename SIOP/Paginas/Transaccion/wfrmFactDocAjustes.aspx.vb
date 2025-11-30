Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios
Imports System.Web.HttpPostedFile
Imports System
Imports System.IO
Imports System.Text
Imports System.Data
Imports System.Collections.Generic
Imports System.Web.UI.HtmlControls
Imports System.Web.UI.WebControls
Imports log4net

Public Class wfrmFactDocAjustes
    Inherits System.Web.UI.Page

#Region "--- Atributos ---"
    Private ls_Ajuste As List(Of clbeAjusteMasivo) = Nothing
    Private Fila As Int32 = 0
    Private MsgScript As String = String.Empty
    Private iNumReg As Integer
    Private iPosChar As Integer
    Private iErrLong As Integer
    Private sDesErrLong As String
    Private iCodCli As Long
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmFactDocAjustes))
#End Region

#Region "--- Eventos ---"

    Protected Sub Evento_PreLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreLoad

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
    Protected Sub Evento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        If Not IsPostBack Then
            Call Me.Inicializar()
        End If

    End Sub
    Protected Sub Evento_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuscar.Click

        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        Call Me.Limpiargrila()
        Dim tip As String
        tip = ddlTipoArchivo.SelectedValue
        If ValidarFormulario() Then
            CargarAjusteMasivo(tip)
        End If

    End Sub

#End Region

#Region "--- Metodos ---"

    Private Sub limpiarEntidadAjusteMasivo()
        Entidad.AjusteMasivo = New clbeAjusteMasivo
        Entidad.AjusteMasivo.Cadena = ""
        Entidad.AjusteMasivo.CodProd = ""
        Entidad.AjusteMasivo.Usuario = ""
        Entidad.AjusteMasivo.MsgError = ""
        Entidad.AjusteMasivo.respuesta = 88
    End Sub
    Private Sub Limpiargrila()
        gvAjusteMasivo.DataSource = Nothing
        gvAjusteMasivo.DataBind()
    End Sub
    Private Sub CargarAjusteMasivo(ByVal tip As String)

        If File.PostedFile.ContentLength > 0 Then
            ls_Ajuste = New List(Of clbeAjusteMasivo)
            Entidad.AjusteMasivo = New clbeAjusteMasivo
            Negocio.AjusteMasivo = New clbcAjusteMasivo
            Dim cont As Integer = 0
            Try
                Dim str As System.IO.Stream = File.PostedFile.InputStream
                Dim fileReader As System.IO.StreamReader = New IO.StreamReader(str)
                Dim line As String
                Dim flg As Boolean = False
                Do
                    line = fileReader.ReadLine()
                    If Not (line Is Nothing) Then
                        Dim Cad = ""
                        Cad = line.Trim()
                        limpiarEntidadAjusteMasivo()
                        CargarValidarAjusteMasivo(tip, Cad)
                        Entidad.AjusteMasivo.Cadena = Cad
                        If Entidad.AjusteMasivo.respuesta <> 0 Then
                            cont = cont + 1
                        End If
                        ls_Ajuste.Add(Entidad.AjusteMasivo)
                        Dim lineTamanio = line.Length
                    End If
                Loop Until line Is Nothing
                If tip = "C" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionInsertarCuotas", "Insertar SAP Cuotas")
                ElseIf tip = "NC" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionInsertarNotasCredito", "Insertar SAP Notas de Credito")
                ElseIf tip = "AC" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionInsertarAnulCuotas", "Insertar SAP Anulacion de Cuotas")
                ElseIf tip = "AM" Then
                    SIOP.Utils.WebRegistrarAuditoria("gConstkeyTransaccionInsertarAjusMasivo", "Insertar SAP Ajuste Masivo")
                End If
                Session("ls_AjusteMasivo") = ls_Ajuste
                gvAjusteMasivo.DataSource = ls_Ajuste
                gvAjusteMasivo.DataBind()
                If cont = 0 Then
                    MsgScript = String.Format("alert('{0}');", "Se ingreso correctamente")
                    ScriptManager.RegisterStartupScript(Me, GetType(Page), "alertaerror", MsgScript, True)
                Else
                    MsgScript = String.Format("alert('{0}');", "Algunos registros no se cargaron correctamente")
                    ScriptManager.RegisterStartupScript(Me, GetType(Page), "alertaerror", MsgScript, True)
                End If

            Catch ex As Exception
                log.Error(SIOP.Utils.RetornarCadenaLog4Net("CargarAjusteMasivo", ex.Message.ToString))
                Limpiargrila()
                Console.WriteLine("The file could not be read:")
                Console.WriteLine(ex.Message)
            End Try

        End If
    End Sub
    Private Sub CargarValidarAjusteMasivo(ByVal Tip As String, ByVal cad As String)

        Dim StrCadenaLog4Net As String = String.Empty

        Entidad.AjusteMasivo.Cadena = cad
        Entidad.AjusteMasivo.Usuario = Session("LOGIN")
        StrCadenaLog4Net = String.Concat("Cadena = ", Entidad.AjusteMasivo.Cadena, ", Usuario = ", Entidad.AjusteMasivo.Usuario)

        If Tip = "C" Then
            Entidad.AjusteMasivo.cadenaLog4Net = Utils.RetornarCadenaLog4Net("AjusteMasivo_Cuota", StrCadenaLog4Net)
            Entidad.AjusteMasivo = Negocio.AjusteMasivo.ingresarAjusteMasivoxCuota(Entidad.AjusteMasivo)
        ElseIf Tip = "NC" Then
            Entidad.AjusteMasivo.cadenaLog4Net = Utils.RetornarCadenaLog4Net("AjusteMasivo_NotaCredito", StrCadenaLog4Net)
            Entidad.AjusteMasivo = Negocio.AjusteMasivo.ingresarAjusteMasivoxNotaCredito(Entidad.AjusteMasivo)
        ElseIf Tip = "AC" Then
            Entidad.AjusteMasivo.cadenaLog4Net = Utils.RetornarCadenaLog4Net("AjusteMasivo_AnulacionCuota", StrCadenaLog4Net)
            Entidad.AjusteMasivo = Negocio.AjusteMasivo.ingresarAjusteMasivoxAnulacionCuota(Entidad.AjusteMasivo)
        ElseIf Tip = "AM" Then
            Entidad.AjusteMasivo.cadenaLog4Net = Utils.RetornarCadenaLog4Net("AjusteMasivo_AjusteMasivo", StrCadenaLog4Net)
            Entidad.AjusteMasivo.CodProd = "AJU"
            BorrarRechazos()
            Entidad.AjusteMasivo.Correlativo = 0
            If DatosArchivoAjusteMasivo(cad) = 0 Then 'si devuelve 0 errores entonces
                If ObtenerCodClixCuenta(Entidad.AjusteMasivo.sCuenta) <> 0 Then ' si devuelve un resultado deiferente de 0 (si existe cliente)
                    If obtenerCodDocxCodCliyValTipo(Entidad.AjusteMasivo.CodCli, Entidad.AjusteMasivo.ValTipo, Entidad.AjusteMasivo.Tipo) > 0 Then
                        If InsertarAjusteMasivo(Entidad.AjusteMasivo.CodCli, _
                                             Entidad.AjusteMasivo.FecRegis, _
                                             Entidad.AjusteMasivo.NroRef, _
                                             Entidad.AjusteMasivo.Comentar, _
                                             Entidad.AjusteMasivo.CtaCtble, _
                                             Entidad.AjusteMasivo.NumDoc, _
                                             Entidad.AjusteMasivo.Cantidad) <= 0 Then 'si hay algun error
                            LlenarMsgError()
                            Entidad.AjusteMasivo.CodProd = "AJU"
                            InsertarRechazo()
                            Entidad.AjusteMasivo.MsgError = Entidad.AjusteMasivo.msgRechazo
                        Else
                            'incrementa en 1 numace
                        End If
                    Else
                        Entidad.AjusteMasivo.msgRechazo = "Factura No Existe"
                        Entidad.AjusteMasivo.CodProd = "AJU"
                        InsertarRechazo()
                        Entidad.AjusteMasivo.MsgError = Entidad.AjusteMasivo.msgRechazo
                    End If
                Else
                    Entidad.AjusteMasivo.msgRechazo = "Factura No Existe"
                    Entidad.AjusteMasivo.CodProd = "AJU"
                    InsertarRechazo()
                    Entidad.AjusteMasivo.MsgError = Entidad.AjusteMasivo.msgRechazo
                End If
            Else
                Entidad.AjusteMasivo.msgRechazo = sDesErrLong
                InsertarRechazo()
                Entidad.AjusteMasivo.MsgError = Entidad.AjusteMasivo.msgRechazo
            End If
        End If



    End Sub
    Private Sub BorrarRechazos()
        Negocio.AjusteMasivo.delete_rechazos(Entidad.AjusteMasivo)
    End Sub
    Private Sub LlenarMsgError()
        Select Case Entidad.AjusteMasivo.respuesta
            Case -6 'Cliente No Existe
                Entidad.AjusteMasivo.msgRechazo = "Cliente No Existe"
            Case -5 'Factura No Existe
                Entidad.AjusteMasivo.msgRechazo = "Factura No Existe"
            Case -4 'Factura Sin Saldo a Pagar
                Entidad.AjusteMasivo.msgRechazo = "Factura Sin Saldo a Pagar"
            Case -3 'Ajuste Negativo no se puede aplicar a una factura menor o igual a 0
                Entidad.AjusteMasivo.msgRechazo = "Ajuste Negativo no se puede aplicar a una factura menor o igual a 0"
            Case -2 'Ajuste Positivo no se puede aplicar a una factura mayor o igual a 0
                Entidad.AjusteMasivo.msgRechazo = "Ajuste Positivo no se puede aplicar a una factura mayor o igual a 0"
            Case -1 'Monto a pagar no puede ser 0
                Entidad.AjusteMasivo.msgRechazo = "Monto a pagar no puede ser 0"
            Case -99 'Error Oracle
                Entidad.AjusteMasivo.msgRechazo = "Error Oracle"
            Case -9 'No se pudo ejecutar el procedimiento de ajustes
                Entidad.AjusteMasivo.msgRechazo = "No se pudo ejecutar el procedimiento de ajustes"
            Case -10 'Ajuste tiene mas de 2 decimales
                Entidad.AjusteMasivo.msgRechazo = "Ajuste tiene mas de 2 decimales"
        End Select
    End Sub
    Private Sub InsertarRechazo()
        Entidad.AjusteMasivo.Correlativo = Entidad.AjusteMasivo.Correlativo + 1
        Negocio.AjusteMasivo.insert_rechazos(Entidad.AjusteMasivo)
    End Sub
    Private Sub Inicializar()
        SIOPconfig.SiopListItem(Claro.SIOP.Common.Comunes.SiopConfig.TipoArchivo, ddlTipoArchivo)
    End Sub

#End Region

#Region "--- Funciones ---"

    Private Function InsertarAjusteMasivo(ByVal CodCli As Integer, _
                              ByVal fecReg As String, _
                              ByVal NroRefer As String, _
                              ByVal Comentar As String, _
                              ByVal CtaCtble As String, _
                              ByVal numDoc As Integer, _
                              ByVal Cantidad As String) As Integer

        Entidad.AjusteMasivo.CodCli = CodCli
        Entidad.AjusteMasivo.FecRegis = fecReg
        Entidad.AjusteMasivo.NroRef = NroRefer
        Entidad.AjusteMasivo.Comentar = Comentar
        Entidad.AjusteMasivo.CtaCtble = CtaCtble
        Entidad.AjusteMasivo.NumDoc = numDoc
        Entidad.AjusteMasivo.Cantidad = Cantidad

        Entidad.AjusteMasivo.respuesta = Negocio.AjusteMasivo.insert_ajuste(Entidad.AjusteMasivo).respuesta

        Return Entidad.AjusteMasivo.respuesta
    End Function
    Private Function obtenerCodDocxCodCliyValTipo(ByVal codCli As Integer, ByVal ValTipo As String, ByVal Tipo As String)
        Entidad.AjusteMasivo.CodCli = codCli
        Entidad.AjusteMasivo.ValTipo = ValTipo
        Dim coddoc As Integer
        If Tipo = "R" Then
            Entidad.AjusteMasivo.NumDoc = Negocio.AjusteMasivo.get_numdoc(Entidad.AjusteMasivo).NumDoc
            coddoc = Entidad.AjusteMasivo.NumDoc
        Else
            Entidad.AjusteMasivo.NumDoc = CLng(ValTipo)
            coddoc = 1
        End If
        Return coddoc
    End Function
    Private Function ObtenerCodClixCuenta(ByVal cuenta As String) As Integer
        Dim CodCli As Integer
        Entidad.AjusteMasivo.sCuenta = cuenta
        Entidad.AjusteMasivo.CodCli = Negocio.AjusteMasivo.get_codcli(Entidad.AjusteMasivo).CodCli
        CodCli = Entidad.AjusteMasivo.CodCli
        Return CodCli
    End Function
    Private Function DatosArchivoAjusteMasivo(ByVal cad As String) As Integer

        Entidad.AjusteMasivo.Registro = Trim(cad)
        Entidad.AjusteMasivo.RegistroRech = Entidad.AjusteMasivo.Registro
        iNumReg = iNumReg + 1

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.sCuenta = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.FecRegis = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.NroRef = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.FecRefer = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.Comentar = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.CtaCtble = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.Tipo = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.ValTipo = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iPosChar = InStr(1, Entidad.AjusteMasivo.Registro, ";")
        Entidad.AjusteMasivo.Cantidad = Mid(Entidad.AjusteMasivo.Registro, 1, iPosChar - 1)
        Entidad.AjusteMasivo.Registro = Mid(Entidad.AjusteMasivo.Registro, iPosChar + 1)

        iErrLong = 0

        If Len(Entidad.AjusteMasivo.sCuenta) > 24 Or Len(Entidad.AjusteMasivo.sCuenta) = 0 Then
            iErrLong = 1
            sDesErrLong = "Error en longitud del campo Cuenta"
        ElseIf Len(Entidad.AjusteMasivo.FecRegis) > 8 Or Len(Entidad.AjusteMasivo.FecRegis) = 0 Then
            iErrLong = 2
            sDesErrLong = "Error en longitud del campo Fecha de Entrada"
        ElseIf Len(Entidad.AjusteMasivo.NroRef) > 30 Or Len(Entidad.AjusteMasivo.NroRef) = 0 Then
            iErrLong = 3
            sDesErrLong = "Error en longitud del campo Numero de Referencia"
        ElseIf Len(Entidad.AjusteMasivo.FecRefer) > 8 Or Len(Entidad.AjusteMasivo.FecRefer) = 0 Then
            iErrLong = 4
            sDesErrLong = "Error en longitud del campo Fecha de Referencia"
        ElseIf Len(Entidad.AjusteMasivo.Comentar) > 60 Or Len(Entidad.AjusteMasivo.Comentar) = 0 Then
            iErrLong = 5
            sDesErrLong = "Error en longitud del campo Comentario"
        ElseIf Len(Entidad.AjusteMasivo.CtaCtble) > 30 Or Len(Entidad.AjusteMasivo.CtaCtble) = 0 Then
            iErrLong = 6
            sDesErrLong = "Error en longitud del campo Cuenta Contable"
        ElseIf Len(Entidad.AjusteMasivo.Tipo) > 1 Or Len(Entidad.AjusteMasivo.Tipo) = 0 Then
            iErrLong = 7
            sDesErrLong = "Error en longitud del campo Tipo"
        ElseIf Len(Entidad.AjusteMasivo.ValTipo) > 13 Or Len(Entidad.AjusteMasivo.ValTipo) = 0 Then
            iErrLong = 8
            sDesErrLong = "Error en longitud del campo Valor Tipo"
        ElseIf Len(Entidad.AjusteMasivo.Cantidad) > 15 Or Len(Entidad.AjusteMasivo.Cantidad) = 0 Then
            iErrLong = 9
            sDesErrLong = "Error en longitud del campo Cantidad"
        End If
        If (iErrLong = 0 And Entidad.AjusteMasivo.Tipo <> "X" And Entidad.AjusteMasivo.Tipo <> "R" And Entidad.AjusteMasivo.Tipo <> "C") Then
            iErrLong = 10
            sDesErrLong = "Error en el valor del campo Tipo"
        End If
        Return iErrLong
    End Function
    Private Function ValidarFormulario() As Boolean
        ValidarFormulario = True

        If ddlTipoArchivo.SelectedValue = "S" Then
            ValidarFormulario = False
            MsgScript = String.Format("alert('{0}');", "Debe elegir un tipo de archivo")
            ScriptManager.RegisterStartupScript(Me, GetType(Page), "alertaerror", MsgScript, True)
            ddlTipoArchivo.Focus()
            Exit Function
        End If

        If File.Value = Nothing Then
            ValidarFormulario = False
            MsgScript = String.Format("alert('{0}');", "Elegir un archivo para cargar")
            ScriptManager.RegisterStartupScript(Me, GetType(Page), "alertaerror", MsgScript, True)
            File.Focus()
            Exit Function
        End If

    End Function

#End Region


End Class