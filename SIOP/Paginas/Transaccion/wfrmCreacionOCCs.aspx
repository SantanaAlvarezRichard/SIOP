<%@ Page Language="vb" AutoEventWireup="false" AspCompat="true" MasterPageFile="~/Site.master"
    CodeBehind="wfrmCreacionOCCs.aspx.vb" Inherits="SIOP.wfrmCreacionOCCs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/FacturacionSISFAC.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        var ModalProgress = '<%=ModalProgress.ClientID %>';

        function cargando() {
            var archivo = document.getElementById('<%=fldArchivo.ClientID %>');
            if (archivo.value.length == 0) {
                alert('Seleccione archivo a cargar.');
                archivo.focus();
                return false;
            }
            if (confirm("¿Está seguro de querer procesar el archivo?")) {
                var esperando = document.getElementById("espere");
                document.getElementById("MainContent_hddAccion").value = "Buscar";
                var boton = document.getElementById("MainContent_btnBuscar");
                boton.setAttribute("disabled", true);
                esperando.style.visibility = "visible";
                document.forms[0].submit()
                return true;
            }
            return false;
        }

        function Busqueda() {
            EjecutarPopupProgress();
            return true;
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

        function openPopup(strOpen) {
            open(strOpen, "Detalle", "status=1, width=1000, height=600, top=50, left=100");
        }

    </script>
    <style type="text/css">
        .hidencol
        {
            display: none;
        }
        .body
        {
            font: normal 12px auto "Trebuchet MS" , Verdana;
            background-color: #ffffff;
            color: #4f6b72;
        }
        .popUpStyle
        {
            font: normal 11px auto "Trebuchet MS" , Verdana;
            background-color: Gray;
            color: #4f6b72;
            padding: 6px;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
        .drag
        {
            background-color: Navy;
            cursor: move;
            border: solid 1px BLUE;
            font-size: smaller;
        }
        .updateProgressCONC
        {
            border-width: 1px;
            border-style: solid;
            background-color: #FFFFFF;
            position: absolute;
            width: 180px;
            height: 65px;
            top: 102px;
            left: -500px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div id="wrapper">
        <div id="contenedor" style="width: 940px;">
            <div class="myHeader" style="text-align: center;">
                Creacion OCCs</div>
            <div class="separar">
            </div>
            <div id="Panel">
                <asp:Panel ID="Panel1" runat="server">
                    <contenttemplate> 
                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>                    
                        
                         <asp:Accordion ID="Accordion1" runat="server" CssClass="acordion" HeaderCssClass="acordionHeader" 
                                       HeaderSelectedCssClass="acordionHeaderSelected" ContentCssClass="acordionContent" 
                                       SuppressHeaderPostbacks="False" ViewStateMode="Inherit" 
                                       SelectedIndex="0" BackColor="White">
                            <Panes>
                                <asp:AccordionPane ID="AccordionPane2" runat="server">
                                    <Header>Carga de Archivo</Header>
                            
                                    <Content>
                                        <div class="container" style="width:730px; height:100%; overflow-x:hidden; overflow-y:auto;">                                    

                                            <fieldset class="filtros" style="height:130px; width:650px;">
                                                <legend>
                                                </legend>
                                                <div class="separar">
                                                </div>
                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>           
                                                        <div class="fila">  
                                                            <%--<div class="textoControl estiloTexto" style="width:80px;">Tipo Servicio :</div>
                                                            <div class="controlCombo" style= "width:155px;">                                                     
                                                                <asp:DropDownList ID="ddlservicio" runat="server" CssClass="ArialFrm" style="text-align:center;" >
                                                                </asp:DropDownList>
                                                            </div>--%> 
                                                            <div class="textoControl estiloTexto" style="width:80px;">Tipo OCC :</div>
                                                            <div class="controlCombo" style= "width:155px;">                                                     
                                                                <asp:DropDownList ID="ddltipoOCC" runat="server" CssClass="ArialFrm" style="text-align:center;" >
                                                                </asp:DropDownList>
                                                            </div> 
                                                        </div> 
                                          
                                                        <div class="fila">    
                                                            <div class="textoControl estiloTexto" style="width:100px;">Adjuntar Archivo :</div>
                                                            <div class="controlCombo" style= "width:431px;">                                                     
                                                              
                                                                    <input id="fldArchivo" style="width: 431px; height: 22px" type="file" size="52" name="fldArchivo" enableviewstate="true"  runat="server" />
                                                            </div> 
                          
                                                        </div>
                                                       
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:PostBackTrigger ControlID="btnBuscar"  />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                                 <div class="fila">  
                                                    <div class="textoControl estiloTexto" style="width:110px;"></div>
                                                    <div class="controlBtnFiltro"> 
                                                        <asp:Button ID="btnBuscar" runat="server" Width="130px" class="Boton" Text="Cargar y Procesar" OnClientClick="javascript:return cargando();" >
                                                        </asp:Button>
                                                        <input id="hddAccion" type="hidden" runat="server" />
                                                    </div>
                                                    
                                                </div>
                                                <div id="espere" style="visibility:hidden"><img src="../../images/loading.gif" alt="" title="" />Procesando...</div>
                                                <div class="separar"></div>
                                               <asp:Label ID="lblRpta" runat="server" Font-Bold="True" ForeColor="Red" 
                                                        Width="95%" Font-Size="Small"></asp:Label>          
                                            </fieldset>                       
                                        </div>
                                        <!-- ********************************************************************************************--> 

 
                                            <!-- ********************************************************************************************-->
                                            <input id="hddNombreArchivo" type="hidden" runat="server" />
                                            <input id="hddNombreProceso" type="hidden" runat="server" />
                                            
                                    </Content>                            
                              </asp:AccordionPane>
                          </Panes> 

                            <Panes>
                              <asp:AccordionPane ID="AccordionPane1" runat="server">
                                  <Header>Consulta de Procesos de Creacion de OCCs</Header>
                                  <Content>
                                    <div class="container" style="width:750px; height:100%; overflow-x:hidden; overflow-y:auto;">                                    
                                        <div class="separar"></div>
                                        <div class="separar"></div>
                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <fieldset class="filtros" style="height:100px; width:727px;">
                                                    <legend></legend>
                                                    <div class="separar"></div>
                                           
                                                    <div class="fila"> 
                                                <div class="textoControl estiloTexto" style="width:90px;">Tipo OCCs :</div>
                                                <div class="controlCombo" style="width:120px;">                           
                                                    <asp:DropDownList ID="ddlBTipoOCC" runat="server" 
                                                                      Width="100%" Font-Size="10px" style="font-family: Arial" TabIndex="4" >
                                                    </asp:DropDownList>                            
                                                </div>
                                                <div class="textoControl estiloTexto" style="width:100px;">Fecha Desde :</div>
                                                <div class="controlFecha" style="width:90px;">
                                                    <asp:TextBox ID="txtFechaDesde" runat="server" Width="100%" Font-Size="10px" TabIndex="5"></asp:TextBox>                       
                                                </div>
                                                <div class="controlImg" style="text-align:right; width:30px;">
                                                    <rjs:popcalendar ID="PopCalendarFechaDesde" runat="server" 
                                                                    Control="txtFechaDesde" 
                                                                    Move="True" Separator="/" Shadow="True" 
                                                                    ControlFocusOnError="True" ShowErrorMessage="False" 
                                                                    ToolTip="Seleccionar fecha de inicio" 
                                                                    onchange="javascript:OcultarPopupProgress();" 
                                                                    style="margin-left: 0px" />  

                                                    <asp:MaskedEditExtender ID="MaskedEditExtenderFechaDesde" runat="server"
                                                                            TargetControlID="txtFechaDesde" 
                                                                            Mask="99/99/9999" 
                                                                            MaskType="Date"                                                                                                                                                 
                                                                            Enabled="True">
                                                    </asp:MaskedEditExtender>

                                                    <asp:MaskedEditValidator ID="MaskedEditValidatorFechaDesde" runat="server"
                                                                            ControlExtender="MaskedEditExtenderFechaDesde"
                                                                            ControlToValidate="txtFechaDesde" 
                                                                            EmptyValueMessage="Debe ingresar fecha"
                                                                            InvalidValueMessage="Fecha inválida"
                                                                            Display="None" EnableTheming="False" 
                                                                            ErrorMessage="MaskedEditValidatorFechaDesde" 
                                                                            SetFocusOnError="True">
                                                    </asp:MaskedEditValidator>
                                                
                                                    <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaDesde" runat="server"
                                                                                    TargetControlID="MaskedEditValidatorFechaDesde"
                                                                                    Enabled="True">
                                                    </asp:ValidatorCalloutExtender>
                                                </div>
                    
                                                <div class="textoControl estiloTexto" style="width:95px;">Fecha Hasta :</div>
                                                <div class="controlFecha" style="width:90px;">
                                                    <asp:TextBox ID="txtFechaHasta" runat="server" Width="100%" Font-Size="10px" 
                                                        TabIndex="6"></asp:TextBox>                       
                                                </div>
                                                <div class="controlImg" style="width:30px; text-align:right;">
                                                    <rjs:PopCalendar ID="PopCalendarFechaHasta" runat="server" 
                                                                    Control="txtFechaHasta" 
                                                                    Move="True" Separator="/" Shadow="True" 
                                                                    ControlFocusOnError="True" ShowErrorMessage="False" 
                                                                    ToolTip="Seleccionar fecha final" 
                                                                    onchange="javascript:OcultarPopupProgress();" />  

                                                    <asp:MaskedEditExtender ID="MaskedEditExtenderFechaHasta" runat="server"
                                                                            TargetControlID="txtFechaHasta" 
                                                                            Mask="99/99/9999" 
                                                                            MaskType="Date"                                                                                                                                                 
                                                                            Enabled="True">
                                                    </asp:MaskedEditExtender>

                                                    <asp:MaskedEditValidator ID="MaskedEditValidatorFechaHasta" runat="server"
                                                                             ControlExtender="MaskedEditExtenderFechaHasta"
                                                                             ControlToValidate="txtFechaHasta" 
                                                                             EmptyValueMessage="Debe ingresar fecha"
                                                                             InvalidValueMessage="Fecha inválida"
                                                                             Display="None" EnableTheming="False" 
                                                                             ErrorMessage="MaskedEditValidatorFechaHasta" 
                                                                             SetFocusOnError="True">
                                                    </asp:MaskedEditValidator>
                                                
                                                    <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaHasta" runat="server"
                                                                                  TargetControlID="MaskedEditValidatorFechaHasta"
                                                                                  Enabled="True">
                                                    </asp:ValidatorCalloutExtender>
                                                </div>
                                            </div> <!-- fin fila -->    
                                                    <div class="separar"></div>
                                                    <div class="separar"></div> 
                                                    <div class="fila"> 
                                                        <div class="textoControl estiloTexto" style="width:90px;"></div>

                                                        <div class="controlBtnFiltro">                                    
                                                            <asp:Button ID="btnBuscarProceso" OnClick="btnBuscarProceso_Click" runat="server" Text="Buscar" Width="100%" Height="23px" class="Boton" 
                                                            TabIndex="8" OnClientClick="javascript:Busqueda();"/>
                                                        </div>   
                                                        <div class="controlImg" style="width:20px;"></div>
                                                        <div class="controlBtnFiltro">                                    
                                                            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" Width="100%" Height="23px" class="Boton"  
                                                             OnClientClick="javascript:OcultarPopupProgress();" TabIndex="21" />
                                                        </div>
                                                        <div class="controlImg" style="width:20px;"></div>
                                                        <div class="controlBtnFiltro">                                                             
                                                        <asp:Button ID="btnExportar" runat="server" class="Boton" Height="23px" 
                                                            Text="Exportar" Width="100%" TabIndex="20" OnClientClick="javascript:OcultarPopupProgress();" /> 
                                                        </div>
                                                    </div>   
                             
                                                </fieldset> 

                                                <fieldset class="fieldsetTabla" style="height:410px; width:800px;">
                                                    <legend>LISTA DE LOS PROCESOS</legend>
                                                    <div class="separar"></div>
                                                    <div class="separar"></div>
                                                    <div class="panelTabla" style="height:380px; width:780px;">
                                                        <div style="overflow-x:auto; overflow-y:auto; height:250px; width:100%;">
                                                        <div class="panelTablaReg" style="width:100%;">   
                                                            <asp:UpdatePanel ID="UpdatePanel6" runat="server" >
                                                                <ContentTemplate>    
                                                                    
                                                                        <asp:GridView ID="gvListaProcesosOCCs" runat="server" AutoGenerateColumns="False"  Width="1100px"
                                                                            BackColor="White" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                                                            GridLines="Vertical" AllowSorting="false" AllowPaging="true" TabIndex="10" onMouseOver="javascript:OcultarPopupProgress()"> 
                                                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                                                            <HeaderStyle CssClass="MyDataGridHeader" />
                                                                            <PagerTemplate></PagerTemplate>
                                                                           <Columns>
                                                                            <asp:TemplateField HeaderText="Cód. Proceso" HeaderStyle-Wrap="false" ItemStyle-Font-Size="X-Small" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-Width="70px">
                                                                                <ItemTemplate> 
                                                                                   <a href="javascript:openPopup('wfrmDetalleCreacionOCCs.aspx?id=<%# Eval("idproceso") %>')"> <%# Eval("idproceso")%> </a>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>


                                                                            <asp:BoundField HeaderText="Nombre Archivo" DataField="nombre_archivo">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="130px" />
                                                                            </asp:BoundField>

                                                                             <asp:BoundField HeaderText="Tipo OCC" DataField="tipo_occ">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="90px" />
                                                                            </asp:BoundField>
                                                                        
                                                                            <asp:BoundField HeaderText="Total Registros" DataField="nro_registros">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                                                            </asp:BoundField>

                                                                            <asp:BoundField HeaderText="Reg. Exitoso" DataField="registrosOk">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                                                            </asp:BoundField>

                                                                              <asp:BoundField HeaderText="Reg. Error" DataField="registrosError">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                                                            </asp:BoundField>

                                                                            <asp:BoundField HeaderText="Estado" DataField="Estado">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                                                            </asp:BoundField>

                                                                            <asp:BoundField HeaderText="Fecha Registro" DataField="fechaProceso">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                                                                            </asp:BoundField>

                                                                            <asp:BoundField HeaderText="Usuario" DataField="Usuario">
                                                                                <HeaderStyle BackColor="#B8DBFE" />
                                                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                                                            </asp:BoundField>
                                                                        </Columns>
                               
                                                                            <EmptyDataTemplate>
                                                                                <em>No existe información a mostrar.</em>
                                                                            </EmptyDataTemplate>

                                                                        </asp:GridView>
                                                                     
                                                                </ContentTemplate> 
                                                                <Triggers>
                                                                    <asp:PostBackTrigger ControlID="btnExportar"  />                                        
                                                                </Triggers>                                                                       
                                                            </asp:UpdatePanel>    
                                                       </div><!--  fin div panelTablaReg-->
                                                       
                                                    </div><!-- fin overflow -->
                                                    <div class="fila" style="width:710px;">
                                                        <pag:PagerGridView ID="PagerGridResultados" runat="server" />
                                                        </div> 
                                                    </div><!--  fin div panelTabla  -->     
                                                </fieldset> <!--  fin fieldset tabla -->
                                           </ContentTemplate>
                                       </asp:UpdatePanel>
                                    </div> <!-- fin container -->                                
                                  </Content>
                             </asp:AccordionPane>
                         </Panes> 
                         </asp:Accordion>
                    </ContentTemplate>
                </asp:UpdatePanel> 
            </contenttemplate>
                </asp:Panel>
            </div>
        </div>
    </div>
    <!-- ********************************************************************************************-->
    <br />
    <!-- SALIDA DEL POPUP PROCESANDO PARA TODOS LOS TABS -->
    <!-- ********************************************************************************************-->
    <br />
    <asp:Panel ID="pnlProcesando" runat="server" CssClass="modalPopup">
        <asp:UpdateProgress ID="updateProcesando" DisplayAfter="0" runat="server">
            <ProgressTemplate>
                <div style="position: relative; text-align: center; width: 120px; height: 50px;">
                    <br />
                    <img alt="Procesando" src="../../images/loading.gif" style="vertical-align: middle;
                        line-height: 30px;">&nbsp;&nbsp; Procesando ...</img>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </asp:Panel>
    <br />
    <asp:ModalPopupExtender ID="ModalProgress" runat="server" TargetControlID="pnlProcesando"
        BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </asp:ModalPopupExtender>
    <asp:HiddenField ID="hidMsg" runat="server" />
    <asp:HiddenField ID="hidNombreArchivo" runat="server" />
    <asp:HiddenField ID="hddValidacion" runat="server" />
</asp:Content>
