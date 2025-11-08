<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Label1 = New Label()
        Label2 = New Label()
        Txtcustomerid = New TextBox()
        Txtpassword = New TextBox()
        Label3 = New Label()
        CheckBox1 = New CheckBox()
        Btnlogin = New Button()
        Lblforgotpass = New Label()
        Panel1 = New Panel()
        Label5 = New Label()
        Btnexit = New Button()
        Btnminimize = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(944, 142)
        Label1.Name = "Label1"
        Label1.Size = New Size(208, 50)
        Label1.TabIndex = 0
        Label1.Text = "User Login"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Image = CType(resources.GetObject("Label2.Image"), Image)
        Label2.ImageAlign = ContentAlignment.MiddleLeft
        Label2.Location = New Point(956, 241)
        Label2.Name = "Label2"
        Label2.Size = New Size(174, 31)
        Label2.TabIndex = 1
        Label2.Text = "     Customer ID"
        ' 
        ' Txtcustomerid
        ' 
        Txtcustomerid.BackColor = SystemColors.Control
        Txtcustomerid.BorderStyle = BorderStyle.None
        Txtcustomerid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtcustomerid.Location = New Point(922, 275)
        Txtcustomerid.Multiline = True
        Txtcustomerid.Name = "Txtcustomerid"
        Txtcustomerid.Size = New Size(265, 34)
        Txtcustomerid.TabIndex = 2
        ' 
        ' Txtpassword
        ' 
        Txtpassword.BackColor = SystemColors.Control
        Txtpassword.BorderStyle = BorderStyle.None
        Txtpassword.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtpassword.Location = New Point(922, 360)
        Txtpassword.Multiline = True
        Txtpassword.Name = "Txtpassword"
        Txtpassword.PasswordChar = "*"c
        Txtpassword.Size = New Size(265, 34)
        Txtpassword.TabIndex = 4
        Txtpassword.WordWrap = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Image = CType(resources.GetObject("Label3.Image"), Image)
        Label3.ImageAlign = ContentAlignment.MiddleLeft
        Label3.Location = New Point(956, 326)
        Label3.Name = "Label3"
        Label3.Size = New Size(142, 31)
        Label3.TabIndex = 3
        Label3.Text = "     Password"
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox1.Location = New Point(968, 400)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(162, 29)
        CheckBox1.TabIndex = 5
        CheckBox1.Text = "Show Password"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Btnlogin
        ' 
        Btnlogin.BackColor = Color.Blue
        Btnlogin.FlatAppearance.BorderSize = 0
        Btnlogin.FlatStyle = FlatStyle.Flat
        Btnlogin.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnlogin.ForeColor = Color.White
        Btnlogin.Location = New Point(968, 455)
        Btnlogin.Name = "Btnlogin"
        Btnlogin.Size = New Size(162, 49)
        Btnlogin.TabIndex = 6
        Btnlogin.Text = "Login"
        Btnlogin.UseVisualStyleBackColor = False
        ' 
        ' Lblforgotpass
        ' 
        Lblforgotpass.AutoSize = True
        Lblforgotpass.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Lblforgotpass.Location = New Point(968, 541)
        Lblforgotpass.Name = "Lblforgotpass"
        Lblforgotpass.Size = New Size(151, 25)
        Lblforgotpass.TabIndex = 7
        Lblforgotpass.Text = "Forgot Password"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Location = New Point(968, 526)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(162, 2)
        Panel1.TabIndex = 8
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(131), CByte(16), CByte(16))
        Label5.Image = CType(resources.GetObject("Label5.Image"), Image)
        Label5.ImageAlign = ContentAlignment.MiddleRight
        Label5.Location = New Point(922, 598)
        Label5.Name = "Label5"
        Label5.Size = New Size(265, 28)
        Label5.TabIndex = 9
        Label5.Text = "Create Account                  " & vbCrLf
        ' 
        ' Btnexit
        ' 
        Btnexit.BackColor = Color.White
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1222, 12)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(31, 36)
        Btnexit.TabIndex = 99
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.BackColor = Color.White
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(1180, 12)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(36, 36)
        Btnminimize.TabIndex = 98
        Btnminimize.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(-3, -1)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(813, 686)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 100
        PictureBox1.TabStop = False
        ' 
        ' Login
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1265, 686)
        Controls.Add(PictureBox1)
        Controls.Add(Btnexit)
        Controls.Add(Btnminimize)
        Controls.Add(Label5)
        Controls.Add(Panel1)
        Controls.Add(Lblforgotpass)
        Controls.Add(Btnlogin)
        Controls.Add(CheckBox1)
        Controls.Add(Txtpassword)
        Controls.Add(Label3)
        Controls.Add(Txtcustomerid)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Login"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Txtcustomerid As TextBox
    Friend WithEvents Txtpassword As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Btnlogin As Button
    Friend WithEvents Lblforgotpass As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Btnexit As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
