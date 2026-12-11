Namespace ImageFormats.CP2
    Public Class CP2SectorHeader
        Public Const Length As Integer = 16

        Private ReadOnly _header As Byte()

        Public Sub New(imagebuf As Byte(), offset As Integer)
            _header = New Byte(Length - 1) {}
            If imagebuf Is Nothing OrElse offset < 0 OrElse offset + Length > imagebuf.Length Then
                Return
            End If
            Array.Copy(imagebuf, offset, _header, 0, Length)
        End Sub

        Public ReadOnly Property Cylinder As Byte
            Get
                Return _header(4)
            End Get
        End Property

        Public ReadOnly Property DataCrcError As Boolean
            Get
                Return (ST1 And &H20) <> 0 AndAlso (ST2 And &H20) <> 0
            End Get
        End Property

        Public ReadOnly Property DeletedDam As Boolean
            Get
                Return (ST2 And &H40) <> 0
            End Get
        End Property

        Public ReadOnly Property Head As Byte
            Get
                Return _header(5)
            End Get
        End Property

        Public ReadOnly Property IdCrcError As Boolean
            Get
                Return (ST1 And &H20) <> 0 AndAlso (ST2 And &H20) = 0
            End Get
        End Property

        Public ReadOnly Property MissingDam As Boolean
            Get
                Return (ST2 And &H1) <> 0
            End Get
        End Property

        Public ReadOnly Property RawDataOffset As UShort
            Get
                Return CUShort(CInt(_header(8)) Or (CInt(_header(9)) << 8))
            End Get
        End Property

        Public ReadOnly Property ReadResult As Byte
            Get
                Return _header(0)
            End Get
        End Property

        Public ReadOnly Property SectorId As Byte
            Get
                Return _header(6)
            End Get
        End Property

        Public ReadOnly Property SizeBytes As Integer
            Get
                If SizeCode > 7 Then
                    Return 0
                End If
                Return 128 << SizeCode
            End Get
        End Property

        Public ReadOnly Property SizeCode As Byte
            Get
                Return _header(7)
            End Get
        End Property

        Public ReadOnly Property ST0 As Byte
            Get
                Return _header(1)
            End Get
        End Property

        Public ReadOnly Property ST1 As Byte
            Get
                Return _header(2)
            End Get
        End Property

        Public ReadOnly Property ST2 As Byte
            Get
                Return _header(3)
            End Get
        End Property

        Public Function HasStoredData() As Boolean
            If (ST1 And &H96) <> 0 Then
                Return False
            End If
            If _header(10) <> 0 OrElse _header(11) <> 0 Then
                Return False
            End If
            If (_header(14) And &H7F) <> 0 Then
                Return False
            End If
            If (_header(14) And &H32) <> 0 Then
                Return False
            End If
            If _header(15) <> 0 Then
                Return False
            End If
            If SizeCode < 1 OrElse SizeCode > 5 Then
                Return False
            End If
            If MissingDam Then
                Return False
            End If
            If RawDataOffset < CP2Constants.SDataBias Then
                Return False
            End If
            Return True
        End Function
    End Class
End Namespace
