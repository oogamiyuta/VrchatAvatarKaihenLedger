Imports System
Imports System.IO
Imports System.Text
Imports System.Text.Encodings.Web
Imports System.Text.Json

' JSON保存。上書き前に .bak を残し、一時ファイル経由で置き換える。
Public Class LedgerStore
    Public ReadOnly Property FilePath As String

    Public Sub New(Optional filePath As String = Nothing)
        If String.IsNullOrEmpty(filePath) Then
            Dim dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "VrchatAvatarKaihenLedger")
            Me.FilePath = Path.Combine(dir, "ledger.json")
        Else
            Me.FilePath = filePath
        End If
    End Sub

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {
        .WriteIndented = True,
        .PropertyNameCaseInsensitive = True,
        .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    }

    Public Shared Function Serialize(data As LedgerData) As String
        Return JsonSerializer.Serialize(data, JsonOptions)
    End Function

    Public Shared Function Deserialize(json As String) As LedgerData
        Dim data = JsonSerializer.Deserialize(Of LedgerData)(json, JsonOptions)
        If data Is Nothing Then data = New LedgerData()
        If data.Avatars Is Nothing Then data.Avatars = New System.Collections.Generic.List(Of AvatarEntry)()
        If data.Records Is Nothing Then data.Records = New System.Collections.Generic.List(Of ModificationRecord)()
        Return data
    End Function

    Public Function Load() As LedgerData
        If Not File.Exists(FilePath) Then Return New LedgerData()
        Return Deserialize(File.ReadAllText(FilePath, Encoding.UTF8))
    End Function

    Public Sub Save(data As LedgerData)
        Dim dir = Path.GetDirectoryName(Path.GetFullPath(FilePath))
        Directory.CreateDirectory(dir)
        If File.Exists(FilePath) Then
            File.Copy(FilePath, FilePath & ".bak", True)
        End If
        Dim tmp = FilePath & ".tmp"
        File.WriteAllText(tmp, Serialize(data), New UTF8Encoding(False))
        If File.Exists(FilePath) Then
            File.Replace(tmp, FilePath, Nothing)
        Else
            File.Move(tmp, FilePath)
        End If
    End Sub
End Class
