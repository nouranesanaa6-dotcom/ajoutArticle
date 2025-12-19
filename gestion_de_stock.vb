Public Class gestion_de_stock

    Private Sub btn_ajout_Click(sender As Object, e As EventArgs) Handles btn_ajout.Click
        Dim a As article


        If Txt_c.Text = "" Or Txt_d.Text = "" Or Txt_p.Text = "" Or Txt_q.Text = "" Then
            MessageBox.Show("Veuillez remplir tous les champs")
            Exit Sub
        End If

        a.code = CInt(Txt_c.Text)
        a.designation = Txt_d.Text
        a.prix = CDbl(Txt_p.Text)
        a.qte = CInt(Txt_q.Text)

        ajouterArticle(a)

        Txt_c.Clear()
        Txt_d.Clear()
        Txt_p.Clear()
        Txt_q.Clear()
    End Sub

    Private Sub btn_annuler_Click(sender As Object, e As EventArgs) Handles btn_annuler.Click
        Txt_c.Clear()
        Txt_d.Clear()
        Txt_p.Clear()
        Txt_q.Clear()
    End Sub

    Private Sub btn_calc_Click(sender As Object, e As EventArgs) Handles btn_calc.Click
        MessageBox.Show("Valeur totale du stock : " & calculer())
    End Sub

End Class
