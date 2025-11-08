Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class Adminbooking

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Private Sub Btndelete_Click(sender As Object, e As EventArgs)
        delete()
    End Sub

    Public Sub save()
        Try
            conn.Open()
            Dim cmd = New MySqlCommand("INSERT INTO `ticket`(`cusid`, `moviename`, `seatnumber`, `raws`, `amount`, `Date`, `day`,`showtime`) VALUES (@cusid,@moviename,@seatnumber,@raws,@amount,@Date,@day,@showtime)", conn)
            With cmd.Parameters
                .AddWithValue("@cusid", Txtcusid.Text)
                .AddWithValue("@moviename", ComboBox1.Text)
                .AddWithValue("@seatnumber", ComboBox2.Text)
                .AddWithValue("@raws", ComboBox3.Text)
                .AddWithValue("@amount", txtprice.Text)
                .AddWithValue("@Date", CDate(DateTimePicker1.Text))
                .AddWithValue("@day", Txtday.Text)
                .AddWithValue("@showtime", ComboBox4.Text)

                Dim i As Integer
                i = cmd.ExecuteNonQuery

                If (i > 0) Then
                    MessageBox.Show("Booked Successfully", "Booked", MessageBoxButtons.OK, MessageBoxIcon.Information)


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
        clear()
    End Sub

    Private Sub Btnget_Click(sender As Object, e As EventArgs) Handles Btnget.Click

        Dim movie As String = ComboBox1.Text.Trim()
        Dim seat As String = ComboBox2.Text.Trim()
        Dim raw As String = ComboBox3.Text.Trim()
        Dim showtime As String = ComboBox4.Text.Trim()
        Dim Day As String = Txtday.Text.Trim()
        Dim amount As String = txtprice.Text.Trim()
        Dim dt As String = DateTimePicker1.Text.Trim()

        Dekstop.Label4.Text = "Not Booked"

        If movie = "" OrElse seat = "" OrElse showtime = "" OrElse raw = "" OrElse amount = "" OrElse dt = "" OrElse Day = "" Then
            MessageBox.Show("Please Fill all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If Dekstop.Label4.Text = "Booked" Then

        Else
            Admin.Hide()
            Ticket.Show()

            Ticket.Lblcusid.Text = Txtcusid.Text
            Ticket.Lblmoviename.Text = ComboBox1.Text
            Ticket.SN.Text = ComboBox2.Text
            Ticket.Raws.Text = ComboBox3.Text
            Ticket.Lblprice.Text = txtprice.Text
            Ticket.Lblday.Text = Txtday.Text
            Ticket.Lblticketid.Text = Txtticketid.Text
            Ticket.lblshowtime.Text = ComboBox4.Text
        End If


    End Sub

    Private Sub Adminbooking_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DGV_load()
        D_load()
        tk()

        DataGridView1.ReadOnly = True

        txtprice.Text = "499.99 LKR"
        txtprice.ReadOnly = True
    End Sub

    Private Sub clear()
        ComboBox1.Text = ""
        ComboBox2.Text = ""
        ComboBox3.Text = ""
        ComboBox4.Text = ""
        'txtprice.Clear()
        Txtcusid.Clear()
        Txtday.Text = ""
        DateTimePicker1.Value = Now
        tk()
        btnsv.Enabled = True
        Txtnewmovie.Clear()
        Txtshowtime.Clear()
        Txtdayy.Clear()
    End Sub
    Private Sub tk()
        Try
            Dim trans As New Random
            Dim numbers As Integer = trans.Next(1, 1000000)
            Dim digitss As String = numbers.ToString("000000")
            Txtticketid.Text = digitss
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub DGV_load()
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM ticket", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("cusid"), dr.Item("moviename"), dr.Item("seatnumber"), dr.Item("raws"), dr.Item("amount"), dr.Item("day"), dr.Item("Date"), dr.Item("showtime"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
    Private Sub btnsv_Click(sender As Object, e As EventArgs) Handles btnsv.Click
        Dim movie As String = ComboBox1.Text.Trim()
        Dim seat As String = ComboBox2.Text.Trim()
        Dim raw As String = ComboBox3.Text.Trim()
        Dim showtime As String = ComboBox4.Text.Trim()
        Dim Day As String = Txtday.Text.Trim()
        Dim amount As String = txtprice.Text.Trim()
        Dim dt As String = DateTimePicker1.Text.Trim()



        If movie = "" OrElse seat = "" OrElse showtime = "" OrElse raw = "" OrElse amount = "" OrElse dt = "" OrElse Day = "" Then
            MessageBox.Show("Please Fill all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        save()
        DGV_load()

        clear()
    End Sub

    Public Sub edit()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("UPDATE `ticket` SET  `moviename`=@moviename,`seatnumber`=@seatnumber,`raws`=@raws,`amount`=@amount,`Date`=@Date,`day`=@day,`showtime`=@showtime WHERE `cusid`=@cusid", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@cusid", Txtcusid.Text)
            cmd.Parameters.AddWithValue("@moviename", ComboBox1.Text)
            cmd.Parameters.AddWithValue("@seatnumber", ComboBox2.Text)
            cmd.Parameters.AddWithValue("@raws", ComboBox3.Text)
            cmd.Parameters.AddWithValue("@amount", txtprice.Text)
            cmd.Parameters.AddWithValue("@Date", CDate(DateTimePicker1.Text))
            cmd.Parameters.AddWithValue("@day", Txtday.Text)
            cmd.Parameters.AddWithValue("@showtime", ComboBox4.Text)



            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MessageBox.Show("Record Update Success !", "CURD", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Record Update Falied !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
        clear()
        DGV_load()
    End Sub

    Private Sub Btnupdate_Click(sender As Object, e As EventArgs) Handles Btnupdate.Click
        edit()
    End Sub

    Public Sub delete()
        If MsgBox("Are you sure Delete this record", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("DELETE FROM `ticket` WHERE `cusid` =@cusid", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@cusid", Txtcusid.Text)

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Record Delete Success !", "CURD", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Record Delete Falied !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                conn.Close()
            End Try
            clear()
            DGV_load()
        Else
            Return
        End If

    End Sub



    Private Sub Btnclear_Click(sender As Object, e As EventArgs)
        clear()
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Txtcusid.Text = DataGridView1.CurrentRow.Cells(0).Value
        ComboBox1.Text = DataGridView1.CurrentRow.Cells(1).Value
        ComboBox2.Text = DataGridView1.CurrentRow.Cells(2).Value
        ComboBox3.Text = DataGridView1.CurrentRow.Cells(3).Value
        txtprice.Text = DataGridView1.CurrentRow.Cells(4).Value
        Txtday.Text = DataGridView1.CurrentRow.Cells(5).Value
        DateTimePicker1.Text = DataGridView1.CurrentRow.Cells(6).Value
        ComboBox4.Text = DataGridView1.CurrentRow.Cells(7).Value



        ' txt_prono.ReadOnly = True
        btnsv.Enabled = False
    End Sub


    Public Sub D_load()
        DataGridView2.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM new_movie", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView2.Rows.Add(dr.Item("New_Movie_Name"), dr.Item("Show_times"), dr.Item("Day"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Public Sub dl()
        If MsgBox("Are you sure Delete this record", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("DELETE FROM `new_movie` WHERE `New_Movie_Name` =@New_Movie_Name", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@New_Movie_Name", Txtnewmovie.Text)

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Record Delete Success !", "CURD", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Record Delete Falied !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                conn.Close()
            End Try
            clear()
            D_load()
        Else
            Return
        End If

    End Sub

    Private Sub btndl_Click(sender As Object, e As EventArgs) Handles btndl.Click
        dl()
    End Sub

    Private Sub cl()

        Txtnewmovie.Clear()
        Txtshowtime.Clear()
        Txtdayy.Clear()

    End Sub

    Private Sub DataGridView2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellClick, DataGridView2.CellClick
        Txtnewmovie.Text = DataGridView2.CurrentRow.Cells(0).Value
        Txtshowtime.Text = DataGridView2.CurrentRow.Cells(1).Value
        Txtdayy.Text = DataGridView2.CurrentRow.Cells(2).Value
    End Sub

    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click

        Dim Nmovie As String = Txtnewmovie.Text.Trim()
        Dim timne As String = Txtshowtime.Text.Trim()
        Dim Dayy As String = Txtdayy.Text.Trim()




        If Nmovie = "" OrElse timne = "" OrElse Dayy = "" Then
            MessageBox.Show("Please Fill all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        ' Regular expression to match the date format yyyy/MM/dd


        sv()
        D_load()
    End Sub

    Public Sub sv()
        Try
            conn.Open()
            Dim cmd = New MySqlCommand("INSERT INTO `new_movie`(`New_Movie_Name`, `Show_times`, `Day`) VALUES (@New_Movie_Name,@Show_times,@Day)", conn)
            With cmd.Parameters
                .AddWithValue("@New_Movie_Name", Txtnewmovie.Text)
                .AddWithValue("@Show_times", Txtshowtime.Text)
                .AddWithValue("@Day", Txtdayy.Text)


                Dim i As Integer
                i = cmd.ExecuteNonQuery

                If (i > 0) Then
                    MessageBox.Show("Movie Add Successfully", "Booked", MessageBoxButtons.OK, MessageBoxIcon.Information)


                Else
                    MessageBox.Show("Movie Add  Unsuccessfully", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If

            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            ' conn.Dispose()
            conn.Close()
        End Try
        clear()
    End Sub

    Private Sub Btndelete_Click_1(sender As Object, e As EventArgs) Handles Btndelete.Click
        delete()
    End Sub

    Private Sub Txtsearch_TextChanged(sender As Object, e As EventArgs) Handles Txtsearch.TextChanged

        DataGridView1.Rows.Clear()

        Try
            conn.Open()
            '  Dim cmd As New MySqlCommand("UPDATE `ticket` SET  `moviename`=@moviename,`seatnumber`=@seatnumber,`raws`=@raws,`amount`=@amount,`Date`=@Date,`day`=@day,`showtime`=@showtime WHERE `cusid`=@cusid", conn)
            Dim cmd As New MySqlCommand("Select * From ticket WHERE moviename like '%" & Txtsearch.Text & "%' OR seatnumber like '%" & Txtsearch.Text & "%' OR raws like '%" & Txtsearch.Text & "%' OR showtime like '%" & Txtsearch.Text & "%' OR cusid like '%" & Txtsearch.Text & "%' OR day like '%" & Txtsearch.Text & "%'", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("cusid"), dr.Item("moviename"), dr.Item("seatnumber"), dr.Item("raws"), dr.Item("amount"), dr.Item("Date"), dr.Item("day"), dr.Item("showtime"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub ComboBox2_Leave(sender As Object, e As EventArgs) Handles ComboBox2.Leave
        If ComboBox2.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Seat number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ComboBox2.Focus()
        End If
    End Sub

    Private Sub ComboBox1_Leave(sender As Object, e As EventArgs) Handles ComboBox1.Leave
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Movie", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ComboBox1.Focus()
        End If
    End Sub

    Private Sub ComboBox3_Leave(sender As Object, e As EventArgs) Handles ComboBox3.Leave
        If ComboBox3.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Raw.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ComboBox3.Focus()
        End If
    End Sub

    Private Sub ComboBox4_Leave(sender As Object, e As EventArgs) Handles ComboBox4.Leave
        If ComboBox4.SelectedIndex = -1 Then
            MessageBox.Show("Please select a  Show time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ComboBox4.Focus()
        End If
    End Sub

    Private Sub Txtday_Leave(sender As Object, e As EventArgs) Handles Txtday.Leave
        If Txtday.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Day.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtday.Focus()
        End If
    End Sub

    Private Sub Txtshowtime_Leave(sender As Object, e As EventArgs) Handles Txtshowtime.Leave


    End Sub

    Private Sub Txtdayy_Leave(sender As Object, e As EventArgs) Handles Txtdayy.Leave
        Dim datePattern As String = "^\d{4}/\d{2}/\d{2}$"
        Dim dateText As String = Txtdayy.Text

        ' Validate the format using regex
        If Regex.IsMatch(dateText, datePattern) Then
            ' Try to parse the date to ensure it's valid
            Dim parsedDate As DateTime
            If DateTime.TryParseExact(dateText, "yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, parsedDate) Then

            Else
                MessageBox.Show("Invalid date. Please enter a valid date in the format yyyy/MM/dd.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Txtdayy.Clear()
            End If
        Else
            MessageBox.Show("Invalid format. Please enter the date in the format yyyy/MM/dd.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtdayy.Clear()
        End If
    End Sub

    Private Sub Btnclear_Click_1(sender As Object, e As EventArgs) Handles Btnclear.Click
        clear()
    End Sub
End Class