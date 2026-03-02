Public Class staff
    Private Sub staff_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim mysql = " select * from tbl_staff_a197547 order by staff_id"
        DataGridView1.DataSource = run_sql_query(mysql)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        frm_mainmenu_a197547.Show()
    End Sub

    Private Sub staff_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub
End Class