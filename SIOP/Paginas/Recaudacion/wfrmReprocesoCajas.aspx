<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmReprocesoCajas.aspx.vb" Inherits="SIOP.wfrmReprocesoCajas" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl" TagPrefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/ReprocCajas.css" rel="stylesheet" type="text/css" />    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">    
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <div id="wrapper">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional"> 
    <ContentTemplate>
        <div class="myHeader" style="text-align:center;">REPROCESO DE CONCILIACIÓN DE CAJAS</div>            
        <div class="separar"></div>

        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Width="100%" Height="450px">
            <asp:TabPanel runat="server" ID="TabPanel1" HeaderText="Cargar Datos">
                <HeaderTemplate><span runat="server" class="tituloTab">Cargar Datos</span></HeaderTemplate>
                <ContentTemplate>
                    <fieldset class="rangoFechas">
                    <legend>Seleccionar Rango de Fechas</legend>
                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-1">
                            <div class="textoControl estiloTexto">Fecha Inicio :</div>
                            <div class="controlFecha">
                                <asp:TextBox ID="txtFechaInicio_t1" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>                       
                            </div>
                            <div class="controlImg">
                                <rjs:PopCalendar ID="PopCalendarFechaInicio_t1" runat="server" 
                                                 Control="txtFechaInicio_t1" 
                                                 Move="True" Separator="/" Shadow="True" 
                                                 ControlFocusOnError="True" 
                                                 ToolTip="Seleccionar fecha de inicio." 
                                                 onchange="javascript:OcultarPopupProgress();"
                                                 ValidationGroup="v1" />  

                                <asp:MaskedEditExtender ID="MaskedEditExtenderFechaInicio_t1" runat="server"
                                                        TargetControlID="txtFechaInicio_t1" 
                                                        Mask="99/99/9999" 
                                                        MaskType="Date"                                                                                                                                                 
                                                        Enabled="True" />                                        

                                <asp:MaskedEditValidator ID="MaskedEditValidatorFechaInicio_t1" runat="server"
                                                         ControlExtender="MaskedEditExtenderFechaInicio_t1"
                                                         ControlToValidate="txtFechaInicio_t1" 
                                                         EmptyValueMessage="Debe ingresar fecha"
                                                         InvalidValueMessage="Fecha inválida"
                                                         Display="None" EnableTheming="False" 
                                                         ErrorMessage="MaskedEditValidatorFechaInicio_t1" 
                                                         SetFocusOnError="True" 
                                                         ValidationGroup="v1" />
                                                                                        
                                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaInicio_t1" runat="server"
                                                              TargetControlID="MaskedEditValidatorFechaInicio_t1"
                                                              Enabled="True" />
                            </div>

                            <div class="textoControl estiloTexto">Fecha Final :</div>
                            <div class="controlFecha">
                                <asp:TextBox ID="txtFechaFin_t1" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>                       
                            </div>
                            <div class="controlImg">
                                <rjs:PopCalendar ID="PopCalendarFechaFin_t1" runat="server" 
                                                 Control="txtFechaFin_t1" 
                                                 Move="True" Separator="/" Shadow="True" 
                                                 ControlFocusOnError="True" 
                                                 ToolTip="Seleccionar fecha final." 
                                                 onchange="javascript:OcultarPopupProgress();"
                                                 ValidationGroup="v1" />  

                                <asp:MaskedEditExtender ID="MaskedEditExtenderFechaFin_t1" runat="server"
                                                        TargetControlID="txtFechaFin_t1" 
                                                        Mask="99/99/9999" 
                                                        MaskType="Date"                                                                                                                                                 
                                                        Enabled="True" />                                        

                                <asp:MaskedEditValidator ID="MaskedEditValidatorFechaFin_t1" runat="server"
                                                         ControlExtender="MaskedEditExtenderFechaFin_t1"
                                                         ControlToValidate="txtFechaFin_t1" 
                                                         EmptyValueMessage="Debe ingresar fecha"
                                                         InvalidValueMessage="Fecha inválida"
                                                         Display="None" EnableTheming="False" 
                                                         ErrorMessage="MaskedEditValidatorFechaFin_t1" 
                                                         SetFocusOnError="True"
                                                         ValidationGroup="v1" />
                                                                                        
                                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaFin_t1" runat="server"
                                                              TargetControlID="MaskedEditValidatorFechaFin_t1"
                                                              Enabled="True" />                                        
                            </div>

                            <div class="controlImg"></div>

                            <div class="controlBtn">                                    
                                <asp:Button ID="btnLimpiarFechas_t1" runat="server" class="Boton" Height="23px" Text="Limpiar Fechas" Width="100%" TabIndex="4"
                                            OnClientClick="javascript:OcultarPopupProgress();       " />
                            </div>
                        </div>  <!-- fin fila -->                        

                        <div class="separar"></div>
                    </fieldset> <!--  fin fieldset filtros -->

                    <div class="separar borrarFloat"></div>
                    
                    <fieldset class="fieldsetTabla-1">
                    <legend>Seleccionar Cac(s)</legend>
                        <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                        <div runat="server" class="panelTabla-1">    
                        <div style="overflow-x:hidden; overflow-y:auto; height:300px; width:100%;"> 

                            <div class="panelTablaReg-1">     

                                <asp:GridView ID="gvListaCacs_t1" runat="server" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              AutoGenerateColumns="False" GridLines="Vertical" Width="530px" 
                                              AllowSorting="True" TabIndex="5"                
                                              DataKeyNames="pIdCac, pDescripcionCac"                                
                                              onMouseOver="javascript:OcultarPopupProgress()" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <HeaderStyle CssClass="MyDataGridHeader" />
                        
                                    <Columns>  
                                        
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkCacsTodos_t1" runat="server" AutoPostBack="true" oncheckedchanged="chkCacsTodos_t1_CheckedChanged"/>                                                
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkCacsSeleccionar_t1" runat="server"/>
                                            </ItemTemplate>
                                            <HeaderStyle BackColor="#B8DBFE" Height="23px" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="30px"/>
                                        </asp:TemplateField>
                                           
                                        <asp:BoundField HeaderText="Código" DataField="pIdCac" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Descripción" DataField="pDescripcionCac">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="500px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Of. Venta" DataField="pOfVenta" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="80px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Usuario Mod." DataField="pUsuario" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Mod." DataField="pFechaMod" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Estado Des" DataField="pEstado" Visible="False" />                                        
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

                    </fieldset>

                    <fieldset class="fieldsetTabla-2">
                    <legend>Seleccionar Servicio(s)</legend>
                        <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                        <div id="Div1" runat="server" class="panelTabla-1">    
                        <div style="overflow-x:hidden; overflow-y:auto; height:200px; width:100%;"> 

                            <div class="panelTablaReg-1">     

                                <asp:GridView ID="gvListaServicios_t1" runat="server" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              AutoGenerateColumns="False" GridLines="Vertical" Width="330px" 
                                              AllowSorting="True" TabIndex="5"             
                                              DataKeyNames="pServicioID, pServicioDescripcion"                                   
                                              onMouseOver="javascript:OcultarPopupProgress()" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <HeaderStyle CssClass="MyDataGridHeader" />
                        
                                    <Columns>  
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkServTodos_t1" runat="server" AutoPostBack="true" oncheckedchanged="chkServTodos_t1_CheckedChanged" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkServSeleccionar_t1" runat="server"/>
                                            </ItemTemplate>
                                            <HeaderStyle BackColor="#B8DBFE" Height="23px" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="30px"/>
                                        </asp:TemplateField>
                                           
                                        <asp:BoundField HeaderText="Código" DataField="pServicioID" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Descripción" DataField="pServicioDescripcion">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="300px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Usuario Mod." DataField="pUsuario" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Mod." DataField="pFechaMod" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="140px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Estado Des" DataField="pEstado" Visible="False" />                                        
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

                    </fieldset>
                    
                    <div class="separar borrarFloat"></div>

                    <div class="fila-1">  
                        <div class="controlBtn-2">                                    
                            <asp:Button ID="btnCargarDatos_t1" runat="server" class="Boton" Height="23px" Text="Cargar Datos" Width="100%"
                                        ValidationGroup="v1" OnClientClick="javascript:EjecutarPopupProgress(); return ValidarCargaDatos_t1();" />
                        </div>                                         
                    </div> <!-- fin fila -->

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1_t1" runat="server" 
                                                ErrorMessage="Ingrese fecha inicial." 
                                                ControlToValidate="txtFechaInicio_t1" 
                                                SetFocusOnError="True" 
                                                ValidationGroup="v1" 
                                                Font-Bold="True" 
                                                ForeColor="White" 
                                                Width="180px" 
                                                Font-Size="10px" 
                                                TabIndex="11" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2_t1" runat="server" 
                                                ErrorMessage="Ingrese fecha final." 
                                                ControlToValidate="txtFechaFin_t1" 
                                                SetFocusOnError="True" 
                                                ValidationGroup="v1" 
                                                Font-Bold="True" 
                                                ForeColor="White" 
                                                Width="180px" 
                                                Font-Size="10px" 
                                                TabIndex="12" />
                    <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender1_t1" runat="server"
                                                  TargetControlID="RequiredFieldValidator1_t1" 
                                                  CssClass="ajax__validatorcallout" 
                                                  HighlightCssClass="highlight"            
                                                  WarningIconImageUrl="~/images/warning.ico" 
                                                  Enabled="True" />
                    <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender2_t1" runat="server"
                                                  TargetControlID="RequiredFieldValidator2_t1"                                          
                                                  CssClass="ajax__validatorcallout" 
                                                  HighlightCssClass="highlight"            
                                                  WarningIconImageUrl="~/images/warning.ico" 
                        Enabled="True" />
                </ContentTemplate>
            </asp:TabPanel>


            <asp:TabPanel runat="server" ID="TabPanel2" HeaderText="CONSULTAR">
                <HeaderTemplate><span runat="server" class="tituloTab">Datos Cargados - Pendientes</span></HeaderTemplate>
                <ContentTemplate>
                    <fieldset class="filtros-1">
                    <legend>Búsqueda</legend>
                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-1">  
                            <div class="textoControl estiloTexto">Código Proceso :</div>
                            <div class="textoControl">                       
                                <asp:DropDownList ID="ddlCodProceso_t2" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                            </div>                            

                            <div class="textoControl estiloTexto">Cacs :</div>
                            <div class="controlCombo">                       
                                <asp:DropDownList ID="ddlCacs_t2" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                            </div>

                            <div class="textoControl estiloTexto">Servicio :</div>
                            <div class="textoControl">                       
                                <asp:DropDownList ID="ddlServicio_t2" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-1">
                            <div class="textoControl estiloTexto">Fecha Inicio :</div>
                            <div class="controlFecha">
                                <asp:TextBox ID="txtFechaInicio_t2" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>                       
                            </div>
                            <div class="controlImg">
                                <rjs:PopCalendar ID="PopCalendarFechaInicio_t2" runat="server" 
                                                 Control="txtFechaInicio_t2" 
                                                 Move="True" Separator="/" Shadow="True" 
                                                 ControlFocusOnError="True" 
                                                 ToolTip="Seleccionar fecha de inicio." 
                                                 onchange="javascript:OcultarPopupProgress();"
                                                 ValidationGroup="v2" />  

                                <asp:MaskedEditExtender ID="MaskedEditExtenderFechaInicio_t2" runat="server"
                                                        TargetControlID="txtFechaInicio_t2" 
                                                        Mask="99/99/9999" 
                                                        MaskType="Date"                                                                                                                                                 
                                                        Enabled="True" CultureAMPMPlaceholder="" 
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" 
                                    CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" />                                        

                                <asp:MaskedEditValidator ID="MaskedEditValidatorFechaInicio_t2" runat="server"
                                                         ControlExtender="MaskedEditExtenderFechaInicio_t2"
                                                         ControlToValidate="txtFechaInicio_t2" 
                                                         EmptyValueMessage="Debe ingresar fecha"
                                                         InvalidValueMessage="Fecha inválida"
                                                         Display="None" EnableTheming="False" 
                                                         ErrorMessage="MaskedEditValidatorFechaInicio_t2" 
                                                         SetFocusOnError="True" 
                                                         ValidationGroup="v2" />
                                                                                        
                                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaInicio_t2" runat="server"
                                                              TargetControlID="MaskedEditValidatorFechaInicio_t2"
                                                              Enabled="True" />
                            </div>
                                           
                            <div class="a1"></div>                                                             
                            <div class="textoControl estiloTexto">Fecha Final :</div>
                            <div class="controlFecha">
                                <asp:TextBox ID="txtFechaFin_t2" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>                       
                            </div>
                            <div class="controlImg">
                                <rjs:PopCalendar ID="PopCalendarFechaFin_t2" runat="server" 
                                                 Control="txtFechaFin_t2" 
                                                 Move="True" Separator="/" Shadow="True" 
                                                 ControlFocusOnError="True" 
                                                 ToolTip="Seleccionar fecha final." 
                                                 onchange="javascript:OcultarPopupProgress();"
                                                 ValidationGroup="v2" />  

                                <asp:MaskedEditExtender ID="MaskedEditExtenderFechaFin_t2" runat="server"
                                                        TargetControlID="txtFechaFin_t2" 
                                                        Mask="99/99/9999" 
                                                        MaskType="Date"                                                                                                                                                 
                                                        Enabled="True" CultureAMPMPlaceholder="" 
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" 
                                    CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" />                                        

                                <asp:MaskedEditValidator ID="MaskedEditValidatorFechaFin_t2" runat="server"
                                                         ControlExtender="MaskedEditExtenderFechaFin_t2"
                                                         ControlToValidate="txtFechaFin_t2" 
                                                         EmptyValueMessage="Debe ingresar fecha"
                                                         InvalidValueMessage="Fecha inválida"
                                                         Display="None" EnableTheming="False" 
                                                         ErrorMessage="MaskedEditValidatorFechaFin_t2" 
                                                         SetFocusOnError="True"
                                                         ValidationGroup="v2" />
                                                                                        
                                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaFin_t2" runat="server"
                                                              TargetControlID="MaskedEditValidatorFechaFin_t2"
                                                              Enabled="True" />                                        
                            </div>                            
                        </div>  <!-- fin fila -->    
                        
                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-1">  
                            <div class="textoControl"></div>

                            <div class="controlBtn">                                    
                                <asp:Button ID="btnBuscar_t2" runat="server" class="Boton" Height="23px" Text="Buscar" Width="100%" 
                                            OnClientClick="javascript:EjecutarPopupProgress();" ValidationGroup="v2" />
                                
                            </div>                 
                            <div class="controlImg"></div>  

                            <div class="controlBtn">                                    
                                <asp:Button ID="btnLimpiar_t2" runat="server" class="Boton" Height="23px" Text="Limpiar" Width="100%"
                                            OnClientClick="javascript:OcultarPopupProgress();" />
                            </div>
                        </div> <!-- fin fila -->                    

                        <div class="separar"></div>
                    </fieldset> <!--  fin fieldset filtros -->

                    <div class="separar"></div>
                    
                    <fieldset class="fieldsetTabla-3">
                    <legend>Resultado de la búsqueda</legend>
                        <div class="separar"></div>

                        <div id="idTabla" runat="server" class="panelTabla-2">    
                        <div style="overflow-x:hidden; overflow-y:auto; height:260px; width:100%;"> 

                            <div class="panelTablaReg-2">     

                                <asp:GridView ID="gvListaDatosCargados_t2" runat="server"
                                              AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              GridLines="Vertical" Width="99%" AllowSorting="True" TabIndex="5"  
                                              DataKeyNames="pIdProceso,pIdDet,pIdCacs,pDescripCacs,pIdServicio,pDescripServicio,pFechaInicio,pFechaFin,pEstadoProcDet,pDescripEstadoProc,pUsuario,pFechaMod,pEstado"
                                              onMouseOver="javascript:OcultarPopupProgress()" 
                                              AllowPaging="True" PageSize="11" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <HeaderStyle CssClass="MyDataGridHeader" />
                                    <PagerTemplate></PagerTemplate>

                                    <Columns>      
                                        <asp:BoundField HeaderText="Proceso" DataField="pIdProceso">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod Detalle" DataField="pIdDet" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="120px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Cacs" DataField="pIdCacs" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="120px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cacs" DataField="pDescripCacs">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Servicio" DataField="pIdServicio" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Servicio" DataField="pDescripServicio">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Ini." DataField="pFechaInicio">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Fin" DataField="pFechaFin">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Estado Proc" DataField="pEstadoProcDet" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Estado Proc." DataField="pDescripEstadoProc">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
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

                        <div class="pag">
                            <pag:PagerGridView ID="PagerGridErrores_t2" runat="server" Visible="False" />
                        </div>
                    </fieldset>
            
                </ContentTemplate>
            </asp:TabPanel>


            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel3">
                <HeaderTemplate><span runat="server" class="tituloTab">Estado de los Datos Cargados</span></HeaderTemplate>
                <ContentTemplate>
                    <fieldset class="filtros-1">
                    <legend>Búsqueda</legend>
                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-1">  
                            <div class="textoControl estiloTexto">Código Proceso :</div>                                                         
                            <div class="controlFecha">
                                <asp:TextBox ID="txtCodProceso_t3" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>                       
                            </div>    
                            <div class="controlImg"></div>                       

                            <div class="textoControl estiloTexto">Cacs :</div>
                            <div class="controlCombo">                       
                                <asp:DropDownList ID="ddlCacs_t3" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                            </div>

                            <div class="textoControl estiloTexto">Servicio :</div>
                            <div class="textoControl">                       
                                <asp:DropDownList ID="ddlServicio_t3" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-1">
                            <div class="textoControl estiloTexto">Fecha Inicio :</div>
                            <div class="controlFecha">
                                <asp:TextBox ID="txtFechaInicio_t3" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>                       
                            </div>
                            <div class="controlImg">
                                <rjs:PopCalendar ID="PopCalendarFechaInicio_t3" runat="server" 
                                                 Control="txtFechaInicio_t3" 
                                                 Move="True" Separator="/" Shadow="True" 
                                                 ControlFocusOnError="True" 
                                                 ToolTip="Seleccionar fecha de inicio." 
                                                 onchange="javascript:OcultarPopupProgress();"
                                                 ValidationGroup="v4" />  

                                <asp:MaskedEditExtender ID="MaskedEditExtenderFechaInicio_t3" runat="server"
                                                        TargetControlID="txtFechaInicio_t3" 
                                                        Mask="99/99/9999" 
                                                        MaskType="Date"                                                                                                                                                 
                                                        Enabled="True" CultureAMPMPlaceholder="" 
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" 
                                    CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" />                                        

                                <asp:MaskedEditValidator ID="MaskedEditValidatorFechaInicio_t3" runat="server"
                                                         ControlExtender="MaskedEditExtenderFechaInicio_t3"
                                                         ControlToValidate="txtFechaInicio_t3" 
                                                         EmptyValueMessage="Debe ingresar fecha"
                                                         InvalidValueMessage="Fecha inválida"
                                                         EnableTheming="False" 
                                                         ErrorMessage="MaskedEditValidatorFechaInicio_t3" 
                                                         SetFocusOnError="True" 
                                                         ValidationGroup="v4" />
                                                                                        
                                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaInicio_t3" runat="server"
                                                              TargetControlID="MaskedEditValidatorFechaInicio_t3"
                                                              Enabled="True" />
                            </div>
                            
                            <div class="textoControl estiloTexto">Fecha Final :</div>
                            <div class="controlFecha">
                                <asp:TextBox ID="txtFechaFin_t3" runat="server" Width="100%" Font-Size="10px"></asp:TextBox>                       
                            </div>
                            <div class="controlImg">
                                <rjs:PopCalendar ID="PopCalendarFechaFin_t3" runat="server" 
                                                 Control="txtFechaFin_t3" 
                                                 Move="True" Separator="/" Shadow="True" 
                                                 ControlFocusOnError="True" 
                                                 ToolTip="Seleccionar fecha final." 
                                                 onchange="javascript:OcultarPopupProgress();"
                                                 ValidationGroup="v4" />  

                                <asp:MaskedEditExtender ID="MaskedEditExtenderFechaFin_t3" runat="server"
                                                        TargetControlID="txtFechaFin_t3" 
                                                        Mask="99/99/9999" 
                                                        MaskType="Date"                                                                                                                                                 
                                                        Enabled="True" CultureAMPMPlaceholder="" 
                                    CultureCurrencySymbolPlaceholder="" CultureDateFormat="" 
                                    CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                                    CultureThousandsPlaceholder="" CultureTimePlaceholder="" />                                        

                                <asp:MaskedEditValidator ID="MaskedEditValidatorFechaFin_t3" runat="server"
                                                         ControlExtender="MaskedEditExtenderFechaFin_t3"
                                                         ControlToValidate="txtFechaFin_t3" 
                                                         EmptyValueMessage="Debe ingresar fecha"
                                                         InvalidValueMessage="Fecha inválida"
                                                         EnableTheming="False" 
                                                         ErrorMessage="MaskedEditValidatorFechaFin_t3" 
                                                         SetFocusOnError="True"
                                                         ValidationGroup="v4" />
                                                                                        
                                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaFin_t3" runat="server"
                                                              TargetControlID="MaskedEditValidatorFechaFin_t3"
                                                              Enabled="True" />                                        
                            </div>        
                            
                            <div class="textoControl estiloTexto a5">Estado Proceso :</div>
                            <div class="textoControl">                       
                                <asp:DropDownList ID="ddlEstadoProc_t3" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                            </div>                    
                        </div>  <!-- fin fila -->    
                        
                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-1">  
                            <div class="textoControl"></div>

                            <div class="controlBtn">                                    
                                <asp:Button ID="btnBuscar_t3" runat="server" class="Boton" Height="23px" Text="Buscar" Width="100%" 
                                            OnClientClick="javascript:EjecutarPopupProgress();" ValidationGroup="v4" />
                                
                            </div>
                            <div class="controlImg"></div>

                            <div class="controlBtn">                                    
                                <asp:Button ID="btnLimpiar_t3" runat="server" class="Boton" Height="23px" Text="Limpiar" Width="100%"
                                            OnClientClick="javascript:OcultarPopupProgress();" />
                            </div>
                            <div class="controlImg"></div>

                            <div class="controlBtn">      
                                <asp:Button ID="btnExportarExcel_t3" runat="server" class="Boton" Height="23px" Text="Exportar" Width="100%" 
                                            OnClientClick="javascript:EjecutarPopupProgress();" ValidationGroup="v4" Visible="False" />
                            </div>                        
                        </div> <!-- fin fila -->                    

                        <div class="separar"></div>
                    </fieldset> <!--  fin fieldset filtros -->

                    <div class="separar"></div>

                    <fieldset class="fieldsetTabla-3">
                    <legend>Resultado de la búsqueda</legend>
                        <div class="separar"></div>

                        <div id="Div2" runat="server" class="panelTabla-2">    
                        <div style="overflow-x:hidden; overflow-y:auto; height:260px; width:100%;"> 

                            <div class="panelTablaReg-2">     

                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional"> 
                            <ContentTemplate>

                                <asp:GridView ID="gvListaDatosCargados_t3" runat="server"
                                              AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              GridLines="Vertical" Width="99%" AllowSorting="True" TabIndex="5"  
                                              DataKeyNames="pIdProceso,pIdDet,pIdCacs,pDescripCacs,pIdServicio,pDescripServicio,pFechaInicio,pFechaFin,pEstadoProcDet,pDescripEstadoProc,pUsuario,pFechaMod,pEstado"
                                              onMouseOver="javascript:OcultarPopupProgress()"
                                              AllowPaging="True" PageSize="11" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <HeaderStyle CssClass="MyDataGridHeader" />                                    
                                    <PagerTemplate></PagerTemplate>

                                    <Columns>      
                                        <asp:BoundField HeaderText="Proceso" DataField="pIdProceso">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod Detalle" DataField="pIdDet" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="120px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Cacs" DataField="pIdCacs" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="120px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cacs" DataField="pDescripCacs">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Servicio" DataField="pIdServicio" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Servicio" DataField="pDescripServicio">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Ini." DataField="pFechaInicio">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Fin" DataField="pFechaFin">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Estado Proc" DataField="pEstadoProcDet" Visible="False">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Estado Proc." DataField="pDescripEstadoProc">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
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
                                    </Columns>                
                                
                                    <EmptyDataTemplate>
                                        <em>No existe información a mostrar.</em>
                                    </EmptyDataTemplate>
                                
                                    <PagerStyle CssClass="pagerStyle"/>
                                    <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />   
                                    <SelectedRowStyle BackColor="#009999" ForeColor="#CCFF99" />                                
                                </asp:GridView>             
                                                    
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnExportarExcel_t3" />                                
                            </Triggers>
                            </asp:UpdatePanel>

                            </div> <!--  fin div panelTablaReg  -->                             
                        </div><!-- fin overflow -->
                        </div> <!--  fin div panelTabla  -->
                        
                        <div class="pag">
                            <pag:PagerGridView ID="PagerGridErrores" runat="server" Visible="False" />
                        </div> 
                    </fieldset>

                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                                 TargetControlID="txtCodProceso_t3" 
                                                 FilterType="Numbers" Enabled="True" />
                </ContentTemplate>
            </asp:TabPanel>

        </asp:TabContainer>

        <input id="hddIdProceso" type="hidden" runat="server" />
        <input id="hddIdDet" type="hidden" runat="server" />
        <input id="hddIdCac" type="hidden" runat="server" />
        <input id="hddIdServicio" type="hidden" runat="server" />
        <input id="hddIdEstadoProcDet" type="hidden" runat="server" />
        <input id="hddEstado" type="hidden" runat="server" />        
    
        <!-- POPUP RESPUESTA *****************************************************************-->
            <div id="pnlMensajeRespuesta" class="CajaDialogo-1" style="display:none;">            
                <h2><asp:Label ID="lblTitulo_popupRespuesta" runat="server"></asp:Label></h2>

                <div class="filaPanel-1 estiloTexto">       
                    <asp:Label ID="lblMensaje_popupRespuesta" runat="server" Font-Size="10pt"></asp:Label>
                </div>
                
                <div class="filaBotonesPopup-1">                                          
                    <div class="controlBtn">
                        <asp:Button ID="btnOk_popup" runat="server" Text="Aceptar" class="Boton" 
                                    Width="100%" Height="23px" OnClientClick="javascript:OcultarPopupProgress();"  />                    
                    </div>                
                </div>
          
                <asp:ModalPopupExtender ID="mpeMensaje" runat="server" 
                                        TargetControlID="hddIdProceso"
                                        PopupControlID="pnlMensajeRespuesta" 
                                        BackgroundCssClass="FondoAplicacion" 
                                        Enabled="false" />
                      
            </div> <!-- fin POPUP RESPUESTA -->             
            <!-- ********************************************************************************************-->

            <!-- POPUP MODIFICAR *****************************************************************-->
            <div id="pnlModificar" class="CajaDialogo-2" style="display:none;">            
                <div class="separar"></div>
                <h2><asp:Label ID="lblTitulo_popupModificar" runat="server"></asp:Label></h2>

                <div class="fila-1"> 
                    <div class="textoControl estiloTexto">Cacs :</div>
                    <div class="controlCombo">                       
                        <asp:DropDownList ID="ddlCac_popupModificar" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                    </div>
                </div> <!-- fin fila -->

                <div class="fila-1">
                    <div class="textoControl estiloTexto">Servicio :</div>
                    <div class="textoControl">                       
                        <asp:DropDownList ID="ddlServicio_popupModificar" runat="server" Width="100%" Font-Size="10px"></asp:DropDownList>   
                    </div>
                </div>

                <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                <div class="fila-1">  
                    <div class="textoControl"></div>

                    <div class="controlBtn">                                    
                        <asp:Button ID="btnModificar_popupModificar" runat="server" class="Boton" Height="23px" Text="Modificar" Width="100%" 
                                    OnClientClick="javascript:EjecutarPopupProgress();" ValidationGroup="v2" />
                                
                    </div>                 
                    <div class="controlImg"></div> 

                    <div class="controlBtn">                                    
                        <asp:Button ID="btnCancelar_popupModificar" runat="server" class="Boton" Height="23px" Text="Cancelar" Width="100%"
                                    OnClientClick="javascript:OcultarPopupProgress();" />
                    </div>
                </div> <!-- fin fila -->
          
                <asp:ModalPopupExtender ID="mpeModificar" runat="server" 
                                        TargetControlID="TabContainer1"
                                        PopupControlID="pnlModificar" 
                                        BackgroundCssClass="FondoAplicacion" 
                                        Enabled="false" />

                <div class="separar"></div>
                      
            </div> <!-- fin pnlModificar -->             
            <!-- ********************************************************************************************-->

            <!-- POPUP CONFIRMACION *****************************************************************-->
            <div id="pnlSeleccionarArchivo" class="CajaDialogo-3" style="display:none;">            
                <h2>¿Desea eliminar?</h2>
                
                <div class="fila-1"> 
                    <div class="textoControl estiloTexto a3">Proceso :</div>
                    <div class="textoControl estiloTexto textoIzq"><asp:Label ID="lblIdProceso_popupEliminar" runat="server"></asp:Label></div>
                </div> <!-- fin fila -->

                <div class="fila-1"> 
                    <div class="textoControl estiloTexto a3">Item :</div>
                    <div class="textoControl estiloTexto textoIzq"><asp:Label ID="lblIdDet_popupEliminar" runat="server"></asp:Label></div>
                </div> <!-- fin fila -->

                <div class="fila-1"> 
                    <div class="textoControl estiloTexto a3">Cacs :</div>
                    <div class="textoControl estiloTexto textoIzq a2"><asp:Label ID="lblCac_popupEliminar" runat="server" Width="100%"></asp:Label></div>
                </div> <!-- fin fila -->

                <div class="fila-1"> 
                    <div class="textoControl estiloTexto a3">Servicio :</div>
                    <div class="textoControl estiloTexto textoIzq"><asp:Label ID="lblServicio_popupEliminar" runat="server"></asp:Label></div>
                </div> <!-- fin fila -->

                <div class="separar"></div><div class="separar"></div>

                <div class="fila-1">  
                    <div class="textoControl a3"></div>

                    <div class="controlBtn a4">                                    
                        <asp:Button ID="btnSi_popup" runat="server" Text="Si" class="Boton" 
                                    Width="100%" Height="23px" OnClientClick="javascript:EjecutarPopupProgress();"  />
                                
                    </div>                 
                    <div class="controlImg"></div> 

                    <div class="controlBtn a4">                                    
                        <asp:Button ID="btnNo_popup" runat="server" Text="No" class="Boton" 
                                    Width="100%" Height="23px" OnClientClick="javascript:OcultarPopupProgress();"  />
                    </div>
                </div> <!-- fin fila -->
          
                <asp:ModalPopupExtender ID="mpeSeleccion" runat="server" 
                                        TargetControlID="hddIdProceso"
                                        PopupControlID="pnlSeleccionarArchivo" 
                                        BackgroundCssClass="FondoAplicacion" 
                                        Enabled="false" />

                <div class="separar"></div>
                      
            </div> <!-- fin POPUP PROCESO DE AJUSTE -->             
            <!-- ********************************************************************************************-->
    </ContentTemplate>
    </asp:UpdatePanel>
    </div> <!-- fin wrapper -->

    <br />  
    <!-- SALIDA DEL POPUP PROCESANDO PARA TODOS LOS TABS -->
    <br />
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
    <br />
    <asp:ModalPopupExtender ID="ModalProgress" runat="server" 
                            TargetControlID="pnlProcesando"
		                    BackgroundCssClass="modalBackground" 
                            PopupControlID="pnlProcesando">
    </asp:ModalPopupExtender>
    <!-- ********************************************************************************************--> 

    <script type ="text/javascript">

        function ValidarCargaDatos_t1() {
            var nombreProceso = document.getElementById('<%=txtFechaInicio_t1.ClientID %>');
            if (nombreProceso.value.length == 0) {
                alert('Ingrese fecha de inicio.');
                return false;
            }

            var nombreProceso = document.getElementById('<%=txtFechaFin_t1.ClientID %>');
            if (nombreProceso.value.length == 0) {
                alert('Ingrese fecha final.');
                return false;
            }

            if (ValidarCheckSelectGridView('<%=gvListaCacs_t1.ClientID %>') == false) {
                alert('Seleccione Cac(s).');
                return false;
            }

            if (ValidarCheckSelectGridView('<%=gvListaServicios_t1.ClientID %>') == false) {
                alert('Seleccione servicio(s).');
                return false;
            }

            return true;
        }

        function ValidarCheckSelectGridView(gv) {
            var isValid = false;
            var gridView = document.getElementById(gv)

            for (var i = 1; i < gridView.rows.length; i++) {
                var inputs = gridView.rows[i].getElementsByTagName('input');
                if (inputs != null && inputs[0] != null) {
                    if (inputs[0].type == 'checkbox') {
                        if (inputs[0].checked) {
                            isValid = true;
                            return true;
                        }
                    }
                }
            }

            return isValid;
        }

        function mpeSeleccionOnCancel() {

        }

        function Salir() {
            var conf = confirm("¿Desea salir de la aplicación?");

            if (conf) {
                window.close();
            }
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
        var Modalmensaje = '<%=mpeMensaje.ClientID %>';

        function CancelClick() {
        }

    </script>
</asp:Content>