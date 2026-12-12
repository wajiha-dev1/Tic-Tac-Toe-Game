
using System;
using System.Drawing;
using System.Windows.Forms;
using TicTacToe;

class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new GameForm());
    }
}

public class GameForm : Form
{
    Button[] buttons = new Button[9];
    Label status = new Label();
    char player = 'X';
    bool gameOver = false;

    public GameForm()
    {
        Text = "Tic Tac Toe";
        Size = new Size(400, 500);
        StartPosition = FormStartPosition.CenterScreen;

        Label title = new Label();
        title.Text = "TIC TAC TOE";
        title.Font = new Font("Arial", 20, FontStyle.Bold);
        title.Dock = DockStyle.Top;
        title.Height = 55;
        title.TextAlign = ContentAlignment.MiddleCenter;
        Controls.Add(title);

        status.Text = "Player X's turn";
        status.Dock = DockStyle.Top;
        status.Height = 35;
        status.TextAlign = ContentAlignment.MiddleCenter;
        Controls.Add(status);

        TableLayoutPanel board = new TableLayoutPanel();
        board.RowCount = 3;
        board.ColumnCount = 3;
        board.Location = new Point(30, 100);
        board.Size = new Size(320, 300);

        for (int i = 0; i < 3; i++)
        {
            board.RowStyles.Add(
                new RowStyle(SizeType.Percent, 33.33f));
            board.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33f));
        }

        for (int i = 0; i < 9; i++)
        {
            Button btn = new Button();
            btn.Dock = DockStyle.Fill;
            btn.Margin = new Padding(3);
            btn.Font = new Font("Arial", 25, FontStyle.Bold);
            btn.Tag = i;
            btn.Click += Cell_Click;
            buttons[i] = btn;
            board.Controls.Add(btn, i % 3, i / 3);
        }

        Controls.Add(board);

        Button reset = new Button();
        reset.Text = "Reset";
        reset.Size = new Size(100, 35);
        reset.Location = new Point(80, 410);
        reset.Click += (s, e) => ResetGame();
        Controls.Add(reset);

        Button exit = new Button();
        exit.Text = "Exit";
        exit.Size = new Size(100, 35);
        exit.Location = new Point(210, 410);
        exit.Click += (s, e) => Close();
        Controls.Add(exit);
    }

    void Cell_Click(object? sender, EventArgs e)
    {
        if (gameOver || sender is not Button btn) return;
        if (btn.Text != "") return;

        btn.Text = player.ToString();

        if (CheckWinner())
        {
            status.Text = "Player " + player + " wins!";
            gameOver = true;
            foreach (Button b in buttons)
                b.Enabled = false;
        }
        else if (Array.TrueForAll(buttons, b => b.Text != ""))
        {
            status.Text = "It's a draw!";
            gameOver = true;
        }
        else
        {
            player = player == 'X' ? 'O' : 'X';
            status.Text = "Player " + player + "'s turn";
        }
    }

    bool CheckWinner()
    {
        int[,] wins = {
            {0,1,2}, {3,4,5}, {6,7,8},
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
        };

        for (int i = 0; i < 8; i++)
        {
            int a = wins[i, 0];
            int b = wins[i, 1];
            int c = wins[i, 2];

            if (buttons[a].Text == player.ToString() &&
                buttons[b].Text == player.ToString() &&
                buttons[c].Text == player.ToString())
                return true;
        }
        return false;
    }

    void ResetGame()
    {
        foreach (Button b in buttons)
        {
            b.Text = "";
            b.Enabled = true;
        }

        player = 'X';
        gameOver = false;
        status.Text = "Player X's turn";
    }
}