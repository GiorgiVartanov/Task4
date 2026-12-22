namespace Task4.Constants;

public static class RandomMoveNames
{
    public static IReadOnlyList<string> Descriptors { get; } = Array.AsReadOnly(
    [
        "Water",
        "Fire",
        "Atomic",
        "Solar",
        "Lunar",
        "Shadow",
        "Thunder",
        "Frost",
        "Iron",
        "Mystic",
        "Storm",
        "Crystal",
        "Cosmic",
        "Stone",
        "Wind",
        "Poison",
        "Void",
        "Radiant"
    ]);

    public static IReadOnlyList<string> Actions { get; } = Array.AsReadOnly(
    [
        "Punch",
        "Blast",
        "Strike",
        "Wave",
        "Beam",
        "Claw",
        "Pulse",
        "Tackle",
        "Burst",
        "Fang",
        "Kick",
        "Rush",
        "Bolt",
        "Slash",
        "Roar",
        "Shard",
        "Surge",
        "Smash"
    ]);

    public static IReadOnlyList<string> Prefixes { get; } = Array.AsReadOnly(
    [
        "Double",
        "Triple",
        "Mega",
        "Quantum",
        "Ultra",
        "Hyper",
        "Nova",
        "Omega",
        "Prime",
        "Eternal",
        "Infinite",
        "Supreme"
    ]);
}