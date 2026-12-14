Imports DiskImageTool.DiskImage

Namespace ImageFormats.D88
    Public Class D88Disk
        Public Const HeaderSize As Integer = &H2B0
        ' Some writers only fill 160 track entries. Track data then starts at
        ' 0x2A0 and overlaps the unused tail of the 164-entry table.
        Public Const TrackDataMinOffset As Integer = &H2A0
        Public Const TrackTableCount As Integer = 164
        Public Const SectorHeaderSize As Integer = 16
        Public Const NameLength As Integer = 17
        Public Const ReservedLength As Integer = 9
        Public Const DeletedMark As Byte = &H10
        Private Const MaxSectorsPerTrack As Integer = 64

        Public Property Header As Byte()
        Public Property Tracks As List(Of D88Track)

        Public Shared Function Parse(slice As Byte()) As D88Disk
            If slice Is Nothing OrElse slice.Length < HeaderSize Then
                Return Nothing
            End If

            Dim disk As New D88Disk With {
                .Header = New Byte(HeaderSize - 1) {},
                .Tracks = New List(Of D88Track)
            }
            Array.Copy(slice, 0, disk.Header, 0, HeaderSize)

            Dim trackOffsets(TrackTableCount - 1) As Integer
            For i = 0 To TrackTableCount - 1
                Dim raw = BitConverter.ToInt32(slice, &H20 + (i * 4))
                trackOffsets(i) = If(raw > 0, raw, 0)
            Next

            Dim dataStart = HeaderSize
            For i = 0 To 159
                Dim candidate = trackOffsets(i)
                If candidate >= TrackDataMinOffset AndAlso candidate < dataStart Then
                    dataStart = candidate
                End If
            Next

            For i = 0 To TrackTableCount - 1
                Dim start = trackOffsets(i)
                If start < dataStart OrElse start >= slice.Length Then
                    Continue For
                End If

                Dim trackEnd = slice.Length
                For j = 0 To TrackTableCount - 1
                    Dim other = trackOffsets(j)
                    If other >= dataStart AndAlso other > start AndAlso other < trackEnd Then
                        trackEnd = other
                    End If
                Next

                Dim track = ReadTrack(slice, i, start, trackEnd)
                If track IsNot Nothing AndAlso track.Sectors.Count > 0 Then
                    disk.Tracks.Add(track)
                End If
            Next

            AssignCoordinates(disk)
            Return disk
        End Function

        Public Shared Function GetPCFormat(disk As D88Disk) As FloppyDiskFormat
            If disk Is Nothing OrElse disk.Tracks Is Nothing Then
                Return FloppyDiskFormat.FloppyUnknown
            End If

            Dim maxCylinder = -1
            Dim maxHead = 0
            Dim bytesOnFirstTrack = 0

            For Each track In disk.Tracks
                For Each sector In track.Sectors
                    If sector.Cylinder > maxCylinder Then
                        maxCylinder = sector.Cylinder
                    End If
                    If sector.Head > maxHead Then
                        maxHead = sector.Head
                    End If
                    If sector.Cylinder = 0 AndAlso sector.Head = 0 AndAlso sector.Deleted <> DeletedMark AndAlso
                        sector.Data IsNot Nothing AndAlso
                        (sector.Data.Length = 128 OrElse sector.Data.Length = 256 OrElse sector.Data.Length = 512) Then
                        bytesOnFirstTrack += sector.Data.Length
                    End If
                Next
            Next

            Dim sectorsOnFirstTrack = bytesOnFirstTrack \ 512

            If maxCylinder < 0 OrElse maxCylinder > 83 OrElse maxHead > 1 OrElse sectorsOnFirstTrack < 8 Then
                Return FloppyDiskFormat.FloppyUnknown
            End If

            Dim trackCount = maxCylinder + 1
            Dim sideCount = maxHead + 1

            If trackCount >= 70 Then
                If sideCount = 1 Then
                    Return FloppyDiskFormat.FloppyUnknown
                End If
                If sectorsOnFirstTrack >= 36 Then
                    Return FloppyDiskFormat.Floppy2880
                ElseIf sectorsOnFirstTrack >= 18 Then
                    Return FloppyDiskFormat.Floppy1440
                ElseIf sectorsOnFirstTrack >= 15 Then
                    Return FloppyDiskFormat.Floppy1200
                Else
                    Return FloppyDiskFormat.Floppy720
                End If
            End If

            If sideCount = 1 Then
                If sectorsOnFirstTrack < 9 Then
                    Return FloppyDiskFormat.Floppy160
                End If
                Return FloppyDiskFormat.Floppy180
            End If

            If sectorsOnFirstTrack < 9 Then
                Return FloppyDiskFormat.Floppy320
            End If
            Return FloppyDiskFormat.Floppy360
        End Function

        Public Function Export() As Byte()
            Dim header = New Byte(HeaderSize - 1) {}
            If Header IsNot Nothing AndAlso Header.Length >= HeaderSize Then
                Array.Copy(Header, header, HeaderSize)
            End If

            For i = 0 To TrackTableCount - 1
                Array.Copy(BitConverter.GetBytes(0UI), 0, header, &H20 + (i * 4), 4)
            Next

            Using trackBytes As New IO.MemoryStream()
                Dim byIndex As New Dictionary(Of Integer, D88Track)
                For Each track In Tracks
                    If track.TableIndex >= 0 AndAlso track.TableIndex < TrackTableCount AndAlso Not byIndex.ContainsKey(track.TableIndex) Then
                        byIndex.Add(track.TableIndex, track)
                    End If
                Next

                For i = 0 To TrackTableCount - 1
                    Dim track As D88Track = Nothing
                    If Not byIndex.TryGetValue(i, track) OrElse track.Sectors.Count = 0 Then
                        Continue For
                    End If

                    Dim offset = HeaderSize + CInt(trackBytes.Position)
                    Array.Copy(BitConverter.GetBytes(CUInt(offset)), 0, header, &H20 + (i * 4), 4)

                    Dim count = CUShort(Math.Min(track.Sectors.Count, MaxSectorsPerTrack))
                    For Each sector In track.Sectors
                        Dim data = If(sector.Data, Array.Empty(Of Byte)())
                        Dim reserved = If(sector.Reserved, New Byte(4) {})
                        If reserved.Length < 5 Then
                            Dim padded(4) As Byte
                            Array.Copy(reserved, padded, reserved.Length)
                            reserved = padded
                        End If

                        trackBytes.WriteByte(sector.C)
                        trackBytes.WriteByte(sector.H)
                        trackBytes.WriteByte(sector.R)
                        trackBytes.WriteByte(sector.N)
                        trackBytes.Write(BitConverter.GetBytes(count), 0, 2)
                        trackBytes.WriteByte(sector.Density)
                        trackBytes.WriteByte(sector.Deleted)
                        trackBytes.WriteByte(sector.Status)
                        trackBytes.Write(reserved, 0, 5)
                        trackBytes.Write(BitConverter.GetBytes(CUShort(data.Length)), 0, 2)
                        If data.Length > 0 Then
                            trackBytes.Write(data, 0, data.Length)
                        End If
                    Next
                Next

                Dim size = HeaderSize + CInt(trackBytes.Length)
                Array.Copy(BitConverter.GetBytes(CUInt(size)), 0, header, &H1C, 4)

                Dim result(size - 1) As Byte
                Array.Copy(header, 0, result, 0, HeaderSize)
                If trackBytes.Length > 0 Then
                    trackBytes.Position = 0
                    trackBytes.Read(result, HeaderSize, CInt(trackBytes.Length))
                End If
                Return result
            End Using
        End Function

        Private Shared Function ReadTrack(slice As Byte(), tableIndex As Integer, start As Integer, trackEnd As Integer) As D88Track
            If start + SectorHeaderSize > trackEnd Then
                Return Nothing
            End If

            Dim sectorCount = BitConverter.ToUInt16(slice, start + 4)
            If sectorCount = 0 OrElse sectorCount > MaxSectorsPerTrack Then
                Return Nothing
            End If

            Dim track As New D88Track(tableIndex)
            Dim pos = start
            For n = 1 To sectorCount
                If pos + SectorHeaderSize > trackEnd Then
                    Exit For
                End If

                Dim dataSize = BitConverter.ToUInt16(slice, pos + 14)
                If pos + SectorHeaderSize + dataSize > trackEnd Then
                    Exit For
                End If

                Dim reserved(4) As Byte
                Array.Copy(slice, pos + 9, reserved, 0, 5)

                Dim data As Byte() = Nothing
                If dataSize > 0 Then
                    data = New Byte(dataSize - 1) {}
                    Array.Copy(slice, pos + SectorHeaderSize, data, 0, dataSize)
                End If

                track.Sectors.Add(New D88Sector With {
                    .C = slice(pos),
                    .H = slice(pos + 1),
                    .R = slice(pos + 2),
                    .N = slice(pos + 3),
                    .Density = slice(pos + 6),
                    .Deleted = slice(pos + 7),
                    .Status = slice(pos + 8),
                    .Reserved = reserved,
                    .Data = data
                })

                pos += SectorHeaderSize + dataSize
            Next

            Return track
        End Function

        Private Shared Sub AssignCoordinates(disk As D88Disk)
            Dim maxHead = 0
            Dim anyOdd = False
            For Each track In disk.Tracks
                If (track.TableIndex Mod 2) = 1 AndAlso track.Sectors.Count > 0 Then
                    anyOdd = True
                End If
                For Each sector In track.Sectors
                    If sector.H > maxHead Then
                        maxHead = sector.H
                    End If
                Next
            Next

            Dim headInIndex = False
            If maxHead = 0 AndAlso anyOdd Then
                headInIndex = True
                For Each track In disk.Tracks
                    Dim expected = CByte(track.TableIndex \ 2)
                    For Each sector In track.Sectors
                        If sector.C <> expected Then
                            headInIndex = False
                            Exit For
                        End If
                    Next
                    If Not headInIndex Then
                        Exit For
                    End If
                Next
            End If

            For Each track In disk.Tracks
                For Each sector In track.Sectors
                    If headInIndex Then
                        sector.Cylinder = CByte(track.TableIndex \ 2)
                        sector.Head = CByte(track.TableIndex Mod 2)
                    Else
                        sector.Cylinder = sector.C
                        sector.Head = sector.H
                    End If
                Next
            Next
        End Sub
    End Class
End Namespace
