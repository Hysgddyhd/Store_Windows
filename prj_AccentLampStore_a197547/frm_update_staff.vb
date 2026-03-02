Public Class frm_update_staff
    Dim current_code As String
    Dim column As String
    Private Sub frm_update_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
    End Sub

    Private Sub grd_update_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles grd_update.CellMouseClick
        get_current_code()
        refresh_grid()
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim mysql As String = "update tbl_staff_a197547 set
fld_name='" & txt_name.Text & "',
fld_gender='" & gender.Text & "',
fld_phonenumber='" & number.Text & "'
where staff_id ='" & current_code & "'"
        run_sql_command(mysql)
        MsgBox("success!")
        clear_fields()
        refresh_grid()

    End Sub
    Private Sub get_current_code()
        Dim current_row As Integer = grd_update.CurrentRow.Index
        Try
            current_code = grd_update(0, current_row).Value
            id.Text = current_code
            txt_name.Text = grd_update(1, current_row).Value
            gender.Text = grd_update(2, current_row).Value
            number.Text = grd_update(3, current_row).Value
        Catch ex As Exception
            Exit Sub
        End Try
    End Sub

    Private Sub refresh_grid()
        Dim myconnection As String = "select * from tbl_staff_a197547 order by staff_id"
        grd_update.DataSource = run_sql_query(myconnection)
    End Sub

    Private Sub clear_fields()
        id.Text = ""
        txt_name.Text = ""
        gender.Text = ""
        number.Text = ""
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        editors.Show()
        Me.Hide()
    End Sub

    Private Sub frm_update_customer_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub

    Private Sub grd_update_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_update.CellContentClick

    End Sub
End Class