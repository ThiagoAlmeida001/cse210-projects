//Added a leveling and rank system in DisplayPlayerInfo() where the user levels up every 500 points
//Added input validation in CreateGoal() using a while loop to display an error message and re-prompt the user if an invalid goal type (other than 1, 2, or 3) is entered.

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}