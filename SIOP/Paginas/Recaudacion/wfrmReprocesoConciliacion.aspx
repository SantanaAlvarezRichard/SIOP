<%@ Page MaintainScrollPositionOnPostback="true" AspCompat="true" Title="" Language="vb"
    AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmReprocesoConciliacion.aspx.vb"
    Inherits="SIOP.wfrmCargaArchivo"

     %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="RJS.Web.WebControl.PopCalendar.Net.2010" Namespace="RJS.Web.WebControl"
    TagPrefix="rjs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/Reproc.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../Scripts/jquery/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="../../Scripts/jquery/jquery.validate.min.js"></script>
    <script type="text/javascript">


        $(document).ready(function () {
            var objFldArchivo = document.getElementById("<%=fldArchivo.ClientID %>");
            objFldArchivo.readOnly = false;
        });

        function ValidaCarga() {

            var combo;
            var file;
            var btnCarga

            combo = document.getElementById('<%=ddlEntidad_TabCargaArchivo.ClientID %>');
            file = document.getElementById('<%=fldArchivo.ClientID %>');
            btnCarga = document.getElementById('<%=btnCargarArchivo_TabCargaArchivo.ClientID %>');

            if (combo.value == "") {
                alert("Debe seleccionar una entidad.");
                return false;
            }

            if (file.value == "") {
                alert("Debe seleccionar archivo para procesar.");
                return false;
            }

            var strData = new Object();
            var nombreArchivo;
            var Pos1;
            var Pos;
            var respuesta;
            Pos1 = file.value.toString().lastIndexOf("\\");
            nombreArchivo = file.value.toString().substring(Pos1 + 1, file.value.length).toString()
            strData.nombreArchivo = nombreArchivo;
            strData.codigoEntidad = combo.value;

            try {
                $.ajax({
                    type: "post",
                    url: 'wfrmReprocesoConciliacion.aspx/WMValidaNombreArchivo',
                    data: JSON.stringify(strData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    cache: false,
                    success: function (data) {
                        respuesta = data.d;
                    }
                    , error: function (xhr, status, error) {
                        alert('error' + xhr.responseText);
                    }
                });

            } catch (e) {
                alert(e.message);
            }

            if (respuesta == "") {
                btnCarga.value = "Procesando...";
                file.readOnly = true;
                btnCarga.disabled = true;
            }
            else {
                alert(respuesta);
                return false;
            }
            return true;
        }

        function ValidaGrilla() {

            var filas;
            var cantidad;
            cantidad = 0;
            filas = document.getElementById('<%=gvArchivosConciliacion.ClientID %>')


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

        function Borrar() {
            var who = document.getElementById("<%=fldArchivo.ClientID %>");
            var who2 = who.cloneNode(false);
            who2.onchange = who.onchange;
            who.parentNode.replaceChild(who2, who);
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

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="360000">
    </asp:ScriptManager>
    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Width="90%"
        BorderStyle="None" Style="width: 100%; min-height: 1024px;" TabIndex="3">
        <asp:TabPanel runat="server" ID="TabPanel1" Style="width: 960px; min-height: 530px;"
            HeaderText="CARGA DE ARCHIVO">
            <HeaderTemplate>
                CARGA DE ARCHIVO
</HeaderTemplate>
            
<ContentTemplate>
                <div class="separar">
                </div>
                <div class="separar">
                </div>
                <div class="contenedor">
                    <fieldset class="panelDatos">
                        <legend>DATOS DE LA CARGA</legend>
                        <div class="panelDatos">
                            <div class="separar">
                            </div>
                            <div class="fila">
                                <div class="fila">
                                    <div class="textoControl estiloTexto">
                                        Entidad :</div>
                                    <div class="controlCombo">
                                     
                                        <asp:UpdatePanel ID="UpdateCargaDatos" runat="server">
                                            <ContentTemplate>

                                                <asp:DropDownList ID="ddlEntidad_TabCargaArchivo" runat="server" Width="100%" Font-Size="10px"
                                                    Style="font-family: Arial" AutoPostBack="True" onchange="javascript:OcultarPopupProgress();">
                                                </asp:DropDownList>
                                            
                                            </ContentTemplate>
                                            </asp:UpdatePanel>

                                    </div>
                                </div>
                                <div class="separar">
                                </div>
                                <div class="fila">
                                    <div class="textoControl estiloTexto">
                                        Archivo :</div>
                                    <div class="controlLbl" style="width: 600px;">
                                        <input id="fldArchivo" style="width: 100%; height: 22px" type="file" size="52" runat="server" />
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</input></input></input>&nbsp;&nbsp;</div>
                                    <div class="controlImg">
                                    </div>
                                </div>
                                <div class="separar">
                                </div>
                                <div class="panelBotones">
                                    <div>
                                        <div class="textoControl">
                                        </div>
                                        <div class="controlBtn" style="width: 110px;">
                                            <asp:Button ID="btnCargarArchivo_TabCargaArchivo" runat="server" 
                                                Text="Cargar Archivo" Width="100%" Height="23px" class="Boton" 
                                                OnClientClick="if(!ValidaCarga()){return false};" UseSubmitBehavior="False" />

                                        </div>
                                    </div>
                                </div>
                                <div class="separar">
                                </div>
                            </div>
                    </fieldset>
                </div>
            
</ContentTemplate>
        
</asp:TabPanel>
        <asp:TabPanel runat="server" ID="TabPanel3" Style="min-height: 530px;" HeaderText="ESTADO DE ARCHIVO">
            <HeaderTemplate>
                ESTADO DE ARCHIVOS
</HeaderTemplate>
            
<ContentTemplate>
                <div class="separar">
                </div>
                <div class="separar">
                </div>
                <div class="contenedor_consulta">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <fieldset style="height: 115px;">
                                <legend>BÚSQUEDA DE ARCHIVOS DE CONCILIACIÓN BANCARIA</legend>
                                <div class="panelDatosConsulta" style="height: 60px;">
                                    <div class="fila">
                                        <div class="textoControl estiloTexto" style="width: 400px;">
                                            Entidad :</div>
                                        <div class="controlCombo">
                                            <asp:DropDownList ID="ddlEntidad_TabConsulta" runat="server" Width="100%" Font-Size="10px"
                                                Style="font-family: Arial" onchange="javascript:OcultarPopupProgress();">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="textoControl estiloTexto" style="width: 230px;">
                                            Estado :</div>
                                        <div class="controlCombo">
                                            <asp:DropDownList ID="ddlEstado_TabConsulta" runat="server" Width="100%" Font-Size="10px"
                                                Style="font-family: Arial" AutoPostBack="True" onchange="javascript:OcultarPopupProgress();">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="fila">
                                        <div class="textoControl estiloTexto" style="width: 400px;">
                                            Fecha Carga Ini :</div>
                                        <div class="controlFecha" style="width: 115px;">
                                            <asp:TextBox ID="txtFechaInicial_TabConsulta" runat="server" Width="100%" Font-Size="10px"></asp:TextBox></div>
                                        <div class="controlImg">
                                            <rjs:PopCalendar ID="PopCalendarFechaInicial_TabConsulta" runat="server" Control="txtFechaInicial_TabConsulta"
                                                Move="True" Separator="/" Shadow="True" ControlFocusOnError="True" ShowErrorMessage="False"
                                                ToolTip="Seleccionar fecha inicial" onchange="javascript:OcultarPopupProgress();" />
                                            <asp:MaskedEditExtender ID="MaskedEditExtenderFechaInicial_TabConsulta" runat="server"
                                                TargetControlID="txtFechaInicial_TabConsulta" Mask="99/99/9999" MaskType="Date"
                                                Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                                CultureTimePlaceholder="">
                                            </asp:MaskedEditExtender>
                                            <asp:MaskedEditValidator ID="MaskedEditValidatorFechaInicial_TabConsulta" runat="server"
                                                ControlExtender="MaskedEditExtenderFechaInicial_TabConsulta" ControlToValidate="txtFechaInicial_TabConsulta"
                                                EmptyValueMessage="Debe ingresar fecha" InvalidValueMessage="Fecha inválida"
                                                Display="None" EnableTheming="False" ErrorMessage="MaskedEditValidatorFechaInicial_TabConsulta"
                                                SetFocusOnError="True"></asp:MaskedEditValidator><asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaInicial_TabConsulta"
                                                    runat="server" TargetControlID="MaskedEditValidatorFechaInicial_TabConsulta"
                                                    Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                        </div>
                                        <div class="textoControl estiloTexto" style="width: 220px;">
                                            Fecha Carga Fin :</div>
                                        <div class="controlFecha" style="width: 115px;">
                                            <asp:TextBox ID="txtFechaFinal_TabConsulta" runat="server" Width="100%" Font-Size="10px"></asp:TextBox></div>
                                        <div class="controlImg">
                                            <rjs:PopCalendar ID="PopCalendarFechaFinal_TabConsulta" runat="server" Control="txtFechaFinal_TabConsulta"
                                                Move="True" Separator="/" Shadow="True" ControlFocusOnError="True" ShowErrorMessage="False"
                                                ToolTip="Seleccionar fecha final" onchange="javascript:OcultarPopupProgress();" />
                                            <asp:MaskedEditExtender ID="MaskedEditExtenderFechaFinal_TabConsulta" runat="server"
                                                TargetControlID="txtFechaFinal_TabConsulta" Mask="99/99/9999" MaskType="Date"
                                                Enabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder=""
                                                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder=""
                                                CultureTimePlaceholder="">
                                            </asp:MaskedEditExtender>
                                            <asp:MaskedEditValidator ID="MaskedEditValidatorFechaFinal_TabConsulta" runat="server"
                                                ControlExtender="MaskedEditExtenderFechaFinal_TabConsulta" ControlToValidate="txtFechaFinal_TabConsulta"
                                                EmptyValueMessage="Debe ingresar fecha" InvalidValueMessage="Fecha inválida"
                                                Display="None" EnableTheming="False" ErrorMessage="MaskedEditValidatorFechaFinal_TabConsulta"
                                                SetFocusOnError="True"></asp:MaskedEditValidator><asp:ValidatorCalloutExtender ID="ValidatorCalloutExtenderFechaFinal_TabConsulta"
                                                    runat="server" TargetControlID="MaskedEditValidatorFechaFinal_TabConsulta" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                        </div>
                                    </div>
                                </div>
                                <div class="separar">
                                </div>
                                <div class="panelBotones">
                                    <div>
                                        <div class="textoControl" style="width: 500px;">
                                        </div>
                                        <div class="controlBtnFiltro">
                                            <asp:Button ID="btnBuscar_TabConsulta" runat="server" class="Boton" Height="23px"
                                                OnClientClick="javascript:EjecutarPopupProgress();" Text="Buscar" Width="100%" /><asp:HiddenField
                                                    ID="hidFecIni" runat="server" />
                                            <asp:HiddenField ID="hidFecFin" runat="server" />
                                            <asp:HiddenField ID="hidEntidad" runat="server" />
                                            <asp:HiddenField ID="hidEstado" runat="server" />
                                        </div>
                                        <div class="controlImg">
                                        </div>
                                        <div class="controlBtnFiltro" style="width: 120px;">
                                            <asp:Button ID="btnNuevaBusqueda" runat="server" class="Boton" Height="23px" OnClientClick="javascript:EjecutarPopupProgress();"
                                                Text="Nueva Búsqueda" Width="100%" /></div>
                                    </div>
                                </div>
                            </fieldset>
                            <div class="separar">
                            </div>
                            <fieldset>
                                <legend>RESULTADO DE LA BÚSQUEDA</legend>
                                <div class="separar">
                                </div>
                                <div class="panelTabla">
                                    <div class="separar">
                                    </div>
                                    <asp:GridView ID="gvArchivosConciliacion" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                        BackColor="White" BorderColor="#C9DFFD" BorderStyle="None" BorderWidth="1px"
                                        CaptionAlign="Left" CellPadding="1" DataKeyNames="pIdArchivoCarga,pNombreArchivo,pIdEntidad,pDescripEntidad,pFechaCargaArchivo,pIdEstadoArchivo,pDescripEstadoArchivo,pDetalleError,pDescripTipoProceso"
                                        GridLines="Vertical" Height="100%" PageSize="10" Width="100%">
                                        <AlternatingRowStyle BackColor="#E2F0FE" />
                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                        <HeaderStyle CssClass="MyDataGridHeader" />
                                        <Columns>
                                            <asp:BoundField DataField="pIdArchivoCarga" HeaderText="ID Carga">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="pstrLote" HeaderText="Nro. Lote">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="pNombreArchivo" HeaderText="Nombre Archivo">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="145px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="pDescripEntidad" HeaderText="Entidad">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="100px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="pFechaCargaArchivo" HeaderText="Fecha Carga">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="65px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="pDescripEstadoArchivo" HeaderText="Estado">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="pDetalleError" HeaderText="Observación">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="200px" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="pDescripTipoProceso" HeaderText="Tipo de Proceso">
                                                <HeaderStyle BackColor="#B8DBFE" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="200px" />
                                            </asp:BoundField>
                                        </Columns>
                                        <PagerTemplate>
                                            <div class="pieTabla">
                                                <div class="textoPieTabla estiloTexto">
                                                    Cambiar de Página :
                                                </div>
                                                <div class="controlPieTabla">
                                                    <asp:ImageButton ID="imgBtnFirst" runat="server" CommandArgument="First" CommandName="Page"
                                                        ImageAlign="Middle" ImageUrl="~/images/resultset_first.png" ToolTip="Primera página-ImgButton" /><asp:ImageButton
                                                            ID="imgBtnPrevious" runat="server" CommandArgument="Prev" CommandName="Page"
                                                            ImageAlign="Middle" ImageUrl="~/images/resultset_previous.png" Text="" ToolTip="Página Anterior" /><asp:ImageButton
                                                                ID="imgBtnNext" runat="server" CommandArgument="Next" CommandName="Page" ImageAlign="Middle"
                                                                ImageUrl="~/images/resultset_next.png" Text="" ToolTip="Página siguiente" /><asp:ImageButton
                                                                    ID="imgBtnLast" runat="server" CommandArgument="Last" CommandName="Page" ImageAlign="Middle"
                                                                    ImageUrl="~/images/resultset_last.png" Text="" ToolTip="Última página" /></div>
                                                <div class="textoPieTabla estiloTexto" style="width: 100px; text-align: right; padding-right: 5px;">
                                                    Ir a página :
                                                </div>
                                                <div class="controlPieTabla">
                                                    <asp:DropDownList ID="paginasDropDownList_consulta" runat="server" AutoPostBack="true"
                                                        OnSelectedIndexChanged="GoPage_consulta" Style="vertical-align: middle" Width="60px">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="textoPieTabla estiloTexto">
                                                    Cantidad de páginas :
                                                </div>
                                                <div class="controlPieTabla estiloTexto">
                                                    <asp:Label ID="lblTotalNumerosPaginas_consulta" runat="server" Font-Size="Small"
                                                        Text="0" Width="30px"></asp:Label></div>
                                            </div>
                                        </PagerTemplate>
                                        <EmptyDataTemplate>
                                           <em><asp:Label ID="lblMensajeEmpty" runat="server" Text="0" Width="300px" CssClass="bloque"></asp:Label></em>
                                        </EmptyDataTemplate>
                                        <PagerStyle CssClass="pagerStyle" />
                                        <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                    </asp:GridView>
                                </div>
                            </fieldset>
                            <div class="separar">
                            </div>
                            <div class="panelBotones">
                                <div>
                                    <div style="float: right;">
                                        <div class="controlBtnExportar">
                                            <asp:Button ID="btnExportarDetalle" runat="server" class="Boton" Height="23px" Text="Exportar"
                                                Width="100%" OnClientClick="if(ValidaGrilla()){javascript:EjecutarPopupProgress();}else{return false;}" /></div>
                                    </div>
                                    <div style="clear: both;">
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnExportarDetalle" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            
</ContentTemplate>
        
</asp:TabPanel>
    </asp:TabContainer>
    <asp:Panel ID="pnlProcesando" runat="server" CssClass="modalPopup">
        <asp:UpdateProgress ID="updateProcesando" DisplayAfter="0" runat="server">
            <ProgressTemplate>
                <div style="position: relative; text-align: center; width: 120px; height: 50px;">
                    <br />
                    <img alt="Procesando" src="../../images/loading.gif" style="vertical-align: middle;
                        line-height: 30px;"> Procesando ...</img>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </asp:Panel>
    <asp:ModalPopupExtender ID="ModalProgress" runat="server" TargetControlID="pnlProcesando"
        BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
    </asp:ModalPopupExtender>
</asp:Content>
