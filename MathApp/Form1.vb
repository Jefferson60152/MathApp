Public Class Form1
    Dim n1 As Integer, n2 As Integer, bien As Byte, mal As Byte

    Private Sub btnplay_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnplay.Click
        Randomize()
        Select Case lblnivc.Text
            Case 1
                n1 = Rnd() * 9
                While n1 = 0
                    n1 = Rnd() * 9
                End While
                lbln1.Text = n1

                n2 = Rnd() * 9
                While n2 = 0
                    n2 = Rnd() * 9
                End While
                lbln2.Text = n2

                tmrconf.Interval = 5000

            Case 2
                n1 = Rnd() * 9
                While n1 = 0
                    n1 = Rnd() * 9
                End While
                lbln1.Text = n1

                n2 = Rnd() * 9
                While n2 = 0
                    n2 = Rnd() * 9
                End While
                lbln2.Text = n2

                tmrconf.Interval = 3000

            Case 3
                n1 = Rnd() * 99
                While n1 < 10
                    n1 = Rnd() * 99
                End While
                lbln1.Text = n1

                n2 = Rnd() * 9
                While n2 = 0
                    n2 = Rnd() * 9
                End While
                lbln2.Text = n2

                tmrconf.Interval = 6000

            Case 4
                n1 = Rnd() * 99
                While n1 < 10
                    n1 = Rnd() * 99
                End While
                lbln1.Text = n1

                n2 = Rnd() * 9
                While n2 = 0
                    n2 = Rnd() * 9
                End While
                lbln2.Text = n2

                tmrconf.Interval = 4000

            Case 5
                n1 = Rnd() * 99
                While n1 < 10
                    n1 = Rnd() * 99
                End While
                lbln1.Text = n1

                n2 = Rnd() * 99
                While n2 < 10
                    n2 = Rnd() * 99
                End While
                lbln2.Text = n2

                tmrconf.Interval = 7000

            Case 6
                n1 = Rnd() * 99
                While n1 < 10
                    n1 = Rnd() * 99
                End While
                lbln1.Text = n1

                n2 = Rnd() * 99
                While n2 < 10
                    n2 = Rnd() * 99
                End While
                lbln2.Text = n2

                tmrconf.Interval = 5000
        End Select

        btnconf.Enabled = True
        tmrconf.Enabled = True
        txtresul.Enabled = True
        txtresul.Focus()
        txtresul.Clear()
        btnplay.Enabled = False

    End Sub

    Private Sub btnconf_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnconf.Click
        If Val(txtresul.Text) = n1 + n2 Then
            bien += 1
            pctresul.Image = My.Resources.Genio
            lblbienc.Text = bien
        Else
            mal += 1
            pctresul.Image = My.Resources.Tonto
            lblmalc.Text = mal
        End If

        If mal > bien Then
            If MsgBox("¡Has perdido!, ¿Deseas salir?", MsgBoxStyle.YesNo, "Juego Matemático") = vbYes Then
                Me.Close()
            Else
                Application.Restart()
            End If
        End If
        If bien = 5 Then
            lblnivc.Text = 2
        ElseIf bien = 10 Then
            lblnivc.Text = 3
        ElseIf bien = 15 Then
            lblnivc.Text = 4
        ElseIf bien = 20 Then
            lblnivc.Text = 5
        ElseIf bien = 25 Then
            lblnivc.Text = 6
        ElseIf bien = 30 Then
            If MsgBox("¡Has ganado!, ¿Deseas volver a jugar?", MsgBoxStyle.YesNo, "Juego Matemático") = vbYes Then
                Application.Restart()
            Else
                Me.Close()
            End If
        End If

        btnplay.Enabled = True
        btnplay.Focus()
        btnconf.Enabled = False
        tmrconf.Enabled = False
        txtresul.Enabled = False

    End Sub

    Private Sub tmrconf_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrconf.Tick
        If Val(txtresul.Text) = n1 + n2 Then
            bien += 1
            pctresul.Image = My.Resources.Genio
            lblbienc.Text = bien
        Else
            mal += 1
            pctresul.Image = My.Resources.Tonto
            lblmalc.Text = mal
        End If

        If mal > bien Then
            If MsgBox("¡Has perdido!, ¿Deseas salir?", MsgBoxStyle.YesNo, "Juego Matemático") = vbYes Then
                Me.Close()
            Else
                Application.Restart()
            End If
        End If
        If bien = 5 Then
            lblnivc.Text = 2
        ElseIf bien = 10 Then
            lblnivc.Text = 3
        ElseIf bien = 15 Then
            lblnivc.Text = 4
        ElseIf bien = 20 Then
            lblnivc.Text = 5
        ElseIf bien = 25 Then
            lblnivc.Text = 6
        ElseIf bien = 30 Then
            If MsgBox("¡Has ganado!, ¿Deseas volver a jugar?", MsgBoxStyle.YesNo, "Juego Matemático") = vbYes Then
                Application.Restart()
            Else
                Me.Close()
            End If
        End If

        btnplay.Enabled = True
        btnplay.Focus()
        btnconf.Enabled = False
        tmrconf.Enabled = False
        txtresul.Enabled = False

    End Sub

    Private Sub btnsalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsalir.Click
        If MsgBox("¿Estás seguro que desea salir?", MsgBoxStyle.YesNo, "Juego Matemático") = vbYes Then
            Me.Close()
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
