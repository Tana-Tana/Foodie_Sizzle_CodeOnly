using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkewerDatabase", menuName = "ScriptableObject/SkewerDatabase", order = 0)]
public class SkewerDatabase : ScriptableObject
{
    [field : SerializeField] public SkewerData[] SkewersData{ get; private set; }

    /*private void OnValidate()
    {
        for (int i=0;i<SkewersData.Length;i++)
        {
            if (SkewersData[i].Type != (SkewerType)i)
            {
                if (SkewersData[i].Sprite == null)
                {
                    SkewersData[i] = new SkewerData(null, (SkewerType)i);
                }
            }
        }
    }*/
}
