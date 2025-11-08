<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Admin))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        PanelMenu = New Panel()
        Btnshop = New Button()
        Btnlogout = New Button()
        Btnexit = New Button()
        Btnminimize = New Button()
        BtnParking = New Button()
        Btnregister = New Button()
        BtnReservation = New Button()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Panel4 = New Panel()
        PanelDekstop = New Panel()
        btnsv = New Button()
        Label15 = New Label()
        Txtsearch = New TextBox()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Btnclear = New Button()
        Btndelete = New Button()
        Btnupdate = New Button()
        Txtgmail = New TextBox()
        Label7 = New Label()
        Txtcusid = New TextBox()
        Label6 = New Label()
        Txtlastname = New TextBox()
        Label4 = New Label()
        CheckBox1 = New CheckBox()
        Txtpassword = New TextBox()
        Label3 = New Label()
        Txtfirstname = New TextBox()
        Label2 = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        PanelMenu.SuspendLayout()
        PanelDekstop.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PanelMenu
        ' 
        PanelMenu.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        PanelMenu.Controls.Add(Btnshop)
        PanelMenu.Controls.Add(Btnlogout)
        PanelMenu.Controls.Add(Btnexit)
        PanelMenu.Controls.Add(Btnminimize)
        PanelMenu.Controls.Add(BtnParking)
        PanelMenu.Controls.Add(Btnregister)
        PanelMenu.Controls.Add(BtnReservation)
        PanelMenu.Dock = DockStyle.Top
        PanelMenu.Location = New Point(0, 0)
        PanelMenu.Name = "PanelMenu"
        PanelMenu.Size = New Size(1883, 125)
        PanelMenu.TabIndex = 0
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
        Btnshop.Location = New Point(655, 24)
        Btnshop.Name = "Btnshop"
        Btnshop.Size = New Size(299, 60)
        Btnshop.TabIndex = 12
        Btnshop.Text = "          Shop"
        Btnshop.TextAlign = ContentAlignment.MiddleLeft
        Btnshop.UseVisualStyleBackColor = False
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
        Btnlogout.Location = New Point(1626, 24)
        Btnlogout.Name = "Btnlogout"
        Btnlogout.Size = New Size(128, 38)
        Btnlogout.TabIndex = 11
        Btnlogout.Text = "Log Out"
        Btnlogout.UseVisualStyleBackColor = False
        ' 
        ' Btnexit
        ' 
        Btnexit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Btnexit.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1818, 12)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(53, 45)
        Btnexit.TabIndex = 9
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Btnminimize.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(1769, 12)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(53, 45)
        Btnminimize.TabIndex = 10
        Btnminimize.UseVisualStyleBackColor = False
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
        BtnParking.Location = New Point(972, 24)
        BtnParking.Name = "BtnParking"
        BtnParking.Size = New Size(299, 60)
        BtnParking.TabIndex = 6
        BtnParking.Text = "          Parking"
        BtnParking.TextAlign = ContentAlignment.MiddleLeft
        BtnParking.UseVisualStyleBackColor = False
        ' 
        ' Btnregister
        ' 
        Btnregister.BackColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Btnregister.FlatAppearance.BorderSize = 0
        Btnregister.FlatStyle = FlatStyle.Flat
        Btnregister.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnregister.ForeColor = Color.White
        Btnregister.Image = My.Resources.Resources.add
        Btnregister.ImageAlign = ContentAlignment.MiddleLeft
        Btnregister.Location = New Point(25, 24)
        Btnregister.Name = "Btnregister"
        Btnregister.Size = New Size(299, 60)
        Btnregister.TabIndex = 4
        Btnregister.Text = "          Register"
        Btnregister.TextAlign = ContentAlignment.MiddleLeft
        Btnregister.UseVisualStyleBackColor = False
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
        BtnReservation.Location = New Point(341, 24)
        BtnReservation.Name = "BtnReservation"
        BtnReservation.Size = New Size(299, 60)
        BtnReservation.TabIndex = 5
        BtnReservation.Text = "          Reservation"
        BtnReservation.TextAlign = ContentAlignment.MiddleLeft
        BtnReservation.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel2.Dock = DockStyle.Left
        Panel2.Location = New Point(0, 125)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(25, 977)
        Panel2.TabIndex = 1
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel3.Dock = DockStyle.Bottom
        Panel3.Location = New Point(25, 1076)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1858, 26)
        Panel3.TabIndex = 2
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel4.Dock = DockStyle.Right
        Panel4.Location = New Point(1858, 125)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(25, 951)
        Panel4.TabIndex = 3
        ' 
        ' PanelDekstop
        ' 
        PanelDekstop.BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        PanelDekstop.Controls.Add(btnsv)
        PanelDekstop.Controls.Add(Label15)
        PanelDekstop.Controls.Add(Txtsearch)
        PanelDekstop.Controls.Add(DataGridView1)
        PanelDekstop.Controls.Add(Btnclear)
        PanelDekstop.Controls.Add(Btndelete)
        PanelDekstop.Controls.Add(Btnupdate)
        PanelDekstop.Controls.Add(Txtgmail)
        PanelDekstop.Controls.Add(Label7)
        PanelDekstop.Controls.Add(Txtcusid)
        PanelDekstop.Controls.Add(Label6)
        PanelDekstop.Controls.Add(Txtlastname)
        PanelDekstop.Controls.Add(Label4)
        PanelDekstop.Controls.Add(CheckBox1)
        PanelDekstop.Controls.Add(Txtpassword)
        PanelDekstop.Controls.Add(Label3)
        PanelDekstop.Controls.Add(Txtfirstname)
        PanelDekstop.Controls.Add(Label2)
        PanelDekstop.Dock = DockStyle.Fill
        PanelDekstop.Location = New Point(25, 125)
        PanelDekstop.Name = "PanelDekstop"
        PanelDekstop.Size = New Size(1833, 951)
        PanelDekstop.TabIndex = 4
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
        btnsv.Location = New Point(77, 619)
        btnsv.Name = "btnsv"
        btnsv.Size = New Size(128, 59)
        btnsv.TabIndex = 157
        btnsv.Text = "     Save"
        btnsv.UseVisualStyleBackColor = False
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Label15.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.White
        Label15.Image = CType(resources.GetObject("Label15.Image"), Image)
        Label15.ImageAlign = ContentAlignment.MiddleRight
        Label15.Location = New Point(1306, 80)
        Label15.Name = "Label15"
        Label15.Size = New Size(155, 34)
        Label15.TabIndex = 156
        Label15.Text = "Search"
        Label15.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Txtsearch
        ' 
        Txtsearch.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtsearch.Location = New Point(430, 80)
        Txtsearch.Multiline = True
        Txtsearch.Name = "Txtsearch"
        Txtsearch.Size = New Size(782, 34)
        Txtsearch.TabIndex = 145
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridViewCellStyle1.ForeColor = Color.Black
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5})
        DataGridView1.Location = New Point(430, 127)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1031, 551)
        DataGridView1.TabIndex = 144
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "First_Name"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Last_Name"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Customer_ID"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Email"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 150
        ' 
        ' Column5
        ' 
        Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Column5.HeaderText = "Password"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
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
        Btnclear.Location = New Point(239, 619)
        Btnclear.Name = "Btnclear"
        Btnclear.Size = New Size(128, 59)
        Btnclear.TabIndex = 143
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
        Btndelete.Location = New Point(77, 531)
        Btndelete.Name = "Btndelete"
        Btndelete.Size = New Size(128, 59)
        Btndelete.TabIndex = 142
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
        Btnupdate.Location = New Point(239, 531)
        Btnupdate.Name = "Btnupdate"
        Btnupdate.Size = New Size(128, 59)
        Btnupdate.TabIndex = 141
        Btnupdate.Text = "Update"
        Btnupdate.TextAlign = ContentAlignment.MiddleRight
        Btnupdate.UseVisualStyleBackColor = False
        ' 
        ' Txtgmail
        ' 
        Txtgmail.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtgmail.Location = New Point(78, 337)
        Txtgmail.Multiline = True
        Txtgmail.Name = "Txtgmail"
        Txtgmail.Size = New Size(265, 34)
        Txtgmail.TabIndex = 133
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Image = CType(resources.GetObject("Label7.Image"), Image)
        Label7.ImageAlign = ContentAlignment.MiddleLeft
        Label7.Location = New Point(112, 303)
        Label7.Name = "Label7"
        Label7.Size = New Size(100, 31)
        Label7.TabIndex = 132
        Label7.Text = "     Email"
        ' 
        ' Txtcusid
        ' 
        Txtcusid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtcusid.Location = New Point(78, 266)
        Txtcusid.Multiline = True
        Txtcusid.Name = "Txtcusid"
        Txtcusid.Size = New Size(265, 34)
        Txtcusid.TabIndex = 131
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Image = CType(resources.GetObject("Label6.Image"), Image)
        Label6.ImageAlign = ContentAlignment.MiddleLeft
        Label6.Location = New Point(112, 232)
        Label6.Name = "Label6"
        Label6.Size = New Size(174, 31)
        Label6.TabIndex = 130
        Label6.Text = "     Customer ID"
        ' 
        ' Txtlastname
        ' 
        Txtlastname.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtlastname.Location = New Point(78, 185)
        Txtlastname.Multiline = True
        Txtlastname.Name = "Txtlastname"
        Txtlastname.Size = New Size(265, 34)
        Txtlastname.TabIndex = 129
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Image = CType(resources.GetObject("Label4.Image"), Image)
        Label4.ImageAlign = ContentAlignment.MiddleLeft
        Label4.Location = New Point(112, 151)
        Label4.Name = "Label4"
        Label4.Size = New Size(153, 31)
        Label4.TabIndex = 128
        Label4.Text = "     Last Name"
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox1.Location = New Point(124, 466)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(162, 29)
        CheckBox1.TabIndex = 127
        CheckBox1.Text = "Show Password"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Txtpassword
        ' 
        Txtpassword.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtpassword.Location = New Point(78, 408)
        Txtpassword.Multiline = True
        Txtpassword.Name = "Txtpassword"
        Txtpassword.PasswordChar = "*"c
        Txtpassword.Size = New Size(265, 34)
        Txtpassword.TabIndex = 126
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Image = CType(resources.GetObject("Label3.Image"), Image)
        Label3.ImageAlign = ContentAlignment.MiddleLeft
        Label3.Location = New Point(112, 374)
        Label3.Name = "Label3"
        Label3.Size = New Size(142, 31)
        Label3.TabIndex = 125
        Label3.Text = "     Password"
        ' 
        ' Txtfirstname
        ' 
        Txtfirstname.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtfirstname.Location = New Point(78, 114)
        Txtfirstname.Multiline = True
        Txtfirstname.Name = "Txtfirstname"
        Txtfirstname.Size = New Size(265, 34)
        Txtfirstname.TabIndex = 124
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Image = CType(resources.GetObject("Label2.Image"), Image)
        Label2.ImageAlign = ContentAlignment.MiddleLeft
        Label2.Location = New Point(112, 80)
        Label2.Name = "Label2"
        Label2.Size = New Size(157, 31)
        Label2.TabIndex = 123
        Label2.Text = "     First Name"
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Admin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1883, 1102)
        Controls.Add(PanelDekstop)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(PanelMenu)
        FormBorderStyle = FormBorderStyle.None
        Name = "Admin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Admin"
        PanelMenu.ResumeLayout(False)
        PanelDekstop.ResumeLayout(False)
        PanelDekstop.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelMenu As Panel
    Friend WithEvents BtnParking As Button
    Friend WithEvents Btnregister As Button
    Friend WithEvents BtnReservation As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PanelDekstop As Panel
    Friend WithEvents Btnexit As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents Btnlogout As Button
    Friend WithEvents Txtgmail As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Txtcusid As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Txtlastname As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Txtpassword As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Txtfirstname As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Txtsearch As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label15 As Label
    Friend WithEvents Btnclear As Button
    Friend WithEvents Btndelete As Button
    Friend WithEvents Btnupdate As Button
    Friend WithEvents Btnshop As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents btnsv As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
