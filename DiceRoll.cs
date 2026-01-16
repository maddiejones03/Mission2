namespace Mission2;

internal class DiceRoll
{
    private Random random = new Random();

    public int[] SimulateRolls(int numOfRolls)
    {
        int[] counts = new int[11]; 
        
        for (int i = 0; i < numOfRolls; i ++)
        {
            int die1 =  random.Next(1, 7);
            int die2 = random.Next(1, 7);
            int sum = die1 + die2;
            counts[sum - 2]++;
        }
        return counts;
    } 

}; 