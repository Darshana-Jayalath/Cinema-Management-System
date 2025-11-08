Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient


Public Class Admin
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        leftBorderBtn = New Panel()
        ' leftBorderBtn.Size = New Size(7, 60)
        PanelDekstop.Controls.Add(leftBorderBtn)

        Me.Text = String.Empty
        Me.ControlBox = False
        Me.DoubleBuffered = True
        Me.MaximizedBounds = Screen.PrimaryScreen.WorkingArea


    End Sub


    ''Private currentBtn As IconBtn
    Private leftBorderBtn As Panel
    Private currentChildform As Form
    Private Sub openchildform(childform As Form)
        If currentChildform IsNot Nothing Then
            currentChildform.Close()
        End If

        currentChildform = childform

        childform.TopLevel = False
        childform.FormBorderStyle = FormBorderStyle.None
        childform.Dock = DockStyle.Fill
        PanelDekstop.Controls.Add(childform)
        PanelDekstop.Tag = childform
        childform.BringToFront()
        childform.Show()

    End Sub
    Private Sub Btndashboard_Click(sender As Object, e As EventArgs) Handles Btnregister.Click
        If currentChildform IsNot Nothing Then
            currentChildform.Close()
        End If

    End Sub

    Private Sub BtnReservation_Click(sender As Object, e As EventArgs) Handles BtnReservation.Click
        openchildform(New Adminbooking)
    End Sub

    Private Sub BtnParking_Click(sender As Object, e As EventArgs) Handles BtnParking.Click
        openchildform(New Adm9inparking)
    End Sub


    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Application.Exit()
    End Sub


    Public Sub Save()
        Try
            conn.Open()
            Dim cmd = New MySqlCommand("INSERT INTO `register`(`First_Name`, `Last_Name`, `Customer_Id`, `Email`, `Password`) VALUES (@First_Name,@Last_Name,@Customer_Id,@Email,@Password)", conn)
            With cmd.Parameters
                .AddWithValue("@First_Name", Txtfirstname.Text)
                .AddWithValue("@Last_Name", Txtfirstname.Text)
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
            ' conn.Dispose()
            conn.Close()
        End Try
        clear()
        DGV_load()
    End Sub
    Public Sub DGV_load()
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM register", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("First_Name"), dr.Item("Last_Name"), dr.Item("Customer_Id"), dr.Item("Email"), dr.Item("Password"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
        clear()
        '      DGV_load()
    End Sub

    Public Sub edit()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("UPDATE `register` SET `First_Name`=@First_Name,`Last_Name`=@Last_Name,`Email`=@Email,`Password`=@Password WHERE `Customer_Id`=@Customer_Id ", conn)
            'Dim cmd As New MySqlCommand("UPDATE `product` SET `PRODUCTNAME`=@PRODUCTNAME,`PRICE`=@PRICE,`GROUP`=@GROUP,`EXPDATE`=@EXPDATE,`STATUS`=@STATUS WHERE `PRODUCTNO` = @PRODUCTNO", conn)


            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@Customer_Id", Txtcusid.Text)
            cmd.Parameters.AddWithValue("@First_Name", Txtfirstname.Text)
            cmd.Parameters.AddWithValue("@Last_Name", Txtlastname.Text)
            cmd.Parameters.AddWithValue("@Email", Txtgmail.Text)
            cmd.Parameters.AddWithValue("@Password", Txtpassword.Text)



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

    Public Sub delete()
        If MsgBox("Are you sure Delete this record", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("DELETE FROM `register` WHERE `Customer_Id` =@Customer_Id", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@Customer_Id", Txtcusid.Text)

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



    Public Sub clear()
        Txtfirstname.Clear()
        Txtlastname.Clear()
        Txtcusid.Clear()
        Txtgmail.Clear()
        Txtpassword.Clear()

        btnsv.Enabled = True

    End Sub



    Private Sub Admin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DGV_load()
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Txtfirstname.Text = DataGridView1.CurrentRow.Cells(0).Value
        Txtlastname.Text = DataGridView1.CurrentRow.Cells(1).Value
        Txtcusid.Text = DataGridView1.CurrentRow.Cells(2).Value
        Txtgmail.Text = DataGridView1.CurrentRow.Cells(3).Value
        Txtpassword.Text = DataGridView1.CurrentRow.Cells(4).Value

        ' txt_prono.ReadOnly = True
        btnsv.Enabled = False
    End Sub

    Private Sub Btnupdate_Click_1(sender As Object, e As EventArgs) Handles Btnupdate.Click, Btnupdate.Click
        edit()
    End Sub

    Private Sub Btndelete_Click(sender As Object, e As EventArgs) Handles Btndelete.Click, Btndelete.Click
        delete()
    End Sub

    Private Sub Btnclear_Click(sender As Object, e As EventArgs) Handles Btnclear.Click, Btnclear.Click
        clear()
    End Sub

    Private Sub Txtsearch_TextChanged(sender As Object, e As EventArgs) Handles Txtsearch.TextChanged
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT*FROM register WHERE First_Name like'%" & Txtsearch.Text & "%'OR Last_Name like'%" & Txtsearch.Text & "%'OR Customer_Id like'%" & Txtsearch.Text & "%'OR Email like'%" & Txtsearch.Text & "%'OR Password like'%" & Txtsearch.Text & "%'", conn)

            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("First_Name"), dr.Item("Last_Name"), dr.Item("Customer_Id"), dr.Item("Email"), (dr.Item("Password")))
                ''  DataGridView1.Rows.Add(dr.Item("PRODUCTNO"), dr.Item("PRODUCTNAME"), dr.Item("PRICE"), dr.Item("GROUP"), dr.Item("EXPDATE"), Format(CBool(dr.Item("STATUS"))))
            End While
            dr.Dispose()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub



    Private Sub Btnlogout_Click(sender As Object, e As EventArgs) Handles Btnlogout.Click
        If MsgBox("Are you surelog out", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Me.Hide()
            Login.Show()
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged

        If CheckBox1.Checked = True Then
            Txtpassword.UseSystemPasswordChar = True
        Else
            Txtpassword.UseSystemPasswordChar = False

        End If
    End Sub

    Private Sub Btnshop_Click(sender As Object, e As EventArgs) Handles Btnshop.Click
        openchildform(New Adminshop)
    End Sub

    Private Sub Txtgmail_Leave(sender As Object, e As EventArgs) Handles Txtgmail.Leave
        Dim email As String = Txtgmail.Text.Trim()
        If Not Regex.IsMatch(email, "^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$") Then
            MessageBox.Show("Invalid email format.Please use example@domain.com format.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtgmail.Focus()
            Exit Sub
        End If
    End Sub

    Private Sub Txtpassword_Leave(sender As Object, e As EventArgs) Handles Txtpassword.Leave
        Dim Password As String = Txtpassword.Text.Trim()

        If Password.Length < 8 Then
            MessageBox.Show("Password must be at least 8 Characters long", "Invalid Length", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txtpassword.Focus()
            Exit Sub
        End If
    End Sub

    Private Sub btnsv_Click(sender As Object, e As EventArgs) Handles btnsv.Click
        Dim email As String = Txtgmail.Text.Trim()
        Dim firstname As String = Txtfirstname.Text.Trim()
        Dim lastname As String = Txtlastname.Text.Trim()
        Dim username As String = Txtcusid.Text.Trim()
        Dim password As String = Txtpassword.Text.Trim()

        If firstname = "" OrElse lastname = "" OrElse username = "" OrElse password = "" OrElse email = "" Then
            MessageBox.Show("Please enter all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

            Exit Sub
        End If
        Save()
        clear()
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