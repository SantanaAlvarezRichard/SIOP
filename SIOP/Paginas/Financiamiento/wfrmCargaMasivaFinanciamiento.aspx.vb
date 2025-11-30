Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Entidades.CargaMasivaFinanciamiento
Imports Claro.SIOP.Negocios
Imports Claro.SIOP.WS
Imports Claro.SIOP.WS.RestReference
Imports System.Web.Script.Serialization
Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports log4net
Imports System.Globalization
Imports Claro.SIOP.Entidades.ConsultarFraccionamiento.Request
Imports Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
Imports Claro.SIOP.Common

Public Class wfrmCargaMasivaFinanciamiento
    Inherits System.Web.UI.Page

#Region "--- Variables ---"
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmCargaMasivaFinanciamiento))
#End Region

#Region "--- Atributos ---"
    Private NombreArchivo1 As String = ConfigurationManager.AppSettings("strNombreArchivo1").ToString
    Private NombreArchivo2 As String = ConfigurationManager.AppSettings("strNombreArchivo2").ToString
    Private filasArchivo1 As Integer = CInt(ConfigurationManager.AppSettings("strCantFilasArchivo1").ToString)
    Private filasArchivo2 As Integer = CInt(ConfigurationManager.AppSettings("strCantFilasArchivo2").ToString)
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing Then
            Response.Write("<script language='javascript'>window.close()</script>")
            Response.Write("<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "');</script>")
            Response.End()
        End If

        If IsPostBack Then Return
        MultiView1.ActiveViewIndex = 0
        log.Info("Info wfrmCargaMasivaFinanciamiento [INICIO IsPostBack]")
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If
    End Sub

    Private Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        Ajax.Ejecutar(sender)
        noAjax.Ejecutar(sender)
    End Sub

    Protected Sub btnAccProcesar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAccProcesar.Click
        log.Info("Info btnAccProcesar_Click [INICIO]")
        If sender Is Nothing OrElse e Is Nothing Then
            Return
        End If

        WebBase.SaveAudit("TrxCargaMasivaRef", ConfigurationManager.AppSettings("strOpcAudiGuardarFinanciamiento")) 'IDEA-141929 RU01

        Try
            If sender Is btnAccProcesar Then

                If (fileMasivoCab.Value = "") Then
                    noAjax.alert(Me, "No seleccionó archivo de cabecera")
                    log.Info(String.Format("Info btnAccProcesar_Click: {0}", "No seleccionó archivo de cabecera"))
                    Return
                End If

                If (fileMasivoDet.Value = "") Then
                    noAjax.alert(Me, "No seleccionó archivo de detalle")
                    log.Info(String.Format("Info btnAccProcesar_Click: {0}", "No seleccionó archivo de detalle"))
                    Return
                End If

                Dim sFileNewCab As String = ""
                Dim sFileNewDet As String = ""
                Dim _saveLocationAplication As String = AppDomain.CurrentDomain.BaseDirectory
                Dim _directorioTEMP As String = ConfigurationManager.AppSettings("DirectorioTEMP_Fraccionamiento")
                If Not (Directory.Exists(_saveLocationAplication + _directorioTEMP)) Then
                    Directory.CreateDirectory(_saveLocationAplication + _directorioTEMP)
                End If

                Dim nombreArchivoCab As String = System.IO.Path.GetFileName(fileMasivoCab.PostedFile.FileName).ToString
                Dim nombreArchivoDet As String = System.IO.Path.GetFileName(fileMasivoDet.PostedFile.FileName).ToString
                Dim nombreArchivoFormatCab As String = NombreArchivo1 + Date.Now.ToString("yyyyMMdd") + "_" '+ ".csv"
                Dim nombreArchivoFormatDet As String = NombreArchivo2 + Date.Now.ToString("yyyyMMdd") + "_" '+ ".csv"
                Dim nomCompletoArchivoCab As String = System.IO.Path.GetFileName(fileMasivoCab.PostedFile.FileName).ToString
                Dim nomCompletoArchivoDet As String = System.IO.Path.GetFileName(fileMasivoDet.PostedFile.FileName).ToString

                sFileNewCab = _saveLocationAplication & _directorioTEMP & nomCompletoArchivoCab
                sFileNewDet = _saveLocationAplication & _directorioTEMP & nomCompletoArchivoDet

                sFileNewCab = sFileNewCab.Replace("/", "\")
                sFileNewDet = sFileNewDet.Replace("/", "\")

                System.IO.File.Delete(sFileNewCab)
                fileMasivoCab.PostedFile.SaveAs(sFileNewCab)

                System.IO.File.Delete(sFileNewDet)
                fileMasivoDet.PostedFile.SaveAs(sFileNewDet)

                Dim rutaArchivoCab As String = sFileNewCab
                Dim rutaArchivoDet As String = sFileNewDet

                log.Info(String.Format("Info btnAccProcesar_Click rutaArchivoCab : {0}", rutaArchivoCab))
                log.Info(String.Format("Info btnAccProcesar_Click rutaArchivoDet : {0}", rutaArchivoDet))
                log.Info(String.Format("Info btnAccProcesar_Click nombreArchivoCab : {0}", nombreArchivoCab))
                log.Info(String.Format("Info btnAccProcesar_Click nombreArchivoDet : {0}", nombreArchivoDet))
                log.Info(String.Format("Info btnAccProcesar_Click nombreArchivoFormatCab : {0}", nombreArchivoFormatCab))
                log.Info(String.Format("Info btnAccProcesar_Click nombreArchivoFormatDet : {0}", nombreArchivoFormatDet))
                log.Info(String.Format("Info btnAccProcesar_Click nomCompletoArchivoCab : {0}", nomCompletoArchivoCab))
                log.Info(String.Format("Info btnAccProcesar_Click nomCompletoArchivoDet : {0}", nomCompletoArchivoDet))

                If InStr(nombreArchivoCab, ".csv") = 0 Then
                    noAjax.alert(Me, "La extensión del archivo cabecera no es csv")
                    log.Info(String.Format("Info btnAccProcesar_Click: {0}", "La extensión del archivo cabecera no es csv"))
                    Return
                End If

                If InStr(nombreArchivoDet, ".csv") = 0 Then
                    noAjax.alert(Me, "La extensión del archivo detalle no es csv")
                    log.Info(String.Format("Info btnAccProcesar_Click: {0}", "La extensión del archivo detalle no es csv"))
                    Return
                End If

                Dim dt As DateTime
                Dim nombreArchivoCabFecha As String = Mid(nombreArchivoCab, Len(NombreArchivo1) + 1, CInt(InStr(Len(NombreArchivo1) + 1, nombreArchivoCab, "_") - 1) - Len(NombreArchivo1))
                Dim nombreArchivoDetFecha As String = Mid(nombreArchivoDet, Len(NombreArchivo2) + 1, CInt(InStr(Len(NombreArchivo2) + 1, nombreArchivoDet, "_") - 1) - Len(NombreArchivo2))
                log.Info(String.Format("Info btnAccProcesar_Click nombreArchivoCabFecha : {0}", nombreArchivoCabFecha))
                log.Info(String.Format("Info btnAccProcesar_Click nombreArchivoDetFecha : {0}", nombreArchivoDetFecha))

                If Not DateTime.TryParseExact(nombreArchivoCabFecha, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, dt) Then
                    Ajax.alert(Me, "El nombre del archivo cabecera debe contener el formato de fecha; " + NombreArchivo1 + "YYYYMMDD_1")
                    log.Info(String.Format("Info btnAccProcesar_Click: {0}", "El nombre del archivo cabecera debe contener el formato de fecha; " + NombreArchivo1 + "YYYYMMDD_1"))
                    Return
                End If

                If Not DateTime.TryParseExact(nombreArchivoDetFecha, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, dt) Then
                    Ajax.alert(Me, "El nombre del archivo detalle debe contener el formato de fecha; " + NombreArchivo2 + " YYYYMMDD_1")
                    log.Info(String.Format("Info btnAccProcesar_Click: {0}", "El nombre del archivo detalle debe contener el formato de fecha; " + NombreArchivo2 + " YYYYMMDD_1"))
                    Return
                End If

                If nombreArchivoCabFecha <> nombreArchivoDetFecha Then
                    Ajax.alert(Me, "El nombre de los archivos no contiene la misma fecha")
                    log.Info(String.Format("Info btnAccProcesar_Click: {0}", "El nombre de los archivos no contiene la misma fecha"))
                    Return
                End If

                Dim nomArchivoCab = Mid(nomCompletoArchivoCab, 5, Len(nomCompletoArchivoCab))
                Dim nomArchivoDet = Mid(nomCompletoArchivoDet, 5, Len(nomCompletoArchivoDet))
                If nomArchivoCab <> nomArchivoDet Then
                    noAjax.alert(Me, "Los archivos no contienen el mismo correlativo")
                    Return
                End If
                log.Info(String.Format("Info btnAccProcesar_Click nomArchivoCab : {0}", nomArchivoCab))
                log.Info(String.Format("Info btnAccProcesar_Click nomArchivoDet : {0}", nomArchivoDet))

                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoCab) [INICIO]"))
                Using reader As New TextFieldParser(rutaArchivoCab)
                    reader.TextFieldType = FieldType.Delimited
                    reader.SetDelimiters(",")

                    Dim filaCabecera As String() = reader.ReadFields()
                    Dim strCodParam As String = ConfigurationManager.AppSettings("strFraccionamientoParametros")
                    Dim objInput As New clbeParametro()
                    objInput.COD_PARAMETRO_DET = strCodParam
                    objInput.DES_COMENTARIO = String.Empty
                    log.Info(String.Format("Info btnAccProcesar_Click objInput.COD_PARAMETRO_DET : {0}", Funciones.CheckStr(objInput.COD_PARAMETRO_DET)))
                    log.Info(String.Format("Info btnAccProcesar_Click objInput.DES_COMENTARIO : {0}", Funciones.CheckStr(objInput.DES_COMENTARIO)))

                    Dim objNeg As New clbcParametro()
                    Dim listapar As List(Of clbeParametro) = objNeg.consultarParametros(objInput)
                    log.Info(String.Format("Info btnAccProcesar_Click clbcParametro.consultarParametros : {0}", Funciones.CheckStr(listapar.Count)))

                    If listapar.Count > 0 Then
                        Dim LogObjlistapar As String = New JavaScriptSerializer().Serialize(listapar)
                        log.Info(String.Format("Info btnAccProcesar_Click clbcParametro.consultarParametros: {0}", LogObjlistapar))
                    End If

                    Dim strTipoDocumento As String = ""
                    Dim strDNI As String = ""
                    Dim strCustomerId As String = ""
                    Dim strMontoDeuda As String = ""
                    Dim strCuotaInicial As String = ""
                    Dim strMontoFinanciar As String = ""
                    Dim strTotalCuotas As String = ""
                    Dim strValorCuota As String = ""
                    Dim strCuotaDesbloqueo As String = ""
                    Dim strUsuarioRegistro As String = ""
                    Dim strCorreoCliente As String = ""
                    Dim strCustomerId2 As String = ""
                    Dim strNroDoc As String = ""
                    Dim strFechaEmision As String = ""
                    Dim strFechaVencimiento As String = ""
                    Dim strMoneda As String = ""
                    Dim strMontoFacturado As String = ""
                    Dim strSaldo As String = ""
                    Dim strReclamo As String = ""
                    Dim strTipoProducto As String = ""
                    Dim strFamilia As String = ""
                    Dim strMontoFinanciar2 As String = ""
                    Dim strTipoDocumento2 As String = ""

                    If listapar.Count > 0 Then
                        For Each objCantidad_ws In listapar
                            log.Info(String.Format("Info btnAccProcesar_Click objCantidad_ws.COD_PARAMETRO_DET : {0}", Funciones.CheckStr(objCantidad_ws.COD_PARAMETRO_DET)))
                            If objCantidad_ws.COD_PARAMETRO_DET = 1 Then
                                strTipoDocumento = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 2 Then
                                strDNI = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 3 Then
                                strCustomerId = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 4 Then
                                strMontoDeuda = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 5 Then
                                strCuotaInicial = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 6 Then
                                strMontoFinanciar = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 7 Then
                                strTotalCuotas = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 8 Then
                                strValorCuota = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 9 Then
                                strCuotaDesbloqueo = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 10 Then
                                strUsuarioRegistro = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 11 Then
                                strCorreoCliente = objCantidad_ws.VALOR
                                Continue For
                            End If

                            If objCantidad_ws.COD_PARAMETRO_DET = 12 Then
                                strCustomerId2 = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 13 Then
                                strNroDoc = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 14 Then
                                strFechaEmision = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 15 Then
                                strFechaVencimiento = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 16 Then
                                strMoneda = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 17 Then
                                strMontoFacturado = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 18 Then
                                strSaldo = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 19 Then
                                strReclamo = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 20 Then
                                strTipoProducto = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 21 Then
                                strFamilia = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 22 Then
                                strMontoFinanciar2 = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 23 Then
                                strTipoDocumento2 = objCantidad_ws.VALOR
                                Continue For
                            End If
                        Next
                    End If

                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(0) : {0}", Funciones.CheckStr(filaCabecera(0))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(1) : {0}", Funciones.CheckStr(filaCabecera(1))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(2) : {0}", Funciones.CheckStr(filaCabecera(2))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(3) : {0}", Funciones.CheckStr(filaCabecera(3))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(4) : {0}", Funciones.CheckStr(filaCabecera(4))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(5) : {0}", Funciones.CheckStr(filaCabecera(5))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(6) : {0}", Funciones.CheckStr(filaCabecera(6))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(7) : {0}", Funciones.CheckStr(filaCabecera(7))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(8) : {0}", Funciones.CheckStr(filaCabecera(8))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(9) : {0}", Funciones.CheckStr(filaCabecera(9))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaCabecera(10) : {0}", Funciones.CheckStr(filaCabecera(10))))

                    If filaCabecera(0) <> strTipoDocumento Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strTipoDocumento)
                        Return
                    End If

                    If filaCabecera(1) <> strDNI Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strDNI)
                        Return
                    End If

                    If filaCabecera(2) <> strCustomerId Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strCustomerId)
                        Return
                    End If

                    If filaCabecera(3) <> strMontoDeuda Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strMontoDeuda)
                        Return
                    End If

                    If filaCabecera(4) <> strCuotaInicial Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strCuotaInicial)
                        Return
                    End If

                    If filaCabecera(5) <> strMontoFinanciar Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strMontoFinanciar)
                        Return
                    End If

                    If filaCabecera(6) <> strTotalCuotas Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strTotalCuotas)
                        Return
                    End If

                    If filaCabecera(7) <> strValorCuota Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strValorCuota)
                        Return
                    End If

                    If filaCabecera(8) <> strCuotaDesbloqueo Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strCuotaDesbloqueo)
                        Return
                    End If

                    If filaCabecera(9) <> strUsuarioRegistro Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strUsuarioRegistro)
                        Return
                    End If

                    If filaCabecera(10) <> strCorreoCliente Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strCorreoCliente)
                        Return
                    End If
                End Using
                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoCab) [FIN]"))

                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoCab) CANT [INICIO]"))
                Dim cantLineas As Integer = 0
                Using reader As New TextFieldParser(rutaArchivoCab)
                    reader.TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited
                    reader.Delimiters = New String() {","}
                    Dim currentRow As String()
                    While Not reader.EndOfData
                        currentRow = reader.ReadFields()
                        cantLineas += 1
                        If (cantLineas - 1 > filasArchivo1) Then
                            noAjax.alert(Me, "Cantidad de registros no puede exceder de " + CStr(filasArchivo1) + " filas")
                            Return
                        End If
                    End While
                End Using
                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoCab) [FIN]"))

                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoDet) [INICIO]"))
                Using reader As New TextFieldParser(rutaArchivoDet)
                    reader.TextFieldType = FieldType.Delimited
                    reader.SetDelimiters(",")

                    Dim strCodParam As String = ConfigurationManager.AppSettings("strFraccionamientoParametros")
                    Dim objInput As New clbeParametro()
                    objInput.COD_PARAMETRO_DET = strCodParam
                    objInput.DES_COMENTARIO = String.Empty
                    log.Info(String.Format("Info btnAccProcesar_Click objInput.COD_PARAMETRO_DET : {0}", Funciones.CheckStr(objInput.COD_PARAMETRO_DET)))
                    log.Info(String.Format("Info btnAccProcesar_Click objInput.DES_COMENTARIO : {0}", Funciones.CheckStr(objInput.DES_COMENTARIO)))

                    Dim objNeg As New clbcParametro()
                    Dim listapar As List(Of clbeParametro) = objNeg.consultarParametros(objInput)

                    log.Info(String.Format("Info btnAccProcesar_Click clbcParametro.consultarParametros : {0}", Funciones.CheckStr(listapar.Count)))
                    If listapar.Count > 0 Then
                        Dim LogObjlistapar As String = New JavaScriptSerializer().Serialize(listapar)
                        log.Info(String.Format("Info btnAccProcesar_Click clbcParametro.consultarParametros: {0}", LogObjlistapar))
                    End If

                    Dim strCustomerId2 As String = ""
                    Dim strNroDoc As String = ""
                    Dim strFechaEmision As String = ""
                    Dim strFechaVencimiento As String = ""
                    Dim strMoneda As String = ""
                    Dim strMontoFacturado As String = ""
                    Dim strSaldo As String = ""
                    Dim strReclamo As String = ""
                    Dim strTipoProducto As String = ""
                    Dim strFamilia As String = ""
                    Dim strMontoFinanciar2 As String = ""
                    Dim strTipoDocumento2 As String = ""
                    If listapar.Count > 0 Then
                        For Each objCantidad_ws In listapar
                            log.Info(String.Format("Info btnAccProcesar_Click objCantidad_ws.COD_PARAMETRO_DET : {0}", Funciones.CheckStr(objCantidad_ws.COD_PARAMETRO_DET)))
                            If objCantidad_ws.COD_PARAMETRO_DET = 12 Then
                                strCustomerId2 = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 13 Then
                                strNroDoc = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 14 Then
                                strFechaEmision = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 15 Then
                                strFechaVencimiento = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 16 Then
                                strMoneda = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 17 Then
                                strMontoFacturado = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 18 Then
                                strSaldo = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 19 Then
                                strReclamo = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 20 Then
                                strTipoProducto = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 21 Then
                                strFamilia = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 22 Then
                                strMontoFinanciar2 = objCantidad_ws.VALOR
                                Continue For
                            End If
                            If objCantidad_ws.COD_PARAMETRO_DET = 23 Then
                                strTipoDocumento2 = objCantidad_ws.VALOR
                                Continue For
                            End If
                        Next
                    End If

                    Dim filaDetalle As String() = reader.ReadFields()

                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(0) : {0}", Funciones.CheckStr(filaDetalle(0))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(1) : {0}", Funciones.CheckStr(filaDetalle(1))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(2) : {0}", Funciones.CheckStr(filaDetalle(2))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(3) : {0}", Funciones.CheckStr(filaDetalle(3))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(4) : {0}", Funciones.CheckStr(filaDetalle(4))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(5) : {0}", Funciones.CheckStr(filaDetalle(5))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(6) : {0}", Funciones.CheckStr(filaDetalle(6))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(7) : {0}", Funciones.CheckStr(filaDetalle(7))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(8) : {0}", Funciones.CheckStr(filaDetalle(8))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(9) : {0}", Funciones.CheckStr(filaDetalle(9))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(10) : {0}", Funciones.CheckStr(filaDetalle(10))))
                    log.Info(String.Format("Info btnAccProcesar_Click filaDetalle(11) : {0}", Funciones.CheckStr(filaDetalle(11))))

                    If filaDetalle(0) <> strCustomerId2 Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strCustomerId2)
                        Return
                    End If

                    If filaDetalle(1) <> strNroDoc Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strNroDoc)
                        Return
                    End If

                    If filaDetalle(2) <> strFechaEmision Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strFechaEmision)
                        Return
                    End If

                    If filaDetalle(3) <> strFechaVencimiento Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strFechaVencimiento)
                        Return
                    End If

                    If filaDetalle(4) <> strMoneda Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strMoneda)
                        Return
                    End If

                    If filaDetalle(5) <> strMontoFacturado Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strMontoFacturado)
                        Return
                    End If

                    If filaDetalle(6) <> strSaldo Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strSaldo)
                        Return
                    End If

                    If filaDetalle(7) <> strReclamo Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strReclamo)
                        Return
                    End If

                    If filaDetalle(8) <> strTipoProducto Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strTipoProducto)
                        Return
                    End If

                    If filaDetalle(9) <> strFamilia Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strFamilia)
                        Return
                    End If

                    If filaDetalle(10) <> strMontoFinanciar2 Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strMontoFinanciar2)
                        Return
                    End If

                    If filaDetalle(11) <> strTipoDocumento2 Then
                        noAjax.alert(Me, "El archivo no cumple con el formato de campo: " + strTipoDocumento2)
                        Return
                    End If
                End Using
                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoDet) [FIN]"))

                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoDet) CANT [INICIO]"))
                Dim cantLineas2 As Integer = 0
                Using reader As New TextFieldParser(rutaArchivoDet)
                    reader.TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited
                    reader.Delimiters = New String() {","}
                    Dim currentRow As String()
                    While Not reader.EndOfData
                        currentRow = reader.ReadFields()
                        cantLineas2 += 1
                        If (cantLineas2 - 1 > filasArchivo2) Then
                            noAjax.alert(Me, "Cantidad de registros no puede exceder de " + CStr(filasArchivo2) + " filas")
                            Return
                        End If
                    End While
                End Using
                log.Info(String.Format("Info btnAccProcesar_Click TextFieldParser(rutaArchivoDet) [FIN]"))

                Dim Base64ArchivoCab As String = Convert.ToBase64String(System.IO.File.ReadAllBytes(rutaArchivoCab))
                Dim Base64ArchivoDet As String = Convert.ToBase64String(System.IO.File.ReadAllBytes(rutaArchivoDet))

                log.Info(String.Format("Info btnAccProcesar_Click GuardarArchivos()"))

                GuardarArchivos(Base64ArchivoCab, Base64ArchivoDet)

                System.IO.File.Delete(sFileNewCab)
                System.IO.File.Delete(sFileNewDet)

            ElseIf sender Is btnLimpiar Then
                Response.Redirect("wfrmCargaMasivaFinanciamiento.aspx")
            End If
            log.Info("Info btnAccProcesar_Click [FIN]")
        Catch ex As Exception
            ex.Message.ToString()
            SIOP.Utils.mensaje(Me, ex.Message.ToString())
            log.Info(String.Format("Info btnAccProcesar_Click [ERROR] {0}", ex.Message.ToString()))
            log.Info("Info btnAccProcesar_Click [ERROR]")
        End Try
    End Sub

    Private Sub GuardarArchivos(ByVal pBase64ArchivoCab As String, ByVal pBase64ArchivoDet As String)
        log.Info("[GuardarArchivos] Inicio")
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Parametros - pBase64ArchivoCab: " + pBase64ArchivoCab)))
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Parametros - pBase64ArchivoDet: " + pBase64ArchivoDet)))

        Dim objCargaMasivaFinanciamientoRequest As New CargaMasivaFinanciamientoRequest
        Dim objCargaMasivaFinanciamientoResponse As New CargaMasivaFinanciamientoResponse
        Dim objBEAuditoriaREQ As New clbeAuditoriaRequest
        Dim objHeaderReq As New DataPowerRest.HeaderRequest
        Dim objCargaMasivaFinanciamientoRest As New RestCargaMasivaFinanciamientoWS
        Dim idTransaccion As String = DateTime.Now.ToString("yyyyMMddHHmmssfff")

        Try
            Dim ipLocal As String = HttpContext.Current.Request.UserHostAddress
            log.Info(String.Format("Info ipLocal: {0}", ipLocal))
            Dim ipServidor As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
            log.Info(String.Format("Info ipServidor: {0}", ipServidor))

            Dim strUserId As String = HttpContext.Current.Session("LOGIN")
            Dim usuarioWS As String = HttpContext.Current.Session("LOGIN")
            Dim strIpApp As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
            objHeaderReq.consumer = ConfigurationManager.AppSettings("strFraccionamiento_consumer")
            objHeaderReq.country = ConfigurationManager.AppSettings("strFraccionamiento_country")
            objHeaderReq.dispositivo = ConfigurationManager.AppSettings("strFraccionamiento_dispositivo")
            objHeaderReq.language = ConfigurationManager.AppSettings("strFraccionamiento_language")
            objHeaderReq.modulo = ConfigurationManager.AppSettings("strFraccionamiento_modulo")
            objHeaderReq.msgType = ConfigurationManager.AppSettings("strFraccionamiento_msgType")
            objHeaderReq.operation = ConfigurationManager.AppSettings("strFraccionamiento_operation")
            objHeaderReq.pid = idTransaccion
            objHeaderReq.system = ConfigurationManager.AppSettings("strFraccionamiento_system")
            objHeaderReq.timestamp = DateTime.Now
            objHeaderReq.userId = strUserId
            'objHeaderReq.wsIp = ConfigurationManager.AppSettings("strFraccionamiento_wsIp")
            objHeaderReq.wsIp = ipServidor

            objCargaMasivaFinanciamientoRequest.MessageRequest.Header.HeaderRequest = objHeaderReq

            objCargaMasivaFinanciamientoRequest.MessageRequest.Body.guardarArchivoRequestType.archivoClientesCab = pBase64ArchivoCab
            objCargaMasivaFinanciamientoRequest.MessageRequest.Body.guardarArchivoRequestType.archivoClientesDet = pBase64ArchivoDet

            Dim serializer = New JavaScriptSerializer()
            serializer.MaxJsonLength = ConfigurationManager.AppSettings("strFraccionamiento_MaxJsonLength")
            Dim LogObjCargaMasivaFinanciamientoRequest As String = serializer.Serialize(objCargaMasivaFinanciamientoRequest)

            log.Info(String.Format("Info LogObjCargaMasivaFinanciamientoRequest: {0}", LogObjCargaMasivaFinanciamientoRequest))

            objBEAuditoriaREQ = New clbeAuditoriaRequest
            objBEAuditoriaREQ.idTransaccion = idTransaccion
            objBEAuditoriaREQ.ipApplication = strIpApp
            objBEAuditoriaREQ.usuarioAplicacion = usuarioWS
            'objBEAuditoriaREQ.applicationCodeWS = ConfigurationManager.AppSettings("strCodigoAplicacion")
			objBEAuditoriaREQ.applicationCodeWS = ConfigurationManager.AppSettings("strNombreAplicacion")
            objBEAuditoriaREQ.userId = strUserId
            objBEAuditoriaREQ.idTransaccionNegocio = objHeaderReq.pid
            objBEAuditoriaREQ.applicationCode = ConfigurationManager.AppSettings("strCodigoAplicacion")

            objBEAuditoriaREQ.timestamp = DateTime.Now
            objBEAuditoriaREQ.msgid = ConfigurationManager.AppSettings("strFraccionamiento_msgid")
            objBEAuditoriaREQ.accept = ConfigurationManager.AppSettings("strFraccionamiento_accept")
            objBEAuditoriaREQ.applicationName = ConfigurationManager.AppSettings("strFraccionamiento_system")

            Dim LogBEAuditoriaREQ As String = New JavaScriptSerializer().Serialize(objBEAuditoriaREQ)
            log.Info(String.Format("Info LogBEAuditoriaREQ: {0}", LogBEAuditoriaREQ))

            objCargaMasivaFinanciamientoResponse = objCargaMasivaFinanciamientoRest.GuardarArchivo(objCargaMasivaFinanciamientoRequest, objBEAuditoriaREQ)

            Dim LogObjCargaMasivaFinanciamientoResponse As String = New JavaScriptSerializer().Serialize(objCargaMasivaFinanciamientoResponse)
            log.Info(String.Format("Info LogObjCargaMasivaFinanciamientoResponse: {0}", LogObjCargaMasivaFinanciamientoResponse))

            Dim strOpcAudiConsultarFinanciamiento As String = ConfigurationManager.AppSettings("strOpcAudiGuardarFinanciamiento")
            SIOP.Utils.WebRegistrarAuditoria("strOpcAudIARM", strOpcAudiConsultarFinanciamiento)

            Dim sMensaje As String = ""
            Dim codigo_rpta As String = ""

            codigo_rpta = IIf(IsNothing(objCargaMasivaFinanciamientoResponse.MessageResponse.Body.guardarResponseType.responseStatus.codigoRespuesta), "", objCargaMasivaFinanciamientoResponse.MessageResponse.Body.guardarResponseType.responseStatus.codigoRespuesta)

            If (codigo_rpta = "0") Then
                sMensaje = "Procesado Correctamente."
                'Dim sMensajeAuditoria As String = ConfigurationManager.AppSettings("strOpcAudPRIAMensajeProcesar")
                'Utils.WebRegistrarAuditoria("strOpcAudIARM", sMensajeAuditoria)
                log.Info("[GuardarArchivos] Fin Exitoso")
            Else
                sMensaje = IIf(IsNothing(objCargaMasivaFinanciamientoResponse.MessageResponse.Header.HeaderResponse.Status.message), "", objCargaMasivaFinanciamientoResponse.MessageResponse.Header.HeaderResponse.Status.message)
                If (sMensaje = "") Then
                    sMensaje = IIf(IsNothing(objCargaMasivaFinanciamientoResponse.MessageResponse.Body.guardarResponseType.responseStatus.mensajeRespuesta), "", objCargaMasivaFinanciamientoResponse.MessageResponse.Body.guardarResponseType.responseStatus.mensajeRespuesta)
                End If
                log.Info("[GuardarArchivos] Fin No Exitoso: " + sMensaje)
            End If

            Utils.mensaje(Me, sMensaje)
        Catch ex As Exception
            log.ErrorFormat("Error [GuardarArchivos]: {0} ", ex.Message)
            Utils.mensaje(Me, ex.ToString)
        Finally
            objCargaMasivaFinanciamientoRequest = Nothing
            objCargaMasivaFinanciamientoResponse = Nothing
            objBEAuditoriaREQ = Nothing
            objHeaderReq = Nothing
            objCargaMasivaFinanciamientoRest = Nothing
        End Try
    End Sub

    Protected Sub btnBuscar_v1_Click(sender As Object, e As EventArgs) Handles btnBuscar_v1.Click
        ConsultarFraccionamiento()
        WebBase.SaveAudit("TrxCargaMasivaRef", ConfigurationManager.AppSettings("strOpcAudiConsultarFinanciamiento")) 'IDEA-141929 RU01
    End Sub
    Private Sub ConsultarFraccionamiento()
        log.Info("[ConsultarFinanciamientoMasivo] Inicio")
        log.Info(String.Format(String.Concat("[", CStr(Session("CadenaAleatoria")), "] -- Parametros - Customer Id: " + Me.txtCustomerId.Text)))
        Try
            Dim customerId = Me.txtCustomerId.Text

            If customerId Is Nothing Or customerId = "" Or Not IsNumeric(customerId) Then
                SIOP.Utils.mensaje(Me, "Ingresar un CustomerId valido.")
            Else
                Dim objConsultarFraccionamientoDtpRequest As New ConsultarFraccionamientoDtpRequest
                Dim objConsultarFraccionamientoDtpResponse As New ConsultarFraccionamientoDtpResponse
                Dim objConsultarFinanciamientoMasivoRest As New RestConsultarFraccionamientoMasivo
                Dim objConsultarFraccionamientoDataRequest As New ConsultarFraccionamientoDataRequest
                Dim objHeaderReq As New DataPowerRest.HeaderRequest
                Dim objBEAuditoriaREQ As New clbeAuditoriaRequest
                Dim respuestaDtp As Boolean = True


                Dim idTransaccion As String = DateTime.Now.ToString("yyyyMMddHHmmssfff")
                Dim ipLocal As String = HttpContext.Current.Request.UserHostAddress
                log.Info(String.Format("Info ipLocal: {0}", ipLocal))
                Dim ipServidor As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
                log.Info(String.Format("Info ipServidor: {0}", ipServidor))

                Dim strUserId As String = HttpContext.Current.Session("LOGIN")
                Dim usuarioWS As String = HttpContext.Current.Session("LOGIN")
                Dim strIpApp As String = HttpContext.Current.Request.ServerVariables("LOCAL_ADDR")
                objHeaderReq.consumer = ConfigurationManager.AppSettings("strFraccionamiento_consumer")
                objHeaderReq.country = ConfigurationManager.AppSettings("strFraccionamiento_country")
                objHeaderReq.dispositivo = ConfigurationManager.AppSettings("strFraccionamiento_dispositivo")
                objHeaderReq.language = ConfigurationManager.AppSettings("strFraccionamiento_language")
                objHeaderReq.modulo = ConfigurationManager.AppSettings("strFraccionamiento_modulo")
                objHeaderReq.msgType = ConfigurationManager.AppSettings("strFraccionamiento_msgType")
                objHeaderReq.operation = ConfigurationManager.AppSettings("strConsFraccionamiento_operation")
                objHeaderReq.pid = idTransaccion
                objHeaderReq.system = ConfigurationManager.AppSettings("strFraccionamiento_system")
                objHeaderReq.timestamp = DateTime.Now
                objHeaderReq.userId = strUserId
                'objHeaderReq.wsIp = ConfigurationManager.AppSettings("strFraccionamiento_wsIp")
                objHeaderReq.wsIp = ipServidor

                'AUDITORIA INICIO
                objBEAuditoriaREQ = New clbeAuditoriaRequest
                objBEAuditoriaREQ.idTransaccion = idTransaccion
                objBEAuditoriaREQ.ipApplication = strIpApp
                objBEAuditoriaREQ.usuarioAplicacion = usuarioWS
                'objBEAuditoriaREQ.applicationCodeWS = ConfigurationManager.AppSettings("strCodigoAplicacion")
                objBEAuditoriaREQ.applicationCodeWS = ConfigurationManager.AppSettings("strNombreAplicacion")
                objBEAuditoriaREQ.userId = strUserId
                objBEAuditoriaREQ.idTransaccionNegocio = objHeaderReq.pid
                objBEAuditoriaREQ.applicationCode = ConfigurationManager.AppSettings("strCodigoAplicacion")

                objBEAuditoriaREQ.timestamp = DateTime.Now
                objBEAuditoriaREQ.msgid = ConfigurationManager.AppSettings("strFraccionamiento_msgid")
                objBEAuditoriaREQ.accept = ConfigurationManager.AppSettings("strFraccionamiento_accept")
                objBEAuditoriaREQ.applicationName = ConfigurationManager.AppSettings("strFraccionamiento_system")

                Dim LogBEAuditoriaREQ As String = New JavaScriptSerializer().Serialize(objBEAuditoriaREQ)
                log.Info(String.Format("Info LogBEAuditoriaREQConsultarFraccionamiento: {0}", LogBEAuditoriaREQ))
                'AUDITORIA FIN

                objConsultarFraccionamientoDtpRequest.MessageRequest.Header.HeaderRequest = objHeaderReq
                objConsultarFraccionamientoDtpRequest.MessageRequest.Body.consultarRequest.customerId = customerId

                objConsultarFraccionamientoDtpResponse = objConsultarFinanciamientoMasivoRest.ConsultarFraccionamientoMasivo(objConsultarFraccionamientoDtpRequest, objBEAuditoriaREQ, respuestaDtp)

                Dim LogObjConsultarFraccionamientoResponse As String = New JavaScriptSerializer().Serialize(objConsultarFraccionamientoDtpResponse)
                log.Info(String.Format("Info LogObjConsultarFraccionamientoResponse: {0}", LogObjConsultarFraccionamientoResponse))

                Dim strOpcAudiConsultarFinanciamiento As String = ConfigurationManager.AppSettings("strOpcAudiConsultarFinanciamiento") + ": " + customerId
                SIOP.Utils.WebRegistrarAuditoria("strOpcAudIARM", strOpcAudiConsultarFinanciamiento)

                If (respuestaDtp) Then
                    If Not objConsultarFraccionamientoDtpResponse.MessageResponse.Body.consultarResponse.responseData.listaFraccionamientoCabecera Is Nothing Then
                        If objConsultarFraccionamientoDtpResponse.MessageResponse.Body.consultarResponse.responseData.listaFraccionamientoCabecera.Count > 0 Then
                            gvListaFinanciamientoCabecera.DataSource = objConsultarFraccionamientoDtpResponse.MessageResponse.Body.consultarResponse.responseData.listaFraccionamientoCabecera
                            gvListaFinanciamientoCabecera.DataBind()
                            SIOP.Utils.mensaje(Me, "Consulta Satisfactoria!")
                        Else
                            gvListaFinanciamientoCabecera.DataSource = Nothing
                            gvListaFinanciamientoCabecera.DataBind()
                            SIOP.Utils.mensaje(Me, "No se encontraron registros.")
                        End If
                    Else
                        gvListaFinanciamientoCabecera.DataSource = Nothing
                        gvListaFinanciamientoCabecera.DataBind()
                        If objConsultarFraccionamientoDtpResponse.MessageResponse.Body.consultarResponse.responseStatus.codigoRespuesta = "2" And objConsultarFraccionamientoDtpResponse.MessageResponse.Header.HeaderResponse.Status.code = "0" Then
                            SIOP.Utils.mensaje(Me, "No se encontraron registros.")
                        Else
                            SIOP.Utils.mensaje(Me, "Error inesperado en la busqueda.")
                        End If
                    End If

                    If Not objConsultarFraccionamientoDtpResponse.MessageResponse.Body.consultarResponse.responseData.listaFraccionamientoDetalle Is Nothing Then
                        If objConsultarFraccionamientoDtpResponse.MessageResponse.Body.consultarResponse.responseData.listaFraccionamientoDetalle.Count > 0 Then
                            gvListaFinanciamientoDetalle.DataSource = objConsultarFraccionamientoDtpResponse.MessageResponse.Body.consultarResponse.responseData.listaFraccionamientoDetalle
                            gvListaFinanciamientoDetalle.DataBind()
                        Else
                            gvListaFinanciamientoDetalle.DataSource = Nothing
                            gvListaFinanciamientoDetalle.DataBind()
                        End If
                    Else
                        gvListaFinanciamientoDetalle.DataSource = Nothing
                        gvListaFinanciamientoDetalle.DataBind()
                        SIOP.Utils.mensaje(Me, "Error inesperado en la busqueda.")
                    End If
                Else
                    gvListaFinanciamientoCabecera.DataSource = Nothing
                    gvListaFinanciamientoCabecera.DataBind()

                    gvListaFinanciamientoDetalle.DataSource = Nothing
                    gvListaFinanciamientoDetalle.DataBind()
                    SIOP.Utils.mensaje(Me, "Error inesperado en la busqueda.")
                End If
            End If
        Catch ex As Exception
            gvListaFinanciamientoCabecera.DataSource = Nothing
            gvListaFinanciamientoCabecera.DataBind()

            gvListaFinanciamientoDetalle.DataSource = Nothing
            gvListaFinanciamientoDetalle.DataBind()
            SIOP.Utils.mensaje(Me, "Error inesperado en la busqueda.")
            log.ErrorFormat("Error [ConsultarFinanciamientoMasivo]: {0} ", ex.Message)
        End Try


    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        MultiView1.ActiveViewIndex = 1
        'RESETEANDO CONSULTA
        Me.txtCustomerId.Text = ""
        gvListaFinanciamientoCabecera.DataSource = Nothing
        gvListaFinanciamientoCabecera.DataBind()

        gvListaFinanciamientoDetalle.DataSource = Nothing
        gvListaFinanciamientoDetalle.DataBind()
    End Sub
End Class
