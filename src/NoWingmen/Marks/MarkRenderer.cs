namespace NoWingmen.Marks;

internal static class MarkRenderer
{
    public static void Update()
    {
        UpdateMap();
    }

    private static void UpdateMap()
    {
        var map = SceneSingleton<DynamicMap>.i;
        if (map == null)
        {
            return;
        }

        var exceptionCount = 0;
        Exception? lastException = null;
        foreach (var icon in map.mapIcons)
        {
            try
            {
                icon.UpdateColor();
            }
            catch (Exception e)
            {
                exceptionCount++;
                lastException = e;
            }
        }

        if (exceptionCount > 0)
        {
            Plugin.Logger.LogError($"Failed to update {exceptionCount} map icons: {lastException}");
        }
    }
}
