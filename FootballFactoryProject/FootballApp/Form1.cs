using System;
using System.Drawing;
using System.Windows.Forms;
using FootballLibrary;

namespace FootballApp;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void ShowFootball(FootballFactory factory)
    {
        Player player = factory.CreatePlayer();
        Ball ball = factory.CreateBall();
        Field field = factory.CreateField();

        txtResult.Text = player.GetInfo() + Environment.NewLine + Environment.NewLine
                       + ball.GetInfo() + Environment.NewLine + Environment.NewLine
                       + field.GetInfo();
    }

    private void btnSoccer_Click(object sender, EventArgs e)
    {
        ShowFootball(new SoccerFactory());
    }

    private void btnAmerican_Click(object sender, EventArgs e)
    {
        ShowFootball(new AmericanFootballFactory());
    }

    private void btnAustralian_Click(object sender, EventArgs e)
    {
        ShowFootball(new AustralianFootballFactory());
    }
}
