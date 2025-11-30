<%@ Page Title="" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmGenerarPrebilling" Codebehind="wfrmGenerarPrebilling.aspx.vb" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
<script language="javascript" type="text/javascript">

    var ModalProgress = '<%= modalProcesando.ClientID %>';

        function Limpiar() {

            var par;
            var par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "0";
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }

        function Generar() {

            var par;
            var lista;

            par = document.getElementById("<%= hddValidacion.ClientID %>");
            par.value = "1";

            lista = document.getElementById('<%=lstServicios.ClientID %>');
            if (lista.length == 0) {
                return alert("Ingrese el servicio");             
            }

            lista = document.getElementById('<%=lstOcc.ClientID %>');
            if (lista.length == 0) {
                return alert("Ingrese Occ");
            }

            lista = document.getElementById('<%=lstPlanes.ClientID %>');
            if (lista.length == 0) {
                return alert("Ingrese el plan"); 
            }

            lista = document.getElementById('<%=lstCampanha.ClientID %>');
            if (lista.length == 0) {
                return alert("Ingrese la campaña consumer"); 
            }

            lista = document.getElementById('<%=lstCampanhaBus.ClientID %>');
            if (lista.length == 0) {
                return alert("Ingrese la campaña business"); 
            }

            lista = document.getElementById('<%=lstTickler.ClientID %>');
            if (lista.length == 0) {
                return alert("Ingrese tickler"); 
            }

            lista = document.getElementById('<%=lstMotivo.ClientID %>');
            if (lista.length == 0) {
                return alert("Ingrese motivo"); 
            }

            if (confirm("¿Seguro desea Generar?")) {
           par.value = "0";
           ModalProgress = '<%= modalProcesando.ClientID %>';

            }
                         
        }

        function agregarServicios() {
             var url;
             var w = 505;
             var h = 500;
             url = 'wfrmBuscarServicios.aspx?';
             url += 'w=' + w + '&h=' + h;
             abrirVentana(url, "", w, h, 'wfrmBuscarOcc', true);
         }

         function agregarOcc() {
             var url;
             var w = 505;
             var h = 500;
             url = 'wfrmBuscarOcc.aspx?';
             url += 'w=' + w + '&h=' + h;
             abrirVentana(url, "", w, h, 'wfrmBuscarOcc', true);
         }

         function agregarPlanes() {
             var url;
             var w = 505;
             var h = 500;
             url = 'wfrmBuscarPlanes.aspx?';
             url += 'w=' + w + '&h=' + h;
             abrirVentana(url, "", w, h, 'wfrmBuscarPlanes', true);
         }

         function agregarCampanas() {
             var url;
             var w = 505;
             var h = 500;
             url = 'wfrmBuscarCampanas.aspx?';
             url += 'w=' + w + '&h=' + h;
             abrirVentana(url, "", w, h, 'wfrmBuscarCampanas', true);
         }

         function agregarCampanasBu() {
             var url;
             var w = 505;
             var h = 500;
             url = 'wfrmBuscarCampanasBusiness.aspx?';
             url += 'w=' + w + '&h=' + h;
             abrirVentana(url, "", w, h, 'wfrmBuscarCampanasBusiness', true);
         }

         function agregarTickler() {
             var url;
             var w = 400;
             var h = 500;
             url = 'wfrmBuscarTickler.aspx?';
             url += 'w=' + w + '&h=' + h;
             abrirVentana(url, "", w, h, 'wfrmBuscarTickler', true);
         }

         function agregarMotivo() {
             var url;
             var w = 505;
             var h = 500;
             url = 'wfrmBuscarMotivoActivacion.aspx?';
             url += 'w=' + w + '&h=' + h;
             abrirVentana(url, "", w, h, 'wfrmBuscarMotivoActivacion', true);
         }
