VERSION 5.00
Begin VB.Form Sumk 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Сумка"
   ClientHeight    =   4860
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   6750
   ControlBox      =   0   'False
   LinkTopic       =   "Form3"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   Moveable        =   0   'False
   ScaleHeight     =   4860
   ScaleWidth      =   6750
   StartUpPosition =   2  'CenterScreen
   Begin VB.Frame Frame1 
      BackColor       =   &H00808080&
      Caption         =   "Мае рэчы"
      ForeColor       =   &H0000FFFF&
      Height          =   3975
      Left            =   120
      MousePointer    =   99  'Custom
      TabIndex        =   1
      Top             =   120
      Width           =   6495
      Begin VB.CommandButton Command3 
         Height          =   735
         Left            =   720
         Picture         =   "Sumk.frx":0000
         Style           =   1  'Graphical
         TabIndex        =   3
         ToolTipText     =   "Дзейнічай прадметам"
         Top             =   3240
         Width           =   735
      End
      Begin VB.CommandButton Command2 
         Height          =   735
         Left            =   0
         Picture         =   "Sumk.frx":030A
         Style           =   1  'Graphical
         TabIndex        =   2
         ToolTipText     =   "Паглядзі на прадмет"
         Top             =   3240
         Width           =   735
      End
      Begin VB.Image Image16 
         Height          =   480
         Left            =   1560
         Picture         =   "Sumk.frx":0614
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image15 
         Height          =   165
         Left            =   2880
         Picture         =   "Sumk.frx":091E
         Top             =   1080
         Visible         =   0   'False
         Width           =   1455
      End
      Begin VB.Image Image13 
         Height          =   480
         Left            =   2160
         Picture         =   "Sumk.frx":205B
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image12 
         Height          =   480
         Left            =   2160
         Picture         =   "Sumk.frx":2365
         Top             =   840
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image11 
         Height          =   480
         Left            =   1560
         Picture         =   "Sumk.frx":266F
         Top             =   840
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image10 
         Height          =   480
         Left            =   4080
         Picture         =   "Sumk.frx":2979
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image9 
         Height          =   480
         Left            =   960
         Picture         =   "Sumk.frx":2C83
         Top             =   840
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image8 
         Height          =   480
         Left            =   4800
         Picture         =   "Sumk.frx":2F8D
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image7 
         Height          =   480
         Left            =   240
         Picture         =   "Sumk.frx":3297
         Top             =   960
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image6 
         Height          =   480
         Left            =   3480
         Picture         =   "Sumk.frx":35A1
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image5 
         Height          =   480
         Left            =   3000
         Picture         =   "Sumk.frx":38AB
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image4 
         Height          =   480
         Left            =   2880
         Picture         =   "Sumk.frx":3BB5
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image3 
         Height          =   480
         Left            =   960
         Picture         =   "Sumk.frx":3EBF
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image2 
         Height          =   480
         Left            =   2160
         Picture         =   "Sumk.frx":41C9
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
      Begin VB.Image Image1 
         Height          =   480
         Left            =   240
         Picture         =   "Sumk.frx":44D3
         Top             =   240
         Visible         =   0   'False
         Width           =   480
      End
   End
   Begin VB.CommandButton Command1 
      Caption         =   "Закрыць"
      Height          =   375
      Left            =   120
      TabIndex        =   0
      Top             =   4440
      Width           =   6495
   End
End
Attribute VB_Name = "Sumk"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private rech As Byte
Public curs As Byte
Public son As Byte
Public doc As Byte
Public time1 As Byte
Public time2 As Byte
Public time3 As Byte
Public time4 As Byte
Public time5 As Byte
Public time6 As Byte
Public time7 As Byte
Public time8 As Byte
Public time9 As Byte
Public grosh As Integer

