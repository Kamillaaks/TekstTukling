Run();
void Run()
{
    Console.WriteLine("1. RotateText");
    Console.WriteLine("2. Change word");
    Console.WriteLine("1 or 2?");
    string choice = Console.ReadLine();

    if (choice == "1")
    {
        RotateText();
    } else if (choice == "2")
    {
        ChangeWord();
    } else
    {
        Console.WriteLine("Invalid choice. Please select 1 or 2");
    }

}

void RotateText()
{
    string text = Console.ReadLine();
    string reverse = "";
    for (int i = text.Length - 1; i >= 0 ; i--)
    {
        reverse = reverse + text[i];
    }
    Console.WriteLine(reverse);
}

void ChangeWord()
{
    string text = Console.ReadLine();
    string newWord = "";
    for (int i = 0; i < text.Length ; i++)
    {
        if (text[i] == 'e')
        {
            newWord = newWord + 'a';
        }
        else
        {
            newWord = newWord + text[i];
        }
    }
    Console.WriteLine(newWord);
}
