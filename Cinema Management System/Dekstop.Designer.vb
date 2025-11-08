<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dekstop
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dekstop))
        Panelmenu = New Panel()
        PictureBox5 = New PictureBox()
        BtnParking = New Button()
        Btnshop = New Button()
        BtnReservation = New Button()
        Btndashboard = New Button()
        Panel2 = New Panel()
        Panelbar = New Panel()
        Pbtitle = New PictureBox()
        Label1 = New Label()
        Lblcustomer = New Label()
        Lbltitle = New Label()
        Btnlogout = New Button()
        Btnmaxsimize = New Button()
        Btnexit = New Button()
        Btnminimize = New Button()
        Panel4 = New Panel()
        Panel5 = New Panel()
        PanelDekstop = New Panel()
        Label4 = New Label()
        lbel = New Label()
        Button3 = New Button()
        PictureBox4 = New PictureBox()
        Button2 = New Button()
        PictureBox3 = New PictureBox()
        Button1 = New Button()
        PictureBox2 = New PictureBox()
        BtnClear = New Button()
        PictureBox1 = New PictureBox()
        Lbltime = New Label()
        Lbldate = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Panelmenu.SuspendLayout()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panelbar.SuspendLayout()
        CType(Pbtitle, ComponentModel.ISupportInitialize).BeginInit()
        PanelDekstop.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panelmenu
        ' 
        Panelmenu.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Panelmenu.Controls.Add(PictureBox5)
        Panelmenu.Controls.Add(BtnParking)
        Panelmenu.Controls.Add(Btnshop)
        Panelmenu.Controls.Add(BtnReservation)
        Panelmenu.Controls.Add(Btndashboard)
        Panelmenu.Dock = DockStyle.Left
        Panelmenu.Location = New Point(0, 0)
        Panelmenu.Name = "Panelmenu"
        Panelmenu.Size = New Size(305, 1055)
        Panelmenu.TabIndex = 0
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(27, 33)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(245, 256)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 4
        PictureBox5.TabStop = False
        ' 
        ' BtnParking
        ' 
        BtnParking.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        BtnParking.FlatAppearance.BorderSize = 0
        BtnParking.FlatStyle = FlatStyle.Flat
        BtnParking.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnParking.ForeColor = Color.White
        BtnParking.Image = CType(resources.GetObject("BtnParking.Image"), Image)
        BtnParking.ImageAlign = ContentAlignment.MiddleLeft
        BtnParking.Location = New Point(0, 627)
        BtnParking.Name = "BtnParking"
        BtnParking.Size = New Size(299, 60)
        BtnParking.TabIndex = 3
        BtnParking.Text = "          Parking"
        BtnParking.TextAlign = ContentAlignment.MiddleLeft
        BtnParking.UseVisualStyleBackColor = False
        ' 
        ' Btnshop
        ' 
        Btnshop.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btnshop.FlatAppearance.BorderSize = 0
        Btnshop.FlatStyle = FlatStyle.Flat
        Btnshop.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnshop.ForeColor = Color.White
        Btnshop.Image = CType(resources.GetObject("Btnshop.Image"), Image)
        Btnshop.ImageAlign = ContentAlignment.MiddleLeft
        Btnshop.Location = New Point(0, 539)
        Btnshop.Name = "Btnshop"
        Btnshop.Size = New Size(299, 60)
        Btnshop.TabIndex = 2
        Btnshop.Text = "          Shop"
        Btnshop.TextAlign = ContentAlignment.MiddleLeft
        Btnshop.UseVisualStyleBackColor = False
        ' 
        ' BtnReservation
        ' 
        BtnReservation.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        BtnReservation.FlatAppearance.BorderSize = 0
        BtnReservation.FlatStyle = FlatStyle.Flat
        BtnReservation.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnReservation.ForeColor = Color.White
        BtnReservation.Image = CType(resources.GetObject("BtnReservation.Image"), Image)
        BtnReservation.ImageAlign = ContentAlignment.MiddleLeft
        BtnReservation.Location = New Point(3, 453)
        BtnReservation.Name = "BtnReservation"
        BtnReservation.Size = New Size(299, 60)
        BtnReservation.TabIndex = 1
        BtnReservation.Text = "          Reservation"
        BtnReservation.TextAlign = ContentAlignment.MiddleLeft
        BtnReservation.UseVisualStyleBackColor = False
        ' 
        ' Btndashboard
        ' 
        Btndashboard.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btndashboard.FlatAppearance.BorderSize = 0
        Btndashboard.FlatStyle = FlatStyle.Flat
        Btndashboard.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btndashboard.ForeColor = Color.White
        Btndashboard.Image = CType(resources.GetObject("Btndashboard.Image"), Image)
        Btndashboard.ImageAlign = ContentAlignment.MiddleLeft
        Btndashboard.Location = New Point(3, 372)
        Btndashboard.Name = "Btndashboard"
        Btndashboard.Size = New Size(299, 60)
        Btndashboard.TabIndex = 0
        Btndashboard.Text = "          Dashboard"
        Btndashboard.TextAlign = ContentAlignment.MiddleLeft
        Btndashboard.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel2.Controls.Add(Panelbar)
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(305, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1619, 60)
        Panel2.TabIndex = 1
        ' 
        ' Panelbar
        ' 
        Panelbar.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panelbar.Controls.Add(Pbtitle)
        Panelbar.Controls.Add(Label1)
        Panelbar.Controls.Add(Lblcustomer)
        Panelbar.Controls.Add(Lbltitle)
        Panelbar.Controls.Add(Btnlogout)
        Panelbar.Controls.Add(Btnmaxsimize)
        Panelbar.Controls.Add(Btnexit)
        Panelbar.Controls.Add(Btnminimize)
        Panelbar.Dock = DockStyle.Top
        Panelbar.Location = New Point(0, 0)
        Panelbar.Name = "Panelbar"
        Panelbar.Size = New Size(1619, 60)
        Panelbar.TabIndex = 2
        ' 
        ' Pbtitle
        ' 
        Pbtitle.Image = My.Resources.Resources.dashboard
        Pbtitle.Location = New Point(48, 19)
        Pbtitle.Name = "Pbtitle"
        Pbtitle.Size = New Size(32, 35)
        Pbtitle.SizeMode = PictureBoxSizeMode.StretchImage
        Pbtitle.TabIndex = 12
        Pbtitle.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Image = CType(resources.GetObject("Label1.Image"), Image)
        Label1.Location = New Point(851, 19)
        Label1.Name = "Label1"
        Label1.Size = New Size(44, 31)
        Label1.TabIndex = 11
        ' 
        ' Lblcustomer
        ' 
        Lblcustomer.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Lblcustomer.AutoSize = True
        Lblcustomer.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblcustomer.ForeColor = Color.White
        Lblcustomer.Location = New Point(892, 19)
        Lblcustomer.Name = "Lblcustomer"
        Lblcustomer.Size = New Size(117, 31)
        Lblcustomer.TabIndex = 10
        Lblcustomer.Text = "Customer"
        ' 
        ' Lbltitle
        ' 
        Lbltitle.AutoSize = True
        Lbltitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbltitle.ForeColor = Color.White
        Lbltitle.Location = New Point(86, 23)
        Lbltitle.Name = "Lbltitle"
        Lbltitle.Size = New Size(130, 31)
        Lbltitle.TabIndex = 5
        Lbltitle.Text = "Dashboard"
        ' 
        ' Btnlogout
        ' 
        Btnlogout.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Btnlogout.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btnlogout.FlatAppearance.BorderSize = 0
        Btnlogout.FlatStyle = FlatStyle.Flat
        Btnlogout.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnlogout.ForeColor = Color.White
        Btnlogout.ImageAlign = ContentAlignment.MiddleLeft
        Btnlogout.Location = New Point(1283, 12)
        Btnlogout.Name = "Btnlogout"
        Btnlogout.Size = New Size(128, 38)
        Btnlogout.TabIndex = 9
        Btnlogout.Text = "Log Out"
        Btnlogout.UseVisualStyleBackColor = False
        ' 
        ' Btnmaxsimize
        ' 
        Btnmaxsimize.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Btnmaxsimize.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Btnmaxsimize.FlatAppearance.BorderSize = 0
        Btnmaxsimize.FlatStyle = FlatStyle.Flat
        Btnmaxsimize.Image = CType(resources.GetObject("Btnmaxsimize.Image"), Image)
        Btnmaxsimize.Location = New Point(1497, 9)
        Btnmaxsimize.Name = "Btnmaxsimize"
        Btnmaxsimize.Size = New Size(53, 45)
        Btnmaxsimize.TabIndex = 7
        Btnmaxsimize.UseVisualStyleBackColor = False
        ' 
        ' Btnexit
        ' 
        Btnexit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Btnexit.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1556, 9)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(53, 45)
        Btnexit.TabIndex = 6
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Btnminimize.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(1438, 9)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(53, 45)
        Btnminimize.TabIndex = 8
        Btnminimize.UseVisualStyleBackColor = False
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel4.Dock = DockStyle.Bottom
        Panel4.Location = New Point(305, 995)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(1619, 60)
        Panel4.TabIndex = 3
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel5.Dock = DockStyle.Right
        Panel5.Location = New Point(1861, 60)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(63, 935)
        Panel5.TabIndex = 4
        ' 
        ' PanelDekstop
        ' 
        PanelDekstop.BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        PanelDekstop.Controls.Add(Label4)
        PanelDekstop.Controls.Add(lbel)
        PanelDekstop.Controls.Add(Button3)
        PanelDekstop.Controls.Add(PictureBox4)
        PanelDekstop.Controls.Add(Button2)
        PanelDekstop.Controls.Add(PictureBox3)
        PanelDekstop.Controls.Add(Button1)
        PanelDekstop.Controls.Add(PictureBox2)
        PanelDekstop.Controls.Add(BtnClear)
        PanelDekstop.Controls.Add(PictureBox1)
        PanelDekstop.Controls.Add(Lbltime)
        PanelDekstop.Controls.Add(Lbldate)
        PanelDekstop.Controls.Add(Label3)
        PanelDekstop.Controls.Add(Label2)
        PanelDekstop.Dock = DockStyle.Fill
        PanelDekstop.Location = New Point(305, 60)
        PanelDekstop.Name = "PanelDekstop"
        PanelDekstop.Size = New Size(1556, 935)
        PanelDekstop.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Black
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(1154, 220)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 41)
        Label4.TabIndex = 28
        Label4.Text = "Not Booked"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lbel
        ' 
        lbel.BackColor = Color.Black
        lbel.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbel.ForeColor = Color.White
        lbel.Location = New Point(1000, 220)
        lbel.Name = "lbel"
        lbel.Size = New Size(129, 41)
        lbel.TabIndex = 27
        lbel.Text = "Ticket"
        lbel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Black
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = Color.White
        Button3.Location = New Point(1046, 848)
        Button3.Name = "Button3"
        Button3.Size = New Size(284, 51)
        Button3.TabIndex = 26
        Button3.Text = "BOOK NEW MOVIE"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(1046, 466)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(284, 376)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 25
        PictureBox4.TabStop = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Black
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = Color.White
        Button2.Location = New Point(712, 848)
        Button2.Name = "Button2"
        Button2.Size = New Size(284, 51)
        Button2.TabIndex = 24
        Button2.Text = "BOOK NOW"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(712, 466)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(284, 376)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 23
        PictureBox3.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Black
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = Color.White
        Button1.Location = New Point(375, 848)
        Button1.Name = "Button1"
        Button1.Size = New Size(284, 51)
        Button1.TabIndex = 22
        Button1.Text = "BOOK NOW"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(375, 466)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(284, 376)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 21
        PictureBox2.TabStop = False
        ' 
        ' BtnClear
        ' 
        BtnClear.BackColor = Color.Black
        BtnClear.FlatAppearance.BorderSize = 0
        BtnClear.FlatStyle = FlatStyle.Flat
        BtnClear.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnClear.ForeColor = Color.White
        BtnClear.Location = New Point(48, 848)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(284, 51)
        BtnClear.TabIndex = 20
        BtnClear.Text = "BOOK NOW"
        BtnClear.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(48, 466)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(284, 376)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' Lbltime
        ' 
        Lbltime.AutoSize = True
        Lbltime.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold)
        Lbltime.Location = New Point(1064, 102)
        Lbltime.Name = "Lbltime"
        Lbltime.Size = New Size(109, 50)
        Lbltime.TabIndex = 3
        Lbltime.Text = "Time"
        ' 
        ' Lbldate
        ' 
        Lbldate.AutoSize = True
        Lbldate.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold)
        Lbldate.Location = New Point(1064, 40)
        Lbldate.Name = "Lbldate"
        Lbldate.Size = New Size(103, 50)
        Lbldate.TabIndex = 2
        Lbldate.Text = "Date"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 72F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(253, 82)
        Label3.Name = "Label3"
        Label3.Size = New Size(715, 159)
        Label3.TabIndex = 1
        Label3.Text = "WELLCOME"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Black", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(77, 280)
        Label2.Name = "Label2"
        Label2.Size = New Size(1206, 106)
        Label2.TabIndex = 0
        Label2.Text = " Cinema Management System"
        ' 
        ' Dekstop
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1924, 1055)
        Controls.Add(PanelDekstop)
        Controls.Add(Panel5)
        Controls.Add(Panel4)
        Controls.Add(Panel2)
        Controls.Add(Panelmenu)
        FormBorderStyle = FormBorderStyle.None
        Name = "Dekstop"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dekstop"
        Panelmenu.ResumeLayout(False)
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panelbar.ResumeLayout(False)
        Panelbar.PerformLayout()
        CType(Pbtitle, ComponentModel.ISupportInitialize).EndInit()
        PanelDekstop.ResumeLayout(False)
        PanelDekstop.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panelmenu As Panel
    Friend WithEvents Btndashboard As Button
    Friend WithEvents BtnParking As Button
    Friend WithEvents Btnshop As Button
    Friend WithEvents BtnReservation As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panelbar As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Btnmaxsimize As Button
    Friend WithEvents Btnexit As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents Btnlogout As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Lblcustomer As Label
    Friend WithEvents Lbltitle As Label
    Friend WithEvents PanelDekstop As Panel
    Friend WithEvents Pbtitle As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Lbltime As Label
    Friend WithEvents Lbldate As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Button2 As Button
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents BtnClear As Button
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents lbel As Label
    Friend WithEvents Label4 As Label

End Class
