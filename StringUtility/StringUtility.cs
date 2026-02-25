namespace StringUtility
{
    public class StringUtility
    {
        /*
        public int CountOccurences(string stringToCheck, string stringToFind)
        {
            var stringAsCharArray = stringToCheck.ToLower().ToCharArray();
            var stringToCheckForAsChar = stringToFind.ToLower().ToCharArray()[0];
            var occuranceCount = 0;
            // fix 1 changed GetUpperBound(0) to Length so that it dosent miss the last letter
            for (var characterIndex = 0; characterIndex < stringAsCharArray.Length; characterIndex++)
            {
                if (stringAsCharArray[characterIndex] == stringToCheckForAsChar)
                {
                    occuranceCount++;
                }
            }
            return occuranceCount;
        }
        */


        //refactored version to handle edge cases
        public int CountOccurences(string stringToCheck, string stringToFind)
        {
            if (stringToCheck == null || stringToFind == null)
            {
                return -1;
            }

            if (stringToCheck == "" || stringToFind == "")
            {
                return 0;
            }

            var stringAsCharArray = stringToCheck.ToLower().ToCharArray();
            var stringToCheckForAsChar = stringToFind.ToLower().ToCharArray()[0];
            var occuranceCount = 0;
            for (var characterIndex = 0; characterIndex < stringAsCharArray.Length; characterIndex++)
            {
                if (stringAsCharArray[characterIndex] == stringToCheckForAsChar)
                {
                    occuranceCount++;
                }
            }
            return occuranceCount;
        }
    }
}
