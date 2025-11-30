<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="MultiCheckComboVB.ascx.vb" Inherits="SIOP.MultiCheckComboVB" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type = "text/javascript">
    var is_chrome = navigator.userAgent.toLowerCase().indexOf('chrome') > -1;
    var is_firefox = navigator.userAgent.toLowerCase().indexOf('firefox') > -1;
    var is_ie = navigator.userAgent.toLowerCase().indexOf('msie') > -1;
    var flag = "0";

    //Implementando Propiedad "replaceAt" a los string
    String.prototype.replaceAt = function (index, character) {
        return this.substr(0, index) + character + this.substr(index + character.length);
    }

    $(document).ready(function () {    
        /**** INICIALIZACIONES ***/
        //fn_StylePager();
        
        $('.chkItem').click(function (e) {
            
            //Obteniendo dinàmicamente el nombre del TextBox
            var tamnioNombreInput = 17; //MultiCheckComboVB
            var nombrePadre = $(this).attr('id');
            var posIni = nombrePadre.indexOf("MultiCheckComboVB");
            var tempNombrePadre = nombrePadre.substring(posIni, nombrePadre.lenght);
            var posFin = tempNombrePadre.indexOf("_");
            var direnciadorNombre = tempNombrePadre.substring(tamnioNombreInput, posFin);
            
            CheckItem(this, direnciadorNombre);
            
        });


    });

    //Script para incluir en el ComboBox1 cada item chekeado del chkListMateriales
    function CheckItem(checkBoxList, direnciadorNombre) {
        
        var options = checkBoxList.getElementsByTagName('input');
        var arrayOfCheckBoxLabels = checkBoxList.getElementsByTagName("label");
       
        var s = "";
        var v = "";
        var z = "";
        var todos = "0";

        for (i = 0; i < options.length; i++) {
            var opt = options[i];

            if (opt.checked) {
                if (is_firefox) {
                    s = s + ", " + arrayOfCheckBoxLabels[i].textContent;
                    z = z + "|" + arrayOfCheckBoxLabels[i].textContent;
                } else {
                    if (arrayOfCheckBoxLabels[i].innerText == ":. Todos :." && flag=="0") {
                        flag = "2";                        
                        todos = "1";
                        break;

                    }
                    else {
                        if (flag == "2" && arrayOfCheckBoxLabels[i].innerText != ":. Todos :.") {
                            options[0].checked = false;
                            flag = "0";                       
                        }                        
                    }    
                    s = s + ", " + arrayOfCheckBoxLabels[i].innerText;
                    z = z + "|" + arrayOfCheckBoxLabels[i].textContent;
                    
                }
                v = v + "|" + opt.value;
                
            }
        }

        if (todos == "1" && flag == "2") {
            for (i = 0; i < options.length; i++) {
                var opt = options[i];

                if (opt.checked) {
                    options[i].checked = false;
                    options[0].checked = true;
                    s = "  :. Todos :.";
                }
            }
        }

        if (s.length > 0) {
            s = s.substring(2, s.length); //sacar la primer 'coma'
            v = v.substring(1, v.length); //sacar el primer 'palote'
            z = z.substring(1, z.length); //sacar el primer 'palote'
        }

        var TxtBox = document.getElementById("<%=txtCombo.ClientID%>");
        var HdInput = document.getElementById("<%=hidVal.ClientID%>");
        var HdInputDesc = document.getElementById("<%=hidDesc.ClientID%>");



        var nombreTextBox = $(TxtBox).attr('id');
        var nombreHdInput = $(HdInput).attr('id');
        var nombreHdInputDesc = $(HdInputDesc).attr('id');

        var arrPos = new Array();
        cuenta = 0;
        posicion = nombreTextBox.indexOf("_");
        arrPos[cuenta]= posicion;
       
        while (posicion != -1) {
            cuenta++;
            posicion = nombreTextBox.indexOf("_", posicion + 1);
            arrPos[cuenta] = posicion;
        }

        var nuevoNombreTextBox = nombreTextBox.replaceAt(arrPos[0] + 18, direnciadorNombre);
        var nuevoNombreInputHidden = nombreHdInput.replaceAt(arrPos[0] + 18, direnciadorNombre);
        var nuevoNombreInputHiddenDesc = nombreHdInputDesc.replaceAt(arrPos[0] + 18, direnciadorNombre);
        //console.log("nuevoNombreInputHiddenDesc", nuevoNombreInputHiddenDesc);
        //alert(nuevoNombreTextBox);

        $('#' + nuevoNombreTextBox).val(s);        
        //document.getElementById('<%=hidVal.ClientID %>').value = v;
        $('#' + nuevoNombreInputHidden).val(v);
        $('#' + nuevoNombreInputHiddenDesc).val(z);   
        
               
    }
</script>

<style type="text/css">
 
 input.input-text-chk{
    border-top:thin solid  #333;
    border-right:thin solid #333;
    border-bottom:0;
    border-left:thin solid  #33;
    box-shadow:0px 1px 1px 1px #333;
    float:left;
    height:13px;
    margin:.4em 0 0 .4em; 
    outline:0;
    padding:.4em 0 .4em .6em; 
}
  
#button-holder{
    /*background-color:#f1f1f1;
    border-top:thin solid #e5e5e5; Color Original*/
    background-color:#f1f1f1;
    border-top:thin solid #333; 
    box-shadow:1px 1px 1px 1px #333;
    cursor:pointer;
    float:left;
    height:22px;
    margin:3px 0 0 0;
    text-align:center;
    width:22px;
}
  
#button-holder img{
    margin:2px;
    width:16px; 
}
</style>

<div style="min-width:210px; width:210px;">
<asp:TextBox ID="txtCombo" runat="server" ReadOnly="true" Width="170" Font-Size="X-Small" CssClass="input-text-chk"></asp:TextBox>
    <div id='button-holder'>
        <%--<img src='/images/icon_ddl_black_20.png' alt=">" />--%>
        <asp:Image ID="iconDrop" src='/images/icon_ddl_black_20.png' runat="server"/>
    </div>
</div>
<cc1:PopupControlExtender ID="PopupControlExtender111" runat="server" 
    TargetControlID="txtCombo" PopupControlID="Panel111" Position="Bottom" >
</cc1:PopupControlExtender>

<cc1:PopupControlExtender ID="PopupControlExtender1" runat="server" 
    TargetControlID="iconDrop" PopupControlID="Panel111" Position="Bottom" OffsetX="-182" OffsetY="4" >
</cc1:PopupControlExtender>

<input type="hidden" name="hidVal" id="hidVal" runat="server" />
<input type="hidden" name="hidDesc" id="hidDesc" runat="server" />

<asp:Panel ID="Panel111" runat="server" ScrollBars="Vertical" Width="250" Height="150" BackColor="AliceBlue" BorderColor="Gray" BorderWidth="1">
    
    <asp:CheckBoxList ID="chkList" runat="server" Height="150" CssClass="chkItem">                                                                                                                                                                        
    </asp:CheckBoxList>

    
</asp:Panel>