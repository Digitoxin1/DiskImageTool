Namespace ImageFormats.EPL
    Public NotInheritable Class EPLConstants
        Public Const HeaderSize As Integer = 80
        Public Const Escape As Byte = &HF1
        Public Const TrackRecordType As Byte = &H31
        Public Const TerminalRecordType As Byte = &H30
        Public Const LabelSize As Integer = 512
        Public Const LabelLineCount As Integer = 9
        Public Const LabelLineLength As Integer = 36
        Public Const MaxDecodedSize As Integer = 16 * 1024 * 1024
        Public Const FixedHeaderSize As Integer = 16
        Public Const MaxSideCount As Integer = 16

        Public Const VolumeOffset As Integer = &H7
        Public Const VolumeLength As Integer = 3
        Public Const TotalVolumesOffset As Integer = &HA
        Public Const TotalVolumesLength As Integer = 3
        Public Const FamilyOffset As Integer = &HE
        Public Const FamilyLength As Integer = 4
        Public Const PtfOffset As Integer = &H13
        Public Const PtfLength As Integer = 8
        Public Const TypeOffset As Integer = &H1C
        Public Const TypeLength As Integer = 1
        Public Const PmrOffset As Integer = &H1E
        Public Const PmrLength As Integer = 15
        Public Const WriteProtectOffset As Integer = &H3A
        Public Const WriteProtectLength As Integer = 1
        Public Const VersionOffset As Integer = &H41
        Public Const VersionLength As Integer = 14

        Public Shared ReadOnly Magic As Byte() = {&H5C, &H5C, &H7A, &HC5, &HD4, &HE3}

        Private Sub New()
        End Sub
    End Class
End Namespace
