<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_mainmenu_a197547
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_product = New System.Windows.Forms.Button()
        Me.btn_staff = New System.Windows.Forms.Button()
        Me.btn_record = New System.Windows.Forms.Button()
        Me.btn_customer = New System.Windows.Forms.Button()
        Me.btn_editor = New System.Windows.Forms.Button()
        Me.btn_order = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Narrow", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.SteelBlue
        Me.Label1.Location = New System.Drawing.Point(169, 76)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(440, 40)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Welcome to Accent Lamp Store"
        '
        'btn_product
        '
        Me.btn_product.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_product.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_product.Location = New System.Drawing.Point(157, 354)
        Me.btn_product.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btn_product.Name = "btn_product"
        Me.btn_product.Size = New System.Drawing.Size(135, 33)
        Me.btn_product.TabIndex = 2
        Me.btn_product.Text = "PRODUCT"
        Me.btn_product.UseVisualStyleBackColor = True
        '
        'btn_staff
        '
        Me.btn_staff.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_staff.ForeColor = System.Drawing.SystemColors.InfoText
        Me.btn_staff.Location = New System.Drawing.Point(460, 354)
        Me.btn_staff.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btn_staff.Name = "btn_staff"
        Me.btn_staff.Size = New System.Drawing.Size(123, 32)
        Me.btn_staff.TabIndex = 3
        Me.btn_staff.Text = "STAFF"
        Me.btn_staff.UseVisualStyleBackColor = True
        '
        'btn_record
        '
        Me.btn_record.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_record.Location = New System.Drawing.Point(157, 431)
        Me.btn_record.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btn_record.Name = "btn_record"
        Me.btn_record.Size = New System.Drawing.Size(122, 30)
        Me.btn_record.TabIndex = 5
        Me.btn_record.Text = "ORDER"
        Me.btn_record.UseVisualStyleBackColor = True
        '
        'btn_customer
        '
        Me.btn_customer.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_customer.Location = New System.Drawing.Point(449, 426)
        Me.btn_customer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btn_customer.Name = "btn_customer"
        Me.btn_customer.Size = New System.Drawing.Size(148, 35)
        Me.btn_customer.TabIndex = 6
        Me.btn_customer.Text = "CUSTOMER"
        Me.btn_customer.UseVisualStyleBackColor = True
        '
        'btn_editor
        '
        Me.btn_editor.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_editor.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btn_editor.Location = New System.Drawing.Point(27, 580)
        Me.btn_editor.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btn_editor.Name = "btn_editor"
        Me.btn_editor.Size = New System.Drawing.Size(140, 33)
        Me.btn_editor.TabIndex = 7
        Me.btn_editor.Text = "Edit Table"
        Me.btn_editor.UseVisualStyleBackColor = True
        '
        'btn_order
        '
        Me.btn_order.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_order.ForeColor = System.Drawing.Color.Blue
        Me.btn_order.Location = New System.Drawing.Point(550, 580)
        Me.btn_order.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btn_order.Name = "btn_order"
        Me.btn_order.Size = New System.Drawing.Size(133, 37)
        Me.btn_order.TabIndex = 8
        Me.btn_order.Text = "Make Order"
        Me.btn_order.UseVisualStyleBackColor = True
        '
        'frm_mainmenu_a197547
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackgroundImage = Global.prj_AccentLampStore_a197547.My.Resources.Resources.main_menu
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(724, 689)
        Me.Controls.Add(Me.btn_order)
        Me.Controls.Add(Me.btn_editor)
        Me.Controls.Add(Me.btn_customer)
        Me.Controls.Add(Me.btn_record)
        Me.Controls.Add(Me.btn_staff)
        Me.Controls.Add(Me.btn_product)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frm_mainmenu_a197547"
        Me.Text = "Main Menu"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btn_product As Button
    Friend WithEvents btn_staff As Button
    Friend WithEvents btn_record As Button
    Friend WithEvents btn_customer As Button
    Friend WithEvents btn_editor As Button
    Friend WithEvents btn_order As Button
End Class
