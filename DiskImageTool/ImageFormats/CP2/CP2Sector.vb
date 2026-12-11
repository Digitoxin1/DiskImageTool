Namespace ImageFormats.CP2
    Public Class CP2Sector
        Private ReadOnly _header As CP2SectorHeader
        Private _data As Byte()
        Private _fileOffset As Integer

        Public Sub New(header As CP2SectorHeader)
            _header = header
            _fileOffset = -1
        End Sub

        Public ReadOnly Property Data As Byte()
            Get
                Return _data
            End Get
        End Property

        Public ReadOnly Property FileOffset As Integer
            Get
                Return _fileOffset
            End Get
        End Property

        Public ReadOnly Property Header As CP2SectorHeader
            Get
                Return _header
            End Get
        End Property

        Public Sub SetData(data As Byte(), fileOffset As Integer)
            _data = data
            _fileOffset = fileOffset
        End Sub
    End Class
End Namespace
