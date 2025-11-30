<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ctrlFinanciamiento_OAC.ascx.vb" Inherits="SIOP.ctrlFinanciamiento_OAC" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="RJS.Web.WebControl.PopCalendar.Net.2010" namespace="RJS.Web.WebControl" tagprefix="rjs" %>

<style type="text/css">
        .style13
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 160px;
            height: 26px;
        }
        .style35
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 520px;
        }
        
        
        .style96
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 290px;
        }
        .style227
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 350px;
        }
        
        
               
        .style232
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: right;
            width: 180px;
        }
        .style249
        {
            FONT-SIZE: 11px;
            COLOR: navy;
            FONT-FAMILY: Arial;
            TEXT-DECORATION: none;
            FONT-WEIGHT: bold;
            text-align: left;
            vertical-align: middle;
            width: 200px;
        }
    </style>

<script language="javascript">
    /*bloqueo clic derecho*/
    document.oncontextmenu = function () { return false }

function buscarCliente() {
    var url;
    var w = 720;
    var h = 360;
    url = 'wfrmBuscarCliente_OAC.aspx?';
    url += 'w=' + w + '&h=' + h;
    abrirVentana(url, "status=yes,scrollbars=yes,resizable=yes,toolbar=no,top=0,left=0", w, h, 'wfrmBuscarCliente_OAC', true);
}

function buscarDocumento() {
    var url;
    var w = 800;
    var h = 360;

    url = 'wfrmDocumentoFinanciar_OAC.aspx?';
    url += 'w=' + w + '&h=' + h;
    abrirVentana(url, "", w, h, 'wfrmDocumentoFinanciar_OAC', true);
}

function buscarDetalleDocumento() {
    var url;
    var w = 760;
    var h = 360;
    url = 'wfrmDetalleDocumento_OAC.aspx?';
    url += 'w=' + w + '&h=' + h;
    abrirVentana(url, "", w, h, 'wfrmDetalleDocumento_OAC', true);
}

function buscarDetalleCuota() {
    var url;
    var w = 760;
    var h = 360;
    url = 'wfrmDetalleCuotaFinanciamiento_OAC.aspx?';
    url += 'w=' + w + '&h=' + h;
    abrirVentana(url, "", w, h, 'wfrmDetalleCuotaFinanciamiento_OAC', true);
}

  function valid(f) {
        var er1_EntradaS = /^[0-9]*\.?[0-9]*$/;
        var valor;

        f.value = f.value.replace(/\s+/g, "");

        if (f.value.replace(/\s+/g, "") == "" || f.value.replace(/\s+/g, "") == ".") {
            valor = 0.00;
            f.value = "0.00";
        }
        else {
            valor = parseFloat(f.value);
        }

        if (!er1_EntradaS.test(valor)) {
            //f.value = f.value.replace(/[^\d]/g, "");
            //document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtnrocuotareversion").value = 0;
            //document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtnrocuotareversion").readOnly = true;
            alert("valor incorrecto");
        }
        else {

            txtMontoDeuda = document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtMontoDeuda");

            if (txtMontoDeuda.value != "") {
                txtCuotaInicial = document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtCuotaInicial");
                //txtmontocondonado = document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtmontocondonado");

                var montodeuda = validarmonto(txtMontoDeuda);
                var montoinicial = validarmonto(txtCuotaInicial);
                //var montocondonado = validarmonto(txtmontocondonado);
                if ((montoinicial > 0) && (montoinicial != "")) {
                    if (montoinicial >= montodeuda) {
                        document.getElementById("MainContent_ctrlFinanciamiento_OAC1_btnGrabar").disabled = "disabled";
                        document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtValorCuota").value = "0.00";
                        alert("valor de Cuota Inicial debe ser menor al Monto de Deuda");
                        document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtCuotaInicial").value = "0.00";
                        document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtCuotaInicial").focus();

                    } else {
                        document.getElementById("MainContent_ctrlFinanciamiento_OAC1_btnGrabar").disabled = "";
                        var montocondonado = 0;
                        var monto_aux;

                        monto_aux = parseFloat(montodeuda) - (parseFloat(montoinicial) + parseFloat(montocondonado));
                        document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtMontoFinanciado").value = monto_aux.toFixed(2);

                        if (document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtMontoDeuda").value <= 0) {
                            document.getElementById("MainContent_ctrlFinanciamiento_OAC1_lblporcentaje").innerHTML = '';
                        }
                        else {
                            document.getElementById("MainContent_ctrlFinanciamiento_OAC1_lblporcentaje").innerHTML = ((document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtCuotaInicial").value / document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtMontoDeuda").value) * 100).toFixed(2) + " %";
                        }

                        if (parseFloat(montocondonado) > 0) {
                            // document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtnrocuotareversion").disabled = false;
                        }
                        else {
                            //document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtnrocuotareversion").disabled = true;
                            //document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtnrocuotareversion").value = 0;
                        }
                        validar_cuota();
                    }
                }


            }
        }
    }


