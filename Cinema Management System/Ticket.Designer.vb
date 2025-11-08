<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Ticket
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Ticket))
        Panel1 = New Panel()
        QR = New PictureBox()
        Lblticketid = New Label()
        Raws = New Label()
        SN = New Label()
        Lblprice = New Label()
        Lblday = New Label()
        Lblcusid = New Label()
        lblshowtime = New Label()
        Lblmoviename = New Label()
        PictureBox1 = New PictureBox()
        BtnBook = New Button()
        Panel2 = New Panel()
        Button2 = New Button()
        Button1 = New Button()
        Btnminimize = New Button()
        Btnexit = New Button()
        Panel1.SuspendLayout()
        CType(QR, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        Panel1.Controls.Add(QR)
        Panel1.Controls.Add(Lblticketid)
        Panel1.Controls.Add(Raws)
        Panel1.Controls.Add(SN)
        Panel1.Controls.Add(Lblprice)
        Panel1.Controls.Add(Lblday)
        Panel1.Controls.Add(Lblcusid)
        Panel1.Controls.Add(lblshowtime)
        Panel1.Controls.Add(Lblmoviename)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(116, 117)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(904, 336)
        Panel1.TabIndex = 0
        ' 
        ' QR
        ' 
        QR.BackColor = Color.Black
        QR.Location = New Point(740, 118)
        QR.Name = "QR"
        QR.Size = New Size(93, 109)
        QR.TabIndex = 92
        QR.TabStop = False
        ' 
        ' Lblticketid
        ' 
        Lblticketid.AutoSize = True
        Lblticketid.BackColor = Color.Black
        Lblticketid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblticketid.ForeColor = Color.White
        Lblticketid.Location = New Point(740, 246)
        Lblticketid.Name = "Lblticketid"
        Lblticketid.Size = New Size(82, 25)
        Lblticketid.TabIndex = 91
        Lblticketid.Text = "Ticket id"
        ' 
        ' Raws
        ' 
        Raws.AutoSize = True
        Raws.BackColor = Color.Black
        Raws.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Raws.ForeColor = Color.White
        Raws.Location = New Point(740, 47)
        Raws.Name = "Raws"
        Raws.Size = New Size(26, 31)
        Raws.TabIndex = 90
        Raws.Text = "F"
        ' 
        ' SN
        ' 
        SN.AutoSize = True
        SN.BackColor = Color.Black
        SN.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SN.ForeColor = Color.White
        SN.Location = New Point(786, 47)
        SN.Name = "SN"
        SN.Size = New Size(36, 31)
        SN.TabIndex = 89
        SN.Text = "10"
        ' 
        ' Lblprice
        ' 
        Lblprice.AutoSize = True
        Lblprice.BackColor = Color.Black
        Lblprice.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblprice.ForeColor = Color.White
        Lblprice.Location = New Point(226, 236)
        Lblprice.Name = "Lblprice"
        Lblprice.Size = New Size(65, 31)
        Lblprice.TabIndex = 88
        Lblprice.Text = "Price"
        ' 
        ' Lblday
        ' 
        Lblday.AutoSize = True
        Lblday.BackColor = Color.Black
        Lblday.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblday.ForeColor = Color.White
        Lblday.Location = New Point(506, 236)
        Lblday.Name = "Lblday"
        Lblday.Size = New Size(55, 31)
        Lblday.TabIndex = 87
        Lblday.Text = "Day"
        ' 
        ' Lblcusid
        ' 
        Lblcusid.AutoSize = True
        Lblcusid.BackColor = Color.Black
        Lblcusid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblcusid.ForeColor = Color.White
        Lblcusid.Location = New Point(740, 282)
        Lblcusid.Name = "Lblcusid"
        Lblcusid.Size = New Size(114, 25)
        Lblcusid.TabIndex = 86
        Lblcusid.Text = "Customer id"
        ' 
        ' lblshowtime
        ' 
        lblshowtime.AutoSize = True
        lblshowtime.BackColor = Color.Black
        lblshowtime.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblshowtime.ForeColor = Color.White
        lblshowtime.Location = New Point(372, 236)
        lblshowtime.Name = "lblshowtime"
        lblshowtime.Size = New Size(128, 31)
        lblshowtime.TabIndex = 85
        lblshowtime.Text = "Show Time"
        ' 
        ' Lblmoviename
        ' 
        Lblmoviename.AutoSize = True
        Lblmoviename.BackColor = Color.Black
        Lblmoviename.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblmoviename.ForeColor = Color.White
        Lblmoviename.Location = New Point(277, 145)
        Lblmoviename.Name = "Lblmoviename"
        Lblmoviename.Size = New Size(223, 46)
        Lblmoviename.TabIndex = 84
        Lblmoviename.Text = "Movie Name" & vbCrLf
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(904, 336)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 83
        PictureBox1.TabStop = False
        ' 
        ' BtnBook
        ' 
        BtnBook.BackColor = Color.Black
        BtnBook.FlatAppearance.BorderSize = 0
        BtnBook.FlatStyle = FlatStyle.Flat
        BtnBook.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnBook.ForeColor = Color.White
        BtnBook.Image = CType(resources.GetObject("BtnBook.Image"), Image)
        BtnBook.ImageAlign = ContentAlignment.MiddleLeft
        BtnBook.Location = New Point(411, 474)
        BtnBook.Name = "BtnBook"
        BtnBook.Size = New Size(169, 51)
        BtnBook.TabIndex = 77
        BtnBook.Text = "Get Ticket"
        BtnBook.TextAlign = ContentAlignment.MiddleRight
        BtnBook.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Panel2.Controls.Add(Button2)
        Panel2.Controls.Add(Button1)
        Panel2.Controls.Add(Btnminimize)
        Panel2.Controls.Add(Btnexit)
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1071, 66)
        Panel2.TabIndex = 78
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Image = CType(resources.GetObject("Button2.Image"), Image)
        Button2.Location = New Point(12, 12)
        Button2.Name = "Button2"
        Button2.Size = New Size(43, 45)
        Button2.TabIndex = 82
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Image = CType(resources.GetObject("Button1.Image"), Image)
        Button1.Location = New Point(-459, 6)
        Button1.Name = "Button1"
        Button1.Size = New Size(53, 45)
        Button1.TabIndex = 81
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(957, 12)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(43, 45)
        Btnminimize.TabIndex = 80
        Btnminimize.UseVisualStyleBackColor = False
        ' 
        ' Btnexit
        ' 
        Btnexit.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1006, 12)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(53, 45)
        Btnexit.TabIndex = 79
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Ticket
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1071, 581)
        Controls.Add(Panel2)
        Controls.Add(BtnBook)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Ticket"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Ticket"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(QR, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnBook As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Lblticketid As Label
    Friend WithEvents Raws As Label
    Friend WithEvents SN As Label
    Friend WithEvents Lblprice As Label
    Friend WithEvents Lblday As Label
    Friend WithEvents Lblcusid As Label
    Friend WithEvents lblshowtime As Label
    Friend WithEvents Lblmoviename As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents Btnexit As Button
    Friend WithEvents QR As PictureBox
    Friend WithEvents Button2 As Button
End Class
