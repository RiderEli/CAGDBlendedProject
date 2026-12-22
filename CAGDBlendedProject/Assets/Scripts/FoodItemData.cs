using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Food", menuName = "Food Item/FoodData")]

public class FoodItemData : ScriptableObject
{
    //General
    [Header("General")]
    [SerializeField] private float calories;
    [SerializeField] private float protein;
    [SerializeField] private float sodium;

    //Fats
    private float totalFat;
    [Header("Fats")]
    [SerializeField] private float saturatedFat;
    [SerializeField] private float transFat;

    //Carbohydrates
    private float carbs;
    [Header("Carbs")]
    [SerializeField] private float dietaryFiber;
    [SerializeField] private float sugar;

    private void FixedUpdate()
    {
        // Adds up the Fats together
        totalFat = saturatedFat + transFat;

        // Adds up the Carbs together
        carbs = dietaryFiber + sugar;

    }

}
