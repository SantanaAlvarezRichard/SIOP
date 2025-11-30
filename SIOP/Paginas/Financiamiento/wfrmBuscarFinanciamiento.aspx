<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="wfrmBuscarFinanciamiento.aspx.vb" Inherits="SIOP.wfrmBuscarFinanciamiento" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>Busqueda de Financiamiento</title>
    <style>
    .styleCeldaTitle
{
    FONT-SIZE: 15px;
    COLOR: navy;
    FONT-FAMILY: Arial;
    TEXT-DECORATION: none;
    FONT-WEIGHT: bold;
    text-align: right;
    width: 180px;
}
.separar
{    
    width:100%;
    height:5px;
    margin-bottom: 0px;
    font-weight: 700;
}
.MyDataGridHeader
{
	FONT-WEIGHT: bold;
    FONT-SIZE: 7.5pt; /*   10pt; */
	COLOR: #003399; 
	FONT-FAMILY: Verdana; 
	TEXT-DECORATION: none;
	BORDER-RIGHT: #95b7f3 1px solid; 
	BORDER-TOP: #95b7f3 1px solid; 
	BACKGROUND-IMAGE: url(../images/toolgrad.gif); 
	BORDER-LEFT: #95b7f3 1px solid; 
	BORDER-BOTTOM: #95b7f3 1px solid; 
	BACKGROUND-REPEAT: repeat-x; 
	BACKGROUND-COLOR: #9ebff6;
	border-color :#95b7f3
}

.Boton
{
	border: 1px solid #95b7f3;
    font-weight: bold;
	font-size: 10px;
	cursor: hand;
	color: #003399;
	font-family: Verdana;
	background-color: white;
	text-align: center;
	TEXT-DECORATION: none;
	BACKGROUND-REPEAT: repeat-x;
	background-color: #e9f2fe;
	cursor:pointer;
    }
    
    </style>

 <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>
 <script src="../../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
 <script src="../../Scripts/modBuscarFinan.js" type="text/javascript"></script>

</head>
<body>
    <form id="form1" runat="server">
    
       <div class="separar"></div>
       <label class=" styleCeldaTitle">Busqueda de Financiamiento</label>
       <div class="separar"></div>
       <div class="separar"></div>

        <table width="100%" align="center">
 <tr>
 <td style="text-align:center;" width="100%;" align="center">

        <table id="tblFinanciamiento" width="90%" align="center"
        style="border: 1px rgb(201, 223, 253); width: 100%; border-collapse: collapse; position: relative; background-color: white;" rules="cols" cellspacing="0" cellpadding="1">
            <thead>
            <tr class="MyDataGridHeader">
                <th></th>
                <th>DNI/RUC</th>
                <th>Id Cliente</th>
                <th>Codigo Interno</th>
                <th>Fecha de Registro</th>
                <th>Estado</th>
            </tr>
            </thead>
            <tbody>
                <tr></tr>
            </tbody>
        </table>

        </td>
        </tr>
        </table>

    <div class="separar">
    </div>

    <table width="90%" align="center">
        <tr>
            <td style="text-align:center;" width="75%">
                <input type="button" class="Boton" id="btnAceptar" value="Aceptar" style="height:23px;"/>
                <input type="button" class="Boton" id="btnCancelar" value="Cancelar" style="height:23px;"/>
            </td>
        </tr>
    </table>


    </form>
</body>
</html>
