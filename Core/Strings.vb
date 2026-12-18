Imports System.Collections.Generic

' 日英UI文言。VRChat系のため言語切替を用意する。
' 文言は辞書方式で、キー不足時は日本語へフォールバックする。
Public Module Strings
    Public Property CurrentLanguage As String = "ja"

    Private ReadOnly Ja As New Dictionary(Of String, String) From {
        {"app_title", "VRChatアバター改変管理帳"},
        {"app_title_pro", "VRChatアバター改変管理帳 Pro(有料版)"},
        {"tab_records", "改変記録"},
        {"tab_recipes", "改変レシピ"},
        {"tab_timeline", "履歴・差分"},
        {"tab_recovery", "復旧メモ・チェック"},
        {"tab_tools", "Unity参照・出力"},
        {"search", "検索"},
        {"avatar_filter", "アバター"},
        {"all", "(すべて)"},
        {"uploaded_filter", "アップロード"},
        {"uploaded_all", "(すべて)"},
        {"uploaded_yes", "済み"},
        {"uploaded_no", "未"},
        {"undo", "元に戻す"},
        {"language", "English"},
        {"avatars", "アバター"},
        {"avatar_name", "アバター名"},
        {"avatar_memo", "メモ"},
        {"booth_url_manual", "商品URL(手入力・貼り付けのみ)"},
        {"add", "追加"},
        {"update", "更新"},
        {"delete", "削除"},
        {"clear", "クリア"},
        {"records", "改変記録"},
        {"col_date", "日時"},
        {"col_avatar", "アバター"},
        {"col_category", "分類"},
        {"col_item", "衣装/ギミック名"},
        {"col_version", "バージョン"},
        {"col_uploaded", "アップロード"},
        {"col_memo", "メモ"},
        {"date", "日時"},
        {"category", "分類"},
        {"item_name", "衣装/ギミック名"},
        {"item_version", "バージョン"},
        {"uploaded", "アップロード済み"},
        {"memo", "メモ"},
        {"cat_outfit", "衣装"},
        {"cat_gimmick", "ギミック"},
        {"cat_hair", "髪型"},
        {"cat_shader", "シェーダー"},
        {"cat_other", "その他"},
        {"status_ready", "準備完了"},
        {"confirm_delete_title", "削除の確認(プレビュー)"},
        {"confirm_delete_record", "次の改変記録を削除します。削除後は「元に戻す」で戻せます。"},
        {"confirm_delete_avatar", "次のアバターと、その改変記録を削除します。削除後は「元に戻す」で戻せます。"},
        {"records_count", "改変記録"},
        {"error_title", "入力エラー"},
        {"saved", "保存しました"},
        {"undone", "元に戻しました"},
        {"nothing_to_undo", "戻せる操作がありません"},
        {"recipe_name", "レシピ名"},
        {"recipe_items", "構成(衣装/ギミック名 | バージョン | 分類コード を1行ずつ)"},
        {"recipe_from_current", "現在のアバター構成から作成"},
        {"duplicate", "複製"},
        {"diff_run", "差分確認"},
        {"diff_left", "比較元レシピ"},
        {"diff_right", "比較先レシピ"},
        {"timeline", "履歴(時系列)"},
        {"recovery_memo", "復旧メモ"},
        {"checklist", "復旧チェックリスト"},
        {"check_add", "項目追加"},
        {"unity_path", "Unityプロジェクトフォルダ(参照記録のみ・変更しません)"},
        {"unity_check", "存在確認(読み取りのみ)"},
        {"unity_browse", "フォルダ選択"},
        {"csv_export", "レポートCSV出力"},
        {"backup_create", "バックアップ作成"},
        {"backup_restore", "バックアップから復元"},
        {"ad_pro", "広告: 有料版Proは改変レシピ・差分確認・復旧チェック・CSV出力・バックアップ付き(1,980円) BOOTHで見る"}
    }

    Private ReadOnly En As New Dictionary(Of String, String) From {
        {"app_title", "VRChat Avatar Modification Ledger"},
        {"app_title_pro", "VRChat Avatar Modification Ledger Pro"},
        {"tab_records", "Modifications"},
        {"tab_recipes", "Recipes"},
        {"tab_timeline", "History / Diff"},
        {"tab_recovery", "Recovery Notes"},
        {"tab_tools", "Unity Ref / Export"},
        {"search", "Search"},
        {"avatar_filter", "Avatar"},
        {"all", "(All)"},
        {"uploaded_filter", "Uploaded"},
        {"uploaded_all", "(All)"},
        {"uploaded_yes", "Yes"},
        {"uploaded_no", "No"},
        {"undo", "Undo"},
        {"language", "日本語"},
        {"avatars", "Avatars"},
        {"avatar_name", "Avatar name"},
        {"avatar_memo", "Memo"},
        {"booth_url_manual", "Item URL (manual entry / paste only)"},
        {"add", "Add"},
        {"update", "Update"},
        {"delete", "Delete"},
        {"clear", "Clear"},
        {"records", "Modification records"},
        {"col_date", "Date"},
        {"col_avatar", "Avatar"},
        {"col_category", "Category"},
        {"col_item", "Outfit / gimmick name"},
        {"col_version", "Version"},
        {"col_uploaded", "Uploaded"},
        {"col_memo", "Memo"},
        {"date", "Date"},
        {"category", "Category"},
        {"item_name", "Outfit / gimmick name"},
        {"item_version", "Version"},
        {"uploaded", "Uploaded"},
        {"memo", "Memo"},
        {"cat_outfit", "Outfit"},
        {"cat_gimmick", "Gimmick"},
        {"cat_hair", "Hair"},
        {"cat_shader", "Shader"},
        {"cat_other", "Other"},
        {"status_ready", "Ready"},
        {"confirm_delete_title", "Confirm deletion (preview)"},
        {"confirm_delete_record", "Delete this modification record? You can undo after deletion."},
        {"confirm_delete_avatar", "Delete this avatar and its records? You can undo after deletion."},
        {"records_count", "records"},
        {"error_title", "Input error"},
        {"saved", "Saved"},
        {"undone", "Undone"},
        {"nothing_to_undo", "Nothing to undo"},
        {"recipe_name", "Recipe name"},
        {"recipe_items", "Items (name | version | category code, one per line)"},
        {"recipe_from_current", "Create from current avatar setup"},
        {"duplicate", "Duplicate"},
        {"diff_run", "Show diff"},
        {"diff_left", "Recipe A"},
        {"diff_right", "Recipe B"},
        {"timeline", "History (timeline)"},
        {"recovery_memo", "Recovery memo"},
        {"checklist", "Recovery checklist"},
        {"check_add", "Add item"},
        {"unity_path", "Unity project folder (reference only, never modified)"},
        {"unity_check", "Check existence (read-only)"},
        {"unity_browse", "Browse"},
        {"csv_export", "Export CSV report"},
        {"backup_create", "Create backup"},
        {"backup_restore", "Restore from backup"},
        {"ad_pro", "Ad: Pro adds recipes, diff, recovery checklist, CSV export and backup (JPY 1,980) on BOOTH"}
    }

    Public Function T(key As String) As String
        Dim dict = If(CurrentLanguage = "en", En, Ja)
        Dim value As String = Nothing
        If dict.TryGetValue(key, value) Then Return value
        If Ja.TryGetValue(key, value) Then Return value
        Return key
    End Function

    Public Function CategoryLabel(code As String) As String
        Return T("cat_" & If(code, "other"))
    End Function

    ' selftest用: 日英キー集合が一致するか
    Public Function KeyParityOk() As Boolean
        If Ja.Count <> En.Count Then Return False
        For Each k In Ja.Keys
            If Not En.ContainsKey(k) Then Return False
        Next
        Return True
    End Function

    Public Function KeyCount() As Integer
        Return Ja.Count
    End Function
End Module
