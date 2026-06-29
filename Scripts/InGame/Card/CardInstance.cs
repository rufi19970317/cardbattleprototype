using UnityEngine;

// 카드 종류 별 공격 스크립트 팩토리
public static class CardAttackFactory
{
    public static CardAttack Create(CardType cardType)
    {
        switch (cardType)
        {
            case CardType.Normal:
                return new CardAttack_Normal();

            case CardType.Archer:
                return new CardAttack_Archer();

            case CardType.Warrior:
                return new CardAttack_Warrior();

            case CardType.Healer:
                return new CardAttack_Healer();

            case CardType.Magician:
                return new CardAttack_Magician();

            case CardType.Joker:
                return new CardAttack_Joker();

            default:
                return null;
        }
    }
}

// 인게임 용 카드 저장 클래스
public class CardInstance
{
    public CardData Data { get; private set; }
    public int CurrentHP { get; private set; }
    public GameObject model { get; private set; }
    public CardAttack Skill { get; private set; }

    int AdditionalHP = 0;
    public bool IsDead => CurrentHP <= 0;

    CardZone currentZone;
    ModelAnimator modelAnim;

    // 카드 생성
    public CardInstance(CardData data)
    {
        Data = data;
        CurrentHP = data.maxHP;
        model = GameObject.Instantiate(data.model);
        modelAnim = model.GetComponent<ModelAnimator>();
        Skill = CardAttackFactory.Create(data.cardType);
        model.SetActive(false);
    }

    public void SetCardZone(CardZone zone)
    {
        currentZone = zone;
    }

    // 초기화
    public void Clear()
    {
        CurrentHP = Data.maxHP + AdditionalHP;
        if (model != null) model.SetActive(false);
    }

    // 애니메이션 적용
    public void SetAnimation(ModelAnimState state, Transform target = null)
    {
        modelAnim.SetAnimation(state, target);
    }

    // 데미지 적용
    public void TakeDamage(int damage, bool isReflect = false)
    {
        CurrentHP -= damage;
        currentZone.ShowDamageText(-damage);

        if (CurrentHP < 0)
        {
            CurrentHP = 0;
        }

        if(!isReflect) SetAnimation(ModelAnimState.Hit);
        currentZone.Refresh();
    }

    // 카드 체력 회복
    public void Heal(int amount)
    {
        if (IsDead)
        {
            return;
        }

        CurrentHP += amount;
        currentZone.ShowDamageText(amount);
        modelAnim.SetFX(FX.Heal);

        if (CurrentHP > Data.maxHP)
        {
            CurrentHP = Data.maxHP;
        }

        currentZone.Refresh();
    }

    // 카드 강화 (미구현)
    public void Upgrade(int num)
    {
        AdditionalHP += num;
    }
}
