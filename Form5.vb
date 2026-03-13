Public Class Form5
    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click


        Me.WindowState = FormWindowState.Maximized
        Me.BackColor = Color.Black
        Me.Controls.Clear()
        Button1.Visible = False


        Dim gamePanel As New Panel
        gamePanel.Name = "GamePanel"
        gamePanel.Size = New Size(600, 600)
        gamePanel.Location = New Point(300, 80)
        gamePanel.BackColor = Color.Red
        gamePanel.BorderStyle = BorderStyle.Fixed3D
        gamePanel.BringToFront()
        Me.Controls.Add(gamePanel)
        gamePanel.Refresh()

        Dim g As Graphics = gamePanel.CreateGraphics()
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.DrawEllipse(New Pen(Color.Red, 15), 75, 75, 350, 350)

        MsgBox("🦑 RED CIRCLE READY TO TRACE!")


    End Sub


    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint



    End Sub

    Private Sub Panel2_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel2.Paint
     
    End Sub
End Class