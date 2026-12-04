using LW3_Tick_tac_toe.Backend.Models;

namespace LW3_Tick_tac_toe.Backend.Services;

public sealed class ScoreBoard
{
    private readonly object _gate = new();
    private int _xWins;
    private int _oWins;
    private int _draws;

    public void Record(string result)
    {
        lock (_gate)
        {
            switch (result)
            {
                case Marks.X:
                    _xWins++;
                    break;
                case Marks.O:
                    _oWins++;
                    break;
                default:
                    _draws++;
                    break;
            }
        }
    }

    public void Reset()
    {
        lock (_gate)
        {
            _xWins = 0;
            _oWins = 0;
            _draws = 0;
        }
    }

    public ScoreDto ToDto()
    {
        lock (_gate)
        {
            return new ScoreDto(_xWins, _oWins, _draws, _xWins + _oWins + _draws);
        }
    }
}
