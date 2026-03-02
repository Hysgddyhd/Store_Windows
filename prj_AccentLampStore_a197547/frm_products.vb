Public Class frm_products
    Dim current_code As Integer
    Private Sub frm_products_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Dim mysql As String = "SELECT PRODUCT_ID FROM TBL_PRODUCT_A197547 order by product_id"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        lst_id.DataSource = mydatatable
        lst_id.DisplayMember = "PRODUCT_ID"
        refresh_picture(lst_id.Text)
    End Sub

    'Dim ratio As SizeF
    Private Sub frm_products_Resize() Handles Me.Resize
        'ratio = New SizeF(  Me.Height / (2 * pic_product.Height), Me.Height / (2 * pic_product.Height))
        'pic_product.Scale(ratio)
        pic_product.Height = Me.Height / 2
        'pic_product.Dock = DockStyle.Right
    End Sub

    Private Sub refresh_picture(matric As String)
        Dim mysql As String = "SELECT * FROM TBL_PRODUCT_A197547 WHERE PRODUCT_ID='" & matric & "'"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        tname.Text = mydatatable.Rows(0).Item("FLD_PRODUCT_NAME")
        tprice.Text = mydatatable.Rows(0).Item("FLD_PRICE") & "RM"

        Try
            tmaterial.Text = mydatatable.Rows(0).Item("FLD_MATERIAL")
        Catch ex As Exception
            tmaterial.Text = "unknown"
        End Try

        Try
            tweight.Text = mydatatable.Rows(0).Item("FLD_WEIGHT")
            tweight.Text += " gram"
        Catch ex As Exception
            tweight.Text = "unknown"
        End Try

        tdimensions.Text = mydatatable.Rows(0).Item("FLD_DIMENSIONS")

        Try
            pic_product.BackgroundImage = Image.FromFile("pictures/" & matric & ".jpg")
        Catch ex As Exception
            pic_product.BackgroundImage = Image.FromFile("pictures/no_photo.jpg")
        End Try
    End Sub

    Private Sub lst_id_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles lst_id.MouseClick
        refresh_picture(lst_id.Text)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        frm_mainmenu_a197547.Show()

    End Sub

    Private Sub frm_products_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub

    Private Sub calculate()
        Dim total As Integer = 0
    End Sub
End Class