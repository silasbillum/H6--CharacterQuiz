
public class AniListTvExport
{
    public int id { get; set; }
    public string title { get; set; } = "";
    public List<AniListCharacter> characters { get; set; } = [];
}

public class AniListCharacter
{
    public int id { get; set; }
    public string name { get; set; } = "";
    public string imageUrl { get; set; } = "";
}
