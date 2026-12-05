VERSION 5.00
Begin VB.Form Form1 
   BackColor       =   &H80000001&
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   KeyPreview      =   -1  'True
   LinkTopic       =   "Form1"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form1.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer9 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   2880
      Top             =   0
   End
   Begin VB.Timer Timer8 
      Enabled         =   0   'False
      Interval        =   100
      Left            =   2520
      Top             =   0
   End
   Begin VB.Timer Timer7 
      Enabled         =   0   'False
      Interval        =   100
      Left            =   2160
      Top             =   0
   End
   Begin VB.Timer Timer6 
      Enabled         =   0   'False
      Interval        =   100
      Left            =   1800
      Top             =   0
   End
   Begin VB.Timer Timer5 
      Enabled         =   0   'False
      Interval        =   100
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   100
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
      Interval        =   500
      Left            =   0
      Top             =   0
   End
   Begin VB.PictureBox Picture1 
      Appearance      =   0  'Flat
      BackColor       =   &H80000005&
      BorderStyle     =   0  'None
      ForeColor       =   &H80000008&
      Height          =   2255
      Left            =   2880
      Picture         =   "Form1.frx":6E79
      ScaleHeight     =   2250
      ScaleWidth      =   4455
      TabIndex        =   8
      Top             =   1560
      Visible         =   0   'False
      Width           =   4455
      Begin VB.Image Image4 
         Height          =   1245
         Left            =   1320
         Picture         =   "Form1.frx":9223
         Top             =   1200
         Width           =   645
      End
      Begin VB.Label Label11 
         BackStyle       =   0  'Transparent
         Height          =   375
         Left            =   2280
         TabIndex        =   11
         Top             =   360
         Width           =   615
      End
      Begin VB.Label Label10 
         BackStyle       =   0  'Transparent
         Height          =   2295
         Left            =   3360
         TabIndex        =   10
         Top             =   0
         Width           =   1095
      End
      Begin VB.Label Label9 
         BackStyle       =   0  'Transparent
         Height          =   2295
         Left            =   0
         TabIndex        =   9
         Top             =   0
         Width           =   1095
      End
      Begin VB.Image Image1 
         Height          =   480
         Left            =   2040
         Picture         =   "Form1.frx":BEFC
         Top             =   1800
         Width           =   480
      End
   End
   Begin VB.Image Image3 
      Appearance      =   0  'Flat
      Height          =   1245
      Left            =   4080
      Picture         =   "Form1.frx":C206
      Top             =   3720
      Width           =   645
   End
   Begin VB.Image Image2 
      Height          =   480
      Left            =   5040
      Picture         =   "Form1.frx":EEDF
      Top             =   4320
      Width           =   480
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   2295
      Left            =   3840
      TabIndex        =   7
      Top             =   1560
      Width           =   2295
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   3975
      Left            =   0
      TabIndex        =   6
      Top             =   1560
      Width           =   735
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   255
      Left            =   0
      TabIndex        =   5
      Top             =   5760
      Width           =   2175
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   2295
      Left            =   1320
      TabIndex        =   4
      Top             =   1560
      Width           =   2535
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   2895
      Left            =   7440
      TabIndex        =   3
      Top             =   1200
      Width           =   735
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   1215
      Left            =   1200
      TabIndex        =   2
      Top             =   360
      Width           =   6135
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   2295
      Left            =   6120
      TabIndex        =   1
      Top             =   1560
      Width           =   1215
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   1935
      Left            =   960
      TabIndex        =   0
      Top             =   3840
      Width           =   6495
   End
End
Attribute VB_Name = "Form1"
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

Private Sub Form_Load()
    intro.Timer2.Enabled = True
    intro.InitDMusic
    intro.PlayMidi "1.mid"
    
End Sub

Private Sub Form_Paint()
    Image3.ZOrder (0)
    intro.fnam = 1
    If intro.klm = 1 Then
        Form1.MouseIcon = Main.Command1.Picture
    End If
    If intro.klm = 2 Then
        Form1.MouseIcon = Main.Command2.Picture
    End If
    'intro.fnam = "Form1"
End Sub

Private Sub Image1_Click()
    If intro.klm = 3 Then
        MsgBox "Сумка"
        Else
            If intro.klm = 2 Then
                intro.dsitem.Play DSBPLAY_DEFAULT
                Main.Command4.Enabled = True
                Main.Command4.Picture = Opt.Image1.Picture
                intro.osumk = 1
                Form1.Image1.Visible = False
            End If
    End If
End Sub

