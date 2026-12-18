
using UnityEngine;

public class Burger : MonoBehaviour
{
    string[] cheeseburger = { "сыр", "кетчуп", "котлета", "огурец" };
    string[] bigMac = { "специальный соус", "булочка с кунжутом", "две котлеты" };

    bool Check(string[] ingredients, string[] correct)
    {
        if (ingredients.Length != correct.Length)
            return false;

        for (int i = 0; i < ingredients.Length; i++)
        {
            bool found = false;

            for (int j = 0; j < correct.Length; j++)
            {
                if (ingredients[i] == correct[j])
                    found = true;
            }

            if (!found)
                return false;
        }

        return true;
    }

    void GetBurger(string a, string b, string c, string d, out string result)
    {
        string[] ingredients = { a, b, c, d };

        if (Check(ingredients, cheeseburger))
            result = "Чизбургер";
        else
            result = "Неизвестный бургер";
    }

    void Start()
    {
        GetBurger("сыр", "кетчуп", "котлета", "огурец", out string result);
        Debug.Log(result);
    }
}
