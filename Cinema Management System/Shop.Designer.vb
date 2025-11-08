<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Shop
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Shop))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        Lblcusid = New Label()
        Label11 = New Label()
        Panel2 = New Panel()
        Panel4 = New Panel()
        Lblinvoice = New Label()
        Label10 = New Label()
        Btngenerate = New Button()
        Btndelete = New Button()
        Btnupdate = New Button()
        Btnadd = New Button()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Panel3 = New Panel()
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Lbltime = New Label()
        Label13 = New Label()
        label = New Label()
        Lbldate = New Label()
        PrintDocument1 = New Printing.PrintDocument()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel4.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(39, 149)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(582, 808)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Controls.Add(Lblcusid)
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(Panel2)
        Panel1.Location = New Point(651, 90)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(713, 867)
        Panel1.TabIndex = 1
        ' 
        ' Lblcusid
        ' 
        Lblcusid.AutoSize = True
        Lblcusid.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblcusid.ForeColor = Color.White
        Lblcusid.Location = New Point(516, 13)
        Lblcusid.Name = "Lblcusid"
        Lblcusid.Size = New Size(147, 31)
        Lblcusid.TabIndex = 180
        Lblcusid.Text = "Customer ID"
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
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(Panel4)
        Panel2.Controls.Add(Btngenerate)
        Panel2.Controls.Add(Btndelete)
        Panel2.Controls.Add(Btnupdate)
        Panel2.Controls.Add(Btnadd)
        Panel2.Controls.Add(DataGridView1)
        Panel2.Controls.Add(Panel3)
        Panel2.Location = New Point(3, 47)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(706, 817)
        Panel2.TabIndex = 2
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel4.Controls.Add(Lblinvoice)
        Panel4.Controls.Add(Label10)
        Panel4.Location = New Point(18, 670)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(225, 94)
        Panel4.TabIndex = 176
        ' 
        ' Lblinvoice
        ' 
        Lblinvoice.AutoSize = True
        Lblinvoice.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblinvoice.ForeColor = Color.White
        Lblinvoice.Location = New Point(17, 51)
        Lblinvoice.Name = "Lblinvoice"
        Lblinvoice.Size = New Size(141, 31)
        Lblinvoice.TabIndex = 178
        Lblinvoice.Text = "Invoice No :"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.White
        Label10.Location = New Point(17, 11)
        Label10.Name = "Label10"
        Label10.Size = New Size(141, 31)
        Label10.TabIndex = 177
        Label10.Text = "Invoice No :"
        ' 
        ' Btngenerate
        ' 
        Btngenerate.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Btngenerate.FlatAppearance.BorderSize = 0
        Btngenerate.FlatStyle = FlatStyle.Flat
        Btngenerate.Font = New Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btngenerate.ForeColor = Color.White
        Btngenerate.Location = New Point(272, 670)
        Btngenerate.Name = "Btngenerate"
        Btngenerate.Size = New Size(408, 94)
        Btngenerate.TabIndex = 175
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
        Btndelete.Location = New Point(272, 538)
        Btndelete.Name = "Btndelete"
        Btndelete.Size = New Size(147, 59)
        Btndelete.TabIndex = 174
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
        Btnupdate.Location = New Point(65, 538)
        Btnupdate.Name = "Btnupdate"
        Btnupdate.Size = New Size(128, 59)
        Btnupdate.TabIndex = 173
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
        Btnadd.Location = New Point(485, 538)
        Btnadd.Name = "Btnadd"
        Btnadd.Size = New Size(141, 59)
        Btnadd.TabIndex = 172
        Btnadd.Text = "   Add"
        Btnadd.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5})
        DataGridView1.Location = New Point(18, 208)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(674, 307)
        DataGridView1.TabIndex = 13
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
        Column4.Width = 125
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Total"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.Width = 125
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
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
        Panel3.Location = New Point(18, 12)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(674, 170)
        Panel3.TabIndex = 0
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
        Txttrans.Location = New Point(29, 45)
        Txttrans.Name = "Txttrans"
        Txttrans.Size = New Size(175, 27)
        Txttrans.TabIndex = 5
        ' 
        ' Cmbfoodname
        ' 
        Cmbfoodname.FormattingEnabled = True
        Cmbfoodname.Location = New Point(467, 44)
        Cmbfoodname.Name = "Cmbfoodname"
        Cmbfoodname.Size = New Size(175, 28)
        Cmbfoodname.TabIndex = 4
        ' 
        ' Cmbfoodcategory
        ' 
        Cmbfoodcategory.FormattingEnabled = True
        Cmbfoodcategory.Items.AddRange(New Object() {"SNACKS", "DRINKS", "OTHERS"})
        Cmbfoodcategory.Location = New Point(248, 44)
        Cmbfoodcategory.Name = "Cmbfoodcategory"
        Cmbfoodcategory.Size = New Size(175, 28)
        Cmbfoodcategory.TabIndex = 3
        ' 
        ' Txttotal
        ' 
        Txttotal.Location = New Point(467, 126)
        Txttotal.Name = "Txttotal"
        Txttotal.Size = New Size(175, 27)
        Txttotal.TabIndex = 2
        ' 
        ' Cmbprice
        ' 
        Cmbprice.FormattingEnabled = True
        Cmbprice.Items.AddRange(New Object() {"5"})
        Cmbprice.Location = New Point(29, 125)
        Cmbprice.Name = "Cmbprice"
        Cmbprice.Size = New Size(175, 28)
        Cmbprice.TabIndex = 1
        ' 
        ' Txtquantity
        ' 
        Txtquantity.Location = New Point(248, 125)
        Txtquantity.Name = "Txtquantity"
        Txtquantity.Size = New Size(175, 27)
        Txtquantity.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Black
        Label1.Font = New Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(22, 44)
        Label1.Name = "Label1"
        Label1.Size = New Size(175, 65)
        Label1.TabIndex = 2
        Label1.Text = "SNACKS"
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Black
        Label2.Font = New Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(228, 44)
        Label2.Name = "Label2"
        Label2.Size = New Size(175, 65)
        Label2.TabIndex = 3
        Label2.Text = "DRINKS"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Black
        Label3.Font = New Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(432, 44)
        Label3.Name = "Label3"
        Label3.Size = New Size(199, 65)
        Label3.TabIndex = 4
        Label3.Text = "OTHERS"
        ' 
        ' Lbltime
        ' 
        Lbltime.BackColor = Color.Black
        Lbltime.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbltime.ForeColor = Color.White
        Lbltime.Location = New Point(848, 29)
        Lbltime.Name = "Lbltime"
        Lbltime.Size = New Size(160, 44)
        Lbltime.TabIndex = 181
        Lbltime.Text = "Time"
        Lbltime.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.Black
        Label13.Location = New Point(724, 29)
        Label13.Name = "Label13"
        Label13.Size = New Size(106, 38)
        Label13.TabIndex = 182
        Label13.Text = "Time  :"
        ' 
        ' label
        ' 
        label.AutoSize = True
        label.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        label.ForeColor = Color.Black
        label.Location = New Point(1043, 31)
        label.Name = "label"
        label.Size = New Size(111, 38)
        label.TabIndex = 184
        label.Text = "Date   :"
        ' 
        ' Lbldate
        ' 
        Lbldate.BackColor = Color.Black
        Lbldate.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbldate.ForeColor = Color.White
        Lbldate.Location = New Point(1167, 29)
        Lbldate.Name = "Lbldate"
        Lbldate.Size = New Size(160, 44)
        Lbldate.TabIndex = 183
        Lbldate.Text = "Date"
        Lbldate.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Shop
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        ClientSize = New Size(1430, 969)
        Controls.Add(label)
        Controls.Add(Lbldate)
        Controls.Add(Label13)
        Controls.Add(Lbltime)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        Controls.Add(PictureBox1)
        Name = "Shop"
        Text = "Shop"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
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
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Btngenerate As Button
    Friend WithEvents Btndelete As Button
    Friend WithEvents Btnupdate As Button
    Friend WithEvents Btnadd As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Lblinvoice As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Lblcusid As Label
    Friend WithEvents Lbltime As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents label As Label
    Friend WithEvents Lbldate As Label
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
End Class
