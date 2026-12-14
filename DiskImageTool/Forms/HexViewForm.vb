Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports DiskImageTool.DiskImage
Imports DiskImageTool.Hb.Windows.Forms
Imports DiskImageTool.HexView

Public Class HexViewForm
    Private WithEvents CheckBoxAbsolute As CheckBox
    Private WithEvents CheckBoxSync As ToolStripCheckBox
    Private WithEvents ComboTrack As ComboTrack
    Private WithEvents NumericCluster As ToolStripNumericUpDown
    Private WithEvents NumericSector As ToolStripNumericUpDown
    Public Shared ReadOnly ALT_BACK_COLOR As Color = Color.FromArgb(246, 246, 252)
    Public Shared ReadOnly PROTECTED_BACK_COLOR As Color = Color.LightPink
    Private Const WM_CLIPBOARDUPDATE As Integer = &H31D
    Private ReadOnly _BPB As BiosParameterBlock
    Private ReadOnly _Changes As Stack(Of List(Of HexChange))
    Private ReadOnly _ClusterNavigator As Boolean
    Private ReadOnly _HexViewSectorData As HexViewSectorData
    Private ReadOnly _RedoChanges As Stack(Of List(Of HexChange))
    Private ReadOnly _SectorNavigator As Boolean
    Private ReadOnly _SyncBlocks As Boolean
    Private Shared _AbsoluteOffset As Boolean
    Private _CachedSelectedLength As Long = -1
    Private _CurrentHexViewData As HexViewData
    Private _CurrentIndex As Integer = -1
    Private _CurrentSector As UInteger = 0
    Private _CurrentSelectionLength As Long = -1
    Private _CurrentSelectionStart As Long = -1
    Private _IgnoreEvent As Boolean = False
    Private _Initialized As Boolean = False
    Private _LastSearch As HexSearch
    Private _Modified As Boolean = False
    Private _RegionDescriptions As Dictionary(Of UInteger, HexViewHighlightRegion)
    Private _StartingCluster As UShort = 0
    Private _StoredCellValue As String
    Private _DataGridInspector As HexViewDataGridInspector

    Public Sub New(HexViewSectorData As HexViewSectorData, SectorNavigator As Boolean, ClusterNavigator As Boolean, SyncBlocks As Boolean)
        ' This call is required by the designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.

        _HexViewSectorData = HexViewSectorData
        _BPB = _HexViewSectorData.Disk.BPB
        _Changes = New Stack(Of List(Of HexChange))
        _RedoChanges = New Stack(Of List(Of HexChange))
        _CurrentHexViewData = Nothing
        _SectorNavigator = SectorNavigator
        _ClusterNavigator = ClusterNavigator
        _SyncBlocks = SyncBlocks
        _LastSearch = New HexSearch

        If Not _BPB.IsValid Then
            _BPB = BuildBPB(CInt(_HexViewSectorData.Disk.Image.Length))
        End If

        If Not _BPB.IsValid Then
            _ClusterNavigator = False
            If _BPB.BytesPerSector = 0 Then
                _BPB.BytesPerSector = 512
            End If
        End If

        HexBox1.BytesPerSector = _BPB.BytesPerSector
        HexBox1.SectorSeparatorVisible = True
        HexBox1.ReadOnly = False

        SetControlSize()
        PopulateFillValues()

        If HexViewSectorData.Description = "" Then
            Me.Text = My.Resources.Caption_HexEditor
        Else
            Me.Text = HexViewSectorData.Description
        End If

        CmbGroups.Size = New Drawing.Size(If(_SyncBlocks, 130, 218), CmbGroups.Size.Height)
        CmbGroups.DropDownWidth = CmbGroups.Width

        LblGroups.Visible = Not _SectorNavigator And Not _ClusterNavigator
        CmbGroups.Visible = Not _SectorNavigator And Not _ClusterNavigator
        BtnSelectTrack.Visible = _ClusterNavigator
        ToolStripBtnSelectTrack.Visible = _ClusterNavigator

        BtnCopyValue.Enabled = False

        If _ClusterNavigator Then
            InitializeTrackNavigator()
        End If

        If _SectorNavigator Then
            InitializeSectorNavigator()
        End If

        If _ClusterNavigator Then
            InitializeClusterNavigator()
        End If

        If _SyncBlocks Then
            InitializeSyncCheckBox()
        End If

        If _HexViewSectorData.ShowAbsoluteOffset Then
            InitializeAbsoluteCheckBox()
        End If

        LocalizeForm()
    End Sub

    Private Sub LocalizeForm()
        BtnCopyHex.Text = My.Resources.Menu_CopyHex
        BtnCopyHexFormatted.Text = My.Resources.Menu_CopyHexFormatted
        BtnCopyText.Text = My.Resources.Menu_CopyText
        BtnCopyValue.Text = My.Resources.Menu_CopyValue
        BtnDelete.Text = String.Format(My.Resources.Label_FillSelectionWith, "0x00")
        BtnFill.Text = My.Resources.Label_FillSelection
        BtnFillF6.Text = String.Format(My.Resources.Label_FillSelectionWith, "0xF6")
        BtnFind.Text = My.Resources.Label_Find
        BtnFindNext.Text = My.Resources.Label_FindNext
        BtnExport.Text = My.Resources.Menu_Export
        BtnPaste.Text = My.Resources.Menu_PasteOver
        BtnRedo.Text = My.Resources.Menu_Redo
        BtnSelectAll.Text = My.Resources.Menu_SelectAll
        BtnUndo.Text = My.Resources.Menu_Undo
        HexBox1.BuiltInContextMenu.CopyMenuItemText = WithoutHotkey(My.Resources.Menu_CopyText)
        HexBox1.BuiltInContextMenu.SelectAllMenuItemText = My.Resources.Label_SelectAll
        LblGroups.Text = My.Resources.Label_Display
        If CheckBoxAbsolute IsNot Nothing Then
            CheckBoxAbsolute.Text = My.Resources.Label_Absolute
        End If
        ToolStripBtnCommit.Text = My.Resources.Label_Commit
        ToolStripBtnCommit.ToolTipText = My.Resources.Label_CommitChanges
        ToolStripBtnCopyHex.Text = WithoutHotkey(My.Resources.Menu_CopyHex)
        ToolStripBtnCopyHexFormatted.Text = WithoutHotkey(My.Resources.Menu_CopyHexFormatted)
        ToolStripBtnCopyText.Text = WithoutHotkey(My.Resources.Menu_CopyText)
        ToolStripBtnDelete.Text = String.Format(My.Resources.Label_FillSelectionWith, "0x00")
        ToolStripBtnFillF6.Text = String.Format(My.Resources.Label_FillSelectionWith, "0xF6")
        ToolStripBtnFind.Text = My.Resources.Label_Find
        ToolStripBtnFindNext.Text = My.Resources.Label_FindNext
        ToolStripBtnPaste.Text = WithoutHotkey(My.Resources.Menu_PasteOver)
        ToolStripBtnRedo.Text = WithoutHotkey(My.Resources.Menu_Redo)
        ToolStripBtnSelectAll.Text = My.Resources.Label_SelectAll
        ToolStripBtnSelectTrack.ToolTipText = My.Resources.Label_Track
        ToolStripBtnUndo.Text = WithoutHotkey(My.Resources.Menu_Undo)
    End Sub


    Public ReadOnly Property Modified As Boolean
        Get
            Return _Modified
        End Get
    End Property

    Public Sub SetStartingCluster(Cluster As UShort)
        _StartingCluster = Cluster
    End Sub

    Public Shared Function Display(HexViewSectorData As HexViewSectorData,
                                   SectorNavigator As Boolean,
                                   ClusterNavigator As Boolean,
                                   SyncBlocks As Boolean,
                                   Optional Cluster? As UShort = Nothing) As Boolean

        Using Dlg As New HexViewForm(HexViewSectorData, SectorNavigator, ClusterNavigator, SyncBlocks)
            If Cluster.HasValue Then
                Dlg.SetStartingCluster(Cluster.Value)
            End If

            Dlg.ShowDialog(App.CurrentFormInstance)

            Return Dlg.Modified
        End Using
    End Function

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WM_CLIPBOARDUPDATE Then
            RefreshPasteButton()
        End If

        MyBase.WndProc(m)
    End Sub

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function AddClipboardFormatListener(hwnd As IntPtr) As Boolean
    End Function

    Private Function FillRegion(ByteProvider As IByteProvider, Offset As Integer, Length As Integer, Value As Byte) As FillRegionResult
        Dim Result As New FillRegionResult(Length)
        Dim SectorReadOnly As Boolean = False
        Dim LastSector As UInteger = 0
        Dim Sector As UInteger

        For Index = 0 To Length - 1
            Sector = _BPB.OffsetToSector(GetSectorBlockOffset() + Offset + Index)
            If Index = 0 Or Sector <> LastSector Then
                SectorReadOnly = _HexViewSectorData.Disk.Image.IsProtectedSector(Sector)
                LastSector = Sector
            End If

            Result.OriginalData(Index) = ByteProvider.ReadByte(Offset + Index)
            If Not SectorReadOnly Then
                If Result.OriginalData(Index) <> Value Then
                    ByteProvider.WriteByte(Offset + Index, Value)
                    Result.Modified = True
                End If
            End If
        Next

        Return Result
    End Function

    Private Function FillRegion(ByteProvider As IByteProvider, Offset As Integer, Length As Integer, Value() As Byte) As FillRegionResult
        Dim Result As New FillRegionResult(Length)
        Dim SectorReadOnly As Boolean = False
        Dim LastSector As UInteger = 0
        Dim Sector As UInteger

        For Index = 0 To Length - 1
            Sector = _BPB.OffsetToSector(GetSectorBlockOffset() + Offset + Index)
            If Index = 0 Or Sector <> LastSector Then
                SectorReadOnly = _HexViewSectorData.Disk.Image.IsProtectedSector(Sector)
                LastSector = Sector
            End If

            Result.OriginalData(Index) = ByteProvider.ReadByte(Offset + Index)
            If Not SectorReadOnly Then
                If Result.OriginalData(Index) <> Value(Index) Then
                    ByteProvider.WriteByte(Offset + Index, Value(Index))
                    Result.Modified = True
                End If
            End If
        Next

        Return Result
    End Function

    Private Shared Function ReadBytes(ByteProvider As IByteProvider, Offset As Long, Length As Integer) As Byte()
        Dim Data(Length - 1) As Byte

        For Counter = 0 To Data.Length - 1
            Data(Counter) = ByteProvider.ReadByte(Offset + Counter)
        Next

        Return Data
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function RemoveClipboardFormatListener(hwnd As IntPtr) As Boolean
    End Function

    Private Shared Sub WriteBytes(ByteProvider As IByteProvider, Offset As Long, Data() As Byte)
        For Counter = 0 To Data.Length - 1
            ByteProvider.WriteByte(Offset + Counter, Data(Counter))
        Next
    End Sub

    Private Sub CommitChanges(CloseAfterCommit As Boolean)
        _HexViewSectorData.SectorData.CommitChanges()
        _Modified = True

        If CloseAfterCommit Then
            Me.Close()
        End If
    End Sub

    Private Sub DataInspectorRefresh(ForceUpdate As Boolean)
        If Not _Initialized Then
            Exit Sub
        End If

        Dim SelectionStart = HexBox1.SelectionStart
        Dim SelectionLength As Long
        If _CachedSelectedLength = -1 Then
            SelectionLength = HexBox1.SelectionLength
        Else
            SelectionLength = _CachedSelectedLength
        End If

        If SelectionStart = _CurrentSelectionStart And SelectionLength = _CurrentSelectionLength And Not ForceUpdate Then
            Exit Sub
        End If

        _CurrentSelectionStart = SelectionStart
        _CurrentSelectionLength = SelectionLength

        Dim Bytes() As Byte = Nothing
        Dim SelectedBytes() As Byte = Nothing

        Dim Length As Long
        'Dim BigEndien As Boolean = RadioButtonBigEndien.Checked
        Dim BigEndien As Boolean = False
        Dim HasSelection = SelectionLength > 0
        If SelectionLength = 0 Then
            SelectionLength = 1
        End If
        Dim SelectionEnd = SelectionStart + SelectionLength - 1

        If SelectionStart > -1 Then
            Dim OutOfRange As Boolean = SelectionEnd >= HexBox1.ByteProvider.Length
            If Not OutOfRange Then
                If HasSelection Then
                    Length = Math.Min(SelectionLength, 8)
                Else
                    Length = Math.Min(HexBox1.ByteProvider.Length - SelectionStart, 8)
                End If
                Dim OffsetStart As UInteger = _CurrentHexViewData.SectorBlock.Offset + SelectionStart
                SelectedBytes = _HexViewSectorData.SectorData.SectorData.GetBytes(OffsetStart, SelectionLength)
                Bytes = _HexViewSectorData.SectorData.SectorData.GetBytes(OffsetStart, Length)
            End If
        End If

        _DataGridInspector.Refresh(Bytes, SelectedBytes, HexBox1.ReadOnly, BigEndien, False)

        DataInspectorRefreshButtons()
    End Sub

    Private Sub DataInspectorRefreshButtons()
        Dim Enabled As Boolean = False

        If DataGridDataInspector.SelectedRows.Count > 0 Then
            Dim Row = DataGridDataInspector.SelectedRows.Item(0)
            Dim Invalid As Boolean = Row.Cells.Item(HexViewDataGridInspector.COLUMN_INVALID).Value
            If Not Invalid Then
                Enabled = True
            End If
        End If

        BtnCopyValue.Enabled = Enabled
    End Sub

    Private Sub ApplyInspectorByteHighlight()
        If Not DataGridDataInspector.ContainsFocus Then
            Exit Sub
        End If

        If DataGridDataInspector.SelectedRows.Count = 0 Then
            Exit Sub
        End If

        Dim Row = DataGridDataInspector.SelectedRows.Item(0)
        Dim Editable As Boolean = Row.Cells.Item(HexViewDataGridInspector.COLUMN_EDITABLE).Value
        Dim Length As Integer = Row.Cells.Item(HexViewDataGridInspector.COLUMN_LENGTH).Value

        If Not Editable OrElse Row.ReadOnly OrElse Length <= 0 Then
            RestoreInspectorByteHighlight()
            Exit Sub
        End If

        If _CachedSelectedLength = -1 Then
            _CachedSelectedLength = HexBox1.SelectionLength
        End If

        HexBox1.SelectionLength = Length
    End Sub

    Private Sub RestoreInspectorByteHighlight()
        If _CachedSelectedLength = -1 Then
            Exit Sub
        End If

        Dim CachedLength = _CachedSelectedLength
        _CachedSelectedLength = -1
        HexBox1.SelectionLength = CachedLength
    End Sub

    Private Sub DataInspectorUpdateHexBox(Value As String, DataType As DataRowEnum)
        Dim b() As Byte = Nothing
        Dim Result As Boolean = False

        Select Case DataType
            Case DataRowEnum.Binary
                Dim cValue As Byte
                Try
                    cValue = Convert.ToByte(Value, 2)
                    Result = True
                Catch
                    Result = False
                End Try
                If Result Then
                    ReDim b(0)
                    b(0) = cValue
                End If
            Case DataRowEnum.Int8
                Dim cValue As SByte
                Result = SByte.TryParse(Value, cValue)
                If Result Then
                    ReDim b(0)
                    b(0) = MyBitConverter.ToByte(cValue)
                End If
            Case DataRowEnum.UInt8
                Dim cValue As Byte
                Result = Byte.TryParse(Value, cValue)
                If Result Then
                    ReDim b(0)
                    b(0) = cValue
                End If
            Case DataRowEnum.Int16
                Dim cValue As Int16
                Result = Int16.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                End If
            Case DataRowEnum.UInt16
                Dim cValue As UInt16
                Result = UInt16.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                End If
            Case DataRowEnum.Int24
                Dim cValue As Int32
                Result = Int32.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                    Array.Resize(b, b.Length - 1)
                End If
            Case DataRowEnum.UInt24
                Dim cValue As UInt32
                Result = UInt32.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                    Array.Resize(b, b.Length - 1)
                End If
            Case DataRowEnum.Int32
                Dim cValue As Int32
                Result = Int32.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                End If
            Case DataRowEnum.UInt32
                Dim cValue As UInt32
                Result = UInt32.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                End If
            Case DataRowEnum.Int64
                Dim cValue As Int64
                Result = Int64.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                End If
            Case DataRowEnum.UInt64
                Dim cValue As UInt64
                Result = UInt64.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(cValue)
                End If
            Case DataRowEnum.DOSDate
                Dim cValue As Date
                Result = Date.TryParse(Value, cValue)
                If Result Then
                    If cValue.Year < 1980 Or cValue.Year > 2107 Then
                        Result = False
                    End If
                End If
                If Result Then
                    b = BitConverter.GetBytes(DateToFATDate(cValue))
                End If
            Case DataRowEnum.DOSTime
                Dim cValue As Date
                Result = Date.TryParse(Value, cValue)
                If Result Then
                    b = BitConverter.GetBytes(DateToFATTime(cValue))
                End If
            Case DataRowEnum.DOSTimeDate
                Dim cValue As Date
                Result = Date.TryParse(Value, cValue)
                If Result Then
                    If cValue.Year < 1980 Or cValue.Year > 2107 Then
                        Result = False
                    End If
                End If
                If Result Then
                    Dim FATDate = DateToFATDate(cValue)
                    Dim FATTime = DateToFATTime(cValue)
                    Dim FATTimeDate As UInt32 = FATTime + FATDate * 65536
                    b = BitConverter.GetBytes(FATTimeDate)
                End If
        End Select

        If Result Then
            HexBoxUpdate(b, True)
        End If
    End Sub

    Private Function GetSectorBlockOffset() As UInteger
        Dim Offset As UInteger = 0

        If _BPB IsNot Nothing AndAlso _CurrentHexViewData IsNot Nothing Then
            Offset = _BPB.SectorToBytes(_CurrentHexViewData.SectorBlock.SectorStart)
        End If

        Return Offset
    End Function

    Private Sub DisplayBlock(SelectedIndex As Integer)
        If SelectedIndex = _CurrentIndex Then
            Exit Sub
        End If

        _CurrentIndex = SelectedIndex
        _CurrentHexViewData = CType(CmbGroups.SelectedItem, HexViewData)
        Dim HighlightedRegions As HighlightedRegions
        If _CurrentHexViewData.SectorBlock.Index < _HexViewSectorData.HighlightedRegionList.Count Then
            HighlightedRegions = _HexViewSectorData.HighlightedRegionList(_CurrentHexViewData.SectorBlock.Index)
        Else
            HighlightedRegions = New HighlightedRegions
        End If

        With HexBox1
            .ByteProvider = Nothing

            If _CurrentHexViewData.SectorBlock.Size > 0 Then
                .ByteProvider = _CurrentHexViewData.ByteProvider
                ApplyLineInfoOffset()

                HighlightedRegions.Sort()

                Dim TotalLength As UInteger = .ByteProvider.Length
                Dim Start As UInteger = 0
                Dim Length = _BPB.BytesPerSector - (Start Mod _BPB.BytesPerSector)
                Dim Size As UInteger = Math.Min(Length, TotalLength - Start)
                Dim CurrentRegion As HexViewHighlightRegion
                Dim Index As Integer = 0
                If Index < HighlightedRegions.Count Then
                    CurrentRegion = HighlightedRegions(Index)
                Else
                    CurrentRegion = Nothing
                End If
                Do While Size > 0
                    Dim HighlightForeColor As Color = Color.Black
                    Dim HighlightBackColor As Color = Color.White

                    If CurrentRegion IsNot Nothing Then
                        If CurrentRegion.Start = Start Then
                            Size = CurrentRegion.Size
                            HighlightForeColor = CurrentRegion.ForeColor
                            HighlightBackColor = CurrentRegion.BackColor
                        ElseIf CurrentRegion.Start > Start And CurrentRegion.Start < Start + Size Then
                            Size = CurrentRegion.Start - Start
                        End If
                        If Start + Size >= CurrentRegion.Start + CurrentRegion.Size Then
                            Index += 1
                            If Index < HighlightedRegions.Count Then
                                CurrentRegion = HighlightedRegions(Index)
                            Else
                                CurrentRegion = Nothing
                            End If
                        End If
                    End If

                    If Size > 0 Then
                        Dim Sector = _BPB.OffsetToSector(GetSectorBlockOffset() + Start)
                        If _HexViewSectorData.Disk.Image.IsProtectedSector(Sector) Then
                            HighlightForeColor = Color.Gray
                            HighlightBackColor = Color.White
                        End If
                        'If HighlightBackColor = Color.White Then
                        '    If _HexViewSectorData.Disk.Image.Data.ProtectedSectors.Contains(Sector) Then
                        '        HighlightBackColor = PROTECTED_BACK_COLOR
                        '        'ElseIf Sector Mod 2 = 1 Then
                        '        'HighlightBackColor = ALT_BACK_COLOR
                        '    End If
                        'End If
                        If HighlightForeColor <> Color.Black Or HighlightBackColor <> Color.White Then
                            .HighlightForeColor = HighlightForeColor
                            .HighlightBackColor = HighlightBackColor
                            .Highlight(Start, Size)
                        End If
                    End If

                    Start += Size
                    Length = _BPB.BytesPerSector - (Start Mod _BPB.BytesPerSector)
                    Size = Math.Min(Length, TotalLength - Start)
                Loop
            End If
        End With

        InitRegionDescriptions(HighlightedRegions)
        RefreshSelection(True)
        DataInspectorRefresh(True)
        RefreshSelectors()
        DataGridDataInspector.ClearSelection()

        ToolStripStatusBytes.Text = FormatThousands(_CurrentHexViewData.SectorBlock.Size) & " bytes"
    End Sub
    Private Sub FillSelected(Value As Byte)
        Dim ChangeList As New List(Of HexChange)
        Dim DoSync As Boolean = _SyncBlocks AndAlso CheckBoxSync.Checked
        Dim StartIndex As Integer
        Dim EndIndex As Integer

        If DoSync Then
            StartIndex = 0
            EndIndex = CmbGroups.Items.Count - 1
        Else
            StartIndex = _CurrentIndex
            EndIndex = _CurrentIndex
        End If

        For Counter = StartIndex To EndIndex
            Dim IsPrimary As Boolean = (Counter = _CurrentIndex)
            Dim Data As HexViewData = CmbGroups.Items(Counter)
            Dim Result = FillRegion(Data.ByteProvider, HexBox1.SelectionStart, HexBox1.SelectionLength, Value)
            If Result.Modified Then
                ChangeList.Add(New HexChange(Counter, HexBox1.SelectionStart, Result.OriginalData, HexBox1.SelectionStart, HexBox1.SelectionLength, IsPrimary))
            End If
        Next

        If ChangeList.Count > 0 Then
            PushChanges(ChangeList)
            HexBox1.Invalidate()
        End If
    End Sub

    Private Function GetVisibleOffset() As UInteger
        Dim Offset As UInteger

        If HexBox1.SelectionStart < HexBox1.StartByte Or HexBox1.SelectionStart > HexBox1.EndByte Then
            Offset = HexBox1.StartByte
        Else
            Offset = HexBox1.SelectionStart
        End If

        Offset = HexBox1.LineInfoOffset + Offset

        Return Offset
    End Function

    Private Sub HexBoxUpdate(HexBytes As Byte(), SelectUpdatedRegion As Boolean)
        Dim Offset = HexBox1.SelectionStart
        Dim Length = HexBytes.Length

        If Offset + Length > HexBox1.ByteProvider.Length Then
            Length = HexBox1.ByteProvider.Length - Offset
        End If

        If Length > 0 Then
            Dim ChangeList As New List(Of HexChange)
            Dim DoSync As Boolean = _SyncBlocks AndAlso CheckBoxSync.Checked
            Dim StartIndex As Integer
            Dim EndIndex As Integer

            If DoSync Then
                StartIndex = 0
                EndIndex = CmbGroups.Items.Count - 1
            Else
                StartIndex = _CurrentIndex
                EndIndex = _CurrentIndex
            End If

            For Counter = StartIndex To EndIndex
                Dim IsPrimary As Boolean = (Counter = _CurrentIndex)
                Dim Data As HexViewData = CmbGroups.Items(Counter)
                Dim Result = FillRegion(Data.ByteProvider, Offset, Length, HexBytes)
                If Result.Modified Then
                    ChangeList.Add(New HexChange(Counter, Offset, Result.OriginalData, HexBox1.SelectionStart, Length, IsPrimary))
                End If
            Next

            If ChangeList.Count > 0 Then
                PushChanges(ChangeList)
                If SelectUpdatedRegion Then
                    HexBox1.SelectionLength = Length
                End If
                HexBox1.Invalidate()
            End If
        End If
    End Sub

    Private Sub ApplyLineInfoOffset()
        If _CurrentHexViewData Is Nothing Then
            Exit Sub
        End If

        If CheckBoxAbsolute IsNot Nothing AndAlso CheckBoxAbsolute.Checked Then
            HexBox1.LineInfoOffset = _CurrentHexViewData.SectorBlock.Offset
        Else
            HexBox1.LineInfoOffset = GetSectorBlockOffset()
        End If
    End Sub

    Private Sub InitializeAbsoluteCheckBox()
        CheckBoxAbsolute = New CheckBox With {
            .AutoSize = True,
            .Checked = _AbsoluteOffset,
            .Margin = New Padding(0, 0, 0, 0)
        }

        Dim host As New ToolStripControlHost(CheckBoxAbsolute) With {
            .Margin = New Padding(12, 2, 0, 0)
        }

        Dim divider As New ToolStripStatusLabel With {
            .AutoSize = False,
            .BorderSides = ToolStripStatusLabelBorderSides.Right,
            .Size = New Size(4, 19),
            .Text = ""
        }

        StatusStrip1.Items.Insert(0, host)
        StatusStrip1.Items.Insert(1, divider)

        StatusStrip1.TabStop = True
    End Sub

    Private Sub InitializeClusterNavigator()
        NumericCluster = New ToolStripNumericUpDown() With {
            .Alignment = ToolStripItemAlignment.Right,
            .AutoSize = False,
            .Size = New Drawing.Size(55, 23)
        }

        Dim LabelCluster As New ToolStripLabel(My.Resources.Label_Cluster) With {
            .Alignment = ToolStripItemAlignment.Right,
            .Padding = New Padding(12, 0, 0, 0)
        }

        ToolStripMain.Items.Add(NumericCluster)
        ToolStripMain.Items.Add(LabelCluster)
    End Sub
    Private Sub InitializeSectorNavigator()
        NumericSector = New ToolStripNumericUpDown() With {
            .Alignment = ToolStripItemAlignment.Right,
            .AutoSize = False,
            .Size = New Drawing.Size(55, 23)
        }

        Dim LabelSector As New ToolStripLabel(My.Resources.Label_Sector) With {
            .Alignment = ToolStripItemAlignment.Right,
            .Padding = New Padding(12, 0, 0, 0)
        }

        ToolStripMain.Items.Add(NumericSector)
        ToolStripMain.Items.Add(LabelSector)
    End Sub

    Private Sub InitializeSyncCheckBox()
        Dim Checked = Not _HexViewSectorData.Disk.DiskParams.IsXDF AndAlso _HexViewSectorData.Disk.FATTables.FATsMatch

        CheckBoxSync = New ToolStripCheckBox With {
            .Alignment = ToolStripItemAlignment.Right,
            .Checked = Checked,
            .Margin = New Padding(0, 3, 6, 2),
            .Text = My.Resources.Label_SyncFATs
        }

        ToolStripMain.Items.Add(CheckBoxSync)

    End Sub

    Private Sub InitializeTrackNavigator()
        ComboTrack = New ComboTrack()

        Dim LabelTrack As New ToolStripLabel(My.Resources.Label_Track) With {
            .Alignment = ToolStripItemAlignment.Right,
            .Padding = New Padding(12, 0, 0, 0)
        }

        ToolStripMain.Items.Add(ComboTrack)
        ToolStripMain.Items.Add(LabelTrack)
    End Sub

    Private Sub InitRegionDescriptions(HighlightedRegions As HighlightedRegions)
        _RegionDescriptions = New Dictionary(Of UInteger, HexViewHighlightRegion)

        For Each HighlightedRegion In HighlightedRegions
            If HighlightedRegion.Description.Length > 0 Then
                For Counter = 0 To HighlightedRegion.Size - 1
                    _RegionDescriptions.Item(HighlightedRegion.Start + Counter) = HighlightedRegion
                Next
            End If
        Next
    End Sub

    Private Sub JumpToCluster(Cluster As UShort)
        Dim SectorStart = _CurrentHexViewData.SectorBlock.SectorStart
        Dim SectorEnd = SectorStart + _CurrentHexViewData.SectorBlock.SectorCount - 1
        Dim ClusterStart = _BPB.SectorToCluster(SectorStart)
        Dim ClusterEnd = _BPB.SectorToCluster(SectorEnd)
        Dim Sector = _BPB.ClusterToSector(Cluster)

        If Cluster > 1 And Cluster >= ClusterStart And Cluster <= ClusterEnd Then
            Dim Offset = _BPB.SectorToBytes(Sector) - GetSectorBlockOffset()
            Dim Line = Offset \ HexBox1.BytesPerLine
            HexBox1.PerformScrollToLine(Line)
            HexBox1.Select(Offset, 0)
        End If
    End Sub

    Private Sub JumpToSector(Sector As UInteger)
        Dim SectorStart = _CurrentHexViewData.SectorBlock.SectorStart
        Dim SectorEnd = SectorStart + _CurrentHexViewData.SectorBlock.SectorCount - 1

        If Sector >= SectorStart And Sector <= SectorEnd Then
            Dim Offset = _BPB.SectorToBytes(Sector) - GetSectorBlockOffset()
            Dim Line = Offset \ HexBox1.BytesPerLine
            HexBox1.PerformScrollToLine(Line)
            HexBox1.Select(Offset, 0)
        End If
    End Sub

    Private Sub JumpToTrack(TrackValue As String)
        Dim TrackSet = TrackValue.Split(".")
        Dim Track As UShort = TrackSet(0)
        Dim Side As UShort = TrackSet(1)

        Dim SectorStart = _CurrentHexViewData.SectorBlock.SectorStart
        Dim SectorEnd = SectorStart + _CurrentHexViewData.SectorBlock.SectorCount - 1
        Dim TrackStart = _BPB.SectorToTrack(SectorStart)
        Dim TrackEnd = _BPB.SectorToTrack(SectorEnd)
        Dim Sector = _BPB.TrackToSector(Track, Side)

        If Track >= TrackStart And Track <= TrackEnd Then
            Dim Offset = _BPB.SectorToBytes(Sector) - GetSectorBlockOffset()
            Dim Line = Offset \ HexBox1.BytesPerLine
            HexBox1.PerformScrollToLine(Line)
            HexBox1.Select(Offset, 0)
        End If
    End Sub
    Private Sub PasteHex()
        Dim HexBytes = ConvertHexToBytes(Clipboard.GetText)
        HexBoxUpdate(HexBytes, True)
    End Sub

    Private Sub PopChange(Source As Stack(Of List(Of HexChange)), Destination As Stack(Of List(Of HexChange)))
        If Source.Count > 0 Then
            Dim HexChangelist = Source.Pop()
            Dim DestinationChangeList As New List(Of HexChange)

            For Each HexChange In HexChangelist
                Dim Data As HexViewData = CmbGroups.Items(HexChange.BlockIndex)

                Dim OriginalData = ReadBytes(Data.ByteProvider, HexChange.Index, HexChange.Data.Length)
                DestinationChangeList.Add(New HexChange(HexChange.BlockIndex, HexChange.Index, OriginalData, HexChange.SelectionStart, HexChange.SelectionLength, HexChange.IsPrimary))

                WriteBytes(Data.ByteProvider, HexChange.Index, HexChange.Data)

                If HexChange.IsPrimary Then
                    If HexChange.BlockIndex <> _CurrentIndex Then
                        CmbGroups.SelectedIndex = HexChange.BlockIndex
                    End If
                    HexBox1.Select(HexChange.SelectionStart, HexChange.SelectionLength)
                End If
            Next

            Destination.Push(DestinationChangeList)

            RefreshUndoButtons()
            DataInspectorRefresh(True)
        End If
    End Sub

    Private Sub PopulateFillValues()
        BtnFill.DropDownItems.Clear()
        For Counter = 0 To 15
            Dim Item As New ToolStripMenuItem(Counter.ToString("X"))
            BtnFill.DropDownItems.Add(Item)
            For Counter2 = 0 To 15
                Dim Value = Counter * 16 + Counter2
                Dim Item2 As New ToolStripMenuItem("0x" & Value.ToString("X2"), Nothing, AddressOf BtnFill_Click) With {
                    .Tag = Value
                }
                Item.DropDownItems.Add(Item2)
            Next
        Next
    End Sub

    Private Sub ProcessKeyPress(e As KeyEventArgs)
        If e.Control And e.KeyCode = Keys.C Then
            If HexBox1.CanCopy Then
                If e.Shift Then
                    CopyHex(HexBox1, True)
                Else
                    CopyHex(HexBox1, False)
                End If
            End If
            e.SuppressKeyPress = True
        ElseIf e.Control And e.KeyCode = Keys.V Then
            If ClipboardHasHex() Then
                PasteHex()
            End If
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Back Then
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Delete Then
            If HexBox1.SelectionLength > 0 Then
                FillSelected(0)
            End If
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Down Then
            Dim LineCount = CeilDiv(CULng(HexBox1.ByteProvider.Length), CULng(HexBox1.HorizontalByteCount))
            If HexBox1.CurrentLine >= LineCount Then
                If CmbGroups.SelectedIndex < CmbGroups.Items.Count - 1 Then
                    Dim Offset = HexBox1.SelectionStart Mod HexBox1.HorizontalByteCount
                    CmbGroups.SelectedIndex = CmbGroups.SelectedIndex + 1
                    HexBox1.Select(Offset, 0)
                    e.SuppressKeyPress = True
                End If
            End If
        ElseIf e.KeyCode = Keys.Up Then
            If HexBox1.CurrentLine <= 1 Then
                If CmbGroups.SelectedIndex > 0 Then
                    Dim Offset = HexBox1.SelectionStart Mod HexBox1.HorizontalByteCount
                    CmbGroups.SelectedIndex = CmbGroups.SelectedIndex - 1
                    HexBox1.Select(HexBox1.ByteProvider.Length - (HexBox1.HorizontalByteCount - Offset), 0)
                    e.SuppressKeyPress = True
                End If
            End If
        ElseIf e.KeyCode = Keys.End Then
            If CmbGroups.SelectedIndex < CmbGroups.Items.Count - 1 Then
                CmbGroups.SelectedIndex = CmbGroups.Items.Count - 1
                HexBox1.Select(HexBox1.ByteProvider.Length - HexBox1.HorizontalByteCount, 0)
                e.SuppressKeyPress = True
            End If
        ElseIf e.KeyCode = Keys.Home Then
            If CmbGroups.SelectedIndex > 0 Then
                CmbGroups.SelectedIndex = 0
                e.SuppressKeyPress = True
            End If
        ElseIf e.KeyCode = Keys.PageUp Then
            If HexBox1.StartByte = 0 Then
                If CmbGroups.SelectedIndex > 0 Then
                    Dim Offset = HexBox1.SelectionStart Mod HexBox1.HorizontalByteCount
                    CmbGroups.SelectedIndex = CmbGroups.SelectedIndex - 1
                    HexBox1.Select(HexBox1.ByteProvider.Length - (HexBox1.HorizontalByteCount - Offset), 0)
                    e.SuppressKeyPress = True
                End If
            End If
        ElseIf e.KeyCode = Keys.PageDown Then
            If HexBox1.EndByte = HexBox1.ByteProvider.Length - 1 Then
                If CmbGroups.SelectedIndex < CmbGroups.Items.Count - 1 Then
                    Dim Offset = HexBox1.SelectionStart Mod HexBox1.HorizontalByteCount
                    CmbGroups.SelectedIndex = CmbGroups.SelectedIndex + 1
                    HexBox1.Select(Offset, 0)
                    e.SuppressKeyPress = True
                End If
            End If
        End If
    End Sub

    Private Sub ProcessMousewheel(Delta As Integer)
        If HexBox1.ByteProvider Is Nothing Then
            Return
        End If

        If Delta < 0 Then
            If HexBox1.EndByte = HexBox1.ByteProvider.Length - 1 Then
                If CmbGroups.SelectedIndex < CmbGroups.Items.Count - 1 Then
                    Dim Offset = HexBox1.SelectionStart Mod HexBox1.HorizontalByteCount
                    CmbGroups.SelectedIndex = CmbGroups.SelectedIndex + 1
                    HexBox1.Select(Offset, 0)
                End If
            End If
        ElseIf Delta > 0 Then
            If HexBox1.StartByte = 0 Then
                If CmbGroups.SelectedIndex > 0 Then
                    Dim Offset = HexBox1.SelectionStart Mod HexBox1.HorizontalByteCount
                    CmbGroups.SelectedIndex = CmbGroups.SelectedIndex - 1
                    HexBox1.Select(HexBox1.ByteProvider.Length - (HexBox1.HorizontalByteCount - Offset), 0)
                End If
            End If
        End If
    End Sub

    Private Sub PushChanges(ChangeList As List(Of HexChange))
        _Changes.Push(ChangeList)
        _RedoChanges.Clear()
        RefreshUndoButtons()
        DataInspectorRefresh(True)
    End Sub

    Private Sub RefreshPasteButton()
        BtnPaste.Enabled = ClipboardHasHex()
        ToolStripBtnPaste.Enabled = BtnPaste.Enabled
    End Sub

    Private Sub RefreshSelection(ForceUpdate As Boolean)
        If Not _Initialized And Not ForceUpdate Then
            Exit Sub
        End If

        Dim FileCaption As String = My.Resources.Label_File
        Dim SelectionStart = HexBox1.SelectionStart
        Dim SelectionLength = HexBox1.SelectionLength
        Dim SelectionEnd = SelectionStart + SelectionLength - 1

        If SelectionStart = -1 Then
            ToolStripStatusOffset.Visible = False
            ToolStripStatusBlock.Visible = False
            ToolStripStatusLength.Visible = False
            ToolStripStatusSector.Visible = False
            ToolStripStatusCluster.Visible = False
            ToolStripStatusTrack.Visible = False
            ToolStripStatusSide.Visible = False
            ToolStripStatusTrackSector.Visible = False
            BtnSelectSector.Text = My.Resources.Menu_SelectSector
            BtnSelectSector.Enabled = False
            ToolStripBtnSelectSector.Text = My.Resources.Label_Sector
            ToolStripBtnSelectSector.ToolTipText = WithoutHotkey(My.Resources.Menu_SelectSector)
            ToolStripBtnSelectSector.Enabled = BtnSelectSector.Enabled
            BtnSelectTrack.Text = My.Resources.Menu_SelectTrack
            BtnSelectTrack.Enabled = False
            ToolStripBtnSelectTrack.Text = My.Resources.Label_Track
            ToolStripBtnSelectTrack.ToolTipText = WithoutHotkey(My.Resources.Menu_SelectTrack)
            ToolStripBtnSelectTrack.Enabled = BtnSelectTrack.Enabled
            _DataGridInspector.SetDataRow(DataRowEnum.Area, Nothing, True, True)
            _DataGridInspector.SetDataRow(DataRowEnum.File, Nothing, True, True, FileCaption)
        Else
            Dim DiskOffsetStart As UInteger = GetSectorBlockOffset() + SelectionStart
            Dim OffsetStart As UInteger = HexBox1.LineInfoOffset + SelectionStart
            Dim OffsetEnd As Integer = HexBox1.LineInfoOffset + SelectionEnd
            Dim AreaName As String = ""
            Dim FileName As String = ""
            Dim OutOfRange As Boolean = SelectionStart >= HexBox1.ByteProvider.Length

            Dim Sector = _BPB.OffsetToSector(DiskOffsetStart)

            HexBox1.ReadOnly = _HexViewSectorData.Disk.Image.IsProtectedSector(Sector)

            ToolStripStatusOffset.Visible = Not OutOfRange
            ToolStripStatusOffset.Text = FormatLabelPair(My.Resources.Label_OffsetHex, OffsetStart.ToString("X"), " :  ")

            If SelectionLength = 0 Then
                ToolStripStatusBlock.Visible = False
                ToolStripStatusBlock.Text = ""
                ToolStripStatusLength.Visible = False
                ToolStripStatusLength.Text = ""
            Else
                ToolStripStatusBlock.Visible = True
                ToolStripStatusBlock.Text = FormatLabelPair(My.Resources.Label_BlockHex, OffsetStart.ToString("X") & "-" & OffsetEnd.ToString("X"))
                ToolStripStatusLength.Visible = True
                ToolStripStatusLength.Text = FormatLabelPair(My.Resources.Label_LengthHex, SelectionLength.ToString("X") & "  " & InParens(SelectionLength))
            End If

            If _CurrentSector <> Sector Or ForceUpdate Then
                Dim Cluster As UShort
                If _BPB.IsValid Then
                    Cluster = _BPB.SectorToCluster(Sector)
                Else
                    Cluster = 0
                End If

                ToolStripStatusSector.Visible = Not OutOfRange
                ToolStripStatusSector.Text = FormatLabelPair(My.Resources.Label_Sector, Sector)
                If Cluster < 2 Then
                    ToolStripStatusCluster.Visible = False
                    ToolStripStatusCluster.Text = ""
                Else
                    ToolStripStatusCluster.Visible = Not OutOfRange
                    ToolStripStatusCluster.Text = FormatLabelPair(My.Resources.Label_Cluster, Cluster)
                End If

                If _BPB.IsValid Then
                    Dim Region = GetFloppyDiskRegionName(_CurrentHexViewData.Disk, Sector, Cluster)
                    AreaName = Region.AreaName

                    If Cluster > 1 Then
                        Dim DirectoryEntry = GetDirectoryEntryFromCluster(_CurrentHexViewData.Disk, Cluster)
                        If DirectoryEntry IsNot Nothing Then
                            FileName = DirectoryEntry.GetShortFileName(True)
                            If DirectoryEntry.IsDirectory Then
                                FileCaption = My.Resources.Label_Directory
                            End If
                        End If
                    End If

                    ToolStripStatusTrack.Visible = Not OutOfRange
                    ToolStripStatusTrack.Text = FormatLabelPair(My.Resources.Label_Track, _BPB.SectorToTrack(Sector))

                    ToolStripStatusSide.Visible = Not OutOfRange
                    ToolStripStatusSide.Text = FormatLabelPair(My.Resources.Label_Side, _BPB.SectorToSide(Sector))

                    ToolStripStatusTrackSector.Visible = Not OutOfRange
                    ToolStripStatusTrackSector.Text = FormatLabelPair(My.Resources.Label_SectorId, _BPB.SectorToTrackSector(Sector) + 1)

                    Dim IsTranslated = _HexViewSectorData.Disk.Image.IsTranslatedSector(Sector)
                    ToolStripStatusTranslated.Text = If(IsTranslated, "  T", "")
                Else
                    ToolStripStatusTrack.Visible = False
                    ToolStripStatusTrack.Text = ""

                    ToolStripStatusSide.Visible = False
                    ToolStripStatusSide.Text = ""

                    ToolStripStatusTrackSector.Visible = False
                    ToolStripStatusTrackSector.Text = ""

                    ToolStripStatusTranslated.Text = ""
                End If

                If FileName.Length = 0 Or OutOfRange Then
                    _DataGridInspector.SetDataRow(DataRowEnum.File, Nothing, True, True, FileCaption)
                Else
                    _DataGridInspector.SetDataRow(DataRowEnum.File, FileName, True, True, FileCaption)
                End If

                If AreaName.Length = 0 Or OutOfRange Then
                    _DataGridInspector.SetDataRow(DataRowEnum.Area, Nothing, True, True)
                Else
                    _DataGridInspector.SetDataRow(DataRowEnum.Area, AreaName, True, True)
                End If

                BtnSelectSector.Text = My.Resources.Menu_SelectSector & " " & Sector
                BtnSelectSector.Enabled = Not OutOfRange
                ToolStripBtnSelectSector.Text = My.Resources.Label_Sector & " " & Sector
                ToolStripBtnSelectSector.ToolTipText = WithoutHotkey(My.Resources.Menu_SelectSector) & " " & Sector
                ToolStripBtnSelectSector.Enabled = BtnSelectSector.Enabled

                If _BPB.IsValid Then
                    Dim Track = _BPB.SectorToTrack(Sector)
                    Dim Side = _BPB.SectorToSide(Sector)
                    Dim Value = Track.ToString & "." & Side.ToString

                    BtnSelectTrack.Text = My.Resources.Menu_SelectTrack & " " & Value
                    BtnSelectTrack.Enabled = _ClusterNavigator And Not OutOfRange
                    ToolStripBtnSelectTrack.Text = My.Resources.Label_Track & " " & Value
                    ToolStripBtnSelectTrack.ToolTipText = WithoutHotkey(My.Resources.Menu_SelectTrack) & " " & Value
                    ToolStripBtnSelectTrack.Enabled = BtnSelectTrack.Enabled
                End If


                _CurrentSector = Sector
            End If

            If _RegionDescriptions.Count = 0 Then
                _DataGridInspector.SetDataRow(DataRowEnum.Description, Nothing, True, True)
            Else
                Dim RegionStart As HexViewHighlightRegion
                Dim RegionEnd As HexViewHighlightRegion

                If _RegionDescriptions.ContainsKey(SelectionStart) Then
                    RegionStart = _RegionDescriptions.Item(SelectionStart)
                Else
                    RegionStart = Nothing
                End If

                Dim RegionSelectionLength As Long
                If _CachedSelectedLength = -1 Then
                    RegionSelectionLength = SelectionLength
                Else
                    RegionSelectionLength = _CachedSelectedLength
                End If
                Dim RegionSelectionEnd As Long = SelectionStart + RegionSelectionLength - 1

                If RegionSelectionLength = 0 Then
                    RegionEnd = RegionStart
                ElseIf _RegionDescriptions.ContainsKey(RegionSelectionEnd) Then
                    RegionEnd = _RegionDescriptions.Item(RegionSelectionEnd)
                Else
                    RegionEnd = Nothing
                End If

                If RegionStart IsNot Nothing AndAlso RegionStart Is RegionEnd AndAlso Not OutOfRange Then
                    _DataGridInspector.SetDataRow(DataRowEnum.Description, _RegionDescriptions.Item(SelectionStart).Description, True, True)
                Else
                    _DataGridInspector.SetDataRow(DataRowEnum.Description, Nothing, True, True)
                End If
            End If
        End If

        BtnCopyText.Enabled = HexBox1.CanCopy
        ToolStripBtnCopyText.Enabled = BtnCopyText.Enabled

        BtnCopyHex.Enabled = HexBox1.CanCopy
        ToolStripBtnCopyHex.Enabled = BtnCopyHex.Enabled

        BtnCopyHexFormatted.Enabled = HexBox1.CanCopy
        ToolStripBtnCopyHexFormatted.Enabled = BtnCopyHexFormatted.Enabled

        BtnExport.Enabled = HexBox1.CanCopy

        BtnDelete.Enabled = HexBox1.SelectionLength > 0
        ToolStripBtnDelete.Enabled = BtnDelete.Enabled

        BtnFillF6.Enabled = HexBox1.SelectionLength > 0
        ToolStripBtnFillF6.Enabled = BtnFillF6.Enabled

        BtnFill.Enabled = HexBox1.SelectionLength > 0

        RefreshPasteButton()
        RefreshUndoButtons()

        _Initialized = True
    End Sub

    Private Sub RefreshUndoButtons()
        BtnUndo.Enabled = _Changes.Count > 0
        ToolStripBtnUndo.Enabled = BtnUndo.Enabled

        BtnRedo.Enabled = _RedoChanges.Count > 0
        ToolStripBtnRedo.Enabled = BtnRedo.Enabled

        ToolStripBtnCommit.Enabled = _Changes.Count > 0
    End Sub

    Private Sub RefreshSelectors()
        Dim SectorStart As UInteger = 0
        Dim SectorEnd As UInteger = 0

        _IgnoreEvent = True

        If _CurrentHexViewData.SectorBlock.Size > 0 Then
            If _SectorNavigator Or _ClusterNavigator Then
                SectorStart = _CurrentHexViewData.SectorBlock.SectorStart
                SectorEnd = SectorStart + _CurrentHexViewData.SectorBlock.SectorCount - 1
            End If

            If _SectorNavigator Then
                NumericSector.Minimum = SectorStart
                NumericSector.Maximum = SectorEnd
                NumericSector.Enabled = True
            End If

            If _ClusterNavigator Then
                NumericCluster.Minimum = _BPB.SectorToCluster(SectorStart)
                NumericCluster.Maximum = _BPB.SectorToCluster(SectorEnd)
                NumericCluster.Enabled = True

                ComboTrack.Items.Clear()
                Dim TrackStart = _BPB.SectorToTrack(SectorStart)
                Dim TrackEnd = _BPB.SectorToTrack(SectorEnd)
                For i = TrackStart To TrackEnd
                    For j = 0 To _BPB.NumberOfHeads - 1
                        ComboTrack.Items.Add($"{i}.{j}")
                    Next
                Next
                ComboTrack.SelectedIndex = 0
                ComboTrack.Enabled = True
            End If
        End If

        _IgnoreEvent = False
    End Sub

    Private Sub RefreshSelectorValues()
        If _CurrentHexViewData Is Nothing Then
            Exit Sub
        End If

        Dim Offset = GetSectorBlockOffset() + HexBox1.StartByte
        Dim Sector = _BPB.OffsetToSector(Offset)

        _IgnoreEvent = True

        If _SectorNavigator Then
            If Sector <> NumericSector.Value Then
                If NumericSector.Maximum < Sector Then
                    NumericSector.Maximum = Sector
                End If
                NumericSector.Value = Sector
            End If
        End If

        If _ClusterNavigator Then
            Dim Cluster = _BPB.SectorToCluster(Sector)

            If Cluster <> NumericCluster.Value Then
                If NumericCluster.Maximum < Cluster Then
                    NumericCluster.Maximum = Cluster
                End If
                NumericCluster.Value = Cluster
            End If

            Dim Track = _BPB.SectorToTrack(Sector)
            Dim Side = _BPB.SectorToSide(Sector)
            Dim Value = Track.ToString & "." & Side.ToString
            If Value <> ComboTrack.Text Then
                ComboTrack.Text = Value
            End If
        End If

        _IgnoreEvent = False
    End Sub

    Private Sub Search(FindNext As Boolean)
        Dim Result As Boolean = True
        Dim SelectionStart = HexBox1.SelectionStart
        Dim SelectionLength = HexBox1.SelectionLength
        Dim TopLine = HexBox1.StartByte \ HexBox1.BytesPerLine

        _IgnoreEvent = True

        If FindNext And _LastSearch.SearchString <> "" Then
            Result = SearchNext(_LastSearch)
        Else
            Dim Response = HexSearchForm.Display(_LastSearch)
            If Response.Result Then
                _LastSearch = Response.Search
                Result = SearchNext(_LastSearch)
            End If
        End If

        _IgnoreEvent = False

        If Not Result Then
            HexBox1.PerformScrollToLine(TopLine)
            HexBox1.SelectionStart = SelectionStart
            HexBox1.SelectionLength = SelectionLength
            MsgBox(String.Format(My.Resources.Dialog_SearchNotFound, _LastSearch.SearchString), MsgBoxStyle.Information)
        Else
            RefreshSelection(False)
            DataInspectorRefresh(False)
            RefreshSelectorValues()
        End If
    End Sub

    Private Function SearchNext(Search As HexSearch) As Boolean
        Dim Result As Boolean = True
        Dim DoSearch As Boolean = True

        If Search.SearchString <> "" Then
            Dim Options As New FindOptions()
            If Search.SearchHex Then
                Options.Type = FindType.Hex
                Options.Hex = ConvertHexToBytes(Search.SearchString)
                If Options.Hex Is Nothing Then
                    DoSearch = False
                End If
            Else
                Options.Type = FindType.Text
                Options.Text = Search.SearchString
                Options.MatchCase = Search.CaseSensitive
            End If
            If DoSearch Then
                Dim Index = HexBox1.Find(Options)
                If Index = -1 Then
                    If HexBox1.SelectionStart > 0 Then
                        HexBox1.SelectionStart = 0
                        HexBox1.SelectionLength = 0
                        Result = SearchNext(Search)
                    Else
                        Result = False
                    End If
                End If
            End If
        End If

        Return Result
    End Function

    Private Sub SelectCurrentSector()
        If HexBox1.ByteProvider Is Nothing Then
            Return
        End If

        Dim OutOfRange As Boolean = HexBox1.SelectionStart >= HexBox1.ByteProvider.Length
        If Not OutOfRange Then
            Dim Offset = _BPB.SectorToBytes(_CurrentSector) - GetSectorBlockOffset()
            Dim Length = _BPB.BytesPerSector

            If Offset + Length > HexBox1.ByteProvider.Length Then
                Length = HexBox1.ByteProvider.Length - Offset
            End If

            HexBox1.Select(Offset, Length)
        End If
    End Sub

    Private Sub SelectCurrentTrack()
        Dim OutOfRange As Boolean = HexBox1.SelectionStart >= HexBox1.ByteProvider.Length
        If Not OutOfRange Then
            Dim Track = _BPB.SectorToTrack(_CurrentSector)
            Dim Side = _BPB.SectorToSide(_CurrentSector)
            Dim Sector = _BPB.TrackToSector(Track, Side)
            Dim Offset = _BPB.SectorToBytes(Sector) - GetSectorBlockOffset()
            Dim Length = _BPB.BytesPerSector * _BPB.SectorsPerTrack

            If Offset + Length > HexBox1.ByteProvider.Length Then
                Length = HexBox1.ByteProvider.Length - Offset
            End If

            HexBox1.Select(Offset, Length)
        End If
    End Sub

    Private Sub SetControlSize()
        Dim ScreenWidth = Screen.FromControl(Me).WorkingArea.Width

        If ScreenWidth >= Me.MaximumSize.Width Then
            Me.Width = Me.MaximumSize.Width
        Else
            Me.Width = Me.MinimumSize.Width
        End If
    End Sub

