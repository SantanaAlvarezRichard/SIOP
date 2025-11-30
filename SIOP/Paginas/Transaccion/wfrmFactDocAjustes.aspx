<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmFactDocAjustes" CodeBehind="wfrmFactDocAjustes.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

    <script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>

    <script language="javascript" type="text/javascript">
        var ModalProgress = '<%= modalProcesando.ClientID %>';
    </script>

    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                AJUSTE MASIVO
            </td>
        </tr>
        <tr>
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td align="center" style="width: 100%">
                            <table width="900px">
                                <tr>
                                    <td class="TDRight" style ="width: 300px">
                                        Tipo de Archivo: 
                                        &nbsp;
                                        <asp:DropDownList ID="ddlTipoArchivo" runat="server" 
                                            CssClass="ArialFrm" DataTextField="TipoArchivoNombre" 
                                            DataValueField="TipoArchivoId" Width="128px">
                                        </asp:DropDownList> 
                                    </td>
                                    <td style ="width: 10px">
                                        &nbsp;
                                    </td>
                                    <td class="TDLeft" style ="width: 390px">
                                        Archivo a Cargar: &nbsp;
                                        <input id="File" style="width: 280px;" type="file" size="30" name="fldArchivo" runat="server" />
                                    </td>
                                    <td class="TDLeft" style ="width: 200px">
                                        <asp:Button ID="btnBuscar" runat="server" Width="79px" CssClass="Boton" Text="Cargar">
                                        </asp:Button>                                   
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="TDCenter" colspan="2">
                <asp:UpdatePanel ID="upnlGrilla" runat="server">
                    <ContentTemplate>
                    <div style="overflow:auto; height:420px; Width:100%">
                            <asp:GridView ID="gvAjusteMasivo" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
                                PageSize="10" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                CellPadding="1" GridLines="Vertical"  Width="100%">
                                <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                </RowStyle>
                                <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                <Columns>
                                    <asp:BoundField HeaderText="Cadena" DataField="Cadena"></asp:BoundField>
                                    <asp:BoundField HeaderText="Respuesta" DataField="respuesta"></asp:BoundField>
                                     <asp:BoundField HeaderText="Mensaje" DataField="MsgError"></asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </div> 
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>

    <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress">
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


</asp:Content>
