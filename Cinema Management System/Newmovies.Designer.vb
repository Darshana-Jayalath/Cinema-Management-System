<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Newmovies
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Newmovies))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Button1 = New Button()
        Btnminimize = New Button()
        Btnexit = New Button()
        Label14 = New Label()
        Label13 = New Label()
        Label12 = New Label()
        PictureBox1 = New PictureBox()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        BtnBook = New Button()
        Label8 = New Label()
        DateTimePicker1 = New DateTimePicker()
        cmbshowtimes = New ComboBox()
        cmbrawsox3 = New ComboBox()
        Label2 = New Label()
        cmbseatnumber = New ComboBox()
        cmbmoviename = New ComboBox()
        Txtamount = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label1 = New Label()
        Label15 = New Label()
        cmbday = New ComboBox()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Image = CType(resources.GetObject("Button1.Image"), Image)
        Button1.Location = New Point(12, 12)
        Button1.Name = "Button1"
        Button1.Size = New Size(53, 45)
        Button1.TabIndex = 96
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(1141, 12)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(53, 45)
        Btnminimize.TabIndex = 95
        Btnminimize.UseVisualStyleBackColor = False
        ' 
        ' Btnexit
        ' 
        Btnexit.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1200, 12)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(53, 45)
        Btnexit.TabIndex = 94
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.Black
        Label14.Font = New Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = Color.White
        Label14.Location = New Point(991, 287)
        Label14.Name = "Label14"
        Label14.Size = New Size(133, 47)
        Label14.TabIndex = 90
        Label14.Text = "00000"
        Label14.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.Black
        Label13.Font = New Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.White
        Label13.Location = New Point(852, 287)
        Label13.Name = "Label13"
        Label13.Size = New Size(144, 47)
        Label13.TabIndex = 89
        Label13.Text = "Ticket ID :"
        Label13.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.Black
        Label12.Font = New Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.White
        Label12.Location = New Point(593, 287)
        Label12.Name = "Label12"
        Label12.Size = New Size(253, 47)
        Label12.TabIndex = 88
        Label12.Text = "BOOKED SEATS"
        Label12.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(852, 337)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(272, 396)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 87
        PictureBox1.TabStop = False
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.Black
        Label11.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.White
        Label11.Location = New Point(593, 133)
        Label11.Name = "Label11"
        Label11.Size = New Size(1011, 72)
        Label11.TabIndex = 85
        Label11.Text = "Quick Book"
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.Black
        Label10.Font = New Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Red
        Label10.Location = New Point(262, 161)
        Label10.Name = "Label10"
        Label10.Size = New Size(164, 82)
        Label10.TabIndex = 84
        Label10.Text = "Max"
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.Black
        Label9.Font = New Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.White
        Label9.Location = New Point(111, 161)
        Label9.Name = "Label9"
        Label9.Size = New Size(172, 82)
        Label9.TabIndex = 83
        Label9.Text = "Cine"
        Label9.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' BtnBook
        ' 
        BtnBook.BackColor = Color.Black
        BtnBook.FlatAppearance.BorderSize = 0
        BtnBook.FlatStyle = FlatStyle.Flat
        BtnBook.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnBook.ForeColor = Color.White
        BtnBook.Location = New Point(262, 699)
        BtnBook.Name = "BtnBook"
        BtnBook.Size = New Size(195, 51)
        BtnBook.TabIndex = 82
        BtnBook.Text = "BOOK NOW"
        BtnBook.UseVisualStyleBackColor = False
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.White
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(231, 303)
        Label8.Name = "Label8"
        Label8.Size = New Size(259, 31)
        Label8.TabIndex = 81
        Label8.Text = "Full Name"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(231, 641)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(259, 27)
        DateTimePicker1.TabIndex = 80
        ' 
        ' cmbshowtimes
        ' 
        cmbshowtimes.FormattingEnabled = True
        cmbshowtimes.Items.AddRange(New Object() {""})
        cmbshowtimes.Location = New Point(231, 478)
        cmbshowtimes.Name = "cmbshowtimes"
        cmbshowtimes.Size = New Size(259, 28)
        cmbshowtimes.TabIndex = 79
        ' 
        ' cmbrawsox3
        ' 
        cmbrawsox3.FormattingEnabled = True
        cmbrawsox3.Items.AddRange(New Object() {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J"})
        cmbrawsox3.Location = New Point(414, 417)
        cmbrawsox3.Name = "cmbrawsox3"
        cmbrawsox3.Size = New Size(79, 28)
        cmbrawsox3.TabIndex = 78
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(328, 417)
        Label2.Name = "Label2"
        Label2.Size = New Size(81, 31)
        Label2.TabIndex = 77
        Label2.Text = "Raws :"
        ' 
        ' cmbseatnumber
        ' 
        cmbseatnumber.FormattingEnabled = True
        cmbseatnumber.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        cmbseatnumber.Location = New Point(231, 420)
        cmbseatnumber.Name = "cmbseatnumber"
        cmbseatnumber.Size = New Size(79, 28)
        cmbseatnumber.TabIndex = 76
        ' 
        ' cmbmoviename
        ' 
        cmbmoviename.FormattingEnabled = True
        cmbmoviename.Location = New Point(231, 366)
        cmbmoviename.Name = "cmbmoviename"
        cmbmoviename.Size = New Size(259, 28)
        cmbmoviename.TabIndex = 75
        ' 
        ' Txtamount
        ' 
        Txtamount.Location = New Point(231, 534)
        Txtamount.Multiline = True
        Txtamount.Name = "Txtamount"
        Txtamount.Size = New Size(259, 28)
        Txtamount.TabIndex = 74
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.White
        Label7.Location = New Point(42, 366)
        Label7.Name = "Label7"
        Label7.Size = New Size(186, 31)
        Label7.TabIndex = 73
        Label7.Text = "Movie Name     :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(42, 414)
        Label6.Name = "Label6"
        Label6.Size = New Size(184, 31)
        Label6.TabIndex = 72
        Label6.Text = "Seat Number    :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(42, 472)
        Label5.Name = "Label5"
        Label5.Size = New Size(186, 31)
        Label5.TabIndex = 71
        Label5.Text = "Show Time        :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(42, 528)
        Label4.Name = "Label4"
        Label4.Size = New Size(186, 31)
        Label4.TabIndex = 70
        Label4.Text = "Amount             :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(42, 637)
        Label3.Name = "Label3"
        Label3.Size = New Size(184, 31)
        Label3.TabIndex = 69
        Label3.Text = "Date                   :"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(42, 303)
        Label1.Name = "Label1"
        Label1.Size = New Size(183, 31)
        Label1.TabIndex = 68
        Label1.Text = "Customer ID     :"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.White
        Label15.Location = New Point(41, 581)
        Label15.Name = "Label15"
        Label15.Size = New Size(187, 31)
        Label15.TabIndex = 97
        Label15.Text = "Day                     :"
        ' 
        ' cmbday
        ' 
        cmbday.FormattingEnabled = True
        cmbday.Items.AddRange(New Object() {""})
        cmbday.Location = New Point(234, 587)
        cmbday.Name = "cmbday"
        cmbday.Size = New Size(259, 28)
        cmbday.TabIndex = 98
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle1.BackColor = Color.Black
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionForeColor = Color.Black
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = Color.Black
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        DataGridView1.Location = New Point(593, 337)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(253, 396)
        DataGridView1.TabIndex = 99
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Seat Number"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.ReadOnly = True
        Column1.Width = 80
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Raw"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.ReadOnly = True
        Column2.Width = 125
        ' 
        ' Newmovies
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        ClientSize = New Size(1265, 776)
        Controls.Add(DataGridView1)
        Controls.Add(cmbday)
        Controls.Add(Label15)
        Controls.Add(Button1)
        Controls.Add(Btnminimize)
        Controls.Add(Btnexit)
        Controls.Add(Label14)
        Controls.Add(Label13)
        Controls.Add(Label12)
        Controls.Add(PictureBox1)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(BtnBook)
        Controls.Add(Label8)
        Controls.Add(DateTimePicker1)
        Controls.Add(cmbshowtimes)
        Controls.Add(cmbrawsox3)
        Controls.Add(Label2)
        Controls.Add(cmbseatnumber)
        Controls.Add(cmbmoviename)
        Controls.Add(Txtamount)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Newmovies"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Newmovies"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents Btnexit As Button
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents BtnBook As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents cmbshowtimes As ComboBox
    Friend WithEvents cmbrawsox3 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbseatnumber As ComboBox
    Friend WithEvents cmbmoviename As ComboBox
    Friend WithEvents Txtamount As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents cmbday As ComboBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
End Class
