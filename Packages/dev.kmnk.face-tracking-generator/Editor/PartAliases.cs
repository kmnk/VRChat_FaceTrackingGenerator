using System;
using System.Collections.Generic;
using System.Linq;

namespace Kmnk.FaceTrackingGenerator
{
    // Blendshape names that "Fill from Prefab" looks for besides the part's own movement name: names of conventions that
    // many avatars share (Unified Expressions, VRChat's vrc.*, VRoid's Fcl_*, MMD), for the movements a first setup needs.
    // Only names that tell the movement and the side by themselves are listed per side; a name for both eyes comes after
    // the names for one eye. Names are compared exactly. Avatar-specific names never go here.
    public static class PartAliases
    {
        // For parts "region.movement" (no middle part), tried after the movement's own name.
        static readonly Dictionary<string, string[]> ByMovement = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["eyeBlinkLeft"] = new[] { "EyeClosedLeft", "vrc.blink_left", "Fcl_EYE_Close_L", "ウィンク", "Fcl_EYE_Close", "まばたき" },
            ["eyeBlinkRight"] = new[] { "EyeClosedRight", "vrc.blink_right", "Fcl_EYE_Close_R", "ウィンク右", "Fcl_EYE_Close", "まばたき" },
            ["mouthSmileLeft"] = new[] { "MouthCornerPullLeft" },
            ["mouthSmileRight"] = new[] { "MouthCornerPullRight" },
        };

        // For parts "region.state.movement" whose state and movement are listed: tried before the movement's own name.
        // When none is found, the part gets what the part "region.movement" has (CopyFrom), so that the eyes still close.
        // joy's eyes close in an arc (^ ^) instead of the usual blink.
        static readonly Dictionary<(string state, string movement), string[]> ByState = new Dictionary<(string, string), string[]>
        {
            [("joy", "eyeBlinkLeft")] = new[] { "Fcl_EYE_Joy_L", "Fcl_EYE_Joy", "笑い" },
            [("joy", "eyeBlinkRight")] = new[] { "Fcl_EYE_Joy_R", "Fcl_EYE_Joy", "笑い" },
        };

        // The names for a part "region.movement", or none.
        public static IReadOnlyList<string> ForMovement(string part) =>
            PartNames.Middle(part) == null && ByMovement.TryGetValue(PartNames.Movement(part), out var n) ? n : Array.Empty<string>();

        // The names for a part "region.state.movement" that has its own list, or null when it has none.
        public static IReadOnlyList<string> ForState(string part)
        {
            var middle = PartNames.Middle(part);
            return middle != null && ByState.TryGetValue((middle, PartNames.Movement(part)), out var n) ? n : null;
        }

        // The part whose blendshape a part with its own list (ForState) takes when none of its names is found.
        public static string CopyFrom(string part) => PartNames.Region(part) + "." + PartNames.Movement(part);

        // The first of the names that one of the lists has, in the order of the names.
        public static string First(IEnumerable<string> names, ICollection<string> shapes) => names.FirstOrDefault(shapes.Contains);
    }
}
