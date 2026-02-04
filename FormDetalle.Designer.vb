<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDetalle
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
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.lblPrecio = New System.Windows.Forms.Label()
        Me.lblDuracion = New System.Windows.Forms.Label()
        Me.lblAnio = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnVender = New System.Windows.Forms.Button()
        Me.lblSala = New System.Windows.Forms.Label()
        Me.lblSinopsis = New System.Windows.Forms.Label()
        Me.lblTAnio = New System.Windows.Forms.Label()
        Me.lblTDuracion = New System.Windows.Forms.Label()
        Me.lblTPrecio = New System.Windows.Forms.Label()
        Me.lblTSala = New System.Windows.Forms.Label()
        Me.lblTSinopsis = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(25, 41)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(81, 31)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Título"
        '
        'lblPrecio
        '
        Me.lblPrecio.AutoSize = True
        Me.lblPrecio.Location = New System.Drawing.Point(404, 193)
        Me.lblPrecio.Name = "lblPrecio"
        Me.lblPrecio.Size = New System.Drawing.Size(46, 16)
        Me.lblPrecio.TabIndex = 1
        Me.lblPrecio.Text = "Precio"
        '
        'lblDuracion
        '
        Me.lblDuracion.AutoSize = True
        Me.lblDuracion.Location = New System.Drawing.Point(404, 148)
        Me.lblDuracion.Name = "lblDuracion"
        Me.lblDuracion.Size = New System.Drawing.Size(61, 16)
        Me.lblDuracion.TabIndex = 2
        Me.lblDuracion.Text = "Duración"
        '
        'lblAnio
        '
        Me.lblAnio.AutoSize = True
        Me.lblAnio.Location = New System.Drawing.Point(406, 108)
        Me.lblAnio.Name = "lblAnio"
        Me.lblAnio.Size = New System.Drawing.Size(31, 16)
        Me.lblAnio.TabIndex = 3
        Me.lblAnio.Text = "Año"
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(31, 100)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(247, 320)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 5
        Me.PictureBox1.TabStop = False
        '
        'btnVender
        '
        Me.btnVender.Location = New System.Drawing.Point(308, 336)
        Me.btnVender.Name = "btnVender"
        Me.btnVender.Size = New System.Drawing.Size(442, 84)
        Me.btnVender.TabIndex = 6
        Me.btnVender.Text = "COMPRAR ENTRADA"
        Me.btnVender.UseVisualStyleBackColor = True
        '
        'lblSala
        '
        Me.lblSala.AutoSize = True
        Me.lblSala.Location = New System.Drawing.Point(404, 237)
        Me.lblSala.Name = "lblSala"
        Me.lblSala.Size = New System.Drawing.Size(35, 16)
        Me.lblSala.TabIndex = 7
        Me.lblSala.Text = "Sala"
        '
        'lblSinopsis
        '
        Me.lblSinopsis.Location = New System.Drawing.Point(404, 283)
        Me.lblSinopsis.Name = "lblSinopsis"
        Me.lblSinopsis.Size = New System.Drawing.Size(336, 40)
        Me.lblSinopsis.TabIndex = 8
        Me.lblSinopsis.Text = "Sinopsis"
        '
        'lblTAnio
        '
        Me.lblTAnio.AutoSize = True
        Me.lblTAnio.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTAnio.Location = New System.Drawing.Point(305, 108)
        Me.lblTAnio.Name = "lblTAnio"
        Me.lblTAnio.Size = New System.Drawing.Size(94, 16)
        Me.lblTAnio.TabIndex = 9
        Me.lblTAnio.Text = "Año estreno:"
        '
        'lblTDuracion
        '
        Me.lblTDuracion.AutoSize = True
        Me.lblTDuracion.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTDuracion.Location = New System.Drawing.Point(305, 148)
        Me.lblTDuracion.Name = "lblTDuracion"
        Me.lblTDuracion.Size = New System.Drawing.Size(73, 16)
        Me.lblTDuracion.TabIndex = 10
        Me.lblTDuracion.Text = "Duracion:"
        '
        'lblTPrecio
        '
        Me.lblTPrecio.AutoSize = True
        Me.lblTPrecio.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTPrecio.Location = New System.Drawing.Point(305, 193)
        Me.lblTPrecio.Name = "lblTPrecio"
        Me.lblTPrecio.Size = New System.Drawing.Size(56, 16)
        Me.lblTPrecio.TabIndex = 11
        Me.lblTPrecio.Text = "Precio:"
        '
        'lblTSala
        '
        Me.lblTSala.AutoSize = True
        Me.lblTSala.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTSala.Location = New System.Drawing.Point(305, 237)
        Me.lblTSala.Name = "lblTSala"
        Me.lblTSala.Size = New System.Drawing.Size(43, 16)
        Me.lblTSala.TabIndex = 12
        Me.lblTSala.Text = "Sala:"
        '
        'lblTSinopsis
        '
        Me.lblTSinopsis.AutoSize = True
        Me.lblTSinopsis.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTSinopsis.Location = New System.Drawing.Point(305, 283)
        Me.lblTSinopsis.Name = "lblTSinopsis"
        Me.lblTSinopsis.Size = New System.Drawing.Size(71, 16)
        Me.lblTSinopsis.TabIndex = 13
        Me.lblTSinopsis.Text = "Sinopsis:"
        '
        'FormDetalle
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(786, 450)
        Me.Controls.Add(Me.lblTSinopsis)
        Me.Controls.Add(Me.lblTSala)
        Me.Controls.Add(Me.lblTPrecio)
        Me.Controls.Add(Me.lblTDuracion)
        Me.Controls.Add(Me.lblTAnio)
        Me.Controls.Add(Me.lblSinopsis)
        Me.Controls.Add(Me.lblSala)
        Me.Controls.Add(Me.btnVender)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblAnio)
        Me.Controls.Add(Me.lblDuracion)
        Me.Controls.Add(Me.lblPrecio)
        Me.Controls.Add(Me.lblTitulo)
        Me.Name = "FormDetalle"
        Me.Text = "DETALLE"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblPrecio As Label
    Friend WithEvents lblDuracion As Label
    Friend WithEvents lblAnio As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnVender As Button
    Friend WithEvents lblSala As Label
    Friend WithEvents lblSinopsis As Label
    Friend WithEvents lblTAnio As Label
    Friend WithEvents lblTDuracion As Label
    Friend WithEvents lblTPrecio As Label
    Friend WithEvents lblTSala As Label
    Friend WithEvents lblTSinopsis As Label
End Class
