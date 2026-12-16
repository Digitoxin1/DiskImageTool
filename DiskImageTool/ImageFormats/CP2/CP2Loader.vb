Imports DiskImageTool.DiskImage.FloppyDiskFunctions

Namespace ImageFormats.CP2
    Module CP2Loader
        Public Function ImageLoad(data As Byte()) As CP2FloppyImage
            Dim image As CP2FloppyImage = Nothing
            Dim cp2 As New CP2Image()

            If Not cp2.Load(data) Then
                Return Nothing
            End If

            Dim diskFormat = GetImageFormat(cp2)
            If diskFormat = FloppyDiskFormat.FloppyUnknown Then
                Return Nothing
            End If

            image = New CP2FloppyImage(cp2, diskFormat, GetBytesPerSector(cp2))
            Return image
        End Function

        Public Function IsImage(data As Byte()) As Boolean
            Return CheckSignature(CP2Constants.Magic, data)
        End Function

        Private Function GetBytesPerSector(cp2 As CP2Image) As UInteger
            For Each track In cp2.Tracks
                If Not track.UseInDisk OrElse track.Cylinder <> 0 OrElse track.Head <> 0 Then
                    Continue For
                End If

                For Each sector In track.Sectors
                    If sector.Header.SectorId = 1 AndAlso sector.Data IsNot Nothing AndAlso sector.Data.Length > 0 Then
                        Return CUInt(sector.Data.Length)
                    End If
                Next
            Next

            Return 512UI
        End Function

        Private Function GetImageFormat(cp2 As CP2Image) As FloppyDiskFormat
            If cp2.TrackCount = 0 Then
                Return FloppyDiskFormat.FloppyUnknown
            End If

            Dim total As UInteger = 0
            For Each track In cp2.Tracks
                If Not track.UseInDisk OrElse track.Cylinder <> 0 OrElse track.Head <> 0 Then
                    Continue For
                End If

                For Each sector In track.Sectors
                    If sector.Data IsNot Nothing Then
                        total += CUInt(sector.Data.Length)
                    End If
                Next
            Next

            Dim sectorCount As UInteger = total \ 512UI

            If cp2.TrackCount >= 79 Then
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

            If cp2.SideCount <= 1 Then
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
