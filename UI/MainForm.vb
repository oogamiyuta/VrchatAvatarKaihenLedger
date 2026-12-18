Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private ReadOnly _control As LedgerControl

    Public Sub New()
        Text = Strings.T("app_title") & " (" & Edition.EditionName & ")"
        Width = 1180
        Height = 760
        MinimumSize = New Size(900, 600)
        StartPosition = FormStartPosition.CenterScreen
        _control = New LedgerControl(New LedgerStore(), Edition.IsPro)
        Controls.Add(_control)
        ' 無料版のみ自社広告バナー(通信なし・「広告」明示)。有料版には載せない。
        If Not Edition.IsPro Then
            Dim items As New List(Of HouseAdItem)()
            items.Add(New HouseAdItem(Strings.T("ad_pro"), "https://yuta-vtuber.booth.pm/"))
            items.AddRange(HouseAds.CommonItems())
            Controls.Add(New HouseAdBanner(items))
        End If
        AddHandler _control.DataChanged, Sub(s, e) Text = Strings.T("app_title") & " (" & Edition.EditionName & ")"
    End Sub

    Public Sub LoadDemoData()
        _control.LoadDemoData()
    End Sub
End Class
