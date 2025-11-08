Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class Register

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Private Sub Lbllogin_Click(sender As Object, e As EventArgs) Handles Lbllogin.Click
        Me.Hide()
        Login.Show()
    End Sub

    Private Sub Btnminimize_Click(sender As Object, e As EventArgs) Handles Btnminimize.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Public Sub registeruser()
        Try
            conn.Open()
            Dim cmd = New MySqlCommand("INSERT INTO `register`(`First_Name`, `Last_Name`, `Customer_Id`, `Email`, `Password`) VALUES (@First_Name,@Last_Name,@Customer_Id,@Email,@Password)", conn)
            With cmd.Parameters
                .AddWithValue("@First_Name", Txtfirstname.Text)
                .AddWithValue("@Last_Name", Txtlastname.Text)
                .AddWithValue("@Customer_Id", Txtcusid.Text)
                .AddWithValue("@Email", Txtgmail.Text)
                .AddWithValue("@password", Txtpassword.Text)


                Dim i As Integer
                i = cmd.ExecuteNonQuery

                If (i > 0) Then
                    MessageBox.Show("Register Successfully", "REGISTERED", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Register Unsuccessfully", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Dispose()
            conn.Close()
        End Try
    End Sub

    Public Sub clear()
        Txtfirstname.Clear()
        Txtlastname.Clear()
        Txtpassword.Clear()
        Txtcusid.Clear()
        Txtgmail.Clear()
        Txtconpass.Clear()
    End Sub

    Private Sub Register_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Application.Exit()
    End Sub

    Private Sub Btnregister_Click(sender As Object, e As EventArgs) Handles Btnregister.Click
        Dim email As String = Txtgmail.Text.Trim()
        Dim firstname As String = Txtfirstname.Text.Trim()
        Dim lastname As String = Txtlastname.Text.Trim()
        Dim username As String = Txtcusid.Text.Trim()
        Dim password As String = Txtpassword.Text.Trim()
        Dim confirmpassword As String = Txtconpass.Text.Trim()

        If firstname = "" OrElse lastname = "" OrElse username = "" OrElse password = "" OrElse confirmpassword = "" OrElse email = "" Then
            MessageBox.Show("Please enter all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If


        registeruser()
        clear()

    End Sub

    Private Sub Txtgmail_Leave(sender As Object, e As EventArgs) Handles Txtgmail.Leave
        Dim email As String = Txtgmail.Text.Trim()
        If Not Regex.IsMatch(email, "^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$") Then
            MessageBox.Show("Invalid email format.Please use example@domain.com format.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtgmail.Focus()
            Exit Sub
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            Txtpassword.UseSystemPasswordChar = True
            Txtconpass.UseSystemPasswordChar = True
        Else
            Txtpassword.UseSystemPasswordChar = False
            Txtconpass.UseSystemPasswordChar = False
        End If
    End Sub

    Private Sub Txtpassword_Leave(sender As Object, e As EventArgs) Handles Txtpassword.Leave
        Dim Password As String = Txtpassword.Text.Trim()

        If Password.Length < 8 Then
            MessageBox.Show("Password must be at least 8 Characters long", "Invalid Length", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtpassword.Focus()
            Txtpassword.Clear()
            Exit Sub
        End If

    End Sub

    Private Sub Txtconpass_Leave(sender As Object, e As EventArgs) Handles Txtconpass.Leave
        Dim confirmpassword As String = Txtconpass.Text.Trim()

        If confirmpassword <> Txtpassword.Text Then
            MessageBox.Show("Password do not match,Please Re-Enter", "PASSWORD MISMATCH", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtpassword.Focus()
            Txtpassword.Text = ""
            Txtconpass.Text = ""
            Exit Sub

        End If
    End Sub

    Private Sub Txtcusid_Leave(sender As Object, e As EventArgs) Handles Txtcusid.Leave

        Dim gm As String = Txtcusid.Text.Trim()
        If Not Regex.IsMatch(gm, "^[A-Z][a-z]*\d{4}$") Then

            MessageBox.Show("Invalid Your  Customer ID format. Please Use Customer2002 Format", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtcusid.Focus()
            Exit Sub
        End If
    End Sub
End Class