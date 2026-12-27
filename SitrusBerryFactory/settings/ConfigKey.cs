using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory.settings
{
    public static class ConfigKey
    {
        // Trainer class names
        public static string TrainerClassNameTableOffset = Read.Pointer(0xD80A0);
        public static string TrainerClassNameEntryLength = Read.Value(0xD);
        // Trainer prize multi
        public static string TrainerClassPrizeMultiTableOffset = Read.Pointer(0x259CC);
        // Trainer addtional data
        public static string EnableTrainerClassEncMusic = Read.Bool(false);
        public static string TrainerClassEncMusicTableOffset = Read.ToDo(/* gClassBasedTrainerEncounterBGM */);
        public static string EnableTrainerClassBattleMusic = Read.Bool(false);
        public static string TrainerClassBattleMusicTableOffset = Read.ToDo(/* gClassBasedBattleBGM */);
        public static string EnableTrainerClassPokeBall = Read.Bool(false);
        public static string TrainerClassPokeBallTableOffset = Read.ToDo(/* gClassPokeBalls */);
        public static string EnableTrainerClassBaseIV = Read.Bool(false);
        public static string TrainerClassBaseIVTableOffset = Read.ToDo(/* gBaseIVsByTrainerClass */);

        // Trainer sprites
        public static string TrainerSpriteImageTableOffset = Read.Pointer(0x3473C);
        public static string TrainerSpritePaletteTableOffset = Read.Pointer(0x3474C);
        public static string TrainerSpriteUnknownTableOffset = Read.Pointer(0x37E78);
        public static string TrainerSpriteAnimPointerTableOffset = Read.Pointer(0x3F8F4);
    }
}
