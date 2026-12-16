Imports System.Security.Cryptography
Imports DiskImageTool.Bitstream
Imports DiskImageTool.DiskImage

Namespace ImageFormats.CP2
    Public Class CP2FloppyImage
        Inherits MappedFloppyImage
        Implements IFloppyImage
        Implements IImageFieldSource

        Public Const IMAGE_TYPE As FloppyImageType = FloppyImageType.CP2Image
        Public Const SUPPORTED_FLAGS As FloppyImageSupportFlags = FloppyImageSupportFlags.None

        Private ReadOnly _image As CP2Image

        Public Sub New(image As CP2Image, diskFormat As FloppyDiskFormat, bytesPerSector As UInteger)
            MyBase.New(Nothing, bytesPerSector)
            _image = image
            BuildSectorMap()
            InitDiskFormat(diskFormat)
        End Sub

        Public ReadOnly Property Image As CP2Image
            Get
                Return _image
            End Get
        End Property

        Public Overrides ReadOnly Property ImageType As FloppyImageType Implements IFloppyImage.ImageType
            Get
                Return IMAGE_TYPE
            End Get
        End Property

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

        Public Overrides Function SaveToFile(filePath As String) As Boolean Implements IFloppyImage.SaveToFile
            Return _image.Export(filePath)
        End Function

        Public Sub SetImageField(IsTrackField As Boolean, Track As UShort, Side As Byte, Sector As UShort, FieldId As UShort, Value As Object) Implements IImageFieldSource.SetImageField
        End Sub

        Private Sub BuildSectorMap()
            SetTracks(_image.TrackCount, _image.SideCount)

            For Each track In _image.Tracks
                If Not track.UseInDisk Then
                    Continue For
                End If
                If track.Cylinder >= _image.TrackCount OrElse track.Head >= _image.SideCount Then
                    Continue For
                End If

                Dim trackData = SetTrack(track.Cylinder, track.Head)
                If track.Sectors.Count > 0 Then
                    trackData.SectorSize = track.Sectors(0).Header.SizeBytes
                End If
                trackData.Encoding = BitstreamTrackType.MFM
                trackData.FirstSectorId = track.FirstSectorId
                trackData.LastSectorId = track.LastSectorId
                trackData.SectorCount = track.Sectors.Count

                If trackData.FirstSectorId = 1 AndAlso trackData.LastSectorId = 4 AndAlso trackData.SectorSize = 1024 Then
                    ProcessSectors1024(track)
                Else
                    ProcessSectors(track)
                End If
            Next
        End Sub

        Private Function CalculateHash(hashAlgorithm As HashAlgorithm) As String
            For Each track In _image.Tracks
                For Each sector In track.Sectors
                    If sector.Data Is Nothing Then
                        Continue For
                    End If
                    If sector.Header.IdCrcError OrElse sector.Header.DataCrcError Then
                        Continue For
                    End If
                    hashAlgorithm.TransformBlock(sector.Data, 0, sector.Data.Length, Nothing, 0)
                Next
            Next
            hashAlgorithm.TransformFinalBlock(New Byte(0) {}, 0, 0)
            Return HashBytesToString(hashAlgorithm.Hash)
        End Function

        Private Function IsMappableSector(track As CP2Track, sector As CP2Sector, maxSectors As Byte) As Boolean
            If sector.Header.SectorId < 1 OrElse sector.Header.SectorId > maxSectors Then
                Return False
            End If
            If sector.Data Is Nothing Then
                Return False
            End If
            If sector.Header.DeletedDam OrElse sector.Header.MissingDam Then
                Return False
            End If
            If sector.Header.Cylinder <> track.Cylinder OrElse sector.Header.Head <> track.Head Then
                Return False
            End If
            Return True
        End Function

        Private Function IsStandardSector(track As CP2Track, sector As CP2Sector, maxSectors As Byte) As Boolean
            If Not IsMappableSector(track, sector, maxSectors) Then
                Return False
            End If
            Return Not sector.Header.IdCrcError AndAlso Not sector.Header.DataCrcError
        End Function

        Private Sub ProcessSectors(track As CP2Track)
            For Each sector In track.Sectors
                If Not IsMappableSector(track, sector, SECTOR_COUNT) Then
                    Continue For
                End If

                Dim isStandard = IsStandardSector(track, sector, SECTOR_COUNT)
                Dim existing = GetSector(track.Cylinder, track.Head, sector.Header.SectorId)
                If existing IsNot Nothing Then
                    existing.IsStandard = False
                    Continue For
                End If

                Dim sectorSize = sector.Data.Length
                If sectorSize > 0 AndAlso sectorSize < 512 Then
                    Dim buffer(511) As Byte
                    Array.Copy(sector.Data, 0, buffer, 0, sectorSize)
                    SetSector(track.Cylinder, track.Head, sector.Header.SectorId, New BitstreamSector(buffer, buffer.Length, False))
                ElseIf sectorSize = 512 Then
                    SetSector(track.Cylinder, track.Head, sector.Header.SectorId, New BitstreamSector(sector.Data, sector.Data.Length, isStandard))
                End If
            Next
        End Sub

        Private Sub ProcessSectors1024(track As CP2Track)
            For Each sector In track.Sectors
                If Not IsMappableSector(track, sector, 4) OrElse sector.Data.Length <> 1024 Then
                    Continue For
                End If

                For half = 0 To 1
                    Dim newSectorId = (sector.Header.SectorId - 1) * 2 + 1 + half
                    Dim existing = GetSector(track.Cylinder, track.Head, newSectorId)
                    If existing IsNot Nothing Then
                        existing.IsStandard = False
                        Continue For
                    End If

                    Dim buffer(511) As Byte
                    Array.Copy(sector.Data, buffer.Length * half, buffer, 0, buffer.Length)
                    Dim bitstreamSector As New BitstreamSector(buffer, buffer.Length, False) With {
                        .IsTranslated = True
                    }
                    SetSector(track.Cylinder, track.Head, CByte(newSectorId), bitstreamSector)
                Next
            Next
        End Sub
    End Class
End Namespace
