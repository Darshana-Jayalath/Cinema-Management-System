<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Adminbooking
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Adminbooking))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        DateTimePicker1 = New DateTimePicker()
        ComboBox4 = New ComboBox()
        ComboBox3 = New ComboBox()
        Label2 = New Label()
        ComboBox2 = New ComboBox()
        ComboBox1 = New ComboBox()
        txtprice = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label1 = New Label()
        Txtcusid = New TextBox()
        Label8 = New Label()
        Txtticketid = New TextBox()
        Label9 = New Label()
        Label15 = New Label()
        Txtsearch = New TextBox()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Txtnewmovie = New TextBox()
        Txtshowtime = New TextBox()
        Txtdayy = New TextBox()
        Btnadd = New Button()
        btndl = New Button()
        DataGridView2 = New DataGridView()
        Column9 = New DataGridViewTextBoxColumn()
        Column10 = New DataGridViewTextBoxColumn()
        Column11 = New DataGridViewTextBoxColumn()
        Btnget = New Button()
        Txtday = New ComboBox()
        Btnclear = New Button()
        Btndelete = New Button()
        Btnupdate = New Button()
        btnsv = New Button()
        Lbladmin = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(223, 366)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(259, 27)
        DateTimePicker1.TabIndex = 95
        ' 
        ' ComboBox4
        ' 
        ComboBox4.FormattingEnabled = True
        ComboBox4.Items.AddRange(New Object() {"18.00 .P.M", "8.00 .A.M", "7.00.P.M  "})
        ComboBox4.Location = New Point(223, 230)
        ComboBox4.Name = "ComboBox4"
        ComboBox4.Size = New Size(259, 28)
        ComboBox4.TabIndex = 94
        ' 
        ' ComboBox3
        ' 
        ComboBox3.FormattingEnabled = True
        ComboBox3.Items.AddRange(New Object() {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J"})
        ComboBox3.Location = New Point(403, 137)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(79, 28)
        ComboBox3.TabIndex = 93
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(320, 134)
        Label2.Name = "Label2"
        Label2.Size = New Size(81, 31)
        Label2.TabIndex = 92
        Label2.Text = "Raws :"
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        ComboBox2.Location = New Point(223, 137)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(79, 28)
        ComboBox2.TabIndex = 91
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Kung Fu Panda 4", "Deadpool & Wolverine", "Mad Max: Fury Road", "Shazam! Fury of the Gods", "Ra.One", "Avatar: The Last Airbender"})
        ComboBox1.Location = New Point(223, 89)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(259, 28)
        ComboBox1.TabIndex = 90
        ' 
        ' txtprice
        ' 
        txtprice.Location = New Point(223, 277)
        txtprice.Multiline = True
        txtprice.Name = "txtprice"
        txtprice.Size = New Size(259, 28)
        txtprice.TabIndex = 89
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(34, 89)
        Label7.Name = "Label7"
        Label7.Size = New Size(186, 31)
        Label7.TabIndex = 88
        Label7.Text = "Movie Name     :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(34, 131)
        Label6.Name = "Label6"
        Label6.Size = New Size(184, 31)
        Label6.TabIndex = 87
        Label6.Text = "Seat Number    :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(34, 224)
        Label5.Name = "Label5"
        Label5.Size = New Size(186, 31)
        Label5.TabIndex = 86
        Label5.Text = "Show Time        :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(34, 271)
        Label4.Name = "Label4"
        Label4.Size = New Size(186, 31)
        Label4.TabIndex = 85
        Label4.Text = "Amount             :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(34, 362)
        Label3.Name = "Label3"
        Label3.Size = New Size(184, 31)
        Label3.TabIndex = 84
        Label3.Text = "Date                   :"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(34, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(183, 31)
        Label1.TabIndex = 83
        Label1.Text = "Customer ID     :"
        ' 
        ' Txtcusid
        ' 
        Txtcusid.Location = New Point(223, 42)
        Txtcusid.Multiline = True
        Txtcusid.Name = "Txtcusid"
        Txtcusid.Size = New Size(259, 28)
        Txtcusid.TabIndex = 96
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(34, 315)
        Label8.Name = "Label8"
        Label8.Size = New Size(187, 31)
        Label8.TabIndex = 97
        Label8.Text = "Day                     :"
        ' 
        ' Txtticketid
        ' 
        Txtticketid.Location = New Point(223, 183)
        Txtticketid.Multiline = True
        Txtticketid.Name = "Txtticketid"
        Txtticketid.Size = New Size(259, 28)
        Txtticketid.TabIndex = 100
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(34, 177)
        Label9.Name = "Label9"
        Label9.Size = New Size(181, 31)
        Label9.TabIndex = 99
        Label9.Text = "Ticket ID           :"
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Label15.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.White
        Label15.Image = CType(resources.GetObject("Label15.Image"), Image)
        Label15.ImageAlign = ContentAlignment.MiddleRight
        Label15.Location = New Point(1310, 38)
        Label15.Name = "Label15"
        Label15.Size = New Size(155, 34)
        Label15.TabIndex = 155
        Label15.Text = "Search"
        Label15.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Txtsearch
        ' 
        Txtsearch.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtsearch.Location = New Point(516, 36)
        Txtsearch.Multiline = True
        Txtsearch.Name = "Txtsearch"
        Txtsearch.Size = New Size(770, 34)
        Txtsearch.TabIndex = 154
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridViewCellStyle1.ForeColor = Color.Black
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column6, Column7, Column8, Column5})
        DataGridView1.Location = New Point(516, 83)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(949, 495)
        DataGridView1.TabIndex = 153
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Customer_ID"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 70
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Movie_Name"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Seat_number"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 40
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Raws"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 40
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Amount"
        Column6.MinimumWidth = 6
        Column6.Name = "Column6"
        Column6.Width = 125
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "Day"
        Column7.MinimumWidth = 6
        Column7.Name = "Column7"
        Column7.Width = 125
        ' 
        ' Column8
        ' 
        Column8.HeaderText = "Date"
        Column8.MinimumWidth = 6
        Column8.Name = "Column8"
        Column8.Width = 125
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Show_Times"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.Width = 125
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(34, 577)
        Label10.Name = "Label10"
        Label10.Size = New Size(240, 31)
        Label10.TabIndex = 156
        Label10.Text = "New Movie Name     :"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(35, 672)
        Label11.Name = "Label11"
        Label11.Size = New Size(241, 31)
        Label11.TabIndex = 159
        Label11.Text = "Day                              :"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(35, 622)
        Label12.Name = "Label12"
        Label12.Size = New Size(240, 31)
        Label12.TabIndex = 158
        Label12.Text = "Show Time                 :"
        ' 
        ' Txtnewmovie
        ' 
        Txtnewmovie.Location = New Point(280, 577)
        Txtnewmovie.Multiline = True
        Txtnewmovie.Name = "Txtnewmovie"
        Txtnewmovie.Size = New Size(202, 28)
        Txtnewmovie.TabIndex = 160
        ' 
        ' Txtshowtime
        ' 
        Txtshowtime.Location = New Point(280, 628)
        Txtshowtime.Multiline = True
        Txtshowtime.Name = "Txtshowtime"
        Txtshowtime.Size = New Size(202, 28)
        Txtshowtime.TabIndex = 161
        ' 
        ' Txtdayy
        ' 
        Txtdayy.Location = New Point(280, 672)
        Txtdayy.Multiline = True
        Txtdayy.Name = "Txtdayy"
        Txtdayy.Size = New Size(201, 28)
        Txtdayy.TabIndex = 162
        ' 
        ' Btnadd
        ' 
        Btnadd.BackColor = Color.Turquoise
        Btnadd.FlatAppearance.BorderSize = 0
        Btnadd.FlatStyle = FlatStyle.Flat
        Btnadd.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnadd.ForeColor = Color.White
        Btnadd.Image = CType(resources.GetObject("Btnadd.Image"), Image)
        Btnadd.ImageAlign = ContentAlignment.MiddleLeft
        Btnadd.Location = New Point(532, 597)
        Btnadd.Name = "Btnadd"
        Btnadd.Size = New Size(122, 46)
        Btnadd.TabIndex = 164
        Btnadd.Text = "   Add"
        Btnadd.UseVisualStyleBackColor = False
        ' 
        ' btndl
        ' 
        btndl.BackColor = Color.Red
        btndl.FlatAppearance.BorderSize = 0
        btndl.FlatStyle = FlatStyle.Flat
        btndl.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btndl.ForeColor = Color.White
        btndl.Image = CType(resources.GetObject("btndl.Image"), Image)
        btndl.ImageAlign = ContentAlignment.MiddleLeft
        btndl.Location = New Point(532, 658)
        btndl.Name = "btndl"
        btndl.Size = New Size(122, 46)
        btndl.TabIndex = 165
        btndl.Text = "Delete"
        btndl.TextAlign = ContentAlignment.MiddleRight
        btndl.UseVisualStyleBackColor = False
        ' 
        ' DataGridView2
        ' 
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridViewCellStyle2.ForeColor = Color.Black
        DataGridView2.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        DataGridView2.BackgroundColor = Color.White
        DataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView2.Columns.AddRange(New DataGridViewColumn() {Column9, Column10, Column11})
        DataGridView2.Location = New Point(693, 588)
        DataGridView2.Name = "DataGridView2"
        DataGridView2.RowHeadersWidth = 51
        DataGridView2.Size = New Size(772, 116)
        DataGridView2.TabIndex = 166
        ' 
        ' Column9
        ' 
        Column9.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Column9.HeaderText = "New Movie Name"
        Column9.MinimumWidth = 6
        Column9.Name = "Column9"
        ' 
        ' Column10
        ' 
        Column10.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Column10.HeaderText = "Show Time"
        Column10.MinimumWidth = 6
        Column10.Name = "Column10"
        ' 
        ' Column11
        ' 
        Column11.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Column11.HeaderText = "Day"
        Column11.MinimumWidth = 6
        Column11.Name = "Column11"
        ' 
        ' Btnget
        ' 
        Btnget.BackColor = Color.Turquoise
        Btnget.FlatAppearance.BorderSize = 0
        Btnget.FlatStyle = FlatStyle.Flat
        Btnget.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnget.ForeColor = Color.White
        Btnget.Image = CType(resources.GetObject("Btnget.Image"), Image)
        Btnget.ImageAlign = ContentAlignment.MiddleLeft
        Btnget.Location = New Point(23, 488)
        Btnget.Name = "Btnget"
        Btnget.Size = New Size(169, 59)
        Btnget.TabIndex = 167
        Btnget.Text = "Get Ticket"
        Btnget.TextAlign = ContentAlignment.MiddleRight
        Btnget.UseVisualStyleBackColor = False
        ' 
        ' Txtday
        ' 
        Txtday.FormattingEnabled = True
        Txtday.Items.AddRange(New Object() {"2024/08/13", "2024/09/03", "2024/09/25", "2024/10/20", "2024/11/4", "2024/12/13"})
        Txtday.Location = New Point(222, 318)
        Txtday.Name = "Txtday"
        Txtday.Size = New Size(259, 28)
        Txtday.TabIndex = 168
        ' 
        ' Btnclear
        ' 
        Btnclear.BackColor = Color.Lime
        Btnclear.FlatAppearance.BorderSize = 0
        Btnclear.FlatStyle = FlatStyle.Flat
        Btnclear.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnclear.ForeColor = Color.White
        Btnclear.Image = CType(resources.GetObject("Btnclear.Image"), Image)
        Btnclear.ImageAlign = ContentAlignment.MiddleLeft
        Btnclear.Location = New Point(353, 488)
        Btnclear.Name = "Btnclear"
        Btnclear.Size = New Size(128, 59)
        Btnclear.TabIndex = 172
        Btnclear.Text = "    Clear"
        Btnclear.UseVisualStyleBackColor = False
        ' 
        ' Btndelete
        ' 
        Btndelete.BackColor = Color.Red
        Btndelete.FlatAppearance.BorderSize = 0
        Btndelete.FlatStyle = FlatStyle.Flat
        Btndelete.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btndelete.ForeColor = Color.White
        Btndelete.Image = CType(resources.GetObject("Btndelete.Image"), Image)
        Btndelete.ImageAlign = ContentAlignment.MiddleLeft
        Btndelete.Location = New Point(209, 408)
        Btndelete.Name = "Btndelete"
        Btndelete.Size = New Size(128, 59)
        Btndelete.TabIndex = 171
        Btndelete.Text = "Delete"
        Btndelete.TextAlign = ContentAlignment.MiddleRight
        Btndelete.UseVisualStyleBackColor = False
        ' 
        ' Btnupdate
        ' 
        Btnupdate.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        Btnupdate.FlatAppearance.BorderSize = 0
        Btnupdate.FlatStyle = FlatStyle.Flat
        Btnupdate.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnupdate.ForeColor = Color.White
        Btnupdate.Image = CType(resources.GetObject("Btnupdate.Image"), Image)
        Btnupdate.ImageAlign = ContentAlignment.MiddleLeft
        Btnupdate.Location = New Point(354, 408)
        Btnupdate.Name = "Btnupdate"
        Btnupdate.Size = New Size(128, 59)
        Btnupdate.TabIndex = 170
        Btnupdate.Text = "Update"
        Btnupdate.TextAlign = ContentAlignment.MiddleRight
        Btnupdate.UseVisualStyleBackColor = False
        ' 
        ' btnsv
        ' 
        btnsv.BackColor = Color.Blue
        btnsv.FlatAppearance.BorderSize = 0
        btnsv.FlatStyle = FlatStyle.Flat
        btnsv.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnsv.ForeColor = Color.White
        btnsv.Image = CType(resources.GetObject("btnsv.Image"), Image)
        btnsv.ImageAlign = ContentAlignment.MiddleLeft
        btnsv.Location = New Point(208, 488)
        btnsv.Name = "btnsv"
        btnsv.Size = New Size(128, 59)
        btnsv.TabIndex = 169
        btnsv.Text = "     Save"
        btnsv.UseVisualStyleBackColor = False
        ' 
        ' Lbladmin
        ' 
        Lbladmin.AutoSize = True
        Lbladmin.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbladmin.ForeColor = Color.Black
        Lbladmin.Location = New Point(23, 454)
        Lbladmin.Name = "Lbladmin"
        Lbladmin.Size = New Size(79, 31)
        Lbladmin.TabIndex = 173
        Lbladmin.Text = "Ticket"
        ' 
        ' Adminbooking
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        ClientSize = New Size(1815, 904)
        Controls.Add(Lbladmin)
        Controls.Add(Btnclear)
        Controls.Add(Btndelete)
        Controls.Add(Btnupdate)
        Controls.Add(btnsv)
        Controls.Add(Txtday)
        Controls.Add(Btnget)
        Controls.Add(DataGridView2)
        Controls.Add(btndl)
        Controls.Add(Btnadd)
        Controls.Add(Txtdayy)
        Controls.Add(Txtshowtime)
        Controls.Add(Txtnewmovie)
        Controls.Add(Label11)
        Controls.Add(Label12)
        Controls.Add(Label10)
        Controls.Add(Label15)
        Controls.Add(Txtsearch)
        Controls.Add(DataGridView1)
        Controls.Add(Txtticketid)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Txtcusid)
        Controls.Add(DateTimePicker1)
        Controls.Add(ComboBox4)
        Controls.Add(ComboBox3)
        Controls.Add(Label2)
        Controls.Add(ComboBox2)
        Controls.Add(ComboBox1)
        Controls.Add(txtprice)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Name = "Adminbooking"
        Text = "Adminbooking"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents ComboBox4 As ComboBox
    Friend WithEvents ComboBox3 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents txtprice As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Txtcusid As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Txtticketid As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Txtsearch As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Txtnewmovie As TextBox
    Friend WithEvents Txtshowtime As TextBox
    Friend WithEvents Txtdayy As TextBox
    Friend WithEvents Btnadd As Button
    Friend WithEvents btndl As Button
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents Btnget As Button
    Friend WithEvents Txtday As ComboBox
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DataGridViewTextBoxColumn
    Friend WithEvents Btnclear As Button
    Friend WithEvents Btndelete As Button
    Friend WithEvents Btnupdate As Button
    Friend WithEvents btnsv As Button
    Friend WithEvents Lbladmin As Label
End Class
