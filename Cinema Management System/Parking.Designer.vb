<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Parking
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Parking))
        Panel1 = New Panel()
        BtnClear = New Button()
        BtnSave = New Button()
        Dtpdate = New DateTimePicker()
        Label9 = New Label()
        CmbSection = New ComboBox()
        Cmbcolor = New ComboBox()
        TxtvehicleNo = New TextBox()
        Cmbvehicletype = New ComboBox()
        TxtContactno = New TextBox()
        Txtparkingid = New TextBox()
        TxtfullName = New TextBox()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Lblcustomer = New Label()
        PictureBox1 = New PictureBox()
        Label10 = New Label()
        Label11 = New Label()
        PictureBox2 = New PictureBox()
        Label12 = New Label()
        PictureBox3 = New PictureBox()
        Label13 = New Label()
        PictureBox4 = New PictureBox()
        Txtsearch = New TextBox()
        Label14 = New Label()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel1.Controls.Add(BtnClear)
        Panel1.Controls.Add(BtnSave)
        Panel1.Controls.Add(Dtpdate)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(CmbSection)
        Panel1.Controls.Add(Cmbcolor)
        Panel1.Controls.Add(TxtvehicleNo)
        Panel1.Controls.Add(Cmbvehicletype)
        Panel1.Controls.Add(TxtContactno)
        Panel1.Controls.Add(Txtparkingid)
        Panel1.Controls.Add(TxtfullName)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Panel1.ForeColor = Color.White
        Panel1.Location = New Point(12, 53)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(600, 547)
        Panel1.TabIndex = 0
        ' 
        ' BtnClear
        ' 
        BtnClear.BackColor = Color.Black
        BtnClear.FlatAppearance.BorderSize = 0
        BtnClear.FlatStyle = FlatStyle.Flat
        BtnClear.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnClear.ForeColor = Color.White
        BtnClear.Location = New Point(256, 479)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(125, 51)
        BtnClear.TabIndex = 19
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = False
        ' 
        ' BtnSave
        ' 
        BtnSave.BackColor = Color.Black
        BtnSave.FlatAppearance.BorderSize = 0
        BtnSave.FlatStyle = FlatStyle.Flat
        BtnSave.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnSave.ForeColor = Color.White
        BtnSave.Location = New Point(440, 479)
        BtnSave.Name = "BtnSave"
        BtnSave.Size = New Size(125, 51)
        BtnSave.TabIndex = 18
        BtnSave.Text = "Save"
        BtnSave.UseVisualStyleBackColor = False
        ' 
        ' Dtpdate
        ' 
        Dtpdate.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Dtpdate.Location = New Point(256, 399)
        Dtpdate.Name = "Dtpdate"
        Dtpdate.Size = New Size(309, 31)
        Dtpdate.TabIndex = 16
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(54, 399)
        Label9.Name = "Label9"
        Label9.Size = New Size(54, 28)
        Label9.TabIndex = 15
        Label9.Text = "Date"
        ' 
        ' CmbSection
        ' 
        CmbSection.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        CmbSection.FormattingEnabled = True
        CmbSection.Items.AddRange(New Object() {"A", "B", "C", "D"})
        CmbSection.Location = New Point(256, 357)
        CmbSection.Name = "CmbSection"
        CmbSection.Size = New Size(309, 33)
        CmbSection.TabIndex = 14
        ' 
        ' Cmbcolor
        ' 
        Cmbcolor.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Cmbcolor.FormattingEnabled = True
        Cmbcolor.Items.AddRange(New Object() {"Red", "Black", "White", "Green", "Pink", "Blue", "Grey", "Orange", "Yellow", "Purple", "Brown"})
        Cmbcolor.Location = New Point(256, 315)
        Cmbcolor.Name = "Cmbcolor"
        Cmbcolor.Size = New Size(309, 33)
        Cmbcolor.TabIndex = 13
        ' 
        ' TxtvehicleNo
        ' 
        TxtvehicleNo.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TxtvehicleNo.Location = New Point(256, 275)
        TxtvehicleNo.Name = "TxtvehicleNo"
        TxtvehicleNo.Size = New Size(309, 31)
        TxtvehicleNo.TabIndex = 12
        ' 
        ' Cmbvehicletype
        ' 
        Cmbvehicletype.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Cmbvehicletype.FormattingEnabled = True
        Cmbvehicletype.Items.AddRange(New Object() {"Car", "Van", "Bus", "Bike", "Truck", "Bicycal", "3 Wheelar"})
        Cmbvehicletype.Location = New Point(256, 233)
        Cmbvehicletype.Name = "Cmbvehicletype"
        Cmbvehicletype.Size = New Size(309, 33)
        Cmbvehicletype.TabIndex = 11
        ' 
        ' TxtContactno
        ' 
        TxtContactno.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TxtContactno.Location = New Point(256, 193)
        TxtContactno.Name = "TxtContactno"
        TxtContactno.Size = New Size(309, 31)
        TxtContactno.TabIndex = 10
        ' 
        ' Txtparkingid
        ' 
        Txtparkingid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtparkingid.Location = New Point(256, 153)
        Txtparkingid.Name = "Txtparkingid"
        Txtparkingid.Size = New Size(309, 31)
        Txtparkingid.TabIndex = 9
        ' 
        ' TxtfullName
        ' 
        TxtfullName.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TxtfullName.Location = New Point(256, 113)
        TxtfullName.Name = "TxtfullName"
        TxtfullName.Size = New Size(309, 31)
        TxtfullName.TabIndex = 8
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI Semibold", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(114, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(379, 81)
        Label8.TabIndex = 7
        Label8.Text = "Enter Details"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(54, 357)
        Label7.Name = "Label7"
        Label7.Size = New Size(79, 28)
        Label7.TabIndex = 6
        Label7.Text = "Section"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(54, 315)
        Label6.Name = "Label6"
        Label6.Size = New Size(60, 28)
        Label6.TabIndex = 5
        Label6.Text = "Color"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(54, 275)
        Label5.Name = "Label5"
        Label5.Size = New Size(110, 28)
        Label5.TabIndex = 4
        Label5.Text = "Vehicle No"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(54, 233)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 28)
        Label4.TabIndex = 3
        Label4.Text = "Vehicle Type"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(54, 193)
        Label3.Name = "Label3"
        Label3.Size = New Size(114, 28)
        Label3.TabIndex = 2
        Label3.Text = "Contact No"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(54, 153)
        Label2.Name = "Label2"
        Label2.Size = New Size(106, 28)
        Label2.TabIndex = 1
        Label2.Text = "Parking ID"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(54, 113)
        Label1.Name = "Label1"
        Label1.Size = New Size(104, 28)
        Label1.TabIndex = 0
        Label1.Text = "Full Name"
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridViewCellStyle1.ForeColor = Color.Black
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8})
        DataGridView1.Location = New Point(12, 606)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1365, 362)
        DataGridView1.TabIndex = 1
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Full Name"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 130
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Parking ID"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 130
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Contact No"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 130
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Vehicle Type"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 140
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Vehicle No"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.Width = 140
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Color"
        Column6.MinimumWidth = 6
        Column6.Name = "Column6"
        Column6.Width = 140
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "Section"
        Column7.MinimumWidth = 6
        Column7.Name = "Column7"
        Column7.Width = 140
        ' 
        ' Column8
        ' 
        Column8.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Column8.HeaderText = "Date"
        Column8.MinimumWidth = 6
        Column8.Name = "Column8"
        ' 
        ' Lblcustomer
        ' 
        Lblcustomer.BackColor = Color.Black
        Lblcustomer.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblcustomer.ForeColor = Color.White
        Lblcustomer.Location = New Point(12, 9)
        Lblcustomer.Name = "Lblcustomer"
        Lblcustomer.Size = New Size(600, 41)
        Lblcustomer.TabIndex = 2
        Lblcustomer.Text = "Customer"
        Lblcustomer.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(628, 9)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(361, 221)
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.Black
        Label10.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.White
        Label10.Location = New Point(628, 229)
        Label10.Name = "Label10"
        Label10.Size = New Size(361, 41)
        Label10.TabIndex = 4
        Label10.Text = "Section A"
        Label10.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.Black
        Label11.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.White
        Label11.Location = New Point(628, 506)
        Label11.Name = "Label11"
        Label11.Size = New Size(361, 41)
        Label11.TabIndex = 6
        Label11.Text = "Section C"
        Label11.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(628, 286)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(361, 221)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 5
        PictureBox2.TabStop = False
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.Black
        Label12.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.White
        Label12.Location = New Point(1020, 229)
        Label12.Name = "Label12"
        Label12.Size = New Size(357, 41)
        Label12.TabIndex = 8
        Label12.Text = "Section B"
        Label12.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(1020, 9)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(357, 221)
        PictureBox3.TabIndex = 7
        PictureBox3.TabStop = False
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.Black
        Label13.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.White
        Label13.Location = New Point(1020, 506)
        Label13.Name = "Label13"
        Label13.Size = New Size(357, 41)
        Label13.TabIndex = 10
        Label13.Text = "Section D"
        Label13.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(1020, 286)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(357, 221)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 9
        PictureBox4.TabStop = False
        ' 
        ' Txtsearch
        ' 
        Txtsearch.Location = New Point(628, 562)
        Txtsearch.Multiline = True
        Txtsearch.Name = "Txtsearch"
        Txtsearch.Size = New Size(577, 34)
        Txtsearch.TabIndex = 20
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Label14.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = Color.White
        Label14.Image = CType(resources.GetObject("Label14.Image"), Image)
        Label14.ImageAlign = ContentAlignment.MiddleRight
        Label14.Location = New Point(1222, 562)
        Label14.Name = "Label14"
        Label14.Size = New Size(155, 34)
        Label14.TabIndex = 21
        Label14.Text = "Search"
        Label14.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Parking
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        ClientSize = New Size(1532, 1011)
        Controls.Add(Label14)
        Controls.Add(Txtsearch)
        Controls.Add(Label13)
        Controls.Add(PictureBox4)
        Controls.Add(Label12)
        Controls.Add(PictureBox3)
        Controls.Add(Label11)
        Controls.Add(PictureBox2)
        Controls.Add(Label10)
        Controls.Add(PictureBox1)
        Controls.Add(Lblcustomer)
        Controls.Add(DataGridView1)
        Controls.Add(Panel1)
        Name = "Parking"
        Text = "Parking"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Lblcustomer As Label
    Friend WithEvents TxtfullName As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Txtparkingid As TextBox
    Friend WithEvents BtnClear As Button
    Friend WithEvents BtnSave As Button
    Friend WithEvents Dtpdate As DateTimePicker
    Friend WithEvents Label9 As Label
    Friend WithEvents CmbSection As ComboBox
    Friend WithEvents Cmbcolor As ComboBox
    Friend WithEvents TxtvehicleNo As TextBox
    Friend WithEvents Cmbvehicletype As ComboBox
    Friend WithEvents TxtContactno As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label12 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label13 As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Txtsearch As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
End Class
