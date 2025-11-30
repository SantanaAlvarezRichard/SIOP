<%@ Page aspcompat="true" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" Inherits="SIOP.wfrmAnulacionPago"
    CodeBehind="wfrmAnulacionPago.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
   
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
<script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
<script type="text/javascript" src="../../Scripts/jsUpdateProgress.js"></script>

<script language="javascript" type="text/javascript">
    document.onkeydown = function (evt) { return (evt ? evt.which : event.keyCode) != 13; }
    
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

    var ModalProgress = '<%=modalProcesando.ClientID %>';
</script>
<style type="text/css">
    .style6
    {
        FONT-SIZE: 11px;
        COLOR: navy;
        FONT-FAMILY: Arial;
        TEXT-DECORATION: none;
        FONT-WEIGHT: bold;
        text-align: left;
        vertical-align: middle;
        height: 100px;
    }
    .style7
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
          height: 14px;
      }
    .hidencol
    {
        display:none;
    }
    .style8
    {
        width: 9px;
    }
    .body
    {
        font: normal 12px auto "Trebuchet MS", Verdana;    
        background-color: #ffffff;
        color: #4f6b72;       
    }
    .popUpStyle
    {
        font: normal 11px auto "Trebuchet MS", Verdana;    
        background-color: Gray;
        color: #4f6b72; 
        padding:6px;      
        filter: alpha(opacity=70);
        opacity: 0.7;
    }
    .drag
    {
         background-color:Navy;
         cursor:move;
         border:solid 1px BLUE;
         font-size:smaller;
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
    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <table align="center" cellspacing="0" cellpadding="0" width="940px" border="0">
                <tr>
                    <td class="style7" align="center" colspan="5">
                        ANULACION DE PAGOS (Conciliación)
                    </td>
                </tr>
                <tr>
                    <td class="style6" style="padding-left: 0px; " colspan="4">
                 
                                <table cellspacing="0" cellpadding="0" border="0">
                                    <tr>
                                        <td  valign="top" class="style8">
                                            <table cellspacing="4" cellpadding="0" style="border:1px solid #95b7f3; height:80px; width:220px;">
                                                <tr>    
                                                    <td>Canal de Recaudo :&nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td align="center" valign="top">
                                                        <asp:DropDownList ID="ddlFuente" Width="200px" CssClass="ArialFrm" runat="server"
                                                                Height="25px" AutoPostBack="true" >
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="ddlVacio" Width="200px" CssClass="ArialFrm" runat="server"
                                                                Height="25px" AutoPostBack="true" Enabled="false">
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="ddlEntidad" Width="200px" CssClass="ArialFrm" runat="server"
                                                                Height="25px" AutoPostBack="true">
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="ddlCac" Width="200px" CssClass="ArialFrm" runat="server"
                                                                    Height="25px" AutoPostBack="True">
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="ddlATM" Width="200px" CssClass="ArialFrm" runat="server"
													              Height="25px" Visible="false" >
											            </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td>&nbsp;&nbsp;&nbsp;</td>
                                        <td valign="top">
                                            <table cellspacing="4" cellpadding="0" style="border:1px solid #95b7f3; height:80px; width:180px;">
                                                <tr>
                                                    <td>Tipo Servicio :&nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td align="center" valign="top">
                                                        <asp:DropDownList ID="ddlServicio" Width="160px" CssClass="ArialFrm" runat="server"
                                                              Height="25px" AutoPostBack="true">
                                                        </asp:DropDownList><br />
                                                        <asp:DropDownList ID="ddlProducto" Width="160px" CssClass="ArialFrm" runat="server"
                                                              Height="25px" AutoPostBack="true" Enabled="false" Visible="false">
                                                        </asp:DropDownList>
                                                        <asp:DropDownList ID="ddlVacio1" Width="160px" CssClass="ArialFrm" runat="server"
                                                              Height="25px" AutoPostBack="true" Enabled="false">
                                                        </asp:DropDownList>
                                                    </td> 
                                                </tr> 
                                            </table>
                                        </td>
                                        <td>&nbsp;&nbsp;&nbsp;</td>
                                        <td valign="top">
                                            <table cellspacing="4" cellpadding="0" style="border:1px solid #95b7f3; height:80px; width:140px;">
                                                <tr>
                                                    <td>Fecha de Pago:</td>
                                                </tr>
                                                <tr>
                                                    <td align="right" valign="top">
                                                        <label style="vertical-align:middle">del:</label>
                                                        &nbsp;
                                                        <asp:TextBox ID="txtFecInicio" runat="server" Width="64px" Font-Size="X-Small" TabIndex="1" ></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfvFecInicio" runat="server" ControlToValidate="txtFecInicio"
                                                            ErrorMessage="*" ForeColor="Red" Font-Bold="True" Font-Size="X-Small"></asp:RequiredFieldValidator>
                                                        <rjs:PopCalendar ID="PopCalendar1" runat="server" Control="txtFecInicio" Separator="/" AutoPostBack="True" /><br/>
                                                        <label style="vertical-align:middle">al:</label>
                                                        &nbsp;
                                                        <asp:TextBox ID="txtFecFin" runat="server" Width="64px" Font-Size="X-Small" TabIndex="2"></asp:TextBox>
                                                        &nbsp;
                                                        <rjs:PopCalendar ID="PopCalendar2" runat="server" Control="txtFecFin" Separator="/" AutoPostBack="True" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td>&nbsp;&nbsp;&nbsp;</td>
                                        <td  valign="top" class="style8">
                                            <table cellspacing="4" cellpadding="0" style="border:1px solid #95b7f3; height:80px; width:200px;">
                                                <tr>
                                                    <td>Filtro de estados :&nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td align="center" valign="top">
                                                        <asp:DropDownList ID="ddlFiltroEstado" Width="180px" CssClass="ArialFrm" runat="server"
                                                                Height="25px" AutoPostBack="true" >
                                                        </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    &nbsp; &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </tr>
                                </table>
                   
                    </td>
                    <td valign="middle">
                
                                &nbsp;<asp:Button ID="btnBuscar" runat="server" Width="80px" Height="24px" CssClass="Boton" Text="Buscar"
                                    Enabled="TRUE" OnClientClick="javascript:EjecutarPopupProgress();"></asp:Button>&nbsp;&nbsp;&nbsp; 
                        
                    </td>
                </tr>
                <tr>
                    <td class="TDCenter" colspan="5" style="height: 300px; width: 940px;">
               
                                <asp:Label ForeColor="Blue" runat="server" ID="lblMensajeAnulacion" Width="600px"></asp:Label>
                                <br />
                                <asp:Label ForeColor="Red" runat="server" ID="lblMensaje" Width="600px"></asp:Label>
                                <br />
                    
                        <asp:Panel ID="panelGrilla" runat="server"  ScrollBars="None" HorizontalAlign="Center" Visible="true" Height="300px" Width="940px">
                    
                                    <div style="overflow-x:auto; overflow-y:auto; height:250px; width:940px; border-bottom:1px solid black;" >
                                        <div class="panelTablaReg" style="width:920px;" >
                                            <asp:GridView ID="dgLista" runat="server" AutoGenerateColumns="false" CaptionAlign="Left"
                                                BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px" BackColor="White"
                                                CellPadding="1" GridLines="Vertical" AllowPaging="True" Width="96%" 
                                                ShowFooter="false" style="margin-top: 0px" Font-Size="XX-Small" PagerSettings-Visible="false" >
                                                <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                                                <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White">
                                                </RowStyle>
                                                <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                                                <Columns>
                                                    <asp:TemplateField   HeaderText=""  HeaderStyle-BackColor="#b8dbfe">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkSelectAll" runat="server" Text="" AutoPostBack="true" 
                                                                    OnCheckedChanged="chkSelectAll_CheckedChange" />
                                                        </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ckbsec" runat="server" />
                                                            </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="ID" HeaderStyle-BackColor="#b8dbfe" DataField="IDCOR" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="NRO OPE." HeaderStyle-BackColor="#b8dbfe" DataField="pNroOperacion" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:TemplateField HeaderText="COD. CLIENTE" HeaderStyle-Wrap="false" ItemStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="lnkCustDetails" Text='<%# DataBinder.Eval(Container.DataItem,"CODCLI") %>' OnClick="lnkCustDetails_Click"  />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="NOMBRE CLIENTE" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" DataField="NOMCLI" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false"></asp:BoundField>
                                                    <asp:BoundField HeaderText="MONEDA" HeaderStyle-BackColor="#b8dbfe" DataField="DESCMONEDA" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                                    <asp:BoundField HeaderText="MONTO" HeaderStyle-BackColor="#b8dbfe" DataField="MONTOSTR" ItemStyle-Font-Size="X-Small" ItemStyle-HorizontalAlign="Right"></asp:BoundField>
                                                    <asp:BoundField HeaderText="FECHA" HeaderStyle-BackColor="#b8dbfe" DataField="FECPAGO" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                                    <asp:BoundField HeaderText="ENTIDAD" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" DataField="CODFUENTE" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="ENT./CAC" HeaderStyle-BackColor="#b8dbfe" DataField="NOMFUENTE" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="CUSTOMER ID" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" DataField="CusId" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                                    <asp:BoundField HeaderText="RECIBO" HeaderStyle-BackColor="#b8dbfe"  DataField="Recibo" ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false"></asp:BoundField>
                                                    <asp:BoundField HeaderText="CLARO BILL" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" DataField="ClaroBill" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                                    <asp:BoundField HeaderText="PAYMENT ID" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" DataField="PayId" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                                    <asp:BoundField HeaderText="TS ID" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" DataField="TsId" ItemStyle-Font-Size="X-Small"></asp:BoundField>
                                                    <asp:TemplateField HeaderText="OBSERVACION" HeaderStyle-BackColor="#b8dbfe">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservaciones" runat="server" Font-Size="X-Small" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="NRO OPE. ORIG." HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" DataField="pNroOperCobOrig" ItemStyle-Font-Size="X-Small" ItemStyle-Width="100px"></asp:BoundField>
                                                    <asp:BoundField HeaderText="BD" HeaderStyle-BackColor="#b8dbfe" DataField="BDDest" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:TemplateField HeaderText="MOTIVO" HeaderStyle-BackColor="#b8dbfe" ItemStyle-Font-Size="X-Small" >
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddlMotivo" runat="server" Font-Size="X-Small"/>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="ESTADO_COD" HeaderStyle-BackColor="#b8dbfe" DataField="ESTADO" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="ESTADO" HeaderStyle-BackColor="#b8dbfe" DataField="ESTADODESC" ItemStyle-Font-Size="X-Small"  ItemStyle-Wrap="false"></asp:BoundField>
                                                    <asp:BoundField HeaderText="RESULTADO" HeaderStyle-BackColor="#b8dbfe" DataField="RESULTADO" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="MENSAJE RETORNO" HeaderStyle-Wrap="false" HeaderStyle-BackColor="#b8dbfe" DataField="MSGERROR" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small"  ></asp:BoundField>
                                                    <asp:BoundField HeaderText="CODBAN" HeaderStyle-BackColor="#b8dbfe" DataField="CODBAN" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="IDMONEDA" HeaderStyle-BackColor="#b8dbfe" DataField="CODMONEDA" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_CODAPLICACION" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pCodAplicacion" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_EXTORNO" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pExtorno" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_CODBANCO" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pCodBanco" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_CODREENVIA" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pCodReenvia" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_CODMONEDA" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pCodMoneda" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_TIPOIDENTIF" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pTipoIdentific" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_DATOIDENTIF" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pDatoIdentific" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_FECHAHORA" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pFechaHora" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_TRACE" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pTrace" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="ID DOC." HeaderStyle-BackColor="#b8dbfe" DataField="IDDOC" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WSA_IMPORTEPAGO" HeaderStyle-BackColor="#b8dbfe" DataField="pImportePago" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WS_TIPOSERVICIO" HeaderStyle-BackColor="#b8dbfe" DataField="pCodTipoServicio" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WSA_CODBANCOORIG" HeaderStyle-BackColor="#b8dbfe" DataField="pCodBancoOrig" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WSA_CODREENVIAORIG" HeaderStyle-BackColor="#b8dbfe" DataField="pCodReenviaOrig" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WSA_TRACEORIG" HeaderStyle-BackColor="#b8dbfe" DataField="pTraceOrig" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WSA_FECHAHORAORIG" HeaderStyle-BackColor="#b8dbfe" DataField="pFechaHoraOrig" ItemStyle-Font-Size="X-Small" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="WSA_NROOPECOBORIG" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="pNroOperCobOrig" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                    <asp:BoundField HeaderText="MOTIVO_ANULACION" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-CssClass="hidencol" ItemStyle-CssClass="hidencol"  DataField="Motanu" ItemStyle-Font-Size="X-Small" ></asp:BoundField>

                                                    <asp:BoundField HeaderText="TERMINAL" HeaderStyle-BackColor="#b8dbfe" HeaderStyle-Wrap="false" DataField="pIdATM" ItemStyle-Wrap="false" ItemStyle-Font-Size="X-Small" ></asp:BoundField>
                                                </Columns>
                           
                                            </asp:GridView> <!-- GB 05-2014 -->
                                        </div><!--  fin div panelTablaReg-->
                                    </div>
                                    <div style="text-align:center; height:auto;">
                                        <pag:PagerGridView ID="PagerGridErrores" runat="server" />
                                    </div>
                        
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">&nbsp;</td>
	            </tr>
                <tr>
                    <td colspan="4">
                
                                <asp:Button ID="btnProcesar" runat="server" Width="100px" CssClass="Boton" Text="Anular Pago"
                                    Enabled="False"></asp:Button>
                                    <cc1:ConfirmButtonExtender ID="btnProcesar_ConfirmButtonExtender"
                                        runat="server" ConfirmText="¿Esta seguro que desea anular los pagos seleccionados?"
                                        Enabled="True" TargetControlID="btnProcesar">
                                    </cc1:ConfirmButtonExtender>
                                        &nbsp;&nbsp;&nbsp; 
                                <asp:Button ID="btnCambioEstado" runat="server" Width="100px" CssClass="Boton" Text="Cambiar Estado"
                                    Enabled="False"></asp:Button>
                                    <cc1:ConfirmButtonExtender ID="btnCambioEstado_ConfirmButtonExtender"
                                        runat="server" ConfirmText="¿Esta seguro que desea deshabilitar los pagos seleccionados?"
                                        Enabled="True" TargetControlID="btnCambioEstado">
                                    </cc1:ConfirmButtonExtender>
                                     &nbsp;&nbsp;&nbsp; 
                                <asp:Button ID="btnExportar" runat="server" Width="100px" CssClass="Boton" Text="Exportar" TargetControlID="btnExportar"></asp:Button>
                   
                    </td>
                </tr>
                          
            </table>
        </ContentTemplate>  
        <Triggers>
            <asp:PostBackTrigger ControlID="btnProcesar" />
            <asp:PostBackTrigger ControlID="btnCambioEstado" />
            <asp:PostBackTrigger ControlID="btnExportar" />
            <asp:PostBackTrigger ControlID="dgLista" />
            
        </Triggers>
    </asp:UpdatePanel> 
<asp:Button runat="server" ID="btnShowModalPopup" style="display:none"/>
<cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server" 
    TargetControlID="btnShowModalPopup"
    PopupControlID="divPopUp" 
    BackgroundCssClass="popUpStyle" 
    PopupDragHandleControlID="panelDragHandle"
    DropShadow="true"
    />
<br />
 
<div class="body" id="divPopUp" style="display:none; width:800px; height:320px">
    
    <asp:Panel runat="Server" ID="panelDragHandle" CssClass="drag" >
        Arrastre para mover esta caja de dialogo 
    </asp:Panel>
    <asp:Panel runat="server" ID="panelConsulta" >
    <table style="padding-right: 8px; padding-left: 8px" cellspacing="0" cellpadding="0" width="800px"
        border="0">
        <tr>
            <td class="style7" align="center" colspan="2">
                ESTADO DE CUENTA (RESUMIDO)
            </td>
        </tr>
    </table>
       <br />
    <table  cellspacing="0" cellpadding="0" width="800px" border="0">
        <tr>
            <td>
                &nbsp;&nbsp;
                <asp:Label runat="server" ID="lblText1" Text="Código de Cliente : " Font-Size="8"></asp:Label>
                <asp:Label ID="lblCustValue" runat="server" Font-Size="8"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;&nbsp;
                <asp:Label runat="server" ID="lblText2" Text="Nombre de Cliente : " Font-Size="8"></asp:Label>
                <asp:Label ID="lblNombreCliente" runat="server" Font-Size="8"></asp:Label>
            </td>
            <td>
                &nbsp;&nbsp;
                <asp:Label runat="server" ID="Label1" Text="Saldo Actual : " Font-Size="8"></asp:Label>
                <asp:Label ID="lblSaldoActual" runat="server" Font-Size="8"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <asp:Panel ID="panel2" runat="server" Height="190px" HorizontalAlign="Center" 
                            ScrollBars="both" Width="780px">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="dgDetalleEstadoCuenta" runat="server" AllowPaging="false" 
                                        AutoGenerateColumns="false" BackColor="White" BorderColor="#C9DFFD" 
                                        BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                        Font-Size="XX-Small" GridLines="Vertical" PageSize="100" ShowFooter="false" 
                                        style="margin-top: 0px" Width="98%">
                            <AlternatingRowStyle BackColor="#E2F0FE"></AlternatingRowStyle>
                            <RowStyle Font-Size="11px" Font-Names="Arial" ForeColor="#4A3C8C" BackColor="White"></RowStyle>
                            <HeaderStyle CssClass="MyDataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundField DataField="xTipoDocumento" HeaderStyle-BackColor="#b8dbfe" 
                                                HeaderText="Tipo Doc." 
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="50px" />
                                <asp:BoundField DataField="xNroDocumento" HeaderStyle-BackColor="#b8dbfe" 
                                                HeaderText="Nro Documento" 
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="xDescripDocumento" HeaderStyle-BackColor="#b8dbfe" 
                                                HeaderText="Descripción" 
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="xEstadoDocumento" HeaderStyle-BackColor="#b8dbfe" 
                                                HeaderText="Estado" 
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="xFechaRegistro" HeaderStyle-BackColor="#b8dbfe" 
                                                 HeaderText="Fec. Registro" 
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="100px"/>
                                <asp:BoundField DataField="xFechaEmision" HeaderStyle-BackColor="#b8dbfe" 
                                                 HeaderText="Fec. Emision" 
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="100px"/>
                                <asp:BoundField DataField="xFechaVencimiento" HeaderStyle-BackColor="#b8dbfe" 
                                                 HeaderText="Fec. Vencimiento" 
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="100px" />
                                <asp:BoundField ItemStyle-Width="60px" HeaderText="Moneda" 
                                                HeaderStyle-BackColor="#b8dbfe" DataField="xMoneda" 
                                                ItemStyle-Font-Size="X-Small"/>
                                <asp:BoundField DataField="xSaldoCuenta" HeaderStyle-BackColor="#b8dbfe" 
                                                 HeaderText="Monto" ItemStyle-Font-Size="X-Small" 
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false" />
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <asp:Button ID="btnClosePopup" runat="server" CssClass="Boton" Text="Cerrar" 
                            ToolTip="Cerrar" Width="100px" />
            </td>
        </tr>
    </table>
   
   <br />
   </asp:Panel>
</div>        
    
    <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgressCONC" >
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

    <asp:HiddenField ID="hddValidacion" runat="server" />
</asp:Content>
