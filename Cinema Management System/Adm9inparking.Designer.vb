<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Adm9inparking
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Adm9inparking))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Panel1 = New Panel()
        Txtcusid = New TextBox()
        Label10 = New Label()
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
        Txtsearch = New TextBox()
        Label15 = New Label()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Column9 = New DataGridViewTextBoxColumn()
        Btnclear = New Button()
        Btndelete = New Button()
        Btnupdate = New Button()
        btnsv = New Button()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Panel1.Controls.Add(Txtcusid)
        Panel1.Controls.Add(Label10)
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
        Panel1.Location = New Point(12, 24)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(600, 491)
        Panel1.TabIndex = 1
        ' 
        ' Txtcusid
        ' 
        Txtcusid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtcusid.Location = New Point(259, 99)
        Txtcusid.Name = "Txtcusid"
        Txtcusid.Size = New Size(309, 31)
        Txtcusid.TabIndex = 18
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(57, 105)
        Label10.Name = "Label10"
        Label10.Size = New Size(124, 28)
        Label10.TabIndex = 17
        Label10.Text = "Customer Id"
        ' 
        ' Dtpdate
        ' 
        Dtpdate.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Dtpdate.Location = New Point(259, 427)
        Dtpdate.Name = "Dtpdate"
        Dtpdate.Size = New Size(309, 31)
        Dtpdate.TabIndex = 16
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(57, 427)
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
        CmbSection.Location = New Point(259, 385)
        CmbSection.Name = "CmbSection"
        CmbSection.Size = New Size(309, 33)
        CmbSection.TabIndex = 14
        ' 
        ' Cmbcolor
        ' 
        Cmbcolor.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Cmbcolor.FormattingEnabled = True
        Cmbcolor.Items.AddRange(New Object() {"Red", "Black", "White", "Green", "Pink", "Blue", "Grey", "Orange", "Yellow", "Purple", "Brown"})
        Cmbcolor.Location = New Point(259, 343)
        Cmbcolor.Name = "Cmbcolor"
        Cmbcolor.Size = New Size(309, 33)
        Cmbcolor.TabIndex = 13
        ' 
        ' TxtvehicleNo
        ' 
        TxtvehicleNo.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TxtvehicleNo.Location = New Point(259, 303)
        TxtvehicleNo.Name = "TxtvehicleNo"
        TxtvehicleNo.Size = New Size(309, 31)
        TxtvehicleNo.TabIndex = 12
        ' 
        ' Cmbvehicletype
        ' 
        Cmbvehicletype.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Cmbvehicletype.FormattingEnabled = True
        Cmbvehicletype.Items.AddRange(New Object() {"Car", "Van", "Bus", "Bike", "Truck", "Bicycal", "3 Wheelar"})
        Cmbvehicletype.Location = New Point(259, 261)
        Cmbvehicletype.Name = "Cmbvehicletype"
        Cmbvehicletype.Size = New Size(309, 33)
        Cmbvehicletype.TabIndex = 11
        ' 
        ' TxtContactno
        ' 
        TxtContactno.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TxtContactno.Location = New Point(259, 221)
        TxtContactno.Name = "TxtContactno"
        TxtContactno.Size = New Size(309, 31)
        TxtContactno.TabIndex = 10
        ' 
        ' Txtparkingid
        ' 
        Txtparkingid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtparkingid.Location = New Point(259, 181)
        Txtparkingid.Name = "Txtparkingid"
        Txtparkingid.Size = New Size(309, 31)
        Txtparkingid.TabIndex = 9
        ' 
        ' TxtfullName
        ' 
        TxtfullName.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TxtfullName.Location = New Point(259, 141)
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
        Label7.Location = New Point(57, 385)
        Label7.Name = "Label7"
        Label7.Size = New Size(79, 28)
        Label7.TabIndex = 6
        Label7.Text = "Section"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(57, 343)
        Label6.Name = "Label6"
        Label6.Size = New Size(60, 28)
        Label6.TabIndex = 5
        Label6.Text = "Color"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(57, 303)
        Label5.Name = "Label5"
        Label5.Size = New Size(110, 28)
        Label5.TabIndex = 4
        Label5.Text = "Vehicle No"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(57, 261)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 28)
        Label4.TabIndex = 3
        Label4.Text = "Vehicle Type"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(57, 221)
        Label3.Name = "Label3"
        Label3.Size = New Size(114, 28)
        Label3.TabIndex = 2
        Label3.Text = "Contact No"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(57, 181)
        Label2.Name = "Label2"
        Label2.Size = New Size(106, 28)
        Label2.TabIndex = 1
        Label2.Text = "Parking ID"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(57, 147)
        Label1.Name = "Label1"
        Label1.Size = New Size(104, 28)
        Label1.TabIndex = 0
        Label1.Text = "Full Name"
        ' 
        ' Txtsearch
        ' 
        Txtsearch.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtsearch.Location = New Point(638, 24)
        Txtsearch.Multiline = True
        Txtsearch.Name = "Txtsearch"
        Txtsearch.Size = New Size(662, 34)
        Txtsearch.TabIndex = 143
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.FromArgb(CByte(170), CByte(10), CByte(10))
        Label15.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.White
        Label15.Image = CType(resources.GetObject("Label15.Image"), Image)
        Label15.ImageAlign = ContentAlignment.MiddleRight
        Label15.Location = New Point(1342, 24)
        Label15.Name = "Label15"
        Label15.Size = New Size(155, 34)
        Label15.TabIndex = 144
        Label15.Text = "Search"
        Label15.TextAlign = ContentAlignment.TopCenter
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        DataGridViewCellStyle1.ForeColor = Color.Black
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9})
        DataGridView1.Location = New Point(638, 64)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(859, 611)
        DataGridView1.TabIndex = 149
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Full Name"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Parking ID"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 60
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Contact No"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 60
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Vehicle Type"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 60
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Vehicle No"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.Width = 125
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Color"
        Column6.MinimumWidth = 6
        Column6.Name = "Column6"
        Column6.Width = 80
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "Section"
        Column7.MinimumWidth = 6
        Column7.Name = "Column7"
        Column7.Width = 50
        ' 
        ' Column8
        ' 
        Column8.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        Column8.HeaderText = "Date"
        Column8.MinimumWidth = 6
        Column8.Name = "Column8"
        Column8.Width = 125
        ' 
        ' Column9
        ' 
        Column9.HeaderText = "Customer ID"
        Column9.MinimumWidth = 6
        Column9.Name = "Column9"
        Column9.Width = 125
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
        Btnclear.Location = New Point(330, 629)
        Btnclear.Name = "Btnclear"
        Btnclear.Size = New Size(128, 59)
        Btnclear.TabIndex = 153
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
        Btndelete.Location = New Point(168, 541)
        Btndelete.Name = "Btndelete"
        Btndelete.Size = New Size(128, 59)
        Btndelete.TabIndex = 152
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
        Btnupdate.Location = New Point(330, 541)
        Btnupdate.Name = "Btnupdate"
        Btnupdate.Size = New Size(128, 59)
        Btnupdate.TabIndex = 151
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
        btnsv.Location = New Point(168, 629)
        btnsv.Name = "btnsv"
        btnsv.Size = New Size(128, 59)
        btnsv.TabIndex = 150
        btnsv.Text = "     Save"
        btnsv.UseVisualStyleBackColor = False
        ' 
        ' Adm9inparking
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(209))
        ClientSize = New Size(1529, 697)
        Controls.Add(Btnclear)
        Controls.Add(Btndelete)
        Controls.Add(Btnupdate)
        Controls.Add(btnsv)
        Controls.Add(DataGridView1)
        Controls.Add(Label15)
        Controls.Add(Txtsearch)
        Controls.Add(Panel1)
        Name = "Adm9inparking"
        Text = "Adm9inparking"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Dtpdate As DateTimePicker
    Friend WithEvents Label9 As Label
    Friend WithEvents CmbSection As ComboBox
    Friend WithEvents Cmbcolor As ComboBox
    Friend WithEvents TxtvehicleNo As TextBox
    Friend WithEvents Cmbvehicletype As ComboBox
    Friend WithEvents TxtContactno As TextBox
    Friend WithEvents Txtparkingid As TextBox
    Friend WithEvents TxtfullName As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Txtsearch As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Txtcusid As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents Btnclear As Button
    Friend WithEvents Btndelete As Button
    Friend WithEvents Btnupdate As Button
    Friend WithEvents btnsv As Button
End Class
