Imports DiskImageTool.DiskImage
Imports DiskImageTool.ImageFormats.EPL

Public Class EPLImageForm
    Private Const GRID_COLUMN_BAD_DATA_CRC As String = "GridBadDataCrc"
    Private Const GRID_COLUMN_BAD_ID_CRC As String = "GridBadIdCrc"
    Private Const GRID_COLUMN_CYLINDER As String = "GridCylinder"
    Private Const GRID_COLUMN_DELETED As String = "GridDeleted"
    Private Const GRID_COLUMN_FLAGS As String = "GridFlags"
    Private Const GRID_COLUMN_FORMAT_ONLY As String = "GridFormatOnly"
    Private Const GRID_COLUMN_GAP As String = "GridGap"
    Private Const GRID_COLUMN_HEAD As String = "GridHead"
    Private Const GRID_COLUMN_LENGTH_OVERRIDE As String = "GridLengthOverride"
    Private Const GRID_COLUMN_MEDIA As String = "GridMedia"
    Private Const GRID_COLUMN_NO_ADDRESS_MARK As String = "GridNoAddressMark"
    Private Const GRID_COLUMN_NOMINAL As String = "GridNominal"
    Private Const GRID_COLUMN_SECTOR As String = "GridSector"
    Private Const GRID_COLUMN_SECTORS As String = "GridSectors"
    Private Const GRID_COLUMN_STATUS As String = "GridStatus"
    Private Const GRID_COLUMN_STORED As String = "GridStored"

    Private ReadOnly _FloppyImage As EPLFloppyImage

    Public Sub New(FloppyImage As EPLFloppyImage)
        InitializeComponent()

        ImageForm.EnableDoubleBuffer(DataGridViewTracks)
        ImageForm.EnableDoubleBuffer(DataGridViewSectors)

        _FloppyImage = FloppyImage
        LocalizeForm()
        InitializeGridColumns()
        ShowHeader(FloppyImage.Image)
        DataGridViewTracks.DataSource = GetTrackTable(FloppyImage.Image)
        ShowSelectedSectors()
    End Sub

    Public Shared Function Display(Disk As Disk) As Boolean
        If Disk Is Nothing OrElse Disk.Image Is Nothing OrElse Disk.Image.ImageType <> FloppyImageType.EPLImage Then
            Return False
        End If

        Dim FloppyImage = DirectCast(Disk.Image, EPLFloppyImage)
        Using dlg As New EPLImageForm(FloppyImage)
            dlg.ShowDialog(App.CurrentFormInstance)
            Return False
        End Using
    End Function

    Private Sub DataGridViewSectors_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles DataGridViewSectors.DataBindingComplete
        ImageForm.AutoSizeGrid(DataGridViewSectors)
    End Sub

    Private Sub DataGridViewTracks_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles DataGridViewTracks.DataBindingComplete
        ImageForm.AutoSizeGrid(DataGridViewTracks, FitWidth:=True)
    End Sub

    Private Sub DataGridViewTracks_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridViewTracks.SelectionChanged
        If _FloppyImage Is Nothing Then
            Exit Sub
        End If

        ShowSelectedSectors()
    End Sub

    Private Function GetSectorTable(Track As EPLTrack) As DataTable
        Dim SectorTable As New DataTable("EPLSectors")
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_CYLINDER, GetType(Byte))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_HEAD, GetType(Byte))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_SECTOR, GetType(Byte))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_NOMINAL, GetType(Integer))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_STORED, GetType(Integer))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_STATUS, GetType(String))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_DELETED, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_BAD_DATA_CRC, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_FORMAT_ONLY, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_BAD_ID_CRC, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_NO_ADDRESS_MARK, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_LENGTH_OVERRIDE, GetType(Boolean))

        If Track Is Nothing Then
            Return SectorTable
        End If

        For Each Sector In Track.Sectors
            Dim Row = SectorTable.NewRow()
            Row(GRID_COLUMN_CYLINDER) = Sector.Cylinder
            Row(GRID_COLUMN_HEAD) = Sector.Head
            Row(GRID_COLUMN_SECTOR) = Sector.SectorId
            Row(GRID_COLUMN_NOMINAL) = Sector.NominalLength
            Row(GRID_COLUMN_STORED) = Sector.StoredLength
            Row(GRID_COLUMN_STATUS) = Sector.Status.ToString("X2")
            Row(GRID_COLUMN_DELETED) = Sector.Deleted
            Row(GRID_COLUMN_BAD_DATA_CRC) = Sector.BadDataCrc
            Row(GRID_COLUMN_FORMAT_ONLY) = Sector.FormatOnly
            Row(GRID_COLUMN_BAD_ID_CRC) = Sector.BadIdCrc
            Row(GRID_COLUMN_NO_ADDRESS_MARK) = Sector.NoAddressMark
            Row(GRID_COLUMN_LENGTH_OVERRIDE) = Sector.HasLengthOverride
            SectorTable.Rows.Add(Row)
        Next

        Return SectorTable
    End Function

    Private Function GetTrackTable(Image As EPLImage) As DataTable
        Dim TrackTable As New DataTable("EPLTracks")
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_CYLINDER, GetType(Byte))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_HEAD, GetType(Byte))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_SECTORS, GetType(Byte))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_GAP, GetType(String))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_NOMINAL, GetType(Integer))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_MEDIA, GetType(String))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_FLAGS, GetType(String))

        For Each Track In Image.Tracks
            Dim Row = TrackTable.NewRow()
            Row(GRID_COLUMN_CYLINDER) = Track.Cylinder
            Row(GRID_COLUMN_HEAD) = Track.Head
            Row(GRID_COLUMN_SECTORS) = Track.SectorCount
            Row(GRID_COLUMN_GAP) = Track.Gap.ToString("X2")
            Row(GRID_COLUMN_NOMINAL) = Track.NominalSectorSize
            Row(GRID_COLUMN_MEDIA) = Track.MediaText
            Row(GRID_COLUMN_FLAGS) = Track.Flags.ToString("X2")
            TrackTable.Rows.Add(Row)
        Next

        Return TrackTable
    End Function

    Private Sub InitializeGridColumns()
        DataGridViewTracks.DefaultCellStyle.Padding = New Padding(0, 0, 5, 0)
        ImageForm.PrepareGrid(DataGridViewTracks)
        ImageForm.AddTextColumn(DataGridViewTracks, GRID_COLUMN_CYLINDER, My.Resources.Label_Cylinder, 70, DataGridViewContentAlignment.MiddleRight)
        ImageForm.AddTextColumn(DataGridViewTracks, GRID_COLUMN_HEAD, My.Resources.Label_Head, 55, DataGridViewContentAlignment.MiddleRight)
        ImageForm.AddTextColumn(DataGridViewTracks, GRID_COLUMN_SECTORS, My.Resources.Label_Sectors, 70, DataGridViewContentAlignment.MiddleRight)
        ImageForm.AddTextColumn(DataGridViewTracks, GRID_COLUMN_GAP, My.Resources.Label_Gap, 50, DataGridViewContentAlignment.MiddleRight)
        ImageForm.AddTextColumn(DataGridViewTracks, GRID_COLUMN_NOMINAL, My.Resources.Label_NominalSize, 90, DataGridViewContentAlignment.MiddleRight, "N0")
        ImageForm.AddTextColumn(DataGridViewTracks, GRID_COLUMN_MEDIA, My.Resources.Label_Media, 55, DataGridViewContentAlignment.MiddleCenter)
        ImageForm.AddTextColumn(DataGridViewTracks, GRID_COLUMN_FLAGS, My.Resources.Label_Flags, 55, DataGridViewContentAlignment.MiddleRight)

        ImageForm.PrepareGrid(DataGridViewSectors)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_CYLINDER, My.Resources.Label_Cylinder, 70, DataGridViewContentAlignment.MiddleRight, Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_HEAD, My.Resources.Label_Head, 55, DataGridViewContentAlignment.MiddleRight, Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_SECTOR, My.Resources.Label_Sector, 60, DataGridViewContentAlignment.MiddleRight, Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_NOMINAL, My.Resources.Label_NominalSize, 90, DataGridViewContentAlignment.MiddleRight, "N0", Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_STORED, My.Resources.Label_StoredLength, 90, DataGridViewContentAlignment.MiddleRight, "N0", Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_STATUS, My.Resources.Label_Status, 60, DataGridViewContentAlignment.MiddleCenter, Padding:=5)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_DELETED, My.Resources.Label_DeletedDam)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_BAD_DATA_CRC, My.Resources.Label_DataCrcError)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_FORMAT_ONLY, My.Resources.Label_FormatOnly)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_BAD_ID_CRC, My.Resources.Label_IdCrcError)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_NO_ADDRESS_MARK, My.Resources.Label_NoAddressMarks)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_LENGTH_OVERRIDE, My.Resources.Label_LengthOverride)
    End Sub

    Private Sub LocalizeForm()
        BtnClose.Text = My.Resources.Menu_Close
        Me.Text = String.Format(My.Resources.FloppyImageType_ImageProperties, My.Resources.FloppyImageType_EPL)
        LblVolume.Text = My.Resources.Label_Volume
        LblTotalVolumes.Text = My.Resources.Label_TotalVolumes
        LblFamily.Text = My.Resources.Label_Family
        LblType.Text = My.Resources.Label_Type
        LblPtf.Text = My.Resources.Label_PtfApar
        LblPmr.Text = My.Resources.Label_Pmr
        LblWriteProtect.Text = My.Resources.Label_WriteProtect
        LblVersion.Text = My.Resources.Label_Version
        LblChecksum.Text = My.Resources.Label_Checksum
        LblDiskLabel.Text = My.Resources.Label_VolumeLabel
        LblTracks.Text = My.Resources.Label_Tracks
        LblSectors.Text = My.Resources.Label_Sectors
    End Sub

    Private Sub ShowHeader(Image As EPLImage)
        TxtVolume.Text = Image.Volume
        TxtTotalVolumes.Text = Image.TotalVolumes
        TxtFamily.Text = Image.Family
        TxtType.Text = Image.TypeCharacter
        TxtPtf.Text = Image.Ptf
        TxtPmr.Text = Image.Pmr
        TxtWriteProtect.Text = Image.WriteProtection
        TxtVersion.Text = Image.Version
        TxtChecksum.Text = Image.Checksum.ToString("X4")
        TxtLabel.Text = String.Join(Environment.NewLine, Image.GetLabelLines())
    End Sub

    Private Sub ShowSelectedSectors()
        Dim Tracks = _FloppyImage.Image.Tracks
        Dim Row = DataGridViewTracks.CurrentRow
        Dim Track As EPLTrack = Nothing
        If Row IsNot Nothing AndAlso Row.Index >= 0 AndAlso Row.Index < Tracks.Count Then
            Track = Tracks(Row.Index)
        End If

        DataGridViewSectors.DataSource = GetSectorTable(Track)
    End Sub
End Class
