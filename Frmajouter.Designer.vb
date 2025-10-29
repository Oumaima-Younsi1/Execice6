<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frmajouter
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        txtnom = New Label()
        txtprenom = New Label()
        TxtNote = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        Button1 = New Button()
        afficher = New Button()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        note = New Label()
        annuler = New Button()
        ComboBox1 = New ComboBox()
        ErrorProvider1 = New ErrorProvider(components)
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtnom
        ' 
        txtnom.AutoSize = True
        txtnom.Location = New Point(34, 171)
        txtnom.Name = "txtnom"
        txtnom.Size = New Size(52, 25)
        txtnom.TabIndex = 0
        txtnom.Text = "Nom"
        ' 
        ' txtprenom
        ' 
        txtprenom.AutoSize = True
        txtprenom.Location = New Point(12, 244)
        txtprenom.Name = "txtprenom"
        txtprenom.Size = New Size(74, 25)
        txtprenom.TabIndex = 1
        txtprenom.Text = "Prenom"
        ' 
        ' TxtNote
        ' 
        TxtNote.Location = New Point(126, 300)
        TxtNote.Multiline = True
        TxtNote.Name = "TxtNote"
        TxtNote.Size = New Size(403, 54)
        TxtNote.TabIndex = 2
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(126, 227)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(403, 42)
        TextBox2.TabIndex = 3
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(126, 151)
        TextBox3.Multiline = True
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(403, 45)
        TextBox3.TabIndex = 4
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(88, 392)
        Button1.Name = "Button1"
        Button1.Size = New Size(129, 46)
        Button1.TabIndex = 5
        Button1.Text = "Ajouter"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' afficher
        ' 
        afficher.Location = New Point(258, 392)
        afficher.Name = "afficher"
        afficher.Size = New Size(138, 46)
        afficher.TabIndex = 6
        afficher.Text = "Afficher"
        afficher.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToOrderColumns = True
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3})
        DataGridView1.Location = New Point(293, 12)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(495, 109)
        DataGridView1.TabIndex = 8
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Nom"
        Column1.MinimumWidth = 8
        Column1.Name = "Column1"
        Column1.Width = 150
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Prénom"
        Column2.MinimumWidth = 8
        Column2.Name = "Column2"
        Column2.Width = 150
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Note"
        Column3.MinimumWidth = 8
        Column3.Name = "Column3"
        Column3.Width = 150
        ' 
        ' note
        ' 
        note.AutoSize = True
        note.Location = New Point(25, 329)
        note.Name = "note"
        note.Size = New Size(51, 25)
        note.TabIndex = 9
        note.Text = "Note"
        ' 
        ' annuler
        ' 
        annuler.Location = New Point(440, 392)
        annuler.Name = "annuler"
        annuler.Size = New Size(138, 46)
        annuler.TabIndex = 10
        annuler.Text = "Annuler"
        annuler.UseVisualStyleBackColor = True
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"1", "2", "3", "4", "5"})
        ComboBox1.Location = New Point(606, 263)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(182, 33)
        ComboBox1.TabIndex = 11
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Frmajouter
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(ComboBox1)
        Controls.Add(annuler)
        Controls.Add(note)
        Controls.Add(DataGridView1)
        Controls.Add(afficher)
        Controls.Add(Button1)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TxtNote)
        Controls.Add(txtprenom)
        Controls.Add(txtnom)
        Name = "Frmajouter"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtnom As Label
    Friend WithEvents txtprenom As Label
    Friend WithEvents TxtNote As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents afficher As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents note As Label
    Friend WithEvents annuler As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
