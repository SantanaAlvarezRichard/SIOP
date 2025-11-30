<%@ OutputCache VaryByParam="*" Duration="1" %>
<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmBusquedaCliente.aspx.vb" Inherits="SIOP.Paginas_Financiamiento_wfrmBusquedaCliente" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <title>BUSQUEDA DE CLIENTES</title>
    <base target="_self" />
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

<%--   <script type="text/javascript" src="../../../Scripts/jsUpdateProgress.js"></script>--%>
     <script language="javascript" type="text/javascript">

       // var ModalProgress = '<%= modalProcesando.ClientID %>'; 

        function Cerrar() {
            //Cerramos la ventana hija
            self.close();
            //window.opener.location.reload();
            
            //Cerramos la ventana padre
            //document.forms[0].submit();
            //var yo = window.self;
            //window.opener = yo;
            //window.open("", "_parent", "");
            //top.close();
            return false;
        }


        function Proceso() {
            var ModalProgress;
            ModalProgress = null;
            ModalProgress = '<%= modalProcesando.ClientID %>';
        }

        
        function Press() {
            var v_txtBuscar = document.getElementById("<%= txtBuscar.ClientID %>");
            var v_ddlTipo = document.getElementById('<%=ddlTipo.ClientID %>');
            var Posicion = v_txtBuscar.value;
            var PosFin = 0;
            var Cadena;

            PosFin = Posicion.length

            if (v_ddlTipo.value == 0) { //TELEFONO
                if (PosFin > 15) {
                    v_txtBuscar.value = Posicion.substring(0, 15);
                    return v_txtBuscar.value;
                }
            }

            if (v_ddlTipo.value == 1) { //CUENTA
                if (PosFin > 25) {
                    v_txtBuscar.value = Posicion.substring(0, 25);
                    return v_txtBuscar.value;
                }
             }

            if (v_ddlTipo.value == 2) { //NOMBRES
                if (PosFin > 100) {
                    v_txtBuscar.value = Posicion.substring(0, 100);
                    return v_txtBuscar.value;
                }
            }

            if (v_ddlTipo.value == 3) { //RAZON SOCIAL
                if (PosFin > 100) {
                    v_txtBuscar.value = Posicion.substring(0, 100);
                    return v_txtBuscar.value;
                }
            }

            if (v_ddlTipo.value == 4) { //DOC.IDENTIDAD
                if (PosFin > 25) {
                    v_txtBuscar.value = Posicion.substring(0, 25);
                    return v_txtBuscar.value;
                }
            }

            if (v_ddlTipo.value == 5) { //ID CUENTA
                if (PosFin > 25) {
                    v_txtBuscar.value = Posicion.substring(0, 25);
                    return v_txtBuscar.value;
                }
            }


            if (v_ddlTipo.value == 0 || v_ddlTipo.value == 5) { //TELEFONO

                if (Posicion.length != 0) {
                    if (isNaN(v_txtBuscar.value)) {
                        
                        Cadena = Posicion.substring(0, PosFin - 1);
                        v_txtBuscar.value = Cadena
                        return v_txtBuscar.value;
                   }
                   else {
                   return v_txtBuscar.value;
                 }

               }
            else {
                    return false;
                }
            }

        }

function aceptar() {
            document.getElementById('hidAccion').value = 'A';
            form1.submit();
        }

//        function Seleccion() {
//            //alert("LLEGO");
//            var prb = document.getElementsByTagName('rdnSelec');
//            //var prb = document.getElementsByTagName('RadioButton');
//            var cant = prb.length;
//            alert(cant);

//            var flag = false;
//            for (i = 0; i < cant; i++) {
//                if (prb[i].type == 'RadioButton' && prb[i].id != 'dgLista_rdnSelec') {
//                    if (prb[i].checked) {
//                        flag = true;
//                    }
//                }
//            }

