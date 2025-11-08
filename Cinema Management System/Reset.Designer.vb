<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Reset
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Reset))
        TxtNewpassword = New TextBox()
        Label3 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Btnexit = New Button()
        Btnminimize = New Button()
        Txtconpass = New TextBox()
        Label2 = New Label()
        Txtcustomerid = New TextBox()
        Label4 = New Label()
        Btnreset = New Button()
        Lbllogin = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TxtNewpassword
        ' 
        TxtNewpassword.BackColor = SystemColors.Control
        TxtNewpassword.BorderStyle = BorderStyle.None
        TxtNewpassword.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TxtNewpassword.Location = New Point(915, 348)
        TxtNewpassword.Multiline = True
        TxtNewpassword.Name = "TxtNewpassword"
        TxtNewpassword.PasswordChar = "*"c
        TxtNewpassword.Size = New Size(265, 34)
        TxtNewpassword.TabIndex = 6
        TxtNewpassword.WordWrap = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Image = CType(resources.GetObject("Label3.Image"), Image)
        Label3.ImageAlign = ContentAlignment.MiddleLeft
        Label3.Location = New Point(949, 314)
        Label3.Name = "Label3"
        Label3.Size = New Size(195, 31)
        Label3.TabIndex = 5
        Label3.Text = "     New Password"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(890, 111)
        Label1.Name = "Label1"
        Label1.Size = New Size(290, 50)
        Label1.TabIndex = 108
        Label1.Text = "Reset Password"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(-5, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(813, 657)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 107
        PictureBox1.TabStop = False
        ' 
        ' Btnexit
        ' 
        Btnexit.BackColor = Color.White
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1220, 13)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(31, 36)
        Btnexit.TabIndex = 106
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.BackColor = Color.White
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(1178, 13)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(36, 36)
        Btnminimize.TabIndex = 105
        Btnminimize.UseVisualStyleBackColor = False
        ' 
        ' Txtconpass
        ' 
        Txtconpass.BackColor = SystemColors.Control
        Txtconpass.BorderStyle = BorderStyle.None
        Txtconpass.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtconpass.Location = New Point(915, 461)
        Txtconpass.Multiline = True
        Txtconpass.Name = "Txtconpass"
        Txtconpass.PasswordChar = "*"c
        Txtconpass.Size = New Size(265, 34)
        Txtconpass.TabIndex = 110
        Txtconpass.WordWrap = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Image = CType(resources.GetObject("Label2.Image"), Image)
        Label2.ImageAlign = ContentAlignment.MiddleLeft
        Label2.Location = New Point(949, 427)
        Label2.Name = "Label2"
        Label2.Size = New Size(232, 31)
        Label2.TabIndex = 109
        Label2.Text = "     Confirm Password"
        ' 
        ' Txtcustomerid
        ' 
        Txtcustomerid.BackColor = SystemColors.Control
        Txtcustomerid.BorderStyle = BorderStyle.None
        Txtcustomerid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtcustomerid.Location = New Point(915, 230)
        Txtcustomerid.Multiline = True
        Txtcustomerid.Name = "Txtcustomerid"
        Txtcustomerid.Size = New Size(265, 34)
        Txtcustomerid.TabIndex = 113
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Image = CType(resources.GetObject("Label4.Image"), Image)
        Label4.ImageAlign = ContentAlignment.MiddleLeft
        Label4.Location = New Point(949, 196)
        Label4.Name = "Label4"
        Label4.Size = New Size(174, 31)
        Label4.TabIndex = 112
        Label4.Text = "     Customer ID"
        ' 
        ' Btnreset
        ' 
        Btnreset.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        Btnreset.FlatAppearance.BorderSize = 0
        Btnreset.FlatStyle = FlatStyle.Flat
        Btnreset.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnreset.ForeColor = Color.White
        Btnreset.Location = New Point(971, 534)
        Btnreset.Name = "Btnreset"
        Btnreset.Size = New Size(162, 49)
        Btnreset.TabIndex = 114
        Btnreset.Text = "Reset"
        Btnreset.UseVisualStyleBackColor = False
        ' 
        ' Lbllogin
        ' 
        Lbllogin.AutoSize = True
        Lbllogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbllogin.ForeColor = Color.Blue
        Lbllogin.Image = CType(resources.GetObject("Lbllogin.Image"), Image)
        Lbllogin.ImageAlign = ContentAlignment.MiddleRight
        Lbllogin.Location = New Point(995, 626)
        Lbllogin.Name = "Lbllogin"
        Lbllogin.Size = New Size(256, 28)
        Lbllogin.TabIndex = 115
        Lbllogin.Text = "Login Account                  " & vbCrLf
        ' 
        ' Reset
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1273, 663)
        Controls.Add(Lbllogin)
        Controls.Add(Btnreset)
        Controls.Add(Txtcustomerid)
        Controls.Add(Label4)
        Controls.Add(Txtconpass)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Controls.Add(Btnexit)
        Controls.Add(Btnminimize)
        Controls.Add(TxtNewpassword)
        Controls.Add(Label3)
        FormBorderStyle = FormBorderStyle.None
        Name = "Reset"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Reset"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TxtNewpassword As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Btnexit As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents Txtconpass As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Txtcustomerid As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Btnreset As Button
    Friend WithEvents Lbllogin As Label
End Class
