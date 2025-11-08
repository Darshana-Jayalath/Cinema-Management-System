Imports MySql.Data.MySqlClient

Public Class Login
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        Me.Hide()
        Register.Show()
    End Sub

    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Application.Exit()
    End Sub

    Private Sub Btnminimize_Click(sender As Object, e As EventArgs) Handles Btnminimize.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Btnlogin_Click(sender As Object, e As EventArgs) Handles Btnlogin.Click

        Dim username As String = Txtcustomerid.Text.Trim()
        Dim password As String = Txtpassword.Text.Trim()


        If username = "" OrElse password = "" Then
            MessageBox.Show("Please enter all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        login()
        Txtcustomerid.Clear()
        Txtpassword.Clear()
    End Sub

    Public Sub login()
        Try
            conn.Open()
            Dim adapter = New MySqlDataAdapter("SELECT * FROM register WHERE Customer_Id=@Customer_Id And Password=@Password", conn)
            Dim ad = New MySqlDataAdapter("SELECT * FROM admin WHERE Adminid=@Adminid And Password=@Password", conn)


            With adapter.SelectCommand.Parameters
                .AddWithValue("@Customer_Id", Txtcustomerid.Text)
                .AddWithValue("@Password", Txtpassword.Text)
            End With


            With ad.SelectCommand.Parameters
                .AddWithValue("@Adminid", Txtcustomerid.Text)
                .AddWithValue("@Password", Txtpassword.Text)
            End With

            Dim table = New DataTable()
            adapter.Fill(table)


            Dim tb = New DataTable()
            ad.Fill(tb)


            If (table.Rows.Count > 0) Then
                MessageBox.Show("Logged in Successfully", "LOGGED", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Hide()
                Dekstop.Show()

            ElseIf (tb.Rows.Count > 0) Then

                MessageBox.Show("Admin Login Successfully", "LOGGED", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Hide()
                Admin.Show()
            Else
                MessageBox.Show("Incorrect Customer id or Password", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            'conn.Dispose()
            conn.Close()
        End Try
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            Txtpassword.UseSystemPasswordChar = True
        Else
            Txtpassword.UseSystemPasswordChar = False
        End If
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Lblforgotpass_Click(sender As Object, e As EventArgs) Handles Lblforgotpass.Click
        Me.Hide()
        Confirmid.Show()
    End Sub
End Class