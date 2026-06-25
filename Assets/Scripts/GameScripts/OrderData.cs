using UnityEngine;

[System.Serializable]
public class OrderData
{
    public BurgerType burger;
    public PlateType  plate;
    public ExtraType  extra;
    public float      price;

    public OrderData(BurgerType b, PlateType p, ExtraType e, float price)
    {
        burger = b; plate = p; extra = e; this.price = price;
    }

    public static OrderData Random()
    {
        var b = (BurgerType)UnityEngine.Random.Range(0, 5);
        var p = (PlateType) UnityEngine.Random.Range(0, 3);
        ExtraType e = ExtraType.None;
        float roll = UnityEngine.Random.value;
        if      (roll < 0.35f) e = ExtraType.Coffee;
        else if (roll < 0.55f) e = ExtraType.Cookie;

        float price = 5f + (int)b * 1f + (e != ExtraType.None ? 2f : 0f);
        return new OrderData(b, p, e, price);
    }
}
