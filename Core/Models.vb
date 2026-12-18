Imports System
Imports System.Collections.Generic

' VRChatアバター改変管理帳: データモデル。
' 「買った物の資産台帳」ではなく、改変履歴(いつ・何を・どのバージョンで入れて、
' アップロードしたか)を残すためのモデル。外部取得は一切行わない。
' BOOTH商品URL等は手入力・貼り付けのみで、自動スクレイピングはしない。

Public Class AvatarEntry
    Public Property Id As String = Guid.NewGuid().ToString("N")
    Public Property Name As String = ""
    Public Property Memo As String = ""
    ' 手入力・貼り付けのみ。アプリがURLへアクセスすることはない。
    Public Property BoothUrl As String = ""
    Public Property CreatedAt As DateTime = DateTime.Now
End Class

Public Class ModificationRecord
    Public Property Id As String = Guid.NewGuid().ToString("N")
    Public Property AvatarId As String = ""
    Public Property RecordedAt As DateTime = DateTime.Now
    ' 分類コード: outfit / gimmick / hair / shader / other (表示は言語別)
    Public Property Category As String = "outfit"
    ' 衣装・ギミック等の名前(ユーザーが手入力する汎用名)
    Public Property ItemName As String = ""
    Public Property ItemVersion As String = ""
    Public Property Memo As String = ""
    Public Property Uploaded As Boolean = False
    ' 手入力・貼り付けのみ。
    Public Property BoothUrl As String = ""
End Class

Public Class LedgerData
    Public Property SchemaVersion As Integer = 1
    ' "ja" / "en"
    Public Property Language As String = "ja"
    Public Property Avatars As New List(Of AvatarEntry)()
    Public Property Records As New List(Of ModificationRecord)()
End Class
