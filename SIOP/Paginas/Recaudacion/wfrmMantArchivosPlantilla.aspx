<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmMantArchivosPlantilla.aspx.vb" Inherits="SIOP.wfrmMantArchivosPlantilla" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/Reproc.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/ReportControlConcil.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>    

    <div class="container-3">
        <div class="myHeader" style="text-align:center;">MANTENIMIENTO DE ARCHIVOS - PLANTILLA</div>            
        <div class="separar"></div>

        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

            <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    
                    <fieldset class="filtros-1">
                    <legend>Búsqueda</legend>
                        <div class="separar"></div>

                        <div class="fila">  
                            <div class="textoControl estiloTexto" style="display:none;">Código :</div>
                            <div class="controlTXT-corto" style="display:none;">                       
                                <asp:TextBox ID="txtCodigo_v1" runat="server" Width="100%" Font-Size="10px" MaxLength="5" />
                            </div>

                            <div class="textoControl estiloTexto">Nombre Archivo :</div>
                            <div class="controlTXT">                       
                                <asp:TextBox ID="txtNombreArchivo_v1" runat="server" Width="100%" Font-Size="10px" MaxLength="50" TabIndex="1" />
                            </div>    
                            
                            <div class="textoControl estiloTexto">Tipo de Archivo :</div>
                            <div class="controlTXT-corto">
                                <asp:DropDownList ID="ddlTipoArchivo_v1" runat="server" Width="100%" TabIndex="9" Font-Size="10px" />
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
                    </fieldset> <!--  fin fieldset filtros -->

                    <div class="separar"></div>

                    <fieldset class="fieldsetTabla" style="height:400px;">
                    <legend>Resultado de la búsqueda</legend>
                        <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                        <div id="idTabla" runat="server" class="panelTabla-4">    
                        <div style="overflow-x:hidden; overflow-y:auto; width:100%;"> 

                            <div class="panelTablaReg-4">     

                                <asp:GridView ID="gvListaCabArchivo_v1" runat="server" AllowPaging="true"
                                              AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              GridLines="Vertical" Width="100%" TabIndex="6" PageSize="10"
                                              DataKeyNames="pCabArchivoID,pIdEntidad,pDescripEntidad,pNombreArchivo,pRuta,pRutaWindows,pFlgTipoEstructura,pUsuario,pFechaMod,pEstado,pFormatoFec,pFormatoFecReg,pFlagHora,pFlagFechaCab,pCtaCorr,pUsuarioMod,pFechaCre,pFlgidt,pFlgDet,pLDet,pTipMon,pTipoPago" 
                                              onMouseOver="javascript:OcultarPopupProgress()" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                    <HeaderStyle CssClass="MyDataGridHeader" />
                        
                                    <Columns>      
                                        <asp:BoundField HeaderText="Código" DataField="pCabArchivoID" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Entidad" DataField="pIdEntidad" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="0px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Entidad" DataField="pDescripEntidad">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="150px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Nomb. Archivo" DataField="pNombreArchivo">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="180px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Ruta" DataField="pRuta">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="200px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Ruta Windows" DataField="pRutaWindows">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Tipo" DataField="pFlgTipoEstructura">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Usuario Cre." DataField="pUsuario">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Cre." DataField="pFechaCre">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Usuario Mod." DataField="pUsuarioMod">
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
                                            <HeaderStyle BackColor="#B8DBFE" />
                                        </asp:TemplateField>

                                        <asp:BoundField HeaderText="Formato Fecha" DataField="pFormatoFec" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Formato Fecha Reg." DataField="pFormatoFecReg" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Flag Hora" DataField="pFlagHora" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Flag Fecha Cab." DataField="pFlagFechaCab" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cta. Corriente" DataField="pCtaCorr" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>


                                        <asp:TemplateField HeaderText="Modificar">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnModificar" runat="server" Height="17px" 
                                                    ImageUrl="~/images/modificar.png" TabIndex="6" 
                                                    onclick="imgBtnModificar_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            <HeaderStyle BackColor="#B8DBFE" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Eliminar">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnEliminar" runat="server" 
                                                    ImageUrl="~/images/eliminar.gif" TabIndex="7" 
                                                    onclick="imgBtnEliminar_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            <HeaderStyle BackColor="#B8DBFE" />
                                        </asp:TemplateField>
                                
                                    </Columns>                
                                    <PagerTemplate>
                                        <div class="pieTabla">
                                            <div class="textoPieTabla estiloTexto">
                                                Cambiar de Página :
                                            </div>
                                            <div class="controlPieTabla">
                                                <asp:ImageButton ID="imgBtnFirst" runat="server" CommandArgument="First" CommandName="Page" ImageAlign="Middle" ImageUrl="~/images/resultset_first.png" ToolTip="Primera página-ImgButton" />
                                                <asp:ImageButton ID="imgBtnPrevious" runat="server" CommandArgument="Prev" CommandName="Page" ImageAlign="Middle" ImageUrl="~/images/resultset_previous.png" Text="" ToolTip="Página Anterior" />
                                                <asp:ImageButton ID="imgBtnNext" runat="server" CommandArgument="Next" CommandName="Page" ImageAlign="Middle" ImageUrl="~/images/resultset_next.png" Text="" ToolTip="Página siguiente" />
                                                <asp:ImageButton ID="imgBtnLast" runat="server" CommandArgument="Last" CommandName="Page" ImageAlign="Middle" ImageUrl="~/images/resultset_last.png" Text="" ToolTip="Última página" />
                                            </div>
                                            <div class="textoPieTabla estiloTexto" style="width: 100px; text-align: right; padding-right: 5px;">
                                                Ir a página :
                                            </div>
                                            <div class="controlPieTabla">
                                                <asp:DropDownList ID="paginasDropDownList_consulta" runat="server" AutoPostBack="true" OnSelectedIndexChanged="GoPage_consulta" Style="vertical-align: middle" Width="60px">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="textoPieTabla estiloTexto">
                                                Cantidad de páginas :
                                            </div>
                                            <div class="controlPieTabla estiloTexto">
                                                <asp:Label ID="lblTotalNumerosPaginas_consulta" runat="server" Text="0" Width="30px"
                                                    Font-Size="Small"></asp:Label>
                                            </div>
                                        </div>
                                    </PagerTemplate>
                                    <EmptyDataTemplate>
                                        <em>No existe información a mostrar.</em>
                                    </EmptyDataTemplate>
                                
                                    <PagerStyle CssClass="pagerStyle"/>
                                    <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                </asp:GridView>     
                           
                            </div> <!--  fin div panelTablaReg  -->
                             
                        </div><!-- fin overflow -->
                        </div> <!--  fin div panelTabla  -->

                        <div class="separar"></div>

                    </fieldset>
                    
                </asp:View>

                <asp:View ID="View2" runat="server">

                    <fieldset style="height: 420px;">
                    <legend></legend>
                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">
                                <asp:Label ID="lblCodigo_v2" runat="server" Width="100%" Text="Código :" Visible="false"/>
                            </div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtCodigo_v2" runat="server" Width="100%" ReadOnly="True" MaxLength="4" TabIndex="7" Font-Size="10px" Enabled="false" Visible="false"/>
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Entidad :</div>
                            <div class="controlTXT">                       
                                <div class="controlCombo-2">                       
                                    <asp:DropDownList ID="ddlEntidad_v2" runat="server" Width="100%" TabIndex="8" 
                                        AutoPostBack="true" Font-Size="10px" />
                                </div>
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Nombre Archivo :</div>
                            <div class="controlTXT" style="height:20px;">                       
                                <asp:TextBox ID="txtNombreArchivo_v2" runat="server" Width="100%" MaxLength="100" Font-Size="10px" TabIndex="10" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto" style="display:none;">
                            <div class="textoControl estiloTexto">Ruta Linux :</div>
                            <div class="controlTXT-largo">                       
                                <asp:TextBox ID="txtRutaLinux_v2" runat="server" Width="100%" MaxLength="200" ClientIDMode="Static"
                                    Font-Size="10px" TabIndex="11" Enabled="False" style="text-transform:none;"/>
                            </div>
                            <div class="chk">
                                <asp:CheckBox ID="chkRutaLinux" runat="server" onclick="ValidacionCheck(this, 'txtRutaLinux_v2');" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto" style="display:none;">
                            <div class="textoControl estiloTexto">Ruta Windows :</div>
                            <div class="controlTXT-largo">                       
                                <asp:TextBox ID="txtRutaWindows_v2" runat="server" Width="100%" MaxLength="200" ClientIDMode="Static" 
                                    Font-Size="10px" TabIndex="12" Enabled="False" style="text-transform:none;"/>
                            </div>
                            <div class="chk">
                                <asp:CheckBox ID="chkRutaWindows" runat="server" onclick="ValidacionCheck(this, 'txtRutaWindows_v2');" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">Formato Fecha :</div>                            
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlFormatoFecha_v2" runat="server" Width="100%" TabIndex="14" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">Formato Fecha Reg. :</div>                            
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlFormatoFechaReg_v2" runat="server" Width="100%" TabIndex="14" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">Flag Hora :</div>                            
                            <div class="chk">
                                <asp:CheckBox ID="chkFlagHora" runat="server" AutoPostBack="true" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">Ubicación Fecha Pago:</div>                            
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlUbicacionFechaPago_v2" runat="server" Width="100%" TabIndex="14" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">Cta. Corriente :</div>
                            <div class="controlTXT">                       
                                <asp:TextBox ID="txtCtaCorriente_v2" runat="server" Width="100%" MaxLength="30" 
                                    TabIndex="7" Font-Size="10px" Enabled="False" />
                            </div>
                            <div class="chk">
                                <asp:CheckBox ID="chkCtaCorriente" runat="server" AutoPostBack="true" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Tipo de Archivo :</div>
                            <div class="controlCombo-2">  
                                <asp:DropDownList ID="ddlTipoArchivo_v2" runat="server" Width="100%" TabIndex="9" Font-Size="10px" />                                 
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Flag Cabezario :</div>
                            <div class="controlCombo-2">  
                                <asp:DropDownList ID="ddlFlagIDT_det" runat="server" Width="100%" TabIndex="9" Font-Size="10px" />                                 
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Flag Detalle :</div>
                            <div class="controlCombo-2">  
                                <asp:DropDownList ID="ddlFlagDetalle_det" runat="server" Width="100%" TabIndex="9" Font-Size="10px" onchange="javascript:f_limpiarCaja();"/>                                 
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Descripción Detalle :</div>
                            <div class="controlCombo-2">  
                                <asp:TextBox ID="txtDetalledet_det" runat="server"></asp:TextBox>
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Tipo Moneda :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlTipoMon_v2" runat="server" Width="100%" TabIndex="14" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                           <div class="fila-corto">
                            <div class="textoControl estiloTexto">Tipo Pago :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlTipPago_v2" runat="server" Width="100%" TabIndex="14" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Estado :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlEstado_v2" runat="server" Width="100%" TabIndex="15" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnGuardar_v2" runat="server" class="Boton" Height="23px" 
                                            Text="Guardar" Width="100%" TabIndex="16" ValidationGroup="v2" 
                                            OnClientClick="javascript:EjecutarPopupProgress();" />
                            </div>                 
                            <div class="controlImg"></div>   
                    
                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnCancelar_v2" runat="server" class="Boton" Height="23px" 
                                            Text="Cancelar" Width="100%" TabIndex="17" />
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


            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                         TargetControlID="txtCodigo_v1" 
                                         FilterType="Numbers" />                                
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                         TargetControlID="txtCodigo_v2"
                                         FilterType="Numbers" />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                         TargetControlID="txtNombreArchivo_v1"
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom" ValidChars="_-ñÑ"/>
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                         TargetControlID="txtNombreArchivo_v2"
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom" ValidChars="_-ñÑ"/>
			<asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                         TargetControlID="txtRutaLinux_v2"
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom" ValidChars="._-/\: " />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                         TargetControlID="txtRutaWindows_v2"
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom" ValidChars="._-/\: " />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                                         TargetControlID="txtCtaCorriente_v2"
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom" ValidChars="-" />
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
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                        ErrorMessage="Ingrese Nombre Archivo." 
                                        ControlToValidate="txtNombreArchivo_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                        ErrorMessage="Ingrese Ruta Linux." 
                                        ControlToValidate="txtRutaLinux_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" 
                                        ErrorMessage="Ingrese Ruta Windows." 
                                        ControlToValidate="txtRutaWindows_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
                                        ErrorMessage="Seleccione Estado." 
                                        ControlToValidate="ddlEstado_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" 
                                        ErrorMessage="Seleccione formato de fecha." 
                                        ControlToValidate="ddlFormatoFecha_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" 
                                        ErrorMessage="Seleccione formato de fecha registro." 
                                        ControlToValidate="ddlFormatoFechaReg_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" TabIndex="12" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" 
                                        ErrorMessage="Seleccione ubicación fecha de pago." 
                                        ControlToValidate="ddlUbicacionFechaPago_v2" 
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
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server"
                                          TargetControlID="RequiredFieldValidator3"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server"
                                          TargetControlID="RequiredFieldValidator4"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender4" runat="server"
                                          TargetControlID="RequiredFieldValidator5"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender5" runat="server"
                                          TargetControlID="RequiredFieldValidator6"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender6" runat="server"
                                          TargetControlID="RequiredFieldValidator7"
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender7" runat="server"
                                          TargetControlID="RequiredFieldValidator8"
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender8" runat="server"
                                          TargetControlID="RequiredFieldValidator9"
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />

            <input id="hddOpcion" type="hidden" runat="server" />            
            <asp:HiddenField ID="hddEstado" runat="server" Value="" />

            <!-- POPUP CONFIRMACION *****************************************************************-->
            <div id="pnlSeleccionarArchivo" class="CajaDialogo-2" style="display:none;height:235px;width:360px;">            
                <h2>¿Desea eliminar?</h2>

                <table style="width:100%;">
                    <tr class="filaPanel" style="display:none;">
                        <td class="textoControl estiloTexto" style="width:30%;">Código :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:65%;">
                            <asp:Label ID="lblCodigo_popup" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:30%;">Entidad :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:65%;">
                            <asp:Label ID="lblEntidad_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:30%;">Nomb. Archivo :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:65%;">
                            <asp:Label ID="lblNombArchivo_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:30%;">Ruta Linux :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:65%;">
                            <asp:Label ID="lblRutaLinux_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:30%;">Ruta Windows :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:65%;">
                            <asp:Label ID="lblRutaWindows_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:30%;">Tipo Archivo :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:65%;">
                            <asp:Label ID="lblTipoArchivo_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr style="text-align:center;">
                        <td colspan="2">
                            <asp:Button ID="btnSi_popup" runat="server" class="Boton" Height="23px" 
                                OnClientClick="javascript:EjecutarPopupProgress();" Text="Si" Width="80px" />
                            <asp:Button ID="btnNo_popup" runat="server" class="Boton" Height="23px" 
                                OnClientClick="javascript:OcultarPopupProgress();" Text="No" Width="80px" />
                        </td>
                    </tr>
 
                </table>
          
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

   <script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
    <script type ="text/javascript">

        var P_EXPORTAR = 0;
        var P_DESCRIPCION = ''
        var P_VENTA = ''
        $(document).ready(function () {
            initializeEvent();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(initializeEvent);
        });

        function initializeEvent() {
            $('#MainContent_txtNombreArchivo_v1').keyup(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_DESCRIPCION == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
            });
            $('#MainContent_ddlTipoArchivo_v1').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_VENTA == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
            });
            $('#MainContent_btnBuscar_v1').click(function () {
                P_DESCRIPCION = String($('#MainContent_txtNombreArchivo_v1').val()).trim().toUpperCase();
                P_VENTA = String($('#MainContent_ddlTipoArchivo_v1').val()).trim().toUpperCase();
                P_EXPORTAR = 0;
            });
            $('#MainContent_btnExportar_v1').click(function () {
                if (!ValidaGrilla()) {
                    return false;
                }
                if (P_EXPORTAR == 1) {
                    var msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                    alert(msg);
                    return false;
                }
            });
        }


        function ValidaGrilla() {

            var filas;
            var cantidad;
            cantidad = 0;
            filas = document.getElementById('<%=gvListaCabArchivo_v1.ClientID %>')

            if (filas == null) {
                alert("No existe información para exportar.");
                return false;
            }

            cantidad = filas.rows.length;

            if (cantidad < 2) {
                alert("No existe información para exportar.");
                return false;
            }

            return true;
        }


        function f_limpiarCaja() {
            
            var ddlFlagDetalle = document.getElementById('<%=ddlFlagDetalle_det.ClientID %>');
            var cajaDetalle = document.getElementById('<%=txtDetalledet_det.ClientID %>');
            if (ddlFlagDetalle.value != "1") {

                cajaDetalle = document.getElementById('<%=txtDetalledet_det.ClientID %>');
                cajaDetalle.value = "";
                cajaDetalle.disabled = true;

            }
            else {

                cajaDetalle = document.getElementById('<%=txtDetalledet_det.ClientID %>');
                cajaDetalle.disabled = false;
            }

        }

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

        function ValidacionCheck(objCheck, txtbox) {
            if (objCheck.checked) {
                document.getElementById(txtbox).removeAttribute("disabled");
                document.getElementById(txtbox).setAttribute("enabled", "enabled");
            } else {
                document.getElementById(txtbox).removeAttribute("enabled");
                document.getElementById(txtbox).setAttribute("disabled", "disabled");
            }
        }

    </script>

</asp:Content>
