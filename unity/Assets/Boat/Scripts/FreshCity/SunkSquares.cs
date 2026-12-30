// Which squares of a fresh city lie lower by the thickness of a paving (#1794): those that get one (CityFloors.Paved). The others keep the height they were levelled to, so the ways over them do not stand up as banks.
public static class SunkSquares
{
    public static void Of(Levelled level, CityPlan plan)
    {
        for (int k = 0; k < level.courts.Count; k++) level.courts[k].sunk = CityFloors.Paved(plan, plan.areas[k]);
    }
}
