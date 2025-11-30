Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios

Imports log4net

Public Class wfrmModificarEstado_OAC
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmDocumentoFinanciar_OAC))

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("LOGIN") Is Nothing And Session("LOGIN_SIAC") Is Nothing Then
            mensaje.Text = "<script language='javascript'>window.open('" & System.Configuration.ConfigurationManager.AppSettings("RutaSite") & "'); window.close();</script>"
            Exit Sub
        Else
            If Not Page.IsPostBack Then
                CargarDatos()
            End If
        End If
    End Sub

    Private Sub CargarDatos()

        Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC

        gvRegistros.DataSource = clbcFinanciamiento_OAC.consultar_Registros_x_Revisar()
        gvRegistros.DataBind()

        If gvRegistros.Rows.Count = 0 Then
            SIOP.Utils.mensaje(Me, "No se encontraron registros en revision.")
        End If

    End Sub

    Protected Sub btnActualizar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnActualizar.Click

        Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC

        Try
            Dim codrespuesta, mensaje As String
            Dim flag As Boolean = False

            For Each registro As GridViewRow In gvRegistros.Rows
                Dim chkselec As CheckBox = CType(registro.FindControl("chkselect"), CheckBox)

                If chkselec.Checked Then
                    clbcFinanciamiento_OAC.Activar_RegistroEnRevision(registro.Cells(1).Text, codrespuesta, mensaje)
                    Utils.WebRegistrarAuditoria("gConstkeyFinanModificar", String.Concat("Se modifico el estado del financiamiento : ", registro.Cells(1).Text))
                    flag = True
                End If

            Next

            If flag = False Then
                SIOP.Utils.mensaje(Me, "Seleccione un registro para actualizar.")
            Else
                CargarDatos()
                SIOP.Utils.mensaje(Me, "Registros modificados.")
            End If

        Catch ex As Exception
            log.Info("wfrmModificarEstado_OAC.aspx - Error en btnActualizar_Click => " & ex.Message)
            SIOP.Utils.mensaje(Me, "Error inesperado al intentar modificar los registros.")
        Finally
            clbcFinanciamiento_OAC = Nothing
        End Try

    End Sub
End Class