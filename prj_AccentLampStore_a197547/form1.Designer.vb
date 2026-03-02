<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class form1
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
        Me.pic_products = New System.Windows.Forms.PictureBox()
        Me.tprice = New System.Windows.Forms.TextBox()
        Me.tweight = New System.Windows.Forms.TextBox()
        Me.tdimensions = New System.Windows.Forms.RichTextBox()
        Me.tmaterial = New System.Windows.Forms.RichTextBox()
        Me.tname = New System.Windows.Forms.RichTextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pic_products
        '
        Me.pic_products.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_products.Location = New System.Drawing.Point(339, 24)
        Me.pic_products.Name = "pic_products"
        Me.pic_products.Size = New System.Drawing.Size(489, 604)
        Me.pic_products.TabIndex = 3
        Me.pic_products.TabStop = False
        '
        'tprice
        '
        Me.tprice.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tprice.Location = New System.Drawing.Point(46, 183)
        Me.tprice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.tprice.Name = "tprice"
        Me.tprice.ReadOnly = True
        Me.tprice.Size = New System.Drawing.Size(174, 39)
        Me.tprice.TabIndex = 6
        Me.tprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'tweight
        '
        Me.tweight.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tweight.Location = New System.Drawing.Point(46, 422)
        Me.tweight.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.tweight.Name = "tweight"
        Me.tweight.ReadOnly = True
        Me.tweight.Size = New System.Drawing.Size(174, 39)
        Me.tweight.TabIndex = 8
        Me.tweight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'tdimensions
        '
        Me.tdimensions.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tdimensions.Location = New System.Drawing.Point(46, 509)
        Me.tdimensions.Name = "tdimensions"
        Me.tdimensions.Size = New System.Drawing.Size(174, 103)
        Me.tdimensions.TabIndex = 11
        Me.tdimensions.Text = ""
        '
        'tmaterial
        '
        Me.tmaterial.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tmaterial.Location = New System.Drawing.Point(46, 286)
        Me.tmaterial.Name = "tmaterial"
        Me.tmaterial.Size = New System.Drawing.Size(174, 73)
        Me.tmaterial.TabIndex = 12
        Me.tmaterial.Text = ""
        '
        'tname
        '
        Me.tname.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tname.Location = New System.Drawing.Point(46, 63)
        Me.tname.Name = "tname"
        Me.tname.Size = New System.Drawing.Size(174, 73)
        Me.tname.TabIndex = 13
        Me.tname.Text = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(93, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 29)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.LightGray
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(102, 149)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(69, 29)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Price"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.LightGray
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(83, 242)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 29)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "Material"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.LightGray
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(83, 378)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(88, 29)
        Me.Label5.TabIndex = 17
        Me.Label5.Text = "Weight"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.LightGray
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(69, 477)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(128, 29)
        Me.Label6.TabIndex = 18
        Me.Label6.Text = "Dimension"
        '
        'form1
        '
        Me.AllowDrop = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.BackgroundImage = Global.prj_AccentLampStore_a197547.My.Resources.Resources.gray
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(830, 631)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.tname)
        Me.Controls.Add(Me.tmaterial)
        Me.Controls.Add(Me.tdimensions)
        Me.Controls.Add(Me.tweight)
        Me.Controls.Add(Me.tprice)
        Me.Controls.Add(Me.pic_products)
        Me.Name = "form1"
        Me.Text = "frm_products"
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pic_products As PictureBox
    Friend WithEvents tprice As TextBox
    Friend WithEvents tweight As TextBox
    Friend WithEvents tdimensions As RichTextBox
    Friend WithEvents tmaterial As RichTextBox
    Friend WithEvents tname As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
End Class
