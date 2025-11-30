Imports Microsoft.VisualBasic
Imports Claro.SIOP.Negocios

Public Class Negocio

    Public Shared Prebilling As clbcPrebilling = Nothing
    Public Shared Clientes As clbcCliente = Nothing
    Public Shared EstadoCuenta As clbcEstadoCuenta = Nothing
    Public Shared Ciclo As clbcCiclo = Nothing
    Public Shared Operador As clbcOperador = Nothing
    Public Shared AjusteMasivo As clbcAjusteMasivo = Nothing
    Public Shared Financiamiento As clbcFinanciamiento = Nothing
	Public Shared FinanciamientoOAC As clbcFinanciamiento_OAC = Nothing
    Public Shared Fecha As clbcFecha = Nothing
	Public Shared ReglasFinanciamiento As clbcReglasFinanciamiento = Nothing
    Public Shared ReglasFin_Roaming As clbcReglasFin_Roaming = Nothing
    Public Shared ReglasFin_RoamingDet As clbcReglasFin_RoamingDet = Nothing
    Public Shared ReglasFin_DecisionDet As clbcReglasFin_DecisionDet = Nothing
    Public Shared Parametro As clbcParametro = Nothing
    Public Shared OCC As clbcOCC = Nothing ' Agregado por Josè Palomino 17/06/2013 IDEA 11290

    'AGAYOSO 15/04/2013
	Public Shared Entidad As clbcEntidad = Nothing
    Public Shared InOut As clbcInOut = Nothing
End Class
