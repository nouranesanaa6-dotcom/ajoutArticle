Module articles

    Public Structure article
        Dim code As Integer
        Dim designation As String
        Dim prix As Double
        Dim qte As Integer
    End Structure

    Public ListeArticles As New List(Of article)

    Public Sub ajouterArticle(A As article)
        Dim x As Integer = existe(A.code)

        If x >= 0 Then

            Dim temp As article = ListeArticles(x)

            temp.qte += A.qte

            ListeArticles(x) = temp
        Else

            ListeArticles.Add(A)
        End If
    End Sub

    Private Function existe(code As Integer) As Integer
        For i As Integer = 0 To ListeArticles.Count - 1
            If ListeArticles(i).code = code Then
                Return i
            End If
        Next
        Return -1
    End Function

    Public Function calculer() As Double
        Dim total As Double = 0

        For Each a As article In ListeArticles
            total += a.prix * a.qte
        Next

        Return total
    End Function

End Module
