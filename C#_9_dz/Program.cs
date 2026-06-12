using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;

namespace C__9_dz
{
    enum Label { SPAM, NEGATIVE_TEXT, TOO_LONG, OK }

    interface TextAnalyzer
    {
        Label processText(String text);
    }

    abstract class KeywordAnalyzer : TextAnalyzer
    {
        protected abstract string[] getKeywords();
        protected abstract Label getLabel();

        public Label processText(string text)
        {
            foreach (var keyword in getKeywords())
            {
                if(text.Contains(keyword)) {return getLabel(); }
            }
            return Label.OK;
        }
    }

    class SpamAnalyzer : KeywordAnalyzer
    {
        private string[] keywords;

        public SpamAnalyzer(string[] keywords) { this.keywords = keywords; }

        protected override string[] getKeywords() { return keywords; }

        protected override Label getLabel() { return Label.SPAM; }
    }

    class NegativeTextAnalyzer : KeywordAnalyzer
    {
        private string[] negativeSmiles = {":(", "=(", ":|"};

        protected override string[] getKeywords() { return negativeSmiles; }

        protected override Label getLabel() { return Label.NEGATIVE_TEXT; }
    }

    class TooLongTextAnalyzer : TextAnalyzer
    {
        private int maxLength;

        public TooLongTextAnalyzer(int maxLength) { this.maxLength = maxLength; }

        public Label processText(String text)
        {
            if (maxLength < text.Length) { return Label.TOO_LONG; }
            return Label.OK;
        }
    }

    internal class Program
    {
        public static Label checkLabels(TextAnalyzer[] textAnalyzer, string text)
        {
            foreach (var analyzer in textAnalyzer)
            {
                Label result = analyzer.processText(text);

                if(result != Label.OK) { return result; }
            }
            return Label.OK;
        }

        public static void Main(string[] args)
        {
            // ініціалізація аналізаторів для перевірки в порядку даного набору аналізаторів
            String[] spamKeywords = { "spam", "bad" };
            int commentMaxLength = 40;

            TextAnalyzer[] textAnalyzers1 =
            {
            new SpamAnalyzer(spamKeywords),
            new NegativeTextAnalyzer(),
            new TooLongTextAnalyzer(commentMaxLength)
            };

            TextAnalyzer[] textAnalyzers2 =
            {
            new SpamAnalyzer(spamKeywords),
            new TooLongTextAnalyzer(commentMaxLength),
            new NegativeTextAnalyzer()
            };

            TextAnalyzer[] textAnalyzers3 =
            {
            new TooLongTextAnalyzer(commentMaxLength),
            new SpamAnalyzer(spamKeywords),
            new NegativeTextAnalyzer()
            };

            TextAnalyzer[] textAnalyzers4 =
            {
            new TooLongTextAnalyzer(commentMaxLength),
            new NegativeTextAnalyzer(),
            new SpamAnalyzer(spamKeywords)
            };

            TextAnalyzer[] textAnalyzers5 =
            {
            new NegativeTextAnalyzer(),
            new SpamAnalyzer(spamKeywords),
            new TooLongTextAnalyzer(commentMaxLength)
            };

            TextAnalyzer[] textAnalyzers6 =
            {
            new NegativeTextAnalyzer(),
            new TooLongTextAnalyzer(commentMaxLength),
            new SpamAnalyzer(spamKeywords)
            };

            // тестові коментарі
            String[] tests = new String[8];

            tests[0] = "This comment is so good."; // OK
            tests[1] = "This comment is so Loooooooooooooooooooooooooooong."; // TOO_LONG
            tests[2] = "Very negative comment !!!! = (!!!!;"; // NEGATIVE_TEXT
            tests[3] = "Very BAAAAAAAAAAAAAAAAAAAAAAAAD comment with: |;"; // NEGATIVE_TEXT or TOO_LONG
            tests[4] = "This comment is so bad ...."; // SPAM
            tests[5] = "The comment is a spam, maybeeeeeeeeeeeeeeeeeeeeee!"; // SPAM or TOO_LONG
            tests[6] = "Negative bad :( spam."; // SPAM or NEGATIVE_TEXT
            tests[7] = "Very bad, very neg = (, very .................."; // SPAM or NEGATIVE_TEXT or TOO_LONG

            TextAnalyzer[][] textAnalyzers =
            {
            textAnalyzers1,
            textAnalyzers2,
            textAnalyzers3,
            textAnalyzers4,
            textAnalyzers5,
            textAnalyzers6
            };

            int numberOfAnalyzer; // номер аналізатора, зазначений в ідентифікатор textAnalyzers {№}
            int numberOfTest = 0; // номер тесту, який відповідає індексу тестових коментарів

            foreach (String test in tests)
            {
                numberOfAnalyzer = 1;

                Console.Write("test #" + numberOfTest + ":");
                Console.WriteLine(test);

                foreach (TextAnalyzer[] analyzers in textAnalyzers)
                {
                    Console.Write(numberOfAnalyzer + ":");
                    Console.WriteLine(checkLabels(analyzers, test));
                    numberOfAnalyzer++;
                }

                numberOfTest++;
            }
        }

    }
}