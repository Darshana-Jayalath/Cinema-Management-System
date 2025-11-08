Imports K4os.Compression.LZ4.Streams
Imports MySql.Data.MySqlClient

Public Class Deadpool3

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Private Sub Deadpool3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Label8.Text = Dekstop.Lblcustomer.Text

        DGV_load()
        tk()

        DataGridView1.ReadOnly = True

        TextBox1.Text = "499.99 LKR"
        TextBox1.ReadOnly = True
        DateTimePicker1.Value = Now

    End Sub

    Private Sub BtnBook_Click(sender As Object, e As EventArgs) Handles BtnBook.Click
        Dim movie As String = ComboBox1.Text.Trim()
        Dim seat As String = cmbseatnumber.Text.Trim()
        Dim raw As String = cmbraws.Text.Trim()
        Dim showtime As String = ComboBox4.Text.Trim()
        Dim amount As String = TextBox1.Text.Trim()
        Dim dt As String = DateTimePicker1.Text.Trim()

        Dekstop.Label4.Text = "Booked"

        If movie = "" OrElse seat = "" OrElse showtime = "" OrElse raw = "" OrElse amount = "" OrElse dt = "" Then
            MessageBox.Show("Please Fill all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If


        Ticket.Lblcusid.Text = Label8.Text
        Ticket.Lblmoviename.Text = ComboBox1.Text
        Ticket.SN.Text = cmbseatnumber.Text
        Ticket.Raws.Text = cmbraws.Text
        Ticket.Lblprice.Text = TextBox1.Text
        Ticket.Lblday.Text = LblDay.Text
        Ticket.Lblticketid.Text = Label14.Text
        Ticket.lblshowtime.Text = ComboBox4.Text
        DGV_load()

        book()



        clear()
    End Sub
    Private Sub tk()
        Try
            Dim trans As New Random
            Dim numbers As Integer = trans.Next(1, 1000000)
            Dim digitss As String = numbers.ToString("000000")
            Label14.Text = digitss
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub clear()
        ComboBox1.Text = ""
        cmbseatnumber.Text = ""
        cmbraws.Text = ""
        ComboBox4.Text = ""
        LblDay.Text = ""
        tk()
    End Sub
    Public Sub save()
        Try
            conn.Open()
            Dim cmd = New MySqlCommand("INSERT INTO `ticket`(`cusid`, `moviename`, `seatnumber`, `raws`, `amount`, `date`, `day`,`showtime`) VALUES (@cusid,@moviename,@seatnumber,@raws,@amount,@date,@day,@showtime)", conn)
            With cmd.Parameters
                .AddWithValue("@cusid", Label8.Text)
                .AddWithValue("@moviename", ComboBox1.Text)
                .AddWithValue("@seatnumber", cmbseatnumber.Text)
                .AddWithValue("@raws", cmbraws.Text)
                .AddWithValue("@amount", TextBox1.Text)
                .AddWithValue("@date", CDate(DateTimePicker1.Text))
                .AddWithValue("@day", LblDay.Text)
                .AddWithValue("@showtime", ComboBox4.Text)

                Dim i As Integer
                i = cmd.ExecuteNonQuery

                If (i > 0) Then
                    MessageBox.Show("Booked Successfully", "Booked", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.Hide()
                    Ticket.Show()

                Else
                    MessageBox.Show("Booked Unsuccessfully", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If

            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            ' conn.Dispose()
            conn.Close()
        End Try
    End Sub

    Public Sub DGV_load()
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM ticket", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("seatnumber"), dr.Item("raws"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Public Sub book()
        Try
            conn.Open()

            Dim cm = New MySqlDataAdapter("SELECT * FROM ticket WHERE seatnumber=@seatnumber And raws=@raws", conn)

            With cm.SelectCommand.Parameters
                .AddWithValue("@seatnumber", cmbseatnumber.Text)
                .AddWithValue("@raws", cmbraws.Text)
            End With

            Dim table = New DataTable()
            cm.Fill(table)

            If (table.Rows.Count > 0) Then
                MessageBox.Show(" Seat Already  Booked!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

            Else
                conn.Close()
                save()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
            'conn.Dispose()
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        Dekstop.Show()
    End Sub

    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Application.Exit()
    End Sub

    Private Sub Btnminimize_Click(sender As Object, e As EventArgs) Handles Btnminimize.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Private Sub ComboBox1_Leave(sender As Object, e As EventArgs) Handles ComboBox1.Leave
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Movie", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ComboBox1.Focus()
        End If

    End Sub

    Private Sub ComboBox2_Leave(sender As Object, e As EventArgs) Handles cmbseatnumber.Leave
        If cmbseatnumber.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Seat number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbseatnumber.Focus()
        End If
    End Sub

    Private Sub ComboBox3_Leave(sender As Object, e As EventArgs) Handles cmbraws.Leave
        If cmbraws.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Raw.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbraws.Focus()
        End If
    End Sub

    Private Sub ComboBox4_Leave(sender As Object, e As EventArgs) Handles ComboBox4.Leave
        If ComboBox4.SelectedIndex = -1 Then
            MessageBox.Show("Please select a  Show time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ComboBox4.Focus()
        End If
    End Sub
End Class