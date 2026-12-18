Imports System
Imports System.IO
Imports System.Text

Public Module Diagnostics
    Public Function SaveCrashLog(ex As Exception) As String
        Try
            Dim dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "VrchatAvatarKaihenLedger", "logs")
            Directory.CreateDirectory(dir)
            Dim logPath = Path.Combine(dir, "crash-" & DateTime.Now.ToString("yyyyMMdd-HHmmss") & ".log")
            File.WriteAllText(logPath,
                DateTime.Now.ToString("o") & vbCrLf & ex.ToString() & vbCrLf,
                New UTF8Encoding(False))
            Return logPath
        Catch
            Return ""
        End Try
    End Function
End Module
