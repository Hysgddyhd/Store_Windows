Public Class editors

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Application.Restart()
    End Sub

    Private Sub editer_select_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.Items.Add("Product")
        ListBox1.Items.Add("Staff")
        ListBox1.Items.Add("Customer")
        ListBox2.Items.Add("Insert")
        ListBox2.Items.Add("Update")
        ListBox2.Items.Add("Delete")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ListBox1.SelectedItem = Nothing Then
            MsgBox("Please Choose Table And Action")
            Exit Sub
        Else
            If ListBox2.SelectedItem = Nothing Then
                MsgBox("Please Choose Table And Action")
                Exit Sub
            End If
        End If

        If ListBox1.SelectedItem = "Product" Then
            If ListBox2.SelectedItem = "Insert" Then
                frm_insert_product.Show()
                Me.Hide()
            ElseIf ListBox2.SelectedItem = "Update" Then
                frm_upate_product.Show()
                Me.Hide()
            End If
        End If

        If ListBox1.SelectedItem = "Staff" Then
            If ListBox2.SelectedItem = "Insert" Then
                Me.Hide()
                Dim subject As String
                subject = "Staff"
                Dim frm As New frm_insert_customer(subject)
                frm.Show()
            End If
            If ListBox2.SelectedItem = "Update" Then
                Me.Hide()
                frm_update_staff.Show()
            End If
        End If

        If ListBox1.SelectedItem = "Customer" Then
            If ListBox2.SelectedItem = "Insert" Then
                Me.Hide()
                Dim subject As String
                subject = "Customer"
                Dim frm As New frm_insert_customer(subject)
                frm.Show()
            ElseIf ListBox2.SelectedItem = "Update" Then
                Me.Hide
                frm_update_customer.Show()
            End If
        End If

        If ListBox2.SelectedItem = "Delete" Then
            Dim subject As String
            subject = ListBox1.SelectedItem.ToString
            Dim frm As New frm_delete(subject)
            frm.Show()
            Me.Hide()
            MsgBox("Please be carefull,deleted data can't be recovered")
        End If
    End Sub

    Private Sub editer_select_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub
End Class