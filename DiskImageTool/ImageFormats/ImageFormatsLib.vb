Namespace ImageFormats
    Module ImageFormatsLib
        Public Function CheckSignature(signature As String, data As Byte(), Optional ignoreCase As Boolean = False) As Boolean
            Dim comparison = If(ignoreCase, StringComparison.OrdinalIgnoreCase, StringComparison.Ordinal)

            Return data.Length >= signature.Length AndAlso String.Equals(System.Text.Encoding.UTF8.GetString(data, 0, signature.Length), signature, comparison)
        End Function
    End Module
End Namespace
