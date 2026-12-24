using SitrusBerryFactory.settings;

namespace SitrusBerryFactory.definitions
{
    public static class TrainerClassName
    {
        public static string ClassNameStr = Length.Variable(Attr.String(nameof(Config.TrainerClassNameEntryLength)));
    }
}
