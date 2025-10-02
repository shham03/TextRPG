using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;

public static class TextData
{
    private static TextDataTable table;
    public static TextDataTable Table
    {
        get
        {
            if (table == null)
            {
                TextData.LoadTextData();
            }
            return table;
        }
    }

    
    
    public static void LoadTextData()
    {
        // 배포기준 경로 추가 필요 
        string filePath = "E:\\sura\\coding\\TextRPG\\TextData\\DialogueScripts.json";
        string json;

        try
        {
            json = File.ReadAllText(filePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"{filePath} 를 찾을 수 없습니다.");
            return;
        }

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var jsonData = JsonSerializer.Deserialize<TextDataTable>(json,options);
        
        table = jsonData;
        
    }
    
 
}

public class TextDataTable
{
    public Dictionary<string,List<string>> createPlayer { get; set; }
    public Dictionary<string, string> createPlayerJobInfo { get; set; }
    
    public Dictionary<string, string>  actionName{ get; set; }
    
    public Dictionary<string, List<List<string>>> randomExplore { get; set; }
    
    public List<List<String>> encounter { get; set; }
    
}


