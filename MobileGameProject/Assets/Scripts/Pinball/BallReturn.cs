using UnityEngine;
using UnityEngine.Events;

namespace MobileGameProject.Pinball
{
    public class BallReturn : MonoBehaviour
    {
        public UnityEvent OnBallReturned;

        public void OnTriggerEnter(Collider other)
        {
            var ball = other.gameObject.GetComponent<Ball>();
            if(ball == null) return;

            ball.RespawnBall();
            OnBallReturned?.Invoke();
        }
    }
}
