VERSION 5.00
Begin VB.Form Aptek 
   BorderStyle     =   4  'Fixed ToolWindow
   Caption         =   "Аптэкарша"
   ClientHeight    =   3600
   ClientLeft      =   45
   ClientTop       =   285
   ClientWidth     =   4320
   ControlBox      =   0   'False
   LinkTopic       =   "Form10"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   Moveable        =   0   'False
   ScaleHeight     =   3600
   ScaleWidth      =   4320
   ShowInTaskbar   =   0   'False
   StartUpPosition =   2  'CenterScreen
   Begin VB.CommandButton Command1 
      Caption         =   "Вітаміны за 38р."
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
      Top             =   840
      Width           =   4095
   End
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
      TabIndex        =   3
      Top             =   3120
      Width           =   2055
   End
   Begin VB.CommandButton Command3 
      Caption         =   "Снатворнае за 59р."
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
      Caption         =   "Асперын за 48р."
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
Attribute VB_Name = "Aptek"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private kosht As Integer


Private Sub Command1_Click()
    kosht = 38
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form9.Image1.Visible = False
        Sumk.Image11.Visible = True
        Sumk.grosh = Sumk.grosh - 38
        Command1.Enabled = False
    End If
End Sub

Private Sub Command2_Click()
    kosht = 38
    If kosht > Sumk.grosh Then
        MsgBox "Нехапае грошай"
    Else
        Form9.Image2.Visible = False
        Sumk.Image12.Visible = True
        Sumk.grosh = Sumk.grosh - 38
        Command2.Enabled = False
    End If
End Sub

Private Sub Command3_Click()
    MsgBox prompt:="Толькі па рэцэпту", Title:="Аптэкарша"
End Sub

Private Sub Command7_Click()
    MsgBox prompt:="Дзякуй за пакупку", Title:="Аптэкарша"
    Form9.Enabled = True
    Hide
    Main.Visible = True
End Sub
