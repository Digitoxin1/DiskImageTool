Namespace ImageFormats.D88
    Public Class D88Sector
        Public Property C As Byte
        Public Property H As Byte
        Public Property R As Byte
        Public Property N As Byte
        Public Property Density As Byte
        Public Property Deleted As Byte
        Public Property Status As Byte
        Public Property Reserved As Byte()
        Public Property Data As Byte()

        ''' <summary>Cylinder used for the PC sector map. May differ from <see cref="C"/> when the head is stored only in the track table.</summary>
        Public Property Cylinder As Byte

        ''' <summary>Head used for the PC sector map. May differ from <see cref="H"/> when the head is stored only in the track table.</summary>
        Public Property Head As Byte
    End Class
End Namespace
