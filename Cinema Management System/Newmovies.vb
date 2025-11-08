Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class Newmovies

    Private Sub Newmovies_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Label8.Text = Dekstop.Lblcustomer.Text
        Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
        Dim cmd As New MySqlCommand("select ID,New_Movie_Name,Show_times,Day From new_movie", conn)
        Dim da As New MySqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)

        cmbmoviename.DataSource = dt
        cmbmoviename.DisplayMember = "New_Movie_Name"
        cmbshowtimes.DisplayMember = "Show_times"
        cmbday.DisplayMember = "Day"
        cmbmoviename.ValueMember = "ID"
        cmbmoviename.Text = ""

        cmbshowtimes.DataSource = dt

        cmbshowtimes.ValueMember = ""


        cmbday.DataSource = dt

        cmbday.ValueMember = ""

    End Sub

    Private Sub Shazam2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DGV_load()
        tk()

        DataGridView1.ReadOnly = True

        Txtamount.Text = "499.99 LKR"
        Txtamount.ReadOnly = True
        DateTimePicker1.Value = Now
        ' cmbshowtimes.ReadOnly = True
    End Sub


    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader



    Private Sub BtnBook_Click(sender As Object, e As EventArgs) Handles BtnBook.Click
        Dim movie As String = cmbmoviename.Text.Trim()
        Dim seat As String = cmbseatnumber.Text.Trim()
        Dim raw As String = cmbrawsox3.Text.Trim()
        Dim showtime As String = cmbmoviename.Text.Trim()
        Dim amount As String = Txtamount.Text.Trim()
        Dim dt As String = DateTimePicker1.Text.Trim()

        Dekstop.Label4.Text = "Booked"

        If movie = "" OrElse seat = "" OrElse showtime = "" OrElse raw = "" OrElse amount = "" OrElse dt = "" Then
            MessageBox.Show("Please Fill all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Ticket.Lblcusid.Text = Label8.Text
        Ticket.Lblmoviename.Text = cmbmoviename.Text
        Ticket.SN.Text = cmbseatnumber.Text
        Ticket.Raws.Text = cmbrawsox3.Text
        Ticket.Lblprice.Text = Txtamount.Text
        Ticket.Lblday.Text = cmbday.Text
        Ticket.Lblticketid.Text = Label14.Text
        Ticket.lblshowtime.Text = cmbshowtimes.Text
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
        cmbmoviename.Text = ""
        cmbseatnumber.Text = ""
        cmbrawsox3.Text = ""
        cmbday.Text = ""

        cmbshowtimes.Text = ""
        tk()

    End Sub
    Public Sub save()
        Try
            conn.Open()
            Dim cmd = New MySqlCommand("INSERT INTO `ticket`(`cusid`, `moviename`, `seatnumber`, `raws`, `amount`, `date`, `day`,`showtime`) VALUES (@cusid,@moviename,@seatnumber,@raws,@amount,@date,@day,@showtime)", conn)
            With cmd.Parameters
                .AddWithValue("@cusid", Label8.Text)
                .AddWithValue("@moviename", cmbmoviename.Text)
                .AddWithValue("@seatnumber", cmbseatnumber.Text)
                .AddWithValue("@raws", cmbrawsox3.Text)
                .AddWithValue("@amount", Txtamount.Text)
                .AddWithValue("@date", CDate(DateTimePicker1.Text))
                .AddWithValue("@day", cmbday.Text)
                .AddWithValue("@showtime", cmbshowtimes.Text)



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
                .AddWithValue("@raws", cmbrawsox3.Text)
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

    Private Sub ComboBox1_Leave(sender As Object, e As EventArgs) Handles cmbmoviename.Leave
        If cmbmoviename.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Movie.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbmoviename.Focus()
        End If

    End Sub

    Private Sub ComboBox2_Leave(sender As Object, e As EventArgs) Handles cmbseatnumber.Leave
        If cmbseatnumber.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Seat number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbseatnumber.Focus()
        End If
    End Sub

    Private Sub ComboBox3_Leave(sender As Object, e As EventArgs) Handles cmbrawsox3.Leave
        If cmbrawsox3.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Seat number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbrawsox3.Focus()
        End If
    End Sub


End Class