using Menus;
using Registries.Core;

namespace INJResourceIdentifier
{
    /// Static methods with "Registrator" tags always get ran when the mod's loaded.
    /// Order of which registrator methods run is sprites > resources/buildings/recipes
    static class Registration
    {
        // placeables == buildings fyi
        [Registrator(Registrator.RegistrationType.Placeable)]
        public static void RegisterBuildings()
        {
            // register ResourceIdentifier as a building
            PlaceableRegistry.AddEntry(
                ResourceIdentifier.ID,
                ResourceIdentifier.Deserialize,
                () => new ResourceIdentifier(),
                20,
                0
            );

            // add it to the build menu
            // tab IDs are machine, logistics, and misc (and search but that's a funny one)
            BuildMenuAdditions.Add("machine", ResourceIdentifier.ID, availableFromStart: true);
        }
    }
}
