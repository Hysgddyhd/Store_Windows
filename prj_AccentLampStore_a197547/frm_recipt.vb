Public Class frm_recipt
    Dim orderid As String = generate_matric()

    Private Sub frm_recipt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Recipt of " & orderid
        refresh_customer()
        refresh_grid()
    End Sub

    Private Sub frm_recipt_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub
    Private Function generate_matric() As String
        Dim lastmatric As String = run_sql_query("SELECT MAX(fld_order_ID) AS LASTMATRIC FROM TBL_order_a197547").Rows(0).Item("LASTMATRIC")
        Dim newmatric As String = "O" & Mid(lastmatric, 2) + 1
        Return lastmatric
    End Function

    Private Sub refresh_customer()
        Try
            Dim mysql As String = "SELECT tbl_order_a197547.fld_order_id  ,tbl_order_a197547.fld_customer_id, tbl_customer_a197547.fld_name,
tbl_customer_a197547.fld_location, tbl_customer_a197547.fld_phonenumber,tbl_order_a197547.fld_create_date 
FROM tbl_customer_a197547, tbl_order_a197547
WHERE tbl_order_a197547.fld_customer_id=tbl_customer_a197547.customer_id 
AND tbl_order_a197547.fld_order_id='" & orderid & "'"
            Dim mydatabase As DataTable = run_sql_query(mysql)
            txt_orderid.Text = "ID: " & mydatabase.Rows(0)(0)
            txt_name.Text = "Name: " & mydatabase.Rows(0)(2)
            txt_location.Text = "Location: "&mydatabase.Rows(0)(3)
            txt_phone.Text = "Phone: " & mydatabase.Rows(0)(4)
            txt_date.Text = "Date: " & mydatabase.Rows(0)(5)
            Beep()
        Catch ex As Exception
            MsgBox("refresh_customer" & vbCrLf & vbCrLf & ex.Message)
        End Try


    End Sub

    Private Sub refresh_grid()
        Dim mysql As String = " select tbl_order_item.product_id,tbl_product_a197547.fld_product_name,tbl_product_a197547.fld_price ,tbl_order_item.quantity
from tbl_order_item,tbl_product_a197547 where tbl_order_item.order_id ='" & orderid & "' 
and tbl_order_item.product_id=tbl_product_a197547.product_id"
        grd_order.DataSource = run_sql_query(mysql)
        TextBox4.Text = calcuate() & " RM"
        TextBox2.Text = cal_quantity() & " items"
    End Sub

    Private Function calcuate()
        Dim total As Integer = 0
        Dim price, quantity As Integer
        Dim mytransaction As OleDb.OleDbTransaction
        myconnection2.Open()
        mytransaction = myconnection2.BeginTransaction
        Try
            For i As Integer = 0 To grd_order.RowCount - 1

                price = grd_order(2, i).Value
                quantity = grd_order(3, i).Value

                total += price * quantity
            Next
            mytransaction.Commit()
            myconnection2.Close()

            '  Beep()
            '  MsgBox("calculate successful!")
        Catch ex As Exception
            Beep()
            MsgBox("Problem with calculate:" & vbCrLf & vbCrLf & ex.Message)
            mytransaction.Rollback()
            myconnection2.Close()

        End Try
        Return total
    End Function

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        orderid = TextBox1.Text
        refresh_grid()
    End Sub

    Private Function cal_quantity()
        Dim total As Integer = 0
        Dim quantity As Integer
        Dim mytransaction As OleDb.OleDbTransaction
        myconnection2.Open()
        mytransaction = myconnection2.BeginTransaction
        Try
            For i As Integer = 0 To grd_order.RowCount - 1


                quantity = grd_order(3, i).Value

                total += quantity
            Next
            mytransaction.Commit()
            myconnection2.Close()

            '  Beep()
            '  MsgBox("calculate successful!")
        Catch ex As Exception
            Beep()
            MsgBox("Problem with calculate quantity:" & vbCrLf & vbCrLf & ex.Message)
            mytransaction.Rollback()
            myconnection2.Close()

        End Try
        Return total
    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Application.Restart()
    End Sub
End Class