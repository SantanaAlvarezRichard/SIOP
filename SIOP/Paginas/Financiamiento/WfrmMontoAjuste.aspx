<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WfrmMontoAjuste.aspx.vb" Inherits="SIOP.WfrmMontoAjuste" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <title>MONTOS DE AJUSTE</title>
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

<%--   <script type="text/javascript" src="../../../Scripts/jsUpdateProgress.js"></script>--%>
     <script language="javascript" type="text/javascript">

         // var ModalProgress = '<%= modalProcesando.ClientID %>'; 

         function Cerrar() {
             //Cerramos la ventana hija
             //window.close();
             document.getElementById('hidAccion').value = 'S';
             form1.submit();
             //window.opener.location.reload();

             //Cerramos la ventana padre
             //            document.forms[0].submit();
             //            var yo = window.self;
             //            window.opener = yo;
             //            window.open("", "_parent", "");
             //            top.close();
         }

         function Proceso() {
             var ModalProgress;
             ModalProgress = null;
             ModalProgress = '<%= modalProcesando.ClientID %>';
             return true;
         }

//        
//         function Press(codigo) {
//             alert(codigo);
////             document.getElementById('hidAccion').value = 'C';
////             __doPostBack("wCalculoMontoAjuste", "");
//             return true;

//         }

         function Validar2(codigo) {

             alert(codigo);
             //var key = (e ? e.keyCode || e.which : window.event.keyCode);
             //alert(key);
             return true;
         }


         function calculo(event) {

             var grid = document.getElementById("<%= gvMontoAjuste.ClientID %>");
             //var total = document.getElementById("<%= TxtNombre.ClientID %>");
             var total = document.getElementById("<%= LblTotal.ClientID %>");
             var monto
             //monto = parseFloat(monto.value);
             //total = parseFloat(total.value);

                 var cell;
                 monto = 0;
                 if (grid.rows.length > 0) {
                     for (i = 1; i < grid.rows.length; i++) {
                         cell = grid.rows[i].cells[7];
                         for (j = 0; j < cell.childNodes.length; j++) {
                             if (cell.childNodes[j].type == "text") {
                                 //if (isNaN(cell.childNodes[j].value) != true) {
                                 if (cell.childNodes[j].value != "") {

                                if (isNaN(cell.childNodes[j].value))
                                   {
                                       alert("Ingrese correctamente los montos de ajuste");
                                      // monto = parseFloat(monto) + parseFloat(cell.childNodes[j].value);
                                       return false;
                                    }
                                else {
                                     monto = parseFloat(monto) + parseFloat(cell.childNodes[j].value);
                                     }
                                 }
                                 
                             }
                         }
                     }
                 }

                 total.value = monto.toFixed(2) ;
                 return true;
             }


         function aceptar() {
             //            if (validarSeleccion() == false) {
             //                alert('Debe seleccionar al menos una cuenta');
             //                return false;
             //            }

             var hidModEstado = document.getElementById("<%= hidModEstado.ClientID %>");
             _hidModEstado = hidModEstado.value;

             //alert(_hidModEstado)

             if (_hidModEstado == 1) { //caso modificación

                 if (confirm("Esta seguro de modificar los montos de ajuste...!")) {
                     document.getElementById('hidAccion').value = 'A';
                     form1.submit();
                 }

                else {
                     return false;
                 }
               }
             else { //caso nuevo

                // alert("llego normal")
                document.getElementById('hidAccion').value = 'A';
                form1.submit();
             }
        }


         //        function validarSeleccion() {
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

      

     </script>
    <style type="text/css">
                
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
            width: 673px;
        }
        
        .style6
        {
            width: 122px;
        }
        
        
        .Derecha
        {
            text-align: right;
        }
        
        
        .style7
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 244px;
        }
        
        .style10
        {
            width: 371px;
        }
        .style11
        {
            width: 109px;
        }
        
        .style12
        {
            width: 52px;
        }
        
        #LblTotal
        {
            width: 86px;
        }
        
    </style>
