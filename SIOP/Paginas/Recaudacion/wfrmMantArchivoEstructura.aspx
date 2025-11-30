<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="wfrmMantArchivoEstructura.aspx.vb" Inherits="SIOP.wfrmMantArchivoEstructura" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/ControlUsers/PagerControl.ascx" TagName="PagerGridView" TagPrefix="pag"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../../Styles/General.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/Reproc.css" rel="stylesheet" type="text/css" />
    <link href="../../Styles/ReportControlConcil.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <script src="../../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
    <style type="text/css">
        .hiddenButton
        {
            display:none;
        }
    </style>

    <script type ="text/javascript">

        var P_EXPORTAR = 0;
        var P_CODIGO = '';
        var P_CAMPO = '';
        var P_TIPO = '';

        $(document).ready(function () {
            initializeEvent();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(initializeEvent);
        });

        function initializeEvent() {
            $('#MainContent_ddlTipoDato_v1').change(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_TIPO == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
            });
            $('#MainContent_txtCodigoEstructuraArch_v1').keyup(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_CODIGO == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
            });
            $('#MainContent_txtNombreCampo_v1').keyup(function () {
                var value = $(this).val().trim().toUpperCase();
                if (P_CAMPO == value) {
                    P_EXPORTAR = 0;
                } else {
                    P_EXPORTAR = 1;
                }
            });
            $('#MainContent_btnBuscar_v1').click(function () {
                P_TIPO = String($('#MainContent_ddlTipoDato_v1').val()).trim().toUpperCase();
                P_CODIGO = String($('#MainContent_txtCodigoEstructuraArch_v1').val()).trim().toUpperCase();
                P_CAMPO = String($('#MainContent_txtNombreCampo_v1').val()).trim().toUpperCase();
                P_EXPORTAR = 0;
            });
            $('#MainContent_btnExportar_v1').click(function () {
                if (!ValidaGrilla()) {
                    return false;
                }
                if (P_EXPORTAR == 1) {
                    var msg = 'Los criterios de búsqueda han sido modificados, por favor presionar Buscar.';
                    alert(msg);
                    return false;
                }
            });
        }

        function ValidaGrilla() {

            var filas;
            var cantidad;
            cantidad = 0;
            filas = document.getElementById('<%=gvListaEstructuraArchivo_v1.ClientID %>')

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

        function SeleccionarFila(objFila) {
            var grilla = document.getElementById('<%=gvListaArchivos_v1.ClientID %>');
            var indexSelected = objFila.parentNode.parentNode.rowIndex;
            var rowSelected = grilla.rows[indexSelected];

            document.getElementById('<%=hddFilaSeleccionada.ClientID %>').value = indexSelected;
            for (var i = 1; i < grilla.rows.length; i++) {
                if (indexSelected == i) {

                    CambiaEstilos(rowSelected);

                    document.getElementById('<%=txtCodigoArchivo_v1.ClientID %>').value = rowSelected.cells[1].innerText;
                    document.getElementById('<%=hddIdArchvo.ClientID %>').value = rowSelected.cells[1].innerText;
                    document.getElementById('<%=hddIdEntidad.ClientID %>').value = rowSelected.cells[2].innerText;
                    document.getElementById('<%=hddTipoArchivo.ClientID %>').value = rowSelected.cells[5].innerText;
                    //alert('Cod Arch: ' + rowSelected.cells[1].innerText + '; IdEntidad: ' + rowSelected.cells[2].innerText + '; TipoArchivo: ' + rowSelected.cells[5].innerText);
                }
                else {
                    var otherRows = grilla.rows[i];

                    otherRows.style.removeAttribute("backgroundColor");
                    otherRows.style.removeAttribute("color");

                    if ((i % 2) == 0) {
                        otherRows.style.setAttribute("backgroundColor", "#E2F0FE");
                        otherRows.style.setAttribute("color", "#4A3C8C");
                    }
                    else {
                        otherRows.style.setAttribute("backgroundColor", "white");
                        otherRows.style.setAttribute("color", "#4A3C8C");
                    }
                }
            }
        }

        function CambiaEstilos(rowSelected) {

            rowSelected.style.removeAttribute("backgroundColor");
            rowSelected.style.setAttribute("backgroundColor", "#009999");

            rowSelected.style.removeAttribute("color");
            rowSelected.style.setAttribute("color", "#CCFF99");
        }
        
        function GuardarPosicionScroll() {
            var divScroll = document.getElementById('divScroll');
            var hddPosScroll = document.getElementById('<%=hddPosScroll.ClientID %>');

            if (divScroll != null && hddPosScroll != null) {
                hddPosScroll.value = divScroll.scrollTop;
            } else {
                hddPosScroll.value = "0";
            }
        }

        function CargarPosicionScroll() {
            var grilla = document.getElementById('<%=gvListaArchivos_v1.ClientID %>');
            var indexSelected = document.getElementById('<%=hddFilaSeleccionada.ClientID %>').value;
            var rowSelected = grilla.rows[indexSelected];

            CambiaEstilos(rowSelected);

            var divScroll = document.getElementById('divScroll');
            var hddPosScroll = document.getElementById('<%=hddPosScroll.ClientID %>');

            if (divScroll != null && hddPosScroll != null && hddPosScroll.value != "") {
                divScroll.scrollTop = hddPosScroll.value;
            } else {
                divScroll.scrollTop = 0;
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
        var mpeSeleccion = '<%=mpeSeleccion.ClientID %>';

        function CancelClick() {
        }

    </script>


    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>    

    <div class="container-3">
        <div class="myHeader" style="text-align:center;">MANTENIMIENTO DE ARCHIVOS - ESTRUCTURA</div>            
        <div class="separar"></div>

        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    
                    <fieldset class="fieldsetTabla-3">
                    <legend>Lista de Archivos de Conciliación</legend>
                        <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                        <div class="panelTabla-6" style="border-bottom:0px;">    
                        <div id="divScroll" style="overflow-x:hidden; overflow-y:auto; height:165px; width:100%;"> 

                            <div class="panelTablaReg-6" >
								
                                <asp:GridView ID="gvListaArchivos_v1" runat="server" ClientIDMode="Static" 
                                              AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              GridLines="Vertical" Width="626"
                                              DataKeyNames="pCabArchivoID,pIdEntidad,pDescripEntidad,pNombreArchivo,pRuta,pRutaWindows,pFlgTipoEstructura,pUsuario,pFechaMod,pEstado" 
                                              onMouseOver="javascript:OcultarPopupProgress()" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C"  />
                                    <HeaderStyle CssClass="MyDataGridHeader" />
                                    <Columns>     
                                        <asp:TemplateField HeaderText="Seleccionar">
                                            <ControlStyle Height="20px" Width="80px"/>
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" Width="84px" />
		                                    <ItemTemplate>
                                                <img id="itemSeleccionar" src="../../images/Si.png" onclick="SeleccionarFila(this);" style="text-align:center;height:20px;width:20px;"/>
		                                    </ItemTemplate>
		                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="85px" />
	                                    </asp:TemplateField>

                                        <asp:BoundField HeaderText="Código Archivo" DataField="pCabArchivoID">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod. Entidad" DataField="pIdEntidad">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" CssClass="hiddenButton"/>
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="0px" CssClass="hiddenButton"/>
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Entidad" DataField="pDescripEntidad">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle"/>
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="200px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Nomb. Archivo" DataField="pNombreArchivo">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle"/>
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                        </asp:BoundField>                                        

                                        <asp:BoundField HeaderText="Tipo" DataField="pFlgTipoEstructura">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle"/>
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                        </asp:BoundField>

                                        <asp:BoundField DataField="pEstado" HeaderText="Estado Des" Visible="False" />
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk" runat="server" Enabled="False" />
                                            </ItemTemplate>
                                            <HeaderStyle BackColor="#B8DBFE" Width="49px"/>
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
                           
                            </div> <!--  fin div panelTablaReg  -->
                             
                        </div><!-- fin overflow -->
                        </div> <!--  fin div panelTabla  -->

                        <div class="separar"></div>
                    </fieldset>

                    <fieldset class="filtros-1">
                    <legend>Búsqueda</legend>
                        <div class="separar"></div>

                        <div class="fila">  
                            <div class="textoControl estiloTexto" style="display:none;">Código Archivo :</div>
                            <div class="controlTXT-corto" style="display:none;">                       
                                <asp:TextBox ID="txtCodigoArchivo_v1" runat="server" ClientIDMode="Static" Width="100%" Font-Size="10px" MaxLength="3" ReadOnly="True" TabIndex="1" />
                            </div>

                            <div class="textoControl estiloTexto">Código Estructura :</div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtCodigoEstructuraArch_v1" runat="server" Width="100%" Font-Size="10px" MaxLength="3" TabIndex="2" />
                            </div>

                            <div class="textoControl estiloTexto">Nombre Campo :</div>
                            <div class="controlTXT">                       
                                <asp:TextBox ID="txtNombreCampo_v1" runat="server" Width="100%" Font-Size="10px" MaxLength="50" TabIndex="3" />
                            </div>    
                            
                            <div class="textoControl estiloTexto">Tipo de Dato :</div>
                            <div class="controlTXT-corto">   
                                <asp:DropDownList ID="ddlTipoDato_v1" runat="server" Width="100%" Font-Size="10px" 
                                                  onchange="javascript:OcultarPopupProgress();" TabIndex="4" >
                                </asp:DropDownList>
                            </div>                        
                        </div> <!-- fin fila -->  

                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila">  
                            <div class="textoControl"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnBuscar_v1" runat="server" class="Boton" Height="23px" 
                                            Text="Buscar" Width="100%" TabIndex="5" 
                                            OnClientClick="javascript:EjecutarPopupProgress();GuardarPosicionScroll();" />
                                
                            </div>                 
                            <div class="controlImg"></div>   
                    
                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnNuevo_v1" runat="server" class="Boton" Height="23px" ValidationGroup="v1"
                                            Text="Nuevo" Width="100%" TabIndex="6"
                                            OnClientClick="javascript:OcultarPopupProgress();GuardarPosicionScroll();" />
                            </div> 
                            <div class="controlImg"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnLimpiar_v1" runat="server" class="Boton" Height="23px" 
                                            Text="Limpiar" Width="100%" TabIndex="7"
                                            OnClientClick="javascript:OcultarPopupProgress();" />
                            </div>
                            <div class="controlImg"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnExportar_v1" runat="server" class="Boton" Height="23px" 
                                            Text="Exportar" Width="100%" TabIndex="4"/>
                            </div>
                        </div> <!-- fin fila -->
                    </fieldset> <!--  fin fieldset filtros -->

                    <div class="separar"></div>

                    <fieldset class="fieldsetTabla">
                    <legend>Resultado de la búsqueda</legend>
                        <div class="separar"></div><div class="separar"></div><div class="separar"></div>

                        <div id="idTabla" runat="server" class="panelTabla-4">    
                        <div style="overflow-x:hidden; overflow-y:auto; height:300px; width:100%;"> 

                            <div class="panelTablaReg-4">     

                                <asp:GridView ID="gvListaEstructuraArchivo_v1" runat="server" AllowPaging="true"
                                              AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                              BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                              GridLines="Vertical" Width="100%" TabIndex="8" PageSize="8"
                                              DataKeyNames="pArchEstructuraID,pNombreCampo,pPosicionIni,pPosicionFin,pLongitud,pNumeroColumna,pTipoDato,pCodCampoEntidad,pCampoEntidad,pUsuario,pFechaCre,pUsuarioMod,pFechaMod,pEstado" 
                                              onMouseOver="javascript:OcultarPopupProgress()" >

                                    <AlternatingRowStyle BackColor="#E2F0FE" />
                                    <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                    <HeaderStyle CssClass="MyDataGridHeader" />
                        
                                    <Columns>      
                                        <asp:BoundField HeaderText="Código Estruc." DataField="pArchEstructuraID">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                        </asp:BoundField>
                                                                                
                                        <asp:BoundField HeaderText="Nombre Campo" DataField="pNombreCampo">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Pos. Ini." DataField="pStrPosicionIni">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Right" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Pos. Fin" DataField="pStrPosicionFin">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Right" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Longitud" DataField="pStrLongitud">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Right" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Número Col." DataField="pStrNumeroColumna">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Right" VerticalAlign="Middle" Width="60px" />
                                        </asp:BoundField>                                        

                                        <asp:BoundField HeaderText="Tipo Dato" DataField="pTipoDato">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Cod Campo Entidad" DataField="pCodCampoEntidad" Visible="false">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Campo Entidad" DataField="pCampoEntidad">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Middle" Width="190px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Usuario Cre." DataField="pUsuario">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Cre." DataField="pFechaCre">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="160px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Usuario Mod." DataField="pUsuarioMod">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="70px" />
                                        </asp:BoundField>

                                        <asp:BoundField HeaderText="Fecha Mod." DataField="pFechaMod">
                                            <HeaderStyle BackColor="#B8DBFE" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemStyle Font-Size="X-Small" HorizontalAlign="Center" VerticalAlign="Middle" Width="160px" />
                                        </asp:BoundField>

                                        <asp:BoundField DataField="pEstado" HeaderText="Estado Des" Visible="False" />
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk" runat="server" Enabled="False" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="50px" />
                                            <HeaderStyle BackColor="#B8DBFE"/>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Función" Visible="false">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnFuncion" runat="server" Height="17px" 
                                                                 ImageUrl="~/images/funcion.png" TabIndex="6"
                                                                 onclick="imgBtnFuncion_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Condición" Visible="false">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnCondicion" runat="server" Height="17px" 
                                                                 ImageUrl="~/images/condicion.png" TabIndex="6" 
                                                                 onclick="imgBtnCondicion_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            <HeaderStyle BackColor="#B8DBFE"/>
                                        </asp:TemplateField>
                                
                                        <asp:TemplateField HeaderText="Modificar">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnModificar" runat="server" Height="17px" 
                                                                 ImageUrl="~/images/modificar.png" TabIndex="6" OnClientClick="javascript:GuardarPosicionScroll();"
                                                                 onclick="imgBtnModificar_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            <HeaderStyle BackColor="#B8DBFE"/>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Eliminar">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnEliminar" runat="server" 
                                                                 ImageUrl="~/images/eliminar.gif" TabIndex="7" OnClientClick="javascript:GuardarPosicionScroll();"
                                                                 onclick="imgBtnEliminar_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="60px" />
                                            <HeaderStyle BackColor="#B8DBFE"/>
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
                           
                            </div> <!--  fin div panelTablaReg  -->
                             
                        </div><!-- fin overflow -->
                        </div> <!--  fin div panelTabla  -->

                        <div class="separar"></div>

                    </fieldset>
                    
                </asp:View>

                <asp:View ID="View2" runat="server">

                    <fieldset class="filtros-6">
                    <legend></legend>
                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto">
                                <asp:Label ID="lblCodigoArchivo_v2" runat="server" Width="100%" Text="Código Archivo :" Visible="false"/>
                            </div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtCodigoArchivo_v2" runat="server" Width="100%" ReadOnly="True" MaxLength="4" TabIndex="9" Font-Size="10px" Enabled="false" Visible="false"/>
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Código Estructura :</div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtCodigoEstructura_v2" runat="server" Width="100%" ReadOnly="True" MaxLength="4" TabIndex="10" Font-Size="10px" Enabled="false"/>
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Nombre Campo :</div>
                            <div class="controlTXT">                       
                                <asp:TextBox ID="txtCampoArchivo_v2" runat="server" Width="100%" MaxLength="100" TabIndex="11" Font-Size="10px" />
                            </div>                           
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Posición Inicial :</div>                            
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtPosIni_v2" runat="server" Width="100%" TabIndex="12" MaxLength="5" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Longitud :</div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtLongitud_v2" runat="server" Width="100%" TabIndex="13" MaxLength="3" Font-Size="10px" />
                            </div>                            
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Num. Columna :</div>
                            <div class="controlTXT-corto">                       
                                <asp:TextBox ID="txtNumColumna_v2" runat="server" Width="100%" MaxLength="5" TabIndex="14" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Tipo de Dato :</div>
                            <div class="controlCombo-2">   
                                <asp:DropDownList ID="ddlTipoDato_v2" runat="server" 
                                                  Width="100%" Font-Size="10px"
                                                  onchange="javascript:OcultarPopupProgress();" TabIndex="15" >
                                </asp:DropDownList>
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Campo Entidades :</div>                            
                            <div class="controlCombo-2">
                                <asp:DropDownList ID="ddlCampoEntidades_v2" runat="server" Width="100%" Font-Size="10px" TabIndex="16" ></asp:DropDownList>
                            </div>
                        </div> <!-- fin fila -->

                        <div class="fila-corto">
                            <div class="textoControl estiloTexto">Estado :</div>
                            <div class="controlCombo-2">                       
                                <asp:DropDownList ID="ddlEstado_v2" runat="server" Width="100%" TabIndex="17" Font-Size="10px" />
                            </div>
                        </div> <!-- fin fila -->

                        <div class="separar"></div><div class="separar"></div>

                        <div class="fila-corto">  
                            <div class="textoControl estiloTexto"></div>

                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnGuardar_v2" runat="server" class="Boton" Height="23px" 
                                            Text="Guardar" Width="100%" TabIndex="18" ValidationGroup="v2" 
                                            OnClientClick="javascript:EjecutarPopupProgress();" />
                            </div>                 
                            <div class="controlImg"></div>   
                    
                            <div class="controlBtnFiltro">                                    
                                <asp:Button ID="btnCancelar_v2" runat="server" class="Boton" Height="23px" 
                                            Text="Cancelar" Width="100%" TabIndex="19" />
                            </div> 
                        </div> <!-- fin fila -->
                    </fieldset> <!--  fin fieldset filtros -->

                </asp:View>
            </asp:MultiView>

            <div id="datosMod" runat="server" class="infoMod">
                <div class="textoUltimaMod estiloTexto">ÚLTIMA MODIFICACIÓN</div>
                
                <div class="textoMod estiloTexto alinearDer">
                    <asp:Label ID="lblUser" runat="server" Text="Usuario : "></asp:Label>
                </div>
                <div class="textoMod estiloTexto">
                    <asp:Label ID="lblResulUser" runat="server" Text=""></asp:Label>
                </div>    

                <div class="textoMod estiloTexto alinearDer">
                    <asp:Label ID="lblFechaMod" runat="server" Text="Fecha : "></asp:Label>
                </div>
                <div class="textoMod estiloTexto fechaMod">
                    <asp:Label ID="lblResulFechaMod" runat="server"></asp:Label>
                </div>
            </div> <!-- fin fila -->


            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                         TargetControlID="txtCodigoArchivo_v1" 
                                         FilterType="Numbers" /> 
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                         TargetControlID="txtPosIni_v2" 
                                         FilterType="Numbers" /> 
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                         TargetControlID="txtLongitud_v2" 
                                         FilterType="Numbers" />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                         TargetControlID="txtNumColumna_v2" 
                                         FilterType="Numbers" />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                         TargetControlID="txtCodigoEstructuraArch_v1" 
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers" />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                         TargetControlID="txtNombreCampo_v1" 
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom" ValidChars=" " />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                                         TargetControlID="txtCodigoEstructura_v2" 
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers" />
            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                                         TargetControlID="txtCampoArchivo_v2" 
                                         FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom" ValidChars=" Ññ" />

            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                        ErrorMessage="Ingrese Nombre de Campo." 
                                        ControlToValidate="txtCampoArchivo_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" />                                
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                        ErrorMessage="Ingrese Posición Inicial." 
                                        ControlToValidate="txtPosIni_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" />     
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                        ErrorMessage="Ingrese Longitud." 
                                        ControlToValidate="txtLongitud_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" />    
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                        ErrorMessage="Ingrese Número de Columna." 
                                        ControlToValidate="txtNumColumna_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" />    
            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
                                        ErrorMessage="Seleccione Tipo de Dato." 
                                        ControlToValidate="ddlTipoDato_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" />    
            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" 
                                        ErrorMessage="Seleccione Campo Entidades." 
                                        ControlToValidate="ddlCampoEntidades_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" />                             
            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" 
                                        ErrorMessage="Seleccione Estado." 
                                        ControlToValidate="ddlEstado_v2" 
                                        SetFocusOnError="True" 
                                        ValidationGroup="v2" 
                                        Font-Bold="True" 
                                        ForeColor="White" 
                                        Width="180px" 
                                        Font-Size="10px" />


            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server"
                                          TargetControlID="RequiredFieldValidator1"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />            
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender5" runat="server"
                                          TargetControlID="RequiredFieldValidator5"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server"
                                          TargetControlID="RequiredFieldValidator2"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server"
                                          TargetControlID="RequiredFieldValidator3"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender4" runat="server"
                                          TargetControlID="RequiredFieldValidator4"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender6" runat="server"
                                          TargetControlID="RequiredFieldValidator6"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />
            <asp:ValidatorCalloutExtender ID="ValidatorCalloutExtender7" runat="server"
                                          TargetControlID="RequiredFieldValidator7"                                          
                                          CssClass="ajax__validatorcallout" 
                                          HighlightCssClass="highlight"            
                                          WarningIconImageUrl="~/images/warning.ico" />

            <input id="hddOpcion" type="hidden" runat="server" />      
            <asp:HiddenField ID="hddIdArchvo" runat="server" ClientIDMode="Static" Value="" />      
            <asp:HiddenField ID="hddIdEntidad" runat="server" ClientIDMode="Static" Value="" />
            <asp:HiddenField ID="hddTipoArchivo" runat="server" ClientIDMode="Static" Value="" />
            <asp:HiddenField ID="hddFilaSeleccionada" runat="server" ClientIDMode="Static" Value="" />
            <asp:HiddenField ID="hddPosScroll" runat="server" ClientIDMode="Static" Value="" />

            <asp:HiddenField ID="hddRutaLinux" runat="server" Value="" />
            <asp:HiddenField ID="hddRutaWindows" runat="server" Value="" />
            <asp:HiddenField ID="hddEstado" runat="server" Value="" />
    
            <!-- POPUP CONFIRMACION *****************************************************************-->
            <div id="pnlSeleccionarArchivo" class="CajaDialogo-2" style="display:none;height:235px;width:310px;"">            
                <h2>¿Desea eliminar?</h2>

                <table style="width:100%;">
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:45%;">Cód. Archivo :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:50%;">
                            <asp:Label ID="lblCodigoArchivo_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:45%;">Cód.Estructura :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:50%;">
                            <asp:Label ID="lblCodigoEstructura_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:45%;">Nomb. Campo :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:50%;">
                            <asp:Label ID="lblNombreCampo_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:45%;">Tipo Dato :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:50%;">
                            <asp:Label ID="lblTipoDato_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="filaPanel">
                        <td class="textoControl estiloTexto" style="width:45%;">Campo Entidad :</td>
                        <td class="textoControl estiloTexto" style="text-align:left;width:50%;">
                            <asp:Label ID="lblCampoEntidad_popup" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr style="text-align:center;">
                        <td colspan="2">
                            <asp:Button ID="btnSi_popup" runat="server" class="Boton" Height="23px" 
                                OnClientClick="javascript:EjecutarPopupProgress();" Text="Si" Width="80px" />
                            <asp:Button ID="btnNo_popup" runat="server" class="Boton" Height="23px" 
                                OnClientClick="javascript:OcultarPopupProgress();" Text="No" Width="80px" />
                        </td>
                    </tr>
 
                </table>
          
                <asp:ModalPopupExtender ID="mpeSeleccion" runat="server" 
                                        TargetControlID="hddEstado"
                                        PopupControlID="pnlSeleccionarArchivo" 
                                        BackgroundCssClass="FondoAplicacion" 
                                        Enabled="false" />

                <div class="separar"></div>
                      
            </div> <!-- fin POPUP PROCESO DE AJUSTE -->             
            <!-- ********************************************************************************************-->
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExportar_v1"  />
        </Triggers>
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

</asp:Content>