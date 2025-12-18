Public Class Form1
    Private Const prix_economique As Double = 60
    Private Const prix_berline As Double = 90
    Private Const prix_suv As Double = 150
    Private Const prix_assurance As Double = 25
    Private Const prix_gps As Double = 10
    Private Const prix_chauffeur As Double = 80

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim nom As String = txtnom.Text.Trim()
        Dim prenom As String = txtprenom.Text.Trim()
        Dim matricule As Integer = txtmatricule.Text.Trim()
        Dim type As String = ""
        Dim datedebut As Date = dtpdebut.Value
        Dim datefin As Date = dtpfin.Value
        Dim nbrjour As Integer
        Dim prixtotal As Double = 0
        If nom = "" Then
            ErrorProvider1.SetError(txtnom, "le nom ne doit pas etre vide")
            txtnom.Focus()
        End If
        If prenom = "" Then
            ErrorProvider1.SetError(txtprenom, "le prenom ne doit pas etre vide")
            txtnom.Focus()
        End If
        If Not Integer.TryParse(txtmatricule.Text, matricule) Or matricule < 0 Then
            ErrorProvider1.SetError(txtmatricule, "la matricule doit etre une entier et ne doit pas etre vide")
            txtnom.Focus()
        End If
        If dtpfin.Value < dtpdebut.Value Then
            ErrorProvider1.SetError(dtpfin, "la date fin doit etre superieur à celle de debut ")

        End If
        nbrjour = DateDiff(DateInterval.Day, dtpdebut.Value, dtpfin.Value)
        Dim prix As Double = 0
        Dim prixopt As Double = 0
        Dim prixoptsej As Double = 0
        If rdeco.Checked Then
            type = "economique"
            prix += prix_economique
        End If
        If rdber.Checked Then
            type = "Berline"
            prix += prix_berline
        End If
        If rds.Checked Then
            type = "Suv"
            prix += prix_suv
        End If
        If chkass.Checked Then
            prixopt += prix_assurance
        End If
        If chkg.Checked Then
            prixopt += prix_gps
        End If
        If chkc.Checked Then
            prixoptsej += prix_chauffeur
        End If
        prixtotal = nbrjour * (prix + prixopt) + prixoptsej
        Dim l As lo
        l.nom = nom
        l.prenom = prenom
        l.prixtotal = prixtotal
        l.matricule = matricule
        l.nbrjour = nbrjour
        l.datedebut = datedebut
        l.datefin = datefin
        l.type = type
        local.ajout(l)
        local.ajoutdgv(dgvres)

    End Sub

    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        dgvres.Rows.Clear()
        txtnom.Clear()
        txtmatricule.Clear()
        txtprenom.Clear()
        rdber.Checked = False
        rdeco.Checked = False
        rds.Checked = False
        chkass.Checked = False
        chkc.Checked = False
        chkg.Checked = False
    End Sub
End Class
