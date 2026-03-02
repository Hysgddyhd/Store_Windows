<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_upate_product
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.tname = New System.Windows.Forms.RichTextBox()
        Me.tmaterial = New System.Windows.Forms.RichTextBox()
        Me.tdimensions = New System.Windows.Forms.RichTextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.tweight = New System.Windows.Forms.TextBox()
        Me.tprice = New System.Windows.Forms.TextBox()
        Me.pic_products = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.grd_update = New System.Windows.Forms.DataGridView()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.btn_path = New System.Windows.Forms.Button()
        Me.btn_change = New System.Windows.Forms.Button()
        Me.txt_picture = New System.Windows.Forms.TextBox()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grd_update, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.LightGray
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(563, 428)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(128, 29)
        Me.Label6.TabIndex = 32
        Me.Label6.Text = "Dimension"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.LightGray
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(249, 563)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(159, 29)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Weight(gram)"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.LightGray
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(309, 406)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 29)
        Me.Label4.TabIndex = 30
        Me.Label4.Text = "Material"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.LightGray
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(43, 563)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 29)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "Price(RM)"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(59, 406)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 29)
        Me.Label2.TabIndex = 28
        Me.Label2.Text = "Name"
        '
        'tname
        '
        Me.tname.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tname.Location = New System.Drawing.Point(12, 460)
        Me.tname.Name = "tname"
        Me.tname.Size = New System.Drawing.Size(174, 73)
        Me.tname.TabIndex = 27
        Me.tname.Text = ""
        '
        'tmaterial
        '
        Me.tmaterial.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tmaterial.Location = New System.Drawing.Point(271, 460)
        Me.tmaterial.Name = "tmaterial"
        Me.tmaterial.Size = New System.Drawing.Size(174, 73)
        Me.tmaterial.TabIndex = 26
        Me.tmaterial.Text = ""
        '
        'tdimensions
        '
        Me.tdimensions.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tdimensions.Location = New System.Drawing.Point(540, 460)
        Me.tdimensions.Name = "tdimensions"
        Me.tdimensions.Size = New System.Drawing.Size(174, 103)
        Me.tdimensions.TabIndex = 25
        Me.tdimensions.Text = ""
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Button1.Location = New System.Drawing.Point(-4, 34)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(99, 36)
        Me.Button1.TabIndex = 24
        Me.Button1.Text = "return"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'tweight
        '
        Me.tweight.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tweight.Location = New System.Drawing.Point(271, 608)
        Me.tweight.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.tweight.Name = "tweight"
        Me.tweight.Size = New System.Drawing.Size(174, 39)
        Me.tweight.TabIndex = 22
        Me.tweight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'tprice
        '
        Me.tprice.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tprice.Location = New System.Drawing.Point(12, 612)
        Me.tprice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.tprice.Name = "tprice"
        Me.tprice.Size = New System.Drawing.Size(174, 39)
        Me.tprice.TabIndex = 21
        Me.tprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'pic_products
        '
        Me.pic_products.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_products.Location = New System.Drawing.Point(806, 362)
        Me.pic_products.Name = "pic_products"
        Me.pic_products.Size = New System.Drawing.Size(310, 388)
        Me.pic_products.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_products.TabIndex = 20
        Me.pic_products.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(272, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(547, 46)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "Update Products Database"
        '
        'btn_update
        '
        Me.btn_update.BackColor = System.Drawing.Color.Khaki
        Me.btn_update.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_update.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btn_update.Location = New System.Drawing.Point(413, 674)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Size = New System.Drawing.Size(139, 45)
        Me.btn_update.TabIndex = 33
        Me.btn_update.Text = "Update"
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'grd_update
        '
        Me.grd_update.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_update.Location = New System.Drawing.Point(-4, 96)
        Me.grd_update.Name = "grd_update"
        Me.grd_update.RowHeadersWidth = 62
        Me.grd_update.RowTemplate.Height = 28
        Me.grd_update.Size = New System.Drawing.Size(1120, 260)
        Me.grd_update.TabIndex = 34
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'btn_path
        '
        Me.btn_path.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_path.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.btn_path.Location = New System.Drawing.Point(680, 590)
        Me.btn_path.Name = "btn_path"
        Me.btn_path.Size = New System.Drawing.Size(87, 45)
        Me.btn_path.TabIndex = 35
        Me.btn_path.Text = "Path"
        Me.btn_path.UseVisualStyleBackColor = True
        '
        'btn_change
        '
        Me.btn_change.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_change.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.btn_change.Location = New System.Drawing.Point(609, 641)
        Me.btn_change.Name = "btn_change"
        Me.btn_change.Size = New System.Drawing.Size(191, 38)
        Me.btn_change.TabIndex = 36
        Me.btn_change.Text = "Change Picture"
        Me.btn_change.UseVisualStyleBackColor = True
        '
        'txt_picture
        '
        Me.txt_picture.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_picture.Location = New System.Drawing.Point(-4, 756)
        Me.txt_picture.Name = "txt_picture"
        Me.txt_picture.Size = New System.Drawing.Size(1120, 39)
        Me.txt_picture.TabIndex = 37
        '
        'frm_upate_product
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackgroundImage = Global.prj_AccentLampStore_a197547.My.Resources.Resources.gray
        Me.ClientSize = New System.Drawing.Size(1116, 825)
        Me.Controls.Add(Me.txt_picture)
        Me.Controls.Add(Me.btn_change)
        Me.Controls.Add(Me.btn_path)
        Me.Controls.Add(Me.grd_update)
        Me.Controls.Add(Me.btn_update)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.tname)
        Me.Controls.Add(Me.tmaterial)
        Me.Controls.Add(Me.tdimensions)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.tweight)
        Me.Controls.Add(Me.tprice)
        Me.Controls.Add(Me.pic_products)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frm_upate_product"
        Me.Text = "frm_upate_product"
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grd_update, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents tname As RichTextBox
    Friend WithEvents tmaterial As RichTextBox
    Friend WithEvents tdimensions As RichTextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents tweight As TextBox
    Friend WithEvents tprice As TextBox
    Friend WithEvents pic_products As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_update As Button
    Friend WithEvents grd_update As DataGridView
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents btn_path As Button
    Friend WithEvents btn_change As Button
    Friend WithEvents txt_picture As TextBox
End Class
