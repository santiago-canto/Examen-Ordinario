<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.preciotext = New System.Windows.Forms.TextBox()
        Me.cantidadtext = New System.Windows.Forms.TextBox()
        Me.LabelSubtotal = New System.Windows.Forms.Label()
        Me.LabelIVA = New System.Windows.Forms.Label()
        Me.LabelTotal = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ButtonSubtotal = New System.Windows.Forms.Button()
        Me.ButtonIVA = New System.Windows.Forms.Button()
        Me.ButtonTotal = New System.Windows.Forms.Button()
        Me.Buttonmenosuno = New System.Windows.Forms.Button()
        Me.Buttonmasuno = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'preciotext
        '
        Me.preciotext.Location = New System.Drawing.Point(130, 58)
        Me.preciotext.Name = "preciotext"
        Me.preciotext.Size = New System.Drawing.Size(100, 20)
        Me.preciotext.TabIndex = 0
        Me.preciotext.Text = "0"
        '
        'cantidadtext
        '
        Me.cantidadtext.Location = New System.Drawing.Point(167, 99)
        Me.cantidadtext.Name = "cantidadtext"
        Me.cantidadtext.Size = New System.Drawing.Size(100, 20)
        Me.cantidadtext.TabIndex = 1
        Me.cantidadtext.Text = "0"
        '
        'LabelSubtotal
        '
        Me.LabelSubtotal.AutoSize = True
        Me.LabelSubtotal.Location = New System.Drawing.Point(279, 184)
        Me.LabelSubtotal.Name = "LabelSubtotal"
        Me.LabelSubtotal.Size = New System.Drawing.Size(13, 13)
        Me.LabelSubtotal.TabIndex = 2
        Me.LabelSubtotal.Text = "0"
        '
        'LabelIVA
        '
        Me.LabelIVA.AutoSize = True
        Me.LabelIVA.Location = New System.Drawing.Point(279, 213)
        Me.LabelIVA.Name = "LabelIVA"
        Me.LabelIVA.Size = New System.Drawing.Size(13, 13)
        Me.LabelIVA.TabIndex = 3
        Me.LabelIVA.Text = "0"
        '
        'LabelTotal
        '
        Me.LabelTotal.AutoSize = True
        Me.LabelTotal.Location = New System.Drawing.Point(279, 242)
        Me.LabelTotal.Name = "LabelTotal"
        Me.LabelTotal.Size = New System.Drawing.Size(13, 13)
        Me.LabelTotal.TabIndex = 4
        Me.LabelTotal.Text = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(49, 61)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Precio:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(37, 102)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(52, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Cantidad:"
        '
        'ButtonSubtotal
        '
        Me.ButtonSubtotal.Location = New System.Drawing.Point(99, 179)
        Me.ButtonSubtotal.Name = "ButtonSubtotal"
        Me.ButtonSubtotal.Size = New System.Drawing.Size(106, 23)
        Me.ButtonSubtotal.TabIndex = 7
        Me.ButtonSubtotal.Text = "Calcular Subtotal"
        Me.ButtonSubtotal.UseVisualStyleBackColor = True
        '
        'ButtonIVA
        '
        Me.ButtonIVA.Location = New System.Drawing.Point(99, 208)
        Me.ButtonIVA.Name = "ButtonIVA"
        Me.ButtonIVA.Size = New System.Drawing.Size(106, 23)
        Me.ButtonIVA.TabIndex = 8
        Me.ButtonIVA.Text = "Calcular IVA"
        Me.ButtonIVA.UseVisualStyleBackColor = True
        '
        'ButtonTotal
        '
        Me.ButtonTotal.Location = New System.Drawing.Point(99, 237)
        Me.ButtonTotal.Name = "ButtonTotal"
        Me.ButtonTotal.Size = New System.Drawing.Size(106, 23)
        Me.ButtonTotal.TabIndex = 9
        Me.ButtonTotal.Text = "Calcular Total"
        Me.ButtonTotal.UseVisualStyleBackColor = True
        '
        'Buttonmenosuno
        '
        Me.Buttonmenosuno.Location = New System.Drawing.Point(127, 99)
        Me.Buttonmenosuno.Name = "Buttonmenosuno"
        Me.Buttonmenosuno.Size = New System.Drawing.Size(34, 23)
        Me.Buttonmenosuno.TabIndex = 10
        Me.Buttonmenosuno.Text = "-1"
        Me.Buttonmenosuno.UseVisualStyleBackColor = True
        '
        'Buttonmasuno
        '
        Me.Buttonmasuno.Location = New System.Drawing.Point(273, 99)
        Me.Buttonmasuno.Name = "Buttonmasuno"
        Me.Buttonmasuno.Size = New System.Drawing.Size(30, 23)
        Me.Buttonmasuno.TabIndex = 11
        Me.Buttonmasuno.Text = "+1"
        Me.Buttonmasuno.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(111, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(13, 13)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "$"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(219, 184)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Subtotal:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(219, 213)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(56, 13)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "IVA (16%):"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(219, 242)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(45, 13)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "TOTAL:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(477, 436)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Buttonmasuno)
        Me.Controls.Add(Me.Buttonmenosuno)
        Me.Controls.Add(Me.ButtonTotal)
        Me.Controls.Add(Me.ButtonIVA)
        Me.Controls.Add(Me.ButtonSubtotal)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.LabelTotal)
        Me.Controls.Add(Me.LabelIVA)
        Me.Controls.Add(Me.LabelSubtotal)
        Me.Controls.Add(Me.cantidadtext)
        Me.Controls.Add(Me.preciotext)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents preciotext As TextBox
    Friend WithEvents cantidadtext As TextBox
    Friend WithEvents LabelSubtotal As Label
    Friend WithEvents LabelIVA As Label
    Friend WithEvents LabelTotal As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents ButtonSubtotal As Button
    Friend WithEvents ButtonIVA As Button
    Friend WithEvents ButtonTotal As Button
    Friend WithEvents Buttonmenosuno As Button
    Friend WithEvents Buttonmasuno As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
End Class
