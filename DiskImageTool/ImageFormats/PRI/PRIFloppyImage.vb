Imports System.Security.Cryptography
Imports DiskImageTool.Bitstream
Imports DiskImageTool.DiskImage

Namespace ImageFormats.PRI
    Public Class PRIFloppyImage
        Inherits MappedFloppyImage
        Implements IFloppyImage
        Implements IImageFieldSource

        Public Const IMAGE_TYPE As FloppyImageType = FloppyImageType.PRIImage
        Public Const SUPPORTED_FLAGS As FloppyImageSupportFlags = FloppyImageSupportFlags.WeakBits

        Private Enum PRIImageField As UShort
            Comment = 1
        End Enum

        Private ReadOnly _Image As PRIImage

        Public Sub New(Image As PRIImage, DiskFormat As FloppyDiskFormat, BytesPerSector As UInteger)
            MyBase.New(Image, BytesPerSector)

            _Image = Image

            InitDiskFormat(DiskFormat)
        End Sub

        Public Overrides ReadOnly Property HasWeakBits As Boolean Implements IFloppyImage.HasWeakBits
            Get
                Return _Image.HasWeakBits
            End Get
        End Property

        Public ReadOnly Property Image As PRIImage
            Get
                Return _Image
            End Get
        End Property

        Public Overrides ReadOnly Property ImageType As FloppyImageType Implements IFloppyImage.ImageType
            Get
                Return IMAGE_TYPE
            End Get
        End Property

        Public Overrides Function GetCRC32() As String Implements IFloppyImage.GetCRC32
            Using Hasher As CRC32Hash = CRC32Hash.Create()
                Return BitstreamCalculateHash(_Image, Hasher)
            End Using
        End Function

        Public Overrides Function GetMD5Hash() As String Implements IFloppyImage.GetMD5Hash
            Using Hasher As MD5 = MD5.Create()
                Return BitstreamCalculateHash(_Image, Hasher)
            End Using
        End Function

        Public Overrides Function GetSHA1Hash() As String Implements IFloppyImage.GetSHA1Hash
            Using Hasher As SHA1 = SHA1.Create()
                Return BitstreamCalculateHash(_Image, Hasher)
            End Using
        End Function

        Public Overrides Function HasSupport(SupportFlag As FloppyImageSupportFlags) As Boolean Implements IFloppyImage.HasSupport
            Return SUPPORTED_FLAGS.Supports(SupportFlag)
        End Function

        Public Overrides Function SetTrackSurfaceData(Track As UShort, Side As Byte, SurfaceData As BitArray) As Boolean
            Dim BitstreamTrack = _Image.GetTrack(CByte(Track * _Image.TrackStep), Side)
            If BitstreamTrack Is Nothing Then
                Return False
            End If

            If SurfaceData Is Nothing Then
                BitstreamTrack.SurfaceData = Nothing
            Else
                BitstreamTrack.SurfaceData = CType(SurfaceData.Clone(), BitArray)
            End If

            _Image.SetHasWeakBits(AnyTrackHasWeakBits())
            Return True
        End Function

        Public Sub SetImageField(IsTrackField As Boolean, Track As UShort, Side As Byte, Sector As UShort, FieldId As UShort, Value As Object) Implements IImageFieldSource.SetImageField
            If Not IsTrackField AndAlso CType(FieldId, PRIImageField) = PRIImageField.Comment AndAlso TypeOf Value Is String Then
                _Image.Comment = CStr(Value)
            End If
        End Sub

        Private Function AnyTrackHasWeakBits() As Boolean
            For Track = 0 To _Image.TrackCount - 1
                For Side = 0 To _Image.SideCount - 1
                    Dim BitstreamTrack = _Image.GetTrack(CByte(Track), CByte(Side))
                    If BitstreamTrack IsNot Nothing AndAlso HasSetSurfaceBit(BitstreamTrack.SurfaceData) Then
                        Return True
                    End If
                Next
            Next

            Return False
        End Function

        Private Shared Function HasSetSurfaceBit(Surface As BitArray) As Boolean
            If Surface Is Nothing Then
                Return False
            End If

            For i = 0 To Surface.Length - 1
                If Surface(i) Then
                    Return True
                End If
            Next

            Return False
        End Function

        Public Function UpdateProperties(Comment As String) As Boolean
            Dim OriginalComment = If(_Image.Comment, "")
            Dim NewComment = If(Comment, "")
            If String.Equals(OriginalComment, NewComment, StringComparison.Ordinal) Then
                Return False
            End If

            Return History.CommitImageFields({New ImageFieldChange(False, 0, 0, 0, PRIImageField.Comment, OriginalComment, NewComment)})
        End Function
    End Class
End Namespace
