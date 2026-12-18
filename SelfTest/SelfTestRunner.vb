Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text

' 自動検証: ダミーデータのみで意図した出力を確認する。
' 実データ・実Unityプロジェクト・外部送信には一切触れない。
Public Module SelfTestRunner
    Private _passed As Integer
    Private _failed As Integer
    Private ReadOnly _lines As New List(Of String)()

    Private Sub Check(name As String, condition As Boolean, Optional detail As String = "")
        If condition Then
            _passed += 1
            _lines.Add("[PASS] " & name & If(detail = "", "", " - " & detail))
        Else
            _failed += 1
            _lines.Add("[FAIL] " & name & If(detail = "", "", " - " & detail))
        End If
    End Sub

    Public Function Run(outDir As String) As Integer
        _passed = 0
        _failed = 0
        _lines.Clear()
        Directory.CreateDirectory(outDir)
        Try
            RunChecks(outDir)
        Catch ex As Exception
            Check("selftest例外なし", False, ex.ToString())
        End Try
        Dim summary = "selftest: " & _passed.ToString() & " passed, " & _failed.ToString() & " failed"
        _lines.Add(summary)
        File.WriteAllText(Path.Combine(outDir, "selftest-report.txt"),
                          String.Join(vbCrLf, _lines) & vbCrLf, New UTF8Encoding(False))
        Console.WriteLine(String.Join(vbCrLf, _lines))
        Return If(_failed = 0, 0, 1)
    End Function

    Private Sub RunChecks(outDir As String)
        Dim engine As New LedgerEngine(New LedgerData())

        Dim a1 = engine.AddAvatar("アバターA", "ダミー", "")
        Dim a2 = engine.AddAvatar("アバターB", "", "https://example.invalid/items/1")
        Check("アバター登録", engine.Data.Avatars.Count = 2)

        Dim dupThrew = False
        Try
            engine.AddAvatar("アバターA", "", "")
        Catch ex As ArgumentException
            dupThrew = True
        End Try
        Check("同名アバター拒否", dupThrew AndAlso engine.Data.Avatars.Count = 2)

        Dim badUrlThrew = False
        Try
            engine.AddAvatar("アバターC", "", "not a url")
        Catch ex As ArgumentException
            badUrlThrew = True
        End Try
        Check("不正URL拒否(手入力検証のみ・取得なし)", badUrlThrew)

        Dim r1 = engine.AddRecord(a1.Id, New DateTime(2026, 12, 10, 21, 30, 0),
            "outfit", "衣装サンプル01", "v1.2", "色改変", True, "")
        Dim r2 = engine.AddRecord(a1.Id, New DateTime(2026, 12, 15, 20, 15, 0),
            "hair", "髪型サンプル01", "v1.0", "確認中", False, "")
        engine.AddRecord(a2.Id, New DateTime(2026, 12, 16, 19, 0, 0),
            "gimmick", "ギミックサンプル01", "v2.0", "", True, "")
        Check("改変記録登録", engine.Data.Records.Count = 3)

        Dim emptyThrew = False
        Try
            engine.AddRecord(a1.Id, DateTime.Now, "outfit", "  ", "", "", False, "")
        Catch ex As ArgumentException
            emptyThrew = True
        End Try
        Check("衣装名空欄拒否", emptyThrew)

        Dim badCatThrew = False
        Try
            engine.AddRecord(a1.Id, DateTime.Now, "unknown-cat", "衣装サンプル02", "", "", False, "")
        Catch ex As ArgumentException
            badCatThrew = True
        End Try
        Check("不正分類拒否", badCatThrew)

        Dim sorted = engine.Search("", Nothing, Nothing)
        Check("一覧は日時降順", sorted.Count = 3 AndAlso sorted(0).ItemName = "ギミックサンプル01")
        Check("キーワード検索", engine.Search("髪型", Nothing, Nothing).Count = 1)
        Check("アバター絞り込み", engine.Search("", a1.Id, Nothing).Count = 2)
        Check("アップロード済み絞り込み", engine.Search("", Nothing, True).Count = 2)
        Check("アップロード未絞り込み", engine.Search("", Nothing, False).Count = 1)

        engine.UpdateRecord(r2.Id, a1.Id, r2.RecordedAt, "hair",
                            "髪型サンプル01", "v1.1", "確認済み", True, "")
        Dim updated = engine.Data.Records.First(Function(r) r.Id = r2.Id)
        Check("記録更新", updated.ItemVersion = "v1.1" AndAlso updated.Uploaded)

        Dim preview = engine.RecordDeletePreview(r1.Id)
        Check("削除プレビュー生成", preview.Contains("衣装サンプル01") AndAlso preview.Contains("アバターA"),
              preview)
        engine.DeleteRecord(r1.Id)
        Check("記録削除", engine.Data.Records.Count = 2)
        Check("削除を元に戻す", engine.Undo() AndAlso engine.Data.Records.Count = 3)

        Dim avatarPreview = engine.AvatarDeletePreview(a1.Id)
        Check("アバター削除プレビュー(影響件数)", avatarPreview.Contains("2"), avatarPreview)
        engine.DeleteAvatar(a1.Id)
        Check("アバター削除で記録も消える", engine.Data.Avatars.Count = 1 AndAlso engine.Data.Records.Count = 1)
        Check("アバター削除を元に戻す", engine.Undo() AndAlso engine.Data.Avatars.Count = 2 AndAlso
              engine.Data.Records.Count = 3)

        ' 保存/読み込み往復と .bak
        Dim storePath = Path.Combine(outDir, "dummy-ledger.json")
        Dim store As New LedgerStore(storePath)
        store.Save(engine.Data)
        Dim loaded = store.Load()
        Check("JSON保存/読み込み往復", loaded.Avatars.Count = 2 AndAlso loaded.Records.Count = 3 AndAlso
              loaded.Records.Any(Function(r) r.ItemName = "衣装サンプル01" AndAlso r.ItemVersion = "v1.2"))
        store.Save(engine.Data)
        Check("上書き時に.bak作成", File.Exists(storePath & ".bak"))
        Dim json = File.ReadAllText(storePath, Encoding.UTF8)
        Check("JSONに汎用ダミー名のみ", loaded.Avatars.Any(Function(a) a.Name = "アバターA") AndAlso Not json.Contains("ProFeatures"))

        Check("分類コード5種", LedgerEngine.Categories.Length = 5)
        Check("日英キー一致", Strings.KeyParityOk(), "keys=" & Strings.KeyCount().ToString())
        Strings.CurrentLanguage = "ja"
        Dim jaTitle = Strings.T("app_title")
        Strings.CurrentLanguage = "en"
        Dim enTitle = Strings.T("app_title")
        Strings.CurrentLanguage = "ja"
        Check("日英切替で文言が変わる", jaTitle <> enTitle AndAlso enTitle.Contains("VRChat"),
              jaTitle & " / " & enTitle)
        Check("分類ラベル日英", Strings.CategoryLabel("outfit") = "衣装")

        Check("統計表示", engine.StatsText().Contains("アバター 2"), engine.StatsText())
        Check("無料版エディション", Not Edition.IsPro)

        Dim ads = New List(Of HouseAdItem)()
        ads.Add(New HouseAdItem(Strings.T("ad_pro"), "https://yuta-vtuber.booth.pm/"))
        ads.AddRange(HouseAds.CommonItems())
        Check("自社広告バナー検証", HouseAds.Validate(ads).Count = 0)
    End Sub
End Module
