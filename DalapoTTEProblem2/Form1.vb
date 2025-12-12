Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Form1

    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand
    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost; userid=root; password=root; database=musicstudio_db;"

        Try

            conn.Open()
            MessageBox.Show("Connected!")

        Catch ex As Exception

            MessageBox.Show(ex.Message)
            conn.Close()

        End Try

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Dim query As String = "INSERT INTO `musicstudio_db`.`tracks_tbl` (`id`, `title`, `artist`, `genre`, `duration`) VALUES (@id, @title, @artist, @genre, @duration);"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))
                    cmd.Parameters.AddWithValue("@title", (txtTitle.Text))
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))

                    cmd.ExecuteNonQuery()

                    MessageBox.Show("Track Record insert successful!")

                    txtID.Clear()
                    txtTitle.Clear()
                    txtArtist.Clear()
                    txtDuration.Clear()


                End Using

            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



    End Sub

    Private Sub btnLoad1_Click(sender As Object, e As EventArgs)

        Dim query As String = "SELECT * FROM musicstudio_db.tracks_tbl WHERE is_deleted = 0;"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()

                adapter.Fill(table)
                DataGridView1.DataSource = table

                DataGridView1.Columns("id").Visible = False
                DataGridView1.Columns("is_deleted").Visible = False

            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs)

        Dim query As String = "UPDATE `musicstudio_db`.`tracks_tbl` 
                                SET `id` = @id,
                                    `title` = @title,
                                    `artist` = @artist,
                                    `genre` = @genre,
                                    `duration` = @duration
                                     WHERE (`id` = @id);"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))

                    cmd.ExecuteNonQuery()

                    MessageBox.Show("Track Record updated successfully!")

                    txtID.Clear()
                    txtTitle.Clear()
                    txtArtist.Clear()
                    txtDuration.Clear()

                End Using

            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentDoubleClick

        If e.RowIndex >= 0 Then

            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            txtID.Text = selectedRow.Cells("id").Value.ToString()
            txtTitle.Text = selectedRow.Cells("title").Value.ToString()
            txtArtist.Text = selectedRow.Cells("artist").Value.ToString()
            txtDuration.Text = selectedRow.Cells("duration").Value.ToString()
            cmbGenre.Text = selectedRow.Cells("duration").Value.ToString()

        End If

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs)

        Dim query As String = "UPDATE `musicstudio_db`.`tracks_tbl`
                                SET is_deleted = 1 
                                WHERE (`id` = @id);"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))

                    cmd.ExecuteNonQuery()

                    MessageBox.Show("Track Record deleted successfully!")

                    txtID.Clear()
                    txtTitle.Clear()
                    txtArtist.Clear()
                    txtDuration.Clear()

                End Using

            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click

        Dim query As String = "SELECT * FROM musicstudio_db.tracks_tbl WHERE is_deleted = 0;"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()

                adapter.Fill(table)
                DataGridView1.DataSource = table

                DataGridView1.Columns("id").Visible = False
                DataGridView1.Columns("is_deleted").Visible = False

            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnUpdate_Click_1(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Dim query As String = "UPDATE `musicstudio_db`.`tracks_tbl` 
                                SET `id` = @id,
                                    `title` = @title,
                                    `artist` = @artist,
                                    `genre` = @genre,
                                    `duration` = @duration
                                     WHERE (`id` = @id);"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))

                    cmd.ExecuteNonQuery()

                    MessageBox.Show("Track Record updated successfully!")

                    txtID.Clear()
                    txtTitle.Clear()
                    txtArtist.Clear()
                    txtDuration.Clear()

                End Using

            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub btnDelete_Click_1(sender As Object, e As EventArgs) Handles btnDelete.Click

        Dim query As String = "UPDATE `musicstudio_db`.`tracks_tbl`
                                SET is_deleted = 1 
                                WHERE (`id` = @id);"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))

                    cmd.ExecuteNonQuery()

                    MessageBox.Show("Track Record deleted successfully!")

                    txtID.Clear()
                    txtTitle.Clear()
                    txtArtist.Clear()
                    txtDuration.Clear()

                End Using

            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub
End Class
