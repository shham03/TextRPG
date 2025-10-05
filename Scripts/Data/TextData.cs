using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;

public static class TextData
{
    // Action, Scene Dialogue Table
    private static BaseDialogueTable baseTable;
    public static BaseDialogueTable BaseTable
    {
        get
        {
            if (baseTable == null)
            {
                TextData.LoadTextData();
            }
            return baseTable;
        }
    }
    
    private static NpcDialogueTable npcTable;
    public static NpcDialogueTable NpcTable
    {
        get
        {
            if (npcTable == null)
            {
                TextData.LoadTextData();
            }
            return npcTable;
        }
    }

    
    
    public static void LoadTextData()
    {
        // 배포기준 경로 추가 필요 
        
        // Base Dialogue
        
        // 실행파일 기준
        string exePath = Assembly.GetExecutingAssembly().Location;
        string exeDir = Path.GetDirectoryName(exePath);
        string filePath = Path.Combine(exeDir, "TextData\\BaseDialogue.json");
        
        //string filePath = Path.Combine(Environment.CurrentDirectory, "TextData\\TextData.json");
        
            //= "E:\\sura\\coding\\TextRPG\\TextData\\BaseDialogue.json";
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
        var baseJsonData = JsonSerializer.Deserialize<BaseDialogueTable>(json,options);
        
        baseTable = baseJsonData;
        
        
        // Npc Dialogue
        filePath = Path.Combine(exeDir, "TextData\\NpcDialogue.json");  
            //"E:\\sura\\coding\\TextRPG\\TextData\\NpcDialogue.json";
        try
        {
            json = File.ReadAllText(filePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"{filePath} 를 찾을 수 없습니다.");
            return;
        }
        
        var npcJsonData = JsonSerializer.Deserialize<NpcDialogueTable>(json,options);
        npcTable = npcJsonData;
        
    }
    
 
}

public class BaseDialogueTable
{
    public Dictionary<string,List<string>> createPlayer { get; set; }
    public Dictionary<string, string> createPlayerJobInfo { get; set; }
    
    public Dictionary<string, string>  actionName{ get; set; }
    
    public Dictionary<string, List<List<string>>> randomExplore { get; set; }
    
    public List<List<String>> encounterIntro { get; set; }
    
    public Dictionary<string,List<string>> friend { get; set; }

    public Dictionary<string, List<List<string>>> townPatrol { get; set; }
    
}

 
public class NpcDialogueTable
{
    
    public Dictionary<string,Dictionary<string, string>> npcName { get; set; }
    public Dictionary<string,List<string>> eventNpcName { get; set; }
    public Dictionary<string,Dictionary<string,List<string>>> inn { get; set; }
    public Dictionary<string,Dictionary<string,List<string>>>  shop { get; set; }
}

public class TownPatrolData
{
    
}

