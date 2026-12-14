#pragma warning disable 67

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using TtLog;

namespace Ziewaar.RAD.Doodads.CommonComponents.Stdio;

[Category("System & IO")]
[Title("Read console lines")]
[Description("Pops out lines typed into the console")]
public class ConsoleReadLine : IteratingService
{
    public ConsoleReadLine()
    {
        this.InternalDisposeEvent += OnInternalDisposeEvent;
    }

    private readonly EventWaitHandle DisposingEwh = new(false, EventResetMode.ManualReset);

    private void OnInternalDisposeEvent(object sender, EventArgs e)
    {
        using (DisposingEwh)
            DisposingEwh.Set();
    }

    private static readonly Log SpamWarning =
        Log.Warn("Saw too many enters. Likely either cat or sysctl on keyboard. We stop listening.");

    protected override bool RunElse { get; }

    protected override IEnumerable<IInteraction> GetItems(StampedMap constants, IInteraction repeater)
    {
        if (repeater.TryGetCustom<InjectedConsole>(out var inj) && inj != null)
        {
            while (!inj.Commands.IsCompleted)
            {
                if (inj.Commands.TryTake(out string item, 300))
                {
                    yield return repeater.AppendRegister(item);
                }
            }
        }
        else
        {
            int emptyEnters = 0;
            long firstEmptyEnter = -1;
            bool disableSpamDetect = constants.NamedItems.TryGetValue("disablespamdetect", out var dsdc) &&
                                     Convert.ToBoolean(dsdc);
            while (true)
            {
                var readLine = Console.ReadLine()?.Trim();
                if (!disableSpamDetect && string.IsNullOrWhiteSpace(readLine))
                {
                    emptyEnters++;
                    if (firstEmptyEnter == -1)
                    {
                        firstEmptyEnter = Stopwatch.GetTimestamp();
                    }
                    else if (emptyEnters > 6)
                    {
                        var currentEmptyEnter = Stopwatch.GetTimestamp();
                        var timeBetweenEmpties = ((currentEmptyEnter * 1000) / Stopwatch.Frequency) -
                                                 ((firstEmptyEnter * 1000) / Stopwatch.Frequency);
                        if (timeBetweenEmpties < 1000)
                        {
                            Log.Post(SpamWarning);
                            using (DisposingEwh)
                                DisposingEwh.WaitOne();
                            yield break;
                        }
                        else
                        {
                            emptyEnters = 0;
                            firstEmptyEnter = -1;
                        }
                    }
                }
                else
                {
                    emptyEnters = 0;
                    firstEmptyEnter = -1;
                    disableSpamDetect = true;
                }

                yield return repeater.AppendRegister(readLine ?? "");
            }
        }
    }
}

public class InjectedConsole
{
    public readonly BlockingCollection<string> Commands = new BlockingCollection<string>(new ConcurrentQueue<string>());
}