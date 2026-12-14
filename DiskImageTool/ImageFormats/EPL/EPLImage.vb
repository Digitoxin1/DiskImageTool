Imports System.Text

Namespace ImageFormats.EPL
    Public Class EPLImage
        Private Shared ReadOnly Ebcdic As Encoding = Encoding.GetEncoding(37)
        Private Shared ReadOnly LabelEncoding As Encoding = Encoding.GetEncoding(437)

        Private _header As Byte()
        Private _label As Byte()
        Private _sideCount As Byte
        Private _storedChecksum As UShort
        Private _terminal As Byte()
        Private _trackCount As UShort
        Private _tracks As List(Of EPLTrack)

        Public Sub New()
            _tracks = New List(Of EPLTrack)
            _header = New Byte(EPLConstants.HeaderSize - 1) {}
        End Sub

        Public ReadOnly Property Checksum As UShort
            Get
                Dim decoded = BuildDecodedStream()
                If decoded Is Nothing Then
                    Return _storedChecksum
                End If
                Return ComputeChecksum(decoded)
            End Get
        End Property

        Public ReadOnly Property Family As String
            Get
                Return HeaderText(EPLConstants.FamilyOffset, EPLConstants.FamilyLength)
            End Get
        End Property

        Public ReadOnly Property HasLabel As Boolean
            Get
                Return _label IsNot Nothing
            End Get
        End Property

        Public ReadOnly Property Pmr As String
            Get
                Return HeaderText(EPLConstants.PmrOffset, EPLConstants.PmrLength)
            End Get
        End Property

        Public ReadOnly Property Ptf As String
            Get
                Return HeaderText(EPLConstants.PtfOffset, EPLConstants.PtfLength)
            End Get
        End Property

        Public ReadOnly Property SideCount As Byte
            Get
                Return _sideCount
            End Get
        End Property

        Public ReadOnly Property TotalVolumes As String
            Get
                Return HeaderText(EPLConstants.TotalVolumesOffset, EPLConstants.TotalVolumesLength)
            End Get
        End Property

        Public ReadOnly Property TrackCount As UShort
            Get
                Return _trackCount
            End Get
        End Property

        Public ReadOnly Property Tracks As List(Of EPLTrack)
            Get
                Return _tracks
            End Get
        End Property

        Public ReadOnly Property TypeCharacter As String
            Get
                Return HeaderText(EPLConstants.TypeOffset, EPLConstants.TypeLength)
            End Get
        End Property

        Public ReadOnly Property Version As String
            Get
                Return HeaderText(EPLConstants.VersionOffset, EPLConstants.VersionLength)
            End Get
        End Property

        Public ReadOnly Property Volume As String
            Get
                Return HeaderText(EPLConstants.VolumeOffset, EPLConstants.VolumeLength)
            End Get
        End Property

        Public ReadOnly Property WriteProtection As String
            Get
                Return HeaderText(EPLConstants.WriteProtectOffset, EPLConstants.WriteProtectLength)
            End Get
        End Property

        Public Function Export(filePath As String) As Boolean
            If _header Is Nothing OrElse _terminal Is Nothing Then
                Return False
            End If

            Try
                Dim decoded = BuildDecodedStream()
                If decoded Is Nothing Then
                    Return False
                End If

                Dim encoded = EncodeRle(decoded)
                Dim checksum = ComputeChecksum(decoded)

                Using output As New IO.MemoryStream()
                    output.Write(_header, 0, _header.Length)
                    output.Write(encoded, 0, encoded.Length)
                    output.WriteByte(CByte(checksum And &HFF))
                    output.WriteByte(CByte((checksum >> 8) And &HFF))
                    If _label IsNot Nothing Then
                        output.Write(_label, 0, _label.Length)
                    End If

                    DeleteFileIfExists(filePath)
                    IO.File.WriteAllBytes(filePath, output.ToArray())
                End Using
            Catch ex As Exception
                DebugException(ex)
                Return False
            End Try

            Return True
        End Function

        Public Function GetLabelLines() As String()
            If _label Is Nothing Then
                Return New String() {}
            End If

            Dim lines(EPLConstants.LabelLineCount - 1) As String
            For index = 0 To EPLConstants.LabelLineCount - 1
                Dim offset = index * EPLConstants.LabelLineLength
                lines(index) = LabelEncoding.GetString(_label, offset, EPLConstants.LabelLineLength).TrimEnd(" "c)
            Next
            Return lines
        End Function

        Public Function Load(fileBytes As Byte()) As Boolean
            _tracks = New List(Of EPLTrack)
            _trackCount = 0
            _sideCount = 0
            _label = Nothing
            _terminal = Nothing
            _header = Nothing

            If Not IsImage(fileBytes) Then
                Return False
            End If

            _header = New Byte(EPLConstants.HeaderSize - 1) {}
            Array.Copy(fileBytes, 0, _header, 0, EPLConstants.HeaderSize)

            Dim decoder As New RleDecoder(fileBytes, EPLConstants.HeaderSize)
            Dim decoded As New List(Of Byte)
            Dim seen As New HashSet(Of Integer)
            Dim sawTerminal As Boolean = False

            Do
                Dim recordStart = decoded.Count
                Dim fixedHeader = Take(decoder, decoded, EPLConstants.FixedHeaderSize)
                If fixedHeader Is Nothing Then
                    Debug.Print("EPL: truncated record header")
                    Return False
                End If

                Dim recordType = fixedHeader(8)
                Dim descriptorCount = fixedHeader(11)
                Dim headerLength = CInt(fixedHeader(6)) Or (CInt(fixedHeader(7)) << 8)
                Dim payloadLength = CInt(fixedHeader(4)) Or (CInt(fixedHeader(5)) << 8)

                If recordType = EPLConstants.TerminalRecordType Then
                    If headerLength <> EPLConstants.FixedHeaderSize OrElse payloadLength <> 0 OrElse descriptorCount <> 0 Then
                        Debug.Print("EPL: unsupported terminal record")
                        Return False
                    End If
                    If ReadUInt32(fixedHeader, 0) <> &HFFFFFFFFUI Then
                        Debug.Print("EPL: terminal position is not FFFFFFFF")
                        Return False
                    End If
                    If decoder.HasPending Then
                        Debug.Print("EPL: RLE run extends past the terminal record")
                        Return False
                    End If
                    _terminal = fixedHeader
                    sawTerminal = True
                    Exit Do
                End If

                If recordType <> EPLConstants.TrackRecordType Then
                    Debug.Print("EPL: unsupported record type " & recordType.ToString("X2"))
                    Return False
                End If

                Dim expectedHeader = EPLConstants.FixedHeaderSize + Align16(descriptorCount) + Align16(4 * descriptorCount)
                If headerLength <> expectedHeader OrElse headerLength < EPLConstants.FixedHeaderSize Then
                    Debug.Print("EPL: header length does not match the sector count")
                    Return False
                End If

                Dim recordLength As Long = CLng(headerLength) + payloadLength
                If recordLength <= 0 OrElse (recordLength Mod 16) <> 0 Then
                    Debug.Print("EPL: record length is not a whole number of paragraphs")
                    Return False
                End If

                Dim endParagraph = CUInt((CLng(recordStart) + recordLength) \ 16)
                If ReadUInt32(fixedHeader, 0) <> endParagraph Then
                    Debug.Print("EPL: cumulative position does not match the record")
                    Return False
                End If

                Dim remainder = Take(decoder, decoded, headerLength - EPLConstants.FixedHeaderSize)
                If remainder Is Nothing Then
                    Debug.Print("EPL: truncated track arrays")
                    Return False
                End If

                Dim payload = Take(decoder, decoded, payloadLength)
                If payload Is Nothing Then
                    Debug.Print("EPL: truncated track payload")
                    Return False
                End If

                Dim statusLength = Align16(descriptorCount)
                Dim chrnLength = Align16(4 * descriptorCount)
                Dim statusBlock As Byte()
                Dim chrnBlock As Byte()
                If statusLength > 0 Then
                    statusBlock = New Byte(statusLength - 1) {}
                    Array.Copy(remainder, 0, statusBlock, 0, statusLength)
                Else
                    statusBlock = New Byte() {}
                End If
                If chrnLength > 0 Then
                    chrnBlock = New Byte(chrnLength - 1) {}
                    Array.Copy(remainder, statusLength, chrnBlock, 0, chrnLength)
                Else
                    chrnBlock = New Byte() {}
                End If

                Dim track As New EPLTrack(fixedHeader, statusBlock, chrnBlock)
                Dim payloadOffset = 0
                For index = 0 To descriptorCount - 1
                    Dim status = statusBlock(index)
                    Dim chrnAt = index * 4
                    Dim cylinder = chrnBlock(chrnAt)
                    Dim head = chrnBlock(chrnAt + 1)
                    Dim sectorId = chrnBlock(chrnAt + 2)
                    Dim sizeCode = chrnBlock(chrnAt + 3)
                    Dim stored = StoredLength(status, sizeCode)
                    If stored < 0 Then
                        Debug.Print("EPL: unsupported sector size code")
                        Return False
                    End If
                    If payloadOffset + stored > payload.Length Then
                        Debug.Print("EPL: sector data exceeds the track payload")
                        Return False
                    End If

                    Dim data As Byte() = Nothing
                    If stored > 0 Then
                        data = New Byte(stored - 1) {}
                        Array.Copy(payload, payloadOffset, data, 0, stored)
                        payloadOffset += stored
                    End If

                    track.AddSector(New EPLSector(cylinder, head, sectorId, sizeCode, status, data))
                Next

                If payloadOffset <> payload.Length Then
                    Debug.Print("EPL: stored lengths do not match the payload")
                    Return False
                End If

                Dim key = track.Cylinder * 256 + track.Head
                If Not seen.Add(key) Then
                    Debug.Print("EPL: duplicate cylinder and head")
                    Return False
                End If

                _tracks.Add(track)
            Loop

            If Not sawTerminal Then
                Debug.Print("EPL: missing terminal record")
                Return False
            End If

            If decoder.Failed OrElse decoder.Position + 2 > fileBytes.Length Then
                Debug.Print("EPL: missing checksum")
                Return False
            End If

            Dim decodedBytes = decoded.ToArray()
            If decodedBytes.Length > EPLConstants.MaxDecodedSize Then
                Debug.Print("EPL: decoded stream is too large")
                Return False
            End If

            _storedChecksum = CUShort(CInt(fileBytes(decoder.Position)) Or (CInt(fileBytes(decoder.Position + 1)) << 8))
            If ComputeChecksum(decodedBytes) <> _storedChecksum Then
                Debug.Print("EPL: checksum does not match")
                Return False
            End If

            Dim labelStart = decoder.Position + 2
            Dim remaining = fileBytes.Length - labelStart
            If remaining = EPLConstants.LabelSize Then
                _label = New Byte(EPLConstants.LabelSize - 1) {}
                Array.Copy(fileBytes, labelStart, _label, 0, EPLConstants.LabelSize)
            ElseIf remaining <> 0 Then
                Debug.Print("EPL: unexpected data after the checksum")
                Return False
            End If

            If Not ComputeGeometry() Then
                Return False
            End If

            Dim rebuilt = BuildDecodedStream()
            If rebuilt Is Nothing OrElse Not StreamsMatch(rebuilt, decodedBytes) Then
                Debug.Print("EPL: rebuilt record stream does not match the decoded bytes")
                Return False
            End If

            Return True
        End Function

        Private Function BuildDecodedStream() As Byte()
            If _terminal Is Nothing Then
                Return Nothing
            End If

            Using output As New IO.MemoryStream()
                Dim position As Integer = 0
                For Each track In _tracks
                    Dim headerLength = track.HeaderLength
                    Dim payloadLength = track.PayloadLength
                    Dim recordLength = headerLength + payloadLength
                    If recordLength <= 0 OrElse headerLength < EPLConstants.FixedHeaderSize Then
                        Return Nothing
                    End If

                    Dim record(recordLength - 1) As Byte
                    Array.Copy(track.RawHeader, 0, record, 0, EPLConstants.FixedHeaderSize)
                    Dim endParagraph = CUInt((CLng(position) + recordLength) \ 16)
                    record(0) = CByte(endParagraph And &HFFUI)
                    record(1) = CByte((endParagraph >> 8) And &HFFUI)
                    record(2) = CByte((endParagraph >> 16) And &HFFUI)
                    record(3) = CByte((endParagraph >> 24) And &HFFUI)

                    If track.StatusBlock IsNot Nothing AndAlso track.StatusBlock.Length > 0 Then
                        Array.Copy(track.StatusBlock, 0, record, EPLConstants.FixedHeaderSize, track.StatusBlock.Length)
                    End If

                    Dim chrnOffset = EPLConstants.FixedHeaderSize
                    If track.StatusBlock IsNot Nothing Then
                        chrnOffset += track.StatusBlock.Length
                    End If
                    If track.ChrnBlock IsNot Nothing AndAlso track.ChrnBlock.Length > 0 Then
                        Array.Copy(track.ChrnBlock, 0, record, chrnOffset, track.ChrnBlock.Length)
                    End If

                    Dim payloadOffset = headerLength
                    For Each sector In track.Sectors
                        If sector.Data Is Nothing Then
                            Continue For
                        End If
                        If payloadOffset + sector.Data.Length > record.Length Then
                            Return Nothing
                        End If
                        Array.Copy(sector.Data, 0, record, payloadOffset, sector.Data.Length)
                        payloadOffset += sector.Data.Length
                    Next

                    output.Write(record, 0, record.Length)
                    position += recordLength
                Next

                output.Write(_terminal, 0, _terminal.Length)
                Return output.ToArray()
            End Using
        End Function

        Private Function ComputeGeometry() As Boolean
            If _tracks.Count = 0 Then
                Debug.Print("EPL: no track records")
                Return False
            End If

            Dim maxCylinder = -1
            Dim maxHead = -1
            For Each track In _tracks
                If track.Cylinder > maxCylinder Then
                    maxCylinder = track.Cylinder
                End If
                If track.Head > maxHead Then
                    maxHead = track.Head
                End If
            Next

            If maxCylinder < 0 OrElse maxHead < 0 OrElse maxHead >= EPLConstants.MaxSideCount Then
                Debug.Print("EPL: unsupported geometry")
                Return False
            End If

            _trackCount = CUShort(maxCylinder + 1)
            _sideCount = CByte(maxHead + 1)
            Return True
        End Function

        Private Function HeaderText(offset As Integer, length As Integer) As String
            If _header Is Nothing OrElse offset < 0 OrElse length < 0 OrElse offset + length > _header.Length Then
                Return ""
            End If
            Return Ebcdic.GetString(_header, offset, length).Trim()
        End Function

        Private Shared Function Align16(value As Integer) As Integer
            Return (value + 15) And &H7FFFFFF0
        End Function

        Private Shared Function ComputeChecksum(data As Byte()) As UShort
            Dim sum As Integer = 0
            For Each value In data
                sum = (sum + value) And &HFFFF
            Next
            Return CUShort(sum)
        End Function

        Private Shared Function EncodeRle(data As Byte()) As Byte()
            Const EscapeByte As Byte = EPLConstants.Escape

            Using output As New IO.MemoryStream()
                Dim position As Integer = 0

                While position < data.Length
                    Dim value As Byte = data(position)
                    Dim count As Integer = 1

                    While count < 255 AndAlso
                          position + count < data.Length AndAlso
                          data(position + count) = value

                        count += 1
                    End While

                    If count >= 3 Then
                        output.WriteByte(EscapeByte)
                        output.WriteByte(value)
                        output.WriteByte(CByte(count))
                    Else
                        For i As Integer = 1 To count
                            If value = EscapeByte Then
                                output.WriteByte(EscapeByte)
                                output.WriteByte(EscapeByte)
                                output.WriteByte(1)
                            Else
                                output.WriteByte(value)
                            End If
                        Next
                    End If

                    position += count
                End While

                Return output.ToArray()
            End Using
        End Function

        Private Shared Function ReadUInt32(buf As Byte(), offset As Integer) As UInteger
            Return CUInt(buf(offset)) Or
                (CUInt(buf(offset + 1)) << 8) Or
                (CUInt(buf(offset + 2)) << 16) Or
                (CUInt(buf(offset + 3)) << 24)
        End Function

        Private Shared Function StoredLength(status As Byte, sizeCode As Byte) As Integer
            If (status And &H4) <> 0 Then
                Return 0
            End If

            Dim overrideCode = CInt(status) >> 5
            Dim code As Integer = If(overrideCode <> 0, overrideCode - 1, CInt(sizeCode))
            If code < 0 OrElse code > 6 Then
                Return -1
            End If

            Return 128 << code
        End Function

        Private Shared Function StreamsMatch(left As Byte(), right As Byte()) As Boolean
            If left Is Nothing OrElse right Is Nothing OrElse left.Length <> right.Length Then
                Return False
            End If

            For index = 0 To left.Length - 1
                If left(index) <> right(index) Then
                    Return False
                End If
            Next

            Return True
        End Function

        Private Shared Function Take(decoder As RleDecoder, decoded As List(Of Byte), count As Integer) As Byte()
            If count < 0 Then
                Return Nothing
            End If
            If count = 0 Then
                Return New Byte() {}
            End If
            If decoded.Count > EPLConstants.MaxDecodedSize - count Then
                Return Nothing
            End If

            Dim buffer(count - 1) As Byte
            For index = 0 To count - 1
                Dim value As Byte
                If Not decoder.ReadByte(value) Then
                    Return Nothing
                End If
                buffer(index) = value
                decoded.Add(value)
            Next
            Return buffer
        End Function

        Private Class RleDecoder
            Private ReadOnly _data As Byte()
            Private _failed As Boolean
            Private _pendingCount As Integer
            Private _pendingValue As Byte
            Private _position As Integer

            Public Sub New(data As Byte(), position As Integer)
                _data = data
                _position = position
            End Sub

            Public ReadOnly Property Failed As Boolean
                Get
                    Return _failed
                End Get
            End Property

            Public ReadOnly Property HasPending As Boolean
                Get
                    Return _pendingCount > 0
                End Get
            End Property

            Public ReadOnly Property Position As Integer
                Get
                    Return _position
                End Get
            End Property

            Public Function ReadByte(ByRef value As Byte) As Boolean
                If _failed Then
                    Return False
                End If

                If _pendingCount > 0 Then
                    value = _pendingValue
                    _pendingCount -= 1
                    Return True
                End If

                If _position >= _data.Length Then
                    _failed = True
                    Return False
                End If

                Dim token = _data(_position)
                _position += 1
                If token <> EPLConstants.Escape Then
                    value = token
                    Return True
                End If

                If _position + 2 > _data.Length Then
                    _failed = True
                    Return False
                End If

                Dim repeated = _data(_position)
                Dim count = CInt(_data(_position + 1))
                _position += 2
                If count = 0 Then
                    _failed = True
                    Return False
                End If

                value = repeated
                _pendingValue = repeated
                _pendingCount = count - 1
                Return True
            End Function
        End Class
    End Class
End Namespace
