public abstract class DataClassBase
{
    public int ID;
}

[System.Serializable]
public class DataTest : DataClassBase
{
    public int Level;
    public string Name;
    public string Test;
}

