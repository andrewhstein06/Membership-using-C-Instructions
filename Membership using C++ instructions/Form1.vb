'Andrew Stein
'10/17/2022
'This program gives the user the cost of a membership that they choose
Option Strict On
Public Class Form1
    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim chrmembershiptype() As Char = {"A"c, "B"c, "C"c, "D"c, "E"c}
        Dim intcostofmembership() As Integer = {100, 110, 125, 150, 200}
        Dim intsubscript As Integer
        Dim intpositioninarray As Integer
        Dim result As MsgBoxResult = Nothing
        Dim bolloopcondition As Boolean = True
        Dim strgradevalues() As String = {""}
        Dim chruserinput As Char

        Try
            Do While bolloopcondition = True
                chruserinput = Convert.ToChar(InputBox("Please enter the membership you would like:", "Membership Costs", "ex. A, B, C, D, E"))
                'insures the user intended to hit cancel
                If chruserinput = "" Then
                    result = MsgBox("Did you mean to hit cancel?", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If

                ElseIf chruserinput = "A" Or chruserinput = "B" Or chruserinput = "C" Or chruserinput = "D" Or chruserinput = "E" Then
                    Select Case chruserinput
                        Case = "A"c
                            intpositioninarray = 0
                        Case = "B"c
                            intpositioninarray = 1
                        Case = "C"c
                            intpositioninarray = 2
                        Case = "D"c
                            intpositioninarray = 3
                        Case = "E"c
                            intpositioninarray = 4
                    End Select
                    lbloutput.Text = "For the " & chrmembershiptype(intpositioninarray) & " mebership type it costs: $" & intcostofmembership(intpositioninarray)
                    bolloopcondition = False

                Else
                    If intsubscript < 5 Then
                        intsubscript += 1
                    Else
                        lbloutput.Text = "Please input valid data"
                        bolloopcondition = False
                    End If
                End If
            Loop
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
            lbloutput.Text = "Numeric Error"
            bolloopcondition = False
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
            lbloutput.Text = "Overflow Error"
            bolloopcondition = False
        Catch execption As IndexOutOfRangeException
            MsgBox("OutofBounds")
            lbloutput.Text = "Out of Bounds Error"
            bolloopcondition = False
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
            lbloutput.Text = "Unknown Error"
            bolloopcondition = False
        End Try
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        lbloutput.Text = "Output:"
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
End Class
'A
'100

'B
'110

'C
'125

'D
'150

'E
'200

'After inputing invalid data 5 times the program will message an error