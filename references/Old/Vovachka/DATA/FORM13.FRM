VERSION 5.00
Begin VB.Form Form13 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   LinkTopic       =   "Form13"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form13.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   10
      Left            =   1080
      Top             =   0
   End
   Begin VB.Timer Timer3 
      Enabled         =   0   'False
      Interval        =   500
      Left            =   720
      Top             =   0
   End
   Begin VB.Timer Timer2 
      Enabled         =   0   'False
      Interval        =   600
      Left            =   360
      Top             =   0
   End
   Begin VB.Timer Timer1 
      Enabled         =   0   'False
      Interval        =   40
      Left            =   0
      Top             =   0
   End
   Begin VB.Image Image2 
      Height          =   1650
      Left            =   1920
      Picture         =   "Form13.frx":28612
      Top             =   3840
      Visible         =   0   'False
      Width           =   1650
   End
   Begin VB.Image Image1 
      Height          =   2250
      Left            =   120
      Picture         =   "Form13.frx":2FEF8
      Top             =   3240
      Visible         =   0   'False
      Width           =   2250
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   7680
      Picture         =   "Form13.frx":37175
      Top             =   3960
      Width           =   645
   End
   Begin VB.Label Label16 
      BackStyle       =   0  'Transparent
      Height          =   2175
      Left            =   7800
      TabIndex        =   15
      Top             =   3840
      Width           =   495
   End
   Begin VB.Label Label15 
      BackStyle       =   0  'Transparent
      Height          =   495
      Left            =   6720
      TabIndex        =   14
      Top             =   840
      Width           =   495
   End
   Begin VB.Label Label14 
      BackStyle       =   0  'Transparent
      Height          =   615
      Left            =   6600
      TabIndex        =   13
      Top             =   1320
      Width           =   1695
   End
   Begin VB.Label Label13 
      BackStyle       =   0  'Transparent
      Height          =   495
      Left            =   6600
      TabIndex        =   12
      Top             =   1920
      Width           =   1695
   End
   Begin VB.Label Label12 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   6720
      TabIndex        =   11
      Top             =   2400
      Width           =   1575
   End
   Begin VB.Label Label11 
      BackStyle       =   0  'Transparent
      Height          =   2415
      Left            =   4200
      TabIndex        =   10
      Top             =   0
      Width           =   375
   End
   Begin VB.Label Label10 
      BackStyle       =   0  'Transparent
      Height          =   1935
      Left            =   0
      TabIndex        =   9
      Top             =   0
      Width           =   855
   End
   Begin VB.Label Label9 
      BackStyle       =   0  'Transparent
      Height          =   2415
      Left            =   840
      TabIndex        =   8
      Top             =   0
      Width           =   3375
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   2415
      Left            =   4560
      TabIndex        =   7
      Top             =   0
      Width           =   2055
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   0
      TabIndex        =   6
      Top             =   1920
      Width           =   855
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   495
      Left            =   4440
      TabIndex        =   5
      Top             =   3360
      Width           =   855
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   975
      Left            =   840
      TabIndex        =   4
      Top             =   2400
      Width           =   4455
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   1095
      Left            =   5280
      TabIndex        =   3
      Top             =   2760
      Width           =   1455
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   375
      Left            =   3480
      TabIndex        =   2
      Top             =   3480
      Width           =   975
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   1935
      Left            =   0
      TabIndex        =   1
      Top             =   3480
      Width           =   3495
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   2175
      Left            =   3480
      TabIndex        =   0
      Top             =   3840
      Width           =   4335
   End
End
Attribute VB_Name = "Form13"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private VovY As Integer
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
    intro.fnam = 13
    If Form12.zdoh = 1 Then
        Timer4.Enabled = True
    End If
End Sub

Private Sub Image1_Click()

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
                    
                    Opt.Unall3
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
                
            End Select
          Case 15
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
                    Opt.Unall3
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
                
            End Select
    End Select
End Sub

Private Sub Label1_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
            Else
            If intro.klm = 2 Then
                MsgBox "Мне не трэба пясок"
            End If
    End If
