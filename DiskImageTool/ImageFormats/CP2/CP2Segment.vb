Namespace ImageFormats.CP2
    Public Class CP2Segment
        Private ReadOnly _tracks As List(Of CP2Track)

        Public Sub New(isPhantom As Boolean)
            Me.IsPhantom = isPhantom
            _tracks = New List(Of CP2Track)
        End Sub

        Public ReadOnly Property IsPhantom As Boolean

        Public ReadOnly Property Tracks As List(Of CP2Track)
            Get
                Return _tracks
            End Get
        End Property
    End Class
End Namespace
