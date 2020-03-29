<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lstviewChannels = New System.Windows.Forms.ListView()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.lblError = New System.Windows.Forms.Label()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.lstbxPictures = New System.Windows.Forms.ListBox()
        Me.lstbxChannels = New System.Windows.Forms.ListBox()
        Me.btnLiveTV = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.BunifuFlatButton1 = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.BunifuFlatButton2 = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.Foters_Cable_TV.My.Resources.Resources.FotersLogoLargeGrey
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.PictureBox1.Location = New System.Drawing.Point(16, 16)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(120, 24)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'lstviewChannels
        '
        Me.lstviewChannels.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstviewChannels.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.lstviewChannels.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstviewChannels.ForeColor = System.Drawing.Color.White
        Me.lstviewChannels.HideSelection = False
        Me.lstviewChannels.LargeImageList = Me.ImageList1
        Me.lstviewChannels.Location = New System.Drawing.Point(0, 56)
        Me.lstviewChannels.MultiSelect = False
        Me.lstviewChannels.Name = "lstviewChannels"
        Me.lstviewChannels.Size = New System.Drawing.Size(800, 392)
        Me.lstviewChannels.SmallImageList = Me.ImageList1
        Me.lstviewChannels.TabIndex = 1
        Me.lstviewChannels.UseCompatibleStateImageBehavior = False
        '
        'ImageList1
        '
        Me.ImageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit
        Me.ImageList1.ImageSize = New System.Drawing.Size(80, 40)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        '
        'lblError
        '
        Me.lblError.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblError.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblError.ForeColor = System.Drawing.Color.DimGray
        Me.lblError.Location = New System.Drawing.Point(0, 152)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New System.Drawing.Size(800, 48)
        Me.lblError.TabIndex = 2
        Me.lblError.Text = "Loading..."
        Me.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.Color.DimGray
        Me.btnRefresh.Location = New System.Drawing.Point(336, 360)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(104, 40)
        Me.btnRefresh.TabIndex = 3
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'lstbxPictures
        '
        Me.lstbxPictures.FormattingEnabled = True
        Me.lstbxPictures.ItemHeight = 15
        Me.lstbxPictures.Location = New System.Drawing.Point(560, 32)
        Me.lstbxPictures.Name = "lstbxPictures"
        Me.lstbxPictures.Size = New System.Drawing.Size(216, 229)
        Me.lstbxPictures.Sorted = True
        Me.lstbxPictures.TabIndex = 4
        Me.lstbxPictures.Visible = False
        '
        'lstbxChannels
        '
        Me.lstbxChannels.FormattingEnabled = True
        Me.lstbxChannels.ItemHeight = 15
        Me.lstbxChannels.Location = New System.Drawing.Point(560, 8)
        Me.lstbxChannels.Name = "lstbxChannels"
        Me.lstbxChannels.Size = New System.Drawing.Size(216, 229)
        Me.lstbxChannels.Sorted = True
        Me.lstbxChannels.TabIndex = 5
        Me.lstbxChannels.Visible = False
        '
        'btnLiveTV
        '
        Me.btnLiveTV.Activecolor = System.Drawing.Color.Transparent
        Me.btnLiveTV.BackColor = System.Drawing.Color.Transparent
        Me.btnLiveTV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnLiveTV.BorderRadius = 0
        Me.btnLiveTV.ButtonText = "Live TV"
        Me.btnLiveTV.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.btnLiveTV.DisabledColor = System.Drawing.Color.Gray
        Me.btnLiveTV.Iconcolor = System.Drawing.Color.Transparent
        Me.btnLiveTV.Iconimage = Nothing
        Me.btnLiveTV.Iconimage_right = Nothing
        Me.btnLiveTV.Iconimage_right_Selected = Nothing
        Me.btnLiveTV.Iconimage_Selected = Nothing
        Me.btnLiveTV.IconMarginLeft = 0
        Me.btnLiveTV.IconMarginRight = 0
        Me.btnLiveTV.IconRightVisible = False
        Me.btnLiveTV.IconRightZoom = 0R
        Me.btnLiveTV.IconVisible = True
        Me.btnLiveTV.IconZoom = 90.0R
        Me.btnLiveTV.IsTab = False
        Me.btnLiveTV.Location = New System.Drawing.Point(152, 0)
        Me.btnLiveTV.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.btnLiveTV.Name = "btnLiveTV"
        Me.btnLiveTV.Normalcolor = System.Drawing.Color.Transparent
        Me.btnLiveTV.OnHovercolor = System.Drawing.Color.Transparent
        Me.btnLiveTV.OnHoverTextColor = System.Drawing.Color.LightGray
        Me.btnLiveTV.selected = True
        Me.btnLiveTV.Size = New System.Drawing.Size(64, 56)
        Me.btnLiveTV.TabIndex = 6
        Me.btnLiveTV.Text = "Live TV"
        Me.btnLiveTV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLiveTV.Textcolor = System.Drawing.Color.DimGray
        Me.btnLiveTV.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'BunifuFlatButton1
        '
        Me.BunifuFlatButton1.Activecolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton1.BackColor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BunifuFlatButton1.BorderRadius = 0
        Me.BunifuFlatButton1.ButtonText = "Live Radio"
        Me.BunifuFlatButton1.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.BunifuFlatButton1.DisabledColor = System.Drawing.Color.Gray
        Me.BunifuFlatButton1.Iconcolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton1.Iconimage = Nothing
        Me.BunifuFlatButton1.Iconimage_right = Nothing
        Me.BunifuFlatButton1.Iconimage_right_Selected = Nothing
        Me.BunifuFlatButton1.Iconimage_Selected = Nothing
        Me.BunifuFlatButton1.IconMarginLeft = 0
        Me.BunifuFlatButton1.IconMarginRight = 0
        Me.BunifuFlatButton1.IconRightVisible = False
        Me.BunifuFlatButton1.IconRightZoom = 0R
        Me.BunifuFlatButton1.IconVisible = True
        Me.BunifuFlatButton1.IconZoom = 90.0R
        Me.BunifuFlatButton1.IsTab = False
        Me.BunifuFlatButton1.Location = New System.Drawing.Point(224, 0)
        Me.BunifuFlatButton1.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.BunifuFlatButton1.Name = "BunifuFlatButton1"
        Me.BunifuFlatButton1.Normalcolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton1.OnHovercolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton1.OnHoverTextColor = System.Drawing.Color.LightGray
        Me.BunifuFlatButton1.selected = True
        Me.BunifuFlatButton1.Size = New System.Drawing.Size(80, 56)
        Me.BunifuFlatButton1.TabIndex = 7
        Me.BunifuFlatButton1.Text = "Live Radio"
        Me.BunifuFlatButton1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BunifuFlatButton1.Textcolor = System.Drawing.Color.DimGray
        Me.BunifuFlatButton1.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'BunifuFlatButton2
        '
        Me.BunifuFlatButton2.Activecolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton2.BackColor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BunifuFlatButton2.BorderRadius = 0
        Me.BunifuFlatButton2.ButtonText = "Movies+TV"
        Me.BunifuFlatButton2.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.BunifuFlatButton2.DisabledColor = System.Drawing.Color.Gray
        Me.BunifuFlatButton2.Iconcolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton2.Iconimage = Nothing
        Me.BunifuFlatButton2.Iconimage_right = Nothing
        Me.BunifuFlatButton2.Iconimage_right_Selected = Nothing
        Me.BunifuFlatButton2.Iconimage_Selected = Nothing
        Me.BunifuFlatButton2.IconMarginLeft = 0
        Me.BunifuFlatButton2.IconMarginRight = 0
        Me.BunifuFlatButton2.IconRightVisible = False
        Me.BunifuFlatButton2.IconRightZoom = 0R
        Me.BunifuFlatButton2.IconVisible = True
        Me.BunifuFlatButton2.IconZoom = 90.0R
        Me.BunifuFlatButton2.IsTab = False
        Me.BunifuFlatButton2.Location = New System.Drawing.Point(320, 0)
        Me.BunifuFlatButton2.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.BunifuFlatButton2.Name = "BunifuFlatButton2"
        Me.BunifuFlatButton2.Normalcolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton2.OnHovercolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton2.OnHoverTextColor = System.Drawing.Color.LightGray
        Me.BunifuFlatButton2.selected = True
        Me.BunifuFlatButton2.Size = New System.Drawing.Size(88, 56)
        Me.BunifuFlatButton2.TabIndex = 8
        Me.BunifuFlatButton2.Text = "Movies+TV"
        Me.BunifuFlatButton2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BunifuFlatButton2.Textcolor = System.Drawing.Color.DimGray
        Me.BunifuFlatButton2.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 2500
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BunifuFlatButton2)
        Me.Controls.Add(Me.BunifuFlatButton1)
        Me.Controls.Add(Me.btnLiveTV)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.lstviewChannels)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lstbxPictures)
        Me.Controls.Add(Me.lstbxChannels)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.999999!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.MinimumSize = New System.Drawing.Size(816, 489)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Foters"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lstviewChannels As ListView
    Friend WithEvents lblError As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents lstbxPictures As ListBox
    Friend WithEvents lstbxChannels As ListBox
    Friend WithEvents btnLiveTV As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents BunifuFlatButton1 As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents BunifuFlatButton2 As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents Timer1 As Timer
End Class
