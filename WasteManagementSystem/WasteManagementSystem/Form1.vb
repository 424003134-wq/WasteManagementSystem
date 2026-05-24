Imports System.Data.SqlClient

Public Class Form1

    Dim db As New DBConnection()

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Try

            db.con.Open()

            Dim cmd As New SqlCommand("SELECT * FROM Users WHERE Username=@Username AND Password=@Password", db.con)

            cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text)

            Dim dr As SqlDataReader = cmd.ExecuteReader()

            If dr.Read() Then

                MessageBox.Show("Login Successful")

                Dashboard.Show()

                Me.Hide()

            Else

                MessageBox.Show("Invalid Username or Password")

            End If

            db.con.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

End Class