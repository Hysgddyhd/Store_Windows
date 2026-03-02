<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_delete
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.grd_delete = New System.Windows.Forms.DataGridView()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.title = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        CType(Me.grd_delete, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grd_delete
        '
        Me.grd_delete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_delete.Location = New System.Drawing.Point(3, 121)
        Me.grd_delete.Name = "grd_delete"
        Me.grd_delete.RowHeadersWidth = 62
        Me.grd_delete.RowTemplate.Height = 28
        Me.grd_delete.Size = New System.Drawing.Size(1013, 330)
        Me.grd_delete.TabIndex = 36
        '
        'Button4
        '
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.DarkGreen
        Me.Button4.Location = New System.Drawing.Point(432, 492)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(132, 40)
        Me.Button4.TabIndex = 34
        Me.Button4.Text = "DELETE"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'title
        '
        Me.title.AutoSize = True
        Me.title.Font = New System.Drawing.Font("Arial Narrow", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.title.Location = New System.Drawing.Point(289, 9)
        Me.title.Name = "title"
        Me.title.Size = New System.Drawing.Size(230, 57)
        Me.title.TabIndex = 26
        Me.title.Text = "delete table"
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Button3.Location = New System.Drawing.Point(3, 60)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(104, 42)
        Me.Button3.TabIndex = 37
        Me.Button3.Text = "Return"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'frm_delete
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.prj_AccentLampStore_a197547.My.Resources.Resources.delete1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1018, 557)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.grd_delete)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.title)
        Me.DoubleBuffered = True
        Me.Name = "frm_delete"
        CType(Me.grd_delete, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents grd_delete As DataGridView
    Friend WithEvents Button4 As Button
    Friend WithEvents title As Label
    Friend WithEvents Button3 As Button
End Class