Private Sub Command1_Click()
    Main.Visible = True
    Select Case intro.fnam
        Case 1
            Form1.Enabled = True
            If time1 = 1 Then
                Form1.Timer1.Enabled = True
            End If
            If time2 = 1 Then
                Form1.Timer2.Enabled = True
            End If
            If time3 = 1 Then
                Form1.Timer3.Enabled = True
            End If
            If time4 = 1 Then
                Form1.Timer4.Enabled = True
            End If
            If time5 = 1 Then
                Form1.Timer5.Enabled = True
            End If
            If time6 = 1 Then
                Form1.Timer6.Enabled = True
            End If
            If time7 = 1 Then
                Form1.Timer7.Enabled = True
            End If
            If time8 = 1 Then
                Form1.Timer8.Enabled = True
            End If
            If time9 = 1 Then
                Form1.Timer9.Enabled = True
            End If
            Form1.SetFocus
        Case 2
            Form2.Enabled = True
            Form2.SetFocus
        Case 3
            Form3.Enabled = True
            Form3.SetFocus
        Case 4
            Form4.Enabled = True
            Form4.SetFocus
        Case 5
            Form5.Enabled = True
            If time1 = 1 Then
                Form5.Timer1.Enabled = True
            End If
            If time2 = 1 Then
                Form5.Timer2.Enabled = True
            End If
            If time3 = 1 Then
                Form5.Timer3.Enabled = True
            End If
            If time4 = 1 Then
                Form5.Timer4.Enabled = True
            End If
            If time5 = 1 Then
                Form5.Timer5.Enabled = True
            End If
            If time6 = 1 Then
                Form5.Timer6.Enabled = True
            End If
            Form5.SetFocus
        Case 6
            Form6.Enabled = True
            Form6.SetFocus
        Case 7
            Form7.Enabled = True
            Form7.SetFocus
        Case 8
            Form8.Enabled = True
            Form8.SetFocus
    End Select
    If rech = 1 Then
        Main.Prad
    End If
    Hide
End Sub

Private Sub Command2_Click()
    curs = 1
    rech = 0
    Sumk.Frame1.MouseIcon = Sumk.Command2.Picture
End Sub

Private Sub Command3_Click()
    curs = 2
    rech = 0
    Sumk.Frame1.MouseIcon = Sumk.Command3.Picture
End Sub


Private Sub Form_Paint()
    Main.Visible = False
    curs = 2
    rech = 0
    Frame1.MouseIcon = Sumk.Command3.Picture
    Select Case intro.fnam
        Case 1
            If Form1.Timer1.Enabled = True Then
                time1 = 1
                Form1.Timer1.Enabled = False
            End If
            If Form1.Timer2.Enabled = True Then
                time2 = 1
                Form1.Timer2.Enabled = False
            End If
            If Form1.Timer3.Enabled = True Then
                time3 = 1
                Form1.Timer3.Enabled = False
            End If
            If Form1.Timer4.Enabled = True Then
                time4 = 1
                Form1.Timer4.Enabled = False
            End If
            If Form1.Timer5.Enabled = True Then
                time5 = 1
                Form1.Timer5.Enabled = False
            End If
            If Form1.Timer6.Enabled = True Then
                time6 = 1
                Form1.Timer6.Enabled = False
            End If
            If Form1.Timer7.Enabled = True Then
                time7 = 1
                Form1.Timer7.Enabled = False
            End If
            If Form1.Timer8.Enabled = True Then
                time8 = 1
                Form1.Timer8.Enabled = False
            End If
            If Form1.Timer9.Enabled = True Then
                time9 = 1
                Form1.Timer9.Enabled = False
            End If
            Form1.Enabled = False
        Case 2
            Form2.Enabled = False
        Case 3
            Form3.Enabled = False
        Case 4
            Form4.Enabled = False
        Case 5
            If Form5.Timer1.Enabled = True Then
                time1 = 1
                Form5.Timer1.Enabled = False
            End If
            If Form5.Timer2.Enabled = True Then
                time2 = 1
                Form5.Timer2.Enabled = False
            End If
            If Form5.Timer3.Enabled = True Then
                time3 = 1
                Form5.Timer3.Enabled = False
            End If
            If Form5.Timer4.Enabled = True Then
                time4 = 1
                Form5.Timer4.Enabled = False
            End If
            If Form5.Timer5.Enabled = True Then
                time5 = 1
                Form5.Timer5.Enabled = False
            End If
            If Form5.Timer6.Enabled = True Then
                time6 = 1
                Form5.Timer6.Enabled = False
            End If
            Form5.Enabled = False
        Case 6
            Form6.Enabled = False
        Case 7
            Form7.Enabled = False
        Case 8
            Form8.Enabled = False
