
public static class ItemList
{
    static readonly List<Equipment> armors = new()
    {
        new Armor("앞치마", "예쁜 🪷꽃무늬 앞치마. 먼지가 묻는 건 누구든 싫다.", 100,2),
        new Armor("가죽 앞치마","튼튼한 가죽으로 된 앞치마. 기본 앞치마보다 투박하다.", 500,3),
        new Armor("호랑이 가죽 셔츠","호랑이 가죽으로 만들어져 튼튼하다.",700,5),
        new Armor("데님 점프 슈트","상의와 하의가 이어진 옷이다. 재질이 질겨보인다.", 1500,7),
        new Armor("임금님의 투명한 옷", "똑똑한 사람만 보이는 옷이다.",3000, 15)
    };

    static readonly List<Equipment> weapons = new()
    {
        new Weapon("다용도 가위", "털을 자를 수도, 호신용으로 쓸 수도 있다.", 100, 5),
        new Weapon("호신용 칼", "딱 내 몸을 지키기에 안성맞춤인 칼이다.", 300, 8),
        new Weapon("말랑말랑한 채찍", "일반 채찍보다 강하진 않지만 퍼포먼스에 제격이다.", 700, 13),
        new Weapon("고양이 방울 장난감", "딸랑딸랑 소리가 난다. 그러나 강력하다.", 1500, 20),
        new Weapon("별 무늬 부메랑", "멀리 던져도 절대 잃어버리지 않는다. 반드시 돌아온다.", 3000, 30)
    };

    static readonly List<Equipment> helmets = new()
    {
        new Helmet("밀짚모자", "햇볕을 가려주는 단순한 모자.", 100, 1),
        new Helmet("철 투구", "튼튼한 철로 만든 투구. 무겁지만 안전하다.", 500, 3),
        new Helmet("고양이 귀 모자", "귀여운 고양이 귀가 달린 모자. 치장용으로 좋다.", 700, 5),
        new Helmet("황금 왕관", "왕만이 착용할 수 있는 상징. 눈부시다.", 2000, 10),
        new Helmet("마법사의 모자", "지혜와 마력이 깃든 모자다.", 3000, 15)
    };

    static readonly List<Equipment> gloves = new()
    {
        new Glove("천 장갑", "가벼운 천으로 만든 장갑.", 100, 1),
        new Glove("가죽 장갑", "손을 보호하는 튼튼한 장갑.", 400, 2),
        new Glove("철 장갑", "쇠로 만든 장갑. 묵직하다.", 800, 5),
        new Glove("이글이글 장갑", "화염 마법이 깃든 장갑. 따뜻하다.", 2000, 10),
        new Glove("노란색 장갑", "이 장갑을 끼고 손가락을 튕기면 안될 것 같다.", 4000, 20)
    };

    static readonly List<Equipment> shoes = new()
    {
        new Shoes("슬리퍼", "편안한 슬리퍼.", 100, 1),
        new Shoes("가죽 부츠", "튼튼한 가죽 부츠.", 600, 3),
        new Shoes("날개달린 운동화", "파닥파닥. 날지는 못한다.", 1000, 6),
        new Shoes("바퀴달린 운동화", "밑바닥에 바퀴가 달렸다.", 2500, 12),
        new Shoes("옥스포드 구두", "슬쩍 건드리면 앞코에서 독발린 칼이 나온다?!", 5000, 20)
    };

    static readonly List<Equipment> rings = new()
    {
        new Ring("구리 반지", "저렴한 반지.", 100, 1),
        new Ring("은 반지", "얇은 은반지.", 500, 3),
        new Ring("금 반지", "계속 가지고 있으면 2배 오를거야!", 1500, 6),
        new Ring("쌍 없는 커플반지", "외로워진다...", 3000, 15),
        new Ring("절대 반지", "마이 프레셔스", 6000, 25)
    };

    static readonly List<Equipment> necklaces = new()
    {
        new Necklace("방울달린 목걸이", "딸랑딸랑 거린다.", 100, 1),
        new Necklace("주렁주렁 진주목걸이", "이거 진짜예요?", 800, 3),
        new Necklace("에메랄드 목걸이", "누구든 홀릴 수 있을 것 같은 목걸이", 2000, 7),
        new Necklace("두 줄 목걸이", "겹겹이 달린 목걸이가 패셔너블한 느낌이다.", 4000, 15),
        new Necklace("곡옥 목걸이", "마음의 자물쇠가 보인다.", 8000, 30)
    };
    
    static readonly List<Potion> potions = new()
    {
        new Potion("쪼꼬만 츄르", "누군가가 환장한다.", 10, 5),
        new Potion("수제 보약", "효과는 보장 못한다.", 20, 10),
        new Potion("왕뚜껑 트릿", "건조된 황태 트릿이다.", 50, 25),
        new Potion("핑크빛 드링크", "분홍색 거품이 톡톡 튄다. 힘이 난다!", 120, 60),
        new Potion("고양이 눈물", "왜인지 체력이 회복 된다.", 200, 100)
    };

    public static Equipment NewArmor(int index)
    {
        if (index >= 0 && index < armors.Count)
            return new Armor(armors[index].name, armors[index].infoMsg, armors[index].price, armors[index].def);

        return null;
    }

    public static Equipment NewWeapon(int index)
    {
        if (index >= 0 && index < weapons.Count)
            return new Weapon(weapons[index].name, weapons[index].infoMsg, weapons[index].price, weapons[index].atk);
        
        return null;
        
    }

    public static Equipment NewHelmet(int index)
    {
        if (index >= 0 && index < helmets.Count)
            return new Helmet(helmets[index].name, helmets[index].infoMsg, helmets[index].price, helmets[index].def);
            
        return null;

    }

    public static Equipment NewGloves(int index)
    {
        if (index >= 0 && index < gloves.Count)
            return new Glove(gloves[index].name, gloves[index].infoMsg, gloves[index].price, gloves[index].def);
        return null;
        
    }

    public static Equipment NewShoes(int index)
    {
        if (index >= 0 && index < shoes.Count)
            return new Shoes(shoes[index].name, shoes[index].infoMsg, shoes[index].price, shoes[index].speed);
        
        return null;
        
    }

    public static Equipment NewRing(int index)
    {
        if (index >= 0 && index < rings.Count)
            return new Ring(rings[index].name, rings[index].infoMsg, rings[index].price,rings[index].friendlyAbility);
        return null;
        
    }

    public static Equipment NewNecklace(int index)
    {
        if (index >= 0 && index < necklaces.Count)
            return new Necklace(necklaces[index].name, necklaces[index].infoMsg, necklaces[index].price, necklaces[index].fp);
        return null;
    }

    public static Potion NewPotion(int index)
    {
        if (index >= 0 && index < potions.Count)
            return new Potion(potions[index].name, potions[index].infoMsg, potions[index].price,potions[index].amount);
        return null;
    }

}
