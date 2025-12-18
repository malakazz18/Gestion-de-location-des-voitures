<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        ErrorProvider1 = New ErrorProvider(components)
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtnom = New TextBox()
        txtmatricule = New TextBox()
        txtprenom = New TextBox()
        dtpdebut = New DateTimePicker()
        Label5 = New Label()
        Label6 = New Label()
        dtpfin = New DateTimePicker()
        dgvres = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        GroupBox1 = New GroupBox()
        rds = New RadioButton()
        rdber = New RadioButton()
        rdeco = New RadioButton()
        btnAjouter = New Button()
        BtnAnnuler = New Button()
        chkass = New CheckBox()
        chkg = New CheckBox()
        chkc = New CheckBox()
        Label7 = New Label()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvres, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Label1.Location = New Point(289, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(339, 46)
        Label1.TabIndex = 0
        Label1.Text = "locations de voitures"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(10, 111)
        Label2.Name = "Label2"
        Label2.Size = New Size(105, 20)
        Label2.TabIndex = 1
        Label2.Text = "Nom de Client"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 161)
        Label3.Name = "Label3"
        Label3.Size = New Size(60, 20)
        Label3.TabIndex = 2
        Label3.Text = "Prenom"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(10, 213)
        Label4.Name = "Label4"
        Label4.Size = New Size(142, 20)
        Label4.TabIndex = 3
        Label4.Text = "matricule de voiture"
        ' 
        ' txtnom
        ' 
        txtnom.Location = New Point(158, 108)
        txtnom.Name = "txtnom"
        txtnom.Size = New Size(125, 27)
        txtnom.TabIndex = 4
        ' 
        ' txtmatricule
        ' 
        txtmatricule.Location = New Point(158, 206)
        txtmatricule.Name = "txtmatricule"
        txtmatricule.Size = New Size(125, 27)
        txtmatricule.TabIndex = 5
        ' 
        ' txtprenom
        ' 
        txtprenom.Location = New Point(158, 154)
        txtprenom.Name = "txtprenom"
        txtprenom.Size = New Size(125, 27)
        txtprenom.TabIndex = 6
        ' 
        ' dtpdebut
        ' 
        dtpdebut.Location = New Point(10, 355)
        dtpdebut.Name = "dtpdebut"
        dtpdebut.Size = New Size(250, 27)
        dtpdebut.TabIndex = 7
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(12, 317)
        Label5.Name = "Label5"
        Label5.Size = New Size(182, 20)
        Label5.TabIndex = 8
        Label5.Text = "date de début de location"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(12, 403)
        Label6.Name = "Label6"
        Label6.Size = New Size(160, 20)
        Label6.TabIndex = 9
        Label6.Text = "date de fin de location"
        ' 
        ' dtpfin
        ' 
        dtpfin.Location = New Point(10, 442)
        dtpfin.Name = "dtpfin"
        dtpfin.Size = New Size(250, 27)
        dtpfin.TabIndex = 10
        ' 
        ' dgvres
        ' 
        dgvres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvres.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column8, Column3, Column4, Column5, Column6, Column7})
        dgvres.Location = New Point(301, 88)
        dgvres.Name = "dgvres"
        dgvres.RowHeadersWidth = 51
        dgvres.Size = New Size(810, 188)
        dgvres.TabIndex = 11
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "nom"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "prenom"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column8
        ' 
        Column8.HeaderText = "matricule"
        Column8.MinimumWidth = 6
        Column8.Name = "Column8"
        Column8.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "type voiture"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "date debut"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 125
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "date fin"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.Width = 125
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "nombre de jours"
        Column6.MinimumWidth = 6
        Column6.Name = "Column6"
        Column6.Width = 125
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "prix total"
        Column7.MinimumWidth = 6
        Column7.Name = "Column7"
        Column7.Width = 125
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rds)
        GroupBox1.Controls.Add(rdber)
        GroupBox1.Controls.Add(rdeco)
        GroupBox1.Location = New Point(342, 327)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(250, 125)
        GroupBox1.TabIndex = 12
        GroupBox1.TabStop = False
        GroupBox1.Text = "Type de Voiture"
        ' 
        ' rds
        ' 
        rds.AutoSize = True
        rds.Location = New Point(25, 92)
        rds.Name = "rds"
        rds.Size = New Size(53, 24)
        rds.TabIndex = 2
        rds.TabStop = True
        rds.Text = "Suv"
        rds.UseVisualStyleBackColor = True
        ' 
        ' rdber
        ' 
        rdber.AutoSize = True
        rdber.Location = New Point(25, 62)
        rdber.Name = "rdber"
        rdber.Size = New Size(76, 24)
        rdber.TabIndex = 1
        rdber.TabStop = True
        rdber.Text = "Berline"
        rdber.UseVisualStyleBackColor = True
        ' 
        ' rdeco
        ' 
        rdeco.AutoSize = True
        rdeco.Location = New Point(25, 32)
        rdeco.Name = "rdeco"
        rdeco.Size = New Size(113, 24)
        rdeco.TabIndex = 0
        rdeco.TabStop = True
        rdeco.Text = "Economique"
        rdeco.UseVisualStyleBackColor = True
        ' 
        ' btnAjouter
        ' 
        btnAjouter.Location = New Point(354, 487)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(94, 49)
        btnAjouter.TabIndex = 13
        btnAjouter.Text = "Ajouter"
        btnAjouter.UseVisualStyleBackColor = True
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(587, 487)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(94, 49)
        BtnAnnuler.TabIndex = 14
        BtnAnnuler.Text = "Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' chkass
        ' 
        chkass.AutoSize = True
        chkass.Location = New Point(626, 368)
        chkass.Name = "chkass"
        chkass.Size = New Size(164, 24)
        chkass.TabIndex = 15
        chkass.Text = "Assurance compléte"
        chkass.UseVisualStyleBackColor = True
        ' 
        ' chkg
        ' 
        chkg.AutoSize = True
        chkg.Location = New Point(626, 398)
        chkg.Name = "chkg"
        chkg.Size = New Size(57, 24)
        chkg.TabIndex = 16
        chkg.Text = "GPS"
        chkg.UseVisualStyleBackColor = True
        ' 
        ' chkc
        ' 
        chkc.AutoSize = True
        chkc.Location = New Point(626, 428)
        chkc.Name = "chkc"
        chkc.Size = New Size(95, 24)
        chkc.TabIndex = 17
        chkc.Text = "Chauffeur"
        chkc.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(625, 327)
        Label7.Name = "Label7"
        Label7.Size = New Size(86, 20)
        Label7.TabIndex = 18
        Label7.Text = "Les Options"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1111, 548)
        Controls.Add(Label7)
        Controls.Add(chkc)
        Controls.Add(chkg)
        Controls.Add(chkass)
        Controls.Add(BtnAnnuler)
        Controls.Add(btnAjouter)
        Controls.Add(GroupBox1)
        Controls.Add(dgvres)
        Controls.Add(dtpfin)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(dtpdebut)
        Controls.Add(txtprenom)
        Controls.Add(txtmatricule)
        Controls.Add(txtnom)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvres, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents dtpdebut As DateTimePicker
    Friend WithEvents txtprenom As TextBox
    Friend WithEvents txtmatricule As TextBox
    Friend WithEvents txtnom As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents chkc As CheckBox
    Friend WithEvents chkg As CheckBox
    Friend WithEvents chkass As CheckBox
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents btnAjouter As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rds As RadioButton
    Friend WithEvents rdber As RadioButton
    Friend WithEvents rdeco As RadioButton
    Friend WithEvents dgvres As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents dtpfin As DateTimePicker
    Friend WithEvents Label6 As Label

End Class