Private Sub Image2_Click()
    If intro.klm = 3 Then
        MsgBox "Ліст ад дзеда"
            Else
            If intro.klm = 2 Then
                If dver = 0 Then
                    If intro.osumk = 0 Then
                        MsgBox "Я б узяў, каб было куды пакласці"
                    Else
                        Timer2.Interval = Opt.Slider1.Value
                        Timer3.Interval = Opt.Slider1.Value
                        VovX = 4900
                        VovY = 4700
                        Form1.Timer2.Enabled = True
                        Form1.Timer6.Enabled = True
                        intro.klm = 20
                        Form1.MouseIcon = Opt.Image2.Picture
                    End If
                Else
                    MsgBox "Трэба спачатку зачыніць шафу"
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
        MsgBox "Падлога"
            Else
            If intro.klm = 2 Then
                MsgBox "Ленолеум не аддзіраецца"
            End If
    End If
End Sub

Private Sub Label1_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        If dver = 0 Then
            Timer2.Interval = Opt.Slider1.Value
            Timer3.Interval = Opt.Slider1.Value
            Form1.Timer3.Enabled = False
            VovX = X + 900
            VovY = Y + 3840
            Form1.Timer2.Enabled = True
        Else
            MsgBox "Трэба спачатку зачыніць шафу"
        End If
    End If
End Sub

Private Sub Label10_Click()
    If intro.klm = 3 Then
        MsgBox "Дзверы шафы"
        Else
            If intro.klm = 2 Then
                dver = 0
                intro.dsdver.Play DSBPLAY_DEFAULT
                Form1.Picture1.Visible = False
            End If
    End If
End Sub

Private Sub Label11_Click()
    If intro.klm = 3 Then
        MsgBox "Вешалка"
            Else
            If intro.klm = 2 Then
                MsgBox "Навошта яна мне?"
            End If
    End If
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Падобна на тое, што ў гэтай шафе нічога няма"
            Else
            If intro.klm = 2 Then
                MsgBox "Навошта лазіць па пустой шафе?"
            Else
                If intro.klm = 4 Then
                    MsgBox "Навошта Ламаць сваю шафу?"
                End If
            End If
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Розныя каробкі, стары абутак і іншае смецце"
            Else
            If intro.klm = 2 Then
                MsgBox "...высакавата, ды і не патрэбна"
            End If
    End If
End Sub

Private Sub Label4_Click()
    If intro.klm = 3 Then
        MsgBox "Дзверы на вуліцу зачынены"
            Else
            If intro.klm = 2 Then
                MsgBox "Адчыняецца ключом"
            Else
                If intro.klm = 4 Then
                    MsgBox "Замок моцны. Лепей выкарыстаць ключ"
                Else
                    If intro.klm = 5 Then
                        If dver = 0 Then
                            Timer2.Interval = Opt.Slider1.Value
                            Timer3.Interval = Opt.Slider1.Value
                            VovX = 7340
                            VovY = 5000
                            Form1.Timer2.Enabled = True
                            Form1.Timer9.Enabled = True
                            intro.klm = 20
                            Form1.MouseIcon = Opt.Image2.Picture
                        Else
                            MsgBox "Трэба спачатку зачыніць шафу"
                        End If
                    End If
                End If
            End If
    End If
End Sub

Private Sub Label5_Click()
    If intro.klm = 3 Then
        MsgBox "Кухня, ванна, туалет... дарэчы, дарога доўгая"
    Else
        If intro.klm = 1 Then
            If dver = 0 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 2500
                VovY = 3840
                Form1.Timer2.Enabled = True
                Form1.Timer4.Enabled = True
                intro.klm = 20
                Form1.MouseIcon = Opt.Image2.Picture
            Else
                MsgBox "Трэба спачатку зачыніць шафу"
            End If
        End If
    End If
End Sub

Private Sub Label6_Click()
    If intro.klm = 3 Then
        MsgBox "Уваход у вялікі пакой"
        Else
        If intro.klm = 1 Then
            If dver = 0 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 1300
                VovY = 5760
                Form1.Timer2.Enabled = True
                Form1.Timer5.Enabled = True
                intro.klm = 20
                Form1.MouseIcon = Opt.Image2.Picture
            Else
                MsgBox "Трэба спачатку зачыніць шафу"
            End If
        End If
    End If
End Sub

Private Sub Label7_Click()
    If intro.klm = 3 Then
        MsgBox "Мой пакой"
        Else
            If intro.klm = 2 Then
                If dver = 0 Then
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = 940
                    VovY = 5500
                    Form1.Timer2.Enabled = True
                    Form1.Timer8.Enabled = True
                    intro.klm = 20
                    Form1.MouseIcon = Opt.Image2.Picture
                Else
                    MsgBox "Трэба спачатку зачыніць шафу"
                End If
            Else
                If intro.klm = 5 Then
                    MsgBox "Гэтыя дзверы без замка"
                End If
            End If
    End If
End Sub

