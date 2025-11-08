Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Imports Mysqlx.Crud

Public Class Reset

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Private Sub Reset_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Txtcustomerid.ReadOnly = True
        Txtcustomerid.Text = Confirmid.Txtcustomerid.Text
    End Sub

    Public Sub edit()
        Try
            conn.Open()

            Dim cmd As New MySqlCommand("UPDATE `register` SET `Password`=@Password,`Confirm_Password`=@Confirm_Password WHERE `Customer_Id`=@Customer_Id  ", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@Customer_Id", Txtcustomerid.Text)
            cmd.Parameters.AddWithValue("@Password", TxtNewpassword.Text)
            cmd.Parameters.AddWithValue("@Confirm_Password", Txtconpass.Text)

            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MessageBox.Show("Password Reset Success !", "CURD", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Password Reset Falied !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()

            TxtNewpassword.Clear()
            Txtconpass.Clear()
        End Try
    End Sub

    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Application.Exit()
    End Sub

    Private Sub Btnminimize_Click(sender As Object, e As EventArgs) Handles Btnminimize.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Lbllogin_Click(sender As Object, e As EventArgs) Handles Lbllogin.Click
        Me.Hide()
        Login.Show()
    End Sub

    Private Sub Btnreset_Click(sender As Object, e As EventArgs) Handles Btnreset.Click

        Dim newpass As String = TxtNewpassword.Text.Trim()
        Dim conpass As String = Txtconpass.Text.Trim()


        If newpass = "" OrElse conpass = "" Then
            MessageBox.Show("Please Fill all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else

        End If
        edit()
    End Sub

    Private Sub TxtNewpassword_Leave(sender As Object, e As EventArgs) Handles TxtNewpassword.Leave
        Dim Password As String = TxtNewpassword.Text.Trim()

        If Password.Length < 8 Then
            MessageBox.Show("Password must be at least 8 Characters long", "Invalid Length", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtNewpassword.Focus()
            Exit Sub
        End If
    End Sub

    Private Sub Txtconpass_Leave(sender As Object, e As EventArgs) Handles Txtconpass.Leave


        Dim confirmpass As String = Txtconpass.Text.Trim()

        If confirmpass <> TxtNewpassword.Text Then
            MessageBox.Show("Passwords do not match.Please Re-Enter.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtNewpassword.Focus()
            TxtNewpassword.Text = ""
            Txtconpass.Text = ""
        End If
    End Sub
End Class