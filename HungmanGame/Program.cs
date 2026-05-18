using System;
using System.Runtime.CompilerServices;

class WordProvider
{
    private List<string> _words = new List<string>()
    {
        "Яблоко", "Машина", "Кот", "Дерево", "Море"
    };

    private readonly Random _random;

    public string GetRandomWord()
    {
        int index = _random.Next(0, _words.Count);
        return _words[index];
    }

    public WordProvider()
    {
        _random = new Random();
    }
}

class HangmanGame
{
    private string _secretWord;
    private HashSet<char> _guessLetters;

    int maxAttempts = 6;
    int _remainingAttempts;

    public int RemeingAttempts => _remainingAttempts;

    public HangmanGame(string secretWord)
    {
        _secretWord = secretWord.ToLower();
        _guessLetters = new HashSet<char>();
        _remainingAttempts = maxAttempts;
    }

    public void MakeGuess(char letter)
    {
        letter = char.ToLower(letter);

        if (_guessLetters.Contains(letter))
        {
            return;
        }

        if (_secretWord.Contains(letter))
        {
            _guessLetters.Add(letter);
        }
        else
        {
            _remainingAttempts--;
        }
    }

    public bool IsGameOver()
    {
        bool allGuessed = true;

        foreach (char letter in _secretWord)
        {
            if (!_guessLetters.Contains(letter))
            {
                allGuessed = false;
            }
        }

        return (allGuessed || (_remainingAttempts == 0));
    }

    public string GetDisplayWord()
    {
        string result = "";

        foreach (char letter in _secretWord)
        {
            if (_guessLetters.Contains(letter))
            {
                result += letter;
            }
            else
            {
                result += '_';
            }
        }

        return result;
    }

    public string GetHangmanStage()
    {
        string[] stages = new string[]
        {
        @"  +---+
  |   |
      |
      |
      |
      |
=========",
        @"  +---+
  |   |
  O   |
      |
      |
      |
=========",
        @"  +---+
  |   |
  O   |
  |   |
      |
      |
=========",
        @"  +---+
  |   |
  O   |
 /|   |
      |
      |
=========",
        @"  +---+
  |   |
  O   |
 /|\  |
      |
      |
=========",
        @"  +---+
  |   |
  O   |
 /|\  |
 /    |
      |
=========",
        @"  +---+
  |   |
  O   |
 /|\  |
 / \  |
      |
========="
    };

        int stageIndex = maxAttempts - _remainingAttempts;
        return stages[stageIndex];
    }
}

class Program
{
    static void Main()
    {
        var provider = new WordProvider();
        var game = new HangmanGame(provider.GetRandomWord());

        while (!game.IsGameOver())
        {
            Console.Clear();

            Console.WriteLine(game.GetHangmanStage());
            Console.WriteLine("\n" + game.GetDisplayWord());

            Console.Write("\nБуква: ");
            char guess = Console.ReadKey(true).KeyChar;
            game.MakeGuess(guess);
        }

        Console.Clear();
        Console.WriteLine(game.GetHangmanStage());
        Console.WriteLine("\nСлово:" + game.GetDisplayWord());
        Console.WriteLine(game.RemeingAttempts > 0 ? "\nВы победили!" : "\nВы проигрила ...");
        Console.WriteLine("\nНажмите Enter чтобы выйти из игры ...");
        Console.ReadLine();
    }
}