</script>
    <style type="text/css">
        .style22
        {
            width: 87%;
        }
        .style27
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 15%;
        }
        .style28
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 22%;
        }
        .style29
        {
            width: 10%;
        }
        .style31
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 418px;
        }
        .style33
        {
            border: 1px solid #95b7f3;
            FONT-WEIGHT: bold;
            FONT-SIZE: 7.5pt; /*   10pt; */;
            COLOR: #003399;
            FONT-FAMILY: Verdana;
            TEXT-DECORATION: none;
            BACKGROUND-IMAGE: url('../../images/toolgrad.gif');
            BACKGROUND-REPEAT: repeat-x;
            BACKGROUND-COLOR: #9ebff6;
            width: 897px;
            height: 18px;
        }
        .style34
        {
            width: 897px;
        }
        .style36
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 15%;
            height: 89px;
        }
        .style37
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 22%;
            height: 89px;
        }
        .style38
        {
            height: 89px;
        }
        .style39
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 13%;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <center>
    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js">
    </script>
    	
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true" AsyncPostBackTimeout="10000">
    </asp:ScriptManager>
    <httpRuntime executionTimeout="100000" />
    <%--    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true" ScriptMode="Inherit">
    </asp:ScriptManager>--%>
   
    <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress">
			<asp:UpdateProgress ID="prsProcesando" DisplayAfter="0" runat="server">
				<ProgressTemplate>
				    <div class="TDLeft" style="position: relative; top: 30%; text-align: center">
				        <img src="../../images/loading.gif" style="vertical-align: middle" alt="Processing" />
				        Procesando ...
				    </div>
				</ProgressTemplate>
			</asp:UpdateProgress>
	</asp:Panel>

	<cc1:ModalPopupExtender 
        ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
		BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </cc1:ModalPopupExtender>

    <asp:HiddenField ID="hddValidacion" runat="server" />

        <asp:UpdatePanel ID="upnlFormulario" runat="server">
            <ContentTemplate>
                <table>
                    <tr>
                        <td class="style33"  align="center">
                            GENERACIÓN DE MUESTRA - PROCESO PREBILLING
                        </td>
                    </tr>
                    <tr>
                        <td class="style34">
                            
                        </td>
                    </tr>
                    <tr>
            <td align="center" class="style34">
                <table 
                    style="width: 99%; background-position:center; height: 504px;">
                    <tr>
                        <td class="style22">
                            <asp:Panel ID="pnlInicial" runat="server" Width="697px">
                                <table style="width: 98%; height: 19px;">
                                    <tr>
                                        <td class="style39">
                                            Ciclo :    
                                        </td>
                                        <td class="TDLeft" style="width:90%">
                                            <asp:DropDownList 
                                                ID="dllCiclo" runat="server" Width="50px" 
                                                DataTextField="CICLO" DataValueField="CICLO">
                                            </asp:DropDownList>   
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>     
                    <tr>
                        <td colspan="2" class="style22">
                            <asp:Panel ID="pnlTrafico" runat="server" Width="696px" Height="445px">
                            <table style="width: 99%">
                                <tr>
                                    <td class="style27" style="vertical-align:top"  >
                                        <br />
                                        Servicios :    
                                    </td>
                                    <td class="style28">
                                        <asp:ListBox ID="lstServicios" runat="server" Width="200px" >
                                        </asp:ListBox>
                                    </td>
                                    <td valign="top">
                                        <a href="javascript:agregarServicios()"  style="text-decoration:none">
                                        <br />
                                        <img src="../../images/ico_lupa.gif" style="text-decoration: none; border-style:inherit" border="none"/></a>                                      
                                    </td>
                                    <td class="style29">                                        
                                    </td>
                                    <td class="style27" style="vertical-align:top"  >
                                        <br />
                                        OCC :    
                                    </td>
                                    <td class="style31">
                                        <asp:ListBox ID="lstOcc" runat="server" Width="200px">
                                        </asp:ListBox>
                                    </td>
                                    <td valign="top">
                                        <a href="javascript:agregarOcc()"  style="text-decoration:none">
                                        <br />
                                        <img src="../../images/ico_lupa.gif" style="text-decoration: none; border-style:inherit" border="none"/></a>                                      
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style27" style="vertical-align:top"  >
                                        <br />
                                        Planes :    
                                    </td>
                                    <td class="style28">
                                        <asp:ListBox ID="lstPlanes" runat="server"  Width="200px">
                                        </asp:ListBox>
                                    </td>
                                    <td valign="top">
                                        <a href="javascript:agregarPlanes()"  style="text-decoration:none">
                                        <br />
                                        <img src="../../images/ico_lupa.gif" style="text-decoration: none; border-style:inherit" border="none"/></a>                                      
                                    </td>
                                    <td class="style29">                                        
                                    </td>
                                    <td class="style27" style="vertical-align:top"  >
                                        <br />
                                        Campaña Consumer :    
                                    </td>
                                    <td class="style31">
                                        <asp:ListBox ID="lstCampanha" runat="server" Width="200px">
                                        </asp:ListBox>
                                    </td>
                                    <td valign="top">
                                        <a href="javascript:agregarCampanas()"  style="text-decoration:none">
                                        <br />
                                        <img src="../../images/ico_lupa.gif" style="text-decoration: none; border-style:inherit" border="none"/></a>                                      
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style27" style="vertical-align:top"  >
                                        <br />
                                        Campañas Business :      
                                    </td>
                                    <td class="style28">
                                        <asp:ListBox ID="lstCampanhaBus" runat="server" Width="200px">
                                        </asp:ListBox>
                                    </td>
                                    <td valign="top">
                                        <a href="javascript:agregarCampanasBu()"  style="text-decoration:none">
                                        <br />
                                        <img src="../../images/ico_lupa.gif" style="text-decoration: none; border-style:inherit" border="none"/></a>                                      
                                    </td>
                                    <td class="style29">                                        
                                    </td>
                                    <td class="style27" style="vertical-align:top"  >
                                        <br />
                                        Tickler :    
                                    </td>
                                    <td class="style31">
                                        <asp:ListBox ID="lstTickler" runat="server" Width="200px">
                                        </asp:ListBox>
                                    </td>
                                    <td valign="top">
                                        <a href="javascript:agregarTickler()"  style="text-decoration:none">
                                        <br />
                                        <img src="../../images/ico_lupa.gif" style="text-decoration: none; border-style:inherit" border="none"/></a>                                      
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style36" style="vertical-align:top"  >
                                        <br />
                                        Motivo :      
                                    </td>
                                    <td class="style37">
                                        <asp:ListBox ID="lstMotivo" runat="server" Width="200px">
                                        </asp:ListBox>
                                    </td>
                                    <td valign="top" class="style38">
                                        <a href="javascript:agregarMotivo()"  style="text-decoration:none">
                                        <br />
                                        <img src="../../images/ico_lupa.gif" style="text-decoration: none; border-style:inherit" border="none"/></a>                                      
                                    </td>
                                    <td colspan="3" class="style38">
                                        </td>
                                </tr>
                                <tr>
                                    <td colspan="7">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="TDCenter" colspan="7">
                                        <asp:Button ID="btnGenerar" runat="server" CssClass="Boton" Text="Generar" 
                                            Width="79px" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="Generar()"/>
                                        &nbsp;
                                        <asp:Button ID="btnLimpiar" runat="server" CssClass="Boton" Text="Limpiar" 
                                            Width="79px" CausesValidation="False" UseSubmitBehavior="False" OnClientClick="Limpiar()"/>
                                    </td>
                                </tr>
                            </table>    

                            </asp:Panel> 
                        </td>
                    </tr>
                </table>
                
            </td>
        </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    
    </center>
</asp:Content>

