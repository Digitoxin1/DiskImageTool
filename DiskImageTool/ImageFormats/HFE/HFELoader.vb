Imports DiskImageTool.DiskImage.FloppyDiskFunctions

Namespace ImageFormats.HFE
    Module HFELoader
        Public Function ImageLoad(Data() As Byte) As HFEFloppyImage
            Dim Image As HFEFloppyImage = Nothing

            Dim HFEImage As New HFEImage
            Dim Result = HFEImage.Load(Data)
            If Result Then
                Dim BytesPerSector As UInteger = Bitstream.GetBytesPerSector(HFEImage)
                Dim DiskFormat As FloppyDiskFormat = Bitstream.BitstreamGetImageFormat(HFEImage, BytesPerSector)
                If DiskFormat <> FloppyDiskFormat.FloppyUnknown Then
                    Image = New HFEFloppyImage(HFEImage, DiskFormat, BytesPerSector)
                End If
            End If

            Return Image
        End Function

        Public Function IsImage(data As Byte()) As Boolean
            Return CheckSignature(HFEImage.FILE_SIGNATURE_V1, data) OrElse CheckSignature(HFEImage.FILE_SIGNATURE_V3, data)
        End Function
    End Module
End Namespace

