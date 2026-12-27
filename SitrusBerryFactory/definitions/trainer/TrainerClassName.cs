using SitrusBerryFactory._utilities;
using SitrusBerryFactory.settings;

namespace SitrusBerryFactory.definitions
{
    public static class TrainerClassName
    {
        public static string ClassNameStr = Length.Variable(Attr.String(nameof(ConfigKey.TrainerClassNameEntryLength)));
    }
}
