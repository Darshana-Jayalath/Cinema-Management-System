Imports System.Drawing.Printing
Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports Mysqlx.Crud


Public Class Shop
    Dim WithEvents PD As New PrintDocument
    Dim PPD As New PrintPreviewDialog
    Dim longpaper As Integer

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=Cinema_Management_System")
    Dim i As Integer
    Dim dr As MySqlDataReader


    Sub changelongpaper()
        Dim rowcount As Integer
        Longpaper = 0
        rowcount = DataGridView1.Rows.Count
        Longpaper = rowcount * 15
        Longpaper = Longpaper + 400
    End Sub


    Private Sub Shop_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Lblcusid.Text = Dekstop.Lblcustomer.Text

        Lbldate.Text = DateString
        Lbltime.Text = TimeString

        getTransactionID()
        GenerateInvoiceNo()
        Txttrans.ReadOnly = True
        Txttotal.ReadOnly = True
    End Sub

    Public Shared Function GetUniqueKey(ByVal maxSize As Integer) As String
        Dim chars As Char() = New Char(61) {}
        chars = "123456789".ToCharArray()
        Dim data As Byte() = New Byte(0) {}
        Dim crypto As New RNGCryptoServiceProvider()
        crypto.GetNonZeroBytes(data)
        data = New Byte(maxSize - 1) {}
        crypto.GetNonZeroBytes(data)
        Dim result As New StringBuilder(maxSize)
        For Each b As Byte In data
            result.Append(chars(b Mod (chars.Length)))
        Next
        Return result.ToString()
    End Function
    Private Sub GenerateInvoiceNo()
        Lblinvoice.Text = "INV-" & GetUniqueKey(8)
    End Sub

    Private Sub getTransactionID()
        Try
            Dim trans As New Random
            Dim numbers As Integer = trans.Next(1, 1000000)
            Dim digitss As String = numbers.ToString("000000")
            Txttrans.Text = digitss
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Txtquantity_TextChanged(sender As Object, e As EventArgs) Handles Txtquantity.TextChanged
        Txttotal.Text = Val(Txtquantity.Text) * Val(Cmbprice.Text)
    End Sub

    Private Sub Cmbfoodcategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmbfoodcategory.SelectedIndexChanged
        If Cmbfoodcategory.Text = "SNACKS" Then
            Cmbfoodname.Items.Clear()
            Cmbfoodname.Text = ""
            Cmbfoodname.Items.Add("Daritos")
            Cmbfoodname.Items.Add("Cheetos")
            Cmbfoodname.Items.Add("Munchies")
            Cmbfoodname.Items.Add("Welch's")
            Cmbfoodname.Items.Add("Lay's")
            Cmbfoodname.Items.Add("Tikka Chees")
            Cmbfoodname.Items.Add("Tikka TipiTip")
            Cmbfoodname.Items.Add("My POP")

        ElseIf Cmbfoodcategory.Text = "DRINKS" Then
            Cmbfoodname.Items.Clear()
            Cmbfoodname.Text = ""
            Cmbfoodname.Items.Add("7 UP 1l")
            Cmbfoodname.Items.Add("Pepsi")
            Cmbfoodname.Items.Add("Sprite")
            Cmbfoodname.Items.Add("Necto")
            Cmbfoodname.Items.Add("Fanta 1l")
            Cmbfoodname.Items.Add("Coca Cola")
            Cmbfoodname.Items.Add("Fanta 500ml")
            Cmbfoodname.Items.Add("Soda")

        ElseIf Cmbfoodcategory.Text = "OTHERS" Then
            Cmbfoodname.Items.Clear()
            Cmbfoodname.Text = ""
            Cmbfoodname.Items.Add("PopCorn")
            Cmbfoodname.Items.Add("Chips")
            Cmbfoodname.Items.Add("Burger N")
            Cmbfoodname.Items.Add("Burger L")
            Cmbfoodname.Items.Add("PopCorn 1 Bucket")
            Cmbfoodname.Items.Add("PopCorn 2 Bucket")
            Cmbfoodname.Items.Add("PopCorn 3 Bucket")
            Cmbfoodname.Items.Add("PopCorn Special")

        End If
    End Sub

    Private Sub clear()
        Cmbfoodcategory.Text = ""
        Cmbfoodname.Text = ""
        Cmbprice.Text = ""
        Txtquantity.Clear()
        Txttotal.Clear()
        'getTransactionID()
    End Sub

    Private Sub refresh()
        Cmbfoodcategory.Text = ""
        Cmbfoodname.Text = ""
        Cmbprice.Text = ""
        Txtquantity.Clear()
        Txttotal.Clear()
        getTransactionID()
        GenerateInvoiceNo()
        DataGridView1.Rows.Clear()
    End Sub

    Private Sub Cmbfoodname_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmbfoodname.SelectedIndexChanged
        If Cmbfoodname.Text = "Daritos" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("200")

        ElseIf Cmbfoodname.Text = "Cheetos" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")

        ElseIf Cmbfoodname.Text = "Munchies" Then
            Cmbprice.Items.Clear()
            Cmbprice.Items.Add("100")

        ElseIf Cmbfoodname.Text = "Welch's" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("50")

        ElseIf Cmbfoodname.Text = "Lay's" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("200")

        ElseIf Cmbfoodname.Text = "Tikka Chees" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")

        ElseIf Cmbfoodname.Text = "Tikka TipiTip" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")

        ElseIf Cmbfoodname.Text = "My POP" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("50")



        ElseIf Cmbfoodname.Text = "7 UP 1l" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("200")


        ElseIf Cmbfoodname.Text = "Pepsi" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")


        ElseIf Cmbfoodname.Text = "Sprite" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")

        ElseIf Cmbfoodname.Text = "Necto" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("200")


        ElseIf Cmbfoodname.Text = "Fanta 1l" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")


        ElseIf Cmbfoodname.Text = "Coca Cola" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")


        ElseIf Cmbfoodname.Text = "Fanta 500ml" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")


        ElseIf Cmbfoodname.Text = "Soda" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("50")






        ElseIf Cmbfoodname.Text = "PopCorn" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")

        ElseIf Cmbfoodname.Text = "Chips" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")


        ElseIf Cmbfoodname.Text = "Burger N" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("200")

        ElseIf Cmbfoodname.Text = "Burger L" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("300")

        ElseIf Cmbfoodname.Text = "PopCorn 1 Bucket" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("50")

        ElseIf Cmbfoodname.Text = "PopCorn 2 Bucket" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")

        ElseIf Cmbfoodname.Text = "PopCorn 3 Bucket" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("150")

        ElseIf Cmbfoodname.Text = "PopCorn Special" Then
            Cmbprice.Items.Clear()
            Cmbprice.Text = ""
            Cmbprice.Items.Add("100")
        End If
    End Sub

    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click

        Dim trans As String = Txttrans.Text.Trim()
        Dim category As String = Cmbfoodcategory.Text.Trim()
        Dim name As String = Cmbfoodname.Text.Trim()
        Dim Price As String = Cmbprice.Text.Trim()
        Dim Qt As String = Txtquantity.Text.Trim()
        Dim total As String = Txttotal.Text.Trim()

        If trans = "" OrElse category = "" OrElse name = "" OrElse Price = "" OrElse Qt = "" OrElse total = "" Then
            MessageBox.Show("Please enter all required fields.", "REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        ' Add a new row to DataGridView
        DataGridView1.Rows.Add(Cmbfoodcategory.Text, Cmbfoodname.Text, Cmbprice.Text, Txtquantity.Text, Txttotal.Text)
        save()
        ' Optionally, clear the input fields after adding the row
        Cmbfoodcategory.Text = ""
        Cmbfoodname.Text = ""
        Cmbprice.Text = ""
        Txtquantity.Clear()
        Txttotal.Clear()

    End Sub

    Public Sub save()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("INSERT INTO `shop`(`cusid`, `trans`, `invoice`, `category`, `name`, `price`, `quantity`, `total`, `date`) VALUES (@cusid,@trans,@invoice,@category,@name,@price,@quantity,@total,@date)", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@cusid", Lblcusid.Text)
            cmd.Parameters.AddWithValue("@trans", Txttrans.Text)
            cmd.Parameters.AddWithValue("@invoice", Lblinvoice.Text)
            cmd.Parameters.AddWithValue("@category", Cmbfoodcategory.Text)
            cmd.Parameters.AddWithValue("@name", Cmbfoodname.Text)
            cmd.Parameters.AddWithValue("@price", Cmbprice.Text)
            cmd.Parameters.AddWithValue("@quantity", Txtquantity.Text)
            cmd.Parameters.AddWithValue("@total", Txttotal.Text)
            cmd.Parameters.AddWithValue("@date", CDate(Lbldate.Text))

            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MessageBox.Show("Item Add Success !", "ADD", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Item Add Falied !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
        clear()
    End Sub


    Public Sub delete()

        Try
                conn.Open()
                Dim cmd As New MySqlCommand("DELETE FROM `shop` WHERE `trans` =@trans", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@trans", Txttrans.Text)

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Item Remove Success !", "REMOVE", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Item Remove Falied !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                conn.Close()
            End Try
            clear()
        '  DGV_load()

        Return


    End Sub

    Public Sub DGV_load()
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM shop", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("category"), dr.Item("name"), dr.Item("price"), dr.Item("quantity"), dr.Item("total"))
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
    Private Sub Btnupdate_Click(sender As Object, e As EventArgs) Handles Btnupdate.Click
        refresh()
    End Sub

    Private Sub Btndelete_Click(sender As Object, e As EventArgs) Handles Btndelete.Click
        If MsgBox("Are you sure Remove this Item", MsgBoxStyle.Question + vbYesNo) = vbYes Then

            DataGridView1.Rows.RemoveAt(DataGridView1.SelectedRows(0).Index)
            delete()
        End If


    End Sub

    Private Sub PD_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PD.PrintPage

        Dim f8 As New Font("Calibri", 8, FontStyle.Regular)
        Dim f10 As New Font("Calibri", 10, FontStyle.Regular)
        Dim f10b As New Font("Calibri", 10, FontStyle.Bold)
        Dim f14 As New Font("Calibri", 14, FontStyle.Bold)

        Dim leftmargin As Integer = PD.DefaultPageSettings.Margins.Left
        Dim centermargin As Integer = PD.DefaultPageSettings.PaperSize.Width / 2
        Dim rightmargin As Integer = PD.DefaultPageSettings.PaperSize.Width

        'font alignment
        Dim right As New StringFormat
        Dim center As New StringFormat
        right.Alignment = StringAlignment.Far
        center.Alignment = StringAlignment.Center

        Dim line As String
        line = "---------------------------------------------------------------------"
        e.Graphics.DrawString("CineMax Shopiing", f14, Brushes.Black, centermargin, 5, center)
        e.Graphics.DrawString("5/Road/colombo", f10, Brushes.Black, centermargin, 25, center)
        e.Graphics.DrawString("Tel: +94789830495", f8, Brushes.Black, centermargin, 40, center)

        e.Graphics.DrawString("Invoice ID", f8, Brushes.Black, 0, 60)
        e.Graphics.DrawString(":", f8, Brushes.Black, 50, 60)
        e.Graphics.DrawString(Lblinvoice.Text, f8, Brushes.Black, 70, 60)

        e.Graphics.DrawString("Customer ID", f8, Brushes.Black, 0, 75)
        e.Graphics.DrawString(":", f8, Brushes.Black, 50, 75)
        e.Graphics.DrawString(Lblcusid.Text, f8, Brushes.Black, 70, 75)

        e.Graphics.DrawString(Lbldate.Text, f8, Brushes.Black, 0, 90)

        e.Graphics.DrawString(line, f8, Brushes.Black, 0, 100)


        Dim height As Integer 'DGV Position
        Dim i As Long
        DataGridView1.AllowUserToAddRows = False
        For row As Integer = 0 To DataGridView1.RowCount - 1
            height += 15
            e.Graphics.DrawString(DataGridView1.Rows(row).Cells(3).Value.ToString, f10, Brushes.Black, 0, 100 + height)
            e.Graphics.DrawString(DataGridView1.Rows(row).Cells(0).Value.ToString, f10, Brushes.Black, 50, 100 + height)
            e.Graphics.DrawString(DataGridView1.Rows(row).Cells(1).Value.ToString, f10, Brushes.Black, 130, 100 + height)
            i = DataGridView1.Rows(row).Cells(2).Value
            DataGridView1.Rows(row).Cells(2).Value = Format(i, "##,##0")
            e.Graphics.DrawString(DataGridView1.Rows(row).Cells(2).Value.ToString, f10, Brushes.Black, rightmargin, 100 + height, right)
        Next

        Dim height2 As Integer
        height2 = 110 + height
        sumprice() 'call the sumprice function
        e.Graphics.DrawString(line, f8, Brushes.Black, 0, height2)
        e.Graphics.DrawString("Total: " & Format(t_price, "##,##0"), f10b, Brushes.Black, rightmargin, 15 + height2, right)
        e.Graphics.DrawString(t_qty, f10b, Brushes.Black, 0, 15 + height2)

        e.Graphics.DrawString("~ Thanks for shopping ~", f10b, Brushes.Black, centermargin, 40 + height2, center)
        e.Graphics.DrawString("~ CineMax Shopping~", f10b, Brushes.Black, centermargin, 55 + height2, center)

    End Sub

    Dim t_price As Long
    Dim t_qty As Long

    Sub sumprice()
        Dim countprice As Long = 0
        For rowitem As Long = 0 To DataGridView1.RowCount - 1
            countprice = countprice + Val(DataGridView1.Rows(rowitem).Cells(2).Value * Val(DataGridView1.Rows(rowitem).Cells(3).Value))
        Next
        t_price = countprice

        Dim countqty As Long
        For rowitem As Long = 0 To DataGridView1.RowCount - 1
            countqty = countqty + Val(DataGridView1.Rows(rowitem).Cells(3).Value)
        Next
        t_qty = countqty
    End Sub



    Private Sub Btngenerate_Click(sender As Object, e As EventArgs) Handles Btngenerate.Click
        changelongpaper()
        PPD.Document = PD
        PPD.ShowDialog()
    End Sub

    Private Sub PD_BeginPrint(sender As Object, e As PrintEventArgs) Handles PD.BeginPrint
        Dim pagesetup As New PageSettings
        pagesetup.PaperSize = New PaperSize("Custom", 250, longpaper)
        PD.DefaultPageSettings = pagesetup
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        Dim d = DataGridView1.SelectedRows(0)
        Cmbfoodcategory.Text = d.Cells(0).Value.ToString
        Cmbfoodname.Text = d.Cells(1).Value.ToString
        Cmbprice.Text = d.Cells(2).Value.ToString
        Txtquantity.Text = d.Cells(3).Value.ToString
        Txttotal.Text = d.Cells(4).Value.ToString
    End Sub
End Class