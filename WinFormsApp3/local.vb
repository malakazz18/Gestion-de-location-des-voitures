Module local
    Public Structure lo
        Dim nom As String
        Dim prenom As String
        Dim matricule As Integer
        Dim type As String
        Dim datedebut As Date
        Dim datefin As Date
        Dim nbrjour As Integer
        Dim prixtotal As Double

    End Structure
    Public listres As New List(Of lo)
    Public Sub Init()
        If listres Is Nothing Then
            listres = New List(Of lo)
        End If
    End Sub
    Public Sub ajout(l As lo)
        Init()
        listres.Add(l)
    End Sub
    Public Sub supprimer(idx As Integer)
        If idx <= 0 Or idx > listres.Count Then
            listres.RemoveAt(idx)
        End If
    End Sub
    Public Sub ajoutdgv(dgv As DataGridView)
        dgv.Rows.Clear()
        For Each r In listres
            dgv.Rows.Add(r.nom, r.prenom, r.matricule, r.type, r.datedebut, r.datefin, r.nbrjour, r.prixtotal)
        Next
    End Sub


End Module
