using System;
using System.Collections.Generic;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words = new List<Word>();

    public Scripture(Reference reference, File filename)
    {
        _reference = reference;
        File file = new File("scripture.txt");
        string verse = file.loadScripture();
        string textString = verse;
        String[] splitText = textString.Split(' ');

        foreach (string w in splitText)
        {
            _words.Add(new Word(w));
        }
    }

    public void HideRandomWords(int numberToHide)
    {
        string displayVerse = "";
        int numHide = numberToHide;
        List<int> ranList = new List<int>(); // new empty list every round (each time Enter is pressed)

        Random random = new Random();
        for (int i = 0; i < _words.Count; i++) // adds the positions/index of words that are not hidden from former rounds
        // ie adds the index of each word that's still visible (words hidden in earlier rounds are skipped)
        {
            if (!_words[i].IsHidden())
            {
                ranList.Add(i);
            }
        }
        for (int i = 1; i <= numHide; i++)
        {
            if (ranList.Count > 0) // lets the loop run when visible words are left. breaks when no visible words are remaining
            // Otherwise, will get: Exception has occurred: CLR/System.ArgumentOutOfRangeException
            {
                int ranListIndex = random.Next(0, ranList.Count); // pick a random line/index in ranList (e.g. [4])

                int wordsListIndex = ranList[ranListIndex]; // read the value stored there (e.g. [4] [int] = 7 means 7 is stored there)
                _words[wordsListIndex].HideAWord(); // then use that value as the index in _words and hide that word (_words[7])

                ranList.RemoveAt(ranListIndex); // cross that spot off ranList
                // prevents the same words being chosen within a round
            }
            else
            {
                break;
            }
        }

        foreach (Word w in _words)
        {
            displayVerse += w.GetDisplayText() + " ";
        }
        Console.WriteLine(displayVerse);
    }
    public string GetDisplayText()
    {
        // int indexRandom = 2;
        // int indexScripture = 0;
        string displayVerse = "";

        foreach (Word w in _words)
        {
            displayVerse += w.GetDisplayText() + " ";
        }
        Console.WriteLine("");
        return displayVerse;
    }

    public bool IsCompletelyHidden()
    {
        for (int i = 0; i < _words.Count; i++)
        {
            if (!_words[i].IsHidden())  // !_words[i].IsHidden() is already true or false on its own
            //  An 'if' only needs one thing inside its parentheses: something that is true or false. 
            // It doesn't need to compare two things.
            {
                return false;
            }
        }
        return true;
        // if all words in _words are completely hidden, return true. Else false 
    }
}
