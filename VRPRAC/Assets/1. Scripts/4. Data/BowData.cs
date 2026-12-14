public class BowData
{
    public int MaxArrow;
    public ReactiveProperty<int> CurrentArrow;

    public BowData(BowDataSO dataSO)
    {
        MaxArrow = dataSO.MaxArrow;
        CurrentArrow = new(dataSO.MaxArrow);
    }
}
