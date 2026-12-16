using Buildings.Impl.Modules;
using Resources.Core;
using Newtonsoft.Json.Linq;
using Registries.Core.Sprites;
using Assembler.VM.Core;
using Assembler.VM.Modules;
using System.Collections.Generic;
using Registries.Core;
using System.Linq;
using System;

#nullable enable

namespace INJResourceIdentifier
{
    public class ResourceIdentifier : ModuleBuilding, IModule
    {
        public const string ID = "inj_resource_identifier:resource_identifier";

        private readonly static Dictionary<string, int> stringToIntIDs = new();

        public ResourceIdentifier() : base(BuildingSprites.Get(ID), ID, null)
        {
            module = this;

            CreateResourceMapping();
        }

        /// Resources do not have numeric IDs, so, well, we come up with them on the spot! We also
        /// correlate them with labels though, so the player can do like EQ DAT WOOD and stuff like that
        private static void CreateResourceMapping()
        {
            // we loop through all the resources and first just map them to ints
            foreach((string stringID, int intID) in ResourceRegistry.GetKeys().Select((x, i) => (x, i)))
            {
                stringToIntIDs["r_" + stringID] = intID; // we prepend with r_ for resource
            }
        }

        // allow other classes (LabelParsing) to try and get the int ID from
        // a resource label. Returns whether that resource label existed or not.
        public static bool TryGetLabel(string label, out int id)
        {
            if (stringToIntIDs.Count == 0) CreateResourceMapping(); // initialize

            return stringToIntIDs.TryGetValue(label.ToLower(), out id);
        }

        private void Identify(Operation.Arguments args, VM vm)
        {
            IResource? item         = args.Slot(0).Get();
            int        identifiedAs;

            if (item is null) identifiedAs = -1;
            else              identifiedAs = stringToIntIDs["r_" + item.GetID()];

            // write our result in DAT register
            vm.SetRegister("DAT", identifiedAs);
        }

        public Operation[] InstructionSet(VM vm)
        {
            return new Operation[]
            {
                // 50 ticks = 1 second
                // the required arguments are specified by a string, with
                //   S = slot, R = register, C = constant (like 5), P = position (like a label), M = module ID
                new("IDENTIFY", 50, new("S"), vm, Identify)
            };
        }

        public string[] NeededRegisters()
        {
            return new string[] { "DAT" };
        }

        public static ResourceIdentifier Deserialize(JToken data)
        {
            return Deserialize(new ResourceIdentifier(), data) as ResourceIdentifier
                ?? throw new Exception("Failed to deserialize into ResourceIdentifier");
        }
    }
}
