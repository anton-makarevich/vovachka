VERSION 5.00
Begin VB.Form Form2 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   KeyPreview      =   -1  'True
   LinkTopic       =   "Form2"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form2.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer5 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   40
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
      Interval        =   40
      Left            =   0
      Top             =   0
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   375
      Left            =   2160
      TabIndex        =   6
      Top             =   2520
      Width           =   735
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   7200
      Picture         =   "Form2.frx":65E8
      Top             =   4320
      Width           =   645
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   255
      Left            =   960
      TabIndex        =   5
      Top             =   2160
      Width           =   255
   End
   Begin VB.Image Image2 
      Height          =   735
      Left            =   460
      Picture         =   "Form2.frx":92C1
      Top             =   1410
      Visible         =   0   'False
      Width           =   630
   End
   Begin VB.Image Image1 
      Height          =   480
      Left            =   2400
      Picture         =   "Form2.frx":AA68
      Top             =   3720
      Width           =   480
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   3255
      Left            =   7560
      TabIndex        =   4
      Top             =   1560
      Width           =   735
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   1695
      Left            =   240
      TabIndex        =   3
      Top             =   4320
      Width           =   7335
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   735
      Left            =   480
      TabIndex        =   2
      Top             =   1440
      Width           =   495
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   1335
      Left            =   1200
      TabIndex        =   1
      Top             =   2520
      Width           =   2175
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   3615
      Left            =   3720
      TabIndex        =   0
      Top             =   720
      Width           =   3495
   End
End
Attribute VB_Name = "Form2"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private VovY As Integer
Private mal As Byte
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
    intro.fnam = 2
    Image3.ZOrder (0)
    If intro.klm = 2 Then
        Form2.MouseIcon = Main.Command2.Picture
    End If
    'intro.fnam = "Form2"
End Sub

Private Sub Image1_Click()
    If intro.klm = 3 Then
        MsgBox "Mалаток"
            Else
            If intro.klm = 2 Then
                If intro.osumk = 0 Then
                    MsgBox "Можа і спатрэбіцца, але ў руках я яго насіць не буду"
                Else
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = 2900
                    VovY = 4320
                    Timer2.Enabled = True
                    Timer1.Enabled = True
                    intro.klm = 20
                    Form2.MouseIcon = Opt.Image2.Picture
                    
                End If
            End If
    End If
End Sub

Private Sub Image2_Click()
    If intro.klm = 3 Then
        MsgBox "Лямпа"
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
        MsgBox "Шафа з вопраткай"
            Else
            If intro.klm = 2 Then
                MsgBox "Я не голы"
            Else
                If intro.klm = 4 Then
                    MsgBox "Навошта Ламаць сваю шафу?"
                End If
            End If
    End If
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Наш з Сашкам стол"
        Else
            If intro.klm = 2 Then
                MsgBox "Цягнуць стол у Вароні!? Я не здужаю"
            Else
                If intro.klm = 4 Then
                    MsgBox "Стол у нас адзін, а вучыцца яшчэ доўга"
                End If
            End If
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Лямпа"
    Else
        If intro.klm = 4 Then
            MsgBox "Трэба быць асцярожным: гэта штука са шкла"
        End If
    End If
End Sub

Private Sub Label4_Click()
    If intro.klm = 3 Then
        MsgBox "Падлога"
            Else
            If intro.klm = 2 Then
                MsgBox "Ленолеум не аддзіраецца"
            End If
    End If
End Sub

Private Sub Label4_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 200
        VovY = Y + 4320
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label5_Click()
    If intro.klm = 3 Then
        MsgBox "Прыхожка"
        Else
            If intro.klm = 2 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 7535
                VovY = 5500
                Timer2.Enabled = True
                Timer4.Enabled = True
                intro.klm = 20
                Form2.MouseIcon = Opt.Image2.Picture
            End If
    End If
End Sub

Private Sub Label6_Click()
    If intro.klm = 2 Then
        If Form2.Image2.Visible = False Then
            Timer2.Interval = Opt.Slider1.Value
            Timer3.Interval = Opt.Slider1.Value
            VovX = 1100
            VovY = 4320
            Timer2.Enabled = True
            Timer5.Enabled = True
            intro.klm = 20
            Form2.MouseIcon = Opt.Image2.Picture
        Else
            MsgBox "Навошта запальваць лямпу, едучы ў вёску?"
        End If
    End If
