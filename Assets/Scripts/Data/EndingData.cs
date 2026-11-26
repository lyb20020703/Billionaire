[System.Serializable]
public class EndingData
{
    public string endingId;
    public string endingName;
    public string endingDescription;

    public EndingData(string endingId, string endingName, string endingDescription)
    {
        this.endingId = endingId;
        this.endingName = endingName;
        this.endingDescription = endingDescription;
    }
}
