Public Class Frmajouter
    Private dgvEtudiants As Object

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim test As Boolean = True
        Dim nom As String
        Dim prenom As String
        Dim etudiant As Etudiant
        Dim note As Double
        nom = txtnom.Text.Trim()
        note = TxtNote.Text.Trim()
        prenom = txtprenom.Text.Trim()


        ErrorProvider1.Clear()
        nom = txtnom.Text.Trim()
        prenom = txtnom.Text.Trim()

        If nom = "" Then

            ErrorProvider1.SetError(txtnom, "Veuillez indiquer le nom")
            test = False
            Return
        End If
        If note = 0 Then
            ErrorProvider1.SetError(TxtNote, "Veuillez indiquer la note")
            Return
        End If

        If prenom = "" Then

            ErrorProvider1.SetError(txtprenom, "Veuillez indiquer le prénom")
            test = False
            Return
        End If

        If Not (0 <= note <= 20) Then

            ErrorProvider1.SetError(TxtNote, "veuillez entrer une note")
            Return
        End If


        If test Then
            etudiant.nom = nom
            etudiant.prenom = prenom
            etudiant.note = note
            ajouter(etudiant)

        End If
    End Sub

    Private Sub TxtNote_keyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNote.TextChanged

        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "_" Then
            e.Handled = True
        End If
    End Sub

    Private Sub afficher_Click(sender As Object, e As EventArgs) Handles afficher.Click
        dgvEtudiants.Rows.Clear()
        If listeEtudiants.Count = 0 Then
            MessageBox.Show("existe déja")
            Exit Sub
        End If
        For Each et As Etudiant In listeEtudiants
            dgvEtudiants.Rows.Add(et.nom, et.prenom, et.note)
        Next
    End Sub
End Class

