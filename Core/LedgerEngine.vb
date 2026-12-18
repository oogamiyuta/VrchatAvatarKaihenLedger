Imports System
Imports System.Collections.Generic
Imports System.Linq

' ロジック層(UI非依存)。削除・上書き系は呼び出し側でプレビュー確認し、
' ここでは元に戻す(undo)用スナップショットを必ず積む。
Public Class LedgerEngine
    Public Property Data As LedgerData
    Private ReadOnly _undoStack As New Stack(Of String)()

    Public Shared ReadOnly Categories As String() = {"outfit", "gimmick", "hair", "shader", "other"}

    Public Sub New(data As LedgerData)
        Me.Data = If(data, New LedgerData())
    End Sub

    Public ReadOnly Property CanUndo As Boolean
        Get
            Return _undoStack.Count > 0
        End Get
    End Property

    Private Sub PushUndo()
        _undoStack.Push(LedgerStore.Serialize(Data))
        ' 無制限に溜めない
        If _undoStack.Count > 50 Then
            Dim items = _undoStack.ToArray()
            _undoStack.Clear()
            For i = Math.Min(49, items.Length - 1) To 0 Step -1
                _undoStack.Push(items(i))
            Next
        End If
    End Sub

    Public Function Undo() As Boolean
        If _undoStack.Count = 0 Then Return False
        Data = LedgerStore.Deserialize(_undoStack.Pop())
        Return True
    End Function

    ' URLは手入力・貼り付けのみ。形式検証だけで、取得・スクレイピングはしない。
    Public Shared Function ValidateManualUrl(url As String) As String
        If String.IsNullOrWhiteSpace(url) Then Return Nothing
        Dim uri As Uri = Nothing
        If Not Uri.TryCreate(url.Trim(), UriKind.Absolute, uri) OrElse
           (uri.Scheme <> "https" AndAlso uri.Scheme <> "http") Then
            Return "商品URLは http:// または https:// で始まるURLを貼り付けてください(自動取得はしません)"
        End If
        Return Nothing
    End Function

    Public Function AddAvatar(name As String, memo As String, boothUrl As String) As AvatarEntry
        Dim err = ValidateAvatar(name, boothUrl, Nothing)
        If err IsNot Nothing Then Throw New ArgumentException(err)
        PushUndo()
        Dim a As New AvatarEntry With {
            .Name = name.Trim(), .Memo = If(memo, ""), .BoothUrl = If(boothUrl, "").Trim()}
        Data.Avatars.Add(a)
        Return a
    End Function

    Public Sub UpdateAvatar(id As String, name As String, memo As String, boothUrl As String)
        Dim a = FindAvatar(id)
        If a Is Nothing Then Throw New ArgumentException("アバターが見つかりません")
        Dim err = ValidateAvatar(name, boothUrl, id)
        If err IsNot Nothing Then Throw New ArgumentException(err)
        PushUndo()
        a.Name = name.Trim()
        a.Memo = If(memo, "")
        a.BoothUrl = If(boothUrl, "").Trim()
    End Sub

    Private Function ValidateAvatar(name As String, boothUrl As String, excludeId As String) As String
        If String.IsNullOrWhiteSpace(name) Then Return "アバター名を入力してください"
        If Data.Avatars.Any(Function(x) x.Id <> excludeId AndAlso
                            String.Equals(x.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)) Then
            Return "同名のアバターが既にあります"
        End If
        Return ValidateManualUrl(boothUrl)
    End Function

    ' 削除プレビュー用: 影響件数を返す(UIはこれを表示して確認する)
    Public Function AvatarDeletePreview(id As String) As String
        Dim a = FindAvatar(id)
        If a Is Nothing Then Return ""
        Dim count = Data.Records.Where(Function(r) r.AvatarId = id).Count()
        Return a.Name & " / " & Strings.T("records_count") & ": " & count.ToString()
    End Function

    Public Sub DeleteAvatar(id As String)
        Dim a = FindAvatar(id)
        If a Is Nothing Then Return
        PushUndo()
        Data.Records.RemoveAll(Function(r) r.AvatarId = id)
        Data.Avatars.Remove(a)
    End Sub

    Public Function FindAvatar(id As String) As AvatarEntry
        Return Data.Avatars.FirstOrDefault(Function(x) x.Id = id)
    End Function

    Public Function AvatarName(id As String) As String
        Dim a = FindAvatar(id)
        Return If(a Is Nothing, "(削除済み)", a.Name)
    End Function

    Public Function AddRecord(avatarId As String, recordedAt As DateTime, category As String,
                              itemName As String, itemVersion As String, memo As String,
                              uploaded As Boolean, boothUrl As String) As ModificationRecord
        Dim err = ValidateRecord(avatarId, category, itemName, boothUrl)
        If err IsNot Nothing Then Throw New ArgumentException(err)
        PushUndo()
        Dim r As New ModificationRecord With {
            .AvatarId = avatarId, .RecordedAt = recordedAt, .Category = category,
            .ItemName = itemName.Trim(), .ItemVersion = If(itemVersion, "").Trim(),
            .Memo = If(memo, ""), .Uploaded = uploaded, .BoothUrl = If(boothUrl, "").Trim()}
        Data.Records.Add(r)
        Return r
    End Function

    Public Sub UpdateRecord(id As String, avatarId As String, recordedAt As DateTime, category As String,
                            itemName As String, itemVersion As String, memo As String,
                            uploaded As Boolean, boothUrl As String)
        Dim r = Data.Records.FirstOrDefault(Function(x) x.Id = id)
        If r Is Nothing Then Throw New ArgumentException("改変記録が見つかりません")
        Dim err = ValidateRecord(avatarId, category, itemName, boothUrl)
        If err IsNot Nothing Then Throw New ArgumentException(err)
        PushUndo()
        r.AvatarId = avatarId
        r.RecordedAt = recordedAt
        r.Category = category
        r.ItemName = itemName.Trim()
        r.ItemVersion = If(itemVersion, "").Trim()
        r.Memo = If(memo, "")
        r.Uploaded = uploaded
        r.BoothUrl = If(boothUrl, "").Trim()
    End Sub

    Private Function ValidateRecord(avatarId As String, category As String,
                                    itemName As String, boothUrl As String) As String
        If FindAvatar(avatarId) Is Nothing Then Return "アバターを選択してください"
        If String.IsNullOrWhiteSpace(itemName) Then Return "衣装/ギミック名を入力してください"
        If Not Categories.Contains(category) Then Return "分類が不正です"
        Return ValidateManualUrl(boothUrl)
    End Function

    Public Function RecordDeletePreview(id As String) As String
        Dim r = Data.Records.FirstOrDefault(Function(x) x.Id = id)
        If r Is Nothing Then Return ""
        Return r.RecordedAt.ToString("yyyy-MM-dd HH:mm") & " / " & AvatarName(r.AvatarId) &
               " / " & Strings.CategoryLabel(r.Category) & " / " & r.ItemName &
               If(String.IsNullOrEmpty(r.ItemVersion), "", " " & r.ItemVersion)
    End Function

    Public Sub DeleteRecord(id As String)
        Dim r = Data.Records.FirstOrDefault(Function(x) x.Id = id)
        If r Is Nothing Then Return
        PushUndo()
        Data.Records.Remove(r)
    End Sub

    ' 一覧・検索。uploadedFilter: Nothing=すべて, True=済み, False=未
    Public Function Search(keyword As String, avatarId As String,
                           uploadedFilter As Boolean?) As List(Of ModificationRecord)
        Dim q = Data.Records.AsEnumerable()
        If Not String.IsNullOrEmpty(avatarId) Then
            q = q.Where(Function(r) r.AvatarId = avatarId)
        End If
        If uploadedFilter.HasValue Then
            q = q.Where(Function(r) r.Uploaded = uploadedFilter.Value)
        End If
        If Not String.IsNullOrWhiteSpace(keyword) Then
            Dim k = keyword.Trim()
            q = q.Where(Function(r) r.ItemName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                     r.Memo.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                     r.ItemVersion.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                     AvatarName(r.AvatarId).IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)
        End If
        Return q.OrderByDescending(Function(r) r.RecordedAt).ToList()
    End Function

    Public Function StatsText() As String
        Dim uploaded = Data.Records.Where(Function(r) r.Uploaded).Count()
        Return "アバター " & Data.Avatars.Count.ToString() & " / 改変記録 " &
               Data.Records.Count.ToString() & " / アップロード済み " & uploaded.ToString()
    End Function
End Class
