<%@ Page Language="VB" MasterPageFile="~/Site.master" aspcompat=true AutoEventWireup="false" Inherits="SIOP.wfrmActualizacionPerfilLocucion"
    CodeBehind="wfrmActualizacionPerfilLocucion.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">

<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

    <style type="text/css">
        .style2
        {
            width: 616px;
        }
        .style8
        {
            width: 220px;
        }
        .style10
        {
            font-size: 11px;
            color: navy;
            font-family: Arial;
            text-decoration: none;
            font-weight: bold;
            text-align: right;
            vertical-align: middle;
            width: 616px;
            border-right-style: solid;
            border-right-color: inherit;
            border-right-width: 2px;
        }
        .style12
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 220px;
        }
        .style13
        {
            height: 5px;
            width: 220px;
        }
        .style14
        {
            width: 959px;
        }
        </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

<script language="javascript" type="text/javascript">
    
    var ModalProgress = '<%= modalProcesando.ClientID %>';

    function cargando() {
        var esperando = document.getElementById("espere");
        var boton = document.getElementById("MainContent_btnBuscar")

        esperando.style.visibility = "visible";

    }

</script>
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <table>
    <tr>
            <td class="TDCenter" colspan="2">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                ACTUALIZACION DIRECCION DE FACTURACION
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td align="center" class="TDRight">&nbsp;Tipo Archivo: 
                                    <asp:DropDownList ID="ddlservicio" runat="server" CssClass="ArialFrm" Width="180px"
                                        DataTextField="TipoAccion" DataValueField="TipoAccionId">
                                    </asp:DropDownList>
                        </td>
                        <td align="center" class="TDLeft">&nbsp;Adjuntar archivo: 
                            <input id="fldArchivo" style="width: 300px; height: 22px"
                                type="file" size="35" name="fldArchivo" runat="server" />&nbsp;                     
                            <asp:Button ID="btnBuscar" runat="server" Width="106px" CssClass="Boton" 
                                Text="Cargar" OnClientClick="cargando();">
                            </asp:Button>
                            </td>                            
                            

                        <td align="center" class="style12">&nbsp;</td>
                    </tr>
                    <tr>
                    <td colspan="2" style="height: 5px">&nbsp;</td>
                    <td class="style13">&nbsp;</td>
                    </tr>
                    <tr>
                        <td align="center" class="style2">&nbsp;</td>
                        <td align="center" class="style14">
                            <div id="espere" style="visibility:hidden" class="TDLeft"><img src="../../images/loading.gif" alt="" title="" />Procesando...</div></td>
                        <td align="center" class="style8">&nbsp;</td>
        </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" align="left" colspan="2">
                <asp:UpdatePanel ID="up1" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <table class="Arial10B" width="100%" cellspacing="0" cellpadding="0" border="0">
                            <tr>
                                <td align="center">
                                    <table cellpadding="0" cellspacing="0" align="center" 
                                        style="height: 43px; width: 91%">
                                        <tr>
                                            <td align="left" style="height: 40px;">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="0">
                                                    <ProgressTemplate>
                                                        <div id="processMessage" class="TDCenter">
                                                            <img src="../../images/loading.gif" alt="" title="" />Procesando...</div>
                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>

    <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress" Visible="false">
			<asp:UpdateProgress ID="prsProcesando" DisplayAfter="0" runat="server">
				<ProgressTemplate>
				    <div class="TDLeft" style="position: relative; top: 30%; text-align: center;">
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

    <asp:HiddenField ID="hidMsg" runat="server" />
    <asp:HiddenField ID="hidNombreArchivo" runat="server" />

    <asp:HiddenField ID="hddValidacion" runat="server" />

</asp:Content>
