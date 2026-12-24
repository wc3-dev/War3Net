namespace War3Net.Build.Providers
{
    public static class RandomItemProvider
    {
        private const char AnyClassLetter = 'Y';
        private const char FirstClassLetter = 'i';

        // use -1 for 'any level'
        public static int GetRandomItemTypeCode(ItemClass itemClass, int level)
        {
            var classLetter = itemClass == ItemClass.Any ? AnyClassLetter : (char)(FirstClassLetter + (itemClass - ItemClass.Permanent));

            return $"Y{classLetter}I{(char)('0' + level)}".FromRawcode();
        }

        public static bool IsRandomItem(int code, out ItemClass itemClass, out int level)
        {
            var codeString = code.ToRawcode();
            if (codeString[0] == 'Y' &&
                codeString[2] == 'I' &&
                TryGetItemClass(codeString[1], out itemClass))
            {
                level = codeString[3] - '0';
                return true;
            }

            itemClass = default;
            level = default;
            return false;
        }

        private static bool TryGetItemClass(char classLetter, out ItemClass itemClass)
        {
            if (classLetter == AnyClassLetter)
            {
                itemClass = ItemClass.Any;
                return true;
            }

            itemClass = ItemClass.Permanent + (byte)(classLetter - FirstClassLetter);
            return classLetter >= FirstClassLetter && Enum.IsDefined(typeof(ItemClass), itemClass);
        }
    }
}