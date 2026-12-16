Imports System.Security.Cryptography
Imports DiskImageTool.Bitstream
Imports DiskImageTool.DiskImage

Namespace ImageFormats.EPL
    Public Class EPLFloppyImage
        Inherits MappedFloppyImage
        Implements IFloppyImage
        Implements IImageFieldSource

        Public Const IMAGE_TYPE As FloppyImageType = FloppyImageType.EPLImage
        Public Const SUPPORTED_FLAGS As FloppyImageSupportFlags = FloppyImageSupportFlags.WriteProtection

        Private ReadOnly _image As EPLImage

        Public Sub New(image As EPLImage, diskFormat As FloppyDiskFormat, bytesPerSector As UInteger)
            MyBase.New(Nothing, bytesPerSector)
            _image = image
            BuildSectorMap()
            InitDiskFormat(diskFormat)
        End Sub

        Public ReadOnly Property Image As EPLImage
            Get
                Return _image
            End Get
        End Property

        Public Overrides ReadOnly Property ImageType As FloppyImageType Implements IFloppyImage.ImageType
            Get
                Return IMAGE_TYPE
            End Get
        End Property

        Public Overrides ReadOnly Property IsWriteProtected As Boolean Implements IFloppyImage.IsWriteProtected
            Get
                Return _image.WriteProtection = "Y" OrElse _image.WriteProtection = "P"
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

        Public Sub SetImageField(isTrackField As Boolean, track As UShort, side As Byte, sector As UShort, fieldId As UShort, value As Object) Implements IImageFieldSource.SetImageField
        End Sub

        Private Sub BuildSectorMap()
            SetTracks(_image.TrackCount, _image.SideCount)

            For Each track In _image.Tracks
                If track.Cylinder >= _image.TrackCount OrElse track.Head >= _image.SideCount Then
                    Continue For
                End If

                Dim trackData = SetTrack(track.Cylinder, track.Head)
                trackData.SectorSize = track.NominalSectorSize
                trackData.Encoding = GetEncoding(track.Flags)
                trackData.FirstSectorId = track.FirstSectorId
                trackData.LastSectorId = track.LastSectorId
                trackData.SectorCount = track.Sectors.Count
                ProcessSectors(track)
            Next
        End Sub

        Private Function CalculateHash(hashAlgorithm As HashAlgorithm) As String
            For Each track In _image.Tracks
                For Each sector In track.Sectors
                    ' A length override is EPL's shortened copy of a sector. The physical
                    ' sector can still have a bad data CRC, which the other image formats omit.
                    If sector.Data Is Nothing OrElse sector.BadDataCrc OrElse sector.HasLengthOverride Then
                        Continue For
                    End If
                    hashAlgorithm.TransformBlock(sector.Data, 0, sector.Data.Length, Nothing, 0)
                Next
            Next
            hashAlgorithm.TransformFinalBlock(New Byte(0) {}, 0, 0)
            Return HashBytesToString(hashAlgorithm.Hash)
        End Function

        Private Shared Function GetEncoding(flags As Byte) As BitstreamTrackType
            If (flags And &H80) <> 0 Then
                Return BitstreamTrackType.FM
            End If
            Return BitstreamTrackType.MFM
        End Function

        Private Shared Function IsMappableSector(sector As EPLSector) As Boolean
            If sector.SectorId < 1 OrElse sector.SectorId > SECTOR_COUNT Then
                Return False
            End If
            If sector.Data Is Nothing OrElse sector.Data.Length <> 512 Then
                Return False
            End If
            If sector.FormatOnly OrElse sector.Deleted OrElse sector.NoAddressMark Then
                Return False
            End If
            Return True
        End Function

        Private Shared Function IsStandardSector(track As EPLTrack, sector As EPLSector) As Boolean
            If Not IsMappableSector(sector) Then
                Return False
            End If
            If sector.Status <> 0 OrElse sector.SizeCode <> 2 Then
                Return False
            End If
            Return sector.Cylinder = track.Cylinder AndAlso sector.Head = track.Head
        End Function

        Private Sub ProcessSectors(track As EPLTrack)
            For Each sector In track.Sectors
                If Not IsMappableSector(sector) Then
                    Continue For
                End If

                Dim existing = GetSector(track.Cylinder, track.Head, sector.SectorId)
                If existing IsNot Nothing Then
                    existing.IsStandard = False
                    Continue For
                End If

                Dim isStandard = IsStandardSector(track, sector)
                SetSector(track.Cylinder, track.Head, sector.SectorId, New BitstreamSector(sector.Data, CUInt(sector.Data.Length), isStandard))
            Next
        End Sub
    End Class
End Namespace
