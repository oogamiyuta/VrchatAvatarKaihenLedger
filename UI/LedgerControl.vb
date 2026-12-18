Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

' 改変記録の画面(無料版・有料版共通)。ロジックは LedgerEngine 側。
Public Class LedgerControl
    Inherits UserControl

    Public ReadOnly Property Engine As LedgerEngine
    Private ReadOnly _store As LedgerStore
    Private ReadOnly _isPro As Boolean

    Private ReadOnly _searchBox As New TextBox()
    Private ReadOnly _avatarFilter As New ComboBox()
    Private ReadOnly _uploadedFilter As New ComboBox()
    Private ReadOnly _undoButton As New Button()
    Private ReadOnly _langButton As New Button()
    Private ReadOnly _avatarList As New ListBox()
    Private ReadOnly _avatarNameBox As New TextBox()
    Private ReadOnly _avatarMemoBox As New TextBox()
    Private ReadOnly _avatarUrlBox As New TextBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _recordAvatar As New ComboBox()
    Private ReadOnly _datePicker As New DateTimePicker()
    Private ReadOnly _categoryBox As New ComboBox()
    Private ReadOnly _itemBox As New TextBox()
    Private ReadOnly _versionBox As New TextBox()
    Private ReadOnly _uploadedCheck As New CheckBox()
    Private ReadOnly _memoBox As New TextBox()
    Private ReadOnly _recordUrlBox As New TextBox()
    Private ReadOnly _status As New Label()

    Private _selectedAvatarId As String = Nothing
    Private _selectedRecordId As String = Nothing
    Private _labels As New Dictionary(Of String, List(Of Label))()

    Public Event DataChanged As EventHandler

    Public Sub New(store As LedgerStore, isPro As Boolean)
        _store = store
        _isPro = isPro
        Engine = New LedgerEngine(_store.Load())
        Strings.CurrentLanguage = If(Engine.Data.Language = "en", "en", "ja")
        BuildLayout()
        RefreshAll()
    End Sub

    ' デモ/スクリーンショット用ダミーデータ(汎用名のみ、実在の名前は使わない)
    Public Sub LoadDemoData()
        Dim data As New LedgerData With {.Language = Strings.CurrentLanguage}
        Dim a1 As New AvatarEntry With {.Name = "アバターA", .Memo = "メイン改変用(ダミー)"}
        Dim a2 As New AvatarEntry With {.Name = "アバターB", .Memo = "イベント用(ダミー)"}
        data.Avatars.AddRange({a1, a2})
        data.Records.Add(New ModificationRecord With {
            .AvatarId = a1.Id, .RecordedAt = New DateTime(2026, 12, 10, 21, 30, 0),
            .Category = "outfit", .ItemName = "衣装サンプル01", .ItemVersion = "v1.2",
            .Memo = "色改変メモ(ダミー)", .Uploaded = True})
        data.Records.Add(New ModificationRecord With {
            .AvatarId = a1.Id, .RecordedAt = New DateTime(2026, 12, 12, 22, 0, 0),
            .Category = "gimmick", .ItemName = "ギミックサンプル01", .ItemVersion = "v2.0",
            .Memo = "メニュー追加(ダミー)", .Uploaded = True})
        data.Records.Add(New ModificationRecord With {
            .AvatarId = a1.Id, .RecordedAt = New DateTime(2026, 12, 15, 20, 15, 0),
            .Category = "hair", .ItemName = "髪型サンプル01", .ItemVersion = "v1.0",
            .Memo = "アップロード前チェック中(ダミー)", .Uploaded = False})
        data.Records.Add(New ModificationRecord With {
            .AvatarId = a2.Id, .RecordedAt = New DateTime(2026, 12, 16, 19, 0, 0),
            .Category = "shader", .ItemName = "シェーダーサンプル01", .ItemVersion = "v3.1",
            .Memo = "影の濃さ調整(ダミー)", .Uploaded = False})
        Engine.Data = data
        RefreshAll()
    End Sub

    Private Function MakeLabel(key As String) As Label
        Dim l As New Label With {.AutoSize = True, .Margin = New Padding(4, 8, 4, 2)}
        If Not _labels.ContainsKey(key) Then _labels(key) = New List(Of Label)()
        _labels(key).Add(l)
        Return l
    End Function

    Private Function MakeButton(key As String, handler As EventHandler) As Button
        Dim b As New Button With {.AutoSize = True, .Margin = New Padding(4)}
        b.Tag = key
        AddHandler b.Click, handler
        Return b
    End Function

    Private Sub BuildLayout()
        Dock = DockStyle.Fill
        Font = New Font("Yu Gothic UI", 10.0F)

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3}
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        ' 上部: 検索・絞り込み・元に戻す・言語切替
        Dim top As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .WrapContents = True}
        top.Controls.Add(MakeLabel("search"))
        _searchBox.Width = 180
        AddHandler _searchBox.TextChanged, Sub(s, e) RefreshGrid()
        top.Controls.Add(_searchBox)
        top.Controls.Add(MakeLabel("avatar_filter"))
        _avatarFilter.DropDownStyle = ComboBoxStyle.DropDownList
        _avatarFilter.Width = 160
        AddHandler _avatarFilter.SelectedIndexChanged, Sub(s, e) RefreshGrid()
        top.Controls.Add(_avatarFilter)
        top.Controls.Add(MakeLabel("uploaded_filter"))
        _uploadedFilter.DropDownStyle = ComboBoxStyle.DropDownList
        _uploadedFilter.Width = 110
        AddHandler _uploadedFilter.SelectedIndexChanged, Sub(s, e) RefreshGrid()
        top.Controls.Add(_uploadedFilter)
        _undoButton.AutoSize = True
        _undoButton.Tag = "undo"
        AddHandler _undoButton.Click, AddressOf OnUndo
        top.Controls.Add(_undoButton)
        _langButton.AutoSize = True
        _langButton.Tag = "language"
        AddHandler _langButton.Click, AddressOf OnToggleLanguage
        top.Controls.Add(_langButton)
        root.Controls.Add(top, 0, 0)

        ' 中央: 左=アバター、右=記録一覧+編集
        Dim split As New SplitContainer With {.Dock = DockStyle.Fill}
        AddHandler split.SizeChanged, Sub(s2, e2)
                                          Try
                                              If split.Width > 900 AndAlso split.SplitterDistance > 340 Then
                                                  split.SplitterDistance = 300
                                              End If
                                          Catch
                                              ' レイアウト途中の例外は無視する
                                          End Try
                                      End Sub

        Dim left As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 9}
        left.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        left.RowStyles.Add(New RowStyle(SizeType.Percent, 45))
        For i = 2 To 8
            left.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Next
        left.Controls.Add(MakeLabel("avatars"), 0, 0)
        _avatarList.Dock = DockStyle.Fill
        AddHandler _avatarList.SelectedIndexChanged, AddressOf OnAvatarSelected
        left.Controls.Add(_avatarList, 0, 1)
        left.Controls.Add(MakeLabel("avatar_name"), 0, 2)
        _avatarNameBox.Dock = DockStyle.Fill
        left.Controls.Add(_avatarNameBox, 0, 3)
        left.Controls.Add(MakeLabel("avatar_memo"), 0, 4)
        _avatarMemoBox.Dock = DockStyle.Fill
        left.Controls.Add(_avatarMemoBox, 0, 5)
        left.Controls.Add(MakeLabel("booth_url_manual"), 0, 6)
        _avatarUrlBox.Dock = DockStyle.Fill
        left.Controls.Add(_avatarUrlBox, 0, 7)
        Dim avatarButtons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True}
        avatarButtons.Controls.Add(MakeButton("add", AddressOf OnAddAvatar))
        avatarButtons.Controls.Add(MakeButton("update", AddressOf OnUpdateAvatar))
        avatarButtons.Controls.Add(MakeButton("delete", AddressOf OnDeleteAvatar))
        left.Controls.Add(avatarButtons, 0, 8)
        split.Panel1.Controls.Add(left)

        Dim right As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3}
        right.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        right.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        right.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        right.Controls.Add(MakeLabel("records"), 0, 0)
        _grid.Dock = DockStyle.Fill
        _grid.ReadOnly = True
        _grid.AllowUserToAddRows = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.MultiSelect = False
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddHandler _grid.SelectionChanged, AddressOf OnRecordSelected
        right.Controls.Add(_grid, 0, 1)

        Dim edit As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .AutoSize = True}
        edit.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        edit.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        edit.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        edit.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        _recordAvatar.DropDownStyle = ComboBoxStyle.DropDownList
        _recordAvatar.Dock = DockStyle.Fill
        _datePicker.Format = DateTimePickerFormat.Custom
        _datePicker.CustomFormat = "yyyy-MM-dd HH:mm"
        _datePicker.Dock = DockStyle.Fill
        _categoryBox.DropDownStyle = ComboBoxStyle.DropDownList
        _categoryBox.Dock = DockStyle.Fill
        _itemBox.Dock = DockStyle.Fill
        _versionBox.Dock = DockStyle.Fill
        _memoBox.Dock = DockStyle.Fill
        _recordUrlBox.Dock = DockStyle.Fill
        _uploadedCheck.Tag = "uploaded"
        _uploadedCheck.AutoSize = True

        edit.Controls.Add(MakeLabel("avatar_filter"), 0, 0)
        edit.Controls.Add(_recordAvatar, 1, 0)
        edit.Controls.Add(MakeLabel("date"), 2, 0)
        edit.Controls.Add(_datePicker, 3, 0)
        edit.Controls.Add(MakeLabel("category"), 0, 1)
        edit.Controls.Add(_categoryBox, 1, 1)
        edit.Controls.Add(MakeLabel("item_name"), 2, 1)
        edit.Controls.Add(_itemBox, 3, 1)
        edit.Controls.Add(MakeLabel("item_version"), 0, 2)
        edit.Controls.Add(_versionBox, 1, 2)
        edit.Controls.Add(_uploadedCheck, 3, 2)
        edit.Controls.Add(MakeLabel("memo"), 0, 3)
        edit.Controls.Add(_memoBox, 1, 3)
        edit.SetColumnSpan(_memoBox, 3)
        edit.Controls.Add(MakeLabel("booth_url_manual"), 0, 4)
        edit.Controls.Add(_recordUrlBox, 1, 4)
        edit.SetColumnSpan(_recordUrlBox, 3)
        Dim recordButtons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True}
        recordButtons.Controls.Add(MakeButton("add", AddressOf OnAddRecord))
        recordButtons.Controls.Add(MakeButton("update", AddressOf OnUpdateRecord))
        recordButtons.Controls.Add(MakeButton("delete", AddressOf OnDeleteRecord))
        recordButtons.Controls.Add(MakeButton("clear", AddressOf OnClearRecord))
        edit.Controls.Add(recordButtons, 1, 5)
        edit.SetColumnSpan(recordButtons, 3)
        right.Controls.Add(edit, 0, 2)
        split.Panel2.Controls.Add(right)
        root.Controls.Add(split, 0, 1)

        _status.Dock = DockStyle.Fill
        _status.AutoSize = True
        root.Controls.Add(_status, 0, 2)
        Controls.Add(root)
    End Sub

    Public Sub ApplyLanguage()
        For Each kv In _labels
            For Each l In kv.Value
                l.Text = Strings.T(kv.Key)
            Next
        Next
        For Each c As Control In GetAllControls(Me)
            Dim b = TryCast(c, Button)
            If b IsNot Nothing AndAlso b.Tag IsNot Nothing Then b.Text = Strings.T(CStr(b.Tag))
            Dim chk = TryCast(c, CheckBox)
            If chk IsNot Nothing AndAlso chk.Tag IsNot Nothing Then chk.Text = Strings.T(CStr(chk.Tag))
        Next
        RefreshCombos()
        RefreshGrid()
        _status.Text = Engine.StatsText()
    End Sub

    Private Iterator Function GetAllControls(parent As Control) As IEnumerable(Of Control)
        For Each c As Control In parent.Controls
            Yield c
            For Each child In GetAllControls(c)
                Yield child
            Next
        Next
    End Function

    Private Sub RefreshCombos()
        Dim keepFilter = SelectedFilterAvatarId()
        _avatarFilter.Items.Clear()
        _avatarFilter.Items.Add(New ComboItem(Nothing, Strings.T("all")))
        _recordAvatar.Items.Clear()
        For Each a In Engine.Data.Avatars.OrderBy(Function(x) x.Name)
            _avatarFilter.Items.Add(New ComboItem(a.Id, a.Name))
            _recordAvatar.Items.Add(New ComboItem(a.Id, a.Name))
        Next
        _avatarFilter.SelectedIndex = 0
        For i = 0 To _avatarFilter.Items.Count - 1
            If CType(_avatarFilter.Items(i), ComboItem).Id = keepFilter Then
                _avatarFilter.SelectedIndex = i
            End If
        Next
        If _recordAvatar.Items.Count > 0 AndAlso _recordAvatar.SelectedIndex < 0 Then
            _recordAvatar.SelectedIndex = 0
        End If
        If _avatarFilter.SelectedItem IsNot Nothing Then _avatarFilter.Text = _avatarFilter.SelectedItem.ToString()
        If _recordAvatar.SelectedItem IsNot Nothing Then _recordAvatar.Text = _recordAvatar.SelectedItem.ToString()
        Dim keepUp = _uploadedFilter.SelectedIndex
        _uploadedFilter.Items.Clear()
        _uploadedFilter.Items.Add(Strings.T("uploaded_all"))
        _uploadedFilter.Items.Add(Strings.T("uploaded_yes"))
        _uploadedFilter.Items.Add(Strings.T("uploaded_no"))
        _uploadedFilter.SelectedIndex = If(keepUp >= 0, keepUp, 0)
        If _uploadedFilter.SelectedItem IsNot Nothing Then _uploadedFilter.Text = _uploadedFilter.SelectedItem.ToString()
        Dim keepCat = If(_categoryBox.SelectedIndex >= 0, _categoryBox.SelectedIndex, 0)
        _categoryBox.Items.Clear()
        For Each code In LedgerEngine.Categories
            _categoryBox.Items.Add(New ComboItem(code, Strings.CategoryLabel(code)))
        Next
        _categoryBox.SelectedIndex = Math.Min(keepCat, _categoryBox.Items.Count - 1)
        If _categoryBox.SelectedItem IsNot Nothing Then _categoryBox.Text = _categoryBox.SelectedItem.ToString()
    End Sub

    Private Class ComboItem
        Public ReadOnly Id As String
        Private ReadOnly _text As String
        Public Sub New(id As String, text As String)
            Me.Id = id
            _text = text
        End Sub
        Public Overrides Function ToString() As String
            Return _text
        End Function
    End Class

    Private Function SelectedFilterAvatarId() As String
        Dim item = TryCast(_avatarFilter.SelectedItem, ComboItem)
        Return If(item Is Nothing, Nothing, item.Id)
    End Function

    Public Sub RefreshAll()
        RefreshCombos()
        _avatarList.Items.Clear()
        For Each a In Engine.Data.Avatars.OrderBy(Function(x) x.Name)
            _avatarList.Items.Add(New ComboItem(a.Id, a.Name))
        Next
        ApplyLanguage()
    End Sub

    Private Sub RefreshGrid()
        If _grid Is Nothing Then Return
        Dim uploaded As Boolean? = Nothing
        If _uploadedFilter.SelectedIndex = 1 Then uploaded = True
        If _uploadedFilter.SelectedIndex = 2 Then uploaded = False
        Dim rows = Engine.Search(_searchBox.Text, SelectedFilterAvatarId(), uploaded)
        _grid.Columns.Clear()
        _grid.Columns.Add("date", Strings.T("col_date"))
        _grid.Columns.Add("avatar", Strings.T("col_avatar"))
        _grid.Columns.Add("category", Strings.T("col_category"))
        _grid.Columns.Add("item", Strings.T("col_item"))
        _grid.Columns.Add("version", Strings.T("col_version"))
        _grid.Columns.Add("uploaded", Strings.T("col_uploaded"))
        _grid.Columns.Add("memo", Strings.T("col_memo"))
        _grid.Rows.Clear()
        For Each r In rows
            Dim idx = _grid.Rows.Add(
                r.RecordedAt.ToString("yyyy-MM-dd HH:mm"),
                Engine.AvatarName(r.AvatarId),
                Strings.CategoryLabel(r.Category),
                r.ItemName, r.ItemVersion,
                If(r.Uploaded, Strings.T("uploaded_yes"), Strings.T("uploaded_no")),
                r.Memo)
            _grid.Rows(idx).Tag = r.Id
        Next
        _undoButton.Enabled = Engine.CanUndo
        _status.Text = Engine.StatsText()
    End Sub

    Private Sub SaveAndRefresh(message As String)
        Engine.Data.Language = Strings.CurrentLanguage
        _store.Save(Engine.Data)
        RefreshAll()
        _status.Text = message & " / " & Engine.StatsText()
        RaiseEvent DataChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub ShowError(ex As Exception)
        MessageBox.Show(ex.Message, Strings.T("error_title"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub OnToggleLanguage(sender As Object, e As EventArgs)
        Strings.CurrentLanguage = If(Strings.CurrentLanguage = "ja", "en", "ja")
        Engine.Data.Language = Strings.CurrentLanguage
        _store.Save(Engine.Data)
        ApplyLanguage()
        RaiseEvent DataChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub OnUndo(sender As Object, e As EventArgs)
        If Engine.Undo() Then
            _selectedAvatarId = Nothing
            _selectedRecordId = Nothing
            SaveAndRefresh(Strings.T("undone"))
        Else
            _status.Text = Strings.T("nothing_to_undo")
        End If
    End Sub

    Private Sub OnAvatarSelected(sender As Object, e As EventArgs)
        Dim item = TryCast(_avatarList.SelectedItem, ComboItem)
        If item Is Nothing Then Return
        _selectedAvatarId = item.Id
        Dim a = Engine.FindAvatar(item.Id)
        If a Is Nothing Then Return
        _avatarNameBox.Text = a.Name
        _avatarMemoBox.Text = a.Memo
        _avatarUrlBox.Text = a.BoothUrl
    End Sub

    Private Sub OnAddAvatar(sender As Object, e As EventArgs)
        Try
            Dim a = Engine.AddAvatar(_avatarNameBox.Text, _avatarMemoBox.Text, _avatarUrlBox.Text)
            _selectedAvatarId = a.Id
            SaveAndRefresh(Strings.T("saved"))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub OnUpdateAvatar(sender As Object, e As EventArgs)
        If _selectedAvatarId Is Nothing Then Return
        Try
            Engine.UpdateAvatar(_selectedAvatarId, _avatarNameBox.Text,
                                _avatarMemoBox.Text, _avatarUrlBox.Text)
            SaveAndRefresh(Strings.T("saved"))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub OnDeleteAvatar(sender As Object, e As EventArgs)
        If _selectedAvatarId Is Nothing Then Return
        ' 削除プレビュー必須
        Dim preview = Engine.AvatarDeletePreview(_selectedAvatarId)
        Dim answer = MessageBox.Show(
            Strings.T("confirm_delete_avatar") & vbCrLf & vbCrLf & preview,
            Strings.T("confirm_delete_title"),
            MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
        If answer <> DialogResult.OK Then Return
        Engine.DeleteAvatar(_selectedAvatarId)
        _selectedAvatarId = Nothing
        SaveAndRefresh(Strings.T("saved"))
    End Sub

    Private Sub OnRecordSelected(sender As Object, e As EventArgs)
        If _grid.SelectedRows.Count = 0 Then Return
        Dim id = TryCast(_grid.SelectedRows(0).Tag, String)
        If id Is Nothing Then Return
        Dim r = Engine.Data.Records.FirstOrDefault(Function(x) x.Id = id)
        If r Is Nothing Then Return
        _selectedRecordId = r.Id
        For i = 0 To _recordAvatar.Items.Count - 1
            If CType(_recordAvatar.Items(i), ComboItem).Id = r.AvatarId Then
                _recordAvatar.SelectedIndex = i
            End If
        Next
        _datePicker.Value = r.RecordedAt
        For i = 0 To LedgerEngine.Categories.Length - 1
            If LedgerEngine.Categories(i) = r.Category Then _categoryBox.SelectedIndex = i
        Next
        _itemBox.Text = r.ItemName
        _versionBox.Text = r.ItemVersion
        _uploadedCheck.Checked = r.Uploaded
        _memoBox.Text = r.Memo
        _recordUrlBox.Text = r.BoothUrl
    End Sub

    Private Function SelectedRecordAvatarId() As String
        Dim item = TryCast(_recordAvatar.SelectedItem, ComboItem)
        Return If(item Is Nothing, Nothing, item.Id)
    End Function

    Private Function SelectedCategory() As String
        Dim item = TryCast(_categoryBox.SelectedItem, ComboItem)
        Return If(item Is Nothing, "other", item.Id)
    End Function

    Private Sub OnAddRecord(sender As Object, e As EventArgs)
        Try
            Dim r = Engine.AddRecord(SelectedRecordAvatarId(), _datePicker.Value,
                SelectedCategory(), _itemBox.Text, _versionBox.Text, _memoBox.Text,
                _uploadedCheck.Checked, _recordUrlBox.Text)
            _selectedRecordId = r.Id
            SaveAndRefresh(Strings.T("saved"))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub OnUpdateRecord(sender As Object, e As EventArgs)
        If _selectedRecordId Is Nothing Then Return
        Try
            Engine.UpdateRecord(_selectedRecordId, SelectedRecordAvatarId(), _datePicker.Value,
                SelectedCategory(), _itemBox.Text, _versionBox.Text, _memoBox.Text,
                _uploadedCheck.Checked, _recordUrlBox.Text)
            SaveAndRefresh(Strings.T("saved"))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub OnDeleteRecord(sender As Object, e As EventArgs)
        If _selectedRecordId Is Nothing Then Return
        Dim preview = Engine.RecordDeletePreview(_selectedRecordId)
        Dim answer = MessageBox.Show(
            Strings.T("confirm_delete_record") & vbCrLf & vbCrLf & preview,
            Strings.T("confirm_delete_title"),
            MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
        If answer <> DialogResult.OK Then Return
        Engine.DeleteRecord(_selectedRecordId)
        _selectedRecordId = Nothing
        SaveAndRefresh(Strings.T("saved"))
    End Sub

    Private Sub OnClearRecord(sender As Object, e As EventArgs)
        _selectedRecordId = Nothing
        _itemBox.Text = ""
        _versionBox.Text = ""
        _memoBox.Text = ""
        _recordUrlBox.Text = ""
        _uploadedCheck.Checked = False
        _datePicker.Value = DateTime.Now
    End Sub
End Class
