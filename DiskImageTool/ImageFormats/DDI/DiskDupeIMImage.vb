Imports DiskImageTool.DiskImage

Namespace ImageFormats.DDI
    Public NotInheritable Class DiskDupeIMImage
        Inherits BasicSectorImage

        Public Shadows Const IMAGE_TYPE As FloppyImageType = FloppyImageType.DiskDupeIM
        Private Const CrcTable As Integer = &H42A
        Private Const HeaderChecksum As Integer = &H76E
        Private Const TableChecksum As Integer = &H56C
        Private Const TrackTable As Integer = &H64
        Private Shared ReadOnly Remainders As Integer() = BuildRemainders()
        Private Shared ReadOnly SectorsPerTrack As Integer() = {9, 9, 15, 9, 18, 36, 8}

        Private Sub New(raw As Byte(), data As Byte(), trackSize As Integer, omitted As List(Of Integer), sequential As Boolean)
            MyBase.New(raw)

            Header = New Byte(trackSize - 1) {}

            Array.Copy(data, Header, trackSize)

            TrackCount = CUShort(raw.Length \ trackSize \ 2)

            OmittedTracks = omitted.AsReadOnly()

            Me.Sequential = sequential
        End Sub

        Public ReadOnly Property Header As Byte()
        Public Overrides ReadOnly Property ImageType As FloppyImageType = IMAGE_TYPE
        Public ReadOnly Property OmittedTracks As IReadOnlyList(Of Integer)
        Public ReadOnly Property Sequential As Boolean
        Public Overrides ReadOnly Property SideCount As Byte = 2
        Public Overrides ReadOnly Property TrackCount As UShort

        Public Shared Function IsImage(data As Byte()) As Boolean
            Return data IsNot Nothing AndAlso
                data.Length >= 4 AndAlso
                (data(0) = &H49 OrElse data(0) = &H4A) AndAlso
                data(1) = &H4D AndAlso
                data(2) = 0
        End Function

        Public Shared Function Load(data As Byte()) As DiskDupeIMImage
            If Not IsImage(data) OrElse data.Length < &H770 Then
                Return Nothing
            End If

            Dim version = CInt(data(3))
            Dim diskType = CInt(data(10))

            If version > 3 OrElse diskType >= SectorsPerTrack.Length Then
                Return Nothing
            End If

            Dim trackSize = SectorsPerTrack(diskType) * 512
            If data.Length Mod trackSize <> 0 Then
                Return Nothing
            End If

            Dim slots = data.Length \ trackSize - 1
            Dim tracks = If(diskType <= 1 OrElse diskType = 6, 80, 160)
            Dim legacy = data(0) = &H4A

            If Not legacy Then
                If version >= 2 AndAlso Crc16(data, 0, HeaderChecksum) <> BitConverter.ToUInt16(data, HeaderChecksum) Then
                    Return Nothing
                End If
                If version >= 1 AndAlso Crc16(data, CrcTable, If(version = 3, 320, 322)) <> BitConverter.ToUInt16(data, TableChecksum) Then
                    Return Nothing
                End If
            End If

            ' Early IM writers sometimes left the slot numbers unset.
            Dim sequential = legacy OrElse (version = 0 AndAlso data(TrackTable + 5) <> 0 AndAlso BitConverter.ToUInt32(data, TrackTable + 1) = 0)
            Dim nextSlot As Integer = 1
            Dim omitted As New List(Of Integer)
            Dim raw(tracks * trackSize - 1) As Byte
            For track As Integer = 0 To tracks - 1
                Dim entry = TrackTable + track * 6
                Dim offset = track * trackSize
                Dim stored = If(legacy, track < slots, data(entry + 5) <> 0)
                Dim kind As Integer = If(legacy, If(stored, 1, 0), CInt(data(entry)))
                If stored Then
                    If kind <> 1 Then Return Nothing
                    Dim slot = If(sequential, CUInt(nextSlot), BitConverter.ToUInt32(data, entry + 1))
                    If slot = 0 OrElse slot > slots Then Return Nothing
                    Array.Copy(data, CInt(slot) * trackSize, raw, offset, trackSize)
                    nextSlot += 1
                Else
                    If kind <> 0 AndAlso kind <> 2 Then Return Nothing
                    If kind = 0 Then omitted.Add(track)
                    Dim fill = If(kind = 2 AndAlso version = 3, data(entry + 1), CByte(&HF6))
                    For i As Integer = offset To offset + trackSize - 1
                        raw(i) = fill
                    Next
                End If

                If Not legacy AndAlso version > 0 AndAlso (stored OrElse (version = 3 AndAlso kind = 2)) Then
                    If Crc16(raw, offset, trackSize) <> BitConverter.ToUInt16(data, CrcTable + track * 2) Then
                        Return Nothing
                    End If
                End If
            Next

            Return New DiskDupeIMImage(raw, data, trackSize, omitted, sequential)
        End Function

        Public Overrides Function SaveToFile(FilePath As String) As Boolean
            Return False
        End Function

        Private Shared Function BuildRemainders() As Integer()
            Dim table(255) As Integer

            For i As Integer = 0 To 255
                Dim value = i << 8
                For bit As Integer = 1 To 8
                    value = ((value << 1) Xor If((value And &H8000I) <> 0, &H1021, 0)) And &HFFFFI
                Next
                table(i) = value
            Next

            Return table
        End Function

        Private Shared Function Crc16(data As Byte(), offset As Integer, length As Integer) As Integer
            Dim crc As Integer = 0
            For i As Integer = offset To offset + length - 1
                ' DiskDupe shifts the incoming byte into the low byte of the register.
                crc = (((crc << 8) And &HFFFFI) Or CInt(data(i))) Xor Remainders(crc >> 8)
            Next

            Return crc
        End Function
    End Class
End Namespace
