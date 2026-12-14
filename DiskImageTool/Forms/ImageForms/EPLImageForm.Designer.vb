<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EPLImageForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PanelBottom = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnClose = New System.Windows.Forms.Button()
        Me.PanelMain = New System.Windows.Forms.Panel()
        Me.TableLayoutPanelGrids = New System.Windows.Forms.TableLayoutPanel()
        Me.LblTracks = New System.Windows.Forms.Label()
        Me.LblSectors = New System.Windows.Forms.Label()
        Me.DataGridViewTracks = New System.Windows.Forms.DataGridView()
        Me.DataGridViewSectors = New System.Windows.Forms.DataGridView()
        Me.PanelLabel = New System.Windows.Forms.Panel()
        Me.TxtLabel = New System.Windows.Forms.TextBox()
        Me.LblDiskLabel = New System.Windows.Forms.Label()
        Me.TableLayoutPanelHeader = New System.Windows.Forms.TableLayoutPanel()
        Me.LblVolume = New System.Windows.Forms.Label()
        Me.TxtVolume = New System.Windows.Forms.TextBox()
        Me.LblTotalVolumes = New System.Windows.Forms.Label()
        Me.TxtTotalVolumes = New System.Windows.Forms.TextBox()
        Me.LblFamily = New System.Windows.Forms.Label()
        Me.TxtFamily = New System.Windows.Forms.TextBox()
        Me.LblType = New System.Windows.Forms.Label()
        Me.TxtType = New System.Windows.Forms.TextBox()
        Me.LblPtf = New System.Windows.Forms.Label()
        Me.TxtPtf = New System.Windows.Forms.TextBox()
        Me.LblPmr = New System.Windows.Forms.Label()
        Me.TxtPmr = New System.Windows.Forms.TextBox()
        Me.LblWriteProtect = New System.Windows.Forms.Label()
        Me.TxtWriteProtect = New System.Windows.Forms.TextBox()
        Me.LblVersion = New System.Windows.Forms.Label()
        Me.TxtVersion = New System.Windows.Forms.TextBox()
        Me.LblChecksum = New System.Windows.Forms.Label()
        Me.TxtChecksum = New System.Windows.Forms.TextBox()
        Me.PanelBottom.SuspendLayout()
        Me.PanelMain.SuspendLayout()
        Me.TableLayoutPanelGrids.SuspendLayout()
        CType(Me.DataGridViewTracks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridViewSectors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelLabel.SuspendLayout()
        Me.TableLayoutPanelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelBottom
        '
        Me.PanelBottom.Controls.Add(Me.BtnClose)
        Me.PanelBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelBottom.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.PanelBottom.Location = New System.Drawing.Point(0, 637)
        Me.PanelBottom.Margin = New System.Windows.Forms.Padding(0)
        Me.PanelBottom.Name = "PanelBottom"
        Me.PanelBottom.Padding = New System.Windows.Forms.Padding(6, 10, 6, 10)
        Me.PanelBottom.Size = New System.Drawing.Size(1100, 43)
        Me.PanelBottom.TabIndex = 1
        Me.PanelBottom.WrapContents = False
        '
        'BtnClose
        '
        Me.BtnClose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BtnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnClose.Location = New System.Drawing.Point(1007, 10)
        Me.BtnClose.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.BtnClose.Name = "BtnClose"
        Me.BtnClose.Size = New System.Drawing.Size(75, 23)
        Me.BtnClose.TabIndex = 0
        Me.BtnClose.Text = "{&Close}"
        Me.BtnClose.UseVisualStyleBackColor = True
        '
        'PanelMain
        '
        Me.PanelMain.Controls.Add(Me.TableLayoutPanelGrids)
        Me.PanelMain.Controls.Add(Me.PanelLabel)
        Me.PanelMain.Controls.Add(Me.TableLayoutPanelHeader)
        Me.PanelMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelMain.Location = New System.Drawing.Point(0, 0)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Padding = New System.Windows.Forms.Padding(12, 12, 12, 6)
        Me.PanelMain.Size = New System.Drawing.Size(1100, 637)
        Me.PanelMain.TabIndex = 0
        '
        'TableLayoutPanelGrids
        '
        Me.TableLayoutPanelGrids.ColumnCount = 2
        Me.TableLayoutPanelGrids.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanelGrids.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanelGrids.Controls.Add(Me.LblTracks, 0, 0)
        Me.TableLayoutPanelGrids.Controls.Add(Me.LblSectors, 1, 0)
        Me.TableLayoutPanelGrids.Controls.Add(Me.DataGridViewTracks, 0, 1)
        Me.TableLayoutPanelGrids.Controls.Add(Me.DataGridViewSectors, 1, 1)
        Me.TableLayoutPanelGrids.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanelGrids.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize
        Me.TableLayoutPanelGrids.Location = New System.Drawing.Point(12, 268)
        Me.TableLayoutPanelGrids.Name = "TableLayoutPanelGrids"
        Me.TableLayoutPanelGrids.RowCount = 2
        Me.TableLayoutPanelGrids.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelGrids.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanelGrids.Size = New System.Drawing.Size(1076, 363)
        Me.TableLayoutPanelGrids.TabIndex = 2
        '
        'LblTracks
        '
        Me.LblTracks.AutoSize = True
        Me.LblTracks.Location = New System.Drawing.Point(3, 0)
        Me.LblTracks.Margin = New System.Windows.Forms.Padding(3, 0, 8, 4)
        Me.LblTracks.Name = "LblTracks"
        Me.LblTracks.Size = New System.Drawing.Size(48, 13)
        Me.LblTracks.TabIndex = 0
        Me.LblTracks.Text = "{Tracks}"
        '
        'LblSectors
        '
        Me.LblSectors.AutoSize = True
        Me.LblSectors.Location = New System.Drawing.Point(332, 0)
        Me.LblSectors.Margin = New System.Windows.Forms.Padding(12, 0, 8, 4)
        Me.LblSectors.Name = "LblSectors"
        Me.LblSectors.Size = New System.Drawing.Size(51, 13)
        Me.LblSectors.TabIndex = 1
        Me.LblSectors.Text = "{Sectors}"
        '
        'DataGridViewTracks
        '
        Me.DataGridViewTracks.AllowUserToAddRows = False
        Me.DataGridViewTracks.AllowUserToDeleteRows = False
        Me.DataGridViewTracks.AllowUserToResizeRows = False
        Me.DataGridViewTracks.BackgroundColor = System.Drawing.SystemColors.Window
        Me.DataGridViewTracks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewTracks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridViewTracks.Location = New System.Drawing.Point(0, 17)
        Me.DataGridViewTracks.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.DataGridViewTracks.MultiSelect = False
        Me.DataGridViewTracks.Name = "DataGridViewTracks"
        Me.DataGridViewTracks.ReadOnly = True
        Me.DataGridViewTracks.RowHeadersVisible = False
        Me.DataGridViewTracks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridViewTracks.Size = New System.Drawing.Size(312, 346)
        Me.DataGridViewTracks.TabIndex = 1
        '
        'DataGridViewSectors
        '
        Me.DataGridViewSectors.AllowUserToAddRows = False
        Me.DataGridViewSectors.AllowUserToDeleteRows = False
        Me.DataGridViewSectors.AllowUserToResizeRows = False
        Me.DataGridViewSectors.BackgroundColor = System.Drawing.SystemColors.Window
        Me.DataGridViewSectors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewSectors.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridViewSectors.Location = New System.Drawing.Point(328, 17)
        Me.DataGridViewSectors.Margin = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.DataGridViewSectors.MultiSelect = False
        Me.DataGridViewSectors.Name = "DataGridViewSectors"
        Me.DataGridViewSectors.ReadOnly = True
        Me.DataGridViewSectors.RowHeadersVisible = False
        Me.DataGridViewSectors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridViewSectors.Size = New System.Drawing.Size(748, 346)
        Me.DataGridViewSectors.TabIndex = 2
        '
        'PanelLabel
        '
        Me.PanelLabel.Controls.Add(Me.TxtLabel)
        Me.PanelLabel.Controls.Add(Me.LblDiskLabel)
        Me.PanelLabel.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelLabel.Location = New System.Drawing.Point(12, 156)
        Me.PanelLabel.Name = "PanelLabel"
        Me.PanelLabel.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.PanelLabel.Size = New System.Drawing.Size(1076, 112)
        Me.PanelLabel.TabIndex = 1
        '
        'TxtLabel
        '
        Me.TxtLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtLabel.Location = New System.Drawing.Point(0, 17)
        Me.TxtLabel.Multiline = True
        Me.TxtLabel.Name = "TxtLabel"
        Me.TxtLabel.ReadOnly = True
        Me.TxtLabel.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TxtLabel.Size = New System.Drawing.Size(1076, 87)
        Me.TxtLabel.TabIndex = 1
        '
        'LblDiskLabel
        '
        Me.LblDiskLabel.AutoSize = True
        Me.LblDiskLabel.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblDiskLabel.Location = New System.Drawing.Point(0, 0)
        Me.LblDiskLabel.Name = "LblDiskLabel"
        Me.LblDiskLabel.Padding = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.LblDiskLabel.Size = New System.Drawing.Size(74, 17)
        Me.LblDiskLabel.TabIndex = 0
        Me.LblDiskLabel.Text = "{Volume Label}"
        '
        'TableLayoutPanelHeader
        '
        Me.TableLayoutPanelHeader.AutoSize = True
        Me.TableLayoutPanelHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.TableLayoutPanelHeader.ColumnCount = 4
        Me.TableLayoutPanelHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanelHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180.0!))
        Me.TableLayoutPanelHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanelHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220.0!))
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblVolume, 0, 0)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtVolume, 1, 0)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblTotalVolumes, 2, 0)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtTotalVolumes, 3, 0)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblFamily, 0, 1)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtFamily, 1, 1)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblType, 2, 1)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtType, 3, 1)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblPtf, 0, 2)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtPtf, 1, 2)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblPmr, 2, 2)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtPmr, 3, 2)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblWriteProtect, 0, 3)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtWriteProtect, 1, 3)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblVersion, 2, 3)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtVersion, 3, 3)
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblChecksum, 0, 4)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtChecksum, 1, 4)
        Me.TableLayoutPanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanelHeader.Location = New System.Drawing.Point(12, 12)
        Me.TableLayoutPanelHeader.Name = "TableLayoutPanelHeader"
        Me.TableLayoutPanelHeader.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.TableLayoutPanelHeader.RowCount = 5
        Me.TableLayoutPanelHeader.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelHeader.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelHeader.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelHeader.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelHeader.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelHeader.Size = New System.Drawing.Size(1076, 144)
        Me.TableLayoutPanelHeader.TabIndex = 0
        '
        'LblVolume
        '
        Me.LblVolume.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblVolume.AutoSize = True
        Me.LblVolume.Location = New System.Drawing.Point(3, 7)
        Me.LblVolume.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblVolume.Name = "LblVolume"
        Me.LblVolume.Size = New System.Drawing.Size(45, 13)
        Me.LblVolume.TabIndex = 0
        Me.LblVolume.Text = "{Volume}"
        '
        'TxtVolume
        '
        Me.TxtVolume.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtVolume.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtVolume.Location = New System.Drawing.Point(59, 3)
        Me.TxtVolume.Name = "TxtVolume"
        Me.TxtVolume.ReadOnly = True
        Me.TxtVolume.Size = New System.Drawing.Size(174, 20)
        Me.TxtVolume.TabIndex = 1
        '
        'LblTotalVolumes
        '
        Me.LblTotalVolumes.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblTotalVolumes.AutoSize = True
        Me.LblTotalVolumes.Location = New System.Drawing.Point(242, 7)
        Me.LblTotalVolumes.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblTotalVolumes.Name = "LblTotalVolumes"
        Me.LblTotalVolumes.Size = New System.Drawing.Size(78, 13)
        Me.LblTotalVolumes.TabIndex = 2
        Me.LblTotalVolumes.Text = "{Total Volumes}"
        '
        'TxtTotalVolumes
        '
        Me.TxtTotalVolumes.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtTotalVolumes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtTotalVolumes.Location = New System.Drawing.Point(329, 3)
        Me.TxtTotalVolumes.Name = "TxtTotalVolumes"
        Me.TxtTotalVolumes.ReadOnly = True
        Me.TxtTotalVolumes.Size = New System.Drawing.Size(214, 20)
        Me.TxtTotalVolumes.TabIndex = 3
        '
        'LblFamily
        '
        Me.LblFamily.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblFamily.AutoSize = True
        Me.LblFamily.Location = New System.Drawing.Point(3, 33)
        Me.LblFamily.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblFamily.Name = "LblFamily"
        Me.LblFamily.Size = New System.Drawing.Size(40, 13)
        Me.LblFamily.TabIndex = 4
        Me.LblFamily.Text = "{Family}"
        '
        'TxtFamily
        '
        Me.TxtFamily.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtFamily.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtFamily.Location = New System.Drawing.Point(59, 29)
        Me.TxtFamily.Name = "TxtFamily"
        Me.TxtFamily.ReadOnly = True
        Me.TxtFamily.Size = New System.Drawing.Size(174, 20)
        Me.TxtFamily.TabIndex = 5
        '
        'LblType
        '
        Me.LblType.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblType.AutoSize = True
        Me.LblType.Location = New System.Drawing.Point(242, 33)
        Me.LblType.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblType.Name = "LblType"
        Me.LblType.Size = New System.Drawing.Size(34, 13)
        Me.LblType.TabIndex = 6
        Me.LblType.Text = "{Type}"
        '
        'TxtType
        '
        Me.TxtType.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtType.Location = New System.Drawing.Point(329, 29)
        Me.TxtType.Name = "TxtType"
        Me.TxtType.ReadOnly = True
        Me.TxtType.Size = New System.Drawing.Size(214, 20)
        Me.TxtType.TabIndex = 7
        '
        'LblPtf
        '
        Me.LblPtf.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblPtf.AutoSize = True
        Me.LblPtf.Location = New System.Drawing.Point(3, 59)
        Me.LblPtf.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblPtf.Name = "LblPtf"
        Me.LblPtf.Size = New System.Drawing.Size(58, 13)
        Me.LblPtf.TabIndex = 8
        Me.LblPtf.Text = "{PTF/APAR}"
        '
        'TxtPtf
        '
        Me.TxtPtf.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtPtf.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtPtf.Location = New System.Drawing.Point(59, 55)
        Me.TxtPtf.Name = "TxtPtf"
        Me.TxtPtf.ReadOnly = True
        Me.TxtPtf.Size = New System.Drawing.Size(174, 20)
        Me.TxtPtf.TabIndex = 9
        '
        'LblPmr
        '
        Me.LblPmr.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblPmr.AutoSize = True
        Me.LblPmr.Location = New System.Drawing.Point(242, 59)
        Me.LblPmr.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblPmr.Name = "LblPmr"
        Me.LblPmr.Size = New System.Drawing.Size(33, 13)
        Me.LblPmr.TabIndex = 10
        Me.LblPmr.Text = "{PMR}"
        '
        'TxtPmr
        '
        Me.TxtPmr.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtPmr.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtPmr.Location = New System.Drawing.Point(329, 55)
        Me.TxtPmr.Name = "TxtPmr"
        Me.TxtPmr.ReadOnly = True
        Me.TxtPmr.Size = New System.Drawing.Size(214, 20)
        Me.TxtPmr.TabIndex = 11
        '
        'LblWriteProtect
        '
        Me.LblWriteProtect.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblWriteProtect.AutoSize = True
        Me.LblWriteProtect.Location = New System.Drawing.Point(3, 85)
        Me.LblWriteProtect.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblWriteProtect.Name = "LblWriteProtect"
        Me.LblWriteProtect.Size = New System.Drawing.Size(75, 13)
        Me.LblWriteProtect.TabIndex = 12
        Me.LblWriteProtect.Text = "{Write Protect}"
        '
        'TxtWriteProtect
        '
        Me.TxtWriteProtect.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtWriteProtect.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtWriteProtect.Location = New System.Drawing.Point(59, 81)
        Me.TxtWriteProtect.Name = "TxtWriteProtect"
        Me.TxtWriteProtect.ReadOnly = True
        Me.TxtWriteProtect.Size = New System.Drawing.Size(174, 20)
        Me.TxtWriteProtect.TabIndex = 13
        '
        'LblVersion
        '
        Me.LblVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblVersion.AutoSize = True
        Me.LblVersion.Location = New System.Drawing.Point(242, 85)
        Me.LblVersion.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblVersion.Name = "LblVersion"
        Me.LblVersion.Size = New System.Drawing.Size(45, 13)
        Me.LblVersion.TabIndex = 14
        Me.LblVersion.Text = "{Version}"
        '
        'TxtVersion
        '
        Me.TxtVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtVersion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtVersion.Location = New System.Drawing.Point(329, 81)
        Me.TxtVersion.Name = "TxtVersion"
        Me.TxtVersion.ReadOnly = True
        Me.TxtVersion.Size = New System.Drawing.Size(214, 20)
        Me.TxtVersion.TabIndex = 15
        '
        'LblChecksum
        '
        Me.LblChecksum.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblChecksum.AutoSize = True
        Me.LblChecksum.Location = New System.Drawing.Point(3, 111)
        Me.LblChecksum.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblChecksum.Name = "LblChecksum"
        Me.LblChecksum.Size = New System.Drawing.Size(61, 13)
        Me.LblChecksum.TabIndex = 16
        Me.LblChecksum.Text = "{Checksum}"
        '
        'TxtChecksum
        '
        Me.TxtChecksum.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtChecksum.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtChecksum.Location = New System.Drawing.Point(59, 107)
        Me.TxtChecksum.Name = "TxtChecksum"
        Me.TxtChecksum.ReadOnly = True
        Me.TxtChecksum.Size = New System.Drawing.Size(174, 20)
        Me.TxtChecksum.TabIndex = 17
        '
        'EPLImageForm
        '
        Me.AcceptButton = Me.BtnClose
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnClose
        Me.ClientSize = New System.Drawing.Size(1100, 680)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.PanelBottom)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(900, 520)
        Me.Name = "EPLImageForm"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "{Sector Image Properties}"
        Me.PanelBottom.ResumeLayout(False)
        Me.PanelMain.ResumeLayout(False)
        Me.PanelMain.PerformLayout()
        Me.TableLayoutPanelGrids.ResumeLayout(False)
        Me.TableLayoutPanelGrids.PerformLayout()
        CType(Me.DataGridViewTracks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridViewSectors, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelLabel.ResumeLayout(False)
        Me.PanelLabel.PerformLayout()
        Me.TableLayoutPanelHeader.ResumeLayout(False)
        Me.TableLayoutPanelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BtnClose As Button
    Friend WithEvents DataGridViewSectors As DataGridView
    Friend WithEvents DataGridViewTracks As DataGridView
    Friend WithEvents LblChecksum As Label
    Friend WithEvents LblDiskLabel As Label
    Friend WithEvents LblFamily As Label
    Friend WithEvents LblPmr As Label
    Friend WithEvents LblPtf As Label
    Friend WithEvents LblSectors As Label
    Friend WithEvents LblTotalVolumes As Label
    Friend WithEvents LblTracks As Label
    Friend WithEvents LblType As Label
    Friend WithEvents LblVersion As Label
    Friend WithEvents LblVolume As Label
    Friend WithEvents LblWriteProtect As Label
    Friend WithEvents PanelBottom As FlowLayoutPanel
    Friend WithEvents PanelLabel As Panel
    Friend WithEvents PanelMain As Panel
    Friend WithEvents TableLayoutPanelGrids As TableLayoutPanel
    Friend WithEvents TableLayoutPanelHeader As TableLayoutPanel
    Friend WithEvents TxtChecksum As TextBox
    Friend WithEvents TxtFamily As TextBox
    Friend WithEvents TxtLabel As TextBox
    Friend WithEvents TxtPmr As TextBox
    Friend WithEvents TxtPtf As TextBox
    Friend WithEvents TxtTotalVolumes As TextBox
    Friend WithEvents TxtType As TextBox
    Friend WithEvents TxtVersion As TextBox
    Friend WithEvents TxtVolume As TextBox
    Friend WithEvents TxtWriteProtect As TextBox
End Class
