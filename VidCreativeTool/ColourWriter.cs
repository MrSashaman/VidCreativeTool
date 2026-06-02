    public static class ColourWriter
    {
        public static ConsoleColor defaultColor { get; set; } = ConsoleColor.White;

        public static void Write(string text)
        {
            foreach (var word in text.Split(' '))
            {
                if (string.IsNullOrEmpty(word)) continue;

                if (word.StartsWith("{") && word.Contains(":") && word.Contains("}"))
                {
                    int colonIndex = word.IndexOf(':');
                    int closingIndex = word.IndexOf('}');
                    
                    char colorChar = word[1];
                    string cleanWord = word.Substring(colonIndex + 1, closingIndex - colonIndex - 1);
                    
                    string trailingSymbols = "";
                    if (closingIndex < word.Length - 1)
                    {
                        trailingSymbols = word.Substring(closingIndex + 1);
                    }

                    ColorHelper(cleanWord, colorChar);
                    
                    if (!string.IsNullOrEmpty(trailingSymbols))
                    {
                        Console.Write(trailingSymbols + " ");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                else
                {
                    Console.Write(word + " ");
                }
            }
            Console.ForegroundColor = defaultColor;
            Console.WriteLine();
        }

        private static void ColorHelper(string word, char color)
        {
            switch (color)
            {
                case 'G': Console.ForegroundColor = ConsoleColor.Green; break;
                case 'R': Console.ForegroundColor = ConsoleColor.Red; break;
                case 'B': Console.ForegroundColor = ConsoleColor.Blue; break;
                default: Console.ForegroundColor = defaultColor; break;
            }
            Console.Write(word);
            Console.ForegroundColor = defaultColor;
        }
    }
