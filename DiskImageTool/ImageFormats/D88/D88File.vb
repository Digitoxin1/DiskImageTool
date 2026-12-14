Namespace ImageFormats.D88
    Public Class D88File
        Private Sub New()
        End Sub

        Public Shared Function DiskLabel(index As Integer, title As String) As String
            Dim label = "Disk " & (index + 1).ToString()
            If Not String.IsNullOrEmpty(title) Then
                label &= " " & title
            End If
            Return label
        End Function

        Public Shared Function ExtractSlice(data As Byte(), index As Integer) As Byte()
            Dim disks = Walk(data)
            If index < 0 OrElse index >= disks.Count Then
                Return Nothing
            End If

            Dim disk = disks(index)
            Dim slice(disk.Size - 1) As Byte
            Array.Copy(data, disk.Offset, slice, 0, disk.Size)
            Return slice
        End Function

        Public Shared Function ListTitles(data As Byte()) As List(Of String)
            Dim titles As New List(Of String)
            For Each disk In Walk(data)
                titles.Add(disk.Title)
            Next
            Return titles
        End Function

        Public Shared Function ReplaceDisk(data As Byte(), index As Integer, replacement As Byte()) As Byte()
            Dim disks = Walk(data)
            If data Is Nothing OrElse index < 0 OrElse index >= disks.Count Then
                Return Nothing
            End If
            If replacement Is Nothing OrElse replacement.Length < D88Disk.HeaderSize Then
                Return Nothing
            End If

            Using output As New IO.MemoryStream()
                For i = 0 To disks.Count - 1
                    If i = index Then
                        output.Write(replacement, 0, replacement.Length)
                    Else
                        output.Write(data, disks(i).Offset, disks(i).Size)
                    End If
                Next
                Return output.ToArray()
            End Using
        End Function

        Private Shared Function ReadTitle(data As Byte(), offset As Integer) As String
            If data Is Nothing OrElse offset < 0 OrElse offset + 16 > data.Length Then
                Return ""
            End If

            Dim chars As New Text.StringBuilder()
            For i = 0 To 15
                Dim value = data(offset + i)
                If value = 0 Then
                    Exit For
                End If
                If value >= 32 AndAlso value < 127 AndAlso value <> Asc("\"c) AndAlso value <> Asc("/"c) AndAlso
                    value <> Asc("|"c) AndAlso value <> Asc(":"c) Then
                    chars.Append(ChrW(value))
                End If
            Next

            Return chars.ToString().Trim()
        End Function

        Private Shared Function Walk(data As Byte()) As List(Of DiskSpan)
            Dim disks As New List(Of DiskSpan)
            If data Is Nothing OrElse data.Length < D88Disk.HeaderSize Then
                Return disks
            End If

            Dim offset = 0
            While offset + D88Disk.HeaderSize <= data.Length AndAlso disks.Count < 64
                Dim diskSize = CInt(BitConverter.ToUInt32(data, offset + &H1C))
                If diskSize = 0 Then
                    diskSize = data.Length - offset
                End If
                If diskSize < D88Disk.HeaderSize OrElse offset + diskSize > data.Length Then
                    Exit While
                End If

                disks.Add(New DiskSpan With {
                    .Offset = offset,
                    .Size = diskSize,
                    .Title = ReadTitle(data, offset)
                })
                offset += diskSize
            End While

            Return disks
        End Function

        Private Structure DiskSpan
            Public Offset As Integer
            Public Size As Integer
            Public Title As String
        End Structure
    End Class
End Namespace
