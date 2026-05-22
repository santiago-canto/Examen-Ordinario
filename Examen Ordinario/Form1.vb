Public Class Form1
    Private Sub ButtonSubtotal_Click(sender As Object, e As EventArgs) Handles ButtonSubtotal.Click
        Dim precio As Decimal = preciotext.Text
        Dim cantidad As Integer = cantidadtext.Text
        Dim subtotal As Decimal = precio * cantidad
        LabelSubtotal.Text = subtotal.ToString
    End Sub

    Private Sub Buttonmasuno_Click(sender As Object, e As EventArgs) Handles Buttonmasuno.Click
        Dim cantidad As Integer = cantidadtext.Text
        cantidad += 1
        cantidadtext.Text = cantidad.ToString
    End Sub

    Private Sub Buttonmenosuno_Click(sender As Object, e As EventArgs) Handles Buttonmenosuno.Click
        Dim cantidad As Integer = cantidadtext.Text
        If cantidad > 0 Then
            cantidad -= 1
            cantidadtext.Text = cantidad
        End If
    End Sub

    Private Sub ButtonIVA_Click(sender As Object, e As EventArgs) Handles ButtonIVA.Click
        Dim SubtotalTexto As String = LabelSubtotal.Text
        Dim IVA As Decimal = SubtotalTexto * 0.16D
        LabelIVA.Text = IVA
    End Sub

    Private Sub ButtonTotal_Click(sender As Object, e As EventArgs) Handles ButtonTotal.Click
        Dim SubtotalTexto As String = LabelSubtotal.Text
        Dim IVATexto As String = LabelIVA.Text
        Dim TOTAL As Decimal = SubtotalTexto + IVATexto
        LabelTotal.Text = TOTAL.ToString
    End Sub
End Class
