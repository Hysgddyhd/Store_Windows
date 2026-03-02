Public Class frm_order_item
    Dim order_id As String
    Private Sub frm_order_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim MYSQL As String = " SELECT * FROM TBL_ORDER_item order by ORDER_ID"
        DataGridView1.DataSource = run_sql_query(MYSQL)

    End Sub

    Private Sub DataGridView1_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        Dim index = DataGridView1.CurrentRow.Index
        order_id = DataGridView1(0, index).Value
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        frm_mainmenu_a197547.Show()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frm_order.Show()
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If order_id = Nothing Then
            Exit Sub
        End If
        Dim frm As New form2(order_id)
        frm.Show()
    End Sub


End Class