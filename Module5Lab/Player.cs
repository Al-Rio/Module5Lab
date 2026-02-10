using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module5Lab
{
    internal class Player
    {
        // Attributes of the class.
        // Variables that describe the object
        // Characteristics of the player.
        private string name;
        private int score;
        private int livesLeft;

        // Constructor is a special method that creates a
        // new instance of the object when its called.

        // Creates a player object with no values in the attributes.
        public Player()
        {
            
        }
        
        // Creates a player and sets the name.
        public Player(string name)
        {
            // Set the name attributes on the player object to the values
            // that was passed to the constructor.
            this.name = name;
        }
        public Player(string name, int startingLives)
        {
            // Set the name attributes to the value passed into the constructor
            // and do the same to the lives.
            this.name = name;
            livesLeft = startingLives;
        }

        // Method for the player score.
        public int GetScore()
        {
            return score;
        }

        // Method for adding points to the score.
        public void AddPoints(int totalPoints)
        {
            // increment the score by the total points passed to the methods.
            score += totalPoints;
        }

        // Method for killing off the player in the game.
        public void Kill()
        {
            // check if there is any lives left, and if they do,
            // we will decrement by one to make sure they can't get negative lives.
            if (livesLeft > 0)
            {
                livesLeft--;
            }
        }

            //Methods return the lives left
            public int GetLivesLeft()
        {
            return livesLeft;
        }
            
    } //end class
} //end namespace