End Sub

Private Sub Label7_Click()
    If intro.klm = 3 Then
        MsgBox "Сашка любіць кніжкі"
            Else
            If intro.klm = 2 Then
                MsgBox "Што, што а чытаць я не буду, асабліва гэта"
                Else
                If intro.klm = 14 Then
                    If mal = 0 Then
                        MsgBox "Я намаляваў Сашку у яго ж кніжцы, гы-гы-гы"
                        mal = 1
                    Else
                        MsgBox "Хопіць займацца ерундой"
                    End If
                End If
            End If
    End If
End Sub

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsitem.Play DSBPLAY_DEFAULT
        Timer1.Enabled = False
        intro.klm = 2
        Form2.MouseIcon = Main.Command2.Picture
        Sumk.Image2.Visible = True
        Form2.Image1.Visible = False
    End If
End Sub

Private Sub Timer2_Timer()
    If Form2.Image3.Left + 0.5 * Form2.Image3.Width > VovX Then
        Form2.Image3.Left = Form2.Image3.Left - 100
        If intro.cnum = 0 Then
            Form2.Image3.Picture = intro.Image1.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form2.Image3.Picture = intro.Image2.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form2.Image3.Picture = intro.Image3.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form2.Image3.Picture = intro.Image4.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form2.Image3.Picture = intro.Image5.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Form2.Image3.Left = Form2.Image3.Left + 100
        If intro.cnum = 0 Then
            Form2.Image3.Picture = intro.Image6.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form2.Image3.Picture = intro.Image7.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form2.Image3.Picture = intro.Image8.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form2.Image3.Picture = intro.Image9.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form2.Image3.Picture = intro.Image10.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Form2.Image3.Left + 0.5 * Form2.Image3.Width - VovX < 101 And Form2.Image3.Left + 0.5 * Form2.Image3.Width - VovX > -101 Then
        Form2.Image3.Left = VovX - 0.5 * Form2.Image3.Width
        Form2.Timer2.Enabled = False
        Form2.Timer3.Enabled = True
    End If
End Sub

Private Sub Timer3_Timer()
    If Form2.Image3.Top + 0.9 * Form2.Image3.Height > VovY Then
        Form2.Image3.Top = Form2.Image3.Top - 60
        If intro.cnum = 0 Then
            Form2.Image3.Picture = intro.Image11.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form2.Image3.Picture = intro.Image12.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form2.Image3.Picture = intro.Image13.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form2.Image3.Picture = intro.Image14.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form2.Image3.Picture = intro.Image15.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Form2.Image3.Top = Form2.Image3.Top + 60
        If intro.cnum = 0 Then
            Form2.Image3.Picture = intro.Image16.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Form2.Image3.Picture = intro.Image17.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Form2.Image3.Picture = intro.Image18.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Form2.Image3.Picture = intro.Image19.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Form2.Image3.Picture = intro.Image20.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Form2.Image3.Top + 0.9 * Form2.Image3.Height - VovY < 75 And Form2.Image3.Top + 0.9 * Form2.Image3.Height - VovY > -75 Then
        Form2.Image3.Top = VovY - 0.9 * Form2.Image3.Height
        Form2.Image3.Picture = intro.Image21.Picture
        Form2.Timer3.Enabled = False
    End If
End Sub

Private Sub Timer4_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer4.Enabled = False
        intro.klm = 2
        Form2.MouseIcon = Main.Command2.Picture
        Form1.Show
        Hide
    End If
End Sub

Private Sub Timer5_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer5.Enabled = False
        intro.klm = 2
        Form2.MouseIcon = Main.Command2.Picture
        Form2.Image2.Visible = True
        MsgBox "Паца-Ваца сказаў эканоміць святло!"
    End If
End Sub

'Private Sub Timer6_Timer()
    'If Timer2.Enabled = False And Timer3.Enabled = False Then
        'intro.dsitem.Play DSBPLAY_DEFAULT
        'Timer6.Enabled = False
        'intro.klm = 2
        'Form2.MouseIcon = Main.Command2.Picture
        'Sumk.Image14.Visible = True
        'Form2.Image4.Visible = False
    'End If
'End Sub