function validarmonto(valor) {
    var monto = valor.value;
    
    var respuesta;

    if (monto.replace(/\s+/g, "") != "") {
        if (parseFloat(monto) != NaN) {
            respuesta = parseFloat(monto);
        }
        else {
            respuesta = 0.00;
        }
    }
    else {
        monto = 0.00;
    }

    return respuesta;
}

function validN(f) {
    var er1_EntradaS = /^\d+$/;

    if (f.value != "") {
        if (!er1_EntradaS.test(f.value)) {
            alert("valor incorrecto");
        }
    }
}


function validar_cuota() {
    var er1_EntradaS = /^\d+$/;
    total_cuotas = document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtTotalCuotas");

    if (total_cuotas.value != "") {
        if (!er1_EntradaS.test(total_cuotas.value)) {
            alert("valor de numero de cuotas incorrecto");
        }
        else {
            var monto_aux;
            monto_financiado = document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtMontoFinanciado");
            if (monto_financiado.value != "") {
                if (parseInt(total_cuotas.value) > 0) {
                    monto_aux = parseFloat(monto_financiado.value) / parseInt(total_cuotas.value);
                    document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtValorCuota").value = monto_aux.toFixed(2);
                }
                else {
                    document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtValorCuota").value = "0.00";
                }
                
            }
        }
    }
    else {
        document.getElementById("MainContent_ctrlFinanciamiento_OAC1_txtValorCuota").value = "0.00";
    }
}

</script>
<script type="text/javascript">

    function confirmaAnulacion() {
        var MSG_CONF_ANULACION = '<%=ConfigurationManager.AppSettings("MSG_CONF_ANULACION") %>';
        if (confirm(MSG_CONF_ANULACION) == true) {
            return true;
        } else {
            return false;
        }
    }

    function ShowMessage(messaje, ruta) {
        alert(messaje);
        window.location.href = ruta;
    }


</script>
<script type="text/javascript">

    Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginReq)
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endReq);


    function beginReq(sender, args) {
        // muestra el popup
        $find(ModalProgress).show();
    }
    function endReq(sender, args) {
        // esconde el popup
        $find(ModalProgress).hide();
    }

    var ModalProgress = '<%=ModalProgress.ClientID%>';
