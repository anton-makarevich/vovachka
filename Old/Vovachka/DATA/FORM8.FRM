VERSION 5.00
Begin VB.Form Form8 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   LinkTopic       =   "Form8"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form8.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer6 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   1800
      Top             =   0
   End
   Begin VB.Timer Timer5 
      Enabled         =   0   'False
      Interval        =   50
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   2000
      Left            =   1080
      Top             =   0
   End
   Begin VB.Timer Timer3 
      Enabled         =   0   'False
      Left            =   720
      Top             =   0
   End
   Begin VB.Timer Timer2 
      Enabled         =   0   'False
      Left            =   360
      Top             =   0
   End
   Begin VB.Timer Timer1 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   0
      Top             =   0
   End
   Begin VB.Image Image8 
      Height          =   480
      Left            =   6480
      Picture         =   "Form8.frx":7E21
      Top             =   3510
      Width           =   480
   End
   Begin VB.Image Image5 
      Height          =   2610
      Left            =   7080
      Picture         =   "Form8.frx":812B
      Top             =   480
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Image Image7 
      Height          =   1950
      Left            =   560
      Picture         =   "Form8.frx":A02B
      Top             =   820
      Visible         =   0   'False
      Width           =   660
   End
   Begin VB.Image Image6 
      Height          =   480
      Left            =   4560
      Picture         =   "Form8.frx":BD7C
      Top             =   1360
      Width           =   480
   End
   Begin VB.Image Image4 
      Height          =   480
      Left            =   5160
      Picture         =   "Form8.frx":C086
      Top             =   1365
      Width           =   480
   End
   Begin VB.Label Label12 
      BackStyle       =   0  'Transparent
      Caption         =   " Калбасы"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   -1  'True
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   4920
      TabIndex        =   11
      Top             =   3720
      Width           =   1335
   End
   Begin VB.Label Label11 
      BackStyle       =   0  'Transparent
      Caption         =   "   Напіткі"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   9.75
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   4920
      TabIndex        =   10
      Top             =   600
      Width           =   1335
   End
   Begin VB.Label Label10 
      BackStyle       =   0  'Transparent
      Caption         =   "      Хлеб"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   9.75
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   2280
      TabIndex        =   9
      Top             =   600
      Width           =   1335
   End
   Begin VB.Label Label9 
      BackStyle       =   0  'Transparent
      Height          =   735
      Left            =   1920
      TabIndex        =   8
      Top             =   2040
      Width           =   495
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   615
      Left            =   1080
      TabIndex        =   7
      Top             =   2520
      Width           =   855
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   2055
      Left            =   480
      TabIndex        =   6
      Top             =   720
      Width           =   615
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   3375
      Left            =   0
      TabIndex        =   5
      Top             =   1560
      Width           =   375
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   1215
      Left            =   240
      TabIndex        =   4
      Top             =   4680
      Width           =   7935
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   375
      Left            =   3000
      TabIndex        =   3
      Top             =   1560
      Width           =   495
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   375
      Left            =   2040
      TabIndex        =   2
      Top             =   1560
      Width           =   975
   End
   Begin VB.Image Image2 
      Height          =   480
      Left            =   3480
      Picture         =   "Form8.frx":C390
      Top             =   1500
      Width           =   480
   End
   Begin VB.Image Image1 
      Height          =   480
      Left            =   1560
      Picture         =   "Form8.frx":C69A
      Top             =   1485
      Width           =   480
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   855
      Left            =   6000
      TabIndex        =   1
      Top             =   1080
      Width           =   255
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   855
      Left            =   3960
      TabIndex        =   0
      Top             =   3240
      Width           =   3975
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   0
      Picture         =   "Form8.frx":C9A4
      Top             =   4080
      Width           =   645
   End
End
Attribute VB_Name = "Form8"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private VovY As Integer
Private MentX As Integer
Private numk As Byte
Private VovX As Integer

Private Sub Form_KeyPress(KeyAscii As Integer)
    Select Case KeyAscii
        Case 50
            Main.ruka
        Case 51
            Main.Naga
        Case 52
            Main.Prad
        Case 53
            Main.Sumka
        Case 49
            Main.Voka
        Case 54
            Main.optc
    End Select
End Sub

Private Sub Form_Paint()
    intro.fnam = 8
End Sub

Private Sub Image1_Click()
    If intro.klm = 3 Then
        MsgBox "Хлеб"
            Else
            If intro.klm = 2 Then
                MsgBox "Каб купіць трэба звярнуцца да прадаўца"
            End If
    End If
End Sub

