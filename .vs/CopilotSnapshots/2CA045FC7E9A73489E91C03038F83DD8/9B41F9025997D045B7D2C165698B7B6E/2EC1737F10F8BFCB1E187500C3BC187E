using System;

try
{
    var track = new SayaMusicTrack("Interaksi Manusia");
    track.PrintTrackDetails();

    track.IncreasePlayCount(5000);
    track.PrintTrackDetails();

    try
    {
        var invalidTrack = new SayaMusicTrack(null!);
        invalidTrack.PrintTrackDetails();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Precondition constructor gagal: {ex.Message}");
    }

    try
    {
        track.IncreasePlayCount(20_000_000);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Precondition IncreasePlayCount gagal: {ex.Message}");
    }

    try
    {
        for (int i = 0; i < 300; i++)
        {
            track.IncreasePlayCount(10_000_000);
        }
    }
    catch (OverflowException ex)
    {
        Console.WriteLine($"Overflow terdeteksi: {ex.Message}");
    }

    track.PrintTrackDetails();
}
catch (Exception ex)
{
    Console.WriteLine($"Terjadi error: {ex.Message}");
}
