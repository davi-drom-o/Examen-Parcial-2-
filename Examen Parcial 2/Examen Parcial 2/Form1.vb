Public Class Form1
    Dim contador As Integer = 0
    Dim segundos As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Interval = 1000
        Timer1.Enabled = True
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim incremento As Integer = 1

        Select Case ComboBox.SelectedItem.ToString()
            Case "Modo normal"
                incremento = 1
            Case "Bonus x2"
                incremento = 2
            Case "Bonus x3"
                incremento = 3
        End Select

        contador += incremento
        clicks.Text = contador
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        segundos += 1

        Dim minutos As Integer = segundos \ 60
        Dim seg As Integer = segundos Mod 60

        time.Text = minutos.ToString("00") & " : " & seg.ToString("00")
    End Sub
End Class
