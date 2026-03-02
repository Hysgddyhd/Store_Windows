<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_insert_product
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
        Me.txt_picture = New System.Windows.Forms.TextBox()
        Me.btn_path = New System.Windows.Forms.Button()
        Me.grd_update = New System.Windows.Forms.DataGridView()
        Me.btn_insert = New System.Windows.Forms.Button()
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
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        CType(Me.grd_update, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txt_picture
        '
        Me.txt_picture.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_picture.Location = New System.Drawing.Point(-3, 719)
        Me.txt_picture.Name = "txt_picture"
        Me.txt_picture.ReadOnly = True
        Me.txt_picture.Size = New System.Drawing.Size(1141, 39)
        Me.txt_picture.TabIndex = 55
        '
        'btn_path
        '
        Me.btn_path.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_path.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.btn_path.Location = New System.Drawing.Point(744, 600)
        Me.btn_path.Name = "btn_path"
        Me.btn_path.Size = New System.Drawing.Size(87, 45)
        Me.btn_path.TabIndex = 53
        Me.btn_path.Text = "Path"
        Me.btn_path.UseVisualStyleBackColor = True
        '
        'grd_update
        '
        Me.grd_update.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_update.Location = New System.Drawing.Point(-3, 106)
        Me.grd_update.Name = "grd_update"
        Me.grd_update.ReadOnly = True
        Me.grd_update.RowHeadersWidth = 62
        Me.grd_update.RowTemplate.Height = 28
        Me.grd_update.Size = New System.Drawing.Size(1141, 260)
        Me.grd_update.TabIndex = 52
        '
        'btn_insert
        '
        Me.btn_insert.BackColor = System.Drawing.Color.Khaki
        Me.btn_insert.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_insert.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btn_insert.Location = New System.Drawing.Point(431, 668)
        Me.btn_insert.Name = "btn_insert"
        Me.btn_insert.Size = New System.Drawing.Size(139, 45)
        Me.btn_insert.TabIndex = 51
        Me.btn_insert.Text = "Insert"
        Me.btn_insert.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.LightGray
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(628, 406)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(128, 29)
        Me.Label6.TabIndex = 50
        Me.Label6.Text = "Dimension"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.LightGray
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(287, 550)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(159, 29)
        Me.Label5.TabIndex = 49
        Me.Label5.Text = "Weight(gram)"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.LightGray
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(315, 406)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 29)
        Me.Label4.TabIndex = 48
        Me.Label4.Text = "Material"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.LightGray
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(44, 550)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 29)
        Me.Label3.TabIndex = 47
        Me.Label3.Text = "Price(RM)"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(75, 406)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 29)
        Me.Label2.TabIndex = 46
        Me.Label2.Text = "Name"
        '
        'tname
        '
        Me.tname.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tname.Location = New System.Drawing.Point(13, 470)
        Me.tname.Name = "tname"
        Me.tname.Size = New System.Drawing.Size(174, 51)
        Me.tname.TabIndex = 45
        Me.tname.Text = ""
        '
        'tmaterial
        '
        Me.tmaterial.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tmaterial.Location = New System.Drawing.Point(281, 448)
        Me.tmaterial.Name = "tmaterial"
        Me.tmaterial.Size = New System.Drawing.Size(174, 73)
        Me.tmaterial.TabIndex = 44
        Me.tmaterial.Text = ""
        '
        'tdimensions
        '
        Me.tdimensions.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tdimensions.Location = New System.Drawing.Point(601, 448)
        Me.tdimensions.Name = "tdimensions"
        Me.tdimensions.Size = New System.Drawing.Size(174, 103)
        Me.tdimensions.TabIndex = 43
        Me.tdimensions.Text = ""
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Button1.Location = New System.Drawing.Point(-3, 44)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(99, 36)
        Me.Button1.TabIndex = 42
        Me.Button1.Text = "return"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'tweight
        '
        Me.tweight.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tweight.Location = New System.Drawing.Point(281, 600)
        Me.tweight.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.tweight.Name = "tweight"
        Me.tweight.Size = New System.Drawing.Size(174, 39)
        Me.tweight.TabIndex = 41
        Me.tweight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'tprice
        '
        Me.tprice.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tprice.Location = New System.Drawing.Point(35, 600)
        Me.tprice.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.tprice.Name = "tprice"
        Me.tprice.Size = New System.Drawing.Size(174, 39)
        Me.tprice.TabIndex = 40
        Me.tprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'pic_products
        '
        Me.pic_products.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_products.Location = New System.Drawing.Point(837, 381)
        Me.pic_products.Name = "pic_products"
        Me.pic_products.Size = New System.Drawing.Size(301, 332)
        Me.pic_products.TabIndex = 39
        Me.pic_products.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(294, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(520, 46)
        Me.Label1.TabIndex = 38
        Me.Label1.Text = "Insert Products Database"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'frm_insert_product
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackgroundImage = Global.prj_AccentLampStore_a197547.My.Resources.Resources.gray
        Me.ClientSize = New System.Drawing.Size(1143, 824)
        Me.Controls.Add(Me.txt_picture)
        Me.Controls.Add(Me.btn_path)
        Me.Controls.Add(Me.grd_update)
        Me.Controls.Add(Me.btn_insert)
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
        Me.Name = "frm_insert_product"
        Me.Text = "frm_insert_product"
        CType(Me.grd_update, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txt_picture As TextBox
    Friend WithEvents btn_path As Button
    Friend WithEvents grd_update As DataGridView
    Friend WithEvents btn_insert As Button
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
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
End Class
