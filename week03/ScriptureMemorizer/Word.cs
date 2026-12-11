using System;

public class Word
{
    private string _text = "";
    private bool _isHidden;
    // A member variable belongs to the whole object, not to any one method. 
    // Every method in the Word class can see _text and _isHidden directly, just by using its names. 
    // Nothing has to be passed in. That's why GetText() can say return _text; without receiving _text from anywhere. 
    // It's the same object, so it can just look.
    // Each Word object has its own copy of these. That's why hiding one word doesn't hide the others.

    public Word()
    {

    }
    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    public string GetText()
    {
        return _text;
    }

    public void HideAWord()
    // void only says that the method hands nothing back to whoever called it. It doesn't stop the method from changing things inside its own object.
    // changes the member variable, _isHidden (so it needs no return value).
    // this is setter-like. It's "not exactly" a setter because a typical setter takes a value you pass in, like SetHidden(true), and stores whatever you gave it.
    //  HideAWord() takes nothing and can only go one direction: hidden.
    {
        _isHidden = true; //Assigning to a member variable changes the object itself. That change stays with the object after the method ends, and every other method in the class can see it later.

    }

    public void ShowAWord()
    {
        _isHidden = false;
    }

    public bool IsHidden() // IsHidden() is a true getter
    {
        return _isHidden;
    }

    public string GetDisplayText() // Word.GetDisplayText() is a getter with a decision inside.
    // answers the question, "what should this word look like on the screen right now?" 
    // its job is to build and return a string
    {
        if (_isHidden == false)  // can also write as if (!_isHidden)
        {
            return _text;
        }
        else
        {
            string text = "";
            for (int i = 0; i < _text.Length; i++)
            {
                text += "_";
            }
            // text = text + " "; I don't need a space here. Scripture class adds one already.
            // _text = text; // don't overwrite the value of _text with underscores. 
            // Just leave it alone so the value of _text, whatever it is, will stay the same every time Enter is pressed. 
            // ie leave long term memory of each Word object alone. 
            // This method returns its string to whoever calls it. Right now Scripture.GetDisplayText() happens to be the only caller,. 
            // It doesn't change the value of member variables. So local variable (text) is appropriate in this case.
            return text;
        }

    }
}