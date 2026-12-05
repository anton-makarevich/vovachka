VERSION 5.00
Begin VB.Form Main 
   BorderStyle     =   4  'Fixed ToolWindow
   Caption         =   "0"
   ClientHeight    =   6075
   ClientLeft      =   45
   ClientTop       =   285
   ClientWidth     =   825
   ControlBox      =   0   'False
   Icon            =   "Main.frx":0000
   LinkTopic       =   "Form2"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   ScaleHeight     =   6075
   ScaleWidth      =   825
   ShowInTaskbar   =   0   'False
   Begin VB.CommandButton Command7 
      Height          =   855
      Left            =   0
      Style           =   1  'Graphical
      TabIndex        =   6
      ToolTipText     =   "Âûêàðûñòàöü ðý÷"
      Top             =   840
      Width           =   855
   End
   Begin VB.CommandButton Command6 
      Height          =   855
      Left            =   0
      Picture         =   "Main.frx":030A
      Style           =   1  'Graphical
      TabIndex        =   5
      ToolTipText     =   "Âûõàä"
      Top             =   5280
      Width           =   855
   End
   Begin VB.CommandButton Command5 
      Height          =   855
      Left            =   0
      Picture         =   "Main.frx":0614
      Style           =   1  'Graphical
      TabIndex        =   4
      ToolTipText     =   "Îïöû³"
      Top             =   4440
      Width           =   855
   End
   Begin VB.CommandButton Command4 
      Enabled         =   0   'False
      Height          =   855
      Left            =   0
      Style           =   1  'Graphical
      TabIndex        =   3
      ToolTipText     =   "²íâåíòàð"
      Top             =   0
      Width           =   855
   End
   Begin VB.CommandButton Command3 
      Height          =   855
      Left            =   0
      Picture         =   "Main.frx":091E
      Style           =   1  'Graphical
      TabIndex        =   2
      ToolTipText     =   "Ãëÿäçåöü"
      Top             =   1800
      Width           =   855
   End
   Begin VB.CommandButton Command2 
      Height          =   855
      Left            =   0
      Picture         =   "Main.frx":0C28
      Style           =   1  'Graphical
      TabIndex        =   1
      ToolTipText     =   "Ðàá³öü, Óçÿöü"
      Top             =   2640
      Width           =   855
   End
   Begin VB.CommandButton Command1 
      Height          =   855
      Left            =   0
      Picture         =   "Main.frx":0F32
      Style           =   1  'Graphical
      TabIndex        =   0
      ToolTipText     =   "Õàäç³öü"
      Top             =   3480
      Width           =   855
   End
End
Attribute VB_Name = "Main"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False

Private Sub Command1_Click()
    Naga
End Sub

Private Sub Command2_Click()
    ruka
End Sub

Private Sub Command3_Click()
    Voka
End Sub

Private Sub Command4_Click()
    Sumka
End Sub

Private Sub Command5_Click()
    optc
End Sub

Private Sub Command6_Click()
    If intro.klm <> 20 Then
        Dim slot1 As String
        Dim slot2 As String
        Dim slot3 As String
        slot1 = Zaho.Label1.Caption
        slot2 = Zaho.Label2.Caption
        slot3 = Zaho.Label3.Caption
        SaveSetting App.Title, "Saves", "slot1", slot1
        SaveSetting App.Title, "Saves", "slot2", slot2
        SaveSetting App.Title, "Saves", "slot3", slot3
        End
    End If
End Sub

Private Sub Command7_Click()
    Prad
End Sub

Public Sub Voka()
    If intro.klm <> 20 Then
    intro.klm = 3
    Select Case intro.fnam
        Case 1
            Form1.MouseIcon = Main.Command3.Picture
            Form1.SetFocus
        Case 2
            Form2.MouseIcon = Main.Command3.Picture
            Form2.SetFocus
        Case 3
            Form3.MouseIcon = Main.Command3.Picture
            Form3.SetFocus
        Case 4
            Form4.MouseIcon = Main.Command3.Picture
            Form4.SetFocus
        Case 5
            Form5.MouseIcon = Main.Command3.Picture
            Form5.SetFocus
        Case 6
            Form6.MouseIcon = Main.Command3.Picture
            Form6.SetFocus
        Case 7
            Form7.MouseIcon = Main.Command3.Picture
            Form7.SetFocus
        Case 8
            Form8.MouseIcon = Main.Command3.Picture
            Form8.SetFocus
        Case 9
            Form9.MouseIcon = Main.Command3.Picture
            Form9.SetFocus
        Case 10
            Form10.MouseIcon = Main.Command3.Picture
            Form10.SetFocus
        Case 11
            Form11.MouseIcon = Main.Command3.Picture
            Form11.SetFocus
        Case 12
            Form12.MouseIcon = Main.Command3.Picture
            Form12.SetFocus
        Case 13
            Form13.MouseIcon = Main.Command3.Picture
            Form13.SetFocus
    End Select
