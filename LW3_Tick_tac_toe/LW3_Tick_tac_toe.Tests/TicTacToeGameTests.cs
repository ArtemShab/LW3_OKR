using LW3_Tick_tac_toe.Backend.Models;

namespace LW3_Tick_tac_toe.Tests;

public class TicTacToeGameTests
{
    [Fact]
    public void NewGame_StartsEmpty_WithXAndInProgress()
    {
        var game = new TicTacToeGame();

        Assert.Equal(Marks.X, game.CurrentPlayer);
        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Null(game.Winner);
        Assert.Null(game.WinningLine);
        Assert.All(game.ToDto().Board, cell => Assert.Null(cell));
        Assert.Equal(0, game.ToDto().MoveCount);
        Assert.NotEqual(Guid.Empty, game.Id);
    }

    [Fact]
    public void ApplyMove_PlacesMark_AndPassesTurn()
    {
        var game = new TicTacToeGame();

        var outcome = game.ApplyMove(4);

        Assert.True(outcome.IsSuccess);
        Assert.Null(outcome.FinishedWith);
        Assert.Equal(Marks.X, outcome.Game!.Board[4]);
        Assert.Equal(Marks.O, outcome.Game.CurrentPlayer);
        Assert.Equal(1, outcome.Game.MoveCount);
        Assert.Equal(GameStatus.InProgress, outcome.Game.Status);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(9)]
    [InlineData(42)]
    public void ApplyMove_RejectsIndexesOutsideBoard(int index)
    {
        var game = new TicTacToeGame();

        var outcome = game.ApplyMove(index);

        Assert.False(outcome.IsSuccess);
        Assert.Equal(MoveError.OutOfRange, outcome.Error);
        Assert.Equal(Marks.X, game.CurrentPlayer);
        Assert.Equal(0, game.ToDto().MoveCount);
    }

    [Fact]
    public void ApplyMove_RejectsTakenCell_AndKeepsTurn()
    {
        var game = new TicTacToeGame();
        game.ApplyMove(0);

        var outcome = game.ApplyMove(0);

        Assert.False(outcome.IsSuccess);
        Assert.Equal(MoveError.CellTaken, outcome.Error);
        Assert.Equal(Marks.O, game.CurrentPlayer);
        Assert.Equal(1, game.ToDto().MoveCount);
    }

    [Theory]
    [InlineData(0, 1, 2)]
    [InlineData(3, 4, 5)]
    [InlineData(6, 7, 8)]
    [InlineData(0, 3, 6)]
    [InlineData(1, 4, 7)]
    [InlineData(2, 5, 8)]
    [InlineData(0, 4, 8)]
    [InlineData(2, 4, 6)]
    public void ApplyMove_DetectsWinOnEveryLine(int a, int b, int c)
    {
        var game = new TicTacToeGame();
        var line = new[] { a, b, c };
        var others = Enumerable.Range(0, 9).Where(i => !line.Contains(i)).Take(2).ToArray();

        game.ApplyMove(a);
        game.ApplyMove(others[0]);
        game.ApplyMove(b);
        game.ApplyMove(others[1]);
        var outcome = game.ApplyMove(c);

        Assert.True(outcome.IsSuccess);
        Assert.Equal(Marks.X, outcome.FinishedWith);
        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(Marks.X, game.Winner);
        Assert.Equal(line, game.WinningLine);
    }

    [Fact]
    public void ApplyMove_AllowsOWin()
    {
        var game = new TicTacToeGame();

        game.ApplyMove(0); // X
        game.ApplyMove(3); // O
        game.ApplyMove(1); // X
        game.ApplyMove(4); // O
        var outcome = game.ApplyMove(8); // X (no win)
        outcome = game.ApplyMove(5);     // O wins on 3-4-5

        Assert.Equal(Marks.O, outcome.FinishedWith);
        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(Marks.O, game.Winner);
        Assert.Equal(new[] { 3, 4, 5 }, game.WinningLine);
        Assert.Equal(6, outcome.Game!.MoveCount);
    }

    [Fact]
    public void ApplyMove_DetectsDraw_WhenBoardIsFullWithoutWinner()
    {
        var game = new TicTacToeGame();
        int[] moves = [0, 1, 2, 4, 3, 5, 7, 6, 8];

        MoveOutcome? last = null;
        foreach (var move in moves)
        {
            last = game.ApplyMove(move);
        }

        Assert.Equal(GameStatus.Draw, game.Status);
        Assert.Equal(Marks.Draw, last!.FinishedWith);
        Assert.Null(game.Winner);
        Assert.Null(game.WinningLine);
        Assert.Equal(9, last.Game!.MoveCount);
    }

    [Fact]
    public void ApplyMove_AfterGameFinished_IsRejected()
    {
        var game = new TicTacToeGame();
        game.ApplyMove(0);
        game.ApplyMove(3);
        game.ApplyMove(1);
        game.ApplyMove(4);
        game.ApplyMove(2);

        var outcome = game.ApplyMove(5);

        Assert.False(outcome.IsSuccess);
        Assert.Equal(MoveError.GameFinished, outcome.Error);
        Assert.Null(outcome.FinishedWith);
    }

    [Fact]
    public void Reset_ClearsBoardWinnerAndStartsWithX()
    {
        var game = new TicTacToeGame();
        game.ApplyMove(0);
        game.ApplyMove(3);
        game.ApplyMove(1);
        game.ApplyMove(4);
        game.ApplyMove(2);

        var dto = game.Reset();

        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Equal(Marks.X, game.CurrentPlayer);
        Assert.Null(game.Winner);
        Assert.Null(game.WinningLine);
        Assert.Equal(0, dto.MoveCount);
        Assert.All(dto.Board, cell => Assert.Null(cell));
    }

    [Fact]
    public void ToDto_ReturnsIndependentSnapshot()
    {
        var game = new TicTacToeGame();
        game.ApplyMove(0);

        var dto = game.ToDto();
        dto.Board[0] = Marks.O;
        dto.Board[1] = Marks.O;

        var fresh = game.ToDto();
        Assert.Equal(Marks.X, fresh.Board[0]);
        Assert.Null(fresh.Board[1]);
    }
}
