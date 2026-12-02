using MobileGameProject.Framework;

namespace MobileGameProject.Minotaur
{
    public class MinotaurGame : AMicrogameBehaviour
    {
        //[Header("Scene References")]
        

        public override void EndGame()
        {
            if (true)
                Win();
            else
                Lose();
        }
    }
}