Namespace ImageFormats.CP2
    Public Class CP2Track
        Private ReadOnly _sectors As List(Of CP2Sector)

        Public Sub New(cylinder As Byte, head As Byte, sectorCount As Byte, isPhantom As Boolean)
            Me.Cylinder = cylinder
            Me.Head = head
            Me.SectorCount = sectorCount
            Me.IsPhantom = isPhantom
            _sectors = New List(Of CP2Sector)
            FirstSectorId = -1
            LastSectorId = -1
        End Sub

        Public ReadOnly Property Cylinder As Byte
        Public Property FirstSectorId As Short
        Public ReadOnly Property Head As Byte
        Public ReadOnly Property IsPhantom As Boolean
        Public Property LastSectorId As Short
        Public ReadOnly Property SectorCount As Byte

        Public ReadOnly Property Sectors As List(Of CP2Sector)
            Get
                Return _sectors
            End Get
        End Property

        Public Property UseInDisk As Boolean

        Public Sub AddSector(sector As CP2Sector)
            _sectors.Add(sector)

            Dim sectorId As Short = sector.Header.SectorId
            If FirstSectorId = -1 OrElse sectorId < FirstSectorId Then
                FirstSectorId = sectorId
            End If
            If sectorId > LastSectorId Then
                LastSectorId = sectorId
            End If
        End Sub
    End Class
End Namespace
