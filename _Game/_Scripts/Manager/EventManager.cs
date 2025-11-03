using UnityEngine.Events;

public class EventManager
{
    public static UnityAction<int> OnUpdateSkewerAmount;
    public static void OnActionUpdateSkewerAmount(int skewer) => OnUpdateSkewerAmount?.Invoke(skewer);
}
