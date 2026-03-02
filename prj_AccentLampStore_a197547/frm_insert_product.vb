Public Class frm_insert_product
    Dim new_id As String
    Dim defaultpicture As String = Application.StartupPath & "\pictures\no_photo.jpg"
    Dim picture As Boolean = False
    Private Sub frm_products_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        new_id = generate_matric()
        MsgBox("New ID: " & new_id)
        refresh_grid()
        refresh_picture()
    End Sub



    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        Try
            Dim mysql As String = " insert into tbl_product_a197547
              values('" & new_id & "',
    '" & tname.Text & "',
    '" & tprice.Text & "',
    '0' ,
    '" & tmaterial.Text & "',
    '0',
    '" & tdimensions.Text & "',
    '0',
    '0',
    '" & tweight.Text & "',
    '0') "

            run_sql_command(mysql)
            MsgBox("insert product: " & new_id & ",picture:" & picture & "")
            clear_form()


        Catch ex As Exception
            MsgBox("There is an error: " & vbCrLf & vbCrLf & ex.Message)
            Exit Sub
        End Try


        If txt_picture.Text = Nothing Then
            Exit Sub
        Else
            Try
                My.Computer.FileSystem.CopyFile(txt_picture.Text, "pictures\" & new_id & ".jpg")
                picture = False

            Catch ex As Exception
                MsgBox(":error: " & vbCrLf & vbCrLf & ex.Message)
            End Try
        End If
        txt_picture.Text = ""
        new_id = generate_matric()
        MsgBox("" & new_id & "")
        refresh_grid()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        editors.Show()

    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btn_path.Click
        Dim mydesktop As String = My.Computer.FileSystem.SpecialDirectories.Desktop
        OpenFileDialog1.InitialDirectory = mydesktop
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "JPG files (*.jpg)|*.jpg"
        OpenFileDialog1.ShowDialog()
        pic_products.BackgroundImage = Image.FromFile(OpenFileDialog1.FileName)
        txt_picture.Text = OpenFileDialog1.FileName
        Try

            pic_products.BackgroundImage = Image.FromFile(OpenFileDialog1.FileName)
            picture = True
        Catch ex As Exception
            Beep()
            MsgBox("error: " & vbCrLf & vbCrLf & ex.Message)
            Exit Sub
        End Try

    End Sub
    Private Sub refresh_grid()
        Dim mysql As String = "select * from tbl_product_a197547 order by product_id"
        grd_update.DataSource = run_sql_query(mysql)
        refresh_picture()
    End Sub

    Private Function generate_matric() As String
        Dim lastmatric As String = run_sql_query("SELECT MAX(PRODUCT_ID) AS LASTMATRIC FROM TBL_product_a197547").Rows(0).Item("LASTMATRIC")
        Dim newmatric As String = "P" & Mid(lastmatric, 2) + 1
        Return newmatric
    End Function

    Private Sub refresh_picture()
        Try
            pic_products.BackgroundImage = Image.FromFile("pictures/" & new_id & ".jpg")
        Catch ex As Exception
            pic_products.BackgroundImage = Image.FromFile("pictures/no_photo.jpg")
        End Try
    End Sub

    Private Sub clear_form()
        tdimensions.Text = ""
        tmaterial.Text = ""
        tname.Text = ""
        tprice.Text = ""
        tweight.Text = ""
    End Sub
    Private Sub grd_update_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles grd_update.CellMouseClick
        new_id = generate_matric()
        MsgBox("New ID: " & new_id)
    End Sub

End Class