Private Sub Image2_Click()
    If intro.klm = 3 Then
        MsgBox "Батон"
            Else
            If intro.klm = 2 Then
                MsgBox "Каб купіць трэба звярнуцца да прадаўца"
            End If
    End If
End Sub

Private Sub Image3_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Я схапіў сябе за ..."
        Case 3
            MsgBox "Гэта ж Я!"
        Case 4
            intro.dsbol.Play DSBPLAY_DEFAULT
            Select Case intro.zdar
                Case 0
                    MsgBox "А-а-я-я-яй!!! Я стаў інвалідам"
                    intro.zdar = 1
                Case 1
                    MsgBox "А-а-я-я-яй!!! Мне зусім дрэнна"
                    intro.zdar = 2
                Case 2
                    intro.InitDMusic
                    intro.PlayMidi "5.mid"
                    MsgBox prompt:="Вовачка здзейсніў суіцыд", Title:="Канец гульні"
                    Opt.Unall2
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
            End Select
    End Select
End Sub

Private Sub Image4_Click()
    If intro.klm = 3 Then
        MsgBox "Кола"
            Else
            If intro.klm = 2 Then
                MsgBox "Каб купіць трэба звярнуцца да прадаўца"
            End If
    End If
End Sub

Private Sub Image5_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Мент!!! Трэба уцікаць"
        Case 2
            MsgBox "Думаю, што ў рукапашную шанцы невялікія"
        Case 10
            intro.dsalarm.Stop
            Timer5.Enabled = False
            Timer2.Enabled = False
            Timer3.Enabled = False
            Main.Command7.Picture = LoadPicture("")
            Sumk.Image10.Visible = False
            Form8.MouseIcon = Main.Command1.Picture
            intro.klm = 1
            MsgBox prompt:="Вось дзякуй я якраз шукаў дзе б выпіць", Title:="Мент"
    End Select
End Sub

Private Sub Image6_Click()
    If intro.klm = 3 Then
        MsgBox "Малако"
            Else
            If intro.klm = 2 Then
                MsgBox "Дзедава малако нашмат лепш"
            End If
    End If
End Sub

Private Sub Image7_Click()
    If intro.klm = 3 Then
        MsgBox "Мая работа !!!"
            Else
            If intro.klm = 2 Then
                MsgBox "Не думаю, што я гэта парамантую"
            End If
    End If
End Sub

Private Sub Image8_Click()
    If intro.klm = 3 Then
        MsgBox "Тут ляжаць калбасы"
            Else
            If intro.klm = 2 Then
                MsgBox "Каб купіць трэба звярнуцца да прадаўца"
            End If
    End If
End Sub

Private Sub Label1_Click()
    If intro.klm = 3 Then
        MsgBox "Тут ляжаць калбасы"
            Else
            If intro.klm = 2 Then
                MsgBox "Каб купіць трэба звярнуцца да прадаўца"
            End If
    End If
End Sub

Private Sub Label10_Click()
    If intro.klm = 3 Then
        MsgBox "Напісана які тавар тут прадаецца"
            Else
            If intro.klm = 2 Then
                MsgBox "Гэты надпіс нельга купіць"
            End If
    End If
End Sub

Private Sub Label11_Click()
    If intro.klm = 3 Then
        MsgBox "Напісана які тавар тут прадаецца"
            Else
            If intro.klm = 2 Then
                MsgBox "Гэты надпіс нельга купіць"
            End If
    End If
End Sub

Private Sub Label12_Click()
    If intro.klm = 3 Then
        MsgBox "Напісана які тавар тут прадаецца"
            Else
            If intro.klm = 2 Then
                MsgBox "Гэты надпіс нельга купіць"
            End If
    End If
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Гарэлка"
            Else
            If intro.klm = 2 Then
                MsgBox "Навошта яна мне? У дзеда ёсць самагон"
            End If
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Хлеб"
            Else
            If intro.klm = 2 Then
                MsgBox "Каб купіць трэба звярнуцца да прадаўца"
            End If
    End If
End Sub

Private Sub Label4_Click()
    If intro.klm = 3 Then
        MsgBox "Батон"
            Else
            If intro.klm = 2 Then
                MsgBox "Каб купіць трэба звярнуцца да прадаўца"
            End If
    End If
End Sub

Private Sub Label5_Click()
    If intro.klm = 3 Then
        MsgBox "Падлга крамы"
            Else
            If intro.klm = 2 Then
                MsgBox "Гэта не цырк, каб хадзіць на руках"
            End If
    End If
End Sub

Private Sub Label5_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 250
        VovY = Y + 4620
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label6_Click()
    If intro.klm = 3 Then
        MsgBox "Выхад на вуліцу"
        Else
            If intro.klm = 2 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 200
                VovY = 5000
                Timer2.Enabled = True
                Timer1.Enabled = True
                intro.klm = 20
                Form8.MouseIcon = Opt.Image2.Picture
            End If
        End If
