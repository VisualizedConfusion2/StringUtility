using StringUtility;
namespace TestStringUtility
{
    [TestClass]
    public sealed class TestStringUtility
    {
        /*
        [TestMethod]
        public void ShouldFindOneYInMysterious()
        {
            // Arrange
            string stringToCheck = "mysterious";
            string stringToFind = "y";
            int expectedResult = 1;
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();

            // Act
            int actualResult = classUnderTest.CountOccurences(stringToCheck, stringToFind);

            // Assert
            Assert.AreEqual(expectedResult, actualResult);
        }
        [TestMethod]
        public void ShouldFindTwoSInMysterious()
        {
            // Arrange
            string stringToCheck = "mysterious";
            string stringToFind = "s";
            int expectedResult = 2;
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            // Act
            int actualResult = classUnderTest.CountOccurences(stringToCheck, stringToFind);
            // Assert
            Assert.AreEqual(expectedResult, actualResult);
        }
        [TestMethod]
        public void SearchShouldBeCaseInsensitive()
        {
            // Arrange
            string stringToCheck = "mySterious";
            string stringToFind = "s";
            int expectedResult = 2;
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            // Act
            int actualResult = classUnderTest.CountOccurences(stringToCheck, stringToFind);
            // Assert
            Assert.AreEqual(expectedResult, actualResult);
        }
        */

        //Refactored testing for egde cases
        [TestMethod]
        public void ShouldReturnZeroWhenStringToCheckIsNull()
        {
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            int actualResult = classUnderTest.CountOccurences(null, "s");
            Assert.AreEqual(-1, actualResult);
        }

        [TestMethod]
        public void ShouldReturnZeroWhenStringToFindIsNull()
        {
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            int actualResult = classUnderTest.CountOccurences("mysterious", null);
            Assert.AreEqual(-1, actualResult);
        }

        [TestMethod]
        public void ShouldReturnZeroWhenStringToCheckIsEmpty()
        {
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            int actualResult = classUnderTest.CountOccurences("", "s");
            Assert.AreEqual(0, actualResult);
        }

        [TestMethod]
        public void ShouldReturnZeroWhenStringToFindIsEmpty()
        {
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            int actualResult = classUnderTest.CountOccurences("mysterious", "");
            Assert.AreEqual(0, actualResult);
        }

        [TestMethod]
        public void ShouldFindOccurenceInSingleCharacterString()
        {
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            int actualResult = classUnderTest.CountOccurences("s", "s");
            Assert.AreEqual(1, actualResult);
        }

        [TestMethod]
        public void ShouldReturnZeroWhenSingleCharacterStringDoesNotMatch()
        {
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            int actualResult = classUnderTest.CountOccurences("a", "s");
            Assert.AreEqual(0, actualResult);
        }

        // extra null check from the Exercise
        [TestMethod]
        public void ShouldBeAbleToHandleNulls()
        {
            string stringToCheck = null;
            string stringToFind = "s";
            int expectedResult = -1;
            StringUtility.StringUtility classUnderTest = new StringUtility.StringUtility();
            int actualResult = classUnderTest.CountOccurences(stringToCheck, stringToFind);
            Assert.AreEqual(expectedResult, actualResult);
        }
    }
}
