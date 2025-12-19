<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class gestion_de_stock
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.btn_ajout = New System.Windows.Forms.Button()
        Me.btn_calc = New System.Windows.Forms.Button()
        Me.btn_annuler = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Txt_q = New System.Windows.Forms.TextBox()
        Me.Txt_p = New System.Windows.Forms.TextBox()
        Me.Txt_d = New System.Windows.Forms.TextBox()
        Me.Txt_c = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_ajout
        '
        Me.btn_ajout.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btn_ajout.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ajout.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_ajout.Location = New System.Drawing.Point(563, 108)
        Me.btn_ajout.Name = "btn_ajout"
        Me.btn_ajout.Size = New System.Drawing.Size(164, 38)
        Me.btn_ajout.TabIndex = 0
        Me.btn_ajout.Text = "Ajouter"
        Me.btn_ajout.UseVisualStyleBackColor = False
        '
        'btn_calc
        '
        Me.btn_calc.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btn_calc.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_calc.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_calc.Location = New System.Drawing.Point(563, 189)
        Me.btn_calc.Name = "btn_calc"
        Me.btn_calc.Size = New System.Drawing.Size(164, 42)
        Me.btn_calc.TabIndex = 1
        Me.btn_calc.Text = "Calculer le totale"
        Me.btn_calc.UseVisualStyleBackColor = False
        '
        'btn_annuler
        '
        Me.btn_annuler.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btn_annuler.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_annuler.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_annuler.Location = New System.Drawing.Point(563, 298)
        Me.btn_annuler.Name = "btn_annuler"
        Me.btn_annuler.Size = New System.Drawing.Size(164, 35)
        Me.btn_annuler.TabIndex = 2
        Me.btn_annuler.Text = "Annuler"
        Me.btn_annuler.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft YaHei", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(68, 189)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(106, 22)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "designation"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft YaHei", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(68, 255)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 22)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "prix"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft YaHei", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(68, 312)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 22)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Quantité"
        '
        'Txt_q
        '
        Me.Txt_q.Location = New System.Drawing.Point(267, 313)
        Me.Txt_q.Name = "Txt_q"
        Me.Txt_q.Size = New System.Drawing.Size(201, 20)
        Me.Txt_q.TabIndex = 8
        '
        'Txt_p
        '
        Me.Txt_p.Location = New System.Drawing.Point(267, 253)
        Me.Txt_p.Name = "Txt_p"
        Me.Txt_p.Size = New System.Drawing.Size(201, 20)
        Me.Txt_p.TabIndex = 9
        '
        'Txt_d
        '
        Me.Txt_d.Location = New System.Drawing.Point(267, 183)
        Me.Txt_d.Name = "Txt_d"
        Me.Txt_d.Size = New System.Drawing.Size(201, 20)
        Me.Txt_d.TabIndex = 10
        '
        'Txt_c
        '
        Me.Txt_c.Location = New System.Drawing.Point(267, 119)
        Me.Txt_c.Name = "Txt_c"
        Me.Txt_c.Size = New System.Drawing.Size(201, 20)
        Me.Txt_c.TabIndex = 11
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(68, 116)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(49, 22)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "code"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft YaHei", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(261, 33)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(253, 36)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "Ajouter un article"
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'gestion_de_stock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Txt_c)
        Me.Controls.Add(Me.Txt_d)
        Me.Controls.Add(Me.Txt_p)
        Me.Controls.Add(Me.Txt_q)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_annuler)
        Me.Controls.Add(Me.btn_calc)
        Me.Controls.Add(Me.btn_ajout)
        Me.Name = "gestion_de_stock"
        Me.Text = "Form1"
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_ajout As Button
    Friend WithEvents btn_calc As Button
    Friend WithEvents btn_annuler As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Txt_q As TextBox
    Friend WithEvents Txt_p As TextBox
    Friend WithEvents Txt_d As TextBox
    Friend WithEvents Txt_c As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
