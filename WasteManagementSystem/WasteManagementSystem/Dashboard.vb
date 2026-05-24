Public Class Dashboard

    Private Sub btnWaste_Click(sender As Object, e As EventArgs) Handles btnWaste.Click

        WasteForm.Show()

    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        Form1.Show()

        Me.Hide()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        lblDate.Text = Date.Now.ToString("MMMM dd, yyyy")

        lblTime.Text = TimeOfDay.ToString("hh:mm:ss tt")

    End Sub
End Class