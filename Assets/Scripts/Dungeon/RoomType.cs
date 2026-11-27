namespace EternalEchoes.Dungeon
{
    public enum RoomType
    {
        Combat,
        Treasure,
        MiniBoss
    }

    public readonly struct RoomNode
    {
        public int Index { get; }
        public RoomType Type { get; }
        public EncounterConfigSO Encounter { get; }

        public RoomNode(int index, RoomType type, EncounterConfigSO encounter)
        {
            Index = index;
            Type = type;
            Encounter = encounter;
        }
    }
}
