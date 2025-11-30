<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmMantComisiones.aspx.vb" Inherits="SIOP.wfrmMantComisiones" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/ReportControlConcil.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    
    <div class="container-3">
        <div class="myHeader" style="text-align:center;">MANTENIMIENTO DE COMISIONES</div>            
        <div class="separar"></div>

        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

            <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    
                    <fieldset class="filtros-1">
                    <legend>Búsqueda</legend>
                        <div class="separar"></div>

                        <div class="fila">  
                            <div class="textoControl estiloTexto">Entidad :</div>
                            <div class="controlCombo-2">
                                <asp:DropDownList ID="ddlEntidad_v1" runat="server" 
                                                  Width="100%" Font-Size="10px" 
                                                  onchange="javascript:OcultarPopupProgress();" 
                                                  />
                            </div>

                            <div class="textoControl estiloTexto">Servicio :</div>
                            <div class="controlTXT-corto">
                                <asp:DropDownList ID="ddlServicio_v1" runat="server" 
                                                  Width="100%" Font-Size="10px" 
                                                  onchange="javascript:OcultarPopupProgress();" TabIndex="1" 
                                                  />
                            </div>
                            
                            <div class="textoControl estiloTexto">Canal de Pago :</div>
                            <div class="controlCombo-2">
                                <asp:DropDownList ID="ddlTipoMedioPago_v1" runat="server" 
                                                  Width="100%" Font-Size="10px" 
                                                  onchange="javascript:OcultarPopupProgress();" TabIndex="2" 
                                                  />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila">  
                            <div class="textoControl"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnBuscar_v1" runat="server" class="Boton" Height="23px" 
                                            Text="Buscar" Width="100%" TabIndex="3" 
                                            OnClientClick="javascript:EjecutarPopupProgress();" />
                                
                            </div>                 
                            <div class="controlImg"></div>   
                    
                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnNuevo_v1" runat="server" class="Boton" Height="23px" ValidationGroup="v1"
                                            Text="Nuevo" Width="100%" TabIndex="4"
                                            OnClientClick="javascript:OcultarPopupProgress();" />
                            </div> 
                            <div class="controlImg"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnLimpiar_v1" runat="server" class="Boton" Height="23px" 
                                            Text="Limpiar" Width="100%" TabIndex="5"
                                            OnClientClick="javascript:OcultarPopupProgress();" />
                            </div>
                            <div class="controlImg"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnExportar_v1" runat="server" class="Boton" Height="23px" 
                                            Text="Exportar" Width="100%" TabIndex="4" />
                            </div>
                        </div> <!-- fin fila -->
                    </fieldset>  <!--  fin fieldset filtros -->

                    <div class="separar"></div>

                    <fieldset class="fieldsetTabla">
                    <legend>Resultado de la búsqueda</legend>
                        <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                        <div id="idTabla" runat="server" class="panelTabla-4">    
                        <div style="overflow-x:hidden; overflow-y:auto; height:300px; width:100%;"> 

                            <div class="panelTablaReg-4">     

                                <asp:GridView ID="gvListaComisiones_v1" runat="server"
                                              AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              GridLines="Vertical" Width="100%" AllowSorting="True" TabIndex="6" 
                                              DataKeyNames="pIdCom,pIdEntidad,pDescripEntidad,pIdServicio,pDescripServicio,pIdMedioPago,pDescripMedioPago,pValorComision,pEstado,pUsuario,pFechaMod" 
                                              onMouseOver="javascript:OcultarPopupProgress()" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                    <HeaderStyle CssClass="MyDataGridHeader" />
                                    
                                    <Columns>      
                                        <asp:BoundField HeaderText="Código" DataField="pIdCom">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod Entidad" DataField="pIdEntidad" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="105px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Entidad" DataField="pDescripEntidad">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod Servicio" DataField="pIdServicio" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="105px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Servicio" DataField="pDescripServicio">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="130px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="ID Canal de Pago" DataField="pIdMedioPago" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="105px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Canal de Pago" DataField="pDescripMedioPago">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Valor" DataField="pValorComision">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Usuario Mod." DataField="pUsuario">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Mod." DataField="pFechaMod">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>                                        

                                        <asp:BoundField DataField="pEstado" HeaderText="Estado Des" Visible="False" />
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk" runat="server" Enabled="False" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                        </asp:TemplateField>
                                
                                        <asp:TemplateField HeaderText="Modificar">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnModificar" runat="server" Height="17px" 
                                                    ImageUrl="~/images/modificar.png" TabIndex="6" 
                                                    onclick="imgBtnModificar_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Eliminar">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnEliminar" runat="server" 
                                                    ImageUrl="~/images/eliminar.gif" TabIndex="7" 
                                                    onclick="imgBtnEliminar_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:TemplateField>
                                
                                    </Columns>                
                                
                                    <EmptyDataTemplate>
                                        <em>No existe información a mostrar.</em>
                                    </EmptyDataTemplate>
                                
                                    <PagerStyle CssClass="pagerStyle"/>
                                    <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />   
                                    <SelectedRowStyle BackColor="#009999" ForeColor="#CCFF99" />                                
                                </asp:GridView>     
                           
                            </div> <!--  fin div panelTablaReg  -->
                             
                        </div><!-- fin overflow -->
                        </div> <!--  fin div panelTabla  -->

                        <div class="separar"></div>

                    </fieldset>

                </asp:View>

                <asp:View ID="View2" runat="server">

                    <fieldset class="filtros-6">
                    <legend></legend>
                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">Código :</div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtCodigo_v2" runat="server" Width="100%" ReadOnly="True" MaxLength="4" TabIndex="7" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Entidad :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlEntidad_v2" runat="server" Width="100%" TabIndex="8" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Servicio :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlServicio_v2" runat="server" Width="100%" TabIndex="9" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Canal de Pago :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlTipoMedioPago_v2" runat="server" Width="100%" TabIndex="10" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Valor :</div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtValor_v2" runat="server" Width="100%" TabIndex="11" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Estado :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlEstado_v2" runat="server" Width="100%" TabIndex="12" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnGuardar_v2" runat="server" class="Boton" Height="23px" 
                                            Text="Guardar" Width="100%" TabIndex="13" ValidationGroup="v2" />
                            </div>                 
                            <div class="controlImg"></div>   
                    
                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnCancelar_v2" runat="server" class="Boton" Height="23px" 
                                            Text="Cancelar" Width="100%" TabIndex="14" />
                            </div> 
                        </div> <!-- fin fila -->
                    </fieldset> <!--  fin fieldset filtros -->

                </asp:View>
            </asp:MultiView>

            <div id="datosMod" runat="server" class="infoMod">
                <div class="textoUltimaMod estiloTexto">ÚLTIMA MODIFICACIÓN</div>
                
                <div class="textoMod estiloTexto alinearDer">
                    <asp:Label ID="lblUser" runat="server" Text="Usuario : "></asp:Label>
                </div>
                <div class="textoMod estiloTexto">
                    <asp:Label ID="lblResulUser" runat="server" Text=""></asp:Label>
                </div>    

                <div class="textoMod estiloTexto alinearDer">
                    <asp:Label ID="lblFechaMod" runat="server" Text="Fecha : "></asp:Label>
                </div>
                <div class="textoMod estiloTexto fechaMod">
                    <asp:Label ID="lblResulFechaMod" runat="server"></asp:Label>
                </div>
            </div> <!-- fin fila -->
                       
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                         TargetControlID="txtCodigo_v2"
                                         FilterType="Numbers" />            
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                        ErrorMessage="Seleccione Entidad." 
                                        ControlToValidate="ddlEntidad_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" 
                                        TabIndex="11" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                        ErrorMessage="Seleccione Servicio." 
                                        ControlToValidate="ddlServicio_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                        ErrorMessage="Seleccione Medio de Pago." 
                                        ControlToValidate="ddlTipoMedioPago_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" 
                                        ErrorMessage="Ingrese valor." 
                                        ControlToValidate="txtValor_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                        ErrorMessage="Seleccione Estado." 
                                        ControlToValidate="ddlEstado_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaPago_IngresoPago" runat="server"
                                          TargetControlID="RequiredFieldValidator1" 
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server"
                                          TargetControlID="RequiredFieldValidator2"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server"
                                          TargetControlID="RequiredFieldValidator4"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server"
                                          TargetControlID="RequiredFieldValidator5"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender4" runat="server"
                                          TargetControlID="RequiredFieldValidator3"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />

            <input id="hddOpcion" type="hidden" runat="server" />
            <input id="hddEstado" type="hidden" runat="server" />
            <input id="hddIdEntidad" type="hidden" runat="server" />
            <input id="hddIdServicio" type="hidden" runat="server" />
            <input id="hddIdMedioPago" type="hidden" runat="server" />

            <!-- POPUP CONFIRMACION *****************************************************************-->
            <div id="pnlSeleccionarArchivo" class="CajaDialogo-3" style="display:none;">            
                <h2>¿Desea eliminar?</h2>

                <div class="filaPanel">
                    <div class="textoControl estiloTexto textoCab">Código :</div>
                    <div class="textoControl estiloTexto textoDet">
                        <asp:Label ID="lblCodigo_popup" runat="server" Text=""></asp:Label>
                    </div>
                </div>

                <div class="filaPanel" style="text-align:center">
                    <div class="textoControl estiloTexto textoCab">Entidad :</div>
                    <div class="textoControl estiloTexto textoDet">
                        <asp:Label ID="lblEntidad_popup" runat="server"></asp:Label>
                    </div>
                </div>

                <div class="filaPanel" style="text-align:center">
                    <div class="textoControl estiloTexto textoCab">Servicio :</div>
                    <div class="textoControl estiloTexto textoDet">
                        <asp:Label ID="lblServicio_popup" runat="server"></asp:Label>
                    </div>
                </div>

                <div class="filaPanel" style="text-align:center">
                    <div class="textoControl estiloTexto textoCab">Canal de Pago :</div>
                    <div class="textoControl estiloTexto textoDet">
                        <asp:Label ID="lblMedioPago_popup" runat="server"></asp:Label>
                    </div>
                </div>

                <div class="filaPanel" style="text-align:center">
                    <div class="textoControl estiloTexto textoCab">Valor :</div>
                    <div class="textoControl estiloTexto textoDet">
                        <asp:Label ID="lblValor_popup" runat="server"></asp:Label>
                    </div>
                </div>
                
                <div class="filaBotonesPopup">  
                    <div class="textoControl textoCab"></div>
                    <div class="controlBtnFiltro btnSiNo">
                        <asp:Button ID="btnSi_popup" runat="server" Text="Si" class="Boton" 
                                    Width="100%" Height="23px" OnClientClick="javascript:EjecutarPopupProgress();"  />                          
                    </div>   
                    <div class="controlImg" style="width:20px;"></div>

                    <div class="controlBtnFiltro btnSiNo">
                        <asp:Button ID="btnNo_popup" runat="server" Text="No" class="Boton" 
                                    Width="100%" Height="23px" OnClientClick="javascript:OcultarPopupProgress();"  />                    
                    </div>                
                </div>
          
                <asp:ModalPopupExtender ID="mpeSeleccion" runat="server" 
                                        TargetControlID="hddEstado"
                                        PopupControlID="pnlSeleccionarArchivo" 
                                        BackgroundCssClass="FondoAplicacion" 
                                        Enabled="false" />

                <div class="separar"></div>
                      
            </div> <!-- fin POPUP PROCESO DE AJUSTE -->             
            <!-- ********************************************************************************************-->

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExportar_v1"  />
        </Triggers>
        </asp:UpdatePanel>

    </div>

    <!-- ********************************************************************************************-->       
    <!-- SALIDA DEL POPUP PROCESANDO -->
    <!-- ********************************************************************************************-->       
    <asp:Panel ID="pnlProcesando" runat="server" CssClass="modalPopup">
		<asp:UpdateProgress ID="updateProcesando" DisplayAfter="0" runat="server">
			<ProgressTemplate>
				<div style="position:relative; text-align:center; width:120px; height:50px;">
				    <br />
                    <img alt="Procesando" src="../../images/loading.gif" 
                         style="vertical-align: middle; line-height:30px; ">&nbsp;&nbsp; Procesando ...</img>
				</div>
			</ProgressTemplate>
		</asp:UpdateProgress>
    </asp:Panel>

    <asp:ModalPopupExtender ID="ModalProgress" runat="server" 
                            TargetControlID="pnlProcesando"
		                    BackgroundCssClass="modalBackground" 
                            PopupControlID="pnlProcesando" />
    <!-- ********************************************************************************************--> 

    <script type ="text/javascript">

        function mpeSeleccionOnOk() {
        }

        function mpeSeleccionOnCancel() {

        }

        function EjecutarPopupProgress() {
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq);
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);
        }

        function OcultarPopupProgress() {
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(endReq);
        }

        function beginReq(sender, args) {
            // mostrar popup de progreso
            $find(ModalProgress).show();
        }

        function endReq(sender, args) {
            // ocultar popup de progreso
            $find(ModalProgress).hide();
        }

        var ModalProgress = '<%=ModalProgress.ClientID %>';
        var mpeSeleccion = '<%=mpeSeleccion.ClientID %>';

        function CancelClick() {
        }

    </script>

</asp:Content>
