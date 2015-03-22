VERSION 5.00
Begin VB.Form Dedlist 
   BorderStyle     =   4  'Fixed ToolWindow
   Caption         =   "Ліст ад дзеда"
   ClientHeight    =   3195
   ClientLeft      =   45
   ClientTop       =   285
   ClientWidth     =   4725
   ControlBox      =   0   'False
   LinkTopic       =   "Form3"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   ScaleHeight     =   3195
   ScaleWidth      =   4725
   ShowInTaskbar   =   0   'False
   StartUpPosition =   2  'CenterScreen
   Begin VB.CommandButton Command1 
      Caption         =   "У гульню"
      Height          =   375
      Left            =   240
      TabIndex        =   1
      Top             =   2760
      Width           =   4215
   End
   Begin VB.TextBox Text1 
      Height          =   2535
      Left            =   240
      Locked          =   -1  'True
      MultiLine       =   -1  'True
      TabIndex        =   0
      Text            =   "Dedlist.frx":0000
      Top             =   120
      Width           =   4215
   End
End
Attribute VB_Name = "Dedlist"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit

Private Sub Command1_Click()
    If intro.fnam = 1 Then
        Form1.Enabled = True
        Form1.SetFocus
    End If
    Unload Me
End Sub

