Namespace ImageFormats.D88
    Public Class D88Track
        Public Property TableIndex As Integer
        Public Property Sectors As List(Of D88Sector)

        Public Sub New(tableIndex As Integer)
            Me.TableIndex = tableIndex
            Sectors = New List(Of D88Sector)
        End Sub
    End Class
End Namespace
