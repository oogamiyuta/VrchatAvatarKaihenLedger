# VRChatアバター改変管理帳(無料版)

VRChatアバターの「改変履歴」を残すためのWindowsツールです。
買った物の資産台帳ではなく、**いつ・どの衣装/ギミックを・どのバージョンで入れて、
アップロードしたかどうか**をアバターごとに記録します。
「前の構成に戻したい」「何を入れたか忘れた」「Unityプロジェクトを作り直す時に
手順を思い出せない」を防ぐための管理帳です。

## 無料版でできること

- アバター登録(名前・メモ・商品URLの手入力/貼り付け)
- 改変記録(日時・分類・衣装/ギミック名・バージョン・メモ・アップロード有無)
- 一覧・検索(キーワード / アバター / アップロード有無で絞り込み)
- 削除はプレビュー確認付き、削除後は「元に戻す」で復元可能
- 日英UI切替(Japanese / English)
- データはローカルJSON保存(上書き前に .bak を自動作成)

商品URLは手入力・貼り付けのみです。アプリがBOOTH等へアクセスしたり、
自動で情報を取得(スクレイピング)したりすることはありません。
スクリーンショット送信機能はありません。

## 有料版Pro(1,980円)で追加されること

- 改変レシピ(構成の組み合わせ保存・複製・現在構成から作成)
- 履歴の時系列表示とレシピ同士の差分確認(追加/削除/バージョン変更)
- 復旧メモ・復旧チェックリスト
- Unityプロジェクトフォルダの参照記録(読み取りのみ、実プロジェクトは変更しません)
- レポートCSV出力、バックアップ作成/復元(復元前プレビュー+自動バックアップ)

## 動作環境

- Windows 10/11 (x64)
- .NET 10 Desktop Runtime (x64)

## 開発

- VB.NET / net10.0-windows / WinForms。ロジック(Core)とUIを分離。
- 自動検証: `VrchatAvatarKaihenLedger.exe --selftest selftest-output`
  (ダミーデータのみで意図した出力を検証し、全合格で終了コード0)
- インストーラー: `Installer/build.ps1` でpublish後、Inno Setupで
  `Installer/VrchatAvatarKaihenLedger.iss` をコンパイル。

## ライセンス

GPL-3.0。詳細は LICENSE を参照してください。
無料版には自社広告バナー(有料版・自社商品への案内、通信なし、「広告」明示)が
表示されます。有料版には表示されません。

---

# VRChat Avatar Modification Ledger (Free)

A Windows tool to keep a **modification history** for your VRChat avatars:
when you added which outfit/gimmick, at which version, and whether you
uploaded it. It is not an asset inventory of purchases; it is a history,
recipe and recovery notebook.

Free edition: avatar registration, modification records, list/search,
delete preview with undo, Japanese/English UI switch, local JSON storage.
Item URLs are manual entry / paste only; the app never fetches or scrapes
BOOTH or any other site. No screenshot-sending feature.

Pro edition (JPY 1,980) adds modification recipes, timeline and diff,
recovery notes/checklist, Unity project folder reference (read-only),
CSV report export, and backup/restore.

Requires Windows 10/11 x64 and .NET 10 Desktop Runtime.
Licensed under GPL-3.0.
