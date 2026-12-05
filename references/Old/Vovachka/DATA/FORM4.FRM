VERSION 5.00
Begin VB.Form Form4 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   KeyPreview      =   -1  'True
   LinkTopic       =   "Form4"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form4.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer8 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   2520
      Top             =   0
   End
   Begin VB.Timer Timer7 
      Enabled         =   0   'False
      Interval        =   5000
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
      Interval        =   45
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   1080
      Top             =   0
   End
   Begin VB.Timer Timer3 
      Enabled         =   0   'False
      Interval        =   200
      Left            =   720
      Top             =   0
   End
   Begin VB.Timer Timer2 
      Enabled         =   0   'False
      Interval        =   200
      Left            =   360
      Top             =   0
   End
   Begin VB.Timer Timer1 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   0
      Top             =   0
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   6240
      Picture         =   "Form4.frx":6395
      Top             =   4560
      Width           =   645
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   255
      Left            =   1800
      MouseIcon       =   "Form4.frx":906E
      MousePointer    =   99  'Custom
      TabIndex        =   7
      Top             =   3000
      Visible         =   0   'False
      Width           =   615
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   615
      Left            =   3360
      TabIndex        =   6
      Top             =   1920
      Width           =   375
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   3495
      Left            =   840
      TabIndex        =   5
      Top             =   1080
      Visible         =   0   'False
      Width           =   495
   End
   Begin VB.Image Image1 
      Height          =   3510
      Left            =   860
      Picture         =   "Form4.frx":9378
      Top             =   1060
      Visible         =   0   'False
      Width           =   1905
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   480
      TabIndex        =   4
      Top             =   4320
      Width           =   6975
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   3375
      Left            =   0
      TabIndex        =   3
      Top             =   1080
      Width           =   855
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   3015
      Left            =   1200
      TabIndex        =   2
      Top             =   1200
      Width           =   1575
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   3015
      Left            =   4320
      TabIndex        =   1
      Top             =   1200
      Width           =   1575
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   255
      Left            =   5280
      TabIndex        =   0
      Top             =   5760
      Width           =   2775
   End
End
Attribute VB_Name = "Form4"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private VovY As Integer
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
    intro.fnam = 4
    If intro.klm = 1 Then
        Form4.MouseIcon = Form1.MouseIcon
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
                    Opt.Unall
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
            End Select
        Case 5
            MsgBox "Цікава, што я там адамкнуў?"
    End Select
End Sub

Private Sub Label1_Click()
    If intro.klm = 3 Then
        MsgBox "Прыхожка"
    Else
        If intro.klm = 1 Then
            Timer2.Interval = Opt.Slider1.Value
            Timer3.Interval = Opt.Slider1.Value
            VovX = 6700
            VovY = 5740
            Timer2.Enabled = True
            Timer1.Enabled = True
            intro.klm = 20
            Form4.MouseIcon = Opt.Image2.Picture
        End If
    End If
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Ванна"
            Else
            If intro.klm = 2 Then
                MsgBox "Не буду я мыць рукі"
            Else
                If intro.klm = 5 Then
                    MsgBox "Не зачынена, але рукі я мыць НЕ БУДУ"
                End If
            End If
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Туалет"
            Else
            If intro.klm = 2 Then
                If intro.scau = 0 Then
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = 2640
                    VovY = 4320
                    Timer2.Enabled = True
                    Timer4.Enabled = True
                    intro.klm = 20
                    Form4.MouseIcon = Opt.Image2.Picture
                Else
                    MsgBox "Я ўжо пасцаў"
                End If
            Else
                If intro.klm = 5 Then
                    MsgBox "Не зачынена"
                End If
            End If
    End If
End Sub

Private Sub Label4_Click()
    If intro.klm = 3 Then
        MsgBox "Кухня"
            Else
            If intro.klm = 2 Then
                MsgBox "Павячэраю ў Варонях (сукай)"
            Else
                If intro.klm = 5 Then
                    MsgBox "Не зачынена, але есці не хочацца"
                End If
            End If
    End If
End Sub

Private Sub Label5_Click()
    If intro.klm = 3 Then
        MsgBox "Падлога"
            Else
            If intro.klm = 2 Then
                MsgBox "Ленолеум не аддзіраецца"
            End If
    End If
End Sub

Private Sub Label5_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 420
        VovY = Y + 4320
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label6_Click()
    If intro.klm = 3 Then
        MsgBox "Дзверы"
    Else
        If intro.klm = 2 Then
            Timer2.Interval = Opt.Slider1.Value
            Timer3.Interval = Opt.Slider1.Value
            VovX = 2640
            VovY = 4320
            Timer2.Enabled = True
            Timer5.Enabled = True
            intro.klm = 20
            Form4.MouseIcon = Opt.Image2.Picture
        End If
    End If
End Sub

Private Sub Label7_Click()
    If intro.klm = 3 Then
        MsgBox "Выключацель"
    End If
End Sub

Private Sub Label8_Click()
    Timer2.Interval = Opt.Slider1.Value
    Timer3.Interval = Opt.Slider1.Value
    VovX = 2000
    VovY = 3800
    Timer2.Enabled = True
    Timer6.Enabled = True
    intro.klm = 20
    Form4.MouseIcon = Opt.Image2.Picture
End Sub

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer1.Enabled = False
        intro.klm = 1
        Form4.MouseIcon = Main.Command1.Picture
        Form1.Show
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
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer4.Enabled = False
        intro.klm = 2
        Form4.MouseIcon = Main.Command2.Picture
        Image1.Visible = True
        Label6.Visible = True
        Label8.Visible = True
    End If
End Sub

Private Sub Timer5_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer5.Enabled = False
        intro.klm = 2
        Form4.MouseIcon = Main.Command2.Picture
        Image1.Visible = False
        Label6.Visible = False
        Label8.Visible = False
    End If
End Sub

Private Sub Timer6_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dstual.Play DSBPLAY_DEFAULT
        Timer6.Enabled = False
        Timer7.Enabled = True
        Image3.Picture = intro.Image13.Picture
    End If
End Sub

Private Sub Timer7_Timer()
    VovX = 2000
    VovY = 4700
    Timer2.Enabled = True
    Timer7.Enabled = False
    Timer8.Enabled = True
End Sub

Private Sub Timer8_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer8.Enabled = False
        intro.klm = 1
        Form4.MouseIcon = Main.Command1.Picture
        intro.scau = 1
        Image1.Visible = False
        Label6.Visible = False
        Label8.Visible = False
        MsgBox "Ну вось, цяпер можна і ў дарогу"
    End If
End Sub
