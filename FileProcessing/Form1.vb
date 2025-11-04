Imports System.IO
Imports System.Linq.Expressions

Public Class Form1
    Private Sub ButtonWrite_Click(sender As Object, e As EventArgs) Handles ButtonWrite.Click
        Dim filePath As String = "sample.text"

        Try
            Using writer As New StreamWriter(filePath)
                writer.WriteLine("Hello, this is a test file!")
                writer.WriteLine("Second line of text.")
            End Using

            MessageBox.Show("Data Written successfully.", "success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try


    End Sub
End Class