End If
End Sub

Public Sub Naga()
    If intro.klm <> 20 Then
    intro.klm = 1
    Select Case intro.fnam
        Case 1
            Form1.MouseIcon = Main.Command1.Picture
            Form1.SetFocus
        Case 2
            Form2.MouseIcon = Main.Command1.Picture
            Form2.SetFocus
        Case 3
            Form3.MouseIcon = Main.Command1.Picture
            Form3.SetFocus
        Case 4
            Form4.MouseIcon = Main.Command1.Picture
            Form4.SetFocus
        Case 5
            Form5.MouseIcon = Main.Command1.Picture
            Form5.SetFocus
        Case 6
            Form6.MouseIcon = Main.Command1.Picture
            Form6.SetFocus
        Case 7
            Form7.MouseIcon = Main.Command1.Picture
            Form7.SetFocus
        Case 8
            Form8.MouseIcon = Main.Command1.Picture
            Form8.SetFocus
        Case 9
            Form9.MouseIcon = Main.Command1.Picture
            Form9.SetFocus
        Case 10
            Form10.MouseIcon = Main.Command1.Picture
            Form10.SetFocus
        Case 11
            Form11.MouseIcon = Main.Command1.Picture
            Form11.SetFocus
        Case 12
            Form12.MouseIcon = Main.Command1.Picture
            Form12.SetFocus
        Case 13
            Form13.MouseIcon = Main.Command1.Picture
            Form13.SetFocus
    End Select
End If
End Sub

Public Sub ruka()
    If intro.klm <> 20 Then
    intro.klm = 2
    Select Case intro.fnam
        Case 1
            Form1.MouseIcon = Main.Command2.Picture
            Form1.SetFocus
        Case 2
            Form2.MouseIcon = Main.Command2.Picture
            Form2.SetFocus
        Case 3
            Form3.MouseIcon = Main.Command2.Picture
            Form3.SetFocus
        Case 4
            Form4.MouseIcon = Main.Command2.Picture
            Form4.SetFocus
        Case 5
            Form5.MouseIcon = Main.Command2.Picture
            Form5.SetFocus
        Case 6
            Form6.MouseIcon = Main.Command2.Picture
            Form6.SetFocus
        Case 7
            Form7.MouseIcon = Main.Command2.Picture
            Form7.SetFocus
        Case 8
            Form8.MouseIcon = Main.Command2.Picture
            Form8.SetFocus
        Case 9
            Form9.MouseIcon = Main.Command2.Picture
            Form9.SetFocus
        Case 10
            Form10.MouseIcon = Main.Command2.Picture
            Form10.SetFocus
        Case 11
            Form11.MouseIcon = Main.Command2.Picture
            Form11.SetFocus
        Case 12
            Form12.MouseIcon = Main.Command2.Picture
            Form12.SetFocus
        Case 13
            Form13.MouseIcon = Main.Command2.Picture
            Form13.SetFocus
    End Select
End If
End Sub

Public Sub Prad()
If intro.klm <> 20 Then
    If intro.klm2 > 0 Then
        Select Case intro.fnam
            Case 1
                Form1.MouseIcon = Main.Command7.Picture
                Form1.SetFocus
            Case 2
                Form2.MouseIcon = Main.Command7.Picture
                Form2.SetFocus
            Case 3
                Form3.MouseIcon = Main.Command7.Picture
                Form3.SetFocus
            Case 4
                Form4.MouseIcon = Main.Command7.Picture
                Form4.SetFocus
            Case 5
                Form5.MouseIcon = Main.Command7.Picture
                Form5.SetFocus
            Case 6
                Form6.MouseIcon = Main.Command7.Picture
                Form6.SetFocus
            Case 7
                Form7.MouseIcon = Main.Command7.Picture
                Form7.SetFocus
            Case 8
                Form8.MouseIcon = Main.Command7.Picture
                Form8.SetFocus
            Case 9
                Form9.MouseIcon = Main.Command7.Picture
                Form9.SetFocus
            Case 10
                Form10.MouseIcon = Main.Command7.Picture
                Form10.SetFocus
            Case 11
                Form11.MouseIcon = Main.Command7.Picture
                Form11.SetFocus
            Case 12
                Form12.MouseIcon = Main.Command7.Picture
                Form12.SetFocus
            Case 13
                Form13.MouseIcon = Main.Command2.Picture
                Form13.SetFocus
        End Select
        intro.klm = intro.klm2
    End If
End If
End Sub

Public Sub Sumka()
    If intro.klm <> 20 Then
        Sumk.Show
    End If
End Sub

Public Sub optc()
    If intro.klm <> 20 Then
        Opt.Show
    End If
End Sub
