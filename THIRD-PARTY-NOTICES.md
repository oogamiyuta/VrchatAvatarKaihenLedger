# THIRD-PARTY-NOTICES

## 外部ライブラリ判断(2026-12-18)

- 外部NuGetパッケージは使用していない。.NET 10標準ライブラリ
  (System.Text.Json、System.IO.Compression、WinForms)のみで実装した。
- 理由: JSON保存・CSV出力・ZIPバックアップはいずれも標準ライブラリで足り、
  商用販売時のライセンス確認対象を増やさないため。AGPL等のコピーレフト
  ライブラリは採用しない方針であり、本製品に該当する依存はない。
- .NETランタイムはMITライセンス(Microsoft)。再配布条件は通常の
  フレームワーク依存配布の範囲内。
