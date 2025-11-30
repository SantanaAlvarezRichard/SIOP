Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios

Imports log4net

Public Class wfrmDetalleDocumento_OAC
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmDocumentoFinanciar_OAC))

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

            If Not Session("financiamiento_oac") Is Nothing Then
                Dim Entidad_Cliente As New clbeOAC_Financiamiento
                Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC

                Dim resultados As DataTable
                Dim codigo_respuesta, NroCuotas, NroDocumentos As Integer
                Dim mensaje_respuesta As String

                Entidad_Cliente = Session("financiamiento_oac")

                log.Info("Inicia consulta de detalle de documentos || id_financiamiento => " & Entidad_Cliente.financiamiento_id)

                resultados = clbcFinanciamiento_OAC.consultar_DetalleDocumento_OAC(Entidad_Cliente.financiamiento_id, NroCuotas, NroDocumentos, codigo_respuesta, mensaje_respuesta)

                If resultados.Rows.Count = 0 Then
                    SIOP.Utils.mensaje(Me, "No se encontraron documentos.")
                End If

                ltrdetalle.Text = "Existen " & NroDocumentos & " documentos repartidos en " & NroCuotas & " cuotas."

                gvMontoAjuste.DataSource = resultados
                gvMontoAjuste.DataBind()

            End If

        End If
    End Sub

End Class