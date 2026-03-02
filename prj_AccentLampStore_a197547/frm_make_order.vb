Public Class frm_make_order
    Dim last_index = generate_matric()
    Dim blndone As Boolean = False
    Private Sub frm__make_order_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Add item to " & last_index
        '  MsgBox("Order ID: " & last_index)

        refresh_grid()
    End Sub



    Dim i = 0

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If NumericUpDown1.Value = "0" Then
            MsgBox("quantity can't be null")
            Exit Sub
        End If

        ' excute_insert()

        Try
            Dim mysql As String = " select fld_price from tbl_product_a197547 
where product_id ='" & ListBox1.Text & "'"
            Dim price As Integer = run_sql_query(mysql).Rows(0)(0)
            grd_order(0, i).Value = last_index
            grd_order(1, i).Value = ListBox1.Text
            grd_order(2, i).Value = price

            grd_order(3, i).Value = NumericUpDown1.Value
            ' grd_order(4, i).Value = ListBox2.Text
            ' grd_order(5, i).Value = ListBox3.Text
            grd_order.Rows.Insert(grd_order.RowCount - 1)
            i = grd_order.RowCount - 2



            '  ListBox2.Enabled = False
            ' ListBox3.Enabled = False
            NumericUpDown1.Value = "0"
        Catch ex As Exception
            MsgBox(vbCrLf & vbCrLf & ex.Message)
            Exit Sub
        End Try



        Try
            TextBox4.Text = calcuate() & " RM"
        Catch ex As Exception
            MsgBox("calculate faliure: " & vbCrLf & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Function generate_matric() As String

        Dim lastmatric As String = run_sql_query("SELECT MAX(fld_order_ID) AS LASTMATRIC FROM TBL_order_a197547").Rows(0).Item("LASTMATRIC")
            '  Dim newmatric As String = "O" & Mid(lastmatric, 2) + 1
            Return lastmatric


    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim mytransaction As OleDb.OleDbTransaction
        myconnection2.Open()
        mytransaction = myconnection2.BeginTransaction

        Try



            For i As Integer = 0 To grd_order.RowCount - 3
                Dim product_id As String = grd_order(1, i).Value
                Dim quantity As Integer = grd_order(3, i).Value

                Dim mysql1 As String = "INSERT INTO TBL_order_item VALUES
('" & last_index & "', '" & product_id & "', '" & quantity & "')"
                Dim mywriter As New OleDb.OleDbCommand(mysql1, myconnection2, mytransaction)
                mywriter.ExecuteNonQuery()
                ' run_sql_query(mysql1)
            Next
            mytransaction.Commit()
            myconnection2.Close()

            Beep()
            MsgBox("Transaction successful!, go to next Form")
            show_recipt()
        Catch ex As Exception
            Beep()
            MsgBox("Problem with transaction in Line " & i & " :" & vbCrLf & vbCrLf & ex.Message)
            mytransaction.Rollback()
            myconnection2.Close()

        End Try
    End Sub

    Private Sub show_recipt()
        Dim frm2 As New frm_recipt()
        frm2.Show()
        Me.Hide()

    End Sub

    Private Function calcuate()
        Dim total As Integer = 0
        Dim price, quantity As Integer
        Dim mytransaction As OleDb.OleDbTransaction
        myconnection2.Open()
        mytransaction = myconnection2.BeginTransaction
        Try
            For i As Integer = 0 To grd_order.RowCount - 2

                price = grd_order(2, i).Value
                quantity = grd_order(3, i).Value

                total += price * quantity
                '   If price=noth
            Next
            mytransaction.Commit()
            myconnection2.Close()

            ' Beep()
            '   MsgBox("calculate successful!")
        Catch ex As Exception
            Beep()
            MsgBox("Problem with calculate:" & vbCrLf & vbCrLf & ex.Message)
            mytransaction.Rollback()
            myconnection2.Close()

        End Try
        Return total
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim index As String = ListBox1.Text
        Dim frm As New form1(index)
        frm.Show()
    End Sub

    Private Sub refresh_grid()
        Dim mysql As String = "select product_id from tbl_product_a197547 order by product_id"
        ListBox1.DataSource = run_sql_query(mysql)
        ListBox1.DisplayMember = "product_id"

        grd_order.ColumnCount = 4
        grd_order.Columns(0).HeaderText = "Order Id"
        grd_order.Columns(1).HeaderText = "Product ID"
        grd_order.Columns(2).HeaderText = "Price"
        grd_order.Columns(3).HeaderText = "Quantity"
        ' grd_order.Columns(4).HeaderText = "Customer ID"
        ' grd_order.Columns(5).HeaderText = "Staff ID"
        grd_order.Rows.Insert(grd_order.RowCount - 1)
    End Sub

    Private Sub excute_insert()
        If blndone = True Then Exit Sub

        blndone = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Application.Restart()
    End Sub
End Class