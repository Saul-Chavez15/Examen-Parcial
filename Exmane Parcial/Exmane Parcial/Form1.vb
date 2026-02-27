Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Num1, Num2 As Double
        Dim promedio As Double

        Num1 = Val(Numero1.Text)
        Num2 = Val(Numero2.Text)

        promedio = (Num1 + Num2) / 2
        resultado.Text = promedio.ToString()
    End Sub
End Class
