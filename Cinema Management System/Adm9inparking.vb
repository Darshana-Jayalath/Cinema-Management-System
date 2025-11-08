Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Ocsp

Public Class Adm9inparking
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Private Sub Adm9inparking_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Txtparkingid.ReadOnly = True
        getTransactionID()
        DGV_load()

    End Sub
    Public Sub DGV_load()
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM parking", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("Full_Name"), dr.Item("Parking_ID"), dr.Item("Contact_No"), dr.Item("Vehicle_Type"), dr.Item("Vehicle_No"), dr.Item("Color"), dr.Item("Section"), dr.Item("Date"), dr.Item("Cusid"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
    Private Sub getTransactionID()
        Try
            Dim trans As New Random
            Dim numbers As Integer = trans.Next(1, 1000000)
            Dim digitss As String = numbers.ToString("000000")
            Txtparkingid.Text = digitss
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub clear()
        TxtContactno.Clear()
        TxtfullName.Clear()
        Txtparkingid.Clear()
        Txtcusid.Clear()
        TxtvehicleNo.Text = ""
        Dtpdate.Value = Now
        Cmbcolor.Text = ""
        CmbSection.Text = ""
        Cmbvehicletype.Text = ""
        getTransactionID()
    End Sub

    Private Sub Btnupdate_Click(sender As Object, e As EventArgs) Handles Btnupdate.Click


        edit()


    End Sub

    Public Sub save()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("INSERT INTO `parking`(`Full_Name`, `Parking_ID`, `Contact_No`, `Vehicle_Type`, `Vehicle_No`, `Color`, `Section`, `Date`, `Cusid`) VALUES (@Full_Name,@Parking_ID,@Contact_No,@Vehicle_Type,@Vehicle_No,@Color,@Section,@Date,@Cusid)", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@Full_Name", TxtfullName.Text)
            cmd.Parameters.AddWithValue("@Parking_ID", Txtparkingid.Text)
            cmd.Parameters.AddWithValue("@Contact_No", TxtContactno.Text)
            cmd.Parameters.AddWithValue("@Vehicle_Type", Cmbvehicletype.Text)
            cmd.Parameters.AddWithValue("@Vehicle_No", TxtvehicleNo.Text)
            cmd.Parameters.AddWithValue("@Color", Cmbcolor.Text)
            cmd.Parameters.AddWithValue("@Section", CmbSection.Text)
            cmd.Parameters.AddWithValue("@Date", CDate(Dtpdate.Text))
            cmd.Parameters.AddWithValue("@Cusid", Txtcusid.Text)

            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MessageBox.Show("Record Save Success !", "CURD", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Record Save Falied !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
        clear()
    End Sub

    Private Sub btnsv_Click(sender As Object, e As EventArgs) Handles btnsv.Click


        Dim name As String = TxtfullName.Text.Trim()
        Dim contact As String = TxtContactno.Text.Trim()
        Dim parkinid As String = Txtparkingid.Text.Trim()
        Dim vT As String = Cmbvehicletype.Text.Trim()
        Dim Vn As String = TxtvehicleNo.Text.Trim()
        Dim sec As String = CmbSection.Text.Trim()
        Dim color As String = Cmbcolor.Text.Trim()
        Dim id As String = Txtcusid.Text.Trim()

        Dim dt As String = Dtpdate.Text.Trim()


        If id = "" OrElse name = "" OrElse contact = "" OrElse parkinid = "" OrElse Vn = "" OrElse vT = "" OrElse color = "" OrElse sec = "" OrElse dt = "" Then
            MessageBox.Show("Please enter all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If



        save()
        DGV_load()
    End Sub

    Public Sub edit()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("UPDATE `parking` SET `Full_Name`=@Full_Name,`Parking_ID`=@Parking_ID,`Contact_No`=@Contact_No,`Vehicle_Type`=@Vehicle_Type,`Vehicle_No`=@Vehicle_No,`Color`=@Color,`Section`=@Section,`Date`=@Date  WHERE `Cusid`=@Cusid  ", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@Full_Name", TxtfullName.Text)
            cmd.Parameters.AddWithValue("@Parking_ID", Txtparkingid.Text)
            cmd.Parameters.AddWithValue("@Contact_No", TxtContactno.Text)
            cmd.Parameters.AddWithValue("@Vehicle_Type", Cmbvehicletype.Text)
            cmd.Parameters.AddWithValue("@Vehicle_No", TxtvehicleNo.Text)
            cmd.Parameters.AddWithValue("@Color", Cmbcolor.Text)
            cmd.Parameters.AddWithValue("@Section", CmbSection.Text)
            cmd.Parameters.AddWithValue("@Date", CDate(Dtpdate.Text))
            cmd.Parameters.AddWithValue("@Cusid", Txtcusid.Text)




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

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        TxtfullName.Text = DataGridView1.CurrentRow.Cells(0).Value
        Txtparkingid.Text = DataGridView1.CurrentRow.Cells(1).Value
        TxtContactno.Text = DataGridView1.CurrentRow.Cells(2).Value
        Cmbvehicletype.Text = DataGridView1.CurrentRow.Cells(3).Value
        TxtvehicleNo.Text = DataGridView1.CurrentRow.Cells(4).Value
        Cmbcolor.Text = DataGridView1.CurrentRow.Cells(5).Value
        Cmbcolor.Text = DataGridView1.CurrentRow.Cells(6).Value
        Dtpdate.Text = DataGridView1.CurrentRow.Cells(7).Value
        Txtcusid.Text = DataGridView1.CurrentRow.Cells(8).Value

        btnsv.Enabled = False
    End Sub

    Private Sub Btnclear_Click(sender As Object, e As EventArgs)
        clear()
    End Sub


    Public Sub delete()
        If MsgBox("Are you sure Delete this record", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("DELETE FROM `parking` WHERE `Full_Name` =@Full_Name", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@Full_Name", TxtfullName.Text)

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

    Private Sub Btndelete_Click_1(sender As Object, e As EventArgs) Handles Btndelete.Click
        delete()
    End Sub

    Private Sub Txtsearch_TextChanged(sender As Object, e As EventArgs) Handles Txtsearch.TextChanged

        DataGridView1.Rows.Clear()

        Try
            conn.Open()
            '  Dim cmd As New MySqlCommand("UPDATE `parking` SET `Full_Name`=@Full_Name,`Parking_ID`=@Parking_ID,`Contact_No`=@Contact_No,`Vehicle_Type`=@Vehicle_Type,`Vehicle_No`=@Vehicle_No,`Color`=@Color,`Section`=@Section,`Date`=@Date  WHERE `Cusid`=@Cusid  ", conn)

            Dim cmd As New MySqlCommand("Select * From parking WHERE Full_Name like '%" & Txtsearch.Text & "%' OR Parking_ID like '%" & Txtsearch.Text & "%' OR Contact_No like '%" & Txtsearch.Text & "%' OR Vehicle_Type like '%" & Txtsearch.Text & "%' OR Vehicle_No like '%" & Txtsearch.Text & "%' OR Color like '%" & Txtsearch.Text & "%' OR Section like '%" & Txtsearch.Text & "%' OR Cusid like '%" & Txtsearch.Text & "%'", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("Full_Name"), dr.Item("Parking_ID"), dr.Item("Contact_No"), dr.Item("Vehicle_Type"), dr.Item("Vehicle_No"), dr.Item("Color"), dr.Item("total"), dr.Item("Section"), dr.Item("Date"), dr.Item("Section"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Cmbvehicletype_Leave(sender As Object, e As EventArgs) Handles Cmbvehicletype.Leave

        If Cmbvehicletype.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Vehicle Type .", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cmbvehicletype.Focus()
        End If
    End Sub

    Private Sub TxtvehicleNo_Leave(sender As Object, e As EventArgs) Handles TxtvehicleNo.Leave
        Dim pattern As String = "^[A-Z]{2,3}-\d{4}$"
        Dim regex As New Regex(pattern)

        ' Get the contact number from the TextBox
        Dim Vehi As String = TxtvehicleNo.Text.Trim()

        ' Validate the contact number
        If Not regex.IsMatch(Vehi) Then
            ' Invalid contact number
            MessageBox.Show("Please enter a valid Vehicle Numbert  Example pattern: ABC-1234 or AB-1234", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Optionally set focus back to the TextBox
            TxtContactno.Focus()
        End If
    End Sub

    Private Sub TxtContactno_Leave(sender As Object, e As EventArgs) Handles TxtContactno.Leave
        Dim pattern As String = "^(07[0-9]{8})$"
        Dim regex As New Regex(pattern)

        ' Get the contact number from the TextBox
        Dim contactNumber As String = TxtContactno.Text.Trim()

        ' Validate the contact number
        If Not regex.IsMatch(contactNumber) Then
            ' Invalid contact number
            MessageBox.Show("Please enter a valid contact number in the format 07XXXXXXXX.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Optionally set focus back to the TextBox
            TxtContactno.Focus()
        End If
    End Sub

    Private Sub CmbSection_Leave(sender As Object, e As EventArgs) Handles CmbSection.Leave
        If CmbSection.SelectedIndex = -1 Then
            ' No item is selected
            MessageBox.Show("Please select a Parking Section .", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Optionally set focus back to the ComboBox
            CmbSection.Focus()
        End If
    End Sub

    Private Sub Cmbcolor_Leave(sender As Object, e As EventArgs) Handles Cmbcolor.Leave
        If Cmbcolor.SelectedIndex = -1 Then
            ' No item is selected
            MessageBox.Show("Please select a Vehicle Color .", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Optionally set focus back to the ComboBox
            Cmbcolor.Focus()
        End If
    End Sub

    Private Sub TxtfullName_Leave(sender As Object, e As EventArgs) Handles TxtfullName.Leave
        Dim fn As String = TxtfullName.Text.Trim()
        If Not Regex.IsMatch(fn, "^[A-Za-z]+ [A-Za-z]+ [A-Za-z]+$") Then

            MessageBox.Show("Invalid Your  Full Name format. Please enter a name in the format: First Middle Last", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtfullName.Focus()
            Exit Sub
        End If

    End Sub
End Class