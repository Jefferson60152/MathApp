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
        Me.components = New System.ComponentModel.Container()
        Me.lbln1 = New System.Windows.Forms.Label()
        Me.pctmas = New System.Windows.Forms.PictureBox()
        Me.lbln2 = New System.Windows.Forms.Label()
        Me.lblbien = New System.Windows.Forms.Label()
        Me.lblbienc = New System.Windows.Forms.Label()
        Me.lblmal = New System.Windows.Forms.Label()
        Me.lblmalc = New System.Windows.Forms.Label()
        Me.pctigual = New System.Windows.Forms.PictureBox()
        Me.txtresul = New System.Windows.Forms.TextBox()
        Me.pctresul = New System.Windows.Forms.PictureBox()
        Me.lblniv = New System.Windows.Forms.Label()
        Me.lblnivc = New System.Windows.Forms.Label()
        Me.btnsalir = New System.Windows.Forms.Button()
        Me.btnplay = New System.Windows.Forms.Button()
        Me.btnconf = New System.Windows.Forms.Button()
        Me.tmrconf = New System.Windows.Forms.Timer(Me.components)
        CType(Me.pctmas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pctigual, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pctresul, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbln1
        '
        Me.lbln1.BackColor = System.Drawing.Color.Yellow
        Me.lbln1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lbln1.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbln1.Location = New System.Drawing.Point(25, 11)
        Me.lbln1.Name = "lbln1"
        Me.lbln1.Size = New System.Drawing.Size(75, 53)
        Me.lbln1.TabIndex = 0
        Me.lbln1.Text = "0"
        Me.lbln1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pctmas
        '
        Me.pctmas.BackColor = System.Drawing.Color.Transparent
        Me.pctmas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pctmas.Image = Global.MathApp.My.Resources.Resources.Mas
        Me.pctmas.Location = New System.Drawing.Point(135, 12)
        Me.pctmas.Name = "pctmas"
        Me.pctmas.Size = New System.Drawing.Size(56, 41)
        Me.pctmas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pctmas.TabIndex = 1
        Me.pctmas.TabStop = False
        '
        'lbln2
        '
        Me.lbln2.BackColor = System.Drawing.Color.Yellow
        Me.lbln2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lbln2.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbln2.Location = New System.Drawing.Point(221, 9)
        Me.lbln2.Name = "lbln2"
        Me.lbln2.Size = New System.Drawing.Size(83, 57)
        Me.lbln2.TabIndex = 2
        Me.lbln2.Text = "0"
        Me.lbln2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblbien
        '
        Me.lblbien.BackColor = System.Drawing.Color.Lime
        Me.lblbien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblbien.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblbien.Location = New System.Drawing.Point(25, 74)
        Me.lblbien.Name = "lblbien"
        Me.lblbien.Size = New System.Drawing.Size(75, 29)
        Me.lblbien.TabIndex = 3
        Me.lblbien.Text = "Buenas"
        Me.lblbien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblbien.UseCompatibleTextRendering = True
        '
        'lblbienc
        '
        Me.lblbienc.BackColor = System.Drawing.Color.Transparent
        Me.lblbienc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblbienc.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblbienc.Location = New System.Drawing.Point(25, 118)
        Me.lblbienc.Name = "lblbienc"
        Me.lblbienc.Size = New System.Drawing.Size(75, 37)
        Me.lblbienc.TabIndex = 4
        Me.lblbienc.Text = "0"
        Me.lblbienc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblmal
        '
        Me.lblmal.BackColor = System.Drawing.Color.Red
        Me.lblmal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblmal.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmal.Location = New System.Drawing.Point(221, 74)
        Me.lblmal.Name = "lblmal"
        Me.lblmal.Size = New System.Drawing.Size(83, 29)
        Me.lblmal.TabIndex = 5
        Me.lblmal.Text = "Malas"
        Me.lblmal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblmalc
        '
        Me.lblmalc.BackColor = System.Drawing.Color.Transparent
        Me.lblmalc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblmalc.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmalc.Location = New System.Drawing.Point(221, 117)
        Me.lblmalc.Name = "lblmalc"
        Me.lblmalc.Size = New System.Drawing.Size(83, 38)
        Me.lblmalc.TabIndex = 6
        Me.lblmalc.Text = "0"
        Me.lblmalc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pctigual
        '
        Me.pctigual.BackColor = System.Drawing.Color.Transparent
        Me.pctigual.Image = Global.MathApp.My.Resources.Resources.Igual
        Me.pctigual.Location = New System.Drawing.Point(135, 68)
        Me.pctigual.Name = "pctigual"
        Me.pctigual.Size = New System.Drawing.Size(56, 35)
        Me.pctigual.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pctigual.TabIndex = 7
        Me.pctigual.TabStop = False
        '
        'txtresul
        '
        Me.txtresul.AcceptsReturn = True
        Me.txtresul.BackColor = System.Drawing.Color.Yellow
        Me.txtresul.Enabled = False
        Me.txtresul.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtresul.Location = New System.Drawing.Point(125, 118)
        Me.txtresul.Name = "txtresul"
        Me.txtresul.Size = New System.Drawing.Size(76, 24)
        Me.txtresul.TabIndex = 8
        Me.txtresul.Text = "0"
        Me.txtresul.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'pctresul
        '
        Me.pctresul.BackColor = System.Drawing.Color.Transparent
        Me.pctresul.Location = New System.Drawing.Point(47, 216)
        Me.pctresul.Name = "pctresul"
        Me.pctresul.Size = New System.Drawing.Size(246, 118)
        Me.pctresul.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pctresul.TabIndex = 9
        Me.pctresul.TabStop = False
        '
        'lblniv
        '
        Me.lblniv.BackColor = System.Drawing.Color.Transparent
        Me.lblniv.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblniv.Location = New System.Drawing.Point(28, 360)
        Me.lblniv.Name = "lblniv"
        Me.lblniv.Size = New System.Drawing.Size(86, 29)
        Me.lblniv.TabIndex = 10
        Me.lblniv.Text = "Nivel"
        Me.lblniv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblnivc
        '
        Me.lblnivc.BackColor = System.Drawing.Color.Transparent
        Me.lblnivc.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblnivc.Location = New System.Drawing.Point(119, 362)
        Me.lblnivc.Name = "lblnivc"
        Me.lblnivc.Size = New System.Drawing.Size(64, 37)
        Me.lblnivc.TabIndex = 11
        Me.lblnivc.Text = "1"
        Me.lblnivc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnsalir
        '
        Me.btnsalir.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnsalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir.Location = New System.Drawing.Point(202, 359)
        Me.btnsalir.Name = "btnsalir"
        Me.btnsalir.Size = New System.Drawing.Size(102, 40)
        Me.btnsalir.TabIndex = 12
        Me.btnsalir.Text = "&Salir"
        Me.btnsalir.UseVisualStyleBackColor = False
        '
        'btnplay
        '
        Me.btnplay.BackColor = System.Drawing.Color.OldLace
        Me.btnplay.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnplay.Location = New System.Drawing.Point(12, 158)
        Me.btnplay.Name = "btnplay"
        Me.btnplay.Size = New System.Drawing.Size(102, 40)
        Me.btnplay.TabIndex = 0
        Me.btnplay.Text = "Jugar"
        Me.btnplay.UseVisualStyleBackColor = False
        '
        'btnconf
        '
        Me.btnconf.BackColor = System.Drawing.Color.OldLace
        Me.btnconf.Enabled = False
        Me.btnconf.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnconf.Location = New System.Drawing.Point(202, 158)
        Me.btnconf.Name = "btnconf"
        Me.btnconf.Size = New System.Drawing.Size(102, 40)
        Me.btnconf.TabIndex = 14
        Me.btnconf.Text = "&Confirmar"
        Me.btnconf.UseVisualStyleBackColor = False
        '
        'tmrconf
        '
        Me.tmrconf.Interval = 5000
        '
        'Form1
        '
        Me.AcceptButton = Me.btnconf
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.MathApp.My.Resources.Resources.Fondo
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(332, 428)
        Me.Controls.Add(Me.btnconf)
        Me.Controls.Add(Me.btnplay)
        Me.Controls.Add(Me.btnsalir)
        Me.Controls.Add(Me.lblnivc)
        Me.Controls.Add(Me.lblniv)
        Me.Controls.Add(Me.pctresul)
        Me.Controls.Add(Me.txtresul)
        Me.Controls.Add(Me.pctigual)
        Me.Controls.Add(Me.lblmalc)
        Me.Controls.Add(Me.lblmal)
        Me.Controls.Add(Me.lblbienc)
        Me.Controls.Add(Me.lblbien)
        Me.Controls.Add(Me.lbln2)
        Me.Controls.Add(Me.pctmas)
        Me.Controls.Add(Me.lbln1)
        Me.DoubleBuffered = True
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.pctmas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pctigual, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pctresul, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbln1 As System.Windows.Forms.Label
    Friend WithEvents pctmas As System.Windows.Forms.PictureBox
    Friend WithEvents lbln2 As System.Windows.Forms.Label
    Friend WithEvents lblbien As System.Windows.Forms.Label
    Friend WithEvents lblbienc As System.Windows.Forms.Label
    Friend WithEvents lblmal As System.Windows.Forms.Label
    Friend WithEvents lblmalc As System.Windows.Forms.Label
    Friend WithEvents pctigual As System.Windows.Forms.PictureBox
    Friend WithEvents txtresul As System.Windows.Forms.TextBox
    Friend WithEvents pctresul As System.Windows.Forms.PictureBox
    Friend WithEvents lblniv As System.Windows.Forms.Label
    Friend WithEvents lblnivc As System.Windows.Forms.Label
    Friend WithEvents btnsalir As System.Windows.Forms.Button
    Friend WithEvents btnplay As System.Windows.Forms.Button
    Friend WithEvents btnconf As System.Windows.Forms.Button
    Friend WithEvents tmrconf As System.Windows.Forms.Timer

End Class
