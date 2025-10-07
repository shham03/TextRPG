public static class Util
{

    public static T RandomPick<T>(List<T> list)
    {
        Random rnd = new Random();
        return list[rnd.Next(0, list.Count)];
    }

    // 100퍼센트로 관리 필요하면 바뀌어야 함...
    public static void InvokeRateRandomRAction(List<RandomAction> list)
    {
        // 비율이 같은 action 때문에 셔플
        // 아래 방식의 확률 뽑기사용 시,
        // 리스트 내 순서때문에 확률이 같으면 무조건 리스트 내 먼저 있는 것부터 됨.
        Shuffle(list);
        
        int rateSum = list.Sum(r => r.rate);    // rate 전체 합 확인
        int randomRate = new Random().Next(0, rateSum); // 100 아니어도 할 수 있어야해서 Sum으로 변경
        int nowRate = 0;

        for (int i = 0; i < list.Count; i++)
        {
            nowRate += list[i].rate;
            if (randomRate < nowRate)
            {
                list[i].action.Invoke();
                break;
            }
        }

    }

    public static void Shuffle<T>(List<T> list)
    {
        int n = list.Count;
        for (int i = n - 1; i > 0; --i)
        {
            int j = new Random().Next(i + 1);
            
            // 라이더가 알려준 튜플 스왑 써보기...
            (list[i], list[j]) = (list[j], list[i]);
        }
        
        
    }
}


public class RandomAction
{
    public string name; // 이름이라도  지어주게...
    public Action action;
    public int    rate;
}