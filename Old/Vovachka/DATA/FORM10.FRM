VERSION 5.00
Begin VB.Form Form10 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   LinkTopic       =   "Form10"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form10.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer9 
      Enabled         =   0   'False
      Interval        =   50
      Left            =   2880
      Top             =   0
   End
   Begin VB.Timer Timer8 
      Enabled         =   0   'False
      Interval        =   5000
      Left            =   2520
      Top             =   0
   End
   Begin VB.Timer Timer7 
      Enabled         =   0   'False
      Interval        =   500
      Left            =   2160
      Top             =   0
   End
   Begin VB.Timer Timer6 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   1800
      Top             =   0
   End
   Begin VB.Timer Timer5 
      Enabled         =   0   'False
      Interval        =   60
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   30
      Left            =   1080
      Top             =   0
   End
   Begin VB.Timer Timer3 
      Enabled         =   0   'False
      Interval        =   55
      Left            =   720
      Top             =   0
   End
   Begin VB.Timer Timer2 
      Enabled         =   0   'False
      Interval        =   50
      Left            =   360
      Top             =   0
   End
   Begin VB.Timer Timer1 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   0
      Top             =   0
   End
   Begin VB.Label Label10 
      BackStyle       =   0  'Transparent
      Height          =   2655
      Left            =   0
      TabIndex        =   9
      Top             =   1680
      Width           =   855
   End
   Begin VB.Label Label9 
      BackStyle       =   0  'Transparent
      Height          =   1935
      Left            =   7320
      TabIndex        =   8
      Top             =   1920
      Width           =   975
   End
   Begin VB.Image Image5 
      Height          =   2610
      Left            =   6120
      Picture         =   "Form10.frx":9484
      Top             =   -240
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Image Image4 
      Height          =   1935
      Left            =   840
      Top             =   1920
      Width           =   1215
   End
   Begin VB.Image Image2 
      Height          =   1935
      Left            =   5880
      Top             =   1920
      Width           =   1455
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   735
      Left            =   3960
      TabIndex        =   7
      Top             =   2280
      Width           =   735
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   7560
      Picture         =   "Form10.frx":B384
      Top             =   3840
      Width           =   645
   End
   Begin VB.Image Image1 
      Height          =   3465
      Left            =   2880
      Picture         =   "Form10.frx":E05D
      Top             =   5760
      Visible         =   0   'False
      Width           =   7425
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   1695
      Left            =   360
      TabIndex        =   6
      Top             =   4080
      Width           =   7575
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   1935
      Left            =   7920
      TabIndex        =   5
      Top             =   3840
      Width           =   375
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Caption         =   " КАСА"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   18
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   3360
      TabIndex        =   4
      Top             =   1680
      Width           =   1215
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Caption         =   "  Прыгарадная"
      Height          =   255
      Left            =   3360
      TabIndex        =   3
      Top             =   1440
      Width           =   1215
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Caption         =   "Інфармацыя"
      Height          =   1575
      Left            =   4800
      TabIndex        =   2
      Top             =   1440
      Width           =   975
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Caption         =   "     Расклад"
      Height          =   1575
      Left            =   2160
      TabIndex        =   1
      Top             =   1440
      Width           =   1095
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Caption         =   "а.п. Кунцаўшчына"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   24
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      ForeColor       =   &H00800000&
      Height          =   495
      Left            =   2040
      TabIndex        =   0
      Top             =   840
      Width           =   3975
   End
End
Attribute VB_Name = "Form10"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Public Kuded As Byte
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
    intro.fnam = 10
    Image1.ZOrder (0)
End Sub



Private Sub Image2_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Чысты плот"
        Case 2
            MsgBox "Не тут я не пералезу"
    End Select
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
    Select Case intro.klm
        Case 3
            MsgBox "Чысты плот"
        Case 2
            MsgBox "Нават калi я i пералезу, мне гэта не дапаможа? Цi я павинен разабрать плот?"
    End Select
End Sub

Private Sub Label1_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Аўтобусны прыпынак"
        Case 2
            MsgBox "Я што падобен на альпініста?"
    End Select
