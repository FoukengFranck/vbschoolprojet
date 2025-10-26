<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.formulaire = New System.Windows.Forms.Panel()
        Me.supprimer = New System.Windows.Forms.Button()
        Me.modifier = New System.Windows.Forms.Button()
        Me.enregistrer = New System.Windows.Forms.Button()
        Me.prenom = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TextBoxNom = New System.Windows.Forms.TextBox()
        Me.femele = New System.Windows.Forms.RadioButton()
        Me.nom = New System.Windows.Forms.Label()
        Me.male = New System.Windows.Forms.RadioButton()
        Me.TextBoxPrenom = New System.Windows.Forms.TextBox()
        Me.genre = New System.Windows.Forms.Label()
        Me.datenaissance = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.MaskedTextBoxTelephone = New System.Windows.Forms.MaskedTextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.email = New System.Windows.Forms.TextBox()
        Me.header = New System.Windows.Forms.FlowLayoutPanel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.TextBoxRecherche = New System.Windows.Forms.TextBox()
        Me.recherche = New System.Windows.Forms.Label()
        Me.DataGridViewPersonnes = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.formulaire.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.header.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.DataGridViewPersonnes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'formulaire
        '
        Me.formulaire.BackColor = System.Drawing.Color.Transparent
        Me.formulaire.BackgroundImage = Global.Register.My.Resources.Resources.télécharger__3_
        Me.formulaire.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.formulaire.Controls.Add(Me.supprimer)
        Me.formulaire.Controls.Add(Me.modifier)
        Me.formulaire.Controls.Add(Me.enregistrer)
        Me.formulaire.Controls.Add(Me.prenom)
        Me.formulaire.Controls.Add(Me.Panel1)
        Me.formulaire.Controls.Add(Me.TextBoxNom)
        Me.formulaire.Controls.Add(Me.femele)
        Me.formulaire.Controls.Add(Me.nom)
        Me.formulaire.Controls.Add(Me.male)
        Me.formulaire.Controls.Add(Me.TextBoxPrenom)
        Me.formulaire.Controls.Add(Me.genre)
        Me.formulaire.Controls.Add(Me.datenaissance)
        Me.formulaire.Controls.Add(Me.Label2)
        Me.formulaire.Controls.Add(Me.DateTimePicker1)
        Me.formulaire.Controls.Add(Me.MaskedTextBoxTelephone)
        Me.formulaire.Controls.Add(Me.Label1)
        Me.formulaire.Controls.Add(Me.email)
        Me.formulaire.Location = New System.Drawing.Point(12, 123)
        Me.formulaire.Name = "formulaire"
        Me.formulaire.Size = New System.Drawing.Size(906, 942)
        Me.formulaire.TabIndex = 0
        '
        'supprimer
        '
        Me.supprimer.BackColor = System.Drawing.Color.Transparent
        Me.supprimer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.supprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.supprimer.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.supprimer.ForeColor = System.Drawing.Color.Red
        Me.supprimer.Location = New System.Drawing.Point(615, 600)
        Me.supprimer.Name = "supprimer"
        Me.supprimer.Size = New System.Drawing.Size(269, 54)
        Me.supprimer.TabIndex = 32
        Me.supprimer.Text = "Supprimer 🗑️"
        Me.supprimer.UseVisualStyleBackColor = False
        '
        'modifier
        '
        Me.modifier.BackColor = System.Drawing.Color.Transparent
        Me.modifier.Cursor = System.Windows.Forms.Cursors.Hand
        Me.modifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.modifier.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.modifier.ForeColor = System.Drawing.Color.Yellow
        Me.modifier.Location = New System.Drawing.Point(327, 703)
        Me.modifier.Name = "modifier"
        Me.modifier.Size = New System.Drawing.Size(213, 54)
        Me.modifier.TabIndex = 31
        Me.modifier.Text = "Modifier ✏️"
        Me.modifier.UseVisualStyleBackColor = False
        '
        'enregistrer
        '
        Me.enregistrer.BackColor = System.Drawing.Color.Transparent
        Me.enregistrer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.enregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.enregistrer.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.enregistrer.ForeColor = System.Drawing.Color.Lime
        Me.enregistrer.Location = New System.Drawing.Point(20, 600)
        Me.enregistrer.Name = "enregistrer"
        Me.enregistrer.Size = New System.Drawing.Size(263, 54)
        Me.enregistrer.TabIndex = 14
        Me.enregistrer.Text = "Enregistrer 💾"
        Me.enregistrer.UseVisualStyleBackColor = False
        '
        'prenom
        '
        Me.prenom.AutoSize = True
        Me.prenom.BackColor = System.Drawing.Color.Transparent
        Me.prenom.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prenom.ForeColor = System.Drawing.Color.White
        Me.prenom.Location = New System.Drawing.Point(461, 122)
        Me.prenom.Name = "prenom"
        Me.prenom.Size = New System.Drawing.Size(145, 42)
        Me.prenom.TabIndex = 2
        Me.prenom.Text = "Prénom"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(906, 111)
        Me.Panel1.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Stencil", 16.125!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.Label4.Location = New System.Drawing.Point(23, 23)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(803, 51)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "👤 Enregistrement du Personnel"
        '
        'TextBoxNom
        '
        Me.TextBoxNom.Location = New System.Drawing.Point(52, 167)
        Me.TextBoxNom.Name = "TextBoxNom"
        Me.TextBoxNom.Size = New System.Drawing.Size(350, 31)
        Me.TextBoxNom.TabIndex = 17
        '
        'femele
        '
        Me.femele.AutoSize = True
        Me.femele.BackColor = System.Drawing.Color.Transparent
        Me.femele.Cursor = System.Windows.Forms.Cursors.Hand
        Me.femele.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.femele.ForeColor = System.Drawing.Color.Transparent
        Me.femele.Location = New System.Drawing.Point(759, 433)
        Me.femele.Name = "femele"
        Me.femele.Size = New System.Drawing.Size(64, 43)
        Me.femele.TabIndex = 27
        Me.femele.TabStop = True
        Me.femele.Text = "F"
        Me.femele.UseVisualStyleBackColor = False
        '
        'nom
        '
        Me.nom.AutoSize = True
        Me.nom.BackColor = System.Drawing.Color.Transparent
        Me.nom.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nom.ForeColor = System.Drawing.Color.White
        Me.nom.Location = New System.Drawing.Point(13, 122)
        Me.nom.Name = "nom"
        Me.nom.Size = New System.Drawing.Size(97, 42)
        Me.nom.TabIndex = 16
        Me.nom.Text = "Nom"
        '
        'male
        '
        Me.male.AutoSize = True
        Me.male.BackColor = System.Drawing.Color.Transparent
        Me.male.Cursor = System.Windows.Forms.Cursors.Hand
        Me.male.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.male.ForeColor = System.Drawing.Color.Transparent
        Me.male.Location = New System.Drawing.Point(500, 433)
        Me.male.Name = "male"
        Me.male.Size = New System.Drawing.Size(78, 43)
        Me.male.TabIndex = 26
        Me.male.TabStop = True
        Me.male.Text = "M"
        Me.male.UseVisualStyleBackColor = False
        '
        'TextBoxPrenom
        '
        Me.TextBoxPrenom.Location = New System.Drawing.Point(500, 167)
        Me.TextBoxPrenom.Name = "TextBoxPrenom"
        Me.TextBoxPrenom.Size = New System.Drawing.Size(384, 31)
        Me.TextBoxPrenom.TabIndex = 18
        '
        'genre
        '
        Me.genre.AutoSize = True
        Me.genre.BackColor = System.Drawing.Color.Transparent
        Me.genre.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.genre.ForeColor = System.Drawing.Color.White
        Me.genre.Location = New System.Drawing.Point(461, 372)
        Me.genre.Name = "genre"
        Me.genre.Size = New System.Drawing.Size(115, 42)
        Me.genre.TabIndex = 25
        Me.genre.Text = "Genre"
        '
        'datenaissance
        '
        Me.datenaissance.AutoSize = True
        Me.datenaissance.BackColor = System.Drawing.Color.Transparent
        Me.datenaissance.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.datenaissance.ForeColor = System.Drawing.Color.White
        Me.datenaissance.Location = New System.Drawing.Point(13, 245)
        Me.datenaissance.Name = "datenaissance"
        Me.datenaissance.Size = New System.Drawing.Size(314, 42)
        Me.datenaissance.TabIndex = 19
        Me.datenaissance.Text = "Date de Naissance"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(13, 372)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(381, 42)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "Numero de Telephone"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(52, 310)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(350, 31)
        Me.DateTimePicker1.TabIndex = 20
        '
        'MaskedTextBoxTelephone
        '
        Me.MaskedTextBoxTelephone.Location = New System.Drawing.Point(52, 445)
        Me.MaskedTextBoxTelephone.Mask = "00 00 00 00 00 00"
        Me.MaskedTextBoxTelephone.Name = "MaskedTextBoxTelephone"
        Me.MaskedTextBoxTelephone.Size = New System.Drawing.Size(350, 31)
        Me.MaskedTextBoxTelephone.TabIndex = 23
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(461, 245)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(117, 42)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "E-mail"
        '
        'email
        '
        Me.email.Location = New System.Drawing.Point(500, 310)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(384, 31)
        Me.email.TabIndex = 22
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.Transparent
        Me.header.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.header.Controls.Add(Me.Panel4)
        Me.header.Location = New System.Drawing.Point(-22, -14)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(2777, 115)
        Me.header.TabIndex = 1
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Transparent
        Me.Panel4.BackgroundImage = Global.Register.My.Resources.Resources._1761481604
        Me.Panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel4.Location = New System.Drawing.Point(60, 8)
        Me.Panel4.Margin = New System.Windows.Forms.Padding(60, 8, 3, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(114, 105)
        Me.Panel4.TabIndex = 0
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.BackColor = System.Drawing.Color.Transparent
        Me.FlowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FlowLayoutPanel1.Controls.Add(Me.Label5)
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(-22, 1671)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(2819, 100)
        Me.FlowLayoutPanel1.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Stencil", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(1000, 35)
        Me.Label5.Margin = New System.Windows.Forms.Padding(1000, 35, 100, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Padding = New System.Windows.Forms.Padding(4)
        Me.Label5.Size = New System.Drawing.Size(918, 40)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "© 2025 FKBF Tech • Version 1.0 | Contact : support@exemple.com"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.Controls.Add(Me.TextBoxRecherche)
        Me.Panel2.Controls.Add(Me.recherche)
        Me.Panel2.Controls.Add(Me.DataGridViewPersonnes)
        Me.Panel2.Location = New System.Drawing.Point(942, 123)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1771, 942)
        Me.Panel2.TabIndex = 3
        '
        'TextBoxRecherche
        '
        Me.TextBoxRecherche.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBoxRecherche.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TextBoxRecherche.Location = New System.Drawing.Point(311, 25)
        Me.TextBoxRecherche.Name = "TextBoxRecherche"
        Me.TextBoxRecherche.Size = New System.Drawing.Size(1343, 31)
        Me.TextBoxRecherche.TabIndex = 21
        '
        'recherche
        '
        Me.recherche.AutoSize = True
        Me.recherche.BackColor = System.Drawing.Color.Transparent
        Me.recherche.Font = New System.Drawing.Font("Rockwell", 10.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.recherche.ForeColor = System.Drawing.Color.Transparent
        Me.recherche.Location = New System.Drawing.Point(97, 19)
        Me.recherche.Name = "recherche"
        Me.recherche.Size = New System.Drawing.Size(198, 36)
        Me.recherche.TabIndex = 20
        Me.recherche.Text = "Rechercher :"
        '
        'DataGridViewPersonnes
        '
        Me.DataGridViewPersonnes.BackgroundColor = System.Drawing.Color.RoyalBlue
        Me.DataGridViewPersonnes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewPersonnes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6})
        Me.DataGridViewPersonnes.Location = New System.Drawing.Point(0, 87)
        Me.DataGridViewPersonnes.Name = "DataGridViewPersonnes"
        Me.DataGridViewPersonnes.RowTemplate.Height = 33
        Me.DataGridViewPersonnes.Size = New System.Drawing.Size(1768, 855)
        Me.DataGridViewPersonnes.TabIndex = 6
        '
        'Column1
        '
        Me.Column1.HeaderText = "Nom"
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 250
        '
        'Column2
        '
        Me.Column2.HeaderText = "Prenom"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 250
        '
        'Column3
        '
        Me.Column3.HeaderText = "Date Naissance"
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 250
        '
        'Column4
        '
        Me.Column4.HeaderText = "Email"
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 250
        '
        'Column5
        '
        Me.Column5.HeaderText = "Telephone"
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 250
        '
        'Column6
        '
        Me.Column6.HeaderText = "Genre"
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 250
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Transparent
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.ForeColor = System.Drawing.Color.White
        Me.Panel3.Location = New System.Drawing.Point(12, 965)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(906, 100)
        Me.Panel3.TabIndex = 33
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label3.Font = New System.Drawing.Font("Nirmala UI", 7.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(22, 36)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(849, 30)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Pour Modifier un personnel Veillez Selectionnez le personel sur le tableau de cot" &
    "e 👉"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Register.My.Resources.Resources.télécharger__2_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(2740, 1783)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.Controls.Add(Me.header)
        Me.Controls.Add(Me.formulaire)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.formulaire.ResumeLayout(False)
        Me.formulaire.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.header.ResumeLayout(False)
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.FlowLayoutPanel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.DataGridViewPersonnes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents formulaire As Panel
    Friend WithEvents prenom As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBoxNom As TextBox
    Friend WithEvents femele As RadioButton
    Friend WithEvents nom As Label
    Friend WithEvents male As RadioButton
    Friend WithEvents TextBoxPrenom As TextBox
    Friend WithEvents genre As Label
    Friend WithEvents datenaissance As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents MaskedTextBoxTelephone As MaskedTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents email As TextBox
    Friend WithEvents header As FlowLayoutPanel
    Friend WithEvents supprimer As Button
    Friend WithEvents modifier As Button
    Friend WithEvents enregistrer As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TextBoxRecherche As TextBox
    Friend WithEvents recherche As Label
    Friend WithEvents DataGridViewPersonnes As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label3 As Label
End Class
