Imports System.IO
Imports System.Security.Principal

Public Class Form1
    Dim FolderBrowserDialog2 As New FolderBrowserDialog
    Dim bob As String

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Startup--Copy required files to computer
        'Sets starting folder dir and shows program



        'subinacl()

        own()

        'Default user dir
        bob = "\\YourServer\Share"

        TextBox2.Text = bob
        Me.Show()
    End Sub

    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        'Cleanup
        My.Computer.FileSystem.DeleteFile("C:\Windows\System32\Own.exe")
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        'Shows browse for folder dialog box to select all users folder container
        'Then sets folder container location into program
        'If nothing is selected, use default location


        'FolderBrowserDialog1.ShowNewFolderButton = False
        FolderBrowserDialog2.ShowDialog()
        TextBox2.Text = FolderBrowserDialog2.SelectedPath
        If FolderBrowserDialog2.SelectedPath = "" Then
            TextBox2.Text = bob
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'Set variables to user input
        'Username (eg username)
        Dim user As String = TextBox1.Text

        'Directory for all Users folders (\\path\to\folder)
        Dim fold As String = TextBox2.Text

        'Set directory (\\path\to\folder\username)
        Dim dir As String = fold & "\" & user

        'Create directory
        My.Computer.FileSystem.CreateDirectory(dir)

        'If dir exists, add full permissions for admin and user accounts, then change owner to user
        'Set variable to owner name and check if folder was created successfully
        If Directory.Exists(dir) Then
            Shell("cacls " & dir & " /G user@example.com:F /E /T", , True)
            Shell("cacls " & dir & " /G " & user & ":F /E /T", , True)
            Shell("C:\Windows\System32\Own.exe " & dir & ",Domain\" & user)
            Dim Owner As String = File.GetAccessControl(dir).GetOwner(GetType(NTAccount)).Value
            'MsgBox(Owner & " is the new owner")
            If Owner = "Domain\" & user Then
                MsgBox("Folder created!", MsgBoxStyle.Information = MsgBoxStyle.OkOnly, "Success!")
            Else
                MsgBox("Owner wasn't set for some reason...." & vbNewLine & "Make sure the domain account name is correct!", MsgBoxStyle.Critical = MsgBoxStyle.OkOnly, "Error!!")
            End If
        Else
            'If dir doesnt exist display error
            MsgBox("Error, directory wasnt created.", MsgBoxStyle.Critical = MsgBoxStyle.OkOnly, "Error!")
        End If
    End Sub

    '    Function subinacl()
    '        Try
    '            Dim sWriter As Stream = (Me.GetType().Assembly.GetManifestResourceStream("subinacl.exe"))
    '            Dim x As Integer
    '            Dim fFile As New FileStream("C:\Windows\System32\subinacl.exe", FileMode.OpenOrCreate)
    '            For x = 1 To sWriter.Length
    '                fFile.WriteByte(sWriter.ReadByte)
    '            Next
    '            fFile.Close()
    '        Catch ex As Exception
    '            MessageBox.Show(ex.Message)
    '        End Try
    '    End Function

    'Function own()

    '    Try
    'Dim sWriter As Stream = (Me.GetType().Assembly.GetManifestResourceStream("Own.exe"))
    'Dim x As Integer
    'Dim fFile As New FileStream("C:\Windows\System32\Own.exe", FileMode.OpenOrCreate)
    '        For x = 1 To sWriter.Length
    '            fFile.WriteByte(sWriter.ReadByte)
    '        Next
    '        fFile.Close()
    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message)
    '    End Try
    'End Function

    'Sub SetOwner(ByVal dir As String)
    '    Dim ds As System.Security.AccessControl.DirectorySecurity
    '    Dim account As System.Security.Principal.NTAccount
    '    dir = "C:\Users\abanta\desktop\abanta"

    '    ds = System.IO.Directory.GetAccessControl(dir, Security.AccessControl.AccessControlSections.Owner)
    '    'account = New System.Security.Principal.NTAccount(System.Security.Principal.WindowsIdentity.GetCurrent.Name)
    '    Dim actname As String = "a"
    '    Dim dmname As String = "BLOB"
    '    account = New System.Security.Principal.NTAccount(dmname, actname)
    '    MsgBox(account.ToString)
    '    ds.SetOwner(account)
    '    System.IO.Directory.SetAccessControl(dir, ds)
    'End Sub

    'Copies program to computer for use
    Private Function own()
        My.Computer.FileSystem.WriteAllBytes("C:\Windows\System32\Own.exe", My.Resources.Own, False)
        'My.Computer.FileSystem.WriteAllBytes("C:\Windows\System32\subinacl.exe", My.Resources.subinacl, False)
        Return vbNull
    End Function

End Class