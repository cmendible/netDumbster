// Copyright (c) 2010, Hexasystems Corporation
// All rights reserved.

namespace netDumbster.Test;

public class RepeatAttribute : DataAttribute
{
    private readonly int times;

    public RepeatAttribute(int count)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                  "Repeat count must be greater than 0.");
        }
        times = count;
    }

    public override ValueTask<IReadOnlyCollection<ITheoryDataRow>> GetData(MethodInfo testMethod, DisposalTracker disposalTracker)
    {
        IReadOnlyCollection<ITheoryDataRow> rows = Enumerable
            .Range(0, times)
            .Select(_ => (ITheoryDataRow)new TheoryDataRow())
            .ToArray();

        return new ValueTask<IReadOnlyCollection<ITheoryDataRow>>(rows);
    }

    public override bool SupportsDiscoveryEnumeration() => true;
}

