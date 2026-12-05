VERSION 5.00
Object = "{831FDD16-0C5C-11D2-A9FC-0000F8754DA1}#2.0#0"; "MSCOMCTL.OCX"
Begin VB.Form Opt 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Опцыі"
   ClientHeight    =   5445
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   5910
   ControlBox      =   0   'False
   LinkTopic       =   "Form5"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   Moveable        =   0   'False
   ScaleHeight     =   5445
   ScaleWidth      =   5910
   StartUpPosition =   2  'CenterScreen
   Begin VB.CheckBox Check1 
      Caption         =   "Музыка ў гульні"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   330
      Left            =   2280
      TabIndex        =   14
      ToolTipText     =   "Пастаў влажок для музыкі"
      Top             =   3240
      Value           =   1  'Checked
      Width           =   2895
   End
   Begin MSComctlLib.Slider Slider2 
      Height          =   510
      Left            =   2280
      TabIndex        =   10
      ToolTipText     =   "Настрой гучнасць музыкі"
      Top             =   2400
      Width           =   3135
      _ExtentX        =   5530
      _ExtentY        =   900
      _Version        =   393216
      Min             =   -1000
      Max             =   2000
      SelStart        =   1000
      TickFrequency   =   100
      Value           =   1000
   End
   Begin MSComctlLib.Slider Slider1 
      Height          =   510
      Left            =   2280
      TabIndex        =   6
      ToolTipText     =   "Настрой вовачкаву хуткасць"
      Top             =   1320
      Width           =   3135
      _ExtentX        =   5530
      _ExtentY        =   900
      _Version        =   393216
      LargeChange     =   50
      SmallChange     =   10
      Min             =   40
      Max             =   490
      SelStart        =   200
      TickFrequency   =   10
      Value           =   200
   End
   Begin VB.TextBox Text1 
      Alignment       =   2  'Center
      Appearance      =   0  'Flat
      BackColor       =   &H80000000&
      BorderStyle     =   0  'None
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   24
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   720
      Locked          =   -1  'True
      TabIndex        =   5
      Text            =   "Вовачка"
      Top             =   0
      Width           =   4455
   End
   Begin VB.CommandButton Command5 
      Caption         =   "У гульню"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   735
      Left            =   120
      TabIndex        =   4
      Top             =   3600
      Width           =   1455
   End
   Begin VB.CommandButton Command4 
      Caption         =   "Выхад"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   735
      Left            =   120
      TabIndex        =   3
      Top             =   4560
      Width           =   1455
   End
   Begin VB.CommandButton Command3 
      Caption         =   "Загрузіць"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   735
      Left            =   120
      TabIndex        =   2
      Top             =   2640
      Width           =   1455
   End
   Begin VB.CommandButton Command2 
      Caption         =   "Захаваць"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   735
      Left            =   120
      TabIndex        =   1
      Top             =   1680
      Width           =   1455
   End
   Begin VB.CommandButton Command1 
      Caption         =   "Новая Гульня"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   735
      Left            =   120
      TabIndex        =   0
      Top             =   720
      Width           =   1455
   End
   Begin VB.Image Image1 
      Height          =   480
      Left            =   1680
      Picture         =   "Opt.frx":0000
      Top             =   4920
      Visible         =   0   'False
      Width           =   480
   End
   Begin VB.Image Image2 
      Height          =   480
      Left            =   2160
      Picture         =   "Opt.frx":030A
      Top             =   4920
      Visible         =   0   'False
      Width           =   480
   End
   Begin VB.Label Label6 
      Caption         =   "Max"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   5400
      TabIndex        =   13
      Top             =   2400
      Width           =   375
   End
   Begin VB.Label Label5 
      Caption         =   "Min"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   1920
      TabIndex        =   12
      Top             =   2400
      Width           =   375
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Caption         =   "Гучнасць музыкі"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   2880
      TabIndex        =   11
      Top             =   2040
      Width           =   2295
   End
   Begin VB.Label Label3 
      Caption         =   "Min"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   5400
      TabIndex        =   9
      Top             =   1320
      Width           =   495
   End
   Begin VB.Label Label2 
      Caption         =   "Max"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   1920
      TabIndex        =   8
      Top             =   1320
      Width           =   495
   End
   Begin VB.Label Label1 
      Caption         =   "Хуткасць Вовачкі"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   2760
      TabIndex        =   7
      Top             =   960
      Width           =   2535
   End
End
Attribute VB_Name = "Opt"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Public Ispl As Byte
Private Sub Command1_Click()
    Unall
    Unload Sumk
    Load Zagr1
    Zagr1.Show
    Hide
    Ispl = 1
    intro.score = 0
End Sub

Private Sub Command2_Click()
    If Ispl = 1 Then
        Zaho.Show
    Else
        MsgBox "Што ты збіраешся захоўваць"
    End If
End Sub

Private Sub Command3_Click()
    Zagr.Show
End Sub

Private Sub Command4_Click()
    Dim slot1 As String
    Dim slot2 As String
    Dim slot3 As String
    slot1 = Zaho.Label1.Caption
    slot2 = Zaho.Label2.Caption
    slot3 = Zaho.Label3.Caption
    'DeleteSetting App.Title, "saves"
    SaveSetting App.Title, "Saves", "slot1", slot1
    SaveSetting App.Title, "Saves", "slot2", slot2
    SaveSetting App.Title, "Saves", "slot3", slot3
    End
End Sub

Private Sub Command5_Click()
    If Ispl = 1 Then
        Select Case intro.fnam
            Case 1
                Form1.SetFocus
            Case 2
                Form2.SetFocus
            Case 3
                Form3.SetFocus
            Case 4
                Form4.SetFocus
            Case 5
                Form5.SetFocus
            Case 6
                Form6.SetFocus
            Case 7
                Form7.SetFocus
            Case 8
                Form8.SetFocus
            Case 9
                Form9.SetFocus
            Case 10
                Form10.SetFocus
            Case 11
                Form11.SetFocus
            Case 12
                Form12.SetFocus
            Case 13
                Form13.SetFocus
        End Select
        Hide
    Else
        MsgBox "Ты ж не гуляеш"
    End If
End Sub

Public Sub Unall()
    Unload Form1
    Unload Form2
    Unload Form3
    Unload Form4
    Unload Main
    'Unload Sumk
    Unload Dedlist
End Sub


Public Sub Unall2()
    Unload Form5
    Unload Form6
    Unload Form7
    Unload Form8
    Unload Form9
    Unload Form10
    Unload Krama
    Unload Main
    Unload Dedlist
    Unload Pryp
    Unload Aptek
    
End Sub
Public Sub Unall3()
    Unload Form11
    Unload Form12
    Unload Form13
    Unload Dedlist
End Sub
    

