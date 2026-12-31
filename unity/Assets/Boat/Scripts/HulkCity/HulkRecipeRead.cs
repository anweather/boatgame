using System;
using System.Collections.Generic;

// Reads a hulk city's recipe (#1794) from plain JSON (RecipeText): what it says laid over the defaults, a mistake told with its line and what may stand there. A reader of its own beside RecipeRead, which knows only the land cities' recipe.
public static class HulkRecipeRead
{
    public static HulkRecipe Of(string text, string file, Action<HulkRecipe, List<string>> held)
    {
        var wrong = new List<string>();
        var recipe = new HulkRecipe();
        try
        {
            if (new RecipeText(text).Whole().of is Dictionary<string, RecipeText.Node> said) RecipeFields.Laid(recipe, said, "", wrong);
            else wrong.Add("line 1: a recipe begins with {");
        }
        catch (FormatException broken)
        {
            wrong.Add(broken.Message);
        }
        if (wrong.Count == 0) held(recipe, wrong);
        return wrong.Count == 0 ? recipe : throw new RecipeMistake(file, wrong);
    }
}
