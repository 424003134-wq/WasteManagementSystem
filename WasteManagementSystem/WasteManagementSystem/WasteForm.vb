Imports System.Data.SqlClient

Public Class WasteForm

    Dim db As New DBConnection()

    Dim selectedID As Integer = 0

    Sub LoadData()

        Try

            db.con.Open()

            Dim da As New SqlDataAdapter("SELECT * FROM WasteRecords", db.con)

            Dim dt As New DataTable()

            da.Fill(dt)

            dgvWaste.DataSource = dt

            lblTotal.Text = "Total Records: " & dgvWaste.Rows.Count - 1

            db.con.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Sub ClearFields()

        txtWasteType.Clear()
        txtWeight.Clear()
        txtArea.Clear()
        txtSearch.Clear()

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If txtWasteType.Text = "" Or txtWeight.Text = "" Or txtArea.Text = "" Then

            MessageBox.Show("Please fill all fields")
            Exit Sub

        End If

        Try

            db.con.Open()

            Dim cmd As New SqlCommand("INSERT INTO WasteRecords VALUES (@WasteType,@Quantity,@DisposalMethod,@CollectionDate)", db.con)

            cmd.Parameters.AddWithValue("@WasteType", txtWasteType.Text)
            cmd.Parameters.AddWithValue("@Quantity", txtWeight.Text)
            cmd.Parameters.AddWithValue("@DisposalMethod", txtArea.Text)
            cmd.Parameters.AddWithValue("@CollectionDate", Convert.ToDateTime(dtpDate.Text))

            cmd.ExecuteNonQuery()

            MessageBox.Show("Saved Successfully")

            db.con.Close()

            LoadData()

            ClearFields()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub dgvWaste_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvWaste.CellClick

        If e.RowIndex >= 0 Then

            Dim row As DataGridViewRow = dgvWaste.Rows(e.RowIndex)

            selectedID = row.Cells("WasteID").Value

            txtWasteType.Text = row.Cells("WasteType").Value.ToString()
            txtWeight.Text = row.Cells("Quantity").Value.ToString()
            txtArea.Text = row.Cells("DisposalMethod").Value.ToString()
            dtpDate.Value = Convert.ToDateTime(row.Cells("CollectionDate").Value)

        End If

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Try

            db.con.Open()

            Dim cmd As New SqlCommand("UPDATE WasteRecords SET WasteType=@WasteType, Quantity=@Quantity, DisposalMethod=@DisposalMethod, CollectionDate=@CollectionDate WHERE WasteID=@WasteID", db.con)

            cmd.Parameters.AddWithValue("@WasteType", txtWasteType.Text)
            cmd.Parameters.AddWithValue("@Quantity", txtWeight.Text)
            cmd.Parameters.AddWithValue("@DisposalMethod", txtArea.Text)
            cmd.Parameters.AddWithValue("@CollectionDate", Convert.ToDateTime(dtpDate.Text))
            cmd.Parameters.AddWithValue("@WasteID", selectedID)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Updated Successfully")

            db.con.Close()

            LoadData()

            ClearFields()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then

            Try

                db.con.Open()

                Dim cmd As New SqlCommand("DELETE FROM WasteRecords WHERE WasteID=@WasteID", db.con)

                cmd.Parameters.AddWithValue("@WasteID", selectedID)

                cmd.ExecuteNonQuery()

                MessageBox.Show("Deleted Successfully")

                db.con.Close()

                LoadData()

                ClearFields()

            Catch ex As Exception

                MessageBox.Show(ex.Message)

            End Try

        End If

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Try

            db.con.Open()

            Dim da As New SqlDataAdapter("SELECT * FROM WasteRecords WHERE WasteType LIKE '%" & txtSearch.Text & "%'", db.con)

            Dim dt As New DataTable()

            da.Fill(dt)

            dgvWaste.DataSource = dt

            db.con.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

        If txtSearch.Text = "" Then

            LoadData()

        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        ClearFields()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        If MessageBox.Show("Exit application?", "Exit", MessageBoxButtons.YesNo) = DialogResult.Yes Then

            Application.Exit()

        End If

    End Sub

    Private Sub WasteForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadData()

    End Sub

End Class