Private Sub Label8_Click()
    If intro.klm = 3 Then
        MsgBox "Здаецца, тут была сумка"
    Else
        If intro.klm = 2 Then
            dver = 1
            Timer2.Interval = Opt.Slider1.Value
            Timer3.Interval = Opt.Slider1.Value
            VovX = 4500
            VovY = 3840
            Form1.Timer2.Enabled = True
            Form1.Timer7.Enabled = True
            intro.klm = 20
            Form1.MouseIcon = Opt.Image2.Picture
        Else
            If intro.klm = 4 Then
                MsgBox "Навошта Ламаць сваю шафу?"
            End If
        End If
    End If
End Sub

Private Sub Label9_Click()
    If intro.klm = 3 Then
        MsgBox "Дзверы шафы"
        Else
            If intro.klm = 2 Then
                dver = 0
                intro.dsdver.Play DSBPLAY_DEFAULT
                Form1.Picture1.Visible = False
            End If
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
    Form1.Timer1.Enabled = False
    Dedlist.Show
    Form1.Enabled = False
End Sub

Private Sub Timer2_Timer()
    If Form1.Image3.Left + 0.5 * Form1.Image3.Width > VovX Then
        Form1.Image3.Left = Form1.Image3.Left - 100
        If intro.cnum = 0 Then
            Form1.Image3.Picture = intro.Image1.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form1.Image3.Picture = intro.Image2.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form1.Image3.Picture = intro.Image3.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form1.Image3.Picture = intro.Image4.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form1.Image3.Picture = intro.Image5.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Form1.Image3.Left = Form1.Image3.Left + 100
        If intro.cnum = 0 Then
            Form1.Image3.Picture = intro.Image6.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form1.Image3.Picture = intro.Image7.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form1.Image3.Picture = intro.Image8.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form1.Image3.Picture = intro.Image9.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form1.Image3.Picture = intro.Image10.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Form1.Image3.Left + 0.5 * Form1.Image3.Width - VovX < 101 And Form1.Image3.Left + 0.5 * Form1.Image3.Width - VovX > -101 Then
        Form1.Image3.Left = VovX - 0.5 * Form1.Image3.Width
        Form1.Timer2.Enabled = False
        Form1.Timer3.Enabled = True
    End If
End Sub

Private Sub Timer3_Timer()
    If Form1.Image3.Top + 0.9 * Form1.Image3.Height > VovY Then
        Form1.Image3.Top = Form1.Image3.Top - 60
        If intro.cnum = 0 Then
            Form1.Image3.Picture = intro.Image11.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form1.Image3.Picture = intro.Image12.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form1.Image3.Picture = intro.Image13.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form1.Image3.Picture = intro.Image14.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form1.Image3.Picture = intro.Image15.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Form1.Image3.Top = Form1.Image3.Top + 60
        If intro.cnum = 0 Then
            Form1.Image3.Picture = intro.Image16.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form1.Image3.Picture = intro.Image17.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form1.Image3.Picture = intro.Image18.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form1.Image3.Picture = intro.Image19.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form1.Image3.Picture = intro.Image20.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Form1.Image3.Top + 0.9 * Form1.Image3.Height - VovY < 75 And Form1.Image3.Top + 0.9 * Form1.Image3.Height - VovY > -75 Then
        Form1.Image3.Top = VovY - 0.9 * Form1.Image3.Height
        Form1.Image3.Picture = intro.Image21.Picture
        Form1.Timer3.Enabled = False
    End If
End Sub

Private Sub Timer4_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer4.Enabled = False
        intro.klm = 1
        Form1.MouseIcon = Main.Command1.Picture
        Form4.Show
        Hide
    End If
End Sub

Private Sub Timer5_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer5.Enabled = False
        intro.klm = 1
        Form1.MouseIcon = Main.Command1.Picture
        Form3.Show
        Hide
    End If
End Sub

Private Sub Timer6_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsitem.Play DSBPLAY_DEFAULT
        Timer6.Enabled = False
        intro.klm = 2
        Form1.MouseIcon = Main.Command2.Picture
        Sumk.Image1.Visible = True
        Form1.Image2.Visible = False
    End If
End Sub

Private Sub Timer7_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer7.Enabled = False
        intro.klm = 2
        Form1.MouseIcon = Main.Command2.Picture
        Form1.Picture1.Visible = True
    End If
End Sub

Private Sub Timer8_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer8.Enabled = False
        intro.klm = 2
        Form1.MouseIcon = Main.Command2.Picture
        Form2.Show
        Hide
    End If
End Sub

Private Sub Timer9_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer9.Enabled = False
        intro.klm = 2
        Form1.MouseIcon = Main.Command2.Picture
        Load Zagr2
        Zagr2.Show
    End If
End Sub
