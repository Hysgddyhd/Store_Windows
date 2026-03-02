Public Class frm_insert_customer
    Dim stext As String
    Public Sub New(ByVal subject As String)
        InitializeComponent()
        stext = subject
    End Sub

    Private Sub frm_insert_customer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        title.Text = "Insert " & stext & " Table"
        id.Text = generate_matric()
        If stext = "Staff" Then
            Label4.Text = "Gender"
            Label1.Text = "Phone Number"
        End If
    End Sub
    Private Sub refresh_grid()
        Dim myconnection As String = "select * from tbl_" & stext & "_a197547 order by " & stext & "_id"

        grd_insert.DataSource = run_sql_query(myconnection)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            run_sql_command("insert into tbl_" & stext & "_a197547 values
( '" & id.Text & "','" & txt_name.Text & "','" & number.Text & "','" & txt_location.Text & "')")
            refresh_grid()
            clear_field()
            MsgBox("success!")
        Catch ex As Exception
            Beep()
            MsgBox("There is an error :" & vbCrLf & vbCrLf & ex.Message)
            refresh_grid()
        End Try

    End Sub
    Private Sub grd_insert_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles grd_insert.CellMouseClick
        refresh_grid()
    End Sub
    Private Sub clear_field()
        id.Text = ""
        txt_name.Text = ""
        number.Text = ""
        txt_location.Text = ""
    End Sub
    Private Function generate_matric() As String
        Dim lastmatric As String = run_sql_query("SELECT MAX(" & stext & "_id) AS LASTMATRIC FROM TBL_" & stext & "_a197547").Rows(0).Item("LASTMATRIC")
        Dim newmatric As String

        If stext = "Customer" Then
            newmatric = "C0" & Mid(lastmatric, 2) + 1

        Else
            newmatric = "S0" & Mid(lastmatric, 2) + 1

        End If
        MsgBox("New ID: " & newmatric)
        Return newmatric
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        editors.Show()
        Me.Hide()

    End Sub

    Private Sub frm_insert_customer_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub



End Class