</head>
<body>
    <form id="form1" runat="server">

    <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
            <table style="width:100%">
                <tr>
                    <td class="myHeader" >
                        MONTOS DE AJUSTE
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <table width="100%">

                        <tr class="TDLeft">
                            <td align="left"> &nbsp;&nbsp;&nbsp; Cuenta :&nbsp; <input id="TxtCuenta" type="text"  runat="server"
                                    style="width:150px" disabled="disabled"  />&nbsp;&nbsp; Cliente :&nbsp;  <input id="TxtNombre" type="text" style="width:300px"   runat="server"
                                    disabled="disabled"  /></td>

                         </tr>
                        
                            <tr>
                                <%--<td colspan="2" align="center" class="style1">--%>
                                <td align="center">
                                    <asp:UpdatePanel ID="upnlGrilla" runat="server">
                                        <ContentTemplate>
                                    <%--<div style="overflow: auto; width: 680px; height: 200px; border: 1px">--%>
                                    <%--<div style="width: 680px; height: 100%; border: 1px">--%>
                                    <%--<div  style="width: 680px; height: 100%; overflow:auto;  border: 1px">--%>
                                        
                                        <%--style="position: relative; top: 0px; left: 0px; width: 90%;" EmptyDataRowStyle-ForeColor="Red" --%>
                                        <asp:GridView ID="gvMontoAjuste" runat="server"
                                            AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                            BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                            GridLines="Vertical" Width="100%" ShowHeaderWhenEmpty="True"   
                                            EmptyDataText=" " >
                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                            <EmptyDataRowStyle ForeColor="Red" />
                                            <HeaderStyle CssClass="MyDataGridHeader" />
                                            
                                            <Columns>
                                                                                        

                                                <asp:BoundField DataField="AJUSN_NUM_OHXACT" HeaderText="Nro.Ohxact" >
                                                <ItemStyle Width="50px" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="AJUSV_NUM_FACTURA" HeaderText="Nro.Factura" >
                                                <HeaderStyle Width="50px" HorizontalAlign="Center" />
                                                <ItemStyle Width="200px" />
                                                </asp:BoundField>


                                                <asp:BoundField DataField="AJUSD_FEC_EMISION" HeaderText="Fecha Emision" 
                                                    DataFormatString=" {0:d}" >
                                                <ItemStyle Width="50px" HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="AJUSD_FEC_VENCIM" HeaderText="Fecha Vencimiento" 
                                                    DataFormatString="{0:d}" >
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle Width="50px" HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                
                                                <asp:BoundField DataField="AJUSN_MON_FACTURA" HeaderText="Monto Factura" >
                                                <ItemStyle HorizontalAlign="Right" />
                                                </asp:BoundField>

                                                

                                                <asp:TemplateField HeaderText="Saldo Pendiente" ItemStyle-Width="30px">
                                                  <ItemTemplate >
                                                          <asp:Label ID="lblPendiente" runat="server" CssClass="Derecha"
                                                              Text='<%# Bind("AJUSN_SALDO_PEND") %>' ></asp:Label>
                                                              


                                                 </ItemTemplate>
                                                    <ItemStyle Width="30px" HorizontalAlign="Right" />
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Monto Reclamo" ItemStyle-Width="30px">
                                                  <ItemTemplate>
                                                          <asp:Label ID="lblDisputa" runat="server" Text='<%# Bind("AJUSN_MON_RECLAMO") %>'></asp:Label>
                                                 </ItemTemplate>
                                                    <ItemStyle Width="30px" HorizontalAlign="Right" />
                                                </asp:TemplateField>

                                                
                                                <asp:TemplateField HeaderText="Monto Ajuste" HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                                  <ItemTemplate>
                                                      
                                                    
                                                    <asp:TextBox ID="TxtAjuste" Width="70px" runat="server" 
                                                          Text='<%# Bind("AJUSN_MON_AJUSTE") %>' style="text-align: right" 
                                                          MaxLength="10"
                                                           ></asp:TextBox> 
                                                           <%--onKeyUp="Press(event);--%>

                                                         <cc1:FilteredTextBoxExtender 
                                                            ID="fltTotalCuotas" runat="server"
                                                            TargetControlID="TxtAjuste" 
                                                            FilterType="Custom, numbers"  ValidChars=".">
                                                            
                                                          </cc1:FilteredTextBoxExtender>

                                                 </ItemTemplate>
                                                    <HeaderStyle Width="70px" />
                                                    <ItemStyle Width="70px" />
                                                </asp:TemplateField>

                                                
                                                                                          
                                                  <asp:TemplateField HeaderText="Monto Ajuste2" ItemStyle-Width="30px" Visible="false" >
                                                  <ItemTemplate>
                                                          <asp:Label ID="lblAjuste2" runat="server" Text='<%# Bind("AJUSN_MON_RECLAMO") %>'></asp:Label>
                                                 </ItemTemplate>
                                                    <ItemStyle Width="30px" />
                                                </asp:TemplateField>


                                                <asp:BoundField DataField="AJUSD_FEC_AJUSTE" HeaderText="Fecha Registro" DataFormatString=" {0:d}" >
                                                <ItemStyle Width="50px"  />
                                                </asp:BoundField>


                                                 <asp:TemplateField HeaderText="Estado">
                                                  <ItemTemplate>
                                                    <asp:Label ID="Status"  runat="server" Text='<%# Bind("AJUSV_ESTADO") %>'></asp:Label>
                                                 </ItemTemplate>
                                                 <ItemStyle Width="50px" />
                                                </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="AjusteOriginal"  Visible="false" >
                                                  <ItemTemplate>

                                                    <asp:Label ID="AjusteOriginal" runat="server" Text='<%# Bind("AJUSN_MON_AJUSTE") %>'></asp:Label>
                                                     <%--   <asp:TextBox ID="AjusteOriginal" runat="server" 
                                                          Text='<%# Bind("AJUSN_MON_AJUSTE") %>' Width="1px" style="text-align: right" 
                                                          MaxLength="10"
                                                           ></asp:TextBox> --%>
                                                 </ItemTemplate>
                                                 <ItemStyle Width="1px" />
                                                </asp:TemplateField>


                                            </Columns>
                                        </asp:GridView>  
                                        <div>
                                        </div>

                                          <table style="width: 90%">
                                          <tr>
                                                <td class="style11">
                                                </td>

                                                <td class="style10">
                                                </td>

                                                

                                                <td class="style7">
                                                    &nbsp; Monto Total :
                                                </td>


                                                <td class="style12">
                                           <%--     <asp:Label ID="LblTotalv" runat="server" Width="70px" 
                                                        style="text-align: right; margin-left: 0px;" BorderStyle="Solid" 
                                                        BorderWidth="1px" Enabled="False" Font-Size="Medium" Font-Bold="True" 
                                                        Height="18px"></asp:Label>--%>
                                                    <input id="LblTotal"  runat="server" type="text" readonly="readonly" style="font-size: small;    color: #000000; left: inherit; font-weight: bold; text-align: right;" align="right" />
                                                </td>
                                               
                                               <td class="style6">
                                                   &nbsp;</td>
                                               
                                          </tr>

                                          

                                          </table>

                                        
                                    <%--</div>--%>
                                    
                                        </ContentTemplate>
                                    </asp:UpdatePanel>

                                    
                                </td>
                            </tr>

                            <tr>
                                <td align="center">
                                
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
	                             </asp:Panel>
                                </td>
                                </tr>

                            <tr>
                                <td align="center" style="height: 40px" >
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
             <input id="hidModifica" style="WIDTH: 8px; HEIGHT: 22px" type="hidden" size="1" name="hidModifica" runat="server" />
             <input id="hidModEstado" style="WIDTH: 8px; HEIGHT: 22px" type="hidden" size="1" name="hidModEstado" runat="server" />
             <input id="hidValor" style="WIDTH: 8px; HEIGHT: 22px" type="hidden" size="1" name="hidValor" runat="server" />

  
            <cc1:ModalPopupExtender 
                ID="modalProcesando" runat="server" TargetControlID="pnlProcesando"
		        BackgroundCssClass="modalBackground" PopupControlID="pnlProcesando">
            </cc1:ModalPopupExtender>
    </form>
</body>
</html>
