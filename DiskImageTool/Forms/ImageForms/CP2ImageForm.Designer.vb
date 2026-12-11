<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CP2ImageForm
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
        Me.TableLayoutPanelHeader = New System.Windows.Forms.TableLayoutPanel()
        Me.LblVersion = New System.Windows.Forms.Label()
        Me.TxtVersion = New System.Windows.Forms.TextBox()
        Me.PanelBottom.SuspendLayout()
        Me.PanelMain.SuspendLayout()
        Me.TableLayoutPanelGrids.SuspendLayout()
        CType(Me.DataGridViewTracks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridViewSectors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelBottom
        '
        Me.PanelBottom.Controls.Add(Me.BtnClose)
        Me.PanelBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelBottom.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.PanelBottom.Location = New System.Drawing.Point(0, 518)
        Me.PanelBottom.Margin = New System.Windows.Forms.Padding(0)
        Me.PanelBottom.Name = "PanelBottom"
        Me.PanelBottom.Padding = New System.Windows.Forms.Padding(6, 10, 6, 10)
        Me.PanelBottom.Size = New System.Drawing.Size(900, 43)
        Me.PanelBottom.TabIndex = 1
        Me.PanelBottom.WrapContents = False
        '
        'BtnClose
        '
        Me.BtnClose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BtnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnClose.Location = New System.Drawing.Point(807, 10)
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
        Me.PanelMain.Controls.Add(Me.TableLayoutPanelHeader)
        Me.PanelMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelMain.Location = New System.Drawing.Point(0, 0)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Padding = New System.Windows.Forms.Padding(12, 12, 12, 6)
        Me.PanelMain.Size = New System.Drawing.Size(900, 518)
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
        Me.TableLayoutPanelGrids.Location = New System.Drawing.Point(12, 54)
        Me.TableLayoutPanelGrids.Name = "TableLayoutPanelGrids"
        Me.TableLayoutPanelGrids.RowCount = 2
        Me.TableLayoutPanelGrids.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelGrids.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanelGrids.Size = New System.Drawing.Size(876, 458)
        Me.TableLayoutPanelGrids.TabIndex = 1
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
        Me.LblSectors.Location = New System.Drawing.Point(232, 0)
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
        Me.DataGridViewTracks.Size = New System.Drawing.Size(212, 441)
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
        Me.DataGridViewSectors.Location = New System.Drawing.Point(228, 17)
        Me.DataGridViewSectors.Margin = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.DataGridViewSectors.MultiSelect = False
        Me.DataGridViewSectors.Name = "DataGridViewSectors"
        Me.DataGridViewSectors.ReadOnly = True
        Me.DataGridViewSectors.RowHeadersVisible = False
        Me.DataGridViewSectors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridViewSectors.Size = New System.Drawing.Size(648, 441)
        Me.DataGridViewSectors.TabIndex = 2
        '
        'TableLayoutPanelHeader
        '
        Me.TableLayoutPanelHeader.AutoSize = True
        Me.TableLayoutPanelHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.TableLayoutPanelHeader.ColumnCount = 2
        Me.TableLayoutPanelHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanelHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanelHeader.Controls.Add(Me.LblVersion, 0, 0)
        Me.TableLayoutPanelHeader.Controls.Add(Me.TxtVersion, 1, 0)
        Me.TableLayoutPanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanelHeader.Location = New System.Drawing.Point(12, 12)
        Me.TableLayoutPanelHeader.Name = "TableLayoutPanelHeader"
        Me.TableLayoutPanelHeader.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
        Me.TableLayoutPanelHeader.RowCount = 1
        Me.TableLayoutPanelHeader.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelHeader.Size = New System.Drawing.Size(876, 42)
        Me.TableLayoutPanelHeader.TabIndex = 0
        '
        'LblVersion
        '
        Me.LblVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblVersion.AutoSize = True
        Me.LblVersion.Location = New System.Drawing.Point(3, 6)
        Me.LblVersion.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.LblVersion.Name = "LblVersion"
        Me.LblVersion.Size = New System.Drawing.Size(50, 13)
        Me.LblVersion.TabIndex = 0
        Me.LblVersion.Text = "{Version}"
        '
        'TxtVersion
        '
        Me.TxtVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TxtVersion.Location = New System.Drawing.Point(64, 3)
        Me.TxtVersion.Name = "TxtVersion"
        Me.TxtVersion.ReadOnly = True
        Me.TxtVersion.Size = New System.Drawing.Size(180, 20)
        Me.TxtVersion.TabIndex = 1
        '
        'CP2ImageForm
        '
        Me.AcceptButton = Me.BtnClose
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnClose
        Me.ClientSize = New System.Drawing.Size(900, 561)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.PanelBottom)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(720, 420)
        Me.Name = "CP2ImageForm"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "{Image Properties}"
        Me.PanelBottom.ResumeLayout(False)
        Me.PanelMain.ResumeLayout(False)
        Me.PanelMain.PerformLayout()
        Me.TableLayoutPanelGrids.ResumeLayout(False)
        Me.TableLayoutPanelGrids.PerformLayout()
        CType(Me.DataGridViewTracks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridViewSectors, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanelHeader.ResumeLayout(False)
        Me.TableLayoutPanelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BtnClose As Button
    Friend WithEvents DataGridViewTracks As DataGridView
    Friend WithEvents DataGridViewSectors As DataGridView
    Friend WithEvents TableLayoutPanelGrids As TableLayoutPanel
    Friend WithEvents LblTracks As Label
    Friend WithEvents LblSectors As Label
    Friend WithEvents TableLayoutPanelHeader As TableLayoutPanel
    Friend WithEvents LblVersion As Label
    Friend WithEvents TxtVersion As TextBox
    Friend WithEvents PanelBottom As FlowLayoutPanel
    Friend WithEvents PanelMain As Panel
End Class
