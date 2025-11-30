<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmReporteSeguimiento.aspx.vb" Inherits="SIOP.wfrmReporteSeguimiento" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>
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
        <div class="myHeader" style="text-align:center;">SEGUIMIENTO Y CONTROL</div>            
        <div class="separar"></div>

        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>

                <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                    <asp:View ID="View1" runat="server">
                        <fieldset class="filtros-1">
                            <legend>Búsqueda</legend>
                            <div class="separar"></div>

                            <div class="fila">  
                                <div class="textoControl estiloTexto">Fecha de Proceso :</div>
                                <div class="controlTXT-corto">                       
                                    <asp:TextBox ID="txtFechaInicio_v1" runat="server" Width="100%" Font-Size="10px" MaxLength="10" TabIndex="1" />
                                </div>    
                                <div class="controlTXT-corto" style="width:30px;text-align:left;margin-left:15px;">                       
                                    <rjs:PopCalendar ID="pcalFecInicio" runat="server" Control="txtFechaInicio_v1" 
                                                Move="True" Separator="/" Shadow="True"/>
                                </div>
                                <div class="textoControl estiloTexto" style="width:30px;text-align:center;"> al </div>
                                <div class="controlTXT-corto">                       
                                    <asp:TextBox ID="txtFechaFin_v1" runat="server" Width="100%" Font-Size="10px" MaxLength="10" TabIndex="2" />
                                </div>
                                <div class="controlTXT-corto" style="width:50px;text-align:left;margin-left:15px;">                       
                                    <rjs:PopCalendar ID="pcalFecFin" runat="server" Control="txtFechaFin_v1" 
                                        Move="True" Separator="/" Shadow="True" />
                                </div>                      
                            </div> 
                            <div class="fila">
                                <div class="textoControl estiloTexto">Estado :</div>
                                <div class="controlTXT">                       
                                    <asp:DropDownList ID="ddlEstado_v1" runat="server" Width="100%" TabIndex="3" Font-Size="10px" >
                                    </asp:DropDownList>
                                </div>
                                <div class="controlBtnFiltro" style="margin-right:20px;float:right;">
                                    <asp:Button ID="btnBuscar_v1" runat="server" class="Boton" Height="23px" 
                                            Text="Buscar" Width="100%" TabIndex="4" 
                                            OnClientClick="javascript:EjecutarPopupProgress();" />
                                </div> 
                            </div>
                        </fieldset>
                        
                        <div class="separar"></div>

                        <fieldset class="fieldsetTabla">
                            <legend>Resultado de la búsqueda</legend>
                            <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                            <div id="idTabla" runat="server" class="panelTabla-4">    
                                <div style="overflow-x:hidden; overflow-y:auto; height:345px; width:100%;"> 
                                    <div class="panelTablaReg-4">
                                        <asp:GridView ID="gvListaSeguimiento_v1" runat="server" 
                                            AutoGenerateColumns="False" ackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                            GridLines="Vertical" Width="100%" AllowPaging="True" PageSize = "10"
                                            DataKeyNames="pLote,pTipoProceso,pEntidad,pTipoPago,pFechaRegistro,pFechaInicio,pFechaFin,pEstado,pCodigoReproceso,pEntidadID"
                                            onMouseOver="javascript:OcultarPopupProgress()">

                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                            <HeaderStyle CssClass="MyDataGridHeader" />

                                            <Columns>
                                                <asp:BoundField DataField="pLote" HeaderText="Lote" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pTipoProceso" HeaderText="Tipo Proceso" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="pEntidad" HeaderText="Entidad" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="pTipoPago" HeaderText="Tipo Pago" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pFechaRegistro" HeaderText="Fecha de Proceso" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pFechaInicio" HeaderText="Fecha Inicio" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pFechaFin" HeaderText="Fecha Fin" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pEstado" HeaderText="Estado" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pCodigoReproceso" HeaderText="CodReproceso" Visible="false">
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pEntidadID" HeaderText="IdEntidad" Visible="false">
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="Detalle">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgBtnVer" runat="server" 
                                                            ImageUrl="~/images/ico_lupa.gif" TabIndex="7" 
                                                            onclick="imgBtnVer_Click" />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle"/>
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
                                    </div>
                                </div>
                            </div>
                        </fieldset>
                    </asp:View>

                    <asp:View ID="View2" runat="server">
                        <asp:HiddenField ID="txtLote" runat="server" />
                        <asp:HiddenField ID="txtCodReproceso" runat="server"/>
                        <asp:HiddenField ID="txtEntidad" runat="server"/>
                        <fieldset class="fieldsetTabla" style="height:500px">
                            <legend>Detalle del proceso</legend>
                            <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                            <div id="Div1" runat="server" class="panelTabla-4" style="height:430px;">    
                                <div style="overflow-x:hidden; overflow-y:auto; height:450px; width:100%;"> 
                                    <div class="panelTablaReg-4">
                                        
                                        <asp:GridView ID="gvListaSeguimientoDet_v1" runat="server"
                                        AutoGenerateColumns="False" ackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                            GridLines="Vertical" Width="100%" AllowPaging="True" PageSize = "10"
                                            onMouseOver="javascript:OcultarPopupProgress()"
                                            DataKeyNames="pOrden,pActividad,pFechaInicioDetalle,pFechaFinDetalle,pEstado,pObservacion">

                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                            <HeaderStyle CssClass="MyDataGridHeader" />

                                            <Columns>
                                                <asp:BoundField DataField="pOrden" HeaderText="Orden" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pActividad" HeaderText="Actividad" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" 
                                                    VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pFechaInicioDetalle" HeaderText="Fecha Inicio" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pFechaFinDetalle" HeaderText="Fecha Fin" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pEstado" HeaderText="Estado" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="pObservacion" HeaderText="Observaciones" >
                                                    <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" 
                                                    VerticalAlign="Middle" />
                                                </asp:BoundField>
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
                                                        <asp:DropDownList ID="paginasDropDownList_consultaDet" runat="server" AutoPostBack="true" OnSelectedIndexChanged="GoPage_consultaDet" Style="vertical-align: middle" Width="60px">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="textoPieTabla estiloTexto">
                                                        Cantidad de páginas :
                                                    </div>
                                                    <div class="controlPieTabla estiloTexto">
                                                        <asp:Label ID="lblTotalNumerosPaginas_consultaDet" runat="server" Text="0" Width="30px"
                                                            Font-Size="Small"></asp:Label>
                                                    </div>
                                                </div>
                                            </PagerTemplate>
                                        </asp:GridView>
                                        
                                    </div>
                                </div>
                            </div>

                             <div>  
                                <div class="controlTXT-corto" style="float:right;margin-right:20px;">                       
                                    <asp:Button ID="ButtonCerrar" runat="server" class="Boton" Height="23px" 
                                            Text="Cerrar" Width="100%" />
                                </div>
                                <div style="clear:both"></div>
                            </div>
                        </fieldset>
                    </asp:View>
                </asp:MultiView>

                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                         TargetControlID="txtFechaInicio_v1"
                                         FilterType="Numbers,Custom" ValidChars="/" />
                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                         TargetControlID="txtFechaFin_v1"
                                         FilterType="Numbers,Custom" ValidChars="/" />

                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                        ErrorMessage="Ingrese rango inicial de fecha." 
                                        ControlToValidate="txtFechaInicio_v1" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v1" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" 
                                        TabIndex="11" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                        ErrorMessage="Ingrese rango final de fecha." 
                                        ControlToValidate="txtFechaFin_v1" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v1" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" 
                                        TabIndex="11" />

                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaInicio" runat="server"
                                          TargetControlID="RequiredFieldValidator1" 
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
                <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaFin" runat="server"
                                          TargetControlID="RequiredFieldValidator2" 
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
         </ContentTemplate>
         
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
            //alert("AA");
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
        //var mpeSeleccion = '';

        function CancelClick() {
        }

    </script>

</asp:Content>
