Imports System.Drawing.Text
Imports System.Runtime.InteropServices

Public Class Dekstop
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
        Lbltitle.Text = childform.Text
    End Sub
    Private Sub Dekstop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Lblcustomer.Text = Login.Txtcustomerid.Text

        Lbldate.Text = DateString
        Lbltime.Text = TimeString

    End Sub

    Private Sub Dekstop_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If WindowState = FormWindowState.Maximized Then
            FormBorderStyle = FormBorderStyle.None
        Else
            FormBorderStyle = FormBorderStyle.Sizable
        End If
    End Sub


    Private Sub Panelbar_Paint(sender As Object, e As PaintEventArgs) Handles Panelbar.Paint

    End Sub

    Private Sub Btndashboard_Click(sender As Object, e As EventArgs) Handles Btndashboard.Click
        If currentChildform IsNot Nothing Then
            currentChildform.Close()
        End If
        Lbltitle.Text = "Dashboard"
        Pbtitle.Image = Cinema_Management_System.My.Resources.dashboard
    End Sub

    Private Sub BtnReservation_Click(sender As Object, e As EventArgs) Handles BtnReservation.Click
        openchildform(New Reservation)
        Pbtitle.Image = Cinema_Management_System.My.Resources.counter
    End Sub

    Private Sub Btnshop_Click(sender As Object, e As EventArgs) Handles Btnshop.Click
        If Label4.Text = "Not Booked" Then
            MessageBox.Show("Please Book a Ticket and Save", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        Else
            openchildform(New Shop)
            Pbtitle.Image = Cinema_Management_System.My.Resources.shopping_cart__1_
        End If

    End Sub

    Private Sub BtnParking_Click(sender As Object, e As EventArgs) Handles BtnParking.Click
        If Label4.Text = "Not Booked" Then
            MessageBox.Show("Please Book a Ticket and Save", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        Else
            openchildform(New Parking)
            Pbtitle.Image = Cinema_Management_System.My.Resources.parking_sign__1_
        End If

    End Sub

    Private Sub Btnmaxsimize_Click(sender As Object, e As EventArgs) Handles Btnmaxsimize.Click
        If WindowState = FormWindowState.Normal Then
            WindowState = WindowState.Maximized
        Else
            WindowState = FormWindowState.Normal
        End If
    End Sub

    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        Me.Hide()
        Application.Exit()
    End Sub

    Private Sub Btnminimize_Click(sender As Object, e As EventArgs) Handles Btnminimize.Click
        WindowState = FormWindowState.Minimized
    End Sub
    'drag form
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()

    End Sub
    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(ByVal hwnd As System.IntPtr, v As Long, ByVal wMsg As Integer, ByVal wParam As Integer)

    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        openchildform(New Reservation)
        Pbtitle.Image = Cinema_Management_System.My.Resources.counter
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        openchildform(New Reservation)
        Pbtitle.Image = Cinema_Management_System.My.Resources.counter
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        openchildform(New Reservation)
        Pbtitle.Image = Cinema_Management_System.My.Resources.counter
    End Sub

    Private Sub Panelmenu_Paint(sender As Object, e As PaintEventArgs) Handles Panelmenu.Paint

    End Sub

    Private Sub PanelDekstop_Paint(sender As Object, e As PaintEventArgs) Handles PanelDekstop.Paint

    End Sub

    Private Sub Btnlogout_Click(sender As Object, e As EventArgs) Handles Btnlogout.Click
        If MsgBox("Are you surelog out", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Me.Hide()
            Login.Show()
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Newmovies.Show()
    End Sub

    Private Sub lblticket_Click(sender As Object, e As EventArgs)

    End Sub
End Class
