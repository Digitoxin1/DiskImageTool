Imports System.Text

Namespace ImageFormats.CP2
    Public Class CP2Image
        Private _original As Byte()
        Private _segments As List(Of CP2Segment)
        Private _sideCount As Byte
        Private _trackCount As UShort
        Private _tracks As List(Of CP2Track)
        Private _versionBytes As Byte()

        Public Sub New()
            _segments = New List(Of CP2Segment)
            _tracks = New List(Of CP2Track)
            _versionBytes = New Byte(CP2Constants.VersionLength - 1) {}
        End Sub

        Public ReadOnly Property Segments As List(Of CP2Segment)
            Get
                Return _segments
            End Get
        End Property

        Public ReadOnly Property SideCount As Byte
            Get
                Return _sideCount
            End Get
        End Property

        Public ReadOnly Property TrackCount As UShort
            Get
                Return _trackCount
            End Get
        End Property

        Public ReadOnly Property Tracks As List(Of CP2Track)
            Get
                Return _tracks
            End Get
        End Property

        Public ReadOnly Property Version As String
            Get
                Dim text = Encoding.GetEncoding(437).GetString(_versionBytes)
                Dim nul = text.IndexOf(ChrW(0))
                If nul >= 0 Then
                    text = text.Substring(0, nul)
                End If
                Return text
            End Get
        End Property

        Public Function Export(filePath As String) As Boolean
            If _original Is Nothing Then
                Return False
            End If

            Try
                DeleteFileIfExists(filePath)

                Dim output = DirectCast(_original.Clone(), Byte())
                For Each track In _tracks
                    For Each sector In track.Sectors
                        If sector.Data Is Nothing OrElse sector.FileOffset < 0 Then
                            Continue For
                        End If

                        Dim endOffset As Long = CLng(sector.FileOffset) + sector.Data.Length
                        If sector.FileOffset > output.Length OrElse endOffset > output.Length Then
                            Continue For
                        End If

                        Array.Copy(sector.Data, 0, output, sector.FileOffset, sector.Data.Length)
                    Next
                Next

                IO.File.WriteAllBytes(filePath, output)
            Catch ex As Exception
                DebugException(ex)
                Return False
            End Try

            Return True
        End Function

        Public Function Load(fileBytes As Byte()) As Boolean
            _segments = New List(Of CP2Segment)
            _tracks = New List(Of CP2Track)
            _trackCount = 0
            _sideCount = 0
            _original = Nothing

            If fileBytes Is Nothing OrElse fileBytes.Length < CP2Constants.HeaderSize Then
                Return False
            End If

            If Encoding.ASCII.GetString(fileBytes, 0, CP2Constants.MagicLength) <> CP2Constants.Magic Then
                Return False
            End If

            _original = DirectCast(fileBytes.Clone(), Byte())
            _versionBytes = New Byte(CP2Constants.VersionLength - 1) {}
            Array.Copy(fileBytes, CP2Constants.MagicLength, _versionBytes, 0, CP2Constants.VersionLength)

            Dim offset = CP2Constants.HeaderSize
            Do
                ' PCE treats a missing size word as the end of the image. Some files
                ' stop exactly at the last data block and have no 0x0000 marker.
                If offset + 2 > fileBytes.Length Then
                    Exit Do
                End If

                Dim size1 = ReadUInt16(fileBytes, offset)
                If size1 = 0 Then
                    Exit Do
                End If

                Dim trackBlockStart = offset + 2
                If CLng(offset) + size1 + 4 > fileBytes.Length Then
                    Debug.Print("CP2: truncated track header block")
                    Return False
                End If

                Dim size2 = ReadUInt16(fileBytes, trackBlockStart + size1)
                Dim dataStart = trackBlockStart + size1 + 2
                Dim dataEnd As Long = CLng(dataStart) + size2
                If dataEnd > fileBytes.Length Then
                    Debug.Print("CP2: truncated sector data block")
                    Return False
                End If

                Dim isPhantom = (size2 = 0)
                Dim segment As New CP2Segment(isPhantom)
                Dim trackCount = size1 \ CP2Constants.TrackHeaderSize

                For trackIndex = 0 To trackCount - 1
                    Dim trackOffset = trackBlockStart + (trackIndex * CP2Constants.TrackHeaderSize)
                    Dim cylinder = fileBytes(trackOffset)
                    Dim head = fileBytes(trackOffset + 1)
                    Dim sectorCount = fileBytes(trackOffset + 2)

                    If cylinder = 0 AndAlso head = 0 AndAlso sectorCount = 0 Then
                        Continue For
                    End If

                    If sectorCount > CP2Constants.MaxSectors Then
                        sectorCount = CP2Constants.MaxSectors
                    End If

                    Dim track As New CP2Track(cylinder, head, sectorCount, isPhantom)
                    For sectorIndex = 0 To sectorCount - 1
                        Dim sectorOffset = trackOffset + 3 + (sectorIndex * CP2SectorHeader.Length)
                        Dim header As New CP2SectorHeader(fileBytes, sectorOffset)
                        Dim sector As New CP2Sector(header)

                        If Not isPhantom AndAlso header.HasStoredData() Then
                            Dim relative = CInt(header.RawDataOffset) - CP2Constants.SDataBias
                            Dim size = header.SizeBytes
                            Dim absolute As Long = CLng(dataStart) + relative
                            If relative >= 0 AndAlso size > 0 AndAlso absolute >= dataStart AndAlso absolute + size <= dataEnd Then
                                Dim data(size - 1) As Byte
                                Array.Copy(fileBytes, CInt(absolute), data, 0, size)
                                sector.SetData(data, CInt(absolute))
                            End If
                        End If

                        track.AddSector(sector)
                    Next

                    segment.Tracks.Add(track)
                    _tracks.Add(track)
                Next

                _segments.Add(segment)
                offset = CInt(dataEnd)
            Loop

            ComputeGeometry()
            Return True
        End Function

        Private Sub ComputeGeometry()
            Dim quorumCylinders As New Dictionary(Of Byte, HashSet(Of Integer))

            For Each track In _tracks
                track.UseInDisk = False
                If track.IsPhantom Then
                    Continue For
                End If
                If QualifyingSectorCount(track) < 4 Then
                    Continue For
                End If

                Dim cylinders As HashSet(Of Integer) = Nothing
                If Not quorumCylinders.TryGetValue(track.Head, cylinders) Then
                    cylinders = New HashSet(Of Integer)
                    quorumCylinders.Add(track.Head, cylinders)
                End If
                cylinders.Add(track.Cylinder)
            Next

            Dim eligibleHeads As New HashSet(Of Byte)
            For Each track In _tracks
                If track.IsPhantom Then
                    Continue For
                End If
                If track.Head <= 1 Then
                    eligibleHeads.Add(track.Head)
                    Continue For
                End If

                Dim cylinders As HashSet(Of Integer) = Nothing
                If quorumCylinders.TryGetValue(track.Head, cylinders) AndAlso cylinders.Count >= 2 Then
                    eligibleHeads.Add(track.Head)
                End If
            Next

            Dim maxCylinder = -1
            Dim maxHead = -1
            For Each track In _tracks
                If track.IsPhantom OrElse Not eligibleHeads.Contains(track.Head) Then
                    Continue For
                End If
                If track.Head > 254 Then
                    Continue For
                End If

                track.UseInDisk = True
                If track.Cylinder > maxCylinder Then
                    maxCylinder = track.Cylinder
                End If
                If track.Head > maxHead Then
                    maxHead = track.Head
                End If
            Next

            If maxCylinder < 0 OrElse maxHead < 0 OrElse maxHead > 254 Then
                _trackCount = 0
                _sideCount = 0
                Return
            End If

            _trackCount = CUShort(maxCylinder + 1)
            _sideCount = CByte(maxHead + 1)
        End Sub

        Private Shared Function QualifyingSectorCount(track As CP2Track) As Integer
            Dim count = 0
            For Each sector In track.Sectors
                If sector.Data Is Nothing OrElse sector.Data.Length <> 512 Then
                    Continue For
                End If
                If sector.Header.SectorId < 1 OrElse sector.Header.SectorId > 18 Then
                    Continue For
                End If
                count += 1
            Next
            Return count
        End Function

        Private Shared Function ReadUInt16(buf As Byte(), offset As Integer) As Integer
            Return CInt(buf(offset)) Or (CInt(buf(offset + 1)) << 8)
        End Function
    End Class
End Namespace
