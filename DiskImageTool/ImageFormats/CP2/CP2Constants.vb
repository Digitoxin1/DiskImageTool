Namespace ImageFormats.CP2
    Public NotInheritable Class CP2Constants
        Public Const Magic As String = "SOFTWARE PIRATES"
        Public Const MagicLength As Integer = 16
        Public Const VersionLength As Integer = 14
        Public Const HeaderSize As Integer = 30
        Public Const TrackHeaderSize As Integer = 387
        Public Const MaxSectors As Integer = 24
        Public Const SDataBias As Integer = &H16AD

        Private Sub New()
        End Sub
    End Class
End Namespace
