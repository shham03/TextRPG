public static class FriendList
{
    public static readonly string[] prefix =
    {
        "🥤소다맛",
        "귀여운💕",
        "빠지직",
        "🎀리본 달린",
        "🤩말똥말똥",
        "👁️외눈박이",
        "🦷누렁니",
        "🪽작은 날개의",
        "꼬리 아홉 개",
        "😳볼 빨간",
        "🕺개다리춤",
        "👃하트 콧구멍",
        "👂귀가 접힌",
        "통통한 볼살의",
        "털복숭이",
        "🦴비쩍 마른",
        "👂귀가 늘어진",
        "🍯꿀처럼 끈적한",
        "⭐탱글탱글",
        "🌟반짝이는🌟",
        "🧸몽실몽실",
        "👵쭈글쭈글",
        "👍엄지 손톱만한",
        "🫥투명",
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
        "광대",
        "초코칩괴물",
    };

    public static Friend MakeFriend(int playerLevel, bool isDungeon= false, DungeonType dungeonType = DungeonType.Easy)
    {
        Random rnd = new Random();
        
        string friendName = prefix[rnd.Next(prefix.Length)] + " " + name[rnd.Next(0, name.Length)];

        if (isDungeon)
        {
            Friend friend = new Friend(friendName, playerLevel,  dungeonType);
            
            return friend;
        }
        else
        {
            Friend friend     = new Friend(friendName,playerLevel);
            
            return  friend;
        }
        
    }

}