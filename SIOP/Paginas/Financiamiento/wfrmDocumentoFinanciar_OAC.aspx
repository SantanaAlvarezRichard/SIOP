<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmDocumentoFinanciar_OAC.aspx.vb" Inherits="SIOP.wfrmDocumentoFinanciar_OAC" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>DOCUMENTOS DE FINANCIAMIENTO</title>
    <link href="../../Styles/General.css" type="text/css" rel="Stylesheet" />
    <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>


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
            width: 100%;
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
        
        #LblTotal
        {
            width: 86px;
        }
        
    </style>

    <script language="javascript">
        /*bloqueo clic derecho*/
        document.oncontextmenu = function () { return false }

        function aceptar() {
            window.opener.location.reload(false);
            var win = window.open("", "_self");
            win.close();
        }

        function cancelar() {
            var win = window.open("", "_self");
            win.close();
        }

        function calculartodo(a) {

            monto_total = document.getElementById("LblTotal");
            var valor;
            var grid = document.getElementById("gvMontoAjuste");
            var rbs = grid.getElementsByTagName("input");
            var cant_seleccionados = 0;
            var total = 0;

            if (a.checked == true) {
                monto_total.value = document.getElementById("txtmontotal").value;

                for (var i = 0; i < rbs.length; i++) {
                    if (rbs[i].type == "checkbox") {
                        if (i > 0) {
                            valor = grid.rows[i].cells[0].firstChild.disabled; //Verificar si la fila esta bloqueada debido a que posee una deuda LDI
                            if (!valor) {

                                cadena1 = grid.rows[i].cells[6].outerText;
                                var n1 = cadena1.split(".");
                                primer_valor1 = n1[0];
                                segundo_valor1 = n1[1];

                                if (segundo_valor1) {
                                    if (segundo_valor1.length == 1) {
                                        segundo_valor1 = segundo_valor1 + "0";
                                    }
                                }
                                else {
                                    segundo_valor1 = "00";
                                }

                                cadena2 = total.toString();
                                if (cadena2 == "0") {
                                    cadena2 = "0.0";
                                }

                                var n2 = cadena2.split(".");
                                primer_valor2 = n2[0];
                                segundo_valor2 = n2[1];

                                if (segundo_valor2) {
                                    if (segundo_valor2.length == 1) {
                                        segundo_valor2 = segundo_valor2 + "0";
                                    }
                                }
                                else {
                                    segundo_valor2 = "00";
                                }

                                total = (parseInt(primer_valor1 + segundo_valor1) + parseInt(primer_valor2 + segundo_valor2)) / 100;

                                cant_seleccionados = cant_seleccionados + 1;
                                rbs[i].checked = true;
                            }
                        }

                    }
                }
                document.getElementById("lblDocumentosSeleccionados").innerHTML = cant_seleccionados;
                monto_total.value = total; /*aca se quito el fixed*/
            }
            else {
                monto_total.value = "0.00";
                document.getElementById("lblDocumentosSeleccionados").innerHTML = 0;

                for (var i = 0; i < rbs.length; i++) {

                    if (rbs[i].type == "checkbox") {
                        if (i > 0) {
                            rbs[i].checked = false;
                        }

                    }
                }

            }

        }

        function calcular(monto, a) {
            
            monto_total = document.getElementById("LblTotal");

            cadena1 = document.getElementById("LblTotal").value;
            var n1 = cadena1.split(".");
            primer_valor1=n1[0];
            segundo_valor1=n1[1];

            cadena2 = monto.toString();
            var n2 = cadena2.split(".");
            primer_valor2 = n2[0];
            segundo_valor2 = n2[1];

            if (segundo_valor1) 
            {
                if (segundo_valor1.length == 1) 
                {
                    segundo_valor1 = segundo_valor1 + "0";
                }
            }
            else 
            {
                segundo_valor1 = "00";
            }

            if (segundo_valor2) 
            {
                if (segundo_valor2.length == 1) 
                {
                    segundo_valor2 = segundo_valor2 + "0";
                }
            }
            else 
            {
                segundo_valor2 = "00";
            }


            var monto_aux;

            if (a.checked == true) 
            {
                monto_aux = parseInt(primer_valor1 + segundo_valor1) + parseInt(primer_valor2 + segundo_valor2);
                monto_total.value = monto_aux / 100; /*aca se quito el fixed*/
            }
            else 
            {
                if (parseInt(primer_valor1 + segundo_valor1) == 0) 
                {
                    monto_aux = parseInt(primer_valor2 + segundo_valor2);
                }
                else 
                {
                    monto_aux = (parseInt(primer_valor1 + segundo_valor1) - parseInt(primer_valor2 + segundo_valor2));
                }
                monto_total.value = monto_aux / 100; /*aca se quito el fixed*/
            }

            var grid = document.getElementById("gvMontoAjuste");
            var rbs = grid.getElementsByTagName("input");
            contador = 0;

            for (var i = 0; i < rbs.length; i++) {

                if (rbs[i].type == "checkbox") {
                    if (i > 0) {
                        if (rbs[i].checked == false) {
                            rbs[0].checked = false
                        }
                        else {
                            contador = contador + 1;
                        }
                    }

                }
            }

            document.getElementById("lblDocumentosSeleccionados").innerHTML = contador;

            if (grid.rows.length - 1 == contador) {
                rbs[0].checked = true;
            }

        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    
        <asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <asp:Literal runat="server" ID="mensaje"></asp:Literal>

            <table style="width:100%">
                <tr>
                    <td class="myHeader" >
                        DOCUMENTOS DE FINANCIAMIENTO
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <table width="100%">

                        <tr class="TDLeft">
                            <td align="left"> &nbsp;&nbsp;&nbsp; Cod Cliente :&nbsp; 
                            <asp:TextBox id="txtcodigocliente" style="width:150px"  runat="server" Enabled="false"></asp:TextBox>
                            &nbsp;&nbsp; Cliente :&nbsp;  <asp:TextBox id="txtrazonsocial" Enabled="false" runat="server" style="width:300px"></asp:TextBox></td>

                         </tr>
                        
                            <tr>
                                <td align="center">


                                        <asp:GridView ID="gvMontoAjuste" runat="server"
                                            AutoGenerateColumns="False" BackColor="White" BorderColor="#C9DFFD" 
                                            BorderStyle="None" BorderWidth="1px" CaptionAlign="Left" CellPadding="1" 
                                            GridLines="Vertical" Width="100%" ShowHeaderWhenEmpty="True"   
                                            EmptyDataText=" " DataKeyNames="deuda_ldi,Es_deuda_ldi" >
                                            <AlternatingRowStyle BackColor="#E2F0FE" />
                                            <RowStyle BackColor="White" Font-Names="Arial" Font-Size="11px" ForeColor="#4A3C8C" />
                                            <EmptyDataRowStyle ForeColor="Red" />
                                            <HeaderStyle CssClass="MyDataGridHeader" />
                                            
                                            <Columns>
                                                
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="chkselectodo" runat="server" EnableTheming="false" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkselect" runat="server" EnableTheming="false" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="25px" />
                                                    <ItemStyle Width="25px" HorizontalAlign="Center"/>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="numero_documento" HeaderText="Nro.Factura" >
                                                <HeaderStyle Width="50px" HorizontalAlign="Center" />
                                                <ItemStyle Width="120px" HorizontalAlign="Center"/>
                                                </asp:BoundField>


                                                <asp:BoundField DataField="fecha_emision" HeaderText="Fecha Emision" 
                                                    DataFormatString=" {0:d}" >
                                                <ItemStyle Width="50px" HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="fecha_vencimiento" HeaderText="Fecha Vencimiento" 
                                                    DataFormatString="{0:d}" >
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle Width="50px" HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="moneda" HeaderText="Moneda" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="monto_documento" HeaderText="Monto Factura" DataFormatString="{0:0.00}" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="saldo_pendiente" HeaderText="Saldo Pendiente" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="monto_disputa" HeaderText="Monto Disputa" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="tipo_producto" HeaderText="Tipo Producto" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="familia" HeaderText="Familia" >
                                                    <ItemStyle Width="150px" HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="tipo_documento" HeaderText="Tipo Documento" >
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Es_deuda_ldi" HeaderText="Deuda LDI">
                                                <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                            </Columns>
                                        </asp:GridView>  
                                </td>
                            </tr>
                            <td align="right" class="MyDataGridHeader">
                                    Numero de Documentos: 
                                    <asp:Label id="lblDocumentosTotales" runat="server">0</asp:Label>
                                    , 
                                    # Documentos Seleccionados:
                                    <asp:Label id="lblDocumentosSeleccionados" runat="server">0</asp:Label>
                                </td>
                            <tr>
                                <td>
                                    <table style="width: 100%">
                                        <tr>
                                            <td style="width: 70%">
                                            </td>
                                            <td class="style7">
                                                &nbsp; Monto Total :
                                            </td>
                                            <td>
                                                <input id="LblTotal"  runat="server" type="text" readonly="readonly" style="font-size: small;    color: #000000; left: inherit; font-weight: bold; text-align: right;" align="right" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>

                          

                            <tr>
                                <td align="center" style="height: 40px" >

                                    <asp:Button id="btnAceptar" style="WIDTH: 79px; CURSOR: hand;" runat="server" CssClass="Boton" text="Aceptar"/>

                                    <input id="btnCancelar" style="WIDTH: 79px; CURSOR: hand;" runat="server" 
                                    type="button" value="Cancelar" name="btnMasivoCancelar" class="Boton" onclick="cancelar()" />

                                    <input type="hidden" id="txtmontotal" runat="server" value="0" />
                                    <input type="hidden" id="flagTodos" runat="server" value="0" />

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>


            </table>    
             


    </form>
</body>
</html>
