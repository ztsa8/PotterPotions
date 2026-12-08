
using SQLite;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Collections.ObjectModel;


namespace PotterPotions.Core.Models
{
    public class Potion
    {
        [PrimaryKey, AutoIncrement]
        public string Id { get; set; } = String.Empty;
        public string Name { get; set; } = String.Empty;
        public string Ingredients { get; set; } = String.Empty;

        [Ignore]
        public List<Ingredient> IngredientsList { get; set; } = new List<Ingredient>();

        /// <summary>
        /// empty constructor for SQLite ORM
        /// </summary>
        public Potion()
        {
        }   

        public Potion(string name, string ingredients)
        {
            Name = name;
            Ingredients = ingredients;
        }

        public List<Ingredient> CreateIngredientList(string ingredientString)
        {
            if (!string.IsNullOrWhiteSpace(ingredientString))
            {
                var listOfIngredients = ingredientString
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(i => i.Trim())
                    .Where(i => !string.IsNullOrEmpty(i));

                foreach (var stringIngredient in listOfIngredients)
                {
                    Ingredient ingredient = new Ingredient(stringIngredient);
                    IngredientsList.Add(ingredient);
                }

            }
            return IngredientsList;
        }
    }

}
