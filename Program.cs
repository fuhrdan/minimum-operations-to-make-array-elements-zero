//*****************************************************************************
//** 3495. Minimum Operations to Make Array Elements Zero           leetcode **
//*****************************************************************************
//** From l to r the numbers grow,                                           **
//** Each step they shrink, dividing slow.                                   **
//** Two become smaller, the count takes flight,                             **
//** Until all fade gently into night.                                       **
//*****************************************************************************

static long long f(long long x)
{
    long long res = 0;
    long long p = 1;
    int i = 1;

    while (p <= x)
    {
        long long cnt = ( (p * 4 - 1 < x) ? (p * 4 - 1) : x ) - p + 1;
        res += cnt * i;
        i++;
        p *= 4;
    }

    return res;
}

long long minOperations(int** queries, int queriesSize, int* queriesColSize)
{
    long long ans = 0;

    for (int q = 0; q < queriesSize; q++)
    {
        int l = queries[q][0];
        int r = queries[q][1];

        long long s = f(r) - f((long long)l - 1);
        long long mx = f(r) - f((long long)r - 1);

        long long temp1 = (s + 1) / 2;
        long long temp2 = mx;
        ans += (temp1 > temp2 ? temp1 : temp2);
    }

    return ans;
}