//            return flag;
//        }


        function Seleccion(event) {
            var grid = document.getElementById("<%= gvClientes.ClientID %>");
            var HiddPos = document.getElementById("<%= HiddPos.ClientID %>");
            var HiddPos2 = document.getElementById("<%= HiddPos2.ClientID %>");

            var Tot;
            Tot = 1;
            //var NewItem;
            var cell;


            for (i = 1; i < grid.rows.length; i++) {
                cell = grid.rows[i].cells[0];
              //  alert(cell.childNodes[0].checked);
               // alert(HiddPos.value);
                //alert(i);

                if (HiddPos.value==i) {
                    cell.childNodes[0].checked = false;
                    HiddPos.value = HiddPos2.value;
                }

            if (cell.childNodes[0].checked == true) {

                    if (HiddPos.value>0) {
                        HiddPos2.value=i;
                        }
                       else{
                         Tot = i;
                        HiddPos.value = Tot;
                        }
                  }
                else {
                    cell.childNodes[0].checked = false;
                }

            }


//            if (grid.rows.length > 0) {
//                for (i = 1; i < grid.rows.length; i++) {
//                    cell = grid.rows[i].cells[0];
//                        if (cell.childNodes[0].type == "radio") {

//                            //alert("entro4");
//                            //alert(cell.childNodes[0].checked);
//                            //alert(Tot)

//                            if (Tot==0) {

//                                if (cell.childNodes[0].checked == true) {
//                                    Tot = Tot+1
//                                }
//                                else {
//                                    
//                                    if  (Tot==1) {
//                                        //alert("Solo puede realizar una selección");
//                                        cell.childNodes[0].checked == false;
//                                        return true;
//                                    }
//                                }
//                                }
//                                else {
//                                    Tot = Tot + 1
//                                    if (Tot >= 2 && cell.childNodes[0].checked == true) {
//                                        //alert("Solo puede realizar una selección");
//                                        cell.childNodes[0].checked == false;
//                                        return false;
//                                    }
//                                }
//                    }
//                    
//                }
            //            }

//            alert(Tot);
//            alert(HiddPos.value);
//            if (Tot >= 2) {
//                return false;
//                
//                }
//            else {
//                return true; 
//                    
//                }

           // }

        return true; 
        }

    </script>
    <style type="text/css">
        .style1
        {
            height: 204px;
        }
        
         #tblGeneradoLineasDetalle
        {
            width: 100%;
        }
        
        #tblGeneradoLineas
        {
            width: 99%;
        }
        
         #form1
        {
            width: 469px;
        }
        
    </style>
