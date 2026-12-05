VERSION 5.00
Begin VB.Form Form3 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   KeyPreview      =   -1  'True
   LinkTopic       =   "Form3"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form3.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer7 
      Enabled         =   0   'False
      Interval        =   45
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
   Begin VB.PictureBox Picture1 
      Appearance      =   0  'Flat
      AutoSize        =   -1  'True
      BackColor       =   &H80000005&
      BorderStyle     =   0  'None
      ForeColor       =   &H80000008&
      Height          =   3480
      Left            =   5600
      MousePointer    =   99  'Custom
      Picture         =   "Form3.frx":6BF8
      ScaleHeight     =   3480
      ScaleWidth      =   2370
      TabIndex        =   7
      Top             =   330
      Visible         =   0   'False
      Width           =   2370
      Begin VB.Image Image1 
         Height          =   480
         Left            =   1680
         Picture         =   "Form3.frx":9249
         Top             =   3000
         Width           =   480
      End
      Begin VB.Image Image4 
         Height          =   1245
         Left            =   510
         Picture         =   "Form3.frx":9553
         Top             =   2280
         Width           =   645
      End
      Begin VB.Label Label9 
         BackStyle       =   0  'Transparent
         Height          =   2895
         Left            =   0
         TabIndex        =   9
         Top             =   240
         Width           =   1695
      End
   End
   Begin VB.Label Label11 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   6120
      TabIndex        =   11
      Top             =   4560
      Width           =   1815
   End
   Begin VB.Label Label10 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   0
      TabIndex        =   10
      Top             =   4560
      Width           =   1335
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   6105
      Picture         =   "Form3.frx":C22C
      Top             =   2595
      Width           =   645
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   3375
      Left            =   7200
      TabIndex        =   8
      Top             =   360
      Width           =   735
   End
   Begin VB.Image Image2 
      Height          =   480
      Left            =   3000
      Picture         =   "Form3.frx":EF05
      Top             =   4440
      Width           =   480
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   1335
      Left            =   2760
      TabIndex        =   6
      Top             =   2280
      Width           =   1935
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   735
      Left            =   2880
      TabIndex        =   5
      Top             =   4680
      Width           =   1695
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   855
      Left            =   120
      TabIndex        =   4
      Top             =   3720
      Width           =   8055
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   975
      Left            =   0
      TabIndex        =   3
      Top             =   1800
      Width           =   975
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   735
      Left            =   2400
      TabIndex        =   2
      Top             =   480
      Width           =   735
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   975
      Left            =   4560
      TabIndex        =   1
      Top             =   1080
      Width           =   735
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   3015
      Left            =   5760
      TabIndex        =   0
      Top             =   720
      Width           =   1335
   End
End
Attribute VB_Name = "Form3"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private dver As Byte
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
    intro.fnam = 3
    If intro.klm = 1 Then
        Form3.MouseIcon = Main.Command1.Picture
    End If
End Sub

Private Sub Image1_Click()
    If intro.klm = 3 Then
        MsgBox "Ключ ад дзвярэй на вуліцу"
            Else
            If intro.klm = 2 Then
                If intro.osumk = 0 Then
                    MsgBox "Калі несці ключ у руках, то можна і згубіць"
                Else
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = 7120
                    VovY = 3740
                    Timer2.Enabled = True
                    Timer5.Enabled = True
                    intro.klm = 20
                    Form3.MouseIcon = Opt.Image2.Picture
                End If
            End If
    End If
End Sub

Private Sub Image2_Click()
    If intro.klm = 3 Then
        MsgBox "Кашалёк (мабыць з грашыма)"
            Else
            If intro.klm = 2 Then
                If intro.osumk = 0 Then
                    MsgBox "Калі несці кашалёк у руках, яго могуць адабраць"
                Else
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = 3420
                    VovY = 4500
                    Timer2.Enabled = True
                    Timer6.Enabled = True
                    intro.klm = 20
                    Form3.MouseIcon = Opt.Image2.Picture
                End If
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
                    Opt.Unall
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
            End Select
        Case 5
            MsgBox "Цікава, што я там адамкнуў?"
    End Select
End Sub

Private Sub Image4_Click()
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
                VovX = 6420
                VovY = 3700
                Timer2.Enabled = True
                Timer1.Enabled = True
                intro.klm = 20
                Form3.MouseIcon = Opt.Image2.Picture
            End If
    End If
End Sub

Private Sub Label10_Click()
    If intro.klm = 3 Then
        MsgBox "Падлога"
            Else
            If intro.klm = 2 Then
                MsgBox "Ленолеум не аддзіраецца"
            End If
    End If
End Sub

Private Sub Label10_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        MsgBox "Што я тут забыўся?"
    End If
End Sub

Private Sub Label11_Click()
    If intro.klm = 3 Then
        MsgBox "Падлога"
            Else
            If intro.klm = 2 Then
                MsgBox "Ленолеум не аддзіраецца"
            Else
                If intro.klm = 1 Then
                    MsgBox "Што я тут забыўся?"
                End If
            End If
    End If
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Мой бацька"
            Else
            If intro.klm = 2 Then
                MsgBox "Не буду я яго цягаць"
                Else
                If intro.klm = 4 Then
                    MsgBox "Малаток - не для таго, каб біць бацьку"
                End If
            End If
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Гадзіннік"
    End If