#Region "Events"

    Private Sub BtnCopyHex_Click(sender As Object, e As EventArgs) Handles BtnCopyHex.Click, ToolStripBtnCopyHex.Click
        If HexBox1.CanCopy Then
            CopyHex(HexBox1, False)
        End If
    End Sub

    Private Sub BtnCopyHexFormatted_Click(sender As Object, e As EventArgs) Handles BtnCopyHexFormatted.Click, ToolStripBtnCopyHexFormatted.Click
        If HexBox1.CanCopy Then
            CopyHex(HexBox1, True)
        End If
    End Sub

    Private Sub BtnCopyText_Click(sender As Object, e As EventArgs) Handles BtnCopyText.Click, ToolStripBtnCopyText.Click
        If HexBox1.CanCopy Then
            HexBox1.Copy()
        End If
    End Sub

    Private Sub BtnCopyValue_Click(sender As Object, e As EventArgs) Handles BtnCopyValue.Click
        _DataGridInspector.CopyValueToClipboard()
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click, ToolStripBtnDelete.Click
        If HexBox1.SelectionLength > 0 Then
            FillSelected(0)
        End If
    End Sub

    Private Sub BtnFill_Click(sender As Object, e As EventArgs)
        If HexBox1.SelectionLength > 0 Then
            Dim Value As Byte = sender.tag
            FillSelected(Value)
        End If
    End Sub

    Private Sub BtnFillF6_Click(sender As Object, e As EventArgs) Handles BtnFillF6.Click, ToolStripBtnFillF6.Click
        If HexBox1.SelectionLength > 0 Then
            FillSelected(&HF6)
        End If
    End Sub

    Private Sub BtnFind_Click(sender As Object, e As EventArgs) Handles BtnFind.Click, ToolStripBtnFind.Click
        Search(False)
    End Sub

    Private Sub BtnFindNext_Click(sender As Object, e As EventArgs) Handles BtnFindNext.Click, ToolStripBtnFindNext.Click
        Search(True)
    End Sub

    Private Sub BtnExport_Click(sender As Object, e As EventArgs) Handles BtnExport.Click
        ExportSelection(HexBox1)
    End Sub

    Private Sub BtnPaste_Click(sender As Object, e As EventArgs) Handles BtnPaste.Click, ToolStripBtnPaste.Click
        If ClipboardHasHex() Then
            PasteHex()
        End If
    End Sub

    Private Sub BtnRedo_Click(sender As Object, e As EventArgs) Handles BtnRedo.Click, ToolStripBtnRedo.Click
        PopChange(_RedoChanges, _Changes)
    End Sub

    Private Sub BtnSelectAll_Click(sender As Object, e As EventArgs) Handles BtnSelectAll.Click, ToolStripBtnSelectAll.Click
        HexBox1.SelectAll()
    End Sub

    Private Sub BtnSelectSector_Click(sender As Object, e As EventArgs) Handles BtnSelectSector.Click, ToolStripBtnSelectSector.Click
        SelectCurrentSector()
    End Sub

    Private Sub BtnSelectTrack_Click(sender As Object, e As EventArgs) Handles BtnSelectTrack.Click, ToolStripBtnSelectTrack.Click
        SelectCurrentTrack()
    End Sub

    Private Sub BtnUndo_Click(sender As Object, e As EventArgs) Handles BtnUndo.Click, ToolStripBtnUndo.Click
        PopChange(_Changes, _RedoChanges)
    End Sub

    Private Sub CmbGroups_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbGroups.SelectedIndexChanged
        DisplayBlock(CmbGroups.SelectedIndex)
    End Sub

    Private Sub ComboTrack_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboTrack.SelectedIndexChanged
        If _IgnoreEvent Then
            Exit Sub
        End If

        If _ClusterNavigator Then
            JumpToTrack(ComboTrack.Text)
        End If
    End Sub

    Private Sub DataGridDataInspector_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) Handles DataGridDataInspector.CellBeginEdit
        Dim Row = DataGridDataInspector.Rows(e.RowIndex)
        Dim Editable As Boolean = Row.Cells.Item(HexViewDataGridInspector.COLUMN_EDITABLE).Value

        If Not Editable Then
            e.Cancel = True
            Exit Sub
        End If

        _StoredCellValue = Row.Cells.Item(HexViewDataGridInspector.COLUMN_VALUE).Value
    End Sub

    Private Sub DataGridDataInspector_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridDataInspector.CellEndEdit
        Dim Row = DataGridDataInspector.Rows(e.RowIndex)
        Dim CellValue As String = Row.Cells.Item(HexViewDataGridInspector.COLUMN_VALUE).Value
        Dim DataType As DataRowEnum = Row.Cells.Item(HexViewDataGridInspector.COLUMN_TYPE).Value

        If CellValue <> _StoredCellValue Then
            _CachedSelectedLength = -1
            DataInspectorUpdateHexBox(CellValue, DataType)
        End If
    End Sub

    Private Sub DataGridDataInspector_Enter(sender As Object, e As EventArgs) Handles DataGridDataInspector.Enter
        ApplyInspectorByteHighlight()
    End Sub

    Private Sub DataGridDataInspector_Leave(sender As Object, e As EventArgs) Handles DataGridDataInspector.Leave
        RestoreInspectorByteHighlight()
    End Sub

    Private Sub DataGridDataInspector_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridDataInspector.SelectionChanged
        DataInspectorRefreshButtons()
        If DataGridDataInspector.ContainsFocus Then
            ApplyInspectorByteHighlight()
        End If
    End Sub

    Private Sub HexBox1_ByteChanged(source As Object, e As HexBox.ByteChangedArgs) Handles HexBox1.ByteChanged
        Dim ChangeList As New List(Of HexChange)
        Dim DoSync As Boolean = _SyncBlocks AndAlso CheckBoxSync.Checked

        ChangeList.Add(New HexChange(_CurrentIndex, e.Index, e.PrevValue, HexBox1.SelectionStart, HexBox1.SelectionLength, True))

        If DoSync Then
            For Counter = 0 To CmbGroups.Items.Count - 1
                If Counter <> _CurrentIndex Then
                    Dim Data As HexViewData = CmbGroups.Items(Counter)
                    Dim PrevValue As Byte = Data.ByteProvider.ReadByte(e.Index)
                    Data.ByteProvider.WriteByte(e.Index, e.Value)
                    ChangeList.Add(New HexChange(Counter, e.Index, PrevValue, HexBox1.SelectionStart, HexBox1.SelectionLength, False))
                End If
            Next
        End If

        PushChanges(ChangeList)
    End Sub

    Private Sub HexBox1_InsertActiveChanged(sender As Object, e As EventArgs) Handles HexBox1.InsertActiveChanged
        HexBox1.InsertActive = False
    End Sub

    Private Sub HexBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles HexBox1.KeyDown
        ProcessKeyPress(e)
    End Sub

    Private Sub HexBox1_MouseDown(sender As Object, e As MouseEventArgs) Handles HexBox1.MouseDown
        If e.Button = MouseButtons.Right Then
            If HexBox1.SelectionLength < 2 Then
                HexBox1.SetCaretPosition(New Point(e.X, e.Y))
            End If
        End If
    End Sub

    Private Sub HexBox1_MouseWheel(sender As Object, e As MouseEventArgs) Handles HexBox1.MouseWheel
        ProcessMousewheel(e.Delta)
    End Sub

    Private Sub HexBox1_SelectionLengthChanged(sender As Object, e As EventArgs) Handles HexBox1.SelectionLengthChanged
        If _IgnoreEvent Then
            Exit Sub
        End If

        RefreshSelection(False)
        DataInspectorRefresh(False)
    End Sub

    Private Sub HexBox1_SelectionStartChanged(sender As Object, e As EventArgs) Handles HexBox1.SelectionStartChanged
        If _IgnoreEvent Then
            Exit Sub
        End If

        RefreshSelection(False)
        DataInspectorRefresh(False)
    End Sub

    Private Sub HexBox1_VisibilityBytesChanged(sender As Object, e As EventArgs) Handles HexBox1.VisibilityBytesChanged
        If _IgnoreEvent Then
            Exit Sub
        End If

        If _SectorNavigator Or _ClusterNavigator Then
            RefreshSelectorValues()
        End If
    End Sub

    Private Sub CheckBoxAbsolute_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAbsolute.CheckedChanged
        _AbsoluteOffset = CheckBoxAbsolute.Checked

        If _CurrentHexViewData Is Nothing Then
            Exit Sub
        End If

        ApplyLineInfoOffset()
        RefreshSelection(True)
    End Sub

    Private Sub HexBox1_FormatSectorLabel(sender As Object, e As HexBox.FormatSectorLabelEventArgs) Handles HexBox1.FormatSectorLabel
        Dim Sector As UInteger
        If _BPB.BytesPerSector > 0 Then
            Dim ByteIndex = e.Offset - HexBox1.LineInfoOffset
            Sector = _BPB.OffsetToSector(GetSectorBlockOffset() + ByteIndex)
        Else
            Sector = CUInt(e.Sector)
        End If

        If _BPB.IsValid Then
            Dim Track = _BPB.SectorToTrack(Sector)
            Dim Side = _BPB.SectorToSide(Sector)
            Dim SectorId = _BPB.SectorToTrackSector(Sector) + 1

            e.Text = Track & "." & Side & "-" & SectorId
        Else
            e.Text = Sector.ToString()
        End If
    End Sub

    Private Sub HexViewForm_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        If _Changes.Count > 0 And Not _Modified Then
            Dim Msg = String.Format(My.Resources.Dialog_CommitChanges, Environment.NewLine)
            Dim Response = MsgBox(Msg, MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel + MsgBoxStyle.DefaultButton3)
            If Response = MsgBoxResult.Cancel Then
                e.Cancel = True
                Exit Sub
            ElseIf Response = MsgBoxResult.Yes Then
                CommitChanges(False)
            End If
        End If

        RemoveClipboardFormatListener(Me.Handle)
    End Sub

    Private Sub HexViewForm_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            ' Me.Close()
        End If
    End Sub
    Private Sub HexViewForm_Load(sender As Object, e As EventArgs) Handles Me.Load

        AddClipboardFormatListener(Me.Handle)

        For Counter = 0 To _HexViewSectorData.SectorData.BlockCount - 1
            CmbGroups.Items.Add(New HexViewData(_HexViewSectorData, Counter))
        Next

        _DataGridInspector = New HexViewDataGridInspector(DataGridDataInspector)

        HexBox1.VScrollBarVisible = True

        If CmbGroups.Items.Count > 0 Then
            CmbGroups.SelectedIndex = 0
        End If

        If _StartingCluster <> 0 Then
            JumpToCluster(_StartingCluster)
        End If
    End Sub

    Private Sub NumericCluster_ValueChanged(sender As Object, e As EventArgs) Handles NumericCluster.ValueChanged
        If _IgnoreEvent Then
            Exit Sub
        End If

        If _ClusterNavigator Then
            JumpToCluster(NumericCluster.Value)
        End If
    End Sub

    Private Sub NumericSector_KeyDown(sender As Object, e As KeyEventArgs) Handles NumericSector.KeyDown, NumericCluster.KeyDown
        If e.KeyCode = Keys.Return Then
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub NumericSector_ValueChanged(sender As Object, e As EventArgs) Handles NumericSector.ValueChanged
        If _IgnoreEvent Then
            Exit Sub
        End If

        If _SectorNavigator Then
            JumpToSector(NumericSector.Value)
        End If
    End Sub

    Private Sub ToolStripBtnCommit_Click(sender As Object, e As EventArgs) Handles ToolStripBtnCommit.Click
        CommitChanges(True)
    End Sub

    Private Sub ToolStripMain_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStripMain.ItemClicked
        HexBox1.Focus()
    End Sub

    Private Sub HexViewForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.ActiveControl = HexBox1
    End Sub

    'Private Sub GroupBoxByteOrder_Resize(sender As Object, e As EventArgs) Handles GroupBoxByteOrder.Resize
    '    RadioButtonBigEndien.Left = GroupBoxByteOrder.Width / 2
    'End Sub

    'Private Sub RadioButtonEndien_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonLittleEndien.CheckedChanged, RadioButtonBigEndien.CheckedChanged
    '    RefreshDataPanel(True)
    'End Sub

    'Private Sub DataGridData_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridData.SelectionChanged
    '    If DataGridData.SelectedRows.Count > 0 Then
    '        Dim Row = DataGridData.SelectedRows.Item(0)
    '        Dim Length = Row.Cells.Item("DataGridLength").Value
    '        If Length > 0 Then
    '            HexBox1.SelectionLength = Length
    '        End If
    '    End If
    'End Sub

