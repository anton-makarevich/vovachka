VERSION 5.00
Begin VB.Form Pryp 
   BorderStyle     =   4  'Fixed ToolWindow
   Caption         =   "Аптэкарша"
   ClientHeight    =   3585
   ClientLeft      =   45
   ClientTop       =   285
   ClientWidth     =   4320
   ControlBox      =   0   'False
   LinkTopic       =   "Form10"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   Moveable        =   0   'False
   ScaleHeight     =   3585
   ScaleWidth      =   4320
   ShowInTaskbar   =   0   'False
   StartUpPosition =   2  'CenterScreen
   Begin VB.CommandButton Command7 
      Caption         =   "Нікуды"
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
      TabIndex        =   4
      Top             =   3120
      Width           =   2055
   End
   Begin VB.CommandButton Command1 
      Caption         =   "У Савічы за 56р."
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
      Top             =   840
      Width           =   4095
   End
   Begin VB.CommandButton Command3 
      Caption         =   "У Поці за 52р."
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
      Top             =   2280
      Width           =   4095
   End
   Begin VB.CommandButton Command2 
      Caption         =   "У Вароні за 54р."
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
      Top             =   1560
      Width           =   4095
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Caption         =   "       Куды паедзем ?"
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
Attribute VB_Name = "Pryp"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private kosht As Integer


Private Sub Command1_Click()
    kosht = 56
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form10.Image1.Visible = True
        Form10.Autobus
        Form10.Kuded = 2
        Sumk.grosh = Sumk.grosh - 56
        Command1.Enabled = False
        Hide
    End If
End Sub

Private Sub Command2_Click()
    kosht = 54
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form10.Image1.Visible = True
        Form10.Autobus
        Form10.Kuded = 1
        Sumk.grosh = Sumk.grosh - 54
        Command2.Enabled = False
        Hide
    End If
End Sub

Private Sub Command3_Click()
    kosht = 52
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form10.Image1.Visible = True
        Form10.Autobus
        Form10.Kuded = 2
        Sumk.grosh = Sumk.grosh - 52
        Command2.Enabled = False
        Hide
    End If
End Sub

Private Sub Command7_Click()
    'MsgBox prompt:="we", Title:="Аптэкарша"
    Form10.Enabled = True
    Hide
    Main.Visible = True
End Sub
