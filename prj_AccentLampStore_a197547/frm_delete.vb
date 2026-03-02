Public Class frm_delete
    Dim current_code As String
    Dim stext As String
    Dim current_index As Integer
    Public Sub New(ByVal subject As String)
        InitializeComponent()
        stext = subject
        Me.title.Text = "Delete " & stext & " Table"
    End Sub
    Private Sub frm_delete_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If stext = "Staff" Then
            ' grd_delete.AutoSizeColumnsMode = True
        ElseIf stext = "Customer" Then
            ' grd_delete.AutoSizeColumnsMode = True '
        End If
        refresh_grid()
    End Sub
    Private Sub grd_delete_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles grd_delete.CellMouseClick

        current_index = grd_delete.CurrentRow.Index
        Try
            current_code = grd_delete(0, current_index).Value
        Catch ex As Exception
            Exit Sub
        End Try

        'txt_id.Text = grd_delete（0, current_index).Value
        'txt_name.Text = grd_delete（1, current_index).Value
        'txt_phnum.Text = grd_delete（2, current_index).Value
    End Sub
    Private Sub refresh_grid()
        Dim myconnection As String = "select * from tbl_" & stext & "_a197547 order by " & stext & "_id"
        Dim db_delete As New BindingSource
        db_delete.DataSource = run_sql_query(myconnection)
        grd_delete.DataSource = db_delete
        Dim mysql As String = "select * from tbl_" & stext & "_a197547 where " & stext & "_id =' " & current_code & "'"
        If current_code = Nothing Then
            Exit Sub
        End If

        Try
            Dim db_select As New BindingSource
            db_select.DataSource = run_sql_query(mysql)
        Catch ex As Exception
            MsgBox("error")
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        run_sql_command("delete from tbl_" & stext & "_a197547 where " & stext & "_id  = '" & current_code & "' ")
        MsgBox("delete data: " & current_code & "")
        refresh_grid()
        If stext = "Product" Then
            If My.Computer.FileSystem.FileExists("pictures\" & current_code & ".jpg") Then
                My.Computer.FileSystem.DeleteFile("pictures\" & current_code & ".jpg")
            End If
        End If
    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        editors.Show()
        Me.Close()

    End Sub

    Private Sub grd_delete_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_delete.CellContentClick

    End Sub
End Class