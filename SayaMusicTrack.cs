using System;
using System.Diagnostics;

public class SayaMusicTrack
{
    private readonly int id;
    private int playCount;
    private readonly string title;

    public SayaMusicTrack(string title)
    {
        Debug.Assert(title is not null, "Title tidak boleh null.");
        Debug.Assert(title?.Length <= 100, "Title maksimal 100 karakter.");

        if (title is null)
        {
            throw new ArgumentNullException(nameof(title), "Title tidak boleh null.");
        }

        if (title.Length > 100)
        {
            throw new ArgumentException("Title maksimal 100 karakter.", nameof(title));
        }

        this.title = title;
        id = Random.Shared.Next(10000, 100000);
        playCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        Debug.Assert(count <= 10_000_000, "Maksimum penambahan play count per panggilan adalah 10.000.000.");

        if (count > 10_000_000)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Maksimum penambahan play count per panggilan adalah 10.000.000.");
        }

        checked
        {
            playCount += count;
        }
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine($"ID: {id} | Title: {title} | Play Count: {playCount}");
    }
}