End Sub

Private Sub Label4_Click()
    If intro.klm = 3 Then
        MsgBox "Тэлевізар"
            Else
            If intro.klm = 2 Then
                MsgBox "Няма часу глядзець мульцікі"
                Else
                If intro.klm = 4 Then
                    MsgBox "Тэлевізар адным куском падабаецца мне больш"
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
        VovX = X + 60
        VovY = Y + 3720
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label6_Click()
    If intro.klm = 3 Then
        MsgBox "Гэта стол (на ім сядзяць), ці не?"
            Else
            If intro.klm = 2 Then
                MsgBox "Навошта мне стол?"
            End If
    End If
End Sub

Private Sub Label7_Click()
    If intro.klm = 3 Then
        MsgBox "Стол-кніга"
            Else
            If intro.klm = 2 Then
                MsgBox "Няхай лепш стаіць тут"
            End If
    End If
End Sub

Private Sub Label8_Click()
    If intro.klm = 2 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        VovX = 6420
        VovY = 3740
        Timer2.Enabled = True
        Timer4.Enabled = True
        intro.klm = 20
        Form3.MouseIcon = Opt.Image2.Picture
    End If
End Sub

Private Sub Label9_Click()
    If intro.klm = 2 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        VovX = 6420
        VovY = 3740
        Timer2.Enabled = True
        Timer7.Enabled = True
        intro.klm = 20
        Form3.MouseIcon = Opt.Image2.Picture
    End If
End Sub


Private Sub Picture1_KeyPress(KeyAscii As Integer)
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

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer1.Enabled = False
        intro.klm = 1
        Form3.MouseIcon = Main.Command1.Picture
        Form1.Show
        Hide
    End If
End Sub

Private Sub Timer2_Timer()
    If Image3.Left + 0.5 * Image3.Width > VovX Then
        Image3.Left = Image3.Left - 100
        Image4.Left = Image3.Left - Picture1.Left
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image1.Picture
            Image4.Picture = intro.Image1.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image2.Picture
                Image4.Picture = intro.Image2.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image3.Picture
                    Image4.Picture = intro.Image3.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image4.Picture
                        Image4.Picture = intro.Image4.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image5.Picture
                            Image4.Picture = intro.Image5.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Image3.Left = Image3.Left + 100
        Image4.Left = Image3.Left - Picture1.Left
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image6.Picture
            Image4.Picture = intro.Image6.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image7.Picture
                Image4.Picture = intro.Image7.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image8.Picture
                    Image4.Picture = intro.Image8.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image9.Picture
                        Image4.Picture = intro.Image9.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image10.Picture
                            Image4.Picture = intro.Image10.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Image3.Left + 0.5 * Image3.Width - VovX < 101 And Image3.Left + 0.5 * Image3.Width - VovX > -101 Then
        Image3.Left = VovX - 0.5 * Image3.Width
        Image4.Left = Image3.Left - Picture1.Left
        Timer2.Enabled = False
        Timer3.Enabled = True
    End If
End Sub

Private Sub Timer3_Timer()
    If Image3.Top + 0.9 * Image3.Height > VovY Then
        Image3.Top = Image3.Top - 60
        'Image4.Top = Image4.Top - 60
        Image4.Top = Image3.Top - Picture1.Top
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image11.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image12.Picture
                Image4.Picture = intro.Image12.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image13.Picture
                    Image4.Picture = intro.Image13.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image14.Picture
                        Image4.Picture = intro.Image14.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image15.Picture
                            Image4.Picture = intro.Image15.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Image3.Top = Image3.Top + 60
        'Image4.Top = Image4.Top + 60
        Image4.Top = Image3.Top - Picture1.Top
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image16.Picture
            Image4.Picture = intro.Image16.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image17.Picture
                Image4.Picture = intro.Image17.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image18.Picture
                    Image4.Picture = intro.Image18.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image19.Picture
                        Image4.Picture = intro.Image19.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image20.Picture
                            Image4.Picture = intro.Image20.Picture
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
        Image4.Picture = intro.Image21.Picture
        Image4.Top = Image3.Top - Picture1.Top
        Timer3.Enabled = False
    End If
End Sub

Private Sub Timer4_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer4.Enabled = False
        intro.klm = 2
        Form3.MouseIcon = Main.Command2.Picture
        Form3.Picture1.Visible = True
    End If
End Sub

Private Sub Timer5_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsitem.Play DSBPLAY_DEFAULT
        Timer5.Enabled = False
        intro.klm = 2
        Form3.MouseIcon = Main.Command2.Picture
        Sumk.Image4.Visible = True
        Form3.Image1.Visible = False
    End If
End Sub

Private Sub Timer6_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsitem.Play DSBPLAY_DEFAULT
        Timer6.Enabled = False
        intro.klm = 2
        Form3.MouseIcon = Main.Command2.Picture
        Sumk.Image3.Visible = True
        Form3.Image2.Visible = False
        Sumk.grosh = 150
    End If
End Sub

Private Sub Timer7_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer7.Enabled = False
        intro.dsdver.Play DSBPLAY_DEFAULT
        intro.klm = 2
        Form3.MouseIcon = Main.Command2.Picture
        Form3.Picture1.Visible = False
    End If
End Sub

