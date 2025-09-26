string frasecorreta, frasecomdislalia;
Console.WriteLine("escreva um texto: ");
frasecorreta = Console.ReadLine();
frasecomdislalia = frasecorreta.Replace("r", "l");
Console.WriteLine(frasecomdislalia);