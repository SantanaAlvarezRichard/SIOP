<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmConsultaOCCAnuladas.aspx.vb" Inherits="SIOP.wfrmConsultaOCCAnuladas" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Listado de OCCs Anuladas</title>
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js">
    </script>
    
     <script language="javascript" type="text/javascript">
         var ModalProgress;

         function ExportarPagina() {
             //ModalProgress = null;
             //ModalProgress = '<%= modalProcesando.ClientID %>';
             document.getElementById('hfAccion').value = 'E';
             form1.submit();
         }
      
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
            
        <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0"
        width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                LISTA DE OCC'S ANULADAS
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;
            </td>
        </tr>
        <tr id="trBusqueda" runat="Server" visible="true">
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <table width="100%">
                                <tr id="tr2" runat="Server">
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 35%" align="right">
                                        Cuenta :
                                    </td>
                                    <td style="width: 55%" class="TDLeft">
                                        
                                        <asp:Label ID="lblCuenta" runat="server"></asp:Label>
                                        &nbsp;
                                    </td>
                                    <td style="width: 5%">
                                        &nbsp;</td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr id="trCliente" runat="server" visible ="true">
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="updFechaCarga" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="trFecCArga" runat="Server">
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                            <td style="width: 35%" align="right">
                                                Cliente :
                                            </td>
                                            <td id="Td1" style="width: 55%" class="TDLeft" runat="server">
                                                <asp:Label ID="lblCliente" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 5%">
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr id="trMensaje" runat="server" visible ="true">
                        <td class="TDCenter" colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <table width="100%">
                                        <tr id="tr4" runat="Server">
                                            <td style="width: 100%">
                                                &nbsp;
                                                <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                </table>
            </td>
        </tr>

        <tr>
            <td class="TDCenter" style="height: 30px" align="center" colspan="2">
                <asp:UpdatePanel ID="updBotonera" runat="server">
                    <ContentTemplate>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <input id="btnExportar" style="WIDTH: 79px; CURSOR: hand;"
									        type="button"  value="Exportar" name="btnExportar" class="Boton" runat="server" onclick="ExportarPagina()" />
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr id="trGrillaConciliacion">
            <td class="TDCenter" colspan="2" align="center">
                <asp:UpdatePanel ID="updGrillaConciliacion" runat="server">
                    <ContentTemplate>
                        <table width="100%" align="center">
                            <tr id="trGrilla" runat="server" align="center">
                                <td class="TDCenter" align="center">
                                    <div style="overflow:auto; height:135px; width: 950px">
                                        <asp:GridView ID="gvOccs" runat="server" AutoGenerateColumns="False" CaptionAlign="Left"
                                            BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                            CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="1200px">
                                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                            </RowStyle>
                                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                            <PagerTemplate>
                                            </PagerTemplate>
                                            <Columns>
                                                <asp:BoundField DataField="Nro_occ" HeaderText="Nro. OCC"></asp:BoundField>
                                                <asp:BoundField DataField="Nombre_occ" HeaderText="Nombre OCC" >
                                                <ItemStyle HorizontalAlign="Justify" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Fac_seleccion" HeaderText="Fact.Seleccionada"></asp:BoundField>
                                                <asp:BoundField DataField="Periodo" HeaderText="Periodo"></asp:BoundField>
                                                <asp:BoundField DataField="Importe" HeaderText="Importe" 
                                                    DataFormatString="{0:F2}"></asp:BoundField>
                                                <asp:BoundField DataField="Comentario" HeaderText="Comentario" />
                                                <asp:BoundField DataField="Fecha_ingreso" HeaderText="Fecha Ingreso" />
                                                <asp:BoundField DataField="Cta_contable" HeaderText="Cta.Contable" />
                                                <asp:BoundField DataField="Fecha_validez" HeaderText="Fecha Validez" />
                                                <asp:BoundField DataField="Motivo_anulacion" HeaderText="Motivo Anulación" />
                                                <asp:BoundField DataField="Usuario" HeaderText="Usuario" />
                                                <asp:BoundField DataField="Fecha_proceso" HeaderText="Fecha Proceso" />
                                                <asp:BoundField DataField="Aplicativo" HeaderText="Origen" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div id="divpager" runat="server" style="text-align: center;"> 
                                        <pag:PagerGridView ID="PagerGrid3" runat="server" />
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr id="trPie" runat="Server" visible="true">
            <td class="TDLeft" style="padding-left: 0px; height: 56px" colspan="2">
                <table class="Arial10B" style="padding-left: 8px" cellspacing="0" cellpadding="0"
                    width="100%" border="0">
                    <tr>
                        <td class="TDCenter" colspan="4">
                            <table width="100%">
                                <tr id="tr3" runat="Server">
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                    <td style="width: 35%" align="right">
                                        Total de Occs Anuladas :
                                    </td>
                                    <td style="width: 55%" class="TDLeft">
                                        <asp:Label ID="txtTotalOccs" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 5%">
                                        &nbsp;
                                    </td>
                                </tr>
                                
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hfAccion" runat="server" />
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

    </form>
</body>
</html>
