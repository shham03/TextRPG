
// 몬스터는 없다 모두 친구다 :-)
[Serializable]
public class Friend : Character
{
    // 호감도
    public int likeability {get; protected set;}

    public Friend() : base()
    {
        
    }

    public Friend(string _name, int _level) : base(_name, _level)
    {
        name=_name;
        level = new Random().Next(_level - 5 < 1 ? 1 : _level - 5, level + 5);
        
        // 랜덤 경험치, 골드 넣어놓기
        
    }
}

public static class FriendList
{
    public static readonly string[] prefix =
    {
        "파란 소다맛",
        "치명적이게 귀여운",
        "빠지직",
        "리본 달린",
        "말똥말똥",
        "외눈박이",
        "누렁니",
        "작은 날개의",
        "꼬리가 아홉 개인",
        "볼 빨간",
        "개다리춤",
        "하트 콧구멍",
        "귀가 접힌",
        "통통한 볼살의",
        "보송보송 털복숭이",
        "비쩍 마른",
        "귀가 길게 늘어진",
        "꿀처럼 끈적한",
        "탱글탱글 피부의",
        "별빛처럼 반짝이는",
        "몽실몽실 솜뭉치 같은",
        "쭈글쭈글 주름진",
        "엄지 손톱만한",
        "투명",
    };
        
    public static readonly string[] name = {
        "슬라임", 
        "전기 쥐",
        "고블린",
        "오크",
        "아기 드래곤",
        "그리폰",
        "늑대",
        "사슴",
        "스켈레톤",
        "미믹",
        "켄타우로스",
        "거미",
        "임프",
        "골렘",
        "꼬마마녀",
        "케로베로스",
        "산적",
        "모험가",
        "승려",
        "주부",
        "나무꾼",
        "짐꾼",
        "요리사",
    };

    public static Friend MakeFriend(int playerLevel)
    {
        Random rnd = new Random();
        
        string friendName = prefix[rnd.Next(prefix.Length)] + " " + name[rnd.Next(0, name.Length)];
        Friend friend = new Friend(friendName,playerLevel);
        
        return  friend;
        
    }

}