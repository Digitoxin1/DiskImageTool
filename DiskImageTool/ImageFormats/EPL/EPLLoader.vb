Imports DiskImageTool.DiskImage.FloppyDiskFunctions

Namespace ImageFormats.EPL
    Module EPLLoader
        Public Function ImageLoad(data As Byte()) As EPLFloppyImage
            Dim image As New EPLImage()
            If Not image.Load(data) Then
                Return Nothing
            End If

            Dim diskFormat = GetImageFormat(image)
            If diskFormat = FloppyDiskFormat.FloppyUnknown Then
                Return Nothing
            End If

            Return New EPLFloppyImage(image, diskFormat, 512UI)
        End Function

        Public Function IsImage(data As Byte()) As Boolean
            If data Is Nothing OrElse data.Length < EPLConstants.HeaderSize Then
                Return False
            End If

            For index = 0 To EPLConstants.Magic.Length - 1
                If data(index) <> EPLConstants.Magic(index) Then
                    Return False
                End If
            Next

            Return True
        End Function

        Private Function GetImageFormat(image As EPLImage) As FloppyDiskFormat
            If image.TrackCount = 0 Then
                Return FloppyDiskFormat.FloppyUnknown
            End If

            Dim total As UInteger = 0
            For Each track In image.Tracks
                If track.Cylinder <> 0 OrElse track.Head <> 0 Then
                    Continue For
                End If

                For Each sector In track.Sectors
                    If sector.Data IsNot Nothing Then
                        total += CUInt(sector.Data.Length)
                    End If
                Next
            Next

            Dim sectorCount As UInteger = total \ 512UI

            If image.TrackCount >= 79 Then
                If sectorCount >= 36 Then
                    Return FloppyDiskFormat.Floppy2880
                End If
                If sectorCount >= 18 Then
                    Return FloppyDiskFormat.Floppy1440
                End If
                If sectorCount >= 15 Then
                    Return FloppyDiskFormat.Floppy1200
                End If
                Return FloppyDiskFormat.Floppy720
            End If

            If image.SideCount <= 1 Then
                If sectorCount < 9 Then
                    Return FloppyDiskFormat.Floppy160
                End If
                Return FloppyDiskFormat.Floppy180
            End If

            If sectorCount < 9 Then
                Return FloppyDiskFormat.Floppy320
            End If

            Return FloppyDiskFormat.Floppy360
        End Function
    End Module
End Namespace
