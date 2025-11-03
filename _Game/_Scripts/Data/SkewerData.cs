using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class SkewerData
{
    [field: SerializeField] [PreviewField(120)]
    public Sprite Sprite { get; private set; } = null;
    [field: SerializeField] public SkewerType Type { get; private set; }

    public SkewerData(Sprite sprite, SkewerType type)
    {
        Sprite = sprite;
        Type = type;
    }
}

public enum SkewerType
{
    SKEWER_0 = 0,
    SKEWER_1 = 1,
    SKEWER_2 = 2,
    SKEWER_3 = 3,
    SKEWER_4 = 4,
    SKEWER_5 = 5,
    SKEWER_6 = 6,
    SKEWER_7 = 7,
    SKEWER_8 = 8,
    SKEWER_9 = 9,
    SKEWER_10 = 10,
    SKEWER_11 = 11,
    SKEWER_12 = 12,
    SKEWER_13 = 13,
    SKEWER_14 = 14,
    SKEWER_15 = 15,
    SKEWER_16 = 16,
    SKEWER_17 = 17,
    SKEWER_18 = 18,
    SKEWER_19 = 19,
    SKEWER_20 = 20,
    SKEWER_21 = 21,
    SKEWER_22 = 22,
    SKEWER_23 = 23,
    SKEWER_24 = 24,
    SKEWER_25 = 25,
    SKEWER_26 = 26,
    SKEWER_27 = 27,
    SKEWER_28 = 28,
    SKEWER_29 = 29,
    SKEWER_30 = 30,
    SKEWER_31 = 31,
    SKEWER_32 = 32,
    SKEWER_33 = 33,
    SKEWER_34 = 34,
    SKEWER_35 = 35,
    SKEWER_36 = 36,
    SKEWER_37 = 37,
    SKEWER_38 = 38,
    SKEWER_39 = 39,
    SKEWER_40 = 40,
    SKEWER_41 = 41,
    SKEWER_42 = 42,
    SKEWER_43 = 43,
    SKEWER_44 = 44,
    SKEWER_45 = 45,
    SKEWER_46 = 46,
    SKEWER_47 = 47,
    SKEWER_48 = 48,
    SKEWER_49 = 49,
    SKEWER_50 = 50,
    SKEWER_51 = 51,
    SKEWER_52 = 52,
    SKEWER_53 = 53,
    SKEWER_54 = 54,
    SKEWER_55 = 55,
    SKEWER_56 = 56,
    SKEWER_57 = 57,
    SKEWER_58 = 58,
    SKEWER_59 = 59,
    SKEWER_60 = 60,
    SKEWER_61 = 61,
    SKEWER_62 = 62,
    SKEWER_63 = 63,
    SKEWER_64 = 64,
    SKEWER_65 = 65,
    SKEWER_66 = 66,
    SKEWER_67 = 67,
    SKEWER_68 = 68,
    SKEWER_69 = 69,
    SKEWER_70 = 70,
    SKEWER_71 = 71,
    
    NONE = -1,
}
