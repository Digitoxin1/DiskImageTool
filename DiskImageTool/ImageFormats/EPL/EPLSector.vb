Namespace ImageFormats.EPL
    Public Class EPLSector
        Private ReadOnly _data As Byte()

        Public Sub New(cylinder As Byte, head As Byte, sectorId As Byte, sizeCode As Byte, status As Byte, data As Byte())
            Me.Cylinder = cylinder
            Me.Head = head
            Me.SectorId = sectorId
            Me.SizeCode = sizeCode
            Me.Status = status
            _data = data
        End Sub

        Public ReadOnly Property Cylinder As Byte
        Public ReadOnly Property Data As Byte()
            Get
                Return _data
            End Get
        End Property
        Public ReadOnly Property Head As Byte
        Public ReadOnly Property SectorId As Byte
        Public ReadOnly Property SizeCode As Byte
        Public ReadOnly Property Status As Byte

        Public ReadOnly Property BadDataCrc As Boolean
            Get
                Return (Status And &H2) <> 0
            End Get
        End Property

        Public ReadOnly Property BadIdCrc As Boolean
            Get
                Return (Status And &H8) <> 0
            End Get
        End Property

        Public ReadOnly Property Deleted As Boolean
            Get
                Return (Status And &H1) <> 0
            End Get
        End Property

        Public ReadOnly Property FormatOnly As Boolean
            Get
                Return (Status And &H4) <> 0
            End Get
        End Property

        Public ReadOnly Property HasLengthOverride As Boolean
            Get
                Return (Status And &HE0) <> 0
            End Get
        End Property

        Public ReadOnly Property NoAddressMark As Boolean
            Get
                Return (Status And &H10) <> 0
            End Get
        End Property

        Public ReadOnly Property NominalLength As Integer
            Get
                If SizeCode > 6 Then
                    Return 0
                End If
                Return 128 << CInt(SizeCode)
            End Get
        End Property

        Public ReadOnly Property StoredLength As Integer
            Get
                If _data Is Nothing Then
                    Return 0
                End If
                Return _data.Length
            End Get
        End Property
    End Class
End Namespace
