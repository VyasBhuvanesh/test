Public Class Form1

    ' Handles buttons 1–9
    Private Sub Digit_Click(sender As Object, e As EventArgs) Handles SEVEN.Click, SIX.Click, ONE.Click,
    NINE.Click, TWO.Click, FIVE.Click, FOUR.Click, EIGTH.Click, THREE.Click

        Dim buttonValue As Button = CType(sender, Button)
        TextBox1.Text &= buttonValue.Text
    End Sub

    Private Sub ZERO_Click(sender As Object, e As EventArgs) Handles ZERO.Click

        If TextBox1.Text = String.Empty Then

        Else
            TextBox1.Text &= "0"
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles DOT.Click
        If TextBox1.Text = String.Empty Then
            TextBox1.Text &= "0."
        ElseIf Not TextBox1.Text.Contains(".") Then
            TextBox1.Text &= "."
        End If
    End Sub

    Private Sub CAL_Click(sender As Object, e As EventArgs) Handles CAL.Click
        TextBox1.Text = String.Empty
    End Sub

    Private Sub DIV_Click(sender As Object, e As EventArgs) Handles DIV.Click, MUL.Click, ADD.Click, MIN.Click

        TextBox1.Text &= CType(sender, Button).Text
    End Sub

    Private Sub EQUAL_Click(sender As Object, e As EventArgs) Handles EQUAL.Click
        Try
            Dim expression As String = TextBox1.Text
            Dim result As String
            Dim table As New DataTable

            result = table.Compute(expression, String.Empty)
            TextBox1.Text = result
        Catch ex As Exception
            TextBox1.Text = "error"

        End Try
    End Sub
End Class
