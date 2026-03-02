Public Class form1
    Dim current_code As Integer
    Dim order_id As String
    Public Sub New(ByVal index As String)
        InitializeComponent()
        Me.Text = index
        order_id = index
    End Sub
    Private Sub frm_products_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim mysql As String = "SELECT PRODUCT_ID FROM TBL_PRODUCT_A197547 order by product_id"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)


        refresh_picture(order_id)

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
            pic_products.BackgroundImage = Image.FromFile("pictures/" & matric & ".jpg")
        Catch ex As Exception
            pic_products.BackgroundImage = Image.FromFile("pictures/no_photo.jpg")
        End Try


    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Me.Hide()
        frm_mainmenu_a197547.Show()

    End Sub


    Private Sub calculate()
        Dim total As Integer = 0

    End Sub
End Class