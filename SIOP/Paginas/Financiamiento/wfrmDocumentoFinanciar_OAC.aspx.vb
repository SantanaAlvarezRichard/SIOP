Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios

Imports log4net

Public Class wfrmDocumentoFinanciar_OAC
    Inherits System.Web.UI.Page
    Private Shared ReadOnly log As ILog = LogManager.GetLogger(GetType(wfrmDocumentoFinanciar_OAC))


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

        If Not Page.IsPostBack Then

            If Not Session("financiamiento_oac") Is Nothing Then
                'If Not Session("financiamiento_temp") Is Nothing Then
                Dim Entidad_Cliente As New clbeOAC_Financiamiento
                Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC
                Dim Lista_Documentos As New List(Of clbeOAC_Documento)
                Dim mensaje, tipo_servicio As String

                LblTotal.Value = "0.00"
                'Session("financiamiento_oac") = Session("financiamiento_temp")
                Entidad_Cliente = Session("financiamiento_oac")

                txtrazonsocial.Text = Entidad_Cliente.razonsocial_cliente
                txtcodigocliente.Text = Entidad_Cliente.id_cliente

                If Not Entidad_Cliente.estado_financiamiento Is Nothing Then
                    If (Entidad_Cliente.estado_financiamiento <> "REGISTRADO" And Entidad_Cliente.estado_financiamiento <> "PENDIENTE PAGO INICIAL") Or Entidad_Cliente.flag_estado = 1 Then
                        btnAceptar.Enabled = False
                    End If
                End If

                log.Info("Inicia consulta de documentos || id_cliente => " & Entidad_Cliente.id_cliente & " || razon_social => " & Entidad_Cliente.razonsocial_cliente)

                If Entidad_Cliente.origen = SIOPconfig.key(Claro.SIOP.Common.Comunes.SiopConfig.OAC_ORIGEN_SGA) Then
                    tipo_servicio = "101"
                Else
                    tipo_servicio = "REC"
                End If

                Lista_Documentos = clbcFinanciamiento_OAC.consultarDocumentos_a_Financiar_OAC("SIOP", Entidad_Cliente.id_cliente, tipo_servicio, mensaje)

                If mensaje <> "" Then
                    SIOP.Utils.mensaje(Me, mensaje)
                End If

                If Not Lista_Documentos Is Nothing Then
                    lblDocumentosTotales.Text = Lista_Documentos.Count
                End If

                gvMontoAjuste.DataSource = Lista_Documentos
                gvMontoAjuste.DataBind()
                InhabilitarDLDI()
            End If

        End If
        Catch ex As Exception
            log.Info("wfrmDocumentoFinanciar_OAC.aspx - Error en el Load => " & ex.Message)
        End Try

    End Sub

    Private Sub InhabilitarDLDI()
        Dim i As Integer = 0
        Dim valor As String
        Dim ldi As String
        For i = 0 To gvMontoAjuste.Rows.Count - 1
            valor = gvMontoAjuste.DataKeys(i)(0).ToString
            ldi = gvMontoAjuste.DataKeys(i)(1).ToString
            'If i = 0 Or i = 1 Or i = 2 Then
            'gvMontoAjuste.Rows(i).Enabled = True
            'Else
            If valor.Trim.ToString.Equals("DLDI") And ldi = "SI" Then
                gvMontoAjuste.Rows(i).Enabled = False
                gvMontoAjuste.Rows(i).Cells(0).Enabled = False
            Else
                gvMontoAjuste.Rows(i).Enabled = True
            End If
            'End If

        Next

    End Sub

    Private Sub gvMontoAjuste_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMontoAjuste.RowCreated

        If e.Row.RowType = DataControlRowType.Header Then
            Dim chkselectodo As CheckBox = CType(e.Row.FindControl("chkselectodo"), CheckBox)

            If chkselectodo.Checked = True Then
                flagTodos.Value = 1
            Else
                flagTodos.Value = 0
            End If

            chkselectodo.InputAttributes.Add("onclick", "calculartodo(this)")
        End If

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim chkselec As CheckBox = CType(e.Row.FindControl("chkselect"), CheckBox)

            If IsNumeric(e.Row.Cells(6).Text) Then
                'chkselec.InputAttributes.Add("onclick", "calcular(" & Convert.ToDecimal(e.Row.Cells(6).Text).ToString("F2") & ",this)")
                chkselec.InputAttributes.Add("onclick", "calcular(" & Convert.ToDecimal(e.Row.Cells(6).Text) & ",this)")

                txtmontotal.Value = txtmontotal.Value + Convert.ToDecimal(e.Row.Cells(6).Text)

            End If

        End If

    End Sub

    Private Sub gvMontoAjuste_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMontoAjuste.RowDataBound

        Dim Entidad_Cliente As New clbeOAC_Financiamiento
        Entidad_Cliente = Session("financiamiento_oac")

        If e.Row.RowType = DataControlRowType.Header Then
            Dim chkselectodo As CheckBox = CType(e.Row.FindControl("chkselectodo"), CheckBox)

            If chkselectodo.Checked = True Then
                flagTodos.Value = 1
            Else
                flagTodos.Value = 0
            End If

            If Not Entidad_Cliente.estado_financiamiento Is Nothing Then
                If (Entidad_Cliente.estado_financiamiento <> "REGISTRADO" And Entidad_Cliente.estado_financiamiento <> "PENDIENTE PAGO INICIAL") Or Entidad_Cliente.flag_estado = 1 Then
                    chkselectodo.Enabled = False
                End If
            End If

            chkselectodo.InputAttributes.Add("onclick", "calculartodo(this)")
        End If

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim chkselec As CheckBox = CType(e.Row.FindControl("chkselect"), CheckBox)
            'lblDocumentosSeleccionados.Text = 0

            If IsNumeric(e.Row.Cells(6).Text) Then

                If Not Entidad_Cliente.documentos Is Nothing Then

                    If gvMontoAjuste.Rows.Count > 0 Then
                        If Entidad_Cliente.documentos.Count - 1 = gvMontoAjuste.Rows.Count Then
                            CType(gvMontoAjuste.HeaderRow.FindControl("chkselectodo"), CheckBox).Checked = True
                        Else
                            CType(gvMontoAjuste.HeaderRow.FindControl("chkselectodo"), CheckBox).Checked = False
                        End If
                    End If


                    For Each documento As clbeOAC_Documento In Entidad_Cliente.documentos
                        If documento.numero_documento = e.Row.Cells(1).Text Then
                            chkselec.Checked = True
                            lblDocumentosSeleccionados.Text = lblDocumentosSeleccionados.Text + 1
                            LblTotal.Value = Convert.ToDecimal(e.Row.Cells(6).Text) + Convert.ToDecimal(LblTotal.Value)
                        End If
                    Next
                End If

                If Not Entidad_Cliente.estado_financiamiento Is Nothing Then
                    If (Entidad_Cliente.estado_financiamiento <> "REGISTRADO" And Entidad_Cliente.estado_financiamiento <> "PENDIENTE PAGO INICIAL") Or Entidad_Cliente.flag_estado = 1 Then
                        chkselec.Enabled = False
                    End If
                End If

                'chkselec.InputAttributes.Add("onclick", "calcular(" & Convert.ToDecimal(e.Row.Cells(6).Text).ToString("F2") & ",this)")
                chkselec.InputAttributes.Add("onclick", "calcular(" & Convert.ToDecimal(e.Row.Cells(6).Text) & ",this)")

                txtmontotal.Value = txtmontotal.Value + Convert.ToDecimal(e.Row.Cells(6).Text)

            End If
        End If
    End Sub

    Protected Sub btnAceptar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAceptar.Click

        Try

        Dim Lista_Documentos As New List(Of clbeOAC_Documento)
        Dim deuda_acumulada As Decimal
        Dim familia As String = ""
        Dim tipo_producto_no_nd As String = ""
        Dim flag, flag_no_nd As Integer



        For Each registro As GridViewRow In gvMontoAjuste.Rows
            Dim chkselec As CheckBox = CType(registro.FindControl("chkselect"), CheckBox)

            If chkselec.Checked Then

                'si el documento seleccionado es ND (Nota de Debito) entonces no se realiza la validacion de familia
                If registro.Cells(10).Text = "ND" Then
                    Dim Documento As New clbeOAC_Documento

                    Documento.numero_documento = registro.Cells(1).Text
                    Documento.fecha_emision = Convert.ToDateTime(registro.Cells(2).Text)
                    Documento.fecha_vencimiento = Convert.ToDateTime(registro.Cells(3).Text)
                    Documento.moneda = registro.Cells(4).Text.Trim
                    Documento.monto_documento = Convert.ToDecimal(registro.Cells(5).Text)
                    Documento.saldo_pendiente = Convert.ToDecimal(registro.Cells(6).Text)
                    Documento.monto_disputa = Convert.ToDecimal(registro.Cells(7).Text)
                    Documento.tipo_producto = registro.Cells(8).Text
                        Documento.familia = registro.Cells(9).Text.Replace("&nbsp;", "-")
                    Documento.tipo_documento = registro.Cells(10).Text
                    deuda_acumulada += Documento.saldo_pendiente

                    Lista_Documentos.Add(Documento)
                Else

                    If familia = "" Then
                        familia = registro.Cells(9).Text
                    End If


                    If familia = registro.Cells(9).Text Then
                        Dim Documento As New clbeOAC_Documento
 
                        Documento.numero_documento = registro.Cells(1).Text
                        Documento.fecha_emision = Convert.ToDateTime(registro.Cells(2).Text)
                        Documento.fecha_vencimiento = Convert.ToDateTime(registro.Cells(3).Text)
                        Documento.moneda = registro.Cells(4).Text.Trim
                        Documento.monto_documento = Convert.ToDecimal(registro.Cells(5).Text)
                        Documento.saldo_pendiente = Convert.ToDecimal(registro.Cells(6).Text)
                        Documento.monto_disputa = Convert.ToDecimal(registro.Cells(7).Text)
                        Documento.tipo_producto = registro.Cells(8).Text

                        tipo_producto_no_nd = Documento.tipo_producto
                        flag_no_nd = 1

                        Documento.familia = registro.Cells(9).Text.Replace("&nbsp;", "-")
                        Documento.tipo_documento = registro.Cells(10).Text
                        deuda_acumulada += Documento.saldo_pendiente

                        Lista_Documentos.Add(Documento)
                    Else
                        If registro.Cells(10).Text <> "ND" Then
                            'flag = 1 'se escogieron documentos con familias diferentes
                            'Lista_Documentos.Clear()
                            'Exit For
                            SIOP.Utils.mensaje(Me, "Seleccione documentos de la misma familia.")
							
							Dim Documento As New clbeOAC_Documento
 
							Documento.numero_documento = registro.Cells(1).Text
							Documento.fecha_emision = Convert.ToDateTime(registro.Cells(2).Text)
							Documento.fecha_vencimiento = Convert.ToDateTime(registro.Cells(3).Text)
							Documento.moneda = registro.Cells(4).Text.Trim
							Documento.monto_documento = Convert.ToDecimal(registro.Cells(5).Text)
							Documento.saldo_pendiente = Convert.ToDecimal(registro.Cells(6).Text)
							Documento.monto_disputa = Convert.ToDecimal(registro.Cells(7).Text)
							Documento.tipo_producto = registro.Cells(8).Text

							tipo_producto_no_nd = Documento.tipo_producto
							flag_no_nd = 1

							Documento.familia = registro.Cells(9).Text.Replace("&nbsp;", "-")
							Documento.tipo_documento = registro.Cells(10).Text
							deuda_acumulada += Documento.saldo_pendiente

							Lista_Documentos.Add(Documento)
							

                        End If

                    End If


                End If

                

            End If
        Next

        If Lista_Documentos.Count > 0 Then
            Dim Entidad_Cliente As New clbeOAC_Financiamiento
            Entidad_Cliente = Session("financiamiento_oac")


            'Dim clbcFinanciamiento_OAC As New clbcFinanciamiento_OAC

            'Dim mensaje_respuesta As String
            'Dim codigo_respuesta, cant_registrados_sga, cant_vigentes_sga, cant_registrados_bscs, cant_vigentes_bscs, cant_vigentes_per_masivo_sga, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_bscs, cant_vigentes_per_corporativo_bscs As Integer
            'clbcFinanciamiento_OAC.VALIDAR_CANT_FINAN(Entidad_Cliente.numero_documento, codigo_respuesta, mensaje_respuesta, cant_registrados_sga, cant_vigentes_sga, cant_registrados_bscs, cant_vigentes_bscs, cant_vigentes_per_masivo_sga, cant_vigentes_per_corporativo_sga, cant_vigentes_per_masivo_bscs, cant_vigentes_per_corporativo_bscs)

            For Each elemento As clbeOAC_Documento In Lista_Documentos
                If flag_no_nd = 1 Then
                    elemento.tipo_producto = tipo_producto_no_nd
                Else
                    elemento.tipo_producto = "M"
                End If
            Next

            Entidad_Cliente.documentos = Lista_Documentos
            Entidad_Cliente.monto_deuda = deuda_acumulada

            Session("financiamiento_oac") = Entidad_Cliente
            mensaje.Text = "<script language='javascript'>aceptar();</script>"
        Else


            lblDocumentosSeleccionados.Text = 0

            For Each registro As GridViewRow In gvMontoAjuste.Rows
                Dim chkselec As CheckBox = CType(registro.FindControl("chkselect"), CheckBox)

                If IsNumeric(registro.Cells(6).Text) Then

                    If chkselec.Checked = True Then
                        lblDocumentosSeleccionados.Text = lblDocumentosSeleccionados.Text + 1
                    End If

                    chkselec.InputAttributes.Add("onclick", "calcular(" & Convert.ToDecimal(registro.Cells(6).Text) & ",this)")
                End If
            Next

            If flag = 1 Then
                SIOP.Utils.mensaje(Me, "Seleccione documentos de la misma familia.")
            Else
                SIOP.Utils.mensaje(Me, "Seleccione los documentos a financiar.")
            End If

        End If


        Catch ex As Exception
            log.Info("wfrmDocumentoFinanciar_OAC.aspx - Error en btnAceptar_Click => " & ex.Message)
        End Try

    End Sub

End Class