End Select
End Sub

Private Sub Image1_Click()
    If curs = 1 Then
        Dedlist.Show
    Else
        If curs = 4 Then
            MsgBox "Ключом я зрабіў маленькую дырачку ў паперы"
        End If
    End If
End Sub

Private Sub Image10_Click()
    Select Case curs
        Case 1
            MsgBox "Прадаўшчыца сама гнала"
        Case 2
            curs = 10
            Sumk.Frame1.MouseIcon = Sumk.Image10
            intro.klm2 = 10
            Main.Command7.Picture = Sumk.Image10.Picture
            rech = 1
        Case 3
            MsgBox "Правільна! Навошта везці ў вёску самагон?"
            intro.dsakno.Play DSBPLAY_DEFAULT
            Image10.Visible = False
    End Select
End Sub

Private Sub Image11_Click()
    Select Case curs
        Case 1
            MsgBox "Вiтамiны - карысна для зароўя"
        Case 2
            curs = 11
            Sumk.Frame1.MouseIcon = Sumk.Image11
            intro.klm2 = 11
            Main.Command7.Picture = Sumk.Image11.Picture
            rech = 1
        
    End Select
End Sub

Private Sub Image12_Click()
    Select Case curs
        Case 1
            MsgBox "Проста асперын..."
        Case 2
            curs = 12
            Sumk.Frame1.MouseIcon = Sumk.Image12
            intro.klm2 = 12
            Main.Command7.Picture = Sumk.Image12.Picture
            rech = 1
        
    End Select
End Sub

Private Sub Image13_Click()
    Select Case curs
        Case 1
            MsgBox "Снатворнае (вельмі моцнае)"
        Case 2
            curs = 13
            Sumk.Frame1.MouseIcon = Sumk.Image13
            intro.klm2 = 13
            Main.Command7.Picture = Sumk.Image13.Picture
            rech = 1
        
    End Select
End Sub



Private Sub Image15_Click()
    Select Case curs
        Case 1
            MsgBox "Палка з вострымi цвякамi"
        Case 2
            curs = 15
            Sumk.Frame1.MouseIcon = Sumk.Image16
            intro.klm2 = 15
            Main.Command7.Picture = Sumk.Image16.Picture
            rech = 1
        
    End Select
End Sub

Private Sub Image2_Click()
        If curs = 1 Then
            MsgBox "Мой малаток"
        Else
            If curs = 2 Then
                curs = 3
                Sumk.Frame1.MouseIcon = Sumk.Image2
                intro.klm2 = 4
                Main.Command7.Picture = Sumk.Image2.Picture
                rech = 1
            End If
        End If
End Sub

Private Sub Image3_Click()
    If curs = 1 Then
        MsgBox prompt:="У мяне ёсць " & grosh & " рублёў", Title:="Вовачка"
    End If
End Sub

Private Sub Image4_Click()
        If curs = 1 Then
            MsgBox "Ключ"
        Else
            If curs = 2 Then
                curs = 4
                Sumk.Frame1.MouseIcon = Sumk.Image4
                intro.klm2 = 5
                Main.Command7.Picture = Sumk.Image4.Picture
                rech = 1
            Else
                If curs = 3 Then
                    MsgBox "Калі, так зрабіць, ключ можа сапсавацца"
                End If
            End If
        End If
End Sub

