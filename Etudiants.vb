Imports System.DirectoryServices.ActiveDirectory

Module Etudiants
    Public Structure Etudiant
        Dim nom As String
        Dim note As Double
        Dim prenom As String
    End Structure
    Public listeEtudiants As New List(Of Etudiant)
    Function ajouter(E As Etudiant)
        If Not existe(E.nom) Then
            listeEtudiants.Add(E)
            MessageBox.Show("ajouter terminé" & listeEtudiants.Count())
        Else
            MessageBox.Show("existe déja")
        End If
        If Not existe(E.prenom) Then
            listeEtudiants.Add(E)
        End If
    End Function
    Function existe(ch As String)
        Dim test As Boolean = False
        For Each et As Etudiant In listeEtudiants
            If et.nom = ch Then
                test = True
            End If
        Next
        Return test
    End Function
End Module