#End Region

    Private Class FillRegionResult

        Public Sub New(Length As Integer)
            ReDim _OriginalData(Length - 1)
        End Sub

        Public Property Modified As Boolean = False
        Public Property OriginalData As Byte()
    End Class

    Private Class HexChange
        Public Sub New(BlockIndex As UShort, Index As UInteger, Data As Byte(), SelectionStart As UInteger, SelectionLength As UInteger, IsPrimary As Boolean)
            Me.BlockIndex = BlockIndex
            Me.Index = Index
            Me.IsPrimary = IsPrimary
            Me.SelectionLength = SelectionLength
            Me.SelectionStart = SelectionStart
            Me.Data = Data
        End Sub

        Public Sub New(BlockIndex As UShort, Index As UInteger, Data As Byte, SelectionStart As UInteger, SelectionLength As UInteger, IsPrimary As Boolean)
            Me.BlockIndex = BlockIndex
            Me.Index = Index
            Me.IsPrimary = IsPrimary
            Me.SelectionLength = SelectionLength
            Me.SelectionStart = SelectionStart
            Me.Data = {Data}
        End Sub

        Public Property BlockIndex As UShort
        Public Property Data As Byte()
        Public Property Index As UInteger
        Public Property IsPrimary As Boolean
        Public Property SelectionLength As UInteger
        Public Property SelectionStart As UInteger
    End Class

End Class