End Sub

Private Sub Label7_Click()
    If intro.klm = 3 Then
        MsgBox "Акно на вуліцу"
    End If
End Sub

Private Sub Label8_Click()
    If intro.klm = 3 Then
        MsgBox "Касавы апарат"
            Else
            If intro.klm = 2 Then
                MsgBox "Касірша сама усё падлічыць"
            End If
    End If
End Sub

Private Sub Label9_Click()
    If intro.klm = 3 Then
        MsgBox "Гандлюе тут"
        Else
            If intro.klm = 2 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 2000
                VovY = 4550
                Timer2.Enabled = True
                Timer6.Enabled = True
                intro.klm = 20
                Form8.MouseIcon = Opt.Image2.Picture
            End If
    End If
End Sub

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer1.Enabled = False
        intro.klm = 2
        Form8.MouseIcon = Main.Command2.Picture
        Form6.MouseIcon = Main.Command2.Picture
        Form6.Show
        Hide
    End If
End Sub

Private Sub Timer2_Timer()
If Image3.Left + 0.5 * Image3.Width > VovX Then
        Image3.Left = Image3.Left - 100
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image1.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image2.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image3.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image4.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image5.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Image3.Left = Image3.Left + 100
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image6.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image7.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image8.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image9.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image10.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Image3.Left + 0.5 * Image3.Width - VovX < 101 And Image3.Left + 0.5 * Image3.Width - VovX > -101 Then
        Image3.Left = VovX - 0.5 * Image3.Width
        Timer2.Enabled = False
        Timer3.Enabled = True
    End If
End Sub

Private Sub Timer3_Timer()
    If Image3.Top + 0.9 * Image3.Height > VovY Then
        Image3.Top = Image3.Top - 60
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image11.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image12.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image13.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image14.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image15.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Image3.Top = Image3.Top + 60
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image16.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image17.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image18.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image19.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image20.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Image3.Top + 0.9 * Image3.Height - VovY < 75 And Image3.Top + 0.9 * Image3.Height - VovY > -75 Then
        Image3.Top = VovY - 0.9 * Image3.Height
        Image3.Picture = intro.Image21.Picture
        Timer3.Enabled = False
    End If
End Sub

Private Sub Timer4_Timer()
    Image5.Left = 50
    Image5.Top = 2880
    Image5.Visible = True
    intro.dsment.Play DSBPLAY_DEFAULT
    Timer4.Enabled = False
    Timer5.Enabled = True
    numk = 2
End Sub

Private Sub Timer5_Timer()
    Timer5.Interval = Opt.Slider1.Value
    MentX = Image3.Left
    Timer4.Enabled = False
            If Image5.Left > MentX Then
                Image5.Left = Image5.Left - 100
                Select Case numk
                    Case 1
                        Image5.Picture = intro.Image22.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 2
                        Image5.Picture = intro.Image23.Picture
                        numk = numk + 1
                    Case 3
                        Image5.Picture = intro.Image24.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 4
                        Image5.Picture = intro.Image25.Picture
                        numk = numk + 1
                    Case 5
                        Image5.Picture = intro.Image26.Picture
                        numk = 1
                End Select
            Else
                Image5.Left = Image5.Left + 100
                Select Case numk
                    Case 1
                        Image5.Picture = intro.Image22.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 2
                        Image5.Picture = intro.Image23.Picture
                        numk = numk + 1
                    Case 3
                        Image5.Picture = intro.Image24.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 4
                        Image5.Picture = intro.Image25.Picture
                        numk = numk + 1
                    Case 5
                        Image5.Picture = intro.Image26.Picture
                        numk = 1
                End Select
            End If
            If Image5.Left - MentX < 101 And Image5.Left - MentX > -101 Then
                intro.dsalarm.Stop
                intro.InitDMusic
                intro.PlayMidi "5.mid"
                Timer2.Enabled = False
                Timer3.Enabled = False
                Timer5.Enabled = False
                Form5.Timer5.Enabled = False
                MsgBox prompt:="Наступныя 15 сутак Вовачка правядзе у пастарунку", Title:="Канец гульні"
                Opt.Unall2
                Unload Sumk
                Opt.Show
                Opt.Ispl = 0
            End If
End Sub

Private Sub Timer6_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer6.Enabled = False
        intro.klm = 2
        Image3.Picture = intro.Image13.Picture
        Form8.MouseIcon = Main.Command2.Picture
        Krama.Show
        Main.Visible = False
        Form8.Enabled = False
    End If
End Sub


