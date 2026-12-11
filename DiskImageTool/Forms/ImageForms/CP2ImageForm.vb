Imports DiskImageTool.DiskImage
Imports DiskImageTool.ImageFormats.CP2

Public Class CP2ImageForm
    Private Const GRID_COLUMN_CYLINDER As String = "GridCylinder"
    Private Const GRID_COLUMN_DATA As String = "GridData"
    Private Const GRID_COLUMN_DATA_CRC As String = "GridDataCrc"
    Private Const GRID_COLUMN_DELETED As String = "GridDeleted"
    Private Const GRID_COLUMN_HEAD As String = "GridHead"
    Private Const GRID_COLUMN_ID_CRC As String = "GridIdCrc"
    Private Const GRID_COLUMN_MISSING As String = "GridMissing"
    Private Const GRID_COLUMN_SECTOR As String = "GridSector"
    Private Const GRID_COLUMN_SECTORS As String = "GridSectors"
    Private Const GRID_COLUMN_SIZE As String = "GridSize"

    Private ReadOnly _FloppyImage As CP2FloppyImage

    Public Sub New(FloppyImage As CP2FloppyImage)
        InitializeComponent()

        ImageForm.EnableDoubleBuffer(DataGridViewTracks)
        ImageForm.EnableDoubleBuffer(DataGridViewSectors)

        _FloppyImage = FloppyImage
        LocalizeForm()
        InitializeGridColumns()
        TxtVersion.Text = FloppyImage.Image.Version
        DataGridViewTracks.DataSource = GetTrackTable(FloppyImage.Image)
        ShowSelectedSectors()
    End Sub

    Public Shared Function Display(Disk As Disk) As Boolean
        If Disk Is Nothing OrElse Disk.Image Is Nothing OrElse Disk.Image.ImageType <> FloppyImageType.CP2Image Then
            Return False
        End If

        Dim FloppyImage = DirectCast(Disk.Image, CP2FloppyImage)
        Using dlg As New CP2ImageForm(FloppyImage)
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

    Private Function GetSectorTable(Track As CP2Track) As DataTable
        Dim SectorTable As New DataTable("CP2Sectors")
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_CYLINDER, GetType(Byte))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_HEAD, GetType(Byte))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_SECTOR, GetType(Byte))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_SIZE, GetType(Integer))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_ID_CRC, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_DATA_CRC, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_DELETED, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_MISSING, GetType(Boolean))
        ImageForm.AddDataColumn(SectorTable, GRID_COLUMN_DATA, GetType(Boolean))

        If Track Is Nothing Then
            Return SectorTable
        End If

        For Each Sector In Track.Sectors
            Dim Row = SectorTable.NewRow()
            Row(GRID_COLUMN_CYLINDER) = Sector.Header.Cylinder
            Row(GRID_COLUMN_HEAD) = Sector.Header.Head
            Row(GRID_COLUMN_SECTOR) = Sector.Header.SectorId
            Row(GRID_COLUMN_SIZE) = Sector.Header.SizeBytes
            Row(GRID_COLUMN_ID_CRC) = Sector.Header.IdCrcError
            Row(GRID_COLUMN_DATA_CRC) = Sector.Header.DataCrcError
            Row(GRID_COLUMN_DELETED) = Sector.Header.DeletedDam
            Row(GRID_COLUMN_MISSING) = Sector.Header.MissingDam
            Row(GRID_COLUMN_DATA) = Sector.Data IsNot Nothing
            SectorTable.Rows.Add(Row)
        Next

        Return SectorTable
    End Function

    Private Function GetTrackTable(Image As CP2Image) As DataTable
        Dim TrackTable As New DataTable("CP2Tracks")
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_CYLINDER, GetType(Byte))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_HEAD, GetType(Byte))
        ImageForm.AddDataColumn(TrackTable, GRID_COLUMN_SECTORS, GetType(Byte))

        For Each Track In Image.Tracks
            Dim Row = TrackTable.NewRow()
            Row(GRID_COLUMN_CYLINDER) = Track.Cylinder
            Row(GRID_COLUMN_HEAD) = Track.Head
            Row(GRID_COLUMN_SECTORS) = Track.SectorCount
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

        ImageForm.PrepareGrid(DataGridViewSectors)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_CYLINDER, My.Resources.Label_Cylinder, 70, DataGridViewContentAlignment.MiddleRight, Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_HEAD, My.Resources.Label_Head, 55, DataGridViewContentAlignment.MiddleRight, Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_SECTOR, My.Resources.Label_Sector, 60, DataGridViewContentAlignment.MiddleRight, Padding:=5)
        ImageForm.AddTextColumn(DataGridViewSectors, GRID_COLUMN_SIZE, My.Resources.Label_Size, 70, DataGridViewContentAlignment.MiddleRight, "N0", Padding:=5)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_ID_CRC, My.Resources.Label_IdCrcError)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_DATA_CRC, My.Resources.Label_DataCrcError)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_DELETED, My.Resources.Label_DeletedDam)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_MISSING, My.Resources.Label_MissingDam)
        ImageForm.AddCheckColumn(DataGridViewSectors, GRID_COLUMN_DATA, My.Resources.Label_Data)
    End Sub

    Private Sub LocalizeForm()
        BtnClose.Text = My.Resources.Menu_Close
        Me.Text = String.Format(My.Resources.FloppyImageType_ImageProperties, My.Resources.FloppyImageType_CP2)
        LblVersion.Text = My.Resources.Label_Version
        LblTracks.Text = My.Resources.Label_Tracks
        LblSectors.Text = My.Resources.Label_Sectors
    End Sub

    Private Sub ShowSelectedSectors()
        Dim Tracks = _FloppyImage.Image.Tracks
        Dim Row = DataGridViewTracks.CurrentRow
        Dim Track As CP2Track = Nothing
        If Row IsNot Nothing AndAlso Row.Index >= 0 AndAlso Row.Index < Tracks.Count Then
            Track = Tracks(Row.Index)
        End If

        DataGridViewSectors.DataSource = GetSectorTable(Track)
    End Sub
End Class
