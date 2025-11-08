<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Confirmid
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Confirmid))
        PictureBox1 = New PictureBox()
        Btnexit = New Button()
        Btnminimize = New Button()
        Btnconfirm = New Button()
        Txtcustomerid = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Btnverify = New Button()
        Lbllogin = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(-5, -4)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(813, 657)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 103
        PictureBox1.TabStop = False
        ' 
        ' Btnexit
        ' 
        Btnexit.BackColor = Color.White
        Btnexit.FlatAppearance.BorderSize = 0
        Btnexit.FlatStyle = FlatStyle.Flat
        Btnexit.Image = CType(resources.GetObject("Btnexit.Image"), Image)
        Btnexit.Location = New Point(1220, 9)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(31, 36)
        Btnexit.TabIndex = 102
        Btnexit.UseVisualStyleBackColor = False
        ' 
        ' Btnminimize
        ' 
        Btnminimize.BackColor = Color.White
        Btnminimize.FlatAppearance.BorderSize = 0
        Btnminimize.FlatStyle = FlatStyle.Flat
        Btnminimize.Image = CType(resources.GetObject("Btnminimize.Image"), Image)
        Btnminimize.Location = New Point(1178, 9)
        Btnminimize.Name = "Btnminimize"
        Btnminimize.Size = New Size(36, 36)
        Btnminimize.TabIndex = 101
        Btnminimize.UseVisualStyleBackColor = False
        ' 
        ' Btnconfirm
        ' 
        Btnconfirm.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        Btnconfirm.FlatAppearance.BorderSize = 0
        Btnconfirm.FlatStyle = FlatStyle.Flat
        Btnconfirm.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnconfirm.ForeColor = Color.White
        Btnconfirm.Location = New Point(959, 344)
        Btnconfirm.Name = "Btnconfirm"
        Btnconfirm.Size = New Size(162, 49)
        Btnconfirm.TabIndex = 107
        Btnconfirm.Text = "Confirm"
        Btnconfirm.UseVisualStyleBackColor = False
        ' 
        ' Txtcustomerid
        ' 
        Txtcustomerid.BackColor = SystemColors.Control
        Txtcustomerid.BorderStyle = BorderStyle.None
        Txtcustomerid.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Txtcustomerid.Location = New Point(913, 284)
        Txtcustomerid.Multiline = True
        Txtcustomerid.Name = "Txtcustomerid"
        Txtcustomerid.Size = New Size(265, 34)
        Txtcustomerid.TabIndex = 106
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Image = CType(resources.GetObject("Label2.Image"), Image)
        Label2.ImageAlign = ContentAlignment.MiddleLeft
        Label2.Location = New Point(947, 250)
        Label2.Name = "Label2"
        Label2.Size = New Size(174, 31)
        Label2.TabIndex = 105
        Label2.Text = "     Customer ID"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(838, 120)
        Label1.Name = "Label1"
        Label1.Size = New Size(390, 50)
        Label1.TabIndex = 104
        Label1.Text = "Confirm Customer ID"
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = SystemColors.Control
        TextBox1.BorderStyle = BorderStyle.None
        TextBox1.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        TextBox1.Location = New Point(913, 452)
        TextBox1.Multiline = True
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(265, 34)
        TextBox1.TabIndex = 109
        ' 
        ' Btnverify
        ' 
        Btnverify.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        Btnverify.FlatAppearance.BorderSize = 0
        Btnverify.FlatStyle = FlatStyle.Flat
        Btnverify.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnverify.ForeColor = Color.White
        Btnverify.Location = New Point(959, 509)
        Btnverify.Name = "Btnverify"
        Btnverify.Size = New Size(162, 49)
        Btnverify.TabIndex = 110
        Btnverify.Text = "Verify"
        Btnverify.UseVisualStyleBackColor = False
        ' 
        ' Lbllogin
        ' 
        Lbllogin.AutoSize = True
        Lbllogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbllogin.ForeColor = Color.Blue
        Lbllogin.Image = CType(resources.GetObject("Lbllogin.Image"), Image)
        Lbllogin.ImageAlign = ContentAlignment.MiddleRight
        Lbllogin.Location = New Point(981, 603)
        Lbllogin.Name = "Lbllogin"
        Lbllogin.Size = New Size(256, 28)
        Lbllogin.TabIndex = 116
        Lbllogin.Text = "Login Account                  " & vbCrLf
        ' 
        ' Confirmid
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1262, 640)
        Controls.Add(Lbllogin)
        Controls.Add(Btnverify)
        Controls.Add(TextBox1)
        Controls.Add(Btnconfirm)
        Controls.Add(Txtcustomerid)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Controls.Add(Btnexit)
        Controls.Add(Btnminimize)
        FormBorderStyle = FormBorderStyle.None
        Name = "Confirmid"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Confirmid"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Btnexit As Button
    Friend WithEvents Btnminimize As Button
    Friend WithEvents Btnconfirm As Button
    Friend WithEvents Txtcustomerid As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Btnverify As Button
    Friend WithEvents Lbllogin As Label
End Class
