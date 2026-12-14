Namespace ImageFormats.D88
    Public Module D88Loader
        Public Function ImageLoad(data As Byte(), diskIndex As Integer, Optional sourcePath As String = "", Optional canRewrite As Boolean = False) As D88FloppyImage
            Dim slice = D88File.ExtractSlice(data, diskIndex)
            Dim parsed = D88Disk.Parse(slice)
            Dim format = D88Disk.GetPCFormat(parsed)
            If parsed Is Nothing OrElse format = DiskImage.FloppyDiskFormat.FloppyUnknown Then
                Return Nothing
            End If

            Return New D88FloppyImage(parsed, format, diskIndex, sourcePath, canRewrite)
        End Function
    End Module
End Namespace
