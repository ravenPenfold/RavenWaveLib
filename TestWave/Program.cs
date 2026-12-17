using RavenWaveLib;

Wave w = new Wave();
w.Read(Environment.GetCommandLineArgs().Last());

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("Channels: ");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine(w.Channels);

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("Sample Rate: ");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine(w.SampleRate);

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("Bit Depth: ");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine(w.BitDepth);

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("Length of Data: ");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine(w.Size());

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("Samples: ");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine(w.SampleCount());

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("Loop Start: ");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine(w.LoopStart);

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("Loop End: ");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine(w.LoopEnd);

w.Write(Environment.GetCommandLineArgs()[1]);