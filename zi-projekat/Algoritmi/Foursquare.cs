using System.Text;

namespace zi_projekat.Algoritmi
{
    public class Foursquare
    {
        private const string Alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ"; // J = I

        private readonly string upperRight;
        private readonly string lowerLeft;

        public Foursquare(string ciphertext1, string ciphertext2)
        {
            upperRight = Square(ciphertext1);
            lowerLeft = Square(ciphertext2);
        }

        private static string Square(string ciphertext)
        {
            string letters = Normalizacija(ciphertext) + Alphabet;
            return new string(letters.Distinct().ToArray());
        }

        private static string Normalizacija(string text)
        {
            var result = new StringBuilder();
            foreach (char c in text.ToUpper().Replace('J', 'I'))
            {
                if (Alphabet.Contains(c))
                    result.Append(c);
            }
            return result.ToString();
        }

        public string Encrypt(string text)
        {
            string input = Normalizacija(text);
            if (input.Length % 2 != 0)
                input += 'X';

            var result = new StringBuilder();
            for (int i = 0; i < input.Length; i += 2)
            {
                int a = Alphabet.IndexOf(input[i]);
                int b = Alphabet.IndexOf(input[i + 1]);

                result.Append(upperRight[a / 5 * 5 + b % 5]); // red od a, kolona od b
                result.Append(lowerLeft[b / 5 * 5 + a % 5]); // red od b, kolona od a
            }
            return result.ToString();
        }

        public string Decrypt(string text)
        {
            string input = Normalizacija(text);
            if (input.Length % 2 != 0)
                throw new Exception("Neparan broj karaktera.");

            var result = new StringBuilder();
            for (int i = 0; i < input.Length; i += 2)
            {
                int a = upperRight.IndexOf(input[i]);
                int b = lowerLeft.IndexOf(input[i + 1]);

                result.Append(Alphabet[a / 5 * 5 + b % 5]);
                result.Append(Alphabet[b / 5 * 5 + a % 5]);
            }
            return result.ToString();
        }
    }
}
