Imports Claro.SIOP
Imports Claro.SIOP.Common
Imports System.DirectoryServices
Imports Claro.SIOP.WS
Imports log4net
Imports Claro.SIOP.Entidades.IngresoExtornoRest
Imports System.Web.Script.Serialization
Imports Claro.SIOP.Entidades


Public Class SIOP_Validar
    Inherits WebBase

#Region " Web Form Designer Generated Code "

    'This call is required by the Web Form Designer.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

    End Sub
    Protected WithEvents lblTitulo As System.Web.UI.WebControls.Label
    Protected WithEvents btnValidar As System.Web.UI.HtmlControls.HtmlInputButton
    Protected WithEvents btnCancelar As System.Web.UI.HtmlControls.HtmlInputButton
    Protected WithEvents txtUsuario As System.Web.UI.WebControls.TextBox
    Protected WithEvents txtPass As System.Web.UI.WebControls.TextBox
    Protected WithEvents hidAccion As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidPagina As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidMonto As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidUnidad As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidTipoValidacion As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidPerfiles As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidtipoMensaje As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidOpcion As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidDescripcionProceso As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidConcepto As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidModalidad As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidperfil As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidUserValidator As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidTipoA As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidMotivoA As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidTelefono As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidLogin As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidCO As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidVeces As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidAccionDetEnt As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidMigracion As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidPagDCM As System.Web.UI.HtmlControls.HtmlInputHidden
    Protected WithEvents hidNumAttempts As System.Web.UI.HtmlControls.HtmlInputHidden

    'NOTE: The following placeholder declaration is required by the Web Form Designer.
    'Do not delete or move it.
    Private designerPlaceholderDeclaration As System.Object

    Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
        'CODEGEN: This method call is required by the Web Form Designer
        'Do not modify it using the code editor.
        InitializeComponent()
    End Sub

