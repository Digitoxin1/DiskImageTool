Namespace ImageFormats.EPL
    Public Class EPLTrack
        Private ReadOnly _chrnBlock As Byte()
        Private ReadOnly _rawHeader As Byte()
        Private ReadOnly _sectors As List(Of EPLSector)
        Private ReadOnly _statusBlock As Byte()

        Public Sub New(rawHeader As Byte(), statusBlock As Byte(), chrnBlock As Byte())
            _rawHeader = rawHeader
            _statusBlock = statusBlock
            _chrnBlock = chrnBlock
            _sectors = New List(Of EPLSector)
            FirstSectorId = -1
            LastSectorId = -1
        End Sub

        Public ReadOnly Property ChrnBlock As Byte()
            Get
                Return _chrnBlock
            End Get
        End Property

        Public ReadOnly Property Cylinder As Byte
            Get
                Return _rawHeader(9)
            End Get
        End Property

        Public Property FirstSectorId As Short

        Public ReadOnly Property Flags As Byte
            Get
                Return _rawHeader(14)
            End Get
        End Property

        Public ReadOnly Property Gap As Byte
            Get
                Return _rawHeader(12)
            End Get
        End Property

        Public ReadOnly Property Head As Byte
            Get
                Return _rawHeader(10)
            End Get
        End Property

        Public ReadOnly Property HeaderLength As Integer
            Get
                Return CInt(_rawHeader(6)) Or (CInt(_rawHeader(7)) << 8)
            End Get
        End Property

        Public Property LastSectorId As Short

        Public ReadOnly Property Media As Byte
            Get
                Return _rawHeader(15)
            End Get
        End Property

        Public ReadOnly Property MediaText As String
            Get
                If Media >= 32 AndAlso Media < 127 Then
                    Return Chr(Media)
                End If
                Return Media.ToString("X2")
            End Get
        End Property

        Public ReadOnly Property NominalSectorSize As Integer
            Get
                Dim sizeCode = _rawHeader(13)
                If sizeCode > 6 Then
                    Return 0
                End If
                Return 128 << CInt(sizeCode)
            End Get
        End Property

        Public ReadOnly Property PayloadLength As Integer
            Get
                Return CInt(_rawHeader(4)) Or (CInt(_rawHeader(5)) << 8)
            End Get
        End Property

        Public ReadOnly Property RawHeader As Byte()
            Get
                Return _rawHeader
            End Get
        End Property

        Public ReadOnly Property SectorCount As Byte
            Get
                Return _rawHeader(11)
            End Get
        End Property

        Public ReadOnly Property Sectors As List(Of EPLSector)
            Get
                Return _sectors
            End Get
        End Property

        Public ReadOnly Property SizeCode As Byte
            Get
                Return _rawHeader(13)
            End Get
        End Property

        Public ReadOnly Property StatusBlock As Byte()
            Get
                Return _statusBlock
            End Get
        End Property

        Public Sub AddSector(sector As EPLSector)
            _sectors.Add(sector)

            Dim sectorId As Short = sector.SectorId
            If FirstSectorId = -1 OrElse sectorId < FirstSectorId Then
                FirstSectorId = sectorId
            End If
            If sectorId > LastSectorId Then
                LastSectorId = sectorId
            End If
        End Sub
    End Class
End Namespace
