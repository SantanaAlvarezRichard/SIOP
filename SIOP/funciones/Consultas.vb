Imports Microsoft.VisualBasic
Imports Claro.SIOP.Entidades
Imports Claro.SIOP.Negocios

Public Class Consultas


    Public Function GetCustomerxCustCode(ByVal _flag As String, ByVal _codigo As String) As String

        Dim lResult As String = String.Empty
        If String.IsNullOrEmpty(_flag) OrElse String.IsNullOrEmpty(_codigo) Then
            Return lResult
        End If

        Dim E_Cliente As New clbeCliente
        Dim N_Cliente As New clbcCliente

        E_Cliente.flag = _flag
        E_Cliente.codigo = _codigo

        E_Cliente = N_Cliente.consultarGetCustomerxCustCode(E_Cliente)

        lResult = E_Cliente.codigo

        If lResult = "0" Then
            lResult = String.Empty
        End If

        Return lResult

    End Function


End Class
