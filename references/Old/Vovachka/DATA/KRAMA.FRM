VERSION 5.00
Begin VB.Form Krama 
   BorderStyle     =   4  'Fixed ToolWindow
   Caption         =   "Прадаўшчыца"
   ClientHeight    =   5745
   ClientLeft      =   45
   ClientTop       =   285
   ClientWidth     =   4320
   ControlBox      =   0   'False
   LinkTopic       =   "Form9"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   ScaleHeight     =   5745
   ScaleWidth      =   4320
   ShowInTaskbar   =   0   'False
   StartUpPosition =   1  'CenterOwner
   Begin VB.CommandButton Command7 
      Caption         =   "Больш нічога"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   12
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   1200
      TabIndex        =   7
      Top             =   5280
      Width           =   2055
   End
   Begin VB.CommandButton Command6 
      Caption         =   "Калбасу за 45р."
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   13.5
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   120
      TabIndex        =   6
      Top             =   4440
      Width           =   4095
   End
   Begin VB.CommandButton Command5 
      Caption         =   "Гарэлку за 38р."
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   13.5
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   120
      TabIndex        =   5
      Top             =   3720
      Width           =   4095
   End
   Begin VB.CommandButton Command4 
      Caption         =   "Колу за 34р."
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   13.5
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   120
      TabIndex        =   4
      Top             =   3000
      Width           =   4095
   End
   Begin VB.CommandButton Command3 
      Caption         =   "Малако за 29р."
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   13.5
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   120
      TabIndex        =   3
      Top             =   2280
      Width           =   4095
   End
   Begin VB.CommandButton Command2 
      Caption         =   "Батон за 27р."
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   13.5
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   120
      TabIndex        =   2
      Top             =   1560
      Width           =   4095
   End
   Begin VB.CommandButton Command1 
      Caption         =   "Хлеб за 19р."
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   13.5
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   120
      TabIndex        =   1
      Top             =   840
      Width           =   4095
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Caption         =   "Што будзеш купляць?"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   18
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   120
      TabIndex        =   0
      Top             =   0
      Width           =   4095
   End
End
Attribute VB_Name = "Krama"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private kosht As Integer

Private Sub Command1_Click()
    kosht = 19
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form8.Image1.Visible = False
        Sumk.Image5.Visible = True
        Sumk.grosh = Sumk.grosh - 19
        Command1.Enabled = False
    End If
End Sub

Private Sub Command2_Click()
    kosht = 27
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form8.Image2.Visible = False
        Sumk.Image6.Visible = True
        Sumk.grosh = Sumk.grosh - 27
        Krama.Command2.Enabled = False
    End If
End Sub

Private Sub Command3_Click()
    kosht = 29
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form8.Image6.Visible = False
        Sumk.Image7.Visible = True
        Sumk.grosh = Sumk.grosh - 29
        Krama.Command3.Enabled = False
    End If
End Sub

Private Sub Command4_Click()
    kosht = 34
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form8.Image4.Visible = False
        Sumk.Image8.Visible = True
        Sumk.grosh = Sumk.grosh - 34
        Krama.Command4.Enabled = False
    End If
End Sub

Private Sub Command5_Click()
    kosht = 30
    If kosht > Sumk.grosh Then
        MsgBox prompt:="Не прадаём гарэлку дзецям", Title:="Прадаўшчыца"
    Else
        MsgBox prompt:="Наогул то мы не прадаём гарэлку дзецям, але калі ёсць грошы дык прадам табе мой асабісты самагон за 30р.", Title:="Прадаўшчыца"
        Sumk.Image10.Visible = True
        Sumk.grosh = Sumk.grosh - 30
        Krama.Command5.Enabled = False
    End If
End Sub

Private Sub Command6_Click()
    kosht = 45
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form8.Image8.Visible = False
        Sumk.Image9.Visible = True
        Sumk.grosh = Sumk.grosh - 45
        Krama.Command6.Enabled = False
    End If
End Sub

Private Sub Command7_Click()
    MsgBox prompt:="Дзякуй за пакупку", Title:="Прадаўшчыца"
    Form8.Enabled = True
    Hide
    Main.Visible = True
End Sub
