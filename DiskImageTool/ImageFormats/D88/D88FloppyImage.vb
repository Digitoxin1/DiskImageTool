Imports System.Security.Cryptography
Imports DiskImageTool.Bitstream
Imports DiskImageTool.DiskImage

Namespace ImageFormats.D88
    Public Class D88FloppyImage
        Inherits MappedFloppyImage
        Implements IFloppyImage

        Public Const IMAGE_TYPE As FloppyImageType = FloppyImageType.D88Image
        Public Const SUPPORTED_FLAGS As FloppyImageSupportFlags = FloppyImageSupportFlags.None

        Private ReadOnly _CanRewrite As Boolean
        Private ReadOnly _Disk As D88Disk
        Private ReadOnly _Index As Integer
        Private ReadOnly _SourcePath As String

        Public Sub New(disk As D88Disk, diskFormat As FloppyDiskFormat, index As Integer, sourcePath As String, canRewrite As Boolean)
            MyBase.New(Nothing, 512)

            _Disk = disk
            _Index = index
            _SourcePath = sourcePath
            _CanRewrite = canRewrite

            BuildSectorMap()
            InitDiskFormat(diskFormat)
        End Sub

        Public Overrides ReadOnly Property DiskIndex As Integer Implements IFloppyImage.DiskIndex
            Get
                Return _Index
            End Get
        End Property

        Public Overrides ReadOnly Property ImageType As FloppyImageType Implements IFloppyImage.ImageType
            Get
                Return IMAGE_TYPE
            End Get
        End Property

        Public Function ExportDisk() As Byte()
            Return _Disk.Export()
        End Function

        Public Overrides Function GetCRC32() As String Implements IFloppyImage.GetCRC32
            Using hasher As CRC32Hash = CRC32Hash.Create()
                Return CalculateHash(hasher)
            End Using
        End Function

        Public Overrides Function GetMD5Hash() As String Implements IFloppyImage.GetMD5Hash
            Using hasher As MD5 = MD5.Create()
                Return CalculateHash(hasher)
            End Using
        End Function

        Public Overrides Function GetSHA1Hash() As String Implements IFloppyImage.GetSHA1Hash
            Using hasher As SHA1 = SHA1.Create()
                Return CalculateHash(hasher)
            End Using
        End Function

        Public Overrides Function HasSupport(SupportFlag As FloppyImageSupportFlags) As Boolean Implements IFloppyImage.HasSupport
            Return SUPPORTED_FLAGS.Supports(SupportFlag)
        End Function

        Public Function RewritesContainer(filePath As String) As Boolean
            Return _CanRewrite AndAlso Not String.IsNullOrEmpty(_SourcePath) AndAlso
                String.Equals(filePath, _SourcePath, StringComparison.OrdinalIgnoreCase)
        End Function

        Public Overrides Function SaveToFile(filePath As String) As Boolean Implements IFloppyImage.SaveToFile
            If String.IsNullOrEmpty(filePath) Then
                Return False
            End If

            Try
                If RewritesContainer(filePath) Then
                    Dim original = IO.File.ReadAllBytes(_SourcePath)
                    Dim rewritten = D88File.ReplaceDisk(original, _Index, ExportDisk())
                    If rewritten Is Nothing Then
                        Return False
                    End If
                    IO.File.WriteAllBytes(filePath, rewritten)
                    Return True
                End If

                IO.File.WriteAllBytes(filePath, ExportDisk())
                Return True
            Catch ex As Exception
                DebugException(ex)
                Return False
            End Try
        End Function

        Private Sub BuildSectorMap()
            Dim maxCylinder = 0
            Dim maxHead = 0
            For Each track In _Disk.Tracks
                For Each sector In track.Sectors
                    If sector.Cylinder > maxCylinder Then
                        maxCylinder = sector.Cylinder
                    End If
                    If sector.Head > maxHead Then
                        maxHead = sector.Head
                    End If
                Next
            Next

            SetTracks(CUShort(maxCylinder + 1), CByte(maxHead + 1))

            For cylinder As Integer = 0 To maxCylinder
                For head As Integer = 0 To maxHead
                    Dim trackData = SetTrack(CUShort(cylinder), CByte(head))
                    trackData.Encoding = BitstreamTrackType.MFM
                    trackData.SectorSize = 512
                Next
            Next

            For Each track In _Disk.Tracks
                For Each sector In track.Sectors
                    If Not IsMappable(sector) Then
                        Continue For
                    End If

                    Dim trackData = GetTrack(sector.Cylinder, sector.Head)
                    If trackData IsNot Nothing Then
                        trackData.SectorSize = sector.Data.Length
                    End If

                    Dim existing = GetSector(sector.Cylinder, sector.Head, sector.R)
                    If existing Is Nothing Then
                        Dim data = sector.Data
                        Dim standard = sector.Data.Length = 512 AndAlso sector.Status = 0 AndAlso sector.Deleted = 0
                        If sector.Data.Length < 512 Then
                            data = New Byte(511) {}
                            Array.Copy(sector.Data, data, sector.Data.Length)
                            standard = False
                        End If
                        SetSector(sector.Cylinder, sector.Head, sector.R, New BitstreamSector(data, CUInt(data.Length), standard))
                    Else
                        existing.IsStandard = False
                    End If
                Next
            Next

            For cylinder As Integer = 0 To maxCylinder
                For head As Integer = 0 To maxHead
                    Dim trackData = GetTrack(CUShort(cylinder), CByte(head))
                    Dim first As Short = -1
                    Dim last As Short = -1
                    Dim count = 0
                    For id As Integer = 1 To SECTOR_COUNT
                        If GetSector(CUShort(cylinder), CByte(head), CByte(id)) IsNot Nothing Then
                            count += 1
                            If first < 0 Then
                                first = CShort(id)
                            End If
                            last = CShort(id)
                        End If
                    Next
                    trackData.FirstSectorId = first
                    trackData.LastSectorId = last
                    trackData.SectorCount = count
                Next
            Next
        End Sub

        Private Function CalculateHash(hashAlgorithm As HashAlgorithm) As String
            For Each track In _Disk.Tracks
                For Each sector In track.Sectors
                    If sector.Deleted <> D88Disk.DeletedMark AndAlso sector.Status = 0 AndAlso
                        sector.Data IsNot Nothing AndAlso sector.Data.Length > 0 Then
                        hashAlgorithm.TransformBlock(sector.Data, 0, sector.Data.Length, Nothing, 0)
                    End If
                Next
            Next
            hashAlgorithm.TransformFinalBlock(Array.Empty(Of Byte)(), 0, 0)
            Return HashBytesToString(hashAlgorithm.Hash)
        End Function

        Private Function IsMappable(sector As D88Sector) As Boolean
            If sector.Data Is Nothing OrElse sector.Data.Length = 0 OrElse sector.Data.Length > 512 Then
                Return False
            End If
            If sector.Deleted = D88Disk.DeletedMark Then
                Return False
            End If
            If sector.R < 1 OrElse sector.R > SECTOR_COUNT Then
                Return False
            End If
            Return True
        End Function
    End Class
End Namespace
