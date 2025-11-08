<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Register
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Register))
        PictureBox1 = New PictureBox()
        Btnexit = New Button()
        Btnminimize = New Button()
        Lbllogin = New Label()
        Panel1 = New Panel()
        Btnregister = New Button()
        CheckBox1 = New CheckBox()
        Txtpassword = New TextBox()
        Label3 = New Label()
        Txtfirstname = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        Txtlastname = New TextBox()
        Label4 = New Label()
        Txtcusid = New TextBox()
        Label6 = New Label()
        Txtgmail = New TextBox()
        Label7 = New Label()
        Txtconpass = New TextBox()
        Label8 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(-2, -1)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(813, 701)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 101
        PictureBox1.TabStop = False
        ' 
        ' Btnexit
        ' 
        Btnexit.BackColor = Color.White
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1249, 12)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(31, 36)
        Btnexit.TabIndex = 113
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.BackColor = Color.White
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(1207, 12)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(36, 36)
        Btnminimize.TabIndex = 112
        Btnminimize.UseVisualStyleBackColor = False
        ' 
        ' Lbllogin
        ' 
        Lbllogin.AutoSize = True
        Lbllogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbllogin.ForeColor = Color.Blue
        Lbllogin.Image = CType(resources.GetObject("Lbllogin.Image"), Image)
        Lbllogin.ImageAlign = ContentAlignment.MiddleRight
        Lbllogin.Location = New Point(920, 644)
        Lbllogin.Name = "Lbllogin"
        Lbllogin.Size = New Size(286, 28)
        Lbllogin.TabIndex = 111
        Lbllogin.Text = "Login Account                       " & vbCrLf
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Location = New Point(975, 553)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(162, 2)
        Panel1.TabIndex = 110
        ' 
        ' Btnregister
        ' 
        Btnregister.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        Btnregister.FlatAppearance.BorderSize = 0
        Btnregister.FlatStyle = FlatStyle.Flat
        Btnregister.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnregister.ForeColor = Color.White
        Btnregister.Location = New Point(975, 569)
        Btnregister.Name = "Btnregister"
        Btnregister.Size = New Size(162, 49)
        Btnregister.TabIndex = 108
        Btnregister.Text = "Register"
        Btnregister.UseVisualStyleBackColor = False
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox1.Location = New Point(966, 518)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(162, 29)
        CheckBox1.TabIndex = 107
        CheckBox1.Text = "Show Password"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Txtpassword
        ' 
        Txtpassword.BackColor = SystemColors.Control
        Txtpassword.BorderStyle = BorderStyle.None
        Txtpassword.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtpassword.Location = New Point(920, 403)
        Txtpassword.Multiline = True
        Txtpassword.Name = "Txtpassword"
        Txtpassword.PasswordChar = "*"c
        Txtpassword.Size = New Size(265, 34)
        Txtpassword.TabIndex = 106
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Image = CType(resources.GetObject("Label3.Image"), Image)
        Label3.ImageAlign = ContentAlignment.MiddleLeft
        Label3.Location = New Point(954, 369)
        Label3.Name = "Label3"
        Label3.Size = New Size(142, 31)
        Label3.TabIndex = 105
        Label3.Text = "     Password"
        ' 
        ' Txtfirstname
        ' 
        Txtfirstname.BackColor = SystemColors.Control
        Txtfirstname.BorderStyle = BorderStyle.None
        Txtfirstname.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtfirstname.Location = New Point(920, 109)
        Txtfirstname.Multiline = True
        Txtfirstname.Name = "Txtfirstname"
        Txtfirstname.Size = New Size(265, 34)
        Txtfirstname.TabIndex = 104
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Image = CType(resources.GetObject("Label2.Image"), Image)
        Label2.ImageAlign = ContentAlignment.MiddleLeft
        Label2.Location = New Point(954, 75)
        Label2.Name = "Label2"
        Label2.Size = New Size(157, 31)
        Label2.TabIndex = 103
        Label2.Text = "     First Name"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(920, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(252, 50)
        Label1.TabIndex = 102
        Label1.Text = "User Register"
        ' 
        ' Txtlastname
        ' 
        Txtlastname.BackColor = SystemColors.Control
        Txtlastname.BorderStyle = BorderStyle.None
        Txtlastname.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtlastname.Location = New Point(920, 180)
        Txtlastname.Multiline = True
        Txtlastname.Name = "Txtlastname"
        Txtlastname.Size = New Size(265, 34)
        Txtlastname.TabIndex = 115
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Image = CType(resources.GetObject("Label4.Image"), Image)
        Label4.ImageAlign = ContentAlignment.MiddleLeft
        Label4.Location = New Point(954, 146)
        Label4.Name = "Label4"
        Label4.Size = New Size(153, 31)
        Label4.TabIndex = 114
        Label4.Text = "     Last Name"
        ' 
        ' Txtcusid
        ' 
        Txtcusid.BackColor = SystemColors.Control
        Txtcusid.BorderStyle = BorderStyle.None
        Txtcusid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtcusid.Location = New Point(920, 261)
        Txtcusid.Multiline = True
        Txtcusid.Name = "Txtcusid"
        Txtcusid.Size = New Size(265, 34)
        Txtcusid.TabIndex = 117
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Image = CType(resources.GetObject("Label6.Image"), Image)
        Label6.ImageAlign = ContentAlignment.MiddleLeft
        Label6.Location = New Point(954, 227)
        Label6.Name = "Label6"
        Label6.Size = New Size(174, 31)
        Label6.TabIndex = 116
        Label6.Text = "     Customer ID"
        ' 
        ' Txtgmail
        ' 
        Txtgmail.BackColor = SystemColors.Control
        Txtgmail.BorderStyle = BorderStyle.None
        Txtgmail.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtgmail.Location = New Point(920, 332)
        Txtgmail.Multiline = True
        Txtgmail.Name = "Txtgmail"
        Txtgmail.Size = New Size(265, 34)
        Txtgmail.TabIndex = 119
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Image = CType(resources.GetObject("Label7.Image"), Image)
        Label7.ImageAlign = ContentAlignment.MiddleLeft
        Label7.Location = New Point(954, 298)
        Label7.Name = "Label7"
        Label7.Size = New Size(100, 31)
        Label7.TabIndex = 118
        Label7.Text = "     Email"
        ' 
        ' Txtconpass
        ' 
        Txtconpass.BackColor = SystemColors.Control
        Txtconpass.BorderStyle = BorderStyle.None
        Txtconpass.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtconpass.Location = New Point(920, 474)
        Txtconpass.Multiline = True
        Txtconpass.Name = "Txtconpass"
        Txtconpass.PasswordChar = "*"c
        Txtconpass.Size = New Size(265, 34)
        Txtconpass.TabIndex = 121
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Image = CType(resources.GetObject("Label8.Image"), Image)
        Label8.ImageAlign = ContentAlignment.MiddleLeft
        Label8.Location = New Point(954, 440)
        Label8.Name = "Label8"
        Label8.Size = New Size(232, 31)
        Label8.TabIndex = 120
        Label8.Text = "     Confirm Password"
        ' 
        ' Register
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1292, 696)
        Controls.Add(Txtconpass)
        Controls.Add(Label8)
        Controls.Add(Txtgmail)
        Controls.Add(Label7)
        Controls.Add(Txtcusid)
        Controls.Add(Label6)
        Controls.Add(Txtlastname)
        Controls.Add(Label4)
        Controls.Add(Btnexit)
        Controls.Add(Btnminimize)
        Controls.Add(Lbllogin)
        Controls.Add(Panel1)
        Controls.Add(Btnregister)
        Controls.Add(CheckBox1)
        Controls.Add(Txtpassword)
        Controls.Add(Label3)
        Controls.Add(Txtfirstname)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Register"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Register"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Btnexit As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents Lbllogin As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Btnregister As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Txtpassword As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Txtfirstname As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Txtlastname As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Txtcusid As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Txtgmail As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Txtconpass As TextBox
    Friend WithEvents Label8 As Label
End Class
