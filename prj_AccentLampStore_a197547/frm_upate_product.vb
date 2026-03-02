Public Class frm_upate_product
    Dim current_code As String
    Dim defaultpicture As String = Application.StartupPath & "\pictures\no_photo.jpg"
    Private Sub frm_products_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()

    End Sub


    Private Sub refresh_grid()
        Dim mysql As String = "select * from tbl_product_a197547 order by product_id"
        grd_update.DataSource = run_sql_query(mysql)
    End Sub
    Private Sub grd_update_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles grd_update.CellMouseClick

        Dim current_row = grd_update.CurrentRow.Index
        Try
            current_code = grd_update(0, current_row).Value
        Catch ex As Exception
            Exit Sub
        End Try
        tname.Text = grd_update(1, current_row).Value
        tprice.Text = grd_update(2, current_row).Value


        tweight.Text = grd_update(9, current_row).Value
        If tweight.Text = "-1" Then
            Label5.Text = "Weight Unknown"
        Else
            Label5.Text = "Weight(gram)"
        End If

        Try
            tmaterial.Text = grd_update(4, current_row).Value
        Catch ex As Exception
            tmaterial.Text = ""
        End Try
        tdimensions.Text = grd_update(6, current_row).Value
        refresh_picture()

    End Sub


    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Try
            Dim mysql As String = " update tbl_product_a197547 
 set FLD_PRODUCT_NAME='" & tname.Text & "',
 FLD_PRICE='" & tprice.Text & "',
 FLD_MATERIAL='" & tmaterial.Text & "',
 FLD_WEIGHT='" & tweight.Text & "',
 FLD_DIMENSIONS='" & tdimensions.Text & "'
where product_id ='" & current_code & "'"
            run_sql_command(mysql)
            MsgBox("update product: " & current_code & "")
            clear_form()
            refresh_grid()
        Catch ex As Exception
            MsgBox("There is an error: " & vbCrLf & vbCrLf & ex.Message)
        End Try

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        editors.Show()

    End Sub

    Private Sub refresh_picture()
        Try
            pic_products.Image = Image.FromFile("pictures/" & current_code & ".jpg")
        Catch ex As Exception
            pic_products.Image = Image.FromFile("pictures/no_photo.jpg")
        End Try
    End Sub
    Private Sub clear_form()
        tdimensions.Text = ""
        tmaterial.Text = ""
        tname.Text = ""
        tprice.Text = ""
        tweight.Text = ""
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btn_path.Click
        Dim mydesktop As String = My.Computer.FileSystem.SpecialDirectories.Desktop
        OpenFileDialog1.InitialDirectory = mydesktop
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "JPG files (*.jpg)|*.jpg"
        OpenFileDialog1.ShowDialog()
        txt_picture.Text = OpenFileDialog1.FileName
        Try
            pic_products.BackgroundImage = Image.FromFile(OpenFileDialog1.FileName)
            OpenFileDialog1.FileName = ""

        Catch ex As Exception
            Beep()
            MsgBox("error: " & vbCrLf & vbCrLf & ex.Message)

        End Try

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btn_change.Click
        Try
            If My.Computer.FileSystem.FileExists("pictures\" & current_code & ".jpg") Then
                ' pic_products.BackgroundImage = Image.FromFile("pictures/no_photo.jpg")
                If pic_products.BackgroundImage.Width = Nothing Then
                Else
                    pic_products.BackgroundImage.Dispose()
                    pic_products.BackgroundImage = Nothing
                End If
                pic_products.Image.Dispose()
                pic_products.Image = Nothing
                My.Computer.FileSystem.DeleteFile("pictures\" & current_code & ".jpg")
                ' MsgBox("removed existed picture")
            End If


            My.Computer.FileSystem.CopyFile(txt_picture.Text, "pictures\" & current_code & ".jpg")

            pic_products.BackgroundImage = Image.FromFile("pictures\" & current_code & ".jpg")
            MsgBox("remove and set picture success")
            txt_picture.Text = ""
            refresh_picture()
        Catch ex As Exception
            Beep()
            MsgBox(“copy picture failed: ” & vbCrLf & vbCrLf & ex.Message)
            refresh_picture()
        End Try

        '  Dim frm As New frm_upate_product
        '  Me.Close()
        ' frm.Show()
        '   frm_upate_product.currentForm = frm
    End Sub


End Class