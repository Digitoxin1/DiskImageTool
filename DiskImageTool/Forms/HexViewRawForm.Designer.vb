<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HexViewRawForm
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
        Dim ToolStripStatusGap As System.Windows.Forms.ToolStripStatusLabel
        Dim ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
        Dim ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HexViewRawForm))
        Me.ToolStripEdit = New System.Windows.Forms.ToolStrip()
        Me.ToolStripBtnCommit = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnUndo = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnRedo = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripDropDownTools = New System.Windows.Forms.ToolStripDropDownButton()
        Me.ToolStripToolsInsertBytes = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripToolsDeleteBytes = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripToolsRemoveSplice = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripToolsRotateTrack = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator9 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripToolsNormalizeTrackSize = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripToolsNormalizeAllTrackSizes = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparatorWeakBits = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripToolsSetWeakBits = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripToolsClearWeakBits = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripStatusExactBitCount = New System.Windows.Forms.ToolStripStatusLabel()
        Me.DataGridDataInspector = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.BtnCopyValue = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStripBottom = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusOffset = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusBlock = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLength = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusTrack = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusSide = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusTrackSector = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusTrackSize = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusChecksumText = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusChecksum = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusBits = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusBytes = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.BtnCopyHex = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnCopyText = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnCopyHexFormatted = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnCopyEncoded = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnPaste = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnExport = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnFind = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnFindNext = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BtnDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnFill4E = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnFill = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparatorFill = New System.Windows.Forms.ToolStripSeparator()
        Me.BtnSelectAll = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnSelectRegion = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnSelectSector = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnSelectData = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BtnAdjustOffset = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparatorGapBytes = New System.Windows.Forms.ToolStripSeparator()
        Me.BtnInsertBytes = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnDeleteBytes = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator11 = New System.Windows.Forms.ToolStripSeparator()
        Me.BtnRemoveSplice = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnRotateTrack = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator10 = New System.Windows.Forms.ToolStripSeparator()
        Me.BtnNormalizeTrackSize = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparatorWeakBitsContext = New System.Windows.Forms.ToolStripSeparator()
        Me.BtnSetWeakBits = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnClearWeakBits = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripBtnCopyText = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnCopyHex = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnCopyHexFormatted = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnFind = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnFindNext = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator8 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripBtnDelete = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnFill4E = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripBtnSelectAll = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripMain = New System.Windows.Forms.ToolStrip()
        Me.ToolStripBtnPaste = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnSelectRegion = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnSelectSector = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnSelectData = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripBtnAdjustOffset = New System.Windows.Forms.ToolStripButton()
        Me.PanelMain = New System.Windows.Forms.Panel()
        Me.PanelSpacer = New System.Windows.Forms.Panel()
        Me.HexBox1 = New DiskImageTool.Hb.Windows.Forms.HexBox()
        Me.TableLayoutPanelTop = New System.Windows.Forms.TableLayoutPanel()
        Me.PanelSectors = New DiskImageTool.SelectablePanel()
        Me.CheckBoxAllTracks = New System.Windows.Forms.CheckBox()
        ToolStripStatusGap = New System.Windows.Forms.ToolStripStatusLabel()
        ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripEdit.SuspendLayout()
        CType(Me.DataGridDataInspector, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip2.SuspendLayout()
        Me.StatusStripBottom.SuspendLayout()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.ToolStripMain.SuspendLayout()
        Me.PanelMain.SuspendLayout()
        Me.TableLayoutPanelTop.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolStripStatusGap
        '
        ToolStripStatusGap.Name = "ToolStripStatusGap"
        ToolStripStatusGap.Size = New System.Drawing.Size(318, 19)
        ToolStripStatusGap.Spring = True
        '
        'ToolStripSeparator2
        '
        ToolStripSeparator2.Name = "ToolStripSeparator2"
        ToolStripSeparator2.Size = New System.Drawing.Size(262, 6)
        '
        'ToolStripSeparator5
        '
        ToolStripSeparator5.Name = "ToolStripSeparator5"
        ToolStripSeparator5.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripEdit
        '
        Me.ToolStripEdit.CanOverflow = False
        Me.ToolStripEdit.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolStripEdit.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStripEdit.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripBtnCommit, Me.ToolStripBtnUndo, Me.ToolStripBtnRedo, Me.ToolStripSeparator3, Me.ToolStripDropDownTools, Me.ToolStripSeparator4})
        Me.ToolStripEdit.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.ToolStripEdit.Location = New System.Drawing.Point(12, 0)
        Me.ToolStripEdit.Name = "ToolStripEdit"
        Me.ToolStripEdit.Size = New System.Drawing.Size(172, 25)
        Me.ToolStripEdit.TabIndex = 0
        Me.ToolStripEdit.TabStop = True
        Me.ToolStripEdit.Text = "ToolStrip1"
        '
        'ToolStripBtnCommit
        '
        Me.ToolStripBtnCommit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripBtnCommit.Image = CType(resources.GetObject("ToolStripBtnCommit.Image"), System.Drawing.Image)
        Me.ToolStripBtnCommit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnCommit.Name = "ToolStripBtnCommit"
        Me.ToolStripBtnCommit.Size = New System.Drawing.Size(63, 22)
        Me.ToolStripBtnCommit.Text = "{Commit}"
        Me.ToolStripBtnCommit.ToolTipText = "{Commit Changes}"
        '
        'ToolStripBtnUndo
        '
        Me.ToolStripBtnUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnUndo.Image = Global.DiskImageTool.My.Resources.Resources.Undo
        Me.ToolStripBtnUndo.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnUndo.Name = "ToolStripBtnUndo"
        Me.ToolStripBtnUndo.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripBtnRedo
        '
        Me.ToolStripBtnRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnRedo.Image = Global.DiskImageTool.My.Resources.Resources.Redo
        Me.ToolStripBtnRedo.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnRedo.Name = "ToolStripBtnRedo"
        Me.ToolStripBtnRedo.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripDropDownTools
        '
        Me.ToolStripDropDownTools.AutoToolTip = False
        Me.ToolStripDropDownTools.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripDropDownTools.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripToolsInsertBytes, Me.ToolStripToolsDeleteBytes, Me.ToolStripSeparator7, Me.ToolStripToolsRemoveSplice, Me.ToolStripToolsRotateTrack, Me.ToolStripSeparator9, Me.ToolStripToolsNormalizeTrackSize, Me.ToolStripToolsNormalizeAllTrackSizes, Me.ToolStripSeparatorWeakBits, Me.ToolStripToolsSetWeakBits, Me.ToolStripToolsClearWeakBits})
        Me.ToolStripDropDownTools.Image = CType(resources.GetObject("ToolStripDropDownTools.Image"), System.Drawing.Image)
        Me.ToolStripDropDownTools.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripDropDownTools.Name = "ToolStripDropDownTools"
        Me.ToolStripDropDownTools.Size = New System.Drawing.Size(48, 22)
        Me.ToolStripDropDownTools.Text = "Tools"
        '
        'ToolStripToolsInsertBytes
        '
        Me.ToolStripToolsInsertBytes.Name = "ToolStripToolsInsertBytes"
        Me.ToolStripToolsInsertBytes.Size = New System.Drawing.Size(193, 22)
        Me.ToolStripToolsInsertBytes.Text = "{Insert Bytes}"
        '
        'ToolStripToolsDeleteBytes
        '
        Me.ToolStripToolsDeleteBytes.Name = "ToolStripToolsDeleteBytes"
        Me.ToolStripToolsDeleteBytes.Size = New System.Drawing.Size(193, 22)
        Me.ToolStripToolsDeleteBytes.Text = "{Delete Selected Bytes}"
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(190, 6)
        '
        'ToolStripToolsRemoveSplice
        '
        Me.ToolStripToolsRemoveSplice.Name = "ToolStripToolsRemoveSplice"
        Me.ToolStripToolsRemoveSplice.Size = New System.Drawing.Size(193, 22)
        Me.ToolStripToolsRemoveSplice.Text = "{Remove Splice Here}"
        '
        'ToolStripToolsRotateTrack
        '
        Me.ToolStripToolsRotateTrack.Name = "ToolStripToolsRotateTrack"
        Me.ToolStripToolsRotateTrack.Size = New System.Drawing.Size(193, 22)
        Me.ToolStripToolsRotateTrack.Text = "{Rotate Track Here}"
        '
        'ToolStripSeparator9
        '
        Me.ToolStripSeparator9.Name = "ToolStripSeparator9"
        Me.ToolStripSeparator9.Size = New System.Drawing.Size(190, 6)
        '
        'ToolStripToolsNormalizeTrackSize
        '
        Me.ToolStripToolsNormalizeTrackSize.Name = "ToolStripToolsNormalizeTrackSize"
        Me.ToolStripToolsNormalizeTrackSize.Size = New System.Drawing.Size(193, 22)
        Me.ToolStripToolsNormalizeTrackSize.Text = "{NormalizeTrackSize}"
        '
        'ToolStripToolsNormalizeAllTrackSizes
        '
        Me.ToolStripToolsNormalizeAllTrackSizes.Name = "ToolStripToolsNormalizeAllTrackSizes"
        Me.ToolStripToolsNormalizeAllTrackSizes.Size = New System.Drawing.Size(220, 22)
        Me.ToolStripToolsNormalizeAllTrackSizes.Text = "{Normalize All Track Sizes}"
        '
        'ToolStripSeparatorWeakBits
        '
        Me.ToolStripSeparatorWeakBits.Name = "ToolStripSeparatorWeakBits"
        Me.ToolStripSeparatorWeakBits.Size = New System.Drawing.Size(190, 6)
        Me.ToolStripSeparatorWeakBits.Visible = False
        '
        'ToolStripToolsSetWeakBits
        '
        Me.ToolStripToolsSetWeakBits.Name = "ToolStripToolsSetWeakBits"
        Me.ToolStripToolsSetWeakBits.Size = New System.Drawing.Size(220, 22)
        Me.ToolStripToolsSetWeakBits.Text = "{Set Weak Bits}"
        Me.ToolStripToolsSetWeakBits.Visible = False
        '
        'ToolStripToolsClearWeakBits
        '
        Me.ToolStripToolsClearWeakBits.Name = "ToolStripToolsClearWeakBits"
        Me.ToolStripToolsClearWeakBits.Size = New System.Drawing.Size(220, 22)
        Me.ToolStripToolsClearWeakBits.Text = "{Clear Weak Bits}"
        Me.ToolStripToolsClearWeakBits.Visible = False
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripStatusExactBitCount
        '
        Me.ToolStripStatusExactBitCount.AutoSize = False
        Me.ToolStripStatusExactBitCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusExactBitCount.ForeColor = System.Drawing.Color.Green
        Me.ToolStripStatusExactBitCount.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusExactBitCount.Name = "ToolStripStatusExactBitCount"
        Me.ToolStripStatusExactBitCount.Size = New System.Drawing.Size(20, 19)
        '
        'DataGridDataInspector
        '
        Me.DataGridDataInspector.BackgroundColor = System.Drawing.SystemColors.Window
        Me.DataGridDataInspector.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DataGridDataInspector.ContextMenuStrip = Me.ContextMenuStrip2
        Me.DataGridDataInspector.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridDataInspector.GridColor = System.Drawing.SystemColors.ControlLight
        Me.DataGridDataInspector.Location = New System.Drawing.Point(668, 4)
        Me.DataGridDataInspector.Name = "DataGridDataInspector"
        Me.DataGridDataInspector.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.DataGridDataInspector.Size = New System.Drawing.Size(264, 491)
        Me.DataGridDataInspector.TabIndex = 2
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnCopyValue})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(184, 26)
        '
        'BtnCopyValue
        '
        Me.BtnCopyValue.Name = "BtnCopyValue"
        Me.BtnCopyValue.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.BtnCopyValue.Size = New System.Drawing.Size(183, 22)
        Me.BtnCopyValue.Text = "{&Copy Value}"
        '
        'StatusStripBottom
        '
        Me.StatusStripBottom.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusOffset, Me.ToolStripStatusBlock, Me.ToolStripStatusLength, ToolStripStatusGap, Me.ToolStripStatusTrack, Me.ToolStripStatusSide, Me.ToolStripStatusTrackSector, Me.ToolStripStatusTrackSize, Me.ToolStripStatusChecksumText, Me.ToolStripStatusChecksum, Me.ToolStripStatusExactBitCount, Me.ToolStripStatusBits, Me.ToolStripStatusBytes})
        Me.StatusStripBottom.Location = New System.Drawing.Point(0, 549)
        Me.StatusStripBottom.Name = "StatusStripBottom"
        Me.StatusStripBottom.Size = New System.Drawing.Size(944, 24)
        Me.StatusStripBottom.TabIndex = 3
        '
        'ToolStripStatusOffset
        '
        Me.ToolStripStatusOffset.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right
        Me.ToolStripStatusOffset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusOffset.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusOffset.Name = "ToolStripStatusOffset"
        Me.ToolStripStatusOffset.Size = New System.Drawing.Size(51, 19)
        Me.ToolStripStatusOffset.Text = "{Offset}"
        Me.ToolStripStatusOffset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripStatusBlock
        '
        Me.ToolStripStatusBlock.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right
        Me.ToolStripStatusBlock.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusBlock.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusBlock.Name = "ToolStripStatusBlock"
        Me.ToolStripStatusBlock.Size = New System.Drawing.Size(48, 19)
        Me.ToolStripStatusBlock.Text = "{Block}"
        Me.ToolStripStatusBlock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripStatusLength
        '
        Me.ToolStripStatusLength.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right
        Me.ToolStripStatusLength.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusLength.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusLength.Name = "ToolStripStatusLength"
        Me.ToolStripStatusLength.Size = New System.Drawing.Size(56, 19)
        Me.ToolStripStatusLength.Text = "{Length}"
        Me.ToolStripStatusLength.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripStatusTrack
        '
        Me.ToolStripStatusTrack.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusTrack.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusTrack.Name = "ToolStripStatusTrack"
        Me.ToolStripStatusTrack.Size = New System.Drawing.Size(47, 19)
        Me.ToolStripStatusTrack.Text = "{Track}"
        Me.ToolStripStatusTrack.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripStatusSide
        '
        Me.ToolStripStatusSide.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusSide.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusSide.Name = "ToolStripStatusSide"
        Me.ToolStripStatusSide.Size = New System.Drawing.Size(41, 19)
        Me.ToolStripStatusSide.Text = "{Side}"
        Me.ToolStripStatusSide.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripStatusTrackSector
        '
        Me.ToolStripStatusTrackSector.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusTrackSector.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusTrackSector.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusTrackSector.Name = "ToolStripStatusTrackSector"
        Me.ToolStripStatusTrackSector.Size = New System.Drawing.Size(62, 19)
        Me.ToolStripStatusTrackSector.Text = "{SectorId}"
        Me.ToolStripStatusTrackSector.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripStatusTrackSize
        '
        Me.ToolStripStatusTrackSize.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusTrackSize.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusTrackSize.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusTrackSize.Name = "ToolStripStatusTrackSize"
        Me.ToolStripStatusTrackSize.Size = New System.Drawing.Size(39, 19)
        Me.ToolStripStatusTrackSize.Text = "{Size}"
        Me.ToolStripStatusTrackSize.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripStatusChecksumText
        '
        Me.ToolStripStatusChecksumText.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusChecksumText.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusChecksumText.Margin = New System.Windows.Forms.Padding(2, 3, 0, 2)
        Me.ToolStripStatusChecksumText.Name = "ToolStripStatusChecksumText"
        Me.ToolStripStatusChecksumText.Size = New System.Drawing.Size(78, 19)
        Me.ToolStripStatusChecksumText.Text = "{Checksum:}"
        Me.ToolStripStatusChecksumText.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripStatusChecksum
        '
        Me.ToolStripStatusChecksum.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusChecksum.Margin = New System.Windows.Forms.Padding(0, 3, 2, 2)
        Me.ToolStripStatusChecksum.Name = "ToolStripStatusChecksum"
        Me.ToolStripStatusChecksum.Size = New System.Drawing.Size(40, 19)
        Me.ToolStripStatusChecksum.Text = "{Valid}"
        Me.ToolStripStatusChecksum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripStatusBits
        '
        Me.ToolStripStatusBits.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusBits.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusBits.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusBits.Name = "ToolStripStatusBits"
        Me.ToolStripStatusBits.Size = New System.Drawing.Size(38, 19)
        Me.ToolStripStatusBits.Text = "{Bits}"
        Me.ToolStripStatusBits.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ToolStripStatusBytes
        '
        Me.ToolStripStatusBytes.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left
        Me.ToolStripStatusBytes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripStatusBytes.Margin = New System.Windows.Forms.Padding(2, 3, 2, 2)
        Me.ToolStripStatusBytes.Name = "ToolStripStatusBytes"
        Me.ToolStripStatusBytes.Size = New System.Drawing.Size(47, 19)
        Me.ToolStripStatusBytes.Text = "{Bytes}"
        Me.ToolStripStatusBytes.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnCopyHex, Me.BtnCopyText, Me.BtnCopyHexFormatted, Me.BtnCopyEncoded, Me.BtnPaste, Me.BtnExport, ToolStripSeparator2, Me.BtnFind, Me.BtnFindNext, Me.ToolStripMenuItem1, Me.BtnDelete, Me.BtnFill4E, Me.BtnFill, Me.ToolStripSeparatorFill, Me.BtnSelectAll, Me.BtnSelectRegion, Me.BtnSelectSector, Me.BtnSelectData, Me.ToolStripSeparator1, Me.BtnAdjustOffset, Me.ToolStripSeparatorGapBytes, Me.BtnInsertBytes, Me.BtnDeleteBytes, Me.ToolStripSeparator11, Me.BtnRemoveSplice, Me.BtnRotateTrack, Me.ToolStripSeparator10, Me.BtnNormalizeTrackSize, Me.ToolStripSeparatorWeakBitsContext, Me.BtnSetWeakBits, Me.BtnClearWeakBits})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(266, 508)
        '
        'BtnCopyHex
        '
        Me.BtnCopyHex.Image = Global.DiskImageTool.My.Resources.Resources.Copy
        Me.BtnCopyHex.Name = "BtnCopyHex"
        Me.BtnCopyHex.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.BtnCopyHex.Size = New System.Drawing.Size(265, 22)
        Me.BtnCopyHex.Text = "{Copy &Hex}"
        '
        'BtnCopyText
        '
        Me.BtnCopyText.Image = Global.DiskImageTool.My.Resources.Resources.TextBlock
        Me.BtnCopyText.Name = "BtnCopyText"
        Me.BtnCopyText.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.T), System.Windows.Forms.Keys)
        Me.BtnCopyText.Size = New System.Drawing.Size(265, 22)
        Me.BtnCopyText.Text = "{Copy &Text}"
        '
        'BtnCopyHexFormatted
        '
        Me.BtnCopyHexFormatted.Image = Global.DiskImageTool.My.Resources.Resources.CopyHexFormatted
        Me.BtnCopyHexFormatted.Name = "BtnCopyHexFormatted"
        Me.BtnCopyHexFormatted.ShortcutKeys = CType(((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Shift) _
            Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.BtnCopyHexFormatted.Size = New System.Drawing.Size(265, 22)
        Me.BtnCopyHexFormatted.Text = "{Copy Hex &Formatted}"
        '
        'BtnCopyEncoded
        '
        Me.BtnCopyEncoded.Name = "BtnCopyEncoded"
        Me.BtnCopyEncoded.Size = New System.Drawing.Size(265, 22)
        Me.BtnCopyEncoded.Text = "{Copy Encoded}"
        '
        'BtnPaste
        '
        Me.BtnPaste.Image = Global.DiskImageTool.My.Resources.Resources.PasteReplace
        Me.BtnPaste.Name = "BtnPaste"
        Me.BtnPaste.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.V), System.Windows.Forms.Keys)
        Me.BtnPaste.Size = New System.Drawing.Size(265, 22)
        Me.BtnPaste.Text = "{&Paste Over}"
        '
        'BtnExport
        '
        Me.BtnExport.Image = Global.DiskImageTool.My.Resources.Resources.Export
        Me.BtnExport.Name = "BtnExport"
        Me.BtnExport.Size = New System.Drawing.Size(265, 22)
        Me.BtnExport.Text = "{&Export}"
        '
        'BtnFind
        '
        Me.BtnFind.Name = "BtnFind"
        Me.BtnFind.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.BtnFind.Size = New System.Drawing.Size(265, 22)
        Me.BtnFind.Text = "{Find}"
        '
        'BtnFindNext
        '
        Me.BtnFindNext.Name = "BtnFindNext"
        Me.BtnFindNext.ShortcutKeys = System.Windows.Forms.Keys.F3
        Me.BtnFindNext.Size = New System.Drawing.Size(265, 22)
        Me.BtnFindNext.Text = "{Find Next}"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(262, 6)
        '
        'BtnDelete
        '
        Me.BtnDelete.Image = Global.DiskImageTool.My.Resources.Resources.Fill00
        Me.BtnDelete.Name = "BtnDelete"
        Me.BtnDelete.ShortcutKeys = System.Windows.Forms.Keys.Delete
        Me.BtnDelete.Size = New System.Drawing.Size(265, 22)
        Me.BtnDelete.Text = "{Fill Selection with 0x00}"
        '
        'BtnFill4E
        '
        Me.BtnFill4E.Image = Global.DiskImageTool.My.Resources.Resources.Fill4E
        Me.BtnFill4E.Name = "BtnFill4E"
        Me.BtnFill4E.ShortcutKeys = CType((System.Windows.Forms.Keys.Shift Or System.Windows.Forms.Keys.Delete), System.Windows.Forms.Keys)
        Me.BtnFill4E.Size = New System.Drawing.Size(265, 22)
        Me.BtnFill4E.Text = "{Fill Selection with 0x4E}"
        '
        'BtnFill
        '
        Me.BtnFill.Name = "BtnFill"
        Me.BtnFill.Size = New System.Drawing.Size(265, 22)
        Me.BtnFill.Text = "{Fill Selection}"
        '
        'ToolStripSeparatorFill
        '
        Me.ToolStripSeparatorFill.Name = "ToolStripSeparatorFill"
        Me.ToolStripSeparatorFill.Size = New System.Drawing.Size(262, 6)
        '
        'BtnSelectAll
        '
        Me.BtnSelectAll.Image = Global.DiskImageTool.My.Resources.Resources.SelectAll
        Me.BtnSelectAll.Name = "BtnSelectAll"
        Me.BtnSelectAll.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.A), System.Windows.Forms.Keys)
        Me.BtnSelectAll.Size = New System.Drawing.Size(265, 22)
        Me.BtnSelectAll.Text = "{Select &All}"
        '
        'BtnSelectRegion
        '
        Me.BtnSelectRegion.Image = Global.DiskImageTool.My.Resources.Resources.SelectSector
        Me.BtnSelectRegion.Name = "BtnSelectRegion"
        Me.BtnSelectRegion.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.R), System.Windows.Forms.Keys)
        Me.BtnSelectRegion.Size = New System.Drawing.Size(265, 22)
        Me.BtnSelectRegion.Text = "{Select &Region}"
        '
        'BtnSelectSector
        '
        Me.BtnSelectSector.Image = Global.DiskImageTool.My.Resources.Resources.SelectSector
        Me.BtnSelectSector.Name = "BtnSelectSector"
        Me.BtnSelectSector.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.BtnSelectSector.Size = New System.Drawing.Size(265, 22)
        Me.BtnSelectSector.Text = "{Select &Sector}"
        '
        'BtnSelectData
        '
        Me.BtnSelectData.Image = Global.DiskImageTool.My.Resources.Resources.SelectSector
        Me.BtnSelectData.Name = "BtnSelectData"
        Me.BtnSelectData.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D), System.Windows.Forms.Keys)
        Me.BtnSelectData.Size = New System.Drawing.Size(265, 22)
        Me.BtnSelectData.Text = "{Select &Data}"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(262, 6)
        '
        'BtnAdjustOffset
        '
        Me.BtnAdjustOffset.Name = "BtnAdjustOffset"
        Me.BtnAdjustOffset.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O), System.Windows.Forms.Keys)
        Me.BtnAdjustOffset.Size = New System.Drawing.Size(265, 22)
        Me.BtnAdjustOffset.Text = "{Adjust Bit &Offset}"
        '
        'ToolStripSeparatorGapBytes
        '
        Me.ToolStripSeparatorGapBytes.Name = "ToolStripSeparatorGapBytes"
        Me.ToolStripSeparatorGapBytes.Size = New System.Drawing.Size(262, 6)
        '
        'BtnInsertBytes
        '
        Me.BtnInsertBytes.Name = "BtnInsertBytes"
        Me.BtnInsertBytes.Size = New System.Drawing.Size(265, 22)
        Me.BtnInsertBytes.Text = "{Insert Bytes}"
        '
        'BtnDeleteBytes
        '
        Me.BtnDeleteBytes.Name = "BtnDeleteBytes"
        Me.BtnDeleteBytes.Size = New System.Drawing.Size(265, 22)
        Me.BtnDeleteBytes.Text = "{Delete Selected Bytes}"
        '
        'ToolStripSeparator11
        '
        Me.ToolStripSeparator11.Name = "ToolStripSeparator11"
        Me.ToolStripSeparator11.Size = New System.Drawing.Size(262, 6)
        '
        'BtnRemoveSplice
        '
        Me.BtnRemoveSplice.Name = "BtnRemoveSplice"
        Me.BtnRemoveSplice.Size = New System.Drawing.Size(265, 22)
        Me.BtnRemoveSplice.Text = "{Remove Splice Here}"
        '
        'BtnRotateTrack
        '
        Me.BtnRotateTrack.Name = "BtnRotateTrack"
        Me.BtnRotateTrack.Size = New System.Drawing.Size(265, 22)
        Me.BtnRotateTrack.Text = "{Rotate Track Here}"
        '
        'ToolStripSeparator10
        '
        Me.ToolStripSeparator10.Name = "ToolStripSeparator10"
        Me.ToolStripSeparator10.Size = New System.Drawing.Size(262, 6)
        '
        'BtnNormalizeTrackSize
        '
        Me.BtnNormalizeTrackSize.Name = "BtnNormalizeTrackSize"
        Me.BtnNormalizeTrackSize.Size = New System.Drawing.Size(265, 22)
        Me.BtnNormalizeTrackSize.Text = "{Normalize Track Size}"
        '
        'ToolStripSeparatorWeakBitsContext
        '
        Me.ToolStripSeparatorWeakBitsContext.Name = "ToolStripSeparatorWeakBitsContext"
        Me.ToolStripSeparatorWeakBitsContext.Size = New System.Drawing.Size(262, 6)
        Me.ToolStripSeparatorWeakBitsContext.Visible = False
        '
        'BtnSetWeakBits
        '
        Me.BtnSetWeakBits.Name = "BtnSetWeakBits"
        Me.BtnSetWeakBits.Size = New System.Drawing.Size(265, 22)
        Me.BtnSetWeakBits.Text = "{Set Weak Bits}"
        Me.BtnSetWeakBits.Visible = False
        '
        'BtnClearWeakBits
        '
        Me.BtnClearWeakBits.Name = "BtnClearWeakBits"
        Me.BtnClearWeakBits.Size = New System.Drawing.Size(265, 22)
        Me.BtnClearWeakBits.Text = "{Clear Weak Bits}"
        Me.BtnClearWeakBits.Visible = False
        '
        'ToolStripBtnCopyText
        '
        Me.ToolStripBtnCopyText.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnCopyText.Image = Global.DiskImageTool.My.Resources.Resources.TextBlock
        Me.ToolStripBtnCopyText.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnCopyText.Name = "ToolStripBtnCopyText"
        Me.ToolStripBtnCopyText.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripBtnCopyHex
        '
        Me.ToolStripBtnCopyHex.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnCopyHex.Image = Global.DiskImageTool.My.Resources.Resources.Copy
        Me.ToolStripBtnCopyHex.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnCopyHex.Name = "ToolStripBtnCopyHex"
        Me.ToolStripBtnCopyHex.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripBtnCopyHexFormatted
        '
        Me.ToolStripBtnCopyHexFormatted.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnCopyHexFormatted.Image = Global.DiskImageTool.My.Resources.Resources.CopyHexFormatted
        Me.ToolStripBtnCopyHexFormatted.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnCopyHexFormatted.Name = "ToolStripBtnCopyHexFormatted"
        Me.ToolStripBtnCopyHexFormatted.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripBtnFind
        '
        Me.ToolStripBtnFind.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnFind.Image = Global.DiskImageTool.My.Resources.Resources.Search
        Me.ToolStripBtnFind.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnFind.Name = "ToolStripBtnFind"
        Me.ToolStripBtnFind.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripBtnFindNext
        '
        Me.ToolStripBtnFindNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnFindNext.Image = Global.DiskImageTool.My.Resources.Resources.FindNext
        Me.ToolStripBtnFindNext.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnFindNext.Name = "ToolStripBtnFindNext"
        Me.ToolStripBtnFindNext.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripSeparator8
        '
        Me.ToolStripSeparator8.Name = "ToolStripSeparator8"
        Me.ToolStripSeparator8.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripBtnDelete
        '
        Me.ToolStripBtnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnDelete.Image = Global.DiskImageTool.My.Resources.Resources.Fill00
        Me.ToolStripBtnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnDelete.Name = "ToolStripBtnDelete"
        Me.ToolStripBtnDelete.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripBtnFill4E
        '
        Me.ToolStripBtnFill4E.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnFill4E.Image = Global.DiskImageTool.My.Resources.Resources.Fill4E
        Me.ToolStripBtnFill4E.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnFill4E.Name = "ToolStripBtnFill4E"
        Me.ToolStripBtnFill4E.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripBtnSelectAll
        '
        Me.ToolStripBtnSelectAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnSelectAll.Image = Global.DiskImageTool.My.Resources.Resources.SelectAll
        Me.ToolStripBtnSelectAll.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnSelectAll.Name = "ToolStripBtnSelectAll"
        Me.ToolStripBtnSelectAll.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripMain
        '
        Me.ToolStripMain.BackColor = System.Drawing.SystemColors.Control
        Me.ToolStripMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStripMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripBtnCopyText, Me.ToolStripBtnCopyHex, Me.ToolStripBtnCopyHexFormatted, Me.ToolStripBtnPaste, ToolStripSeparator5, Me.ToolStripBtnFind, Me.ToolStripBtnFindNext, Me.ToolStripSeparator8, Me.ToolStripBtnDelete, Me.ToolStripBtnFill4E, Me.ToolStripSeparator6, Me.ToolStripBtnSelectAll, Me.ToolStripBtnSelectRegion, Me.ToolStripBtnSelectSector, Me.ToolStripBtnSelectData, Me.ToolStripBtnAdjustOffset})
        Me.ToolStripMain.Location = New System.Drawing.Point(0, 0)
        Me.ToolStripMain.Name = "ToolStripMain"
        Me.ToolStripMain.Padding = New System.Windows.Forms.Padding(12, 0, 12, 0)
        Me.ToolStripMain.Size = New System.Drawing.Size(944, 25)
        Me.ToolStripMain.TabIndex = 0
        Me.ToolStripMain.TabStop = True
        '
        'ToolStripBtnPaste
        '
        Me.ToolStripBtnPaste.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnPaste.Image = Global.DiskImageTool.My.Resources.Resources.PasteReplace
        Me.ToolStripBtnPaste.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnPaste.Name = "ToolStripBtnPaste"
        Me.ToolStripBtnPaste.Size = New System.Drawing.Size(23, 22)
        '
        'ToolStripBtnSelectRegion
        '
        Me.ToolStripBtnSelectRegion.Image = Global.DiskImageTool.My.Resources.Resources.SelectSector
        Me.ToolStripBtnSelectRegion.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnSelectRegion.Name = "ToolStripBtnSelectRegion"
        Me.ToolStripBtnSelectRegion.Size = New System.Drawing.Size(72, 22)
        Me.ToolStripBtnSelectRegion.Text = "{Region}"
        Me.ToolStripBtnSelectRegion.ToolTipText = "{Select Region}"
        '
        'ToolStripBtnSelectSector
        '
        Me.ToolStripBtnSelectSector.Image = Global.DiskImageTool.My.Resources.Resources.SelectSector
        Me.ToolStripBtnSelectSector.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnSelectSector.Name = "ToolStripBtnSelectSector"
        Me.ToolStripBtnSelectSector.Size = New System.Drawing.Size(68, 22)
        Me.ToolStripBtnSelectSector.Text = "{Sector}"
        Me.ToolStripBtnSelectSector.ToolTipText = "{Select Sector}"
        '
        'ToolStripBtnSelectData
        '
        Me.ToolStripBtnSelectData.Image = Global.DiskImageTool.My.Resources.Resources.SelectSector
        Me.ToolStripBtnSelectData.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnSelectData.Name = "ToolStripBtnSelectData"
        Me.ToolStripBtnSelectData.Size = New System.Drawing.Size(59, 22)
        Me.ToolStripBtnSelectData.Text = "{Data}"
        Me.ToolStripBtnSelectData.ToolTipText = "{Select Data}"
        '
        'ToolStripBtnAdjustOffset
        '
        Me.ToolStripBtnAdjustOffset.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripBtnAdjustOffset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripBtnAdjustOffset.Image = Global.DiskImageTool.My.Resources.Resources.AdjustOffset
        Me.ToolStripBtnAdjustOffset.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripBtnAdjustOffset.Margin = New System.Windows.Forms.Padding(6, 1, 0, 2)
        Me.ToolStripBtnAdjustOffset.Name = "ToolStripBtnAdjustOffset"
        Me.ToolStripBtnAdjustOffset.Size = New System.Drawing.Size(23, 22)
        '
        'PanelMain
        '
        Me.PanelMain.Controls.Add(Me.DataGridDataInspector)
        Me.PanelMain.Controls.Add(Me.PanelSpacer)
        Me.PanelMain.Controls.Add(Me.HexBox1)
        Me.PanelMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelMain.Location = New System.Drawing.Point(0, 50)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Padding = New System.Windows.Forms.Padding(12, 4, 12, 4)
        Me.PanelMain.Size = New System.Drawing.Size(944, 499)
        Me.PanelMain.TabIndex = 2
        '
        'PanelSpacer
        '
        Me.PanelSpacer.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelSpacer.Location = New System.Drawing.Point(662, 4)
        Me.PanelSpacer.Name = "PanelSpacer"
        Me.PanelSpacer.Size = New System.Drawing.Size(6, 491)
        Me.PanelSpacer.TabIndex = 1
        '
        'HexBox1
        '
        '
        '
        '
        Me.HexBox1.BuiltInContextMenu.CopyMenuItemImage = Nothing
        Me.HexBox1.BuiltInContextMenu.CopyMenuItemText = "{Copy Text}"
        Me.HexBox1.BuiltInContextMenu.CutMenuItemImage = Nothing
        Me.HexBox1.BuiltInContextMenu.CutMenuItemText = Nothing
        Me.HexBox1.BuiltInContextMenu.PasteMenuItemImage = Nothing
        Me.HexBox1.BuiltInContextMenu.PasteMenuItemText = Nothing
        Me.HexBox1.BuiltInContextMenu.SelectAllMenuItemImage = Nothing
        Me.HexBox1.BuiltInContextMenu.SelectAllMenuItemText = "{Select All}"
        Me.HexBox1.ColumnInfoVisible = True
        Me.HexBox1.ContextMenuStrip = Me.ContextMenuStrip1
        Me.HexBox1.Dock = System.Windows.Forms.DockStyle.Left
        Me.HexBox1.Font = New System.Drawing.Font("Courier New", 9.75!)
        Me.HexBox1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.HexBox1.HexViewTextColor = System.Drawing.SystemColors.ControlText
        Me.HexBox1.LineInfoVisible = True
        Me.HexBox1.Location = New System.Drawing.Point(12, 4)
        Me.HexBox1.Name = "HexBox1"
        Me.HexBox1.ReadOnly = True
        Me.HexBox1.ShadowSelectionColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.HexBox1.Size = New System.Drawing.Size(650, 491)
        Me.HexBox1.StringViewVisible = True
        Me.HexBox1.TabIndex = 0
        Me.HexBox1.UseFixedBytesPerLine = True
        Me.HexBox1.VScrollBarVisible = False
        '
        'TableLayoutPanelTop
        '
        Me.TableLayoutPanelTop.AutoSize = True
        Me.TableLayoutPanelTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.TableLayoutPanelTop.ColumnCount = 3
        Me.TableLayoutPanelTop.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanelTop.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanelTop.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanelTop.Controls.Add(Me.ToolStripEdit, 0, 0)
        Me.TableLayoutPanelTop.Controls.Add(Me.PanelSectors, 1, 0)
        Me.TableLayoutPanelTop.Controls.Add(Me.CheckBoxAllTracks, 2, 0)
        Me.TableLayoutPanelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanelTop.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize
        Me.TableLayoutPanelTop.Location = New System.Drawing.Point(0, 25)
        Me.TableLayoutPanelTop.Name = "TableLayoutPanelTop"
        Me.TableLayoutPanelTop.Padding = New System.Windows.Forms.Padding(12, 0, 12, 0)
        Me.TableLayoutPanelTop.RowCount = 1
        Me.TableLayoutPanelTop.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanelTop.Size = New System.Drawing.Size(944, 25)
        Me.TableLayoutPanelTop.TabIndex = 1
        '
        'PanelSectors
        '
        Me.PanelSectors.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelSectors.Location = New System.Drawing.Point(184, 0)
        Me.PanelSectors.Margin = New System.Windows.Forms.Padding(0)
        Me.PanelSectors.Name = "PanelSectors"
        Me.PanelSectors.Padding = New System.Windows.Forms.Padding(2, 4, 0, 4)
        Me.PanelSectors.Size = New System.Drawing.Size(657, 25)
        Me.PanelSectors.TabIndex = 1
        Me.PanelSectors.TabStop = True
        '
        'CheckBoxAllTracks
        '
        Me.CheckBoxAllTracks.AutoSize = True
        Me.CheckBoxAllTracks.Location = New System.Drawing.Point(844, 3)
        Me.CheckBoxAllTracks.Name = "CheckBoxAllTracks"
        Me.CheckBoxAllTracks.Padding = New System.Windows.Forms.Padding(4, 2, 0, 0)
        Me.CheckBoxAllTracks.Size = New System.Drawing.Size(85, 19)
        Me.CheckBoxAllTracks.TabIndex = 2
        Me.CheckBoxAllTracks.Text = "{All Tracks}"
        Me.CheckBoxAllTracks.UseVisualStyleBackColor = True
        '
        'HexViewRawForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(944, 573)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.TableLayoutPanelTop)
        Me.Controls.Add(Me.ToolStripMain)
        Me.Controls.Add(Me.StatusStripBottom)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(960, 1280)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(960, 480)
        Me.Name = "HexViewRawForm"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.ToolStripEdit.ResumeLayout(False)
        Me.ToolStripEdit.PerformLayout()
        CType(Me.DataGridDataInspector, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip2.ResumeLayout(False)
        Me.StatusStripBottom.ResumeLayout(False)
        Me.StatusStripBottom.PerformLayout()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ToolStripMain.ResumeLayout(False)
        Me.ToolStripMain.PerformLayout()
        Me.PanelMain.ResumeLayout(False)
        Me.TableLayoutPanelTop.ResumeLayout(False)
        Me.TableLayoutPanelTop.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridDataInspector As DataGridView
    Friend WithEvents StatusStripBottom As StatusStrip
    Friend WithEvents ToolStripStatusOffset As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusBlock As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLength As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusBytes As ToolStripStatusLabel
    Friend WithEvents HexBox1 As Hb.Windows.Forms.HexBox
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents BtnCopyValue As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents BtnCopyText As ToolStripMenuItem
    Friend WithEvents BtnCopyHex As ToolStripMenuItem
    Friend WithEvents BtnCopyHexFormatted As ToolStripMenuItem
    Friend WithEvents BtnFind As ToolStripMenuItem
    Friend WithEvents BtnFindNext As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripSeparator
    Friend WithEvents BtnSelectAll As ToolStripMenuItem
    Friend WithEvents ToolStripBtnCopyText As ToolStripButton
    Friend WithEvents ToolStripBtnCopyHex As ToolStripButton
    Friend WithEvents ToolStripBtnCopyHexFormatted As ToolStripButton
    Friend WithEvents ToolStripBtnFind As ToolStripButton
    Friend WithEvents ToolStripBtnFindNext As ToolStripButton
    Friend WithEvents ToolStripSeparator8 As ToolStripSeparator
    Friend WithEvents ToolStripBtnSelectAll As ToolStripButton
    Friend WithEvents ToolStripMain As ToolStrip
    Friend WithEvents ToolStripBtnSelectRegion As ToolStripButton
    Friend WithEvents BtnSelectRegion As ToolStripMenuItem
    Friend WithEvents BtnSelectSector As ToolStripMenuItem
    Friend WithEvents ToolStripBtnSelectSector As ToolStripButton
    Friend WithEvents ToolStripStatusTrack As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusSide As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusTrackSector As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusTrackSize As ToolStripStatusLabel
    Friend WithEvents BtnSelectData As ToolStripMenuItem
    Friend WithEvents ToolStripStatusChecksumText As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusChecksum As ToolStripStatusLabel
    Friend WithEvents ToolStripBtnSelectData As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents BtnAdjustOffset As ToolStripMenuItem
    Friend WithEvents BtnRemoveSplice As ToolStripMenuItem
    Friend WithEvents BtnRotateTrack As ToolStripMenuItem
    Friend WithEvents BtnNormalizeTrackSize As ToolStripMenuItem
    Friend WithEvents ToolStripSeparatorGapBytes As ToolStripSeparator
    Friend WithEvents BtnInsertBytes As ToolStripMenuItem
    Friend WithEvents BtnDeleteBytes As ToolStripMenuItem
    Friend WithEvents ToolStripBtnAdjustOffset As ToolStripButton
    Friend WithEvents ToolStripStatusBits As ToolStripStatusLabel
    Friend WithEvents PanelSectors As DiskImageTool.SelectablePanel
    Friend WithEvents BtnCopyEncoded As ToolStripMenuItem
    Friend WithEvents ToolStripStatusExactBitCount As ToolStripStatusLabel
    Friend WithEvents PanelMain As Panel
    Friend WithEvents PanelSpacer As Panel
    Friend WithEvents ToolStripEdit As ToolStrip
    Friend WithEvents ToolStripBtnCommit As ToolStripButton
    Friend WithEvents ToolStripBtnUndo As ToolStripButton
    Friend WithEvents ToolStripBtnRedo As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents TableLayoutPanelTop As TableLayoutPanel
    Friend WithEvents CheckBoxAllTracks As CheckBox
    Friend WithEvents ToolStripBtnPaste As ToolStripButton
    Friend WithEvents BtnPaste As ToolStripMenuItem
    Friend WithEvents BtnExport As ToolStripMenuItem
    Friend WithEvents BtnDelete As ToolStripMenuItem
    Friend WithEvents BtnFill4E As ToolStripMenuItem
    Friend WithEvents BtnFill As ToolStripMenuItem
    Friend WithEvents ToolStripSeparatorFill As ToolStripSeparator
    Friend WithEvents ToolStripBtnDelete As ToolStripButton
    Friend WithEvents ToolStripBtnFill4E As ToolStripButton
    Friend WithEvents ToolStripSeparator6 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ToolStripDropDownTools As ToolStripDropDownButton
    Friend WithEvents ToolStripToolsInsertBytes As ToolStripMenuItem
    Friend WithEvents ToolStripToolsDeleteBytes As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator7 As ToolStripSeparator
    Friend WithEvents ToolStripToolsRemoveSplice As ToolStripMenuItem
    Friend WithEvents ToolStripToolsRotateTrack As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator9 As ToolStripSeparator
    Friend WithEvents ToolStripToolsNormalizeTrackSize As ToolStripMenuItem
    Friend WithEvents ToolStripToolsNormalizeAllTrackSizes As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator11 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator10 As ToolStripSeparator
    Friend WithEvents ToolStripSeparatorWeakBits As ToolStripSeparator
    Friend WithEvents ToolStripToolsSetWeakBits As ToolStripMenuItem
    Friend WithEvents ToolStripToolsClearWeakBits As ToolStripMenuItem
    Friend WithEvents ToolStripSeparatorWeakBitsContext As ToolStripSeparator
    Friend WithEvents BtnSetWeakBits As ToolStripMenuItem
    Friend WithEvents BtnClearWeakBits As ToolStripMenuItem
End Class
