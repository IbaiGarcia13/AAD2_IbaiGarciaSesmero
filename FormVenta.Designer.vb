<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormVenta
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
        Me.NumericUpDown1 = New System.Windows.Forms.NumericUpDown()
        Me.btnComprar = New System.Windows.Forms.Button()
        Me.lblEntradasDisponibles = New System.Windows.Forms.Label()
        Me.lblTEntradasSelec = New System.Windows.Forms.Label()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'NumericUpDown1
        '
        Me.NumericUpDown1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumericUpDown1.Location = New System.Drawing.Point(41, 154)
        Me.NumericUpDown1.Name = "NumericUpDown1"
        Me.NumericUpDown1.Size = New System.Drawing.Size(253, 24)
        Me.NumericUpDown1.TabIndex = 0
        '
        'btnComprar
        '
        Me.btnComprar.Location = New System.Drawing.Point(41, 208)
        Me.btnComprar.Name = "btnComprar"
        Me.btnComprar.Size = New System.Drawing.Size(253, 73)
        Me.btnComprar.TabIndex = 1
        Me.btnComprar.Text = "COMPRAR"
        Me.btnComprar.UseVisualStyleBackColor = True
        '
        'lblEntradasDisponibles
        '
        Me.lblEntradasDisponibles.AutoSize = True
        Me.lblEntradasDisponibles.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEntradasDisponibles.Location = New System.Drawing.Point(37, 57)
        Me.lblEntradasDisponibles.Name = "lblEntradasDisponibles"
        Me.lblEntradasDisponibles.Size = New System.Drawing.Size(189, 20)
        Me.lblEntradasDisponibles.TabIndex = 2
        Me.lblEntradasDisponibles.Text = "Entradas Disponibles"
        '
        'lblTEntradasSelec
        '
        Me.lblTEntradasSelec.AutoSize = True
        Me.lblTEntradasSelec.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTEntradasSelec.Location = New System.Drawing.Point(38, 121)
        Me.lblTEntradasSelec.Name = "lblTEntradasSelec"
        Me.lblTEntradasSelec.Size = New System.Drawing.Size(179, 16)
        Me.lblTEntradasSelec.TabIndex = 3
        Me.lblTEntradasSelec.Text = "Entradas seleccionadas:"
        '
        'FormVenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(331, 307)
        Me.Controls.Add(Me.lblTEntradasSelec)
        Me.Controls.Add(Me.lblEntradasDisponibles)
        Me.Controls.Add(Me.btnComprar)
        Me.Controls.Add(Me.NumericUpDown1)
        Me.Name = "FormVenta"
        Me.Text = "VENTA"
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents btnComprar As Button
    Friend WithEvents lblEntradasDisponibles As Label
    Friend WithEvents lblTEntradasSelec As Label
End Class
