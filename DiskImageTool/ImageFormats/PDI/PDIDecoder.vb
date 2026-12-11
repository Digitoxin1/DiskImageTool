Imports System.IO
Imports System.Text

Namespace ImageFormats.PDI
    Public NotInheritable Class PDIDecoder
        Public Const MaxDecodedSize As Integer = 4 * 1024 * 1024

        Private Const HeaderSize As Integer = 27
        Private Const FooterSize As Integer = 5
        Private Const MinimumFileSize As Integer = 32

        Private Sub New()
        End Sub

        Public Shared Function Decode(data As Byte()) As Byte()
            If data Is Nothing OrElse data.Length < MinimumFileSize Then
                Return Nothing
            End If

            If Not IsType1(data) Then
                Return Nothing
            End If

            If data(8) <> 0 OrElse Not Matches(data, 9, "IDATA") Then
                Return Nothing
            End If

            If data(&H12) <> 0 OrElse Not Matches(data, &H13, "MAINDATA") Then
                Return Nothing
            End If

            If Not FooterMatches(data) Then
                Return Nothing
            End If

            Dim expectedCRC As UInteger = ReadUInt32BE(data, &HE)
            Dim pos As Integer = HeaderSize
            Dim endPos As Integer = data.Length - FooterSize

            Using output As New MemoryStream()
                While pos < endPos
                    Dim value As Byte = data(pos)
                    If endPos - pos >= 3 AndAlso data(pos + 1) = value AndAlso data(pos + 2) = value Then
                        If endPos - pos < 4 Then
                            Return Nothing
                        End If

                        Dim count As Integer = 3 + CInt(data(pos + 3))
                        If output.Length + count > MaxDecodedSize Then
                            Return Nothing
                        End If

                        For n As Integer = 1 To count
                            output.WriteByte(value)
                        Next
                        pos += 4
                    Else
                        If output.Length >= MaxDecodedSize Then
                            Return Nothing
                        End If

                        output.WriteByte(value)
                        pos += 1
                    End If
                End While

                Dim decoded As Byte() = output.ToArray()
                If CRC32.ComputeChecksum(decoded) <> expectedCRC Then
                    Return Nothing
                End If

                Return decoded
            End Using
        End Function

        Public Shared Function IsType1(data As Byte()) As Boolean
            Return data IsNot Nothing AndAlso data.Length >= 8 AndAlso Matches(data, 0, "PDITYPE1")
        End Function

        Private Shared Function FooterMatches(data As Byte()) As Boolean
            Dim offset As Integer = data.Length - FooterSize
            Return data(offset) = 0 AndAlso
                data(offset + 1) = &H45 AndAlso
                data(offset + 2) = &H4E AndAlso
                data(offset + 3) = &H44 AndAlso
                data(offset + 4) = 0
        End Function

        Private Shared Function Matches(data As Byte(), offset As Integer, text As String) As Boolean
            If offset < 0 OrElse offset + text.Length > data.Length Then
                Return False
            End If

            Return Encoding.ASCII.GetString(data, offset, text.Length) = text
        End Function

        Private Shared Function ReadUInt32BE(data As Byte(), offset As Integer) As UInteger
            Return (CUInt(data(offset)) << 24) Or
                (CUInt(data(offset + 1)) << 16) Or
                (CUInt(data(offset + 2)) << 8) Or
                CUInt(data(offset + 3))
        End Function
    End Class
End Namespace