</head>
<body>
    <form id="form1" runat="server" >

    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <asp:Literal runat="server" ID="mensaje"></asp:Literal>
            <table style="width:100%" >
                <tr>
                    <td class="myHeader" >
                       BUSQUEDA DE CLIENTE
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <table width="95%">
                            <tr>
                                <td class="TDLeft" colspan="2" style="height: 50px">

                                    <asp:Panel ID="Panel1" runat="server" defaultbutton="btnBuscar">
                                    <asp:UpdatePanel  ID="upnlCliente" runat="server">
                                        <ContentTemplate>
                                            Buscar por :
                                            &nbsp;
                                            <asp:DropDownList ID="ddlTipo" runat="server" CssClass="ArialFrm" 
                                                AutoPostBack="True">
                                                <asp:ListItem Value="1">CUENTA</asp:ListItem>
                                                <asp:ListItem Value="0">TELEFONO</asp:ListItem>
                                                <asp:ListItem Value="2">NOMBRES</asp:ListItem>
                                                <asp:ListItem Value="3">RAZON SOCIAL</asp:ListItem>
                                                <asp:ListItem Value="4">DOC.IDENTIDAD</asp:ListItem>
                                                <%--<asp:ListItem Value="4">DNI</asp:ListItem>--%>
                                                <asp:ListItem Value="5">ID CLIENTE</asp:ListItem>

                                            </asp:DropDownList>
                                            &nbsp;
                                            <asp:TextBox ID="txtBuscar" runat="server" Width="100px" onkeyup="Press();"  ></asp:TextBox>

                                            &nbsp;
                                            <%--<asp:Button ID="btnBuscar" Width="79" runat="server" Text="Buscar"  OnClientClick ="Proceso()"--%>
                                             <%--UseSubmitBehavior="False"--%>
                                            <asp:Button ID="btnBuscar" Width="79"  runat="server" Text="Buscar" 
                                            CssClass="Boton" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                     </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center" class="style1">
                                    <asp:UpdatePanel ID="upnlGrilla" runat="server">
                                        <ContentTemplate>
                                    <%--<div style="overflow: auto; width: 650px; height: 200px; border: 1px">--%>
                                    <div style="width: 650px; height: 200px; border: 1px">
                                        
                                        <asp:GridView ID="gvClientes" runat="server"
                                            AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                            BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                            GridLines="Vertical" Width="100%" style="position: relative" 
                                            ShowHeaderWhenEmpty="True"  EmptyDataText=" ">
                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                            <EmptyDataRowStyle ForeColor="Red" />
                                            <HeaderStyle CssClass="MyDataGridHeader" />
                                            
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="rdnSelec" runat="server"  EnableTheming="False" 
                                                             />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="25px" />
                                                    <ItemStyle Width="25px" HorizontalAlign="Center"/>
                                                </asp:TemplateField>


                                                  <asp:TemplateField HeaderText="Cuenta">
                                                  <ItemTemplate>
                                                    <asp:Label ID="numeroCuenta" runat="server" Text='<%# Bind("numeroCuenta") %>'></asp:Label>
                                                 </ItemTemplate>
                                                </asp:TemplateField>
 

                                                <asp:BoundField DataField="razonSocial" HeaderText="Cliente" >
                                                <ItemStyle Width="295px" />
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="codigo" HeaderText="ID Cliente" >
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>


                                                <asp:BoundField DataField="tipoCliente" HeaderText="Tipo Cliente" >
                                                <ItemStyle Width="100px" />
                                                </asp:BoundField>


                                                  <asp:TemplateField HeaderText="Estado">
                                                  <ItemTemplate>
                                                    <asp:Label ID="Status" runat="server" Text='<%# Bind("status") %>'></asp:Label>
                                                 </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>  
                                    </div>
                                    
                                        </ContentTemplate>
                                    </asp:UpdatePanel>

                                    
                                </td>
                                </tr>

                                <tr>
                                <td>
                                
                                 <asp:UpdateProgress ID="prsProcesando" runat="server" DisplayAfter="0">
                                            <ProgressTemplate>
                                                <div class="TDLeft" 
                                                    style="position: relative; top: 0%; text-align: center; left: 3px;">
                                                    <img src="../../images/loading.gif" style="vertical-align: middle" alt="Processing" />
                                                    Procesando ...
                                                </div>
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                
                                <asp:Panel ID="pnlProcesando" runat="server" CssClass="updateProgress">
                                    <asp:HiddenField ID="HiddPos" runat="server" />
                                    <asp:HiddenField ID="HiddPos2" runat="server" />
	                             </asp:Panel>
                                </td>
                                </tr>
                            <tr>
                                <td align="center" colspan="2" style="height: 40px" >
                                    <asp:UpdatePanel ID="upnlBotonera" runat="server">
                                        <ContentTemplate>
                                          <%--  <asp:Button ID="btnAceptar" Width="79" runat="server" Text="Aceptar" 
                                            CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False" /> --%>
                                            
                                            <input id="btnAceptar" style="WIDTH: 79px; CURSOR: hand;"
									        type="button"  value="Aceptar" name="btnAceptar" class="Boton" runat="server" onclick="aceptar()" />


                                            <input id="btnCancelar" style="WIDTH: 79px; CURSOR: hand;" runat="server" 
                                            type="button" value="Cancelar" name="btnMasivoCancelar" class="Boton" onclick="Cerrar()" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>


            </table>    
             <input id="hidAccion" style="WIDTH: 8px; HEIGHT: 22px" type="hidden" size="1" name="hidAccion" runat="server" />

  
            <cc1:ModalPopupExtender 
                ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
		        BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
            </cc1:ModalPopupExtender>
    </form>
</body>
</html>
