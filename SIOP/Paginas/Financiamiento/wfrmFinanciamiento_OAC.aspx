<%@ Page Language="vb" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="wfrmFinanciamiento_OAC.aspx.vb" Inherits="SIOP.wfrmFinanciamiento_OAC" %>

<%@ Register src="../../ControlUsers/ctrlFinanciamiento_OAC.ascx" tagname="ctrlFinanciamiento_OAC" tagprefix="uc1" %>


<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="Server">
  

</asp:Content>

 <asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

 <script language="javascript" type="text/javascript" src="../../Scripts/General.js"></script>

 <script src="../../Scripts/jquery/jquery-1.7.2.min.js" type="text/javascript"></script>

 <script language="javascript" type="text/javascript">
     
     function validaVentana(nombre, ruta) {
         if (window.name != nombre) {
             window.location.href(ruta);
         }
     }
    </script>
     <div>
    
        <uc1:ctrlFinanciamiento_OAC ID="ctrlFinanciamiento_OAC1" runat="server" />
    
    </div>

        <script>
            var MAX_COMENTARIO = 800;

            var prmInstance = Sys.WebForms.PageRequestManager.getInstance();
            prmInstance.add_endRequest(function () {
                fn_txtComentario_Maxlength();
            });

            $(function () {
                fn_txtComentario_Maxlength();
            });

            function fn_txtComentario_Maxlength() {
                $('#MainContent_ctrlFinanciamiento_OAC1_txtAnulaComentario').keypress(function () {
                    if ($(this).val().length >= MAX_COMENTARIO) {
                        return false;
                    }
                });
                $('#MainContent_ctrlFinanciamiento_OAC1_txtAnulaComentario').on("paste", function (e) {
                    var element = this;
                    setTimeout(function () {
                        var text = $(element).val();
                        if (text.length >= MAX_COMENTARIO) {
                            text = text.substr(0, MAX_COMENTARIO);
                            $('#MainContent_ctrlFinanciamiento_OAC1_txtAnulaComentario').val(text);
                        }
                    }, 100);
                });
            }

    </script>

</asp:Content>