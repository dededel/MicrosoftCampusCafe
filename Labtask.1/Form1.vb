Public Class frmCampusCafe


    Private Sub FrmCampusCafe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbDrink.Items.Clear()
        cmbDrink.Items.Add("Coffee")
        cmbDrink.Items.Add("Tea")
        cmbDrink.Items.Add("Latte")
        cmbDrink.Items.Add("Cappuccino")
        cmbDrink.SelectedIndex = 0
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub BtnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        Dim orderItem As String = cmbDrink.SelectedItem.ToString()
        If rdoSandwich.Checked Then
            orderItem &= " with Sandwich"
        ElseIf rdoSalad.Checked Then
            orderItem &= " with Salad"
        End If

        If chkWhippedCream.Checked Then
            orderItem &= " + Whipped Cream"
        End If
        If chkChocolateSyrup.Checked Then
            orderItem &= " + Chocolate Syrup"
        End If

        lstOrderSummary.Items.Add(orderItem)
        txtTotal.Text = (Val(txtTotal.Text) + 5).ToString()

    End Sub

    Private Sub BtnClearOrder_Click(sender As Object, e As EventArgs) Handles btnClearOrder.Click
        lstOrderSummary.Items.Clear()
        txtTotal.Text = "0"
    End Sub

    Private Sub FontDialog1_Apply(sender As Object, e As EventArgs) Handles FontDialog1.Apply
        Dim fontDialog1 As New FontDialog()
        If fontDialog1.ShowDialog = DialogResult.OK Then
            lstOrderSummary.Font = fontDialog1.Font
            lstOrderSummary.ForeColor = fontDialog1.Color
        End If
    End Sub
End Class
