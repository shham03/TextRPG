using System.Runtime.CompilerServices;
using System.Text.Json;

public class TextData
{
    public Dictionary<string,List<string>> createPlayer { get; set; }
    public Dictionary<string, string> createPlayerJobInfo { get; set; }
    
    public Dictionary<string, string> jobName { get; set; }
    
    public void LoadTextData()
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

        // json 에선 키를 대문자부터 쓸건데 코드에서는 카멜케이스를 사용 중
        // 이건 어차피 데이터고 외부 접근 가능한데 대문자로 써도 되지 않나 싶음.
        // 중괄호로 프로퍼티 초기화 가능
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var jsonData = JsonSerializer.Deserialize<TextData>(json,options);
        
        createPlayer = jsonData.createPlayer;
        createPlayerJobInfo = jsonData.createPlayerJobInfo;
        
        Console.WriteLine(jsonData.createPlayer.Count);
        Console.WriteLine(jsonData.createPlayerJobInfo.Count);
    }
}