End Sub

Private Sub Label1_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 3500
        VovY = Y + 3980
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label10_Click()
    Select Case intro.klm
        Case 2
            MsgBox "На гэту страху могуць залезцi: шампанзе, арангутанг i, мабыць, Антон, але не я"
        Case 3
            MsgBox "Дзедава хата"
    End Select
End Sub

Private Sub Label11_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Згнiла яшчэ у 1971!!! Цiкава, колькi мне тады было?"
        Case 3
            MsgBox "Самаробная тэлевiзiйная антэна, згнiушая у 1971 годзе"
    End Select
End Sub

Private Sub Label12_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Не думаю, што адарву гэту штанкецiну"
        Case 3
            MsgBox "Вясковы плот"
    End Select
End Sub

Private Sub Label13_Click()
    Select Case intro.klm
        Case 1
            MsgBox "Не пайду гуляць на поле"
        Case 3
            MsgBox "Палi, палi..."
    End Select
End Sub

Private Sub Label14_Click()
    Select Case intro.klm
        Case 1
            MsgBox "У кустах сядзiць Антон са стрэльбай и страляе усiх..."
        Case 3
            MsgBox "Антэк-Гура!!!"
    End Select
End Sub

Private Sub Label15_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Калi звалюся - !@#$%"
        Case 3
            MsgBox "Чорная вежа Антэк-Гурская"
    End Select
End Sub

Private Sub Label16_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
    Else
        If intro.klm = 2 Then
            MsgBox "Мне не трэба пясок"
        Else
            If intro.klm = 1 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 8000
                VovY = 5000
                Timer2.Enabled = True
                Timer1.Enabled = True
                intro.klm = 20
                Form13.MouseIcon = Opt.Image2.Picture
            End If
        End If
    End If
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Дзедау падворак"
            Else
            If intro.klm = 2 Then
                MsgBox "Трава ужо скошана"
            End If
    End If
End Sub

Private Sub Label2_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 20
        VovY = Y + 3380
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Дзедау падворак"
            Else
            If intro.klm = 2 Then
                MsgBox "Трава ужо скошана"
            End If
    End If
End Sub

Private Sub Label3_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 3500
        VovY = Y + 3380
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label4_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
            Else
            If intro.klm = 2 Then
                MsgBox "Мне не трэба пясок"
            End If
    End If
End Sub


Private Sub Label5_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Не думаю, што адарву гэту штанкецiну"
        Case 3
            MsgBox "Паеушы курэй, сука з'ела кветкi"
    End Select
End Sub

Private Sub Label6_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
            Else
            If intro.klm = 2 Then
                MsgBox "Мне не трэба пясок"
            End If
    End If
End Sub

Private Sub Label7_Click()
    If intro.klm = 3 Then
        MsgBox "Уваход у хату"
            Else
            If intro.klm = 2 Then
                MsgBox "Не магу iсцi да дзеда з бабай без скальпа сукi"
            End If
    End If
End Sub

Private Sub Label8_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Палапаць хату - цiкавая прапанова"
        Case 3
            MsgBox "Дзедава хата"
    End Select
End Sub

Private Sub Label9_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Палапаць хату - цiкавая прапанова"
        Case 3
            MsgBox "Дзедава хата"
    End Select
End Sub

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer1.Enabled = False
        intro.klm = 1
        Form11.MouseIcon = Main.Command1.Picture
        Form13.MouseIcon = Main.Command1.Picture
        Form11.Show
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
    Timer4.Enabled = False
    Image1.Visible = True
        Image2.Visible = True
        MsgBox prompt:="Ну дзякуй, Валодзя, я ведаў, ты гэта зможаш", Title:="Дзед"
        If Sumk.Image5.Visible = True Then
            MsgBox prompt:="Але ж які  маладзец: і глебца прывёз", Title:="Баба"
        End If
        MsgBox prompt:="Віншую, вы прайшлі вовачку!", Title:="Канец гульні"
        Unload Sumk
        Opt.Show
        Opt.Ispl = 0
        Opt.Unall3
End Sub
