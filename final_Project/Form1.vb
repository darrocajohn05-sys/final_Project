Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        conn = New MySqlConnection()
        conn.ConnectionString = "server=127.0.0.1;username=root;password='';database=final"
        Try
            conn.Open()
            Dim query As String = "INSERT INTO finals (username, password) VALUES (@username, @password)"
            COMMAND = New MySqlCommand(query, conn)
            COMMAND.Parameters.AddWithValue("@username", UN.Text)
            COMMAND.Parameters.AddWithValue("@password", TextBox2.Text)

            Dim rowsAffected As Integer = COMMAND.ExecuteNonQuery()
            If rowsAffected > 0 Then
                MessageBox.Show("Registration successful!")
            Else
                MessageBox.Show("Registration failed.")
            End If
        Catch ex As MySqlException
            MessageBox.Show("Error connecting to database: " & ex.Message)

        Finally
            conn.Close()
        End Try

    End Sub
End Class