#End Region

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(SIOP_Validar))

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If Request.QueryString("pag") Is Nothing Or Request.QueryString("pag") = "" Then
                Response.Write("<script language='javascript'>parent.top.location.href = '../Inicio.aspx'</script>")
            End If
            If Not IsPostBack Then
                hidPagina.Value = Trim(Request.QueryString("pag"))
                hidPagDCM.Value = Trim(Request.QueryString("paginadcm"))

                hidOpcion.Value = Trim(Request.QueryString("opcion"))
                hidModalidad.Value = Trim(Request.QueryString("modalidad"))

                hidTipoA.Value = Trim(Request.QueryString("tipo"))
                hidMotivoA.Value = Trim(Request.QueryString("motivo"))


                hidDescripcionProceso.Value = Trim(Request.QueryString("descripcion"))
                'hidConcepto.Value = ObtenerValor1FromListaValores(Trim(Request.QueryString("transaccion")), "ListaValidaMontoXTransaccion")
                txtPass.Attributes.Add("onkeypress", "return FC_Enter(event)")


                Me.hidAccionDetEnt.Value = Trim(Request.QueryString("DetEntAccion"))


            End If
            If Me.hidAccion.Value = "V" Then
                Me.hidAccion.Value = ""
                Validar()
            End If
        Catch ex As Exception
            log.Info(String.Format("Error : {0}", ex.Message))
        End Try
    End Sub
    ''' Valida ingreso de usuario

    Private Sub Validar()
        Try
            Dim blnCorrecto As Boolean = False
            Dim blnRetorno As Boolean = False
            Dim sUsuario As String = Trim(txtUsuario.Text)
            Dim sContrasena As String = Trim(txtPass.Text)
            Dim sPagina As String = Trim(hidPagina.Value)
            Dim sMonto As String = Trim(hidMonto.Value)
            Dim sUnidad As String = Trim(hidUnidad.Value)
            Dim strmodalidad As String = Trim(hidModalidad.Value)
            Dim sDescripcionProceso As String = Trim(hidDescripcionProceso.Value)
            Dim resultado As String = ""
            Dim sCodPerfil As String = ""
            Dim sCadenaPerfilesAutorizar As String = ""
            Dim vTipoTelefono As String = ""
            Dim bResultado As Boolean = False
            sCadenaPerfilesAutorizar = HelperLog.ObtenerValorConfig("strOpcPerfilesIngresoExtorno")


            hidUserValidator.Value = sUsuario

            If hidTipoA.Value <> "" And hidCO.Value <> "" Then

                Try
                    If (hidVeces.Value > 1) Then
                        Dim vTelefono As String = String.Empty
                        Dim vMonto As String = String.Empty
                        Dim WebBase = New WebBase
                        Dim strCodTransac As String = String.Empty
                        Dim strvProceso As String = String.Empty
                        If sPagina = "1" Then
                            strCodTransac = ConfigurationManager.AppSettings("strOpcAudPRIA")
                            strvProceso = ConfigurationManager.AppSettings("strOpcAudPRIA_Des_Aut")
                        End If

                        WebBase.registrarAuditoria(strCodTransac, strvProceso, vTelefono, vMonto)
                    End If
                Catch ex As Exception
                    log.Info(String.Format("Error : {0}", ex.Message))
                    hidAccion.Value = "E"
                End Try
            End If

            Dim strEstOkVal As String = ConfigurationManager.AppSettings("gConstKeyStrResultValLogOK")
            Dim strEstCancelVal As String = ConfigurationManager.AppSettings("gConstKeyStrResultValLogCANCEL")

            If sPagina = "1" Then
                blnCorrecto = False
                strmodalidad = ""
                If sMonto = "" Then sMonto = "0"

                sCodPerfil = ConsultarPerfiles(sUsuario, sContrasena, sCadenaPerfilesAutorizar)

                If bResultado Then
                    hidAccion.Value = strEstOkVal
                Else
                    hidAccion.Value = strEstCancelVal
                End If
            End If


        Catch ex As Exception
            log.Info(String.Format("Error {0}", ex.Message))

        End Try
    End Sub

   
    ''' Verifica el usuario y sus perfiles
    ''' <param name="pUsuario"></param>
    ''' <param name="pClave"></param>
    ''' <param name="pCadenaPerfiles"></param>
    ''' <returns>String</returns>

    Private Function ConsultarPerfiles(ByVal pUsuario As String, ByVal pClave As String, ByVal pCadenaPerfiles As String) As String
        Try
            Dim strCodPerfil As String = ""
            Dim arrPerfiles As String() = Trim(pCadenaPerfiles).Split("|"c)
            Dim sArrayPerfiles As String()
            Dim strcodAplicacion As String = ConfigurationManager.AppSettings("CodAplicacion")
            Dim sPerfilAutorizado As String = ""

            Dim cs As New ConsulSeguridad
            Dim idTrans As String = ""
            Dim errorMsg As String = ""
            Dim CodError As String = ""
            Dim codApp As String = ConfigurationManager.AppSettings("CodAplicacion")
            Dim ipApp As String = ConfigurationManager.AppSettings("strWebIpCod")
            Dim nomApp As String = ConfigurationManager.AppSettings("NombreAplicacion")
            Dim lista As ArrayList
            lista = New ArrayList(cs.verificaUsuario(idTrans, ipApp, nomApp, Trim(pUsuario), codApp, errorMsg, CodError))
            If lista.Count() > 0 Then
                Dim item As New Claro.SIOP.Entidades.clbeConsulSeguridad
                item = CType(lista.Item(0), Claro.SIOP.Entidades.clbeConsulSeguridad)
                For i As Integer = 0 To lista.Count - 1
                    item = CType(lista.Item(i), Claro.SIOP.Entidades.clbeConsulSeguridad)
                    strCodPerfil = strCodPerfil & item.PERFCCOD & ","
                Next
                strCodPerfil = strCodPerfil.Substring(0, strCodPerfil.Length - 1)
            Else
                strCodPerfil = ""
            End If

            If strCodPerfil.Length > 0 Then

                sArrayPerfiles = strCodPerfil.Split(","c)
                For Each sPerfilJerarquico As String In arrPerfiles
                    For Each sPerfil As String In sArrayPerfiles
                        If sPerfilJerarquico = sPerfil Then
                            sPerfilAutorizado = sPerfilJerarquico
                            Exit For
                        End If
                    Next
                    If sPerfilAutorizado <> "" Then
                        Exit For
                    End If
                Next
                If sPerfilAutorizado = "" Then
                    sPerfilAutorizado = "0"
                End If
            Else
                sPerfilAutorizado = "0"
            End If

            Return sPerfilAutorizado

        Catch ex As Exception
            log.Info(String.Format("Error : {0}", ex.Message))
            Throw ex
        End Try
    End Function
 


End Class
