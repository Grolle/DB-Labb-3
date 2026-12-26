namespace Labb_3_Anropa_Databas.Enums;

public enum EntitySorting
{
    FirstName_Asc,
    FirstName_Desc,
    LastName_Asc,
    LastName_Desc
}

public static class EntitySortingHelper
{
    /// <summary>
    /// Translates a sorting setting into whether to sort by first name
    /// and whether it should be ascending.
    /// </summary>
    public static (bool,bool) EvaluateSorting(EntitySorting sorting)
    {
        bool sortFirstName, asc;

        switch (sorting)
        {
            case EntitySorting.FirstName_Asc:
                sortFirstName = true;
                asc = true;
                break;
            case EntitySorting.FirstName_Desc:
                sortFirstName = true;
                asc = false;
                break;
            case EntitySorting.LastName_Asc:
                sortFirstName = false;
                asc = true;
                break;
            case EntitySorting.LastName_Desc:
                sortFirstName = false;
                asc = false;
                break;
                default : throw new ArgumentException($"{sorting} is not a viable sorting option.");
        }

        return (sortFirstName,asc);
    }
}
