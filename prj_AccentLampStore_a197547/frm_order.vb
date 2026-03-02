Public Class frm_order
    Private Sub frm_order_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim MYSQL As String = " SELECT * FROM TBL_ORDER_A197547 order by fld_ORDER_ID"
        DataGridView1.DataSource = run_sql_query(MYSQL)

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        frm_mainmenu_a197547.Show()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frm_order_item.Show()
        Me.Close()
    End Sub

    Private Sub frm_order_Closed(sender As Object, e As EventArgs) Handles Me.Closed
    End Sub
End Class