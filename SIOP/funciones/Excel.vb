
Imports Microsoft.VisualBasic
Imports Microsoft.Office.Interop
Imports Microsoft.Office.Interop.Excel.Constants
Imports Microsoft.Office.Interop.Excel.XlThemeColor
Imports Microsoft.Office.Interop.Excel.XlLineStyle
Imports Microsoft.Office.Interop.Excel.XlBordersIndex
Imports Microsoft.Office.Interop.Excel.XlBorderWeight
Imports Microsoft.Office.Interop.Excel.XlFormatConditionType
Imports Microsoft.Office.Interop.Excel
Imports System
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls

Public Class Excel

#Region "Atributos"

    Private oExcel As Application = Nothing
    Private oBook As Workbook = Nothing
    Private xlSheet As Worksheet = Nothing
    Private xlColumn As BoundField = Nothing
    Private Columna As Int32 = 1
    Private Fila As Int32 = 0
    Private Numeral As Int32 = 0
#End Region

    Public Sub GenerarExcelPorGrilla(ByVal Titulo As String, ByVal Grilla As GridView)

        If String.IsNullOrEmpty(Titulo) OrElse Grilla Is Nothing OrElse Grilla.Rows.Count = 0 Then
            Return
        End If

        Try
            oExcel = New Application
            'oExcel.Caption = Archivo
            oExcel.Visible = False
            oBook = oExcel.Workbooks.Add()
            xlSheet = oBook.Worksheets.Add()
            'xlSheet.Name = Libro

            xlSheet.Range("A:A").Merge()
            xlSheet.Range("A:A").ColumnWidth = 3

            xlSheet.Cells(2, 2).Value = Titulo
            xlSheet.Cells(2, 2).Font.size = 18
            xlSheet.Cells(2, 2).Font.Bold = True
            xlSheet.Range(xlSheet.Cells(2, 2), xlSheet.Cells(2, 2)).HorizontalAlignment = xlCenter

            For Each Col As DataControlField In Grilla.Columns
                If Not Col.Visible Then GoTo Seguir_Bucle

                Try
                    xlColumn = Col
                Catch
                    GoTo Seguir_Bucle
                End Try

                Columna += 1 : Fila = 5

                xlSheet.Cells(Fila, Columna).Value = xlColumn.HeaderText.ToString
                xlSheet.Range(xlSheet.Cells(Fila, Columna), xlSheet.Cells(Fila, Columna)).ColumnWidth = 20
                xlSheet.Cells(Fila, Columna).Font.Size = 14
                xlSheet.Cells(Fila, Columna).Font.Bold = True

                For Each Row As GridViewRow In Grilla.Rows
                    Fila += 1
                    xlSheet.Cells(Fila, Columna).Value = Row.Cells(Numeral).Text
                Next

Seguir_Bucle:
                Numeral += 1
            Next

            xlSheet.Range(xlSheet.Cells(2, 2), xlSheet.Cells(2, Columna)).Merge()

            With xlSheet.Range(xlSheet.Cells(5, 2), xlSheet.Cells(5, Columna))
                Try 'Office 2007
                    With .Interior
                        .Pattern = xlSolid
                        .PatternColorIndex = xlAutomatic
                        .ThemeColor = xlThemeColorAccent5
                        .TintAndShade = -0.249977111117893
                        .PatternTintAndShade = 0
                    End With
                    With .Font
                        .ThemeColor = xlThemeColorDark1
                        .TintAndShade = 0
                    End With
                Catch 'Office 2003
                    With .Interior
                        .Pattern = xlSolid
                        .PatternColorIndex = xlAutomatic
                        .ColorIndex = 55
                    End With
                    .Font.ColorIndex = 2
                End Try
            End With

            With xlSheet.Range(xlSheet.Cells(5, 2), xlSheet.Cells(Fila, Columna))

                .Select()
                .Borders(xlDiagonalDown).LineStyle = xlNone
                .Borders(xlDiagonalUp).LineStyle = xlNone

                With .Borders(xlEdgeLeft)
                    .LineStyle = xlContinuous
                    .Weight = xlThin
                    .ColorIndex = xlAutomatic
                End With
                With .Borders(xlEdgeTop)
                    .LineStyle = xlContinuous
                    .Weight = xlThin
                    .ColorIndex = xlAutomatic
                End With
                With .Borders(xlEdgeBottom)
                    .LineStyle = xlContinuous
                    .Weight = xlThin
                    .ColorIndex = xlAutomatic
                End With
                With .Borders(xlEdgeRight)
                    .LineStyle = xlContinuous
                    .Weight = xlThin
                    .ColorIndex = xlAutomatic
                End With
                With .Borders(xlInsideVertical)
                    .LineStyle = xlContinuous
                    .Weight = xlThin
                    .ColorIndex = xlAutomatic
                End With
                With .Borders(xlInsideHorizontal)
                    .LineStyle = xlContinuous
                    .Weight = xlThin
                    .ColorIndex = xlAutomatic
                End With
            End With

            xlSheet.Range(xlSheet.Cells(Numeral + 1, 2), xlSheet.Cells(Numeral + 1, 2)).Select()
            oExcel.ActiveWindow.FreezePanes = True

            oExcel.ActiveWindow.DisplayGridlines = False
            'oExcel.ActiveWorkbook.Protect(Password:="cosapisoft", Structure:=True,
            '                              Windows:=True)
            oExcel.ActiveWindow.Zoom = 80
            oExcel.Sheets(1).select()
            oExcel.Application.Visible = True

            'End With

            'xlSheet.Range(xlSheet.Cells(6, 2), xlSheet.Cells(6, 2)).Select()
            'oExcel.ActiveWindow.FreezePanes = True
            'oExcel.ActiveWindow.DisplayGridlines = False
            'oExcel.ActiveWorkbook.Protect(Password:="cosapisoft", Structure:=True,
            '                              Windows:=True)
            'oExcel.ActiveWindow.Zoom = 73
            'oExcel.Sheets(1).select()
            'oExcel.Application.Visible = True

        Catch ex As Exception

        End Try


    End Sub

End Class
