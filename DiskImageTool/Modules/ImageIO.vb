Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Text
Imports DiskImageTool.Bitstream
Imports DiskImageTool.DiskImage

Module ImageIO
    Public Const ZipArchiveExt As String = ".zip"
    Public ReadOnly ArchiveFileExtensions As New List(Of String) From {ZipArchiveExt}

    Private ReadOnly BasicToBitstream As New Dictionary(Of FloppyImageType, Func(Of Byte(), FloppyDiskFormat, IBitstreamImage)) From {
        {FloppyImageType.D86FImage, Function(d, f) ImageFormats.BasicSectorTo86FImage(d, f)},
        {FloppyImageType.HFEImage, Function(d, f) ImageFormats.BasicSectorToHFEImage(d, f)},
        {FloppyImageType.IMDImage, Function(d, f) ImageFormats.BasicSectorToIMDImage(d, f)},
        {FloppyImageType.MFMImage, Function(d, f) ImageFormats.BasicSectorToMFMImage(d, f)},
        {FloppyImageType.PRIImage, Function(d, f) ImageFormats.BasicSectorToPRIImage(d, f)},
        {FloppyImageType.PSIImage, Function(d, f) ImageFormats.BasicSectorToPSIImage(d, f)},
        {FloppyImageType.TranscopyImage, Function(d, f) ImageFormats.BasicSectorToTranscopyImage(d, f)}}

    Private ReadOnly BitstreamToTarget As New Dictionary(Of FloppyImageType, Func(Of IBitstreamImage, IBitstreamImage)) From {
        {FloppyImageType.D86FImage, Function(i) ImageFormats.BitstreamTo86FImage(i)},
        {FloppyImageType.HFEImage, Function(i) ImageFormats.BitstreamToHFEImage(i)},
        {FloppyImageType.IMDImage, Function(i) ImageFormats.BitstreamToIMDImage(i)},
        {FloppyImageType.MFMImage, Function(i) ImageFormats.BitstreamToMFMImage(i)},
        {FloppyImageType.PRIImage, Function(i) ImageFormats.BitstreamToPRIImage(i)},
        {FloppyImageType.PSIImage, Function(i) ImageFormats.BitstreamToPSIImage(i)},
        {FloppyImageType.TranscopyImage, Function(i) ImageFormats.BitstreamToTranscopyImage(i)}}

    Private ReadOnly ImageLoaders As New Dictionary(Of FloppyImageType, Func(Of Byte(), IFloppyImage)) From {
        {FloppyImageType.D86FImage, Function(d) ImageFormats.D86F.ImageLoad(d)},
        {FloppyImageType.HFEImage, Function(d) ImageFormats.HFE.ImageLoad(d)},
        {FloppyImageType.DiskDupeIM, AddressOf ImageFormats.DDI.DiskDupeIMImage.Load},
        {FloppyImageType.IMDImage, Function(d) ImageFormats.IMD.ImageLoad(d)},
        {FloppyImageType.MFMImage, Function(d) ImageFormats.MFM.ImageLoad(d)},
        {FloppyImageType.PRIImage, Function(d) ImageFormats.PRI.ImageLoad(d)},
        {FloppyImageType.PSIImage, Function(d) ImageFormats.PSI.ImageLoad(d)},
        {FloppyImageType.TD0Image, Function(d) ImageFormats.TD0.ImageLoad(d)},
        {FloppyImageType.CP2Image, Function(d) ImageFormats.CP2.ImageLoad(d)},
        {FloppyImageType.EPLImage, Function(d) ImageFormats.EPL.ImageLoad(d)},
        {FloppyImageType.TranscopyImage, Function(d) ImageFormats.TC.ImageLoad(d)}}

    Private ReadOnly SupportedFlagsByType As New Dictionary(Of FloppyImageType, FloppyImageSupportFlags) From {
        {FloppyImageType.DiskDupeIM, BasicSectorImage.SUPPORTED_FLAGS},
        {FloppyImageType.BasicSectorImage, BasicSectorImage.SUPPORTED_FLAGS},
        {FloppyImageType.TranscopyImage, ImageFormats.TC.TranscopyFloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.PRIImage, ImageFormats.PRI.PRIFloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.PSIImage, ImageFormats.PSI.PSIFloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.MFMImage, ImageFormats.MFM.MFMFloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.D86FImage, ImageFormats.D86F.D86FFloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.HFEImage, ImageFormats.HFE.HFEFloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.IMDImage, ImageFormats.IMD.IMDFloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.TD0Image, ImageFormats.TD0.TD0FloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.CP2Image, ImageFormats.CP2.CP2FloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.D88Image, ImageFormats.D88.D88FloppyImage.SUPPORTED_FLAGS},
        {FloppyImageType.EPLImage, ImageFormats.EPL.EPLFloppyImage.SUPPORTED_FLAGS}}

    Public Enum SaveImageResponse
        Success
        Failed
        Unsupported
        Unknown
        Cancelled
    End Enum

    Private Enum FloppyImageGroup
        BasicSectorImage
        AdvancedSectorImage
        BitstreamImage
    End Enum

    Public Function CreateBackupIfExists(FilePath As String) As Boolean
        If Not IO.File.Exists(FilePath) Then
            Return True
        End If

        Try
            Dim BackupPath As String = FilePath & ".bak"
            IO.File.Copy(FilePath, BackupPath, True)
        Catch ex As Exception
            DebugException(ex)
            Return False
        End Try

        Return True
    End Function

    Public Function DeleteTempFileIfExists(FilePath As String) As Boolean
        If String.IsNullOrWhiteSpace(FilePath) Then
            Return False
        End If

        Dim TempRoot As String = GetTempPath()

        If String.IsNullOrWhiteSpace(TempRoot) Then
            Return False
        End If

        Try
            Dim FullFilePath As String = IO.Path.GetFullPath(FilePath)
            Dim FullTempRoot As String = IO.Path.GetFullPath(TempRoot)

            If Not FullTempRoot.EndsWith(IO.Path.DirectorySeparatorChar) AndAlso Not FullTempRoot.EndsWith(IO.Path.AltDirectorySeparatorChar) Then
                FullTempRoot &= IO.Path.DirectorySeparatorChar
            End If

            If Not FullFilePath.StartsWith(FullTempRoot, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If

            If IO.File.Exists(FilePath) Then
                IO.File.Delete(FilePath)
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Sub DirectoryEntryExport(FileData As FileData)
        Dim DirectoryEntry = FileData.DirectoryEntry

        Dim FileName = DirectoryEntry.GetFullFileName

        Using Dialog As New SaveFileDialog With {
                .FileName = CleanFileName(FileName),
                .InitialDirectory = App.UserState.LastExportFilePath,
                .RestoreDirectory = True
            }

            If Dialog.ShowDialog <> DialogResult.OK Then
                Exit Sub
            End If

            App.UserState.LastExportFilePath = IO.Path.GetDirectoryName(Dialog.FileName)

            Dim Result = DirectoryEntrySaveToFile(Dialog.FileName, DirectoryEntry)

            If Not Result Then
                Dim Msg = String.Format(My.Resources.Dialog_SaveFileError, IO.Path.GetFileName(Dialog.FileName))
                MsgBox(Msg, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
            End If
        End Using
    End Sub

    Public Function DirectoryEntrySaveToFile(FilePath As String, DirectoryEntry As DiskImage.DirectoryEntry) As Boolean
        Try
            IO.File.WriteAllBytes(FilePath, DirectoryEntry.GetContent)

            Dim FileInfo As New IO.FileInfo(FilePath)
            DirectoryEntrySetFileDates(FileInfo, DirectoryEntry)
        Catch ex As Exception
            DebugException(ex)
            Return False
        End Try

        Return True
    End Function

    Public Sub DirectoryEntrySetFileDates(DirectoryInfo As DirectoryInfo, DirectoryEntry As DiskImage.DirectoryEntry)
        DirectoryInfo.LastWriteTime = DirectoryEntry.GetLastWriteDate.DateObject

        If DirectoryEntry.HasCreationDate Then
            DirectoryInfo.CreationTime = DirectoryEntry.GetCreationDate.DateObject
        End If

        If DirectoryEntry.HasLastAccessDate Then
            DirectoryInfo.LastAccessTime = DirectoryEntry.GetLastAccessDate.DateObject
        End If
    End Sub

    Public Sub DirectoryEntrySetFileDates(FileInfo As IO.FileInfo, DirectoryEntry As DiskImage.DirectoryEntry)
        FileInfo.LastWriteTime = DirectoryEntry.GetLastWriteDate.DateObject

        If DirectoryEntry.HasCreationDate Then
            FileInfo.CreationTime = DirectoryEntry.GetCreationDate.DateObject
        End If

        If DirectoryEntry.HasLastAccessDate Then
            FileInfo.LastAccessTime = DirectoryEntry.GetLastAccessDate.DateObject
        End If
    End Sub
    Public Function DiskImageLoadFromImageData(ImageData As ImageData, Optional SetChecksum As Boolean = False) As DiskImage.Disk
        Dim Data() As Byte
        Dim LastChecksum As UInteger = ImageData.Checksum
        Dim FloppyImage As IFloppyImage

        ImageData.InvalidImage = False

        If Not IO.File.Exists(ImageData.SourceFile) Then
            Return Nothing
        End If

        Try
            If ImageData.FileType = ImageData.FileTypeEnum.Compressed Then
                ImageData.ReadOnly = True
                Data = OpenFileFromZIP(ImageData.SourceFile, ImageData.CompressedFile)
            Else
                ImageData.ReadOnly = IsFileReadOnly(ImageData.SourceFile)
                Data = IO.File.ReadAllBytes(ImageData.SourceFile)
            End If

            If SetChecksum Then
                ImageData.Checksum = CRC32.ComputeChecksum(Data)
            End If

            If ImageFormats.PDI.PDIDecoder.IsType1(Data) Then
                ImageData.ReadOnly = True
                Data = ImageFormats.PDI.PDIDecoder.Decode(Data)
                If Data Is Nothing Then
                    ImageData.InvalidImage = True
                    Return Nothing
                End If
            End If

            Dim FloppyImageType = GetImageTypeFromHeader(Data)

            If FloppyImageType = FloppyImageType.DiskDupeIM Then
                ImageData.ReadOnly = True
            ElseIf FloppyImageType = FloppyImageType.BasicSectorImage Then
                Dim FileExt = IO.Path.GetExtension(ImageData.FileName())

                If FileExt.Equals(FloppyImageFormats.DDI_EXTENSION, StringComparison.OrdinalIgnoreCase) OrElse
                    (Data.Length >= 21 AndAlso Encoding.ASCII.GetString(Data, 0, 21) = "MSD Image Version 1 " & ChrW(26)) Then
                    ImageData.InvalidImage = True
                    Return Nothing
                End If

                If FileExt.Equals(FloppyImageFormats.DCF_EXTENSION, StringComparison.OrdinalIgnoreCase) Then
                    ImageData.ReadOnly = True
                    Data = ExpandTruncatedDCF(Data)
                End If
            End If

            FloppyImage = TryLoadTypedImage(FloppyImageType, Data)
            If FloppyImage Is Nothing Then
                If ImageLoaders.ContainsKey(FloppyImageType) Then
                    ImageData.InvalidImage = True
                    Return Nothing
                End If
                FloppyImage = New BasicSectorImage(Data)
            End If
        Catch ex As Exception
            DebugException(ex)
            Return Nothing
        End Try

        If ImageData.Loaded AndAlso ImageData.Checksum <> LastChecksum Then
            If ImageData.Modifications IsNot Nothing AndAlso ImageData.Modifications.Count > 0 Then
                ImageData.Modifications.Clear()
                ImageData.ExternalModified = True
            ElseIf SetChecksum Then
                ImageData.ExternalModified = False
            End If
        End If

        If SetChecksum Then
            ImageData.Loaded = True
        End If

        Dim Disk As New DiskImage.Disk(FloppyImage, ImageData.FATIndex, ImageData.Modifications)
        ImageData.Modifications = Disk.Image.History.Changes

        Return Disk
    End Function

    Private Function ExpandTruncatedDCF(Data() As Byte) As Byte()
        If Data Is Nothing OrElse Data.Length < BootSector.BOOT_SECTOR_SIZE Then
            Return Data
        End If

        Dim DiskFormat As FloppyDiskFormat = FloppyDiskFormat.FloppyUnknown
        Dim ImageBootSector As New BootSector(Data)

        If ImageBootSector.BPB.IsValid Then
            DiskFormat = FloppyDiskFormatGet(ImageBootSector.BPB)
        ElseIf Data.Length >= BootSector.BOOT_SECTOR_SIZE + 3 AndAlso
            Data(BootSector.BOOT_SECTOR_SIZE + 1) = &HFF AndAlso
            Data(BootSector.BOOT_SECTOR_SIZE + 2) = &HFF Then

            DiskFormat = FloppyDiskFormatGet(Data(BootSector.BOOT_SECTOR_SIZE))
        End If

        If DiskFormat = FloppyDiskFormat.FloppyUnknown Then
            Return Data
        End If

        Dim FullSize As UInteger = FloppyDiskFormatGetParams(DiskFormat).BPBParams.SizeInBytes
        If FullSize > Data.Length Then
            Array.Resize(Data, CInt(FullSize))
        End If

        Return Data
    End Function

    Public Sub EmptyTempImagePath()
        Dim TempPath = IO.Path.Combine(GetTempPath, App.Globals.GlobalIdentifier.ToString)

        If IO.Directory.Exists(TempPath) Then
            Try
                Dim Files = IO.Directory.EnumerateFiles(TempPath, "*.*")
                For Each File In Files
                    Try
                        IO.File.Delete(File)
                    Catch ex As Exception
                        DebugException(ex)
                    End Try
                Next
                IO.Directory.Delete(TempPath)
            Catch ex As Exception
                DebugException(ex)
            End Try
        End If
    End Sub

    Public Function GenerateOutputFile(Extension As String) As String
        Dim TempPath = InitTempImagePath()

        If TempPath = "" Then
            MsgBox(My.Resources.Dialog_TempPathError, MsgBoxStyle.Critical)
            Return ""
        End If

        Dim FileName = Guid.NewGuid.ToString & Extension
        Return GenerateUniqueFileName(TempPath, FileName)
    End Function

    Public Function GetAppDataPath() As String
        Dim BaseFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        Dim AppName = My.Application.Info.ProductName

        Return Path.Combine(BaseFolder, AppName)
    End Function

    Public Function GetAppPath() As String
        Return IO.Path.GetDirectoryName(Application.ExecutablePath)
    End Function

    Public Function GetImageTypeFromFileName(FileName As String) As FloppyImageType
        Dim FileExt = IO.Path.GetExtension(FileName)

        Dim Info = FloppyImageFormats.GetInfoByExtension(FileExt)

        If Info Is Nothing Then
            Return FloppyImageType.BasicSectorImage
        Else
            Return Info.ImageType
        End If
    End Function

    Public Function GetImageTypeFromHeader(Data() As Byte) As FloppyImageType
        If ImageFormats.HFE.IsImage(Data) Then
            Return ImageFormats.HFE.HFEFloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.D86F.IsImage(Data) Then
            Return ImageFormats.D86F.D86FFloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.MFM.IsImage(Data) Then
            Return ImageFormats.MFM.MFMFloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.PSI.IsImage(Data) Then
            Return ImageFormats.PSI.PSIFloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.PRI.IsImage(Data) Then
            Return ImageFormats.PRI.PRIFloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.IMD.IsImage(Data) Then
            Return ImageFormats.IMD.IMDFloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.DDI.DiskDupeIMImage.IsImage(Data) Then
            Return ImageFormats.DDI.DiskDupeIMImage.IMAGE_TYPE
        ElseIf ImageFormats.TD0.IsImage(Data) Then
            Return ImageFormats.TD0.TD0FloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.CP2.IsImage(Data) Then
            Return ImageFormats.CP2.CP2FloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.EPL.IsImage(Data) Then
            Return ImageFormats.EPL.EPLFloppyImage.IMAGE_TYPE
        ElseIf ImageFormats.TC.IsImage(Data) Then
            Return ImageFormats.TC.TranscopyFloppyImage.IMAGE_TYPE
        Else
            Return BasicSectorImage.IMAGE_TYPE
        End If
    End Function

    Public Function GetImageTypeNameFromExtension(Extension As String) As String
        Dim Info = FloppyImageFormats.GetInfoByExtension(Extension)

        If Info IsNot Nothing Then
            Return Info.Name
        End If

        Return Extension.ToUpper
    End Function

    Public Function GetLoadDialogFilters() As String
        Const Indent As String = "     "
        Dim FileFilter As String

        Dim AdvancedImageTypes = {
            FloppyImageType.CP2Image,
            FloppyImageType.EPLImage,
            FloppyImageType.IMDImage,
            FloppyImageType.PSIImage,
            FloppyImageType.TD0Image
        }

        Dim BitstreamImageTypes = {
            FloppyImageType.D86FImage,
            FloppyImageType.HFEImage,
            FloppyImageType.MFMImage,
            FloppyImageType.PRIImage,
            FloppyImageType.TranscopyImage
        }

        FileFilter = FileDialogGetFilter(My.Resources.FileType_AllDiskImages, FloppyImageFormats.AllFileExtensions)
        FileFilter = FileDialogAppendFilter(FileFilter, My.Resources.FloppyImageType_BasicSectorImage, FloppyImageFormats.BasicSectorFileExtensions)
        FileFilter = FileDialogAppendFilter(FileFilter, Indent & My.Resources.FloppyImageType_DCF, FloppyImageFormats.DCF_EXTENSION)
        FileFilter = FileDialogAppendFilter(FileFilter, Indent & FloppyImageFormats.GetInfo(FloppyImageType.DiskDupeIM).Name, FloppyImageFormats.DDI_EXTENSION)
        FileFilter = FileDialogAppendFilter(FileFilter, Indent & My.Resources.FileType_JapaneseImage, FloppyImageFormats.JapaneseFileExtensions)
        FileFilter = FileDialogAppendFilter(FileFilter, Indent & My.Resources.FloppyImageType_PDI, FloppyImageFormats.PDI_EXTENSION)
        FileFilter = FileDialogAppendFilter(FileFilter, Indent & My.Resources.FileType_VFD, FloppyImageFormats.VFDFileExtensions)
        FileFilter = FileDialogAppendFilter(FileFilter, Indent & My.Resources.FileType_IMZ, FloppyImageFormats.IMZ_EXTENSION)

        FileFilter = FileDialogAppendFilter(FileFilter, My.Resources.FileType_AdvancedSectorImage, FloppyImageFormats.AdvancedSectorFileExtensions)
        For Each t In AdvancedImageTypes
            Dim info = FloppyImageFormats.GetInfo(t)
            FileFilter = FileDialogAppendFilter(FileFilter, Indent & info.Name, info.Extension)
        Next

        FileFilter = FileDialogAppendFilter(FileFilter, My.Resources.FileType_BitstreamImage, FloppyImageFormats.BitstreamFileExtensions)
        For Each t In BitstreamImageTypes
            Dim info = FloppyImageFormats.GetInfo(t)
            FileFilter = FileDialogAppendFilter(FileFilter, Indent & info.Name, info.Extension)
        Next

        FileFilter = FileDialogAppendFilter(FileFilter, My.Resources.FileType_ZipArchive, ZipArchiveExt)
        FileFilter = FileDialogAppendFilter(FileFilter, My.Resources.FileType_All, ".*")

        Return FileFilter
    End Function

    Public Function GetSaveDialogFilters(DiskFormat As FloppyDiskFormat, ImageType As FloppyImageType, FileExt As String) As (Filter As String, FilterIndex As Integer)
        Dim Filter As String = ""
        Dim FilterIndex As Integer = 0
        Dim CurrentIndex As Integer = 1

        Dim imageGroup = ImageType.GetImageGroup()

        AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, My.Resources.FileType_FloppyDiskImage, FloppyImageFormats.BasicSectorFileExtensionsSave)

        If DiskFormat = FloppyDiskFormat.Floppy2HD35 OrElse
            DiskFormat = FloppyDiskFormat.Floppy2HD525 OrElse
            FloppyImageFormats.JapaneseFileExtensions.Contains(FileExt, StringComparer.OrdinalIgnoreCase) Then

            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, My.Resources.FileType_JapaneseImage, FloppyImageFormats.JapaneseFileExtensions)
        End If

        AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, My.Resources.FileType_VFD, FloppyImageFormats.VFDFileExtensions)

        For Each Item As FloppyDiskFormat In System.Enum.GetValues(GetType(FloppyDiskFormat))
            Dim Extension = FloppyDiskFormatGetParams(Item).FileExtension
            If Extension <> "" Then
                Dim Description = FloppyDiskFormatGetFileFilterDescription(Item)
                If FileExt.Equals(Extension, StringComparison.OrdinalIgnoreCase) Then
                    AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, Description, Extension)
                ElseIf Item = DiskFormat Then
                    AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, Description, Extension)
                End If
            End If
        Next

        If ImageType = FloppyImageType.CP2Image Then
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.CP2Image)
        End If

        If ImageType = FloppyImageType.EPLImage Then
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.EPLImage)
        End If

        If ImageType = FloppyImageType.IMDImage OrElse imageGroup <> FloppyImageGroup.AdvancedSectorImage Then
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.IMDImage)
        End If

        If ImageType = FloppyImageType.PSIImage OrElse imageGroup <> FloppyImageGroup.AdvancedSectorImage Then
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.PSIImage)
        End If

        If ImageType = FloppyImageType.TD0Image Then
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.TD0Image)
        End If

        If imageGroup <> FloppyImageGroup.AdvancedSectorImage Then
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.D86FImage)
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.HFEImage)
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.MFMImage)
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.PRIImage)
            AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, FloppyImageType.TranscopyImage)
        End If

        AppendFilterAndTrackIndex(Filter, FilterIndex, CurrentIndex, FileExt, My.Resources.FileType_All, ".*")

        If FilterIndex = 0 Then
            FilterIndex = CurrentIndex - 1
        End If

        Return (Filter, FilterIndex)
    End Function

    Public Function GetTempPath() As String
        Dim BaseFolder = IO.Path.GetTempPath()
        Dim AppName = My.Application.Info.ProductName

        Return Path.Combine(BaseFolder, AppName)
    End Function

    Public Function InitDataPath() As String
        Dim DataPath = GetAppDataPath()

        If Not IO.Directory.Exists(DataPath) Then
            Try
                IO.Directory.CreateDirectory(DataPath)
            Catch ex As Exception
                DebugException(ex)
                Return ""
            End Try
        End If

        Return DataPath
    End Function

    Public Function InitTempImagePath() As String
        Dim TempPath = IO.Path.Combine(GetTempPath, App.Globals.GlobalIdentifier.ToString)

        If Not IO.Directory.Exists(TempPath) Then
            Try
                IO.Directory.CreateDirectory(TempPath)
            Catch ex As Exception
                DebugException(ex)
                Return ""
            End Try
        End If

        Return TempPath
    End Function

    Public Function InitTempPath() As String
        Dim TempPath = GetTempPath()

        If Not IO.Directory.Exists(TempPath) Then
            Try
                IO.Directory.CreateDirectory(TempPath)
            Catch ex As Exception
                DebugException(ex)
            End Try
        End If

        Return TempPath
    End Function

    Public Function OpenFileFromZIP(ZipFileName As String, FileName As String) As Byte()
        Dim Data As New IO.MemoryStream()
        Dim Archive As IO.Compression.ZipArchive = IO.Compression.ZipFile.OpenRead(ZipFileName)
        Dim Entry = Archive.GetEntry(FileName)
        If Entry IsNot Nothing Then
            Entry.Open.CopyTo(Data)
            Return Data.ToArray
        Else
            Return Nothing
        End If
    End Function

    Public Function SaveDiskImageToFile(Disk As DiskImage.Disk, FilePath As String, DoBackup As Boolean) As SaveImageResponse
        Dim Extension = IO.Path.GetExtension(FilePath)

        If Extension.Equals(FloppyImageFormats.DDI_EXTENSION, StringComparison.OrdinalIgnoreCase) OrElse
            Extension.Equals(FloppyImageFormats.PDI_EXTENSION, StringComparison.OrdinalIgnoreCase) OrElse
            Extension.Equals(FloppyImageFormats.DCF_EXTENSION, StringComparison.OrdinalIgnoreCase) OrElse
            Extension.Equals(FloppyImageFormats.IMZ_EXTENSION, StringComparison.OrdinalIgnoreCase) Then

            MsgBox(My.Resources.Dialog_SaveNotSupported, MsgBoxStyle.Exclamation)
            Return SaveImageResponse.Cancelled
        End If

        Dim FileImageType = GetImageTypeFromFileName(FilePath)
        Dim DiskImageType = Disk.Image.ImageType

        If Not CheckCompatibility(FileImageType, Disk.Image, Disk.DiskParams.Format) Then
            Return SaveImageResponse.Cancelled
        End If

        Dim Result As Boolean = False

        If FileImageType = DiskImageType Then
            If Not DoBackup OrElse CreateBackupIfExists(FilePath) Then
                Result = Disk.Image.SaveToFile(FilePath)
            End If

            Return If(Result, SaveImageResponse.Success, SaveImageResponse.Failed)
        End If

        If FileImageType = FloppyImageType.BasicSectorImage Then
            Dim Data As Byte()

            If Disk.Image.IsBitstreamImage AndAlso Disk.DiskParams.Format = FloppyDiskFormat.FloppyXDFMicro Then
                Dim XDFResponse = ImageFormats.XDFImageToBasicSectorImaage(Disk.Image.BitstreamImage)
                If Not XDFResponse.Result Then
                    Return SaveImageResponse.Unknown
                End If
                Data = XDFResponse.Data
            Else
                Data = Disk.Image.GetBytes()
            End If

            If Not DoBackup OrElse CreateBackupIfExists(FilePath) Then
                Result = SaveByteArrayToFile(FilePath, Data)
            End If

            Return If(Result, SaveImageResponse.Success, SaveImageResponse.Failed)
        End If

        Dim NewImage As IBitstreamImage = Nothing

        If TypeOf Disk.Image Is BasicSectorImage Then
            Dim Format = Disk.DiskParams.Format

            If Not FloppyDiskFormatIsStandard(Format) Then
                Return SaveImageResponse.Unknown
            End If

            Dim Converter As Func(Of Byte(), FloppyDiskFormat, IBitstreamImage) = Nothing
            If Not BasicToBitstream.TryGetValue(FileImageType, Converter) Then
                Return SaveImageResponse.Unsupported
            End If

            NewImage = Converter(Disk.Image.GetBytes(), Format)
        Else
            Dim Image = Disk.Image.BitstreamImage

            If Image Is Nothing Then
                Return SaveImageResponse.Unsupported
            End If

            Dim Converter As Func(Of IBitstreamImage, IBitstreamImage) = Nothing
            If Not BitstreamToTarget.TryGetValue(FileImageType, Converter) Then
                Return SaveImageResponse.Unsupported
            End If

            NewImage = Converter(Image)
        End If

        If NewImage Is Nothing Then
            Return SaveImageResponse.Unsupported
        End If

        If Not DoBackup OrElse CreateBackupIfExists(FilePath) Then
            Result = NewImage.Export(FilePath)
        End If

        Return If(Result, SaveImageResponse.Success, SaveImageResponse.Failed)
    End Function

    Private Sub AppendFilterAndTrackIndex(ByRef filter As String, ByRef filterIndex As Integer, ByRef currentIndex As Integer, fileExt As String, ImageType As FloppyImageType)
        Dim Info = FloppyImageFormats.GetInfo(ImageType)
        AppendFilterAndTrackIndex(filter, filterIndex, currentIndex, fileExt, Info.Name, Info.Extension)
    End Sub

    Private Sub AppendFilterAndTrackIndex(ByRef filter As String, ByRef filterIndex As Integer, ByRef currentIndex As Integer, fileExt As String, description As String, exts As List(Of String))
        AppendFilterAndTrackIndex(filter, filterIndex, currentIndex, fileExt, description, exts.ToArray())
    End Sub

    Private Sub AppendFilterAndTrackIndex(ByRef filter As String, ByRef filterIndex As Integer, ByRef currentIndex As Integer, fileExt As String, description As String, ParamArray exts() As String)
        If exts Is Nothing OrElse exts.Length = 0 Then
            Return
        End If

        If filterIndex = 0 Then
            For Each e In exts
                If fileExt.Equals(e, StringComparison.OrdinalIgnoreCase) Then
                    filterIndex = currentIndex
                    Exit For
                End If
            Next
        End If

        If String.IsNullOrEmpty(filter) Then
            filter = FileDialogGetFilter(description, exts.ToList())
        Else
            filter = FileDialogAppendFilter(filter, description, exts)
        End If

        currentIndex += 1
    End Sub

    Private Function CheckCompatibility(FileImageType As FloppyImageType, FloppyImage As IFloppyImage, Format As FloppyDiskFormat) As Boolean
        If FileImageType = FloppyImage.ImageType Then
            Return True
        End If

        If FileImageType = FloppyImageType.TD0Image OrElse FileImageType = FloppyImageType.CP2Image OrElse FileImageType = FloppyImageType.EPLImage Then
            MsgBox(My.Resources.Dialog_SaveNotSupported, MsgBoxStyle.Exclamation)
            Return False
        End If

        If FileImageType = FloppyImageType.IMDImage AndAlso TypeOf FloppyImage Is MappedFloppyImage Then
            If Not IsIMDCompatible(DirectCast(FloppyImage, MappedFloppyImage)) Then
                MsgBox(My.Resources.Dialog_Image_NonCompatibleSectors, MsgBoxStyle.Exclamation)
                Return False
            End If
        End If

        If FileImageType = FloppyImageType.BasicSectorImage Then
            If Format = FloppyDiskFormat.FloppyXDFMicro Then
                Return True
            End If

            If FloppyImage.NonStandardTracks.Count > 0 Then
                Dim Msg = String.Format(My.Resources.Dialog_Image_NonStandardTracks, Environment.NewLine)
                If MsgBox(Msg, MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then
                    Return False
                End If
            End If

            Return True
        End If

        If FloppyImage.HasSupport(FloppyImageSupportFlags.WeakBits) AndAlso
            FloppyImage.NonStandardTracks.Count > 0 AndAlso
            FloppyImage.HasWeakBits AndAlso
            Not FileImageType.HasSupport(FloppyImageSupportFlags.WeakBits) Then

            Dim Msg = String.Format(My.Resources.Dialog_Image_SurfaceData, Environment.NewLine)
            If MsgBox(Msg, MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.No Then
                Return False
            End If
        End If

        Return True
    End Function

    <Extension()>
    Private Function GetImageGroup(ImageType As FloppyImageType) As FloppyImageGroup
        Select Case ImageType
            Case FloppyImageType.HFEImage, FloppyImageType.MFMImage, FloppyImageType.TranscopyImage, FloppyImageType.D86FImage, FloppyImageType.PRIImage
                Return FloppyImageGroup.BitstreamImage
            Case FloppyImageType.IMDImage, FloppyImageType.PSIImage, FloppyImageType.TD0Image, FloppyImageType.CP2Image, FloppyImageType.EPLImage
                Return FloppyImageGroup.AdvancedSectorImage
            Case Else
                Return FloppyImageGroup.BasicSectorImage
        End Select
    End Function

    <Extension()>
    Private Function HasSupport(ImageType As FloppyImageType, Flag As FloppyImageSupportFlags) As Boolean
        Dim Supported As FloppyImageSupportFlags
        If Not SupportedFlagsByType.TryGetValue(ImageType, Supported) Then
            Supported = FloppyImageSupportFlags.None
        End If

        Return Supported.Supports(Flag)
    End Function

    Private Function IsIMDCompatible(BitstreamData As MappedFloppyImage) As Boolean
        For Track = 0 To BitstreamData.TrackCount - 1
            For Side = 0 To BitstreamData.SideCount - 1
                Dim TrackData = BitstreamData.GetTrack(Track, Side)

                If TrackData Is Nothing OrElse TrackData.FirstSectorId <= -1 Then
                    Continue For
                End If

                If TrackData.SectorSize = -1 OrElse TrackData.OverlappingSectors OrElse TrackData.DuplicateSectors Then
                    Return False
                End If
            Next
        Next

        Return True
    End Function
    Private Function TryLoadTypedImage(ImgType As FloppyImageType, Data As Byte()) As IFloppyImage
        Dim Loader As Func(Of Byte(), IFloppyImage) = Nothing

        If ImageLoaders.TryGetValue(ImgType, Loader) Then
            Return Loader(Data)
        End If

        Return Nothing
    End Function
End Module