Private Sub Image5_Click()
    If curs = 1 Then
        MsgBox "Хлеб"
    Else
        If curs = 2 Then
            curs = 5
            Sumk.Frame1.MouseIcon = Sumk.Image5
            intro.klm2 = 6
            Main.Command7.Picture = Sumk.Image5.Picture
            rech = 1
        Else
            If curs = 3 Then
                MsgBox "Хлеб я біць не буду!"
            End If
        End If
    End If
    Select Case curs
        Case 13
            MsgBox "Дзед праспіць карміць свіней, гы-гы"
            Image13.Visible = False
            Main.Command7.Picture = LoadPicture("")
            Sumk.Frame1.MouseIcon = Sumk.Command3.Picture
            curs = 2
            rech = 0
    End Select
End Sub

Private Sub Image6_Click()
    If curs = 1 Then
            MsgBox "Батон"
        Else
            If curs = 2 Then
                curs = 5
                Sumk.Frame1.MouseIcon = Sumk.Image6
                intro.klm2 = 6
                Main.Command7.Picture = Sumk.Image6.Picture
                rech = 1
            Else
                If curs = 3 Then
                    MsgBox "Хлеб я біць не буду!"
                End If
            End If
        End If
End Sub

Private Sub Image7_Click()
    If curs = 1 Then
            MsgBox "Maлако"
        Else
            If curs = 2 Then
                curs = 7
                Sumk.Frame1.MouseIcon = Sumk.Image7
                intro.klm2 = 7
                Main.Command7.Picture = Sumk.Image7.Picture
                rech = 1
            Else
                If curs = 3 Then
                    MsgBox "Правільна! Навошта везці ў вёску малако?"
                    intro.dsakno.Play DSBPLAY_DEFAULT
                    Image7.Visible = False
                End If
            End If
        End If
End Sub

Private Sub Image8_Click()
    Select Case curs
        Case 1
            MsgBox "Кола"
        Case 2
            curs = 8
            Sumk.Frame1.MouseIcon = Sumk.Image8
            intro.klm2 = 8
            Main.Command7.Picture = Sumk.Image8.Picture
            rech = 1
        Case 3
            MsgBox "Бутылка шкляная!!!"
    End Select
End Sub

Private Sub Image9_Click()
    Select Case curs
        Case 1
            If son = 1 Then
                MsgBox "Паўпалкі усыпляючай калбасы"
            Else
                If doc = 1 Then
                    MsgBox "Паўпалкі ""доктарскай"" калбасы"
                Else
                    MsgBox "Паўпалкі калбасы"
                End If
            End If
        Case 2
            curs = 9
            Sumk.Frame1.MouseIcon = Sumk.Image9
            intro.klm2 = 9
            Main.Command7.Picture = Sumk.Image9.Picture
            rech = 1
        Case 3
            MsgBox "Ну і што гэта будзе?"
        Case 13
            son = 1
            MsgBox "Я усабачыў у калбасу усё снатворнае, цяпер у мяне ёсць усыпляючая калбаса"
            Image13.Visible = False
            Sumk.Frame1.MouseIcon = Sumk.Command3.Picture
            Main.Command7.Picture = LoadPicture("")
            curs = 2
            rech = 0
        Case 11
            If doc = 1 Then
                MsgBox "Бухаць дык бухаць, у сэнсе саваць дык саваць, карацей: не калбаса, а кактэйль Молатава..."
            Else
                MsgBox "Я усабачыў у калбасу усе вiтамiны, цяпер у мяне ёсць ""доктарская"" калбаса"
            End If
            doc = 1
            Image11.Visible = False
            Sumk.Frame1.MouseIcon = Sumk.Command3.Picture
            Main.Command7.Picture = LoadPicture("")
            curs = 2
            rech = 0
        Case 12
            If doc = 1 Then
                MsgBox "Бухаць дык бухаць, у сэнсе саваць дык саваць, карацей: не калбаса, а кактэйль Молатава..."
            Else
                MsgBox "Я усабачыў у калбасу увесь асперын, цяпер у мяне ёсць ""доктарская"" калбаса"
            End If
            doc = 1
            Image12.Visible = False
            Sumk.Frame1.MouseIcon = Sumk.Command3.Picture
            Main.Command7.Picture = LoadPicture("")
            curs = 2
            rech = 0
    End Select
End Sub
