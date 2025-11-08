Imports MySql.Data.MySqlClient

Public Class Confirmid

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Private Sub Confirmid_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.ReadOnly = True

    End Sub
    Private Sub getTransactionID()
        Try
            Dim trans As New Random
            Dim numbers As Integer = trans.Next(1, 1000000)
            Dim digitss As String = numbers.ToString("000000")
            TextBox1.Text = digitss
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub cm()
        Try
            conn.Open()
            Dim adapter = New MySqlDataAdapter("SELECT * FROM register WHERE Customer_Id=@Customer_Id ", conn)


            With adapter.SelectCommand.Parameters
                .AddWithValue("@Customer_Id", Txtcustomerid.Text)
            End With


            Dim table = New DataTable()
            adapter.Fill(table)



            If (table.Rows.Count > 0) Then
                MessageBox.Show("Customer ID Confirm Successfully", "CONFIRMED", MessageBoxButtons.OK, MessageBoxIcon.Information)
                getTransactionID()
            Else

                MessageBox.Show("Incorrect Customer ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                TextBox1.Clear()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            'conn.Dispose()
            conn.Close()
        End Try
    End Sub

    Private Sub Btnconfirm_Click(sender As Object, e As EventArgs) Handles Btnconfirm.Click
        cm()
    End Sub

    Private Sub Btnminimize_Click(sender As Object, e As EventArgs) Handles Btnminimize.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Application.Exit()
    End Sub

    Private Sub Btnverify_Click(sender As Object, e As EventArgs) Handles Btnverify.Click
        Dim text = TextBox1.Text.Trim()

        If text = "" Then
            MessageBox.Show("Please Fill all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Me.Hide()
            Reset.Show()
        End If

    End Sub

    Private Sub Lbllogin_Click(sender As Object, e As EventArgs) Handles Lbllogin.Click
        Me.Hide()
        Login.Show()
    End Sub
End Class