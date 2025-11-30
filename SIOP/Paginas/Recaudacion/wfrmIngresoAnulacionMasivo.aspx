<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmIngresoAnulacionMasivo.aspx.vb" Inherits="SIOP.wfrmIngresoAnulacionMasivo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/jquery-ui.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/paginas/IngresoAnulacionRecargasMasivas.css" rel="stylesheet" type="text/css" />  
    <script src="../../Scripts/jquery/jquery.js" type="text/javascript"></script>
    <script src="../../Scripts/jquery/jquery-ui.js" type="text/javascript"></script>   
    <script src="../../Scripts/paginas/JsIngresoAnulacionRecargasMasivas.js" type="text/javascript"></script>

    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/Reproc.css" rel="stylesheet" type="text/css" />    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<asp:ScriptManager ID="smIngreAnul" runat="server" EnablePartialRendering="true">
</asp:ScriptManager>

<div class="container-4"  >
      <div class="myHeader">
       INGRESO / ANULACION DE RECARGAS MASIVAS
      </div>     
      <p></p>
      <div class="container" id="containerBoostrap">
            <!-- Accordion -->
            <div id="accordion">
	            <h3>Carga de Archivo</h3>
	            <div id="divCargaMasiva"> 
                        <fieldset class="scheduler-border">
                        <legend class="scheduler-border">CARGA DE ARCHIVOS</legend>
                        <div class="control-group">                     
                            <table border="0">
                                <tr>
                                    <td colspan="2">
                                        <label class="label_body">Tipo de Ajuste: </label>                                    
                                        <asp:DropDownList ID="ddlTipoAjuste" runat="server" TabIndex="9" Font-Size="10px" 
                                            ClientIDMode="Static" >
                                        </asp:DropDownList> 
                                    </td>
                                    <td>
                                        <label class="label_body" >Canal: </label>                                    
                                        <asp:DropDownList ID="ddlCanal" runat="server"  TabIndex="9" Font-Size="10px"
                                         ClientIDMode="Static" AutoPostBack="True" >
                                        </asp:DropDownList>
                                    </td>
                                </tr> 
                                <tr>
                                <td colspan="3"> 
                                </td>
                                </tr>                         
                                <tr>
                                    <td>
                                        <label class="label_body">Adjunto: </label>
                                        &nbsp;
                                    </td>
                                    <td class="distancia_boton">                                                                                                                                                        
                                        <input id="fldArchivo" style="width: 431px; height: 22px" ClientIDMode="Static"
                                        type="file" size="52" accept=".txt" name="fldArchivo" runat="server" /> </br>
                                        <asp:Label ID="lblFile" runat="server"  ClientIDMode="Static" Font-Size="8px" 
                                            Visible="False"></asp:Label>                                            
                                    </td>     
                                    <td >                    
                                        <asp:Button ID="btnCargar" runat="server" class="Boton" Height="23px" Text="CARGAR"
                                         OnClientClick="if(!fnc_ValidaSeleccion()){return false;}"
                                         Width="110px" TabIndex="3" />
                                    </td>
                                </tr>
                                </table>
                        </div>
                        </fieldset>
                        <fieldset class="scheduler-border">
                            <legend class="scheduler-border">LISTA DE PROCESOS</legend>
                            <div class="control-group">                                
                                <asp:UpdatePanel ID="upd" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                  
                                <div id="pagerGrilla" class="cssDatosGrillaCargaMasiva">                                    
                                    <asp:GridView ID="gvCargaIngreAnul" runat="server" 
                                        ClientIDMode="Static"
                                        AutoGenerateColumns="True" BackColor="White" BorderColor="#C9DFFD" BorderStyle="None"
                                        BorderWidth="1px" CaptionAlign="Left" CellPadding="5" PageSize="5" GridLines="Vertical"
                                        Width="100%" TabIndex="6"   >
                                        <AlternatingRowStyle BackColor="#E2F0FE" />
                                        <HeaderStyle BackColor="#B8DBFE" Font-Bold="True" ForeColor="#003399" Font-Names="Verdana"
                                            Font-Size="7.5pt" BorderWidth="1px" BorderColor="#95b7f3" BorderStyle="Solid"    />
                                        <RowStyle HorizontalAlign="Center" Font-Size="X-Small" Font-Names="Arial" ForeColor="#4A3C8C" />                                                                              
                                        <Columns>
                                            <asp:TemplateField HeaderText="Todo" HeaderStyle-HorizontalAlign="Center">
                                                <HeaderTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text="Todo"></asp:Label>
                                                    <asp:CheckBox ID="chkSelectorTodo"  ClientIDMode="Static" runat="server" />
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelector" runat="server" />
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <em>No existe información a mostrar.</em>
                                        </EmptyDataTemplate> 
                                        <PagerStyle CssClass="pagerStyle" />                                
                                        <SelectedRowStyle BackColor="#009999" ForeColor="#CCFF99" />
                                    </asp:GridView>
                                </div>
                                
                                 <div class="pagerStyle">
                                    <DIV class="pieTabla SpaceFooter">
                                        <div class="textoPieTabla estiloTexto">Cambiar de Página : </div>
                                        <div class=controlPieTabla>
                                            <input title="Primera página-ImgButton" align="middle" id="imgBtnFirst"
                                                    type="image" src="../../images/resultset_first.png">
                                            <input title="Página Anterior" align="middle" id="imgBtnAnterior"
                                                    type="image" src="../../images/resultset_previous.png"> 
                                            <input title="Página siguiente" align="middle" id="imgBtnSiguiente" 
                                                    type="image" src="../../images/resultset_next.png"> 
                                            <input title="Última página" align="middle" id="imgBtnLast" 
                                                    type="image" src="../../images/resultset_last.png"> 
                                        </div>
                                        <div class="textoPieTabla estiloTexto" style="WIDTH: 45px; TEXT-ALIGN: right; PADDING-RIGHT: 5px">Página : </div>
                                        <div class=controlPieTabla>
                                            <select id="ddlNroPagina" style="WIDTH: 50px; VERTICAL-ALIGN: middle">                                                        
                                            </select>
                                        </div>
                                        <div class="textoPieTabla estiloTexto">Tamaño de página: </div>
                                        <div class=controlPieTabla>                                                
                                            <asp:DropDownList ID="ddlTamanoPagina" ClientIDMode="Static"  runat="server" style="WIDTH: 60px; VERTICAL-ALIGN: middle" >
                                            </asp:DropDownList>
                                        </div>
                                        <div class="controlPieTabla estiloTexto" style="FLOAT: right">
                                            <span style="FONT-SIZE: small; WIDTH: 30px; DISPLAY: inline-block">
                                                <label id="lblnroPagina">1</label>
                                            </span> 
                                            de <span style="FONT-SIZE: small; WIDTH: 30px; DISPLAY: inline-block">
                                                <label id="lblnroPaginaTotal">1</label>
                                            </span> 
                                        </div>
                                        <div class="textoPieTabla estiloTexto" style="FLOAT: right; TEXT-ALIGN: right">Página : </div>
                                     </DIV>
                                </div>                                
                                 <table border="0">
                                <tr>
                                    <td>
                                        <asp:Button ID="btnProcesar" runat="server" class="Boton" Height="23px" 
                                        OnClientClick="Open_Modal_Loading();" Text="PROCESAR" Width="110px" />
                                    </td>
                                    <td style="width: 80%;">
                                    </td>
                                    <td>
                                        <asp:Button ID="btnCancelar" runat="server" class="Boton" Height="23px" 
                                            Text="CANCELAR" Width="110px" onclientclick="Resetear_ddlNroPagina();" />
                                    </td>
                                </tr>
                                </table>

                                </ContentTemplate>
                                <Triggers>                                       
                                    <asp:PostBackTrigger ControlID="btnCargar" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlCanal" EventName="SelectedIndexChanged" />
                                    <asp:AsyncPostBackTrigger ControlID="btnCancelar" EventName="click" />
                                    <asp:AsyncPostBackTrigger ControlID="btnProcesar" EventName="click" />                                    
                                </Triggers>
                                </asp:UpdatePanel>
                               
                            </div>
                        </fieldset>                        
                </div>
	            <h3>Consulta de Procesos de Ingreso y Anulación</h3>
	            <div id="divConsulta">
                        <fieldset class="scheduler-border">                       
                        <div class="control-group">
                            <p></p>                            
                            <table border="0" width="100%">
                                    <tr>
                                        <td>
                                            <label class="label_body">Tipo de Ajuste: </label>
                                            <asp:DropDownList ID="ddlTipoAjusteConsulta"    
                                             ClientIDMode="Static"  Font-Size="10px" runat="server">
                                            </asp:DropDownList>
                                        </td>
                                        <td>                                       
                                        <label class="label_body" >Fecha Desde: </label>                                    
                                        <asp:TextBox ID="txtFechaDesde" runat="server"  ClientIDMode="Static" ></asp:TextBox>                                    
                                        <rjs:popcalendar ID="PopCalendarConciliacion_TabConsultaFechaDesde" runat="server" ClientIDMode="Static"
                                            Control="txtFechaDesde"  Move="False" Separator="/" Shadow="True" ControlFocusOnError="True"
                                            ShowErrorMessage="False" ToolTip="Seleccionar Fecha Desde" />
                                        <asp:MaskedEditExtender ID="MaskedEditExtenderFechaDesde" runat="server" TargetControlID="txtFechaDesde"
                                            Mask="99/99/9999" MaskType="Date" Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                            CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                            CultureTimePlaceholder="">
                                        </asp:MaskedEditExtender>
                                      
                                        </td>
                                        <td>
                                        <label class="label_body" >Fecha Hasta: </label>                                    
                                        <asp:TextBox ID="txtFechaHasta" runat="server" ClientIDMode="Static" ></asp:TextBox>
                                        <rjs:popcalendar ID="PopCalendarConciliacion_TabConsultaFechaHasta" runat="server" ClientIDMode="Static"
                                            Control="txtFechaHasta" Move="False" Separator="/" Shadow="True" ControlFocusOnError="True"
                                            ShowErrorMessage="False" ToolTip="Seleccionar Fecha Hasta" />
                                        <asp:MaskedEditExtender ID="MaskedEditExtenderFechaHasta" runat="server" TargetControlID="txtFechaHasta"
                                            Mask="99/99/9999" MaskType="Date" Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                            CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                            CultureTimePlaceholder="">
                                        </asp:MaskedEditExtender>
                                        </td>
                                    </tr> 
                                    <tr>
                                    <td colspan="3"> <p></p>
                                    </td>
                                    </tr>                         
                                    <tr>
                                        <td>
                                            <label class="label_body" >Canal: </label>
                                            <asp:DropDownList ID="ddlCanalConsulta" runat="server" ClientIDMode="Static" Font-Size="10px">
                                            </asp:DropDownList>
                                        </td>
                                        <td > 
                                            <asp:Button ID="btnBuscarConsulta" runat="server" ClientIDMode="Static" class="Boton" Height="23px" Text="Buscar"
                                             OnClientClick="if(!fnc_ValidarConsulta()){return false;}else{Open_Modal_Loading();false;}" Width="110px" TabIndex="3" />   
                                        </td>     
                                        <td >                    
                                            <asp:Button ID="btnLimpiarConsulta" runat="server" ClientIDMode="Static" class="Boton" Height="23px" Text="Limpiar"
                                            OnClientClick="if(!fnc_LimpiarConsulta()){return false;}" Width="110px" TabIndex="3" />
                                        </td>
                                    </tr>
                                    </table>
                        </div>
                        </fieldset>   
                        <fieldset class="scheduler-border">
                        <legend class="scheduler-border">LISTA DE PROCESOS</legend>
                        <div class="control-group">
                            <p></p>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                                      
                                <div class="cssDatosGrillaCargaMasiva">
                                    <asp:GridView ID="gvDescargaIngresoAnulacion" runat="server" 
                                    ClientIDMode="Static" BackColor="White" BorderColor="#C9DFFD" BorderStyle="None"
                                    BorderWidth="1px" CaptionAlign="Left" CellPadding="5" PageSize="8" GridLines="Vertical"
                                    Width="100%" TabIndex="6">
                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <HeaderStyle BackColor="#B8DBFE" Font-Bold="True" ForeColor="#003399" Font-Names="Verdana"
                                        Font-Size="7.5pt" BorderWidth="1px" BorderColor="#95b7f3" BorderStyle="Solid"    />
                                    <RowStyle HorizontalAlign="Center" Font-Size="X-Small" Font-Names="Arial" ForeColor="#4A3C8C" />                                
                                    <Columns>
                                        <asp:TemplateField HeaderText="Todo" HeaderStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <asp:Label ID="Label1" runat="server" Text="Todo"></asp:Label>
                                                <asp:CheckBox ID="chkSelectTodoConsulta" ClientIDMode="Static"  runat="server"/>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectorConsulta" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <em>No existe información a mostrar.</em>
                                    </EmptyDataTemplate>
                                    <PagerStyle CssClass="pagerStyle" />
                                    <SelectedRowStyle BackColor="#009999" ForeColor="#CCFF99" />
                                </asp:GridView>
                                </div>                                
                                <div class="pagerStyle" id="divPaginacionConsultar">
                                    <div class="pieTabla SpaceFooter">
                                    <div class="textoPieTabla estiloTexto">Cambiar de Página : </div>
                                    <div class="controlPieTabla">
                                        <input title="Primera página-ImgButton" align="middle" id="btnimgPrimero"
                                                type="image" src="../../images/resultset_first.png">
                                        <input title="Página Anterior" align="middle" id="btnimgAnterior"
                                                type="image" src="../../images/resultset_previous.png"> 
                                        <input title="Página siguiente" align="middle" id="btnimgSiguiente" 
                                                type="image" src="../../images/resultset_next.png"> 
                                        <input title="Última página" align="middle" id="btnimgUltimo" 
                                                type="image" src="../../images/resultset_last.png"> 
                                    </div>
                                    <div class="textoPieTabla estiloTexto" style="WIDTH: 45px; TEXT-ALIGN: right; PADDING-RIGHT: 5px">Página : </div>
                                    <div class="controlPieTabla">
                                        <select id="ddlNroPaginaConsultar" style="WIDTH: 50px; VERTICAL-ALIGN: middle">                                                        
                                        </select>
                                    </div>
                                    <div class="textoPieTabla estiloTexto">Tamaño de página: </div>
                                    <div class="controlPieTabla">                                                
                                        <asp:DropDownList ID="ddlTamanoPaginaConsultar" ClientIDMode="Static"  runat="server" style="WIDTH: 60px; VERTICAL-ALIGN: middle" >
                                        </asp:DropDownList>
                                    </div>
                                    <div class="controlPieTabla estiloTexto" style="FLOAT: right">
                                        <span style="FONT-SIZE: small; WIDTH: 30px; DISPLAY: inline-block">
                                            <label id="lblnroPaginaConsultar">1</label>
                                        </span> 
                                        de <span style="FONT-SIZE: small; WIDTH: 30px; DISPLAY: inline-block">
                                            <label id="lblnroPaginaTotalConsultar">1</label>
                                        </span> 
                                    </div>
                                    <div class="textoPieTabla estiloTexto" style="FLOAT: right; TEXT-ALIGN: right">Página : </div>
                                  </div>
                                </div> 
                                <asp:HiddenField ID="HiddenFieldColumnas" runat="server" ClientIDMode="Static"  />                             
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnBuscarConsulta" EventName="Click" />    
                                <asp:AsyncPostBackTrigger ControlID="btnLimpiarConsulta" EventName="Click" />
                            </Triggers>
                            </asp:UpdatePanel>
                           
                            <table border="0">
                                <tr>
                                    <td>
                                        <asp:Button ID="btnExportarConsultar" runat="server" class="Boton"                                        
                                            Height="23px"   Text="EXPORTAR" Width="110px" />
                                    </td>
                                    <td style="width: 80%;">
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                            </table>                          
                        </div>                            
                    </fieldset>
                </div>	            
            </div>
     </div>     
    <div class="modalPopup" id="modal_Procesando1" style="left: 614px; top: 153.5px; position: fixed; z-index: 10001;">	
        <div id="modal_updateProcesando" role="status" aria-hidden="true">		
            <div style="width: 120px; height: 50px; text-align: center; position: relative;">
                <br>
                <img style="line-height: 30px; vertical-align: middle;" alt="Procesando" src="../../images/loading.gif">&nbsp;&nbsp; Procesando ...
            </div>
	    </div>        
    </div>
    <div class="modalBackground" id="background_ModalProgress" style="left: 0px; top: 0px; width: 100%; height: 100%; position: fixed; z-index: 10000;"></div>
</div>
<script>
     $("#accordion").accordion();
</script>
</asp:Content>
