using GGMLib.EventChannelSystem;

public static class UIEvent
{
    public static readonly RedFadeOn OnRedFade = new RedFadeOn();
    public static readonly CollectiblesUI OnCollectiblesUI = new CollectiblesUI();
}

public class RedFadeOn : GameEvent
{
    public float Duration { get; private set; }

    public RedFadeOn InitData(float duration)
    {
        Duration = duration;
        return this;
    }
}

public class GameOverUIPlay : GameEvent
{

}

public class StageClearUIPlay : GameEvent
{

}

public class StageStartLogoEnd : GameEvent
{

}

public class CollectiblesUI : GameEvent
{
    public int CollectiblesNum { get; private set; }
    public CollectiblesUI InitData(int num)
    {
        CollectiblesNum = num;
        return this;
    }
}
