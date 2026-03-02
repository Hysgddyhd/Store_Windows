Public Class frm_make_order1

    Dim max_index = generate_matric()
    Private Sub frm_make_order1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Create Order : " & max_index
        MsgBox("Order ID: " & max_index)
        Dim mysql2 As String = "select customer_id from tbl_customer_a197547 order by customer_id"
        ListBox2.DataSource = run_sql_query(mysql2)
        ListBox2.DisplayMember = "customer_id"
        Dim mysql3 As String = "select staff_id from tbl_staff_a197547 order by staff_id "
        ListBox3.DataSource = run_sql_query(mysql3)
        ListBox3.DisplayMember = "staff_id"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim mydate As Date = DateTimePicker1.Value
        Dim mysql As String = "insert into tbl_order_a197547 values 
('" & max_index & "','" & mydate & "','" & ListBox2.Text & "','" & ListBox3.Text & "','processing') "

        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)

        Try
            myreader.Fill(mydatatable)
            Beep()
            MsgBox("Create Order success, go to next form")
            frm_make_order.Show()
            Me.Close()

        Catch ex As Exception
            Beep()
            MsgBox("There is an error:" & vbCrLf & vbCrLf & ex.Message)
        End Try

    End Sub

    Private Function generate_matric() As String
        Dim lastmatric As String = run_sql_query("SELECT MAX(fld_order_ID) AS LASTMATRIC FROM TBL_order_a197547").Rows(0).Item("LASTMATRIC")
        Dim newmatric As String = "O" & Mid(lastmatric, 2) + 1
        Return newmatric


    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Application.Restart()
    End Sub
End Class