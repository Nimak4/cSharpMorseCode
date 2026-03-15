namespace Morse_Code_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonConvert_Click(object sender, EventArgs e)
        {
            // Testing statement:
            // Sphinx of black quartz, judge. My vow? 123456789

            // Initializing a char of the current letter, a string of the user's text, and a blank string of the morse code output
            char letter;
            string userText = textBoxMorseInput.Text;
            string morseCodeWord = "";

            // Loops as many times as the user's string is long (so 11 times for "Hello world")
            for (int index = 0; index < userText.Length; index++)
            {
                // Letter is usertext at index
                letter = userText[index];

                // Calling morseLetterChecker to find what letter the given character is
                string morseLetter = morseLetterChecker(letter);

                // morseCodeWord, plus a space between each letter (this is to more easily tell the difference between each character)
                // is added together letter by letter
                morseCodeWord += ' ' + morseLetter;
            }
            
            // Changing the label for the user!
            labelMorseOutput.Text = morseCodeWord;
        }
        private string morseLetterChecker(char letter)
        {
            // Would be much easier to make comparisons if we were on dictionaries! Since we aren't yet,
            // i figured a big array would be fine!
            // i'd also like to note that this is explicitly based on the table of morse code given in the textbook, therefore
            // certian characters like ! and other symbols like @#$%^&*() are simply not considered!
            var morseCode = new string[]
            {
                " ", "--..--", ".-.-.-", "..--..", "-----",  // space, comma, period, question mark, 0
                ".----", "..---", "...--", "....-", ".....", // 1, 2, 3, 4, 5
                "-....", "--...", "---..", "----.", ".-",    // 6, 7, 8, 9, A
                "-...", "-.-.", "-..", ".", "..-.",          // B, C, D, E, F
                "--.", "....", "..", ".---", "-.-",          // G, H, I, J, K
                ".-..", "---", "-.", "---", ".--.",          // L, M, N, O, P
                "--.-", ".-.", "...", "-", "..-",            // Q, R, S, T, U
                "...-", ".--", "-..-", "-.--", "--.."        // V, W, X, Y, Z
            };

            if (char.IsLetterOrDigit(letter))
            {
                if (char.IsDigit(letter))
                {
                    if (letter == '0')
                    {
                        return morseCode[4];
                    }
                    else if (letter == '1')
                    {
                        return morseCode[5];
                    }
                    else if (letter == '2')
                    {
                        return morseCode[6];
                    }
                    else if (letter == '3')
                    {
                        return morseCode[7];
                    }
                    else if (letter == '4')
                    {
                        return morseCode[8];
                    }
                    else if (letter == '5')
                    {
                        return morseCode[9];
                    }
                    else if (letter == '6')
                    {
                        return morseCode[10];
                    }
                    else if (letter == '7')
                    {
                        return morseCode[11];
                    }
                    else if (letter == '8')
                    {
                        return morseCode[12];
                    }
                    else if (letter == '9')
                    {
                        return morseCode[13];
                    }
                }
                else if (char.IsLetter(letter))
                {
                    char upperLetter = Char.ToUpper(letter);
                    if (upperLetter == 'A')
                    {
                        return morseCode[14];
                    }
                    else if (upperLetter == 'B')
                    {
                        return morseCode[15];
                    }
                    else if (upperLetter == 'C')
                    {
                        return morseCode[16];
                    }
                    else if (upperLetter == 'D')
                    {
                        return morseCode[17];
                    }
                    else if (upperLetter == 'E')
                    {
                        return morseCode[18];
                    }
                    else if (upperLetter == 'F')
                    {
                        return morseCode[19];
                    }
                    else if (upperLetter == 'G')
                    {
                        return morseCode[20];
                    }
                    else if (upperLetter == 'H')
                    {
                        return morseCode[21];
                    }
                    else if (upperLetter == 'I')
                    {
                        return morseCode[22];
                    }
                    else if (upperLetter == 'J')
                    {
                        return morseCode[23];
                    }
                    else if (upperLetter == 'K')
                    {
                        return morseCode[24];
                    }
                    else if (upperLetter == 'L')
                    {
                        return morseCode[25];
                    }
                    else if (upperLetter == 'M')
                    {
                        return morseCode[26];
                    }
                    else if (upperLetter == 'N')
                    {
                        return morseCode[27];
                    }
                    else if (upperLetter == 'O')
                    {
                        return morseCode[28];
                    }
                    else if (upperLetter == 'P')
                    {
                        return morseCode[29];
                    }
                    else if (upperLetter == 'Q')
                    {
                        return morseCode[30];
                    }
                    else if (upperLetter == 'R')
                    {
                        return morseCode[31];
                    }
                    else if (upperLetter == 'S')
                    {
                        return morseCode[32];
                    }
                    else if (upperLetter == 'T')
                    {
                        return morseCode[33];
                    }
                    else if (upperLetter == 'U')
                    {
                        return morseCode[34];
                    }
                    else if (upperLetter == 'V')
                    {
                        return morseCode[35];
                    }
                    else if (upperLetter == 'W')
                    {
                        return morseCode[36];
                    }
                    else if (upperLetter == 'X')
                    {
                        return morseCode[37];
                    }
                    else if (upperLetter == 'Y')
                    {
                        return morseCode[38];
                    }
                    else if (upperLetter == 'Z')
                    {
                        return morseCode[39];
                    }
                }
            }
            else // if it isn't a letter or digit
            {
                if (letter == ' ')
                {
                    return morseCode[0];
                }
                else if (letter == ',')
                {
                    return morseCode[1];
                }
                else if (letter == '.')
                {
                    return morseCode[2];
                }
                else if (letter == '?')
                {
                    return morseCode[3];
                }
            }

            // Informing the user that a special character was found and returning a blank space (same as a " ") 
            MessageBox.Show("Unknown character found! Special characters other than , . ? are not used in the morse alphabet.");
            return morseCode[0];


            
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
