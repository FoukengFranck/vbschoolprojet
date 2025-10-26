Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Form1
    'TRAVAIL DE L'ETUDIANT FOUKENG KEMAYOU BAVEL FRANCK

    Dim u As New utilisateurs()
    Private connectionString As String = "server=localhost;user id=root;password=;database=utilisateurs_db"

    Private Sub email_TextChanged(sender As Object, e As EventArgs) Handles email.TextChanged
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Testons la  connexion a la base de donnée
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                MsgBox("Connexion a la base de donnée OK!")
                con.Close()
            End Using
        Catch ex As Exception
            MsgBox("Erreur connexion DB au Load : (" & ex.Message & ") – Vérifiez XAMPP/MySQL lancé")
        End Try

        With DataGridViewPersonnes
            .Columns.Clear()
            .Columns.Add("Id", "ID")
            .Columns("Id").Visible = False
            .Columns.Add("Nom", "Nom")
            .Columns.Add("Prenom", "Prénom")
            .Columns.Add("DateNaissance", "Date Naissance")
            .Columns("DateNaissance").DefaultCellStyle.Format = "dd/MM/yyyy"
            .Columns.Add("Email", "Email")
            .Columns.Add("Telephone", "Téléphone")
            .Columns.Add("Genre", "Genre")
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With

        RefreshDataGridView()

        Dim count As Integer = GetUserCount()
        If count = 0 Then
            DataGridViewPersonnes.Visible = False
            TextBoxRecherche.Visible = False
            recherche.Visible = False
            MsgBox("Aucun utilisateur en Base de donnée pour le moment")
        Else
            DataGridViewPersonnes.Visible = True
            TextBoxRecherche.Visible = True
            recherche.Visible = True
            MsgBox("Base de Donnée chargée avec (" & count & ") Personnel.")
        End If

        TextBoxRecherche.Text = "Tapez nom, prénom, email, téléphone ou genre..."
        TextBoxRecherche.ForeColor = Color.Gray
    End Sub

    ' Fonction GetUserCount
    Private Function GetUserCount() As Integer
        Dim count As Integer = 0
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim cmd As New MySqlCommand("SELECT COUNT(*) FROM users", con)
                count = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        Catch ex As Exception
            MsgBox("Erreur GetUserCount : (" & ex.Message & ")")
        End Try
        Return count
    End Function

    ' Bouton Enregistrer
    Private Sub enregistrer_click(sender As Object, e As EventArgs) Handles enregistrer.Click
        Dim nomValue As String = TextBoxNom.Text.Trim()
        Dim prenomValue As String = TextBoxPrenom.Text.Trim()
        Dim dateValue As Date = DateTimePicker1.Value
        Dim emailValue As String = email.Text.Trim()
        Dim telValue As String = MaskedTextBoxTelephone.Text.Trim()
        Dim genreValue As String = "Non spécifié"

        If male.Checked Then genreValue = "M"
        If femele.Checked Then genreValue = "F"

        If String.IsNullOrEmpty(nomValue) Or String.IsNullOrEmpty(prenomValue) Or String.IsNullOrEmpty(emailValue) Or String.IsNullOrEmpty(telValue) Or genreValue = "Non spécifié" Then
            MsgBox("Veuillez remplir tous les champs s'il vous plaît !")
            Exit Sub
        End If

        If Not Regex.IsMatch(emailValue, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
            MsgBox("Format d'email invalide ! Exemple : nom@gmail.com")
            email.Focus()
            Exit Sub
        End If

        telValue = telValue.Replace(" ", "").Replace("-", "").Replace("+237", "")
        If Not Regex.IsMatch(telValue, "^[6]\d{8}$") Then
            MsgBox("Format de téléphone camerounais invalide ! Exemple : 6755555555")
            MaskedTextBoxTelephone.Focus()
            Exit Sub
        End If

        Dim age As Integer = DateDiff(DateInterval.Year, dateValue, Date.Today)
        If age < 18 Then
            MsgBox("Âge minimum : 18 ans !")
            Exit Sub
        End If

        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                'MsgBox("Connexion OK avant INSERT.")
                Dim cmd As New MySqlCommand("INSERT INTO users (Nom, Prenom, DateNaissance, Email, Telephone, Genre) VALUES (@nom, @prenom, @date, @email, @tel, @genre)", con)
                cmd.Parameters.AddWithValue("@nom", nomValue)
                cmd.Parameters.AddWithValue("@prenom", prenomValue)
                cmd.Parameters.AddWithValue("@date", dateValue.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@email", emailValue)
                cmd.Parameters.AddWithValue("@tel", telValue)
                cmd.Parameters.AddWithValue("@genre", genreValue)
                Dim rows As Integer = cmd.ExecuteNonQuery()
                MsgBox("INSERT exécuté – Lignes affectées : (" & rows & ")")
                If rows > 0 Then
                    MsgBox("Enregistrement réussi pour (" & prenomValue & " " & nomValue & " !)")
                Else
                    MsgBox("Aucune ligne insérée – Vérifiez la table 'users'")
                End If
            End Using

            If GetUserCount() = 1 Then
                DataGridViewPersonnes.Visible = True
                TextBoxRecherche.Visible = True
                recherche.Visible = True
            End If

            RefreshDataGridView()
        Catch ex As Exception
            MsgBox("Erreur lors de l'enregistrement : (" & ex.Message & ") – Détails : (" & ex.StackTrace & ")")
        End Try

        ' Vider les champs
        TextBoxNom.Clear()
        TextBoxPrenom.Clear()
        DateTimePicker1.Value = Date.Today.AddYears(-18)
        email.Clear()
        MaskedTextBoxTelephone.Clear()
        male.Checked = False
        femele.Checked = False
    End Sub

    ' Bouton Modifier
    Private Sub modifier_Click(sender As Object, e As EventArgs) Handles modifier.Click
        If DataGridViewPersonnes.CurrentRow IsNot Nothing Then
            Dim index As Integer = DataGridViewPersonnes.CurrentRow.Index
            Dim idUser As Integer = Convert.ToInt32(DataGridViewPersonnes.Rows(index).Cells(0).Value)

            Dim nomValue As String = TextBoxNom.Text.Trim()
            Dim prenomValue As String = TextBoxPrenom.Text.Trim()
            Dim dateValue As Date = DateTimePicker1.Value
            Dim emailValue As String = email.Text.Trim()
            Dim telValue As String = MaskedTextBoxTelephone.Text.Trim()
            Dim genreValue As String = If(femele.Checked, "F", If(male.Checked, "M", "Non spécifié"))

            ' Détection de modification
            Dim uOriginal As utilisateurs = GetUserById(idUser)
            If uOriginal Is Nothing Then Exit Sub

            Dim nomOriginal As String = uOriginal.Nom.Trim()
            Dim prenomOriginal As String = uOriginal.Prenom.Trim()
            Dim dateOriginal As Date = uOriginal.DateNaissance
            Dim emailOriginal As String = uOriginal.Email.Trim()
            Dim telOriginal As String = uOriginal.Telephone.Trim()
            Dim genreOriginal As String = uOriginal.Genre

            If nomValue = nomOriginal AndAlso prenomValue = prenomOriginal AndAlso dateValue = dateOriginal AndAlso emailValue = emailOriginal AndAlso telValue.Replace(" ", "").Replace("-", "").Replace("+237", "") = telOriginal AndAlso genreValue = genreOriginal Then
                MsgBox("Aucune modification détectée ! Les informations sont identiques.")
                Exit Sub
            End If

            ' Validations
            If String.IsNullOrEmpty(nomValue) Or String.IsNullOrEmpty(prenomValue) Or genreValue = "Non spécifié" Then
                MsgBox("Veuillez remplir tous les champs !")
                Exit Sub
            End If

            If Not Regex.IsMatch(emailValue, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
                MsgBox("Format d'email invalide !")
                Exit Sub
            End If

            telValue = telValue.Replace(" ", "").Replace("-", "").Replace("+237", "")
            If Not Regex.IsMatch(telValue, "^[6]\d{8}$") Then
                MsgBox("Format de téléphone invalide !")
                Exit Sub
            End If

            Dim age As Integer = DateDiff(DateInterval.Year, dateValue, Date.Today)
            If age < 18 Then
                MsgBox("Âge minimum : 18 ans !")
                Exit Sub
            End If

            Try
                Using con As New MySqlConnection(connectionString)
                    con.Open()
                    Dim cmd As New MySqlCommand("UPDATE users SET Nom = @nom, Prenom = @prenom, DateNaissance = @date, Email = @email, Telephone = @tel, Genre = @genre WHERE Id = @id", con)
                    cmd.Parameters.AddWithValue("@id", idUser)
                    cmd.Parameters.AddWithValue("@nom", nomValue)
                    cmd.Parameters.AddWithValue("@prenom", prenomValue)
                    cmd.Parameters.AddWithValue("@date", dateValue.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@email", emailValue)
                    cmd.Parameters.AddWithValue("@tel", telValue)
                    cmd.Parameters.AddWithValue("@genre", genreValue)
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MsgBox("Modification effectuée avec succès !")
                    Else
                        MsgBox("Aucune ligne modifiée – Vérifiez l'ID ou la table.")
                    End If
                End Using

                RefreshDataGridView()
            Catch ex As Exception
                MsgBox("Erreur lors de la modification : (" & ex.Message & ")")
            End Try

            ' Vider les champs
            TextBoxNom.Clear()
            TextBoxPrenom.Clear()
            DateTimePicker1.Value = Date.Today.AddYears(-18)
            email.Clear()
            MaskedTextBoxTelephone.Clear()
            male.Checked = False
            femele.Checked = False
        Else
            MsgBox("Veuillez sélectionner une ligne à modifier.")
        End If
    End Sub

    ' Bouton Supprimer
    Private Sub supprimer_Click(sender As Object, e As EventArgs) Handles supprimer.Click
        If DataGridViewPersonnes.CurrentRow IsNot Nothing Then
            Dim index As Integer = DataGridViewPersonnes.CurrentRow.Index
            Dim idUser As Integer = Convert.ToInt32(DataGridViewPersonnes.Rows(index).Cells(0).Value)

            If MsgBox("Êtes-vous sûr de vouloir supprimer cet utilisateur ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
                Try
                    Using con As New MySqlConnection(connectionString)
                        con.Open()
                        Dim cmd As New MySqlCommand("DELETE FROM users WHERE Id = @id", con)
                        cmd.Parameters.AddWithValue("@id", idUser)
                        Dim rows As Integer = cmd.ExecuteNonQuery()
                        If rows > 0 Then
                            MsgBox("Suppression effectuée avec succès !")
                        Else
                            MsgBox("Aucune ligne supprimée")
                        End If
                    End Using

                    RefreshDataGridView()

                    If GetUserCount() = 0 Then
                        DataGridViewPersonnes.Visible = False
                        TextBoxRecherche.Visible = False
                        recherche.Visible = False
                    End If
                Catch ex As Exception
                    MsgBox("Erreur lors de la suppression : (" & ex.Message & ")")
                End Try
            End If
        Else
            MsgBox("Veuillez sélectionner un utilisateur dans le tableau pour le supprimer.")
        End If
    End Sub

    ' Sélection d'une ligne
    Private Sub DataGridViewPersonnes_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPersonnes.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridViewPersonnes.Rows(e.RowIndex)
            Dim idUser As Integer = Convert.ToInt32(row.Cells(0).Value)

            Dim user As utilisateurs = GetUserById(idUser)
            If user IsNot Nothing Then
                TextBoxNom.Text = user.Nom
                TextBoxPrenom.Text = user.Prenom
                DateTimePicker1.Value = user.DateNaissance
                email.Text = user.Email
                MaskedTextBoxTelephone.Text = user.Telephone
                If user.Genre = "F" Then
                    femele.Checked = True
                    male.Checked = False
                Else
                    male.Checked = True
                    femele.Checked = False
                End If
            End If
        End If
    End Sub

    ' Recherche
    Private Sub TextBoxRecherche_TextChanged(sender As Object, e As EventArgs) Handles TextBoxRecherche.TextChanged
        Dim recherche As String = TextBoxRecherche.Text.Trim().ToLower()

        If recherche = "tapez nom, prénom, email ou téléphone" Then recherche = ""

        Try
            DataGridViewPersonnes.Rows.Clear()
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim cmd As New MySqlCommand("SELECT * FROM users WHERE LOWER(Nom) LIKE @search OR LOWER(Prenom) LIKE @search OR LOWER(Email) LIKE @search OR LOWER(Telephone) LIKE @search OR LOWER(Genre) LIKE @search ORDER BY Id DESC", con)
                cmd.Parameters.AddWithValue("@search", "%" & recherche & "%")
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    DataGridViewPersonnes.Rows.Add(
                        reader("Id"),
                        reader("Nom"),
                        reader("Prenom"),
                        reader("DateNaissance"),
                        reader("Email"),
                        reader("Telephone"),
                        reader("Genre")
                    )
                End While
                reader.Close()
            End Using
        Catch ex As Exception
            MsgBox("Erreur lors de la recherche : (" & ex.Message & ")")
        End Try
    End Sub

    ' Refresh
    Private Sub RefreshDataGridView()
        Try
            DataGridViewPersonnes.Rows.Clear()
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim cmd As New MySqlCommand("SELECT * FROM users ORDER BY Id DESC", con)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    DataGridViewPersonnes.Rows.Add(
                        reader("Id"),
                        reader("Nom"),
                        reader("Prenom"),
                        reader("DateNaissance"),
                        reader("Email"),
                        reader("Telephone"),
                        reader("Genre")
                    )
                End While
                reader.Close()
            End Using
        Catch ex As Exception
            MsgBox("Erreur lors du chargement : (" & ex.Message & ")")
        End Try
    End Sub

    ' Récupérer un utilisateur par ID
    Private Function GetUserById(id As Integer) As utilisateurs
        Dim user As New utilisateurs()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim cmd As New MySqlCommand("SELECT * FROM users WHERE Id = @id", con)
                cmd.Parameters.AddWithValue("@id", id)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    user.Id = Convert.ToInt32(reader("Id"))
                    user.Nom = reader("Nom").ToString()
                    user.Prenom = reader("Prenom").ToString()
                    user.DateNaissance = CDate(reader("DateNaissance"))
                    user.Email = reader("Email").ToString()
                    user.Telephone = reader("Telephone").ToString()
                    user.Genre = reader("Genre").ToString()
                    reader.Close()
                    Return user
                End If
                reader.Close()
            End Using
        Catch ex As Exception
            MsgBox("Erreur récupération utilisateur : (" & ex.Message & ")")
        End Try
        Return Nothing
    End Function

    Private Sub recherche_Click(sender As Object, e As EventArgs) Handles recherche.Click
        TextBoxRecherche.Clear()
        RefreshDataGridView()
    End Sub
End Class