</script>
<asp:ScriptManager ID="sm" runat="server" EnablePartialRendering="true" AsyncPostBackTimeout="1000"></asp:ScriptManager>
    <asp:Literal runat="server" ID="mensaje"></asp:Literal>
    
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="myHeader" align="center" colspan="2">
                INGRESO DE FINANCIAMIENTO
            </td>
        </tr>

        <tr>
            <td colspan="2"></td>
            
        </tr>

        <tr>
            <td align="center" colspan="2">
            
                                    <fieldset style="width: 954px; height: 160px">
                                        <legend class="TDTexto" style="color: #0000FF">
                                            &nbsp;Datos del Cliente&nbsp;
                                            </legend>
                                        <asp:UpdatePanel ID="upnlCliente" runat="server">
                                            <ContentTemplate>
                                                
                                                <table style="height: 120px; width: 100%">
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Cod Cliente Unic:</td>
   
                                                        <td class="style35">
                                                            <asp:TextBox 
                                                                ID="txtcodigo_cliente" runat="server" 
                                                                Width="145px" MaxLength="25"
                                                                style="text-align: Center"></asp:TextBox>

                                                                  <asp:Button ID="btnBuscar" runat="server" Text="Buscar" Width="60px" CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False">
                                                            </asp:Button>
                                                        </td>
                                                        
                                                     
                                                        <td class="style232" align="right">
                                                            Tipo de Doc : 
                                                        </td>
                                                        <td class="style249">
                                                            <asp:TextBox ID="txtTipoDocumento" style="text-align: Center" ReadOnly="true" 
                                                                runat="server" Width="145px" MaxLength="25" BackColor="Silver"></asp:TextBox>
                                                        </td>
                                                        <td class="style96" align="right">
                                                          <!--  Nro Documento :  -->
                                                        </td>
                                                        <td class="style13">
                                                            <asp:TextBox ID="txtNroDocumento" style="text-align: Center" ReadOnly="true" 
                                                                runat="server" MaxLength="25" Width="120px" Visible="False"></asp:TextBox>
                                                        </td>

                                                    </tr>

                                                    <tr>
                                                        <td class="style227" align="right">
                                                             Id Cliente: 
                                                        </td>
                                                        <td class="style35">
                                                            <asp:TextBox ID="txtidcliente" style="text-align: Center" 
                                                                runat="server" Width="145px" MaxLength="25"></asp:TextBox>
                                                        </td>
                                                        <td class="style232" align="right">
                                                            Tipo Producto :
                                                        </td>
                                                        <td class="style249">
                                                            <asp:TextBox ID="txtTipoProducto" style="text-align: Center" runat="server" 
                                                                ReadOnly="true" Width="120px" MaxLength="25" BackColor="Silver"></asp:TextBox>  
                                                        </td>
                                                        <td class="style96" align="right">
                                                            Origen :
                                                        </td>
                                                        <td class="style13">
                                                            <asp:TextBox ID="txtOrigen" style="text-align: Center" runat="server" 
                                                                ReadOnly="true" Width="100px" MaxLength="25" BackColor="Silver"></asp:TextBox>  
                                                        </td>

                                                        

                                                    </tr>
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Cliente :
                                                        </td>
                                                        <td class="style35"   colspan="3">
                                                            <asp:TextBox ID="txtRazonSocial" ReadOnly="true" runat="server" Width="508px" 
                                                                MaxLength="100" BackColor="Silver"></asp:TextBox>
                                                        </td>

                                                         <td class="style96" align="right">
                                                             Ciclo : 
                                                        </td>

                                                        <td class="style13">
                                                            <asp:TextBox ID="txtCiclo" ReadOnly="true" style="text-align: Center" runat="server" 
                                                                Width="100px" MaxLength="25" BackColor="Silver"></asp:TextBox>  
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Dirección :
                                                        </td>
                                                        <td class="style35" colspan="3">
                                                            <asp:TextBox ID="txtDireccion" ReadOnly="true" runat="server" Width="509px" 
                                                                MaxLength="25" BackColor="Silver"></asp:TextBox>
                                                        </td>

                                                          <td class="style96" align="right">Limite Crédito : </td>


                                                          <td class="style13">
                                                          <asp:TextBox ID="txtLimiteCredito" ReadOnly="true" style="text-align: Center" runat="server" 
                                                                MaxLength="25" Width="100px" BackColor="Silver"></asp:TextBox>
                                                              
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="style227" align="right">
                                                            Departamento :
                                                        </td>
                                                        <td class="style35">
                                                            <asp:TextBox ID="txtDepartamento" runat="server" ReadOnly="true" Width="145px" 
                                                                MaxLength="25" BackColor="Silver"></asp:TextBox>
                                                        </td>
                                                        <td class="style232" align="right">
                                                            Distrito :
                                                        </td>
                                                        <td class="style249">
                                                            <asp:TextBox ID="txtDistrito" runat="server" ReadOnly="true" Width="120px" 
                                                                MaxLength="25" BackColor="Silver"></asp:TextBox>  
                                                        </td>
                                                        <td class="style96" align="right">
                                                             Estado : </td>
                                                        <td class="style13">
                                                            <asp:TextBox ID="txtEstado_cli" ReadOnly="true" runat="server" MaxLength="25" 
                                                                  style="text-align: Center" Width="100px" Font-Size="9pt" 
                                                                BackColor="Silver"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </fieldset>
            </td>
        </tr> 

        <tr> 
             <td colspan="2" style="height:15px"></td>
        </tr>
                
        <tr>
          <td align="center" colspan="2">
          
                                    <fieldset style="width: 954px">
                                    
                                        <legend class="TDTexto" style="color: #0000FF">
                                            &nbsp;Detalle de Financiamiento&nbsp;
                                        </legend>

                                        <asp:UpdatePanel ID="upnlFinanciamiento" runat="server" UpdateMode="Always">
                                        <ContentTemplate>

                                         <table style="width: 100%">
                                         
                                            <tr>
                                                <td class="style227" align="right">
                                                    Monto de Deuda :
                                                </td>


                                                <td class="style35">
                                                    <asp:TextBox ID="txtMontoDeuda" 
                                                        style="text-align: Right" runat="server" Width="145px" 
                                                        MaxLength="10" BackColor="Silver" ReadOnly="True"></asp:TextBox>                                                     
                                                    <asp:ImageButton ID="IC01" runat="server" Height="20px"
                                                        ImageUrl="~/images/image_edit.png" ToolTip="Ingreso Montos de ajuste" 
                                                        style="width: 20px" OnClientClick="buscarDocumento()"/>
                                                </td>


                                                <td class="style232" align="right">
                                                    Fecha Registro :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox ID="txtFechaRegistro" runat="server" Width="120px" MaxLength="10" 
                                                        ValidationGroup="MKE" style="text-align: right" BackColor="Silver" 
                                                        ForeColor="Black" ReadOnly="True" ></asp:TextBox>  
                                                </td>
                                                <td class="style96" align="right" >
                                                <!-- Costo Financiamiento : -->
                                                    Fecha Ciclo Facturación :
                                                </td>
                                                    
                                                <td class="style13">
                                                <asp:TextBox ID="txtCostoFinanciamiento"  style="text-align: Right" 
                                                        runat="server" Width="120px" Enabled="false" Visible="False">0.00</asp:TextBox> 
                                                <asp:TextBox ID="txtFechaEmision" style="text-align: Right" 
                                                        runat="server" Width="120px" ></asp:TextBox>
                                                <rjs:PopCalendar ID="pcalFecEmi" runat="server" Control="txtFechaEmision" 
                                                Move="False" Separator="/" Shadow="True"/>
                                                </td>



                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Cuota Inicial :
                                                </td>
                                                <td class="style35">
                                                    <asp:TextBox ID="txtCuotaInicial" style="text-align: Right" runat="server" 
                                                        Width="145px" MaxLength="10" onblur="valid(this)" ForeColor="Black" >0.00</asp:TextBox>
                                                    <asp:Label ID="lblporcentaje" runat="server"></asp:Label>
                                                </td>
                                                <td class="style232" align="right">
                                                    Total de Cuotas : 
                                                </td>
                                                <td class="style249" >
                                                    <asp:TextBox ID="txtTotalCuotas" runat="server" onkeyup="validar_cuota();"
                                                        style="text-align: Right" Width="145px" MaxLength="3">0</asp:TextBox>

                                                    <cc1:FilteredTextBoxExtender 
                                                            ID="fltTotalCuotas" runat="server"
                                                            TargetControlID="txtTotalCuotas"
                                                            FilterType="Numbers"
                                                            BehaviorID="fltTotalCuotas">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td class="style96">
                                                   Valor de Cuota :
                                                </td>

                                                <td class="style13">
                                                    <asp:TextBox ID="txtValorCuota" style="text-align: Right" ReadOnly="True" runat="server" 
                                                        Width="145px" MaxLength="10" ForeColor="Black" BackColor="Silver" 
                                                        >0.00</asp:TextBox>
                                                </td>

                                            </tr>
                                            <!-- 
                                            <tr>
                                                <td class="style227" align="right">
                                                    Monto Condonado :
                                                </td>
                                                <td class="style35">
                                                    <asp:TextBox ID="txtmontocondonado" style="text-align: Right" runat="server" onblur="valid(this)" Width="145px" MaxLength="10" Enabled="False" >0.00</asp:TextBox>
                                                </td>
                                                <td class="style232" align="right">
                                                     Flag Condonación : 
                                                </td>
                                                <td class="style249" >
                                                <asp:CheckBox runat="server" id="chkflagcondonacion" AutoPostBack="true" 
                                                        Enabled="false" Visible="False" />
                                                       
                                                </td>
                                                <td class="style96" >
                                                 N° Cuota Reversión : 
                                                </td>
                                                <td class="style13">
                                                <asp:TextBox ID="txtnrocuotareversion" runat="server" onkeyup="validN(this)" 
                                                        Width="100px" Enabled="false" style="text-align: right" Visible="False">0</asp:TextBox>
                                                </td>
                                            </tr>
                                            -->
                                            <tr>
                                                <td class="style227" align="right">
                                                    Monto Financiado
                                                </td>
                                                <td class="style35">
                                                    <asp:TextBox ID="txtMontoFinanciado"
                                                        style="text-align: Right" runat="server" Width="145px" 
                                                        MaxLength="10" BackColor="Silver" ReadOnly="True"></asp:TextBox> 
                                                    <asp:ImageButton ID="IC02" runat="server" Height="20px" 
                                                        ImageUrl="~/images/image_edit.png" ToolTip="Detalle de los documentos a financiar." 
                                                        style="width: 20px" OnClientClick="buscarDetalleDocumento()" />
                                                </td>
                                                <td class="style232" align="right">
                                                    N° Cuota Desbloqueo :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox ID="txtNroCuotaDesbloqueo" style="text-align: Right" onkeyup="validN(this)" 
                                                        runat="server" Width="145px" MaxLength="3" >0</asp:TextBox>
													<cc1:FilteredTextBoxExtender 
                                                            ID="fltNroCuotaDesbloqueo" runat="server"
                                                            TargetControlID="txtNroCuotaDesbloqueo"
                                                            FilterType="Custom, Numbers"
                                                            ValidChars="-" 
                                                            BehaviorID="fltNroCuotaDesbloqueo">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td class="style96" align="right">
                                                   Fecha de Bloqueo :
                                                </td>
                                                <td class="style13">
                                                    <asp:TextBox ID="txtFechaBloqueo" runat="server" Width="100px" MaxLength="10" 
                                                        ValidationGroup="MKE" style="text-align: right" BackColor="Silver" 
                                                        ReadOnly="True"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Nº Cuotas Pagadas :
                                                </td>
                                                <td class="style35">
                                                    <asp:TextBox ID="txtNroCuotaPagada" style="text-align: Right" runat="server" 
                                                        Width="145px" MaxLength="25" BackColor="Silver" ReadOnly="True">0</asp:TextBox>
                                                    <asp:ImageButton ID="IC03" runat="server" Height="20px" ImageUrl="~/images/image_edit.png" ToolTip="Estado de las cuotas." OnClientClick="buscarDetalleCuota()"/>
                                                </td>
                                                <td class="style232" align="right">
                                                    
                                                    Estado :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox ID="txtestado_finan" runat="server" Width="100px" MaxLength="25" 
                                                        BackColor="Silver" ReadOnly="True"></asp:TextBox>  
                                                </td>

                                                <td class="style96" align="right">
                                                    <!-- Flag Roaming : -->
                                                    Cod Interno :
                                                </td>
                                                <td class="style13">
                                                    <asp:checkbox id="chkflagroaming" runat="server" AutoPostBack="true" Enabled="false" Visible="False" />
                                                    <asp:Literal id="ltrcodfinanciamiento" runat="server" ></asp:Literal>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Cód Empleado
                                                </td>
                                                <td class="style35">
                                                    <asp:TextBox ID="txtCodEmpleado" style="text-align: Right" runat="server" 
                                                        Width="120px" MaxLength="50" BackColor="Silver" ReadOnly="True"></asp:TextBox>  
                                                </td>
                                                <td class="style232" align="right">
                                                    Punto de Atención :
                                                </td>
                                                <td class="style249" colspan="3">
                                                    <asp:TextBox ID="txtPuntoAtencion" runat="server" 
                                                        Width="320px" onkeypress="ToUpper()" npaste="return ToUpper_Pegar('')"></asp:TextBox>  
                                                </td>
                                                
                                            </tr>

                                            <tr>
                                                <td class="style227" align="right">
                                                    Comentarios :</td>

                                                <td class="style35" colspan="3">
                                                 <asp:TextBox ID="txtcomentario" runat="server" 
                                                        Width="500px" Rows="3" TextMode="MultiLine"></asp:TextBox>
                                                </td>

                                                <td class="style227" align="right">
                                                    Regla :
                                                </td>

                                                <td class="style35" align="right">
                                                    <asp:Literal ID="ltrregla" runat="server"></asp:Literal>
                                                    </td>

                                            </tr>


                                             <tr>
                                            <td colspan="4">
                                              
                                                <asp:Panel ID="pnlAnulacion" runat="server">

                                                <table>
                                                          <tr>
                                                 <td class="style227" align="right">
                                                    <asp:Button 
                                                        ID="btnAnulacion" runat="server" Text="Anular" Width="84px" 
                                                        CssClass="Boton" OnClientClick="return confirmaAnulacion();" >
                                                    </asp:Button>
                                                </td>
                                                <td class="style35">
                                           
                                                </td>

                                                 <td class="style232" align="right">
                                                    
                                                    Anulacion N° :
                                                </td>
                                                <td class="style249">
                                                    <asp:TextBox ID="txtNroAnulacion" runat="server" Width="100px" MaxLength="25" 
                                                        BackColor="Silver" ReadOnly="True"></asp:TextBox>  
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="style227" align="right">
                                                    Comentarios :
                                                </td>

                                                <td class="style35" colspan="3">
                                                 <asp:TextBox ID="txtAnulaComentario" runat="server" 
                                                        Width="500px" Rows="3" TextMode="MultiLine" MaxLength="800"></asp:TextBox>
                                                </td>

                                               </tr>
                                                </table>
                                                </asp:Panel>

                                            </td>
                                            </tr>

                                  

                                        </table>
                                        <asp:TextBox ID="txthidcosto_financiamiento" runat="server" Visible="false" ></asp:TextBox>
                                        <asp:TextBox ID="txthidcondonacion_general" runat="server" Visible="false" ></asp:TextBox>
                                        <asp:TextBox ID="txthidcondonacion_roaming" runat="server" Visible="false" ></asp:TextBox>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </fieldset>
            </td>
        </tr> 

        <tr>
          <td align="center" colspan="2">
                <asp:UpdatePanel ID="upnlBotonera" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        &nbsp;
                        <asp:Button 
                            ID="btnGrabar" runat="server" Text="Grabar" Width="84px" 
                            CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False" >
                        </asp:Button>
                        &nbsp;
                        <asp:Button 
                            ID="btnImprimir" runat="server" Text="Imprimir" Width="84px"
                            CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False">
                        </asp:Button>
                        &nbsp;
                        <asp:Button 
                            ID="btnCancelar" runat="server" Text="Limpiar" Width="84px" 
                            CssClass="Boton" CausesValidation="False" UseSubmitBehavior="False" >
                        </asp:Button>

                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
    <tr>
        <td align="center" colspan="2">
            <asp:UpdatePanel ID="panelUpdateProgress" runat="server" style="width: 100%;">
                <ContentTemplate>
                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnlBotonera"
                        style="margin: 0 auto; color: #2d4e7f; font-family: Calibri; font-size: 13px;
                        width: 250px; text-align: center; background: #fff; padding: 10px; border: solid 2px #2d4e7f;">
                        <ProgressTemplate>
                            <div class="TDLeft" style="position: relative; top: 30%; text-align: center;">
                                <img src="../../images/loading.gif" style="vertical-align: middle" alt="Processing" />
                                Procesando ...
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </ContentTemplate>
            </asp:UpdatePanel>
            <cc1:ModalPopupExtender runat="server" ID="ModalProgress" TargetControlID="panelUpdateProgress"
                PopupControlID="panelUpdateProgress" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
        </td>
    </tr>
    </table>
