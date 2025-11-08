<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Adminshop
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Adminshop))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Shop = New TabControl()
        TabPage1 = New TabPage()
        Label21 = New Label()
        Txtsearch = New TextBox()
        Btnclear = New Button()
        dl = New Button()
        up = New Button()
        Label20 = New Label()
        Label19 = New Label()
        Label18 = New Label()
        Label13 = New Label()
        Label12 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label10 = New Label()
        DateTimePicker1 = New DateTimePicker()
        tt = New TextBox()
        Qt = New TextBox()
        price = New ComboBox()
        fname = New ComboBox()
        fcategory = New ComboBox()
        invoice = New TextBox()
        trans = New TextBox()
        cusid = New TextBox()
        DataGridView1 = New DataGridView()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Column9 = New DataGridViewTextBoxColumn()
        Column10 = New DataGridViewTextBoxColumn()
        Column11 = New DataGridViewTextBoxColumn()
        Column12 = New DataGridViewTextBoxColumn()
        Column13 = New DataGridViewTextBoxColumn()
        Column14 = New DataGridViewTextBoxColumn()
        TabPage2 = New TabPage()
        Label15 = New Label()
        Label16 = New Label()
        Label17 = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Lbldate = New Label()
        Lbltime = New Label()
        Panel3 = New Panel()
        Lblcusid = New TextBox()
        bl = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Txttrans = New TextBox()
        Cmbfoodname = New ComboBox()
        Cmbfoodcategory = New ComboBox()
        Txttotal = New TextBox()
        Cmbprice = New ComboBox()
        Txtquantity = New TextBox()
        Panel4 = New Panel()
        Lblinvoice = New Label()
        Label14 = New Label()
        DataGridView2 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Btngenerate = New Button()
        Btndelete = New Button()
        Btnupdate = New Button()
        Btnadd = New Button()
        Label11 = New Label()
        PictureBox1 = New PictureBox()
        PrintDocument1 = New Printing.PrintDocument()
        Shop.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Shop
        ' 
        Shop.Appearance = TabAppearance.Buttons
        Shop.Controls.Add(TabPage1)
        Shop.Controls.Add(TabPage2)
        Shop.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Shop.Location = New Point(12, 12)
        Shop.Name = "Shop"
        Shop.SelectedIndex = 0
        Shop.Size = New Size(1505, 705)
        Shop.TabIndex = 0
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        TabPage1.Controls.Add(Label21)
        TabPage1.Controls.Add(Txtsearch)
        TabPage1.Controls.Add(Btnclear)
        TabPage1.Controls.Add(dl)
        TabPage1.Controls.Add(up)
        TabPage1.Controls.Add(Label20)
        TabPage1.Controls.Add(Label19)
        TabPage1.Controls.Add(Label18)
        TabPage1.Controls.Add(Label13)
        TabPage1.Controls.Add(Label12)
        TabPage1.Controls.Add(Label3)
        TabPage1.Controls.Add(Label2)
        TabPage1.Controls.Add(Label1)
        TabPage1.Controls.Add(Label10)
        TabPage1.Controls.Add(DateTimePicker1)
        TabPage1.Controls.Add(tt)
        TabPage1.Controls.Add(Qt)
        TabPage1.Controls.Add(price)
        TabPage1.Controls.Add(fname)
        TabPage1.Controls.Add(fcategory)
        TabPage1.Controls.Add(invoice)
        TabPage1.Controls.Add(trans)
        TabPage1.Controls.Add(cusid)
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TabPage1.Location = New Point(4, 43)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1497, 658)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Shop History"
        ' 
        ' Label21
        ' 
        Label21.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Label21.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label21.ForeColor = Color.White
        Label21.Image = CType(resources.GetObject("Label21.Image"), Image)
        Label21.ImageAlign = ContentAlignment.MiddleRight
        Label21.Location = New Point(1315, 28)
        Label21.Name = "Label21"
        Label21.Size = New Size(155, 34)
        Label21.TabIndex = 178
        Label21.Text = "Search"
        Label21.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Txtsearch
        ' 
        Txtsearch.Location = New Point(510, 31)
        Txtsearch.Name = "Txtsearch"
        Txtsearch.Size = New Size(773, 31)
        Txtsearch.TabIndex = 177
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
        Btnclear.Location = New Point(329, 572)
        Btnclear.Name = "Btnclear"
        Btnclear.Size = New Size(128, 59)
        Btnclear.TabIndex = 176
        Btnclear.Text = "    Clear"
        Btnclear.UseVisualStyleBackColor = False
        ' 
        ' dl
        ' 
        dl.BackColor = Color.Red
        dl.FlatAppearance.BorderSize = 0
        dl.FlatStyle = FlatStyle.Flat
        dl.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dl.ForeColor = Color.White
        dl.Image = CType(resources.GetObject("dl.Image"), Image)
        dl.ImageAlign = ContentAlignment.MiddleLeft
        dl.Location = New Point(163, 492)
        dl.Name = "dl"
        dl.Size = New Size(128, 59)
        dl.TabIndex = 175
        dl.Text = "Delete"
        dl.TextAlign = ContentAlignment.MiddleRight
        dl.UseVisualStyleBackColor = False
        ' 
        ' up
        ' 
        up.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        up.FlatAppearance.BorderSize = 0
        up.FlatStyle = FlatStyle.Flat
        up.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        up.ForeColor = Color.White
        up.Image = CType(resources.GetObject("up.Image"), Image)
        up.ImageAlign = ContentAlignment.MiddleLeft
        up.Location = New Point(329, 492)
        up.Name = "up"
        up.Size = New Size(128, 59)
        up.TabIndex = 174
        up.Text = "Update"
        up.TextAlign = ContentAlignment.MiddleRight
        up.UseVisualStyleBackColor = False
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label20.Location = New Point(52, 445)
        Label20.Name = "Label20"
        Label20.Size = New Size(64, 31)
        Label20.TabIndex = 26
        Label20.Text = "Date"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(52, 397)
        Label19.Name = "Label19"
        Label19.Size = New Size(67, 31)
        Label19.TabIndex = 25
        Label19.Text = "Total"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(52, 349)
        Label18.Name = "Label18"
        Label18.Size = New Size(108, 31)
        Label18.TabIndex = 24
        Label18.Text = "Quantity"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(52, 143)
        Label13.Name = "Label13"
        Label13.Size = New Size(129, 31)
        Label13.TabIndex = 23
        Label13.Text = "Invoice No"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(52, 198)
        Label12.Name = "Label12"
        Label12.Size = New Size(171, 31)
        Label12.TabIndex = 22
        Label12.Text = "Food Category"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(52, 251)
        Label3.Name = "Label3"
        Label3.Size = New Size(137, 31)
        Label3.TabIndex = 21
        Label3.Text = "Food Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(52, 301)
        Label2.Name = "Label2"
        Label2.Size = New Size(67, 31)
        Label2.TabIndex = 20
        Label2.Text = "Price"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(52, 92)
        Label1.Name = "Label1"
        Label1.Size = New Size(167, 31)
        Label1.TabIndex = 19
        Label1.Text = "Transaction ID"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(52, 42)
        Label10.Name = "Label10"
        Label10.Size = New Size(147, 31)
        Label10.TabIndex = 18
        Label10.Text = "Customer ID"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(244, 445)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(213, 31)
        DateTimePicker1.TabIndex = 10
        ' 
        ' tt
        ' 
        tt.Location = New Point(244, 397)
        tt.Name = "tt"
        tt.Size = New Size(213, 31)
        tt.TabIndex = 9
        ' 
        ' Qt
        ' 
        Qt.Location = New Point(244, 349)
        Qt.Name = "Qt"
        Qt.Size = New Size(213, 31)
        Qt.TabIndex = 8
        ' 
        ' price
        ' 
        price.FormattingEnabled = True
        price.Items.AddRange(New Object() {"50", "100", "150", "200", "250", "300"})
        price.Location = New Point(244, 299)
        price.Name = "price"
        price.Size = New Size(213, 33)
        price.TabIndex = 7
        ' 
        ' fname
        ' 
        fname.FormattingEnabled = True
        fname.Items.AddRange(New Object() {"Daritos", "Cheetos", "Munchies", "Welch's", "Lay's", "Tikka Chees", "Tikka TipiTip", "My POP", "", "7 UP 1l", "Pepsi", "Sprite", "Necto", " Fanta 1l", "Coca Cola", "", "PopCorn", "Chips", "Burger N", "Burger L", "PopCorn 1 Bucket", "PopCorn 2 Bucket", "PopCorn 3 Bucket", "PopCorn Special", "Fanta 500ml", "Soda"})
        fname.Location = New Point(244, 249)
        fname.Name = "fname"
        fname.Size = New Size(213, 33)
        fname.TabIndex = 6
        ' 
        ' fcategory
        ' 
        fcategory.FormattingEnabled = True
        fcategory.Items.AddRange(New Object() {"SNACKS", "DRINKS", "OTHERS"})
        fcategory.Location = New Point(244, 200)
        fcategory.Name = "fcategory"
        fcategory.Size = New Size(213, 33)
        fcategory.TabIndex = 5
        ' 
        ' invoice
        ' 
        invoice.Location = New Point(244, 145)
        invoice.Name = "invoice"
        invoice.Size = New Size(213, 31)
        invoice.TabIndex = 4
        ' 
        ' trans
        ' 
        trans.Location = New Point(244, 92)
        trans.Name = "trans"
        trans.Size = New Size(213, 31)
        trans.TabIndex = 3
        ' 
        ' cusid
        ' 
        cusid.Location = New Point(244, 42)
        cusid.Name = "cusid"
        cusid.Size = New Size(213, 31)
        cusid.TabIndex = 1
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridViewCellStyle1.ForeColor = Color.Black
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.BackgroundColor = Color.White
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column6, Column7, Column8, Column9, Column10, Column11, Column12, Column13, Column14})
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Window
        DataGridViewCellStyle3.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        DataGridView1.DefaultCellStyle = DataGridViewCellStyle3
        DataGridView1.EditMode = DataGridViewEditMode.EditOnF2
        DataGridView1.Location = New Point(510, 92)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(960, 546)
        DataGridView1.TabIndex = 0
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Customer_Id"
        Column6.MinimumWidth = 6
        Column6.Name = "Column6"
        Column6.Width = 125
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "Transaction_Id"
        Column7.MinimumWidth = 6
        Column7.Name = "Column7"
        Column7.Width = 125
        ' 
        ' Column8
        ' 
        Column8.HeaderText = "Invoice No"
        Column8.MinimumWidth = 6
        Column8.Name = "Column8"
        Column8.Width = 125
        ' 
        ' Column9
        ' 
        Column9.HeaderText = "Food Category"
        Column9.MinimumWidth = 6
        Column9.Name = "Column9"
        Column9.Width = 180
        ' 
        ' Column10
        ' 
        Column10.HeaderText = "Food Name"
        Column10.MinimumWidth = 6
        Column10.Name = "Column10"
        Column10.Width = 125
        ' 
        ' Column11
        ' 
        Column11.HeaderText = "Price"
        Column11.MinimumWidth = 6
        Column11.Name = "Column11"
        Column11.Width = 70
        ' 
        ' Column12
        ' 
        Column12.HeaderText = "Quantity"
        Column12.MinimumWidth = 6
        Column12.Name = "Column12"
        Column12.Width = 50
        ' 
        ' Column13
        ' 
        Column13.HeaderText = "Total"
        Column13.MinimumWidth = 6
        Column13.Name = "Column13"
        Column13.Width = 125
        ' 
        ' Column14
        ' 
        Column14.HeaderText = "Day"
        Column14.MinimumWidth = 6
        Column14.Name = "Column14"
        Column14.Width = 125
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(Label15)
        TabPage2.Controls.Add(Label16)
        TabPage2.Controls.Add(Label17)
        TabPage2.Controls.Add(Panel1)
        TabPage2.Controls.Add(PictureBox1)
        TabPage2.Location = New Point(4, 43)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1497, 658)
        TabPage2.TabIndex = 1
        TabPage2.Text = "New Receipt"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.Black
        Label15.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold)
        Label15.ForeColor = Color.White
        Label15.Location = New Point(353, 20)
        Label15.Name = "Label15"
        Label15.Size = New Size(161, 42)
        Label15.TabIndex = 7
        Label15.Text = "OTHERS"
        ' 
        ' Label16
        ' 
        Label16.BackColor = Color.Black
        Label16.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold)
        Label16.ForeColor = Color.White
        Label16.Location = New Point(193, 20)
        Label16.Name = "Label16"
        Label16.Size = New Size(137, 42)
        Label16.TabIndex = 6
        Label16.Text = "DRINKS"
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.Black
        Label17.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold)
        Label17.ForeColor = Color.White
        Label17.Location = New Point(23, 20)
        Label17.Name = "Label17"
        Label17.Size = New Size(137, 42)
        Label17.TabIndex = 5
        Label17.Text = "SNACKS"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(Label11)
        Panel1.Location = New Point(558, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(918, 646)
        Panel1.TabIndex = 2
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(Lbldate)
        Panel2.Controls.Add(Lbltime)
        Panel2.Controls.Add(Panel3)
        Panel2.Controls.Add(Panel4)
        Panel2.Controls.Add(DataGridView2)
        Panel2.Controls.Add(Btngenerate)
        Panel2.Controls.Add(Btndelete)
        Panel2.Controls.Add(Btnupdate)
        Panel2.Controls.Add(Btnadd)
        Panel2.Location = New Point(3, 41)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(912, 602)
        Panel2.TabIndex = 181
        ' 
        ' Lbldate
        ' 
        Lbldate.BackColor = Color.White
        Lbldate.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Lbldate.ForeColor = Color.Black
        Lbldate.Location = New Point(737, 467)
        Lbldate.Name = "Lbldate"
        Lbldate.Size = New Size(160, 44)
        Lbldate.TabIndex = 187
        Lbldate.Text = "Date"
        Lbldate.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Lbltime
        ' 
        Lbltime.BackColor = Color.White
        Lbltime.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Lbltime.ForeColor = Color.Black
        Lbltime.Location = New Point(737, 515)
        Lbltime.Name = "Lbltime"
        Lbltime.Size = New Size(160, 44)
        Lbltime.TabIndex = 185
        Lbltime.Text = "Time"
        Lbltime.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel3.Controls.Add(Lblcusid)
        Panel3.Controls.Add(bl)
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(Txttrans)
        Panel3.Controls.Add(Cmbfoodname)
        Panel3.Controls.Add(Cmbfoodcategory)
        Panel3.Controls.Add(Txttotal)
        Panel3.Controls.Add(Cmbprice)
        Panel3.Controls.Add(Txtquantity)
        Panel3.Location = New Point(13, 18)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(884, 170)
        Panel3.TabIndex = 179
        ' 
        ' Lblcusid
        ' 
        Lblcusid.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Lblcusid.Location = New Point(684, 44)
        Lblcusid.Name = "Lblcusid"
        Lblcusid.Size = New Size(175, 30)
        Lblcusid.TabIndex = 12
        ' 
        ' bl
        ' 
        bl.AutoSize = True
        bl.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        bl.ForeColor = Color.White
        bl.Location = New Point(684, 11)
        bl.Name = "bl"
        bl.Size = New Size(147, 31)
        bl.TabIndex = 180
        bl.Text = "Customer ID"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.White
        Label9.Location = New Point(467, 11)
        Label9.Name = "Label9"
        Label9.Size = New Size(137, 31)
        Label9.TabIndex = 11
        Label9.Text = "Food Name"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.White
        Label8.Location = New Point(248, 10)
        Label8.Name = "Label8"
        Label8.Size = New Size(171, 31)
        Label8.TabIndex = 10
        Label8.Text = "Food Category"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.White
        Label7.Location = New Point(467, 92)
        Label7.Name = "Label7"
        Label7.Size = New Size(67, 31)
        Label7.TabIndex = 9
        Label7.Text = "Total"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(248, 92)
        Label6.Name = "Label6"
        Label6.Size = New Size(134, 31)
        Label6.TabIndex = 8
        Label6.Text = "Quantity(s)"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(29, 91)
        Label5.Name = "Label5"
        Label5.Size = New Size(67, 31)
        Label5.TabIndex = 7
        Label5.Text = "Price"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(29, 11)
        Label4.Name = "Label4"
        Label4.Size = New Size(167, 31)
        Label4.TabIndex = 6
        Label4.Text = "Transaction ID"
        ' 
        ' Txttrans
        ' 
        Txttrans.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Txttrans.Location = New Point(29, 45)
        Txttrans.Name = "Txttrans"
        Txttrans.Size = New Size(175, 30)
        Txttrans.TabIndex = 5
        ' 
        ' Cmbfoodname
        ' 
        Cmbfoodname.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Cmbfoodname.FormattingEnabled = True
        Cmbfoodname.Location = New Point(467, 44)
        Cmbfoodname.Name = "Cmbfoodname"
        Cmbfoodname.Size = New Size(175, 31)
        Cmbfoodname.TabIndex = 4
        ' 
        ' Cmbfoodcategory
        ' 
        Cmbfoodcategory.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Cmbfoodcategory.FormattingEnabled = True
        Cmbfoodcategory.Items.AddRange(New Object() {"SNACKS", "DRINKS", "OTHERS"})
        Cmbfoodcategory.Location = New Point(248, 44)
        Cmbfoodcategory.Name = "Cmbfoodcategory"
        Cmbfoodcategory.Size = New Size(175, 31)
        Cmbfoodcategory.TabIndex = 3
        ' 
        ' Txttotal
        ' 
        Txttotal.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Txttotal.Location = New Point(467, 126)
        Txttotal.Name = "Txttotal"
        Txttotal.Size = New Size(175, 30)
        Txttotal.TabIndex = 2
        ' 
        ' Cmbprice
        ' 
        Cmbprice.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Cmbprice.FormattingEnabled = True
        Cmbprice.Items.AddRange(New Object() {"5"})
        Cmbprice.Location = New Point(29, 125)
        Cmbprice.Name = "Cmbprice"
        Cmbprice.Size = New Size(175, 31)
        Cmbprice.TabIndex = 1
        ' 
        ' Txtquantity
        ' 
        Txtquantity.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Txtquantity.Location = New Point(248, 125)
        Txtquantity.Name = "Txtquantity"
        Txtquantity.Size = New Size(175, 30)
        Txtquantity.TabIndex = 0
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel4.Controls.Add(Lblinvoice)
        Panel4.Controls.Add(Label14)
        Panel4.Location = New Point(13, 485)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(215, 81)
        Panel4.TabIndex = 181
        ' 
        ' Lblinvoice
        ' 
        Lblinvoice.AutoSize = True
        Lblinvoice.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblinvoice.ForeColor = Color.White
        Lblinvoice.Location = New Point(16, 38)
        Lblinvoice.Name = "Lblinvoice"
        Lblinvoice.Size = New Size(141, 31)
        Lblinvoice.TabIndex = 178
        Lblinvoice.Text = "Invoice No :"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = Color.White
        Label14.Location = New Point(17, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(141, 31)
        Label14.TabIndex = 177
        Label14.Text = "Invoice No :"
        ' 
        ' DataGridView2
        ' 
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridViewCellStyle4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridView2.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        DataGridView2.BackgroundColor = Color.White
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = SystemColors.Control
        DataGridViewCellStyle5.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle5.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = DataGridViewTriState.True
        DataGridView2.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        DataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView2.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5})
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = SystemColors.Window
        DataGridViewCellStyle6.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle6.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.False
        DataGridView2.DefaultCellStyle = DataGridViewCellStyle6
        DataGridView2.Location = New Point(13, 217)
        DataGridView2.Name = "DataGridView2"
        DataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = SystemColors.Control
        DataGridViewCellStyle7.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle7.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = DataGridViewTriState.True
        DataGridView2.RowHeadersDefaultCellStyle = DataGridViewCellStyle7
        DataGridView2.RowHeadersWidth = 51
        DataGridView2.Size = New Size(674, 243)
        DataGridView2.TabIndex = 14
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Food Category"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Food Name"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Price"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Quantity"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 80
        ' 
        ' Column5
        ' 
        Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Column5.HeaderText = "Total"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        ' 
        ' Btngenerate
        ' 
        Btngenerate.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Btngenerate.FlatAppearance.BorderSize = 0
        Btngenerate.FlatStyle = FlatStyle.Flat
        Btngenerate.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btngenerate.ForeColor = Color.White
        Btngenerate.Location = New Point(261, 497)
        Btngenerate.Name = "Btngenerate"
        Btngenerate.Size = New Size(421, 69)
        Btngenerate.TabIndex = 180
        Btngenerate.Text = "Generate Receipt"
        Btngenerate.UseVisualStyleBackColor = False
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
        Btndelete.Location = New Point(740, 302)
        Btndelete.Name = "Btndelete"
        Btndelete.Size = New Size(141, 59)
        Btndelete.TabIndex = 179
        Btndelete.Text = "Remove"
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
        Btnupdate.Location = New Point(740, 401)
        Btnupdate.Name = "Btnupdate"
        Btnupdate.Size = New Size(141, 59)
        Btnupdate.TabIndex = 178
        Btnupdate.Text = "Refresh"
        Btnupdate.TextAlign = ContentAlignment.MiddleRight
        Btnupdate.UseVisualStyleBackColor = False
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
        Btnadd.Location = New Point(740, 217)
        Btnadd.Name = "Btnadd"
        Btnadd.Size = New Size(141, 59)
        Btnadd.TabIndex = 177
        Btnadd.Text = "   Add"
        Btnadd.UseVisualStyleBackColor = False
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.White
        Label11.Location = New Point(3, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(187, 38)
        Label11.TabIndex = 179
        Label11.Text = "ORDER HERE"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(33, 81)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(481, 565)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' Adminshop
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        ClientSize = New Size(1529, 1032)
        Controls.Add(Shop)
        Name = "Adminshop"
        Text = "Adminshop"
        Shop.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Shop As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Lblinvoice As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Btngenerate As Button
    Friend WithEvents Btndelete As Button
    Friend WithEvents Btnupdate As Button
    Friend WithEvents Btnadd As Button
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Txttrans As TextBox
    Friend WithEvents Cmbfoodname As ComboBox
    Friend WithEvents Cmbfoodcategory As ComboBox
    Friend WithEvents Txttotal As TextBox
    Friend WithEvents Cmbprice As ComboBox
    Friend WithEvents Txtquantity As TextBox
    Friend WithEvents Lbldate As Label
    Friend WithEvents Lbltime As Label
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents tt As TextBox
    Friend WithEvents Qt As TextBox
    Friend WithEvents price As ComboBox
    Friend WithEvents fname As ComboBox
    Friend WithEvents fcategory As ComboBox
    Friend WithEvents invoice As TextBox
    Friend WithEvents trans As TextBox
    Friend WithEvents cusid As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Btnclear As Button
    Friend WithEvents dl As Button
    Friend WithEvents up As Button
    Friend WithEvents Txtsearch As TextBox
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DataGridViewTextBoxColumn
    Friend WithEvents Column12 As DataGridViewTextBoxColumn
    Friend WithEvents Column13 As DataGridViewTextBoxColumn
    Friend WithEvents Column14 As DataGridViewTextBoxColumn
    Friend WithEvents Label21 As Label
    Friend WithEvents Lblcusid As TextBox
    Friend WithEvents bl As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
End Class
