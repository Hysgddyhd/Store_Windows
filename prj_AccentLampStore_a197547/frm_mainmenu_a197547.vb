Public Class frm_mainmenu_a197547
    Private Sub btn_customer_Click(sender As Object, e As EventArgs) Handles btn_product.Click
        frm_products.Show()
        Me.Hide()

    End Sub

    Private Sub btn_admin_Click(sender As Object, e As EventArgs) Handles btn_staff.Click
        staff.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btn_record.Click
        frm_order.Show()
        Me.Hide()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_customer.Click
        frm_customer.Show()
        Me.Hide()
    End Sub


    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btn_editor.Click
        editors.Show()
        Me.Hide()

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles btn_order.Click
        frm_make_order1.Show()
        Me.Hide()
    End Sub

    Private Sub frm_mainmenu_a197547_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        reposition_components()
    End Sub

    Private Sub frm_mainmenu_a197547_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        reposition_components()
    End Sub

    Private Sub frm_mainmenu_a197547_Close(sender As Object, e As EventArgs) Handles Me.Closed
        Application.Exit()
    End Sub

    Private Function reposition_components()
        'Label1.AutoSize = True
        'Title
        Label1.Location = New Point(Me.Width / 2 - Label1.Width / 2, Label1.Location.Y)
        'Left side buttons
        btn_product.Location = New Point(Me.Width / 4 - btn_product.Width / 2, btn_product.Location.Y)
        btn_record.Location = New Point(Me.Width / 4 - btn_record.Width / 2, btn_record.Location.Y)
        'Right side buttons
        btn_staff.Location = New Point(Me.Width * 3 / 4 - btn_staff.Width / 2, btn_staff.Location.Y)
        btn_customer.Location = New Point(Me.Width * 3 / 4 - btn_customer.Width / 2, btn_customer.Location.Y)
        'Bottom buttons
        btn_editor.Location = New Point(Me.Width / 5, Me.Height * 9 / 10 - btn_editor.Height)
        btn_order.Location = New Point(Me.Width * 4 / 5 - btn_order.Width, Me.Height * 9 / 10 - btn_order.Height)
    End Function
End Class
