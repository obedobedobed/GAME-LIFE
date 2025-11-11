namespace GameLife;

public class GameParameters
{
    public int MapWidht { get; private set; } = 15;
    public int MapHeight { get; private set; } = 15;
    public int CellsAroundToSpawn { get; private set; } = 3;
    public int CellsAroundToLiveMax { get; private set; } = 3;
    public int CellsAroundToLiveMin { get; private set; } = 2;

    public bool ChangeParameter(ParameterType parameter, int targetValue)
    {
        bool toReturn = false;

        switch (parameter)
        {
            case ParameterType.Width:
                if (targetValue >= 10 && targetValue <= 30)
                {
                    MapWidht = targetValue;
                    toReturn = true;
                }
                break;
            case ParameterType.Height:
                if (targetValue >= 10 && targetValue <= 30)
                {
                    MapHeight = targetValue;
                    toReturn = true;
                }
                break;
            case ParameterType.SpawnNew:
                if (targetValue >= 0 && targetValue <= 8)
                {
                    CellsAroundToSpawn = targetValue;
                    toReturn = true;
                }
                break;
            case ParameterType.LiveMax:
                if (targetValue >= 0 && targetValue <= 8)
                {
                    CellsAroundToLiveMax = targetValue;
                    toReturn = true;
                }
                break;
            case ParameterType.LiveMin:
                if (targetValue >= 0 && targetValue <= 8)
                {
                    CellsAroundToLiveMin = targetValue;
                    toReturn = true;
                }
                break;
        }

        return toReturn;
    }
}