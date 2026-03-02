Public Class frm_customer


    Private Sub frm_customer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim mysql = " select * from tbl_customer_a197547 order by customer_id"
        DataGridView1.DataSource = run_sql_query(mysql)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        frm_mainmenu_a197547.Show()
    End Sub

    Private Sub frm_customer_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub
End Class