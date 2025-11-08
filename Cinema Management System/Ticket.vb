Imports System.Security.Cryptography
Imports System.Text
Imports MessagingToolkit.Barcode

Public Class Ticket
    Private Sub BtnBook_Click(sender As Object, e As EventArgs) Handles BtnBook.Click


        Dim bmp As New Bitmap(Panel1.Width, Panel1.Height)

        Panel1.DrawToBitmap(bmp, New Rectangle(0, 0, Panel1.Width, Panel1.Height))


        Using gr As Graphics = Graphics.FromImage(bmp)

            Dim f16b As New Font("Roboto", 18, FontStyle.Bold)
            Dim font As New Font("Roboto", 13, FontStyle.Bold)
            Dim brush As New SolidBrush(Color.White)

            Dim mt As String = "Movie: " & Lblmoviename.Text
            gr.DrawString(mt, f16b, Brushes.White, New PointF(170, 140))



            Dim Am As String = "Price: " & Lblprice.Text
            gr.DrawString(Am, font, brush, New PointF(180, 180))


            Dim Snu As String = SN.Text
            gr.DrawString(Snu, font, brush, New PointF(690, 30))


            Dim rw As String = Raws.Text
            gr.DrawString(rw, font, brush, New PointF(660, 30))

            Dim St As String = lblshowtime.Text
            gr.DrawString(St, font, brush, New PointF(340, 180))

            Dim Dy As String = Lblday.Text
            gr.DrawString(Dy, font, brush, New PointF(440, 180))


            gr.DrawImage(QR.Image, New Rectangle(640, 90, 100, 100))

            Dim Cusid As String = Lblcusid.Text
            gr.DrawString(Cusid, font, brush, New PointF(640, 220))

            Dim tk As String = Lblticketid.Text
            gr.DrawString(tk, font, brush, New PointF(640, 200))

        End Using


        Dim sd As New SaveFileDialog
        sd.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.Desktop
        sd.FileName = Lblcusid.Text
        sd.SupportMultiDottedExtensions = True
        sd.Filter = "PNG File|*.png"
        If sd.ShowDialog() = DialogResult.OK Then
            Try
                bmp.Save(sd.FileName, System.Drawing.Imaging.ImageFormat.Png)
            Catch ex As Exception

            End Try
        End If

    End Sub



    Private Sub Ticket_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Lblcusid.Text = Dekstop.Lblcustomer.Text

        Dim Generator As New MessagingToolkit.Barcode.BarcodeEncoder
        Generator.BackColor = Color.White
        '  Generator.ForeColor = Color.White
        Generator.IncludeLabel = True
        Generator.CustomLabel = Lblcusid.Text
        Try
            QR.Image = New Bitmap(Generator.Encode(MessagingToolkit.Barcode.BarcodeFormat.Code93, Lblcusid.Text))
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
    End Sub

    Private Sub Btnminimize_Click(sender As Object, e As EventArgs) Handles Btnminimize.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Application.Exit()
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        If Dekstop.Label4.Text = "Booked" Then
            Me.Hide()
            Dekstop.Show()
        ElseIf Adminbooking.Lbladmin.Text = "Ticket" Then
            Me.Hide()
            Admin.Show()

        End If
    End Sub
End Class