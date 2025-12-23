// See https://aka.ms/new-console-template for more information
Console.WriteLine("Do you love me?");
string answerOne = Console.ReadLine().ToLower();
if (answerOne.Contains("yes", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Tell me do you love me?");
    string answerTwo = Console.ReadLine().ToLower();
    if (answerTwo.Contains("yes", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("If you love me than, I love you tooooooo");
        Console.WriteLine("        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^\r\n       < :::::::::::::::::::::::::::::::::::::::::::::::::::::::::::: >\r\n       < ::::::::::::            ::::::::::::            :::::::::::: >\r\n       < :::::::::                   ::::                   ::::::::: >\r\n       < :::::::         ********     ::     ********         ::::::: >\r\n       < :::::      ****          ****  ****         ****       ::::: >\r\n       < ::::     ****               ****               ****     :::: >\r\n       < :::     ****                 **                 ****     ::: >\r\n       < :::     ****                                    ****     ::: >\r\n       < ::::     ****            LOVE YOU              *****    :::: >\r\n       < :::::     ****                                ****     ::::: >\r\n       < :::::::     ****       SONCULENCULE!        ****     ::::::: >\r\n       < :::::::::     ****                        ****     ::::::::: >\r\n       < :::::::::::     ****                    ****     ::::::::::: >\r\n       < ::::::::::::::      ****            ****      :::::::::::::: >\r\n       < :::::::::::::::::       ****    ****       ::::::::::::::::: >\r\n       < ::::::::::::::::::::        ****        :::::::::::::::::::: >\r\n       < :::::::::::::::::::::::      **      ::::::::::::::::::::::: >\r\n       < :::::::::::::::::::::::::          ::::::::::::::::::::::::: >\r\n       < :::::::::::::::::::::::::::      ::::::::::::::::::::::::::: >\r\n       < :::::::::::::::::::::::::::::  ::::::::::::::::::::::::::::: >\r\n       < :::::::::::::::::::::::::::::::::::::::::::::::::::::::::::: >\r\n         ()()()()()()()()()()()()()()()()()()()()()()()()()()()()()()");
        Console.ReadLine();
    }
    else if (answerTwo.Contains("no"))
    {
        Console.WriteLine("Ok, bye");
        Console.ReadLine();
    }
}
else if (answerOne.Contains("no"))
{
    Console.WriteLine("Ok, bye");
    Console.ReadLine();
}


