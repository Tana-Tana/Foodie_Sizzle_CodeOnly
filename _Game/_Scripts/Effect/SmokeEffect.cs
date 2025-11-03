
public class SmokeEffect : GameUnit
{
    public void OnInit()
    {
        Invoke(nameof(OnDespawn), 1f);
    }

    private void OnDespawn()
    {
        SimplePool.Despawn(this);
    }
}