End Sub

Private Sub Label10_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Чысты плот"
        Case 2
            MsgBox "Не тут я не пералезу"
    End Select
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Мой аўтобус хутка прыйдзе"
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Нейкая ахінея аб узросшым сэрвісе ў аўтобусах..."
    End If
End Sub

Private Sub Label4_Click()
    If intro.klm = 3 Then
        MsgBox "Тут можна купіць білеты на вёску"
    End If
End Sub

Private Sub Label5_Click()
    If intro.klm = 3 Then
        MsgBox "Тут можна купіць білеты на вёску"
    End If
End Sub

Private Sub Label6_Click()
    If intro.klm = 3 Then
        MsgBox "Тратуар"
    Else
        If intro.klm = 2 Then
            MsgBox "Не думаю, што я змагу дастаць гэту пліту"
        Else
            If intro.klm = 1 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 8000
                VovY = 5000
                Timer2.Enabled = True
                Timer1.Enabled = True
                intro.klm = 20
                Form10.MouseIcon = Opt.Image2.Picture
            End If
        End If
    End If
End Sub

Private Sub Label7_Click()
    If intro.klm = 3 Then
        MsgBox "Тратуар"
            Else
            If intro.klm = 2 Then
                MsgBox "Не думаю, што я змагу дастаць гэту пліту"
            End If
    End If
End Sub

Private Sub Label7_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 300
        VovY = Y + 4080
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label8_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Тут можна купіць білеты на вёску"
        Case 2
            Timer2.Interval = Opt.Slider1.Value
            Timer3.Interval = Opt.Slider1.Value
            VovX = 4300
            VovY = 4100
            Timer2.Enabled = True
            Timer6.Enabled = True
            intro.klm = 20
            Form10.MouseIcon = Opt.Image2.Picture
        End Select
End Sub

Private Sub Label9_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Напісаў мой сябар Вася (а можа накакаў)"
        Case 2
            MsgBox "Не тут я не пералезу"
    End Select
End Sub

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer1.Enabled = False
        intro.klm = 1
        Form10.MouseIcon = Main.Command1.Picture
        Form5.MouseIcon = Main.Command1.Picture
        Form5.Show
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
    Image5.Left = 7600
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
        Form10.MouseIcon = Main.Command2.Picture
        Pryp.Show
        Main.Visible = False
        Form9.Enabled = False
    End If
End Sub

Private Sub Timer7_Timer()
    Timer7.Interval = Opt.Slider1.Value
            If Image1.Left > 500 Then
                intro.dsaede.Play DSBPLAY_LOOPING
                Image1.Left = Image1.Left - 100
            Else
                Timer8.Interval = 5000
                intro.dsaede.Stop
                intro.dsastop.Play DSBPLAY_LOOPING
                Timer8.Enabled = True
                Timer7.Enabled = False
            End If
End Sub
Public Sub Autobus()
    Image1.Left = 9000
    Image1.Top = 2640
    Timer7.Enabled = True
    intro.klm = 20
    Form10.MouseIcon = Opt.Image2.Picture
    Main.Visible = False
End Sub

Private Sub Timer8_Timer()
    Timer9.Enabled = True
    Image3.Visible = False
    Timer8.Enabled = False
End Sub

Private Sub Timer9_Timer()
    Timer9.Interval = Opt.Slider1.Value
            If Image1.Left > -8000 Then
                intro.dsastop.Stop
                intro.dsaede.Play DSBPLAY_LOOPING
                Image1.Left = Image1.Left - 100
            Else
                Form10.Timer9.Enabled = False
                intro.dsaede.Stop
                If Kuded = 2 Then
                    intro.PlayMidi "5.mid"
                    MsgBox "Вовачка прыехаў у незнаёмую яму вёску і прабадзяўся там да смерці ў 2064 годзе"
                    Opt.Unall2
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
                    Form10.Timer9.Enabled = False
                Else
                    Main.Visible = False
                    Load zagr3
                    zagr3.Show
                    Form10.Timer9.Enabled = False
                End